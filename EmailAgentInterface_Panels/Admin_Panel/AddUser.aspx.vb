Imports System.Data.SqlClient
Imports System.IO

Public Class AddUser
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Public Shared _ClsEncryption As New ClsEncryption

    Dim _Cls_CSRF = New ClsSecurity

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                strlogtkn.Value = _Cls_CSRF.GenerateToken()

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select * from User_Role where status = 1 order by roletitle", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                If dt.Rows.Count > 0 Then
                    ddlRoleTitle.DataSource = dt
                    ddlRoleTitle.DataTextField = "RoleTitle"
                    ddlRoleTitle.DataValueField = "RoleId"
                    ddlRoleTitle.DataBind()
                    ddlRoleTitle.Items.Insert(0, New ListItem("--- Please Select Role ---", "0"))
                End If



                Dim dt1 As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select * from Groups where status = 1  order by groupname", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt1)
                    End Using
                    sqlCon.Close()
                End Using

                If dt1.Rows.Count > 0 Then
                    ddlGroup.DataSource = dt1
                    ddlGroup.DataTextField = "GroupName"
                    ddlGroup.DataValueField = "GroupId"
                    ddlGroup.DataBind()
                    ddlGroup.Items.Insert(0, New ListItem("--- Please Select Group ---", "0"))
                End If

                Dim dtChannel = New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select * from Channels order by Channel", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dtChannel)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dtChannel.Rows.Count > 0 Then
                    ddlChannels.Items.Clear()
                    ddlChannels.DataSource = dtChannel
                    ddlChannels.DataBind()
                End If
            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "AddUser", "PageLoad", ex)
        End Try

    End Sub

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function Adduser(ByVal Channel As String, ByVal userName As String, ByVal loginName As String, ByVal password As String, ByVal roleId As String, ByVal groupId As String, ByVal superId As String, ByVal userEmail As String, ByVal userContact As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try

            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then
                Dim PasswordExpirationDays = ""
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()

                    Using com As New SqlCommand("select passwordpolicyValue from passwordpolicies where passwordpolicyName = @SettingName", sqlCon)
                        com.Parameters.AddWithValue("@SettingName", "PasswordExpiration")
                        PasswordExpirationDays = com.ExecuteScalar()

                    End Using
                    sqlCon.Close()
                End Using
                Dim dtL As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select loginname from Users", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dtL)
                    End Using
                    sqlCon.Close()
                End Using

                For Each logname In dtL.Rows
                    If logname.itemarray(0).ToString() = loginName Then
                        Return "ERROR: Login name already exists."
                    End If
                Next

                Dim bool As Boolean = False
                Dim AddedUserId As String = ""

                Dim UserPassword As String
                UserPassword = _ClsEncryption.EncryptData(password)

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [Users] (PasswordExpiryDate,LoginName,Type, Password, UserName,RoleId, GroupId, Status,Approved,UserEmail, UserContact,AddedOn, AddedBy,superId,FirstLogin) output INSERTED.userid  values ( @passED,@loginname,@type, @pass, @userName,@roleId,@groupId,1,0,@userEmail,@userContact,@dt,@userId ,@superId,@fLogin)", sqlCon)

                            com.Parameters.AddWithValue("@passED", DateTime.Now.AddDays(PasswordExpirationDays))
                            com.Parameters.AddWithValue("@loginname", loginName)
                            com.Parameters.AddWithValue("@pass", UserPassword)
                            com.Parameters.AddWithValue("@userName", userName)
                            com.Parameters.AddWithValue("@roleId", roleId)
                            com.Parameters.AddWithValue("@groupId", groupId)
                            com.Parameters.AddWithValue("@superId", superId)
                            com.Parameters.AddWithValue("@type", "BOTH")
                            com.Parameters.AddWithValue("@userEmail", userEmail)
                            com.Parameters.AddWithValue("@userContact", userContact)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                            com.Parameters.AddWithValue("@fLogin", True)

                            AddedUserId = Convert.ToInt32(com.ExecuteScalar())
                        End Using
                        sqlCon.Close()
                    End Using

                    For Each chan In Channel.TrimStart(",").Split(",")
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Insert into [UserMedias] (ChannelId,userId)  values ( @channelid,@userId)", sqlCon)

                                com.Parameters.AddWithValue("@channelid", chan)
                                com.Parameters.AddWithValue("@userId", AddedUserId)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    Next
                    If AddedUserId = False Then
                        Logger.logActivity(context.Session("LoginName").ToString, "AddUser", "Adduser", "user not added")
                        Return "0"
                    Else
                        '--sidra
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Insert into [passwordHistory] (userid,lastinsertOn,password) values ( @userId,@dt,@pass )", sqlCon)

                                com.Parameters.AddWithValue("@userId", AddedUserId)
                                com.Parameters.AddWithValue("@dt", DateTime.Now)
                                com.Parameters.AddWithValue("@pass", UserPassword)
                                bool = com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                        Logger.logActivity(context.Session("LoginName").ToString, "AddUser", "Adduser", "user added successfully")
                        Return "user added successfully"
                    End If
                Else
                    Logger.logActivity(context.Session("LoginName").ToString, "Adduser", "Adduser", "Not authorized")
                Return "ERROR: Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "AddUser", "Adduser", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function


    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function IsUserAlreadyRegistered(ByVal loginName As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try
            If context IsNot Nothing Then
                Dim dt As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select LOWER(loginname) as loginname from [users] where status != 0 order by loginname", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                Dim foundUser = (From rows In dt.AsEnumerable
                                 Where rows.Field(Of String)("loginname") = loginName.ToLower).Any

                If foundUser Then
                    Return "1"
                Else
                    Return "0"
                End If


            End If
        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "AddUser", "IsUserAlreadyRegistered", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function GetSupervisors(ByVal GroupId As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim builder = New StringWriter()
        Dim ds = New DataSet()

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("select * from Users where RoleId= 2 and status = 1 and groupid = @groupid order by username", sqlCon)
                Dim objDA As New SqlDataAdapter
                objDA.SelectCommand = com
                com.Parameters.AddWithValue("@groupid", GroupId)
                objDA.Fill(ds)
            End Using
            sqlCon.Close()
        End Using
        Dim dt As New DataTable()
        dt = ds.Tables(0)
        builder.WriteLine("[")
        If dt.Rows.Count > 0 Then
            builder.WriteLine("{""optionDisplay"":""--- Please Select Supervisor ---"",")
            builder.WriteLine("""optionValue"":""0""},")
            For i = 0 To dt.Rows.Count - 1

                builder.WriteLine("{""optionDisplay"":""" + dt.Rows(i)("username") + """,")
                builder.WriteLine("""optionValue"":  """ + dt.Rows(i)("userid").ToString() + """},")
            Next
        End If
        Dim returnjson = builder.ToString().Substring(0, builder.ToString().Length - 3)
        returnjson = returnjson + "]"
        Return returnjson.Replace("\r", "").Replace("\n", "")

    End Function
End Class