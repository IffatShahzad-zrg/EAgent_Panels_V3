Imports System.Data.SqlClient

Public Class ShowUser
    Inherits System.Web.UI.Page
    Shared _clsDBAccess As New ClsDbAccess
    Public Shared _ClsEncryption As New ClsEncryption


    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim UserId As String = "", Status As String = "", Approved As String = ""

            If Not Page.IsPostBack Then

                If Request.QueryString("approveCheck") IsNot Nothing Then
                    Logger.logActivity(Session("LoginName").ToString, "ShowUser", "Page_Load", "User approve change: " + Request.QueryString("approveCheck") + " ,userId: " + Request.QueryString("uId"))
                    UserId = Request.QueryString("uId")
                    Approved = Request.QueryString("approveCheck")

                    Dim bool As Integer = 0

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Users set Approved = @approved, UpdatedOn =@dt ,LastLoginTime=@dt,isLogin=0,UpdatedBy = @userid where UserId =@uId", sqlCon)
                            com.Parameters.AddWithValue("@approved", Approved)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@userid", Session("UserID").ToString())
                            com.Parameters.AddWithValue("@uId", UserId)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                End If

                If Request.QueryString("userId") IsNot Nothing Then

                    UserId = Request.QueryString("userId")

                    Dim dt As New DataTable

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select u.* , RoleTitle, GroupName, s.Username as supername from [users] u inner join User_Role r on u.roleId = r. RoleId inner join Groups g 
On u.GroupId = g.GroupId left join users s on u.superid = s.userid where u.UserId =  @uId ", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@uId", UserId)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using

                    If dt.Rows.Count > 0 Then
                        lblUserId.Text = dt.Rows(0)("UserId").ToString
                        lblUserName.Text = dt.Rows(0)("UserName").ToString
                        lblLoginName.Text = dt.Rows(0)("LoginName").ToString

                        Dim UserPassword As String
                        UserPassword = _ClsEncryption.DecryptData(dt.Rows(0)("Password").ToString)

                        lblPassword.Text = dt.Rows(0)("Password").ToString
                        lblPassword1.Text = UserPassword
                        lblEmail.Text = dt.Rows(0)("UserEmail").ToString
                        lblContact.Text = dt.Rows(0)("UserContact").ToString
                        lblRoleTitle.Text = dt.Rows(0)("RoleTitle").ToString
                        lblGroup.Text = dt.Rows(0)("GroupName").ToString
                        lblSupervisor.Text = dt.Rows(0)("SuperName").ToString
                        approvedValue.Value = dt.Rows(0)("Approved").ToString
                        loginUserRole.Value = Session("RoleTitle")
                        chkStatus.Checked = dt.Rows(0)("Status").ToString

                        If dt.Rows(0)("RoleTitle").ToString = "Agent" Then
                            Dim dtChannel = _clsDBAccess.getDatatable("select * from Channels where status = 1 order by Channel")

                            If dtChannel.Rows.Count > 0 Then
                                ddlChannels.Items.Clear()
                                ddlChannels.DataSource = dtChannel
                                ddlChannels.DataBind()
                            End If

                            Dim dtc As New DataTable
                            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                sqlCon.Open()
                                Using com As New SqlCommand("Select channel,channelid from channels where channelid in (select channelid from usermedias where userid = @userId)", sqlCon)
                                    Dim objDA As New SqlDataAdapter
                                    objDA.SelectCommand = com
                                    com.Parameters.AddWithValue("@userId", UserId)
                                    objDA.Fill(dtc)
                                End Using
                                sqlCon.Close()
                            End Using

                            If dtc.Rows.Count > 0 Then
                                Dim columnName As String = "channelid"

                                Dim valuesToSelect As String() = dtc.AsEnumerable().
                                          Select(Function(row) row(columnName).ToString()).
                                          ToArray()
                                For Each c In dtc.Rows
                                    lblChannels.Text += c("channel") & " ,"

                                    For Each value In valuesToSelect

                                        Dim item As ListItem = ddlChannels.Items.FindByValue(value)
                                        If Not item Is Nothing Then
                                            item.Selected = True
                                        End If
                                    Next
                                Next
                                lblChannels.Text = lblChannels.Text.TrimEnd(",")
                            End If

                            Dim dtS As New DataTable
                            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                sqlCon.Open()
                                Using com As New SqlCommand("select UserName,UserId from Users where RoleId= @RoleId and groupid = @groupid", sqlCon)
                                    Dim objDA As New SqlDataAdapter
                                    objDA.SelectCommand = com
                                    com.Parameters.AddWithValue("@RoleId", 2)
                                    com.Parameters.AddWithValue("@groupid", dt.Rows(0)("groupid"))
                                    objDA.Fill(dtS)
                                End Using
                                sqlCon.Close()
                            End Using

                            If dtS.Rows.Count > 0 Then
                                ddlSupervisor.DataSource = dtS
                                ddlSupervisor.DataTextField = "UserName"
                                ddlSupervisor.DataValueField = "UserId"

                                ddlSupervisor.DataBind()
                                ddlSupervisor.Items.Insert(0, New ListItem("--- Please Select Supervisor ---", "0"))

                                If Not IsDBNull(dt.Rows(0)("SuperId")) Then
                                    ddlSupervisor.SelectedValue = dt.Rows(0)("SuperId")
                                Else
                                    ddlSupervisor.SelectedValue = 0
                                End If
                            End If
                        Else
                            liChannel.Visible = False
                            liSuper.Visible = False
                        End If
                    End If
                End If

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select passwordpolicyvalue from passwordpolicies where passwordpolicyName = 'MinPasswordLength'", sqlCon)
                        hfMinPassLength.Value = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select passwordpolicyvalue from passwordpolicies where passwordpolicyName = 'EnforcePasswordComplexity'", sqlCon)
                        hfPassComplexity.Value = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using


            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "ShowUser", "Page_Load", ex)
            Dim script = "alert('Error processing selected user. Kindly Retry.'); location.href = 'Users.aspx'; "
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function ShowUser(ByVal userId As String, ByVal checkStatus As String, ByVal userName As String, ByVal Channel As String, ByVal password As String, ByVal superId As String, ByVal userEmail As String, ByVal userContact As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try


            Dim PasswordExpirationDays = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("select passwordpolicyValue from passwordpolicies where passwordpolicyName = @SettingName", sqlCon)
                    com.Parameters.AddWithValue("@SettingName", "PasswordExpiration")
                    PasswordExpirationDays = com.ExecuteScalar()

                End Using
                sqlCon.Close()
            End Using

            Dim dt As New DataTable

            Dim UserPassword As String
            UserPassword = _ClsEncryption.EncryptData(password)

            Dim bool As Boolean = False
            Dim query = "Update Users set Status = @userstatus, UserName = @userName,Password = @pass,UserEmail = @userEmail,UserContact = @userContact
,PasswordExpiryDate= @passED,superId = @superId, UpdatedOn = @dt, UpdatedBy = @updatedby where UserId = @userid"
            If superId = "Supervisor" Then
                query = "Update Users set Status = @userstatus, UserName = @userName,Password = @pass,UserEmail = @userEmail,UserContact = @userContact
,PasswordExpiryDate= @passED, UpdatedOn = @dt, UpdatedBy = @updatedby where UserId = @userid"
            End If
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)

                    com.Parameters.AddWithValue("@userid", userId)
                    com.Parameters.AddWithValue("@passED", DateTime.Now.AddDays(PasswordExpirationDays))
                    com.Parameters.AddWithValue("@pass", UserPassword)
                    com.Parameters.AddWithValue("@userName", userName)
                    com.Parameters.AddWithValue("@superId", superId)
                    com.Parameters.AddWithValue("@userEmail", userEmail)
                    com.Parameters.AddWithValue("@userContact", userContact)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userstatus", checkStatus)
                    com.Parameters.AddWithValue("@updatedby", context.Session("UserID").ToString)

                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If Not Channel = "" AndAlso Not superId = "Supervisor" Then
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Delete from [UserMedias] where userId = @userId", sqlCon)
                        com.Parameters.AddWithValue("@userId", userId)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                For Each chan In Channel.TrimStart(",").Split(",")
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [UserMedias] (ChannelId,userId)  values ( @channelid,@userId)", sqlCon)

                            com.Parameters.AddWithValue("@channelid", chan)
                            com.Parameters.AddWithValue("@userId", userId)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                Next

            End If
            If bool = False Then
                Logger.logActivity(context.Session("LoginName").ToString, "ShowUser", "ShowUser", "UserID: " & userId & " not updated")
                Return "user not updated"
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "ShowUser", "ShowUser", "UserID: " & userId & " updated successfully")
                '--sidra
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into [passwordHistory] (userid,lastinsertOn,password) values ( @userId,@dt,@pass )", sqlCon)

                        com.Parameters.AddWithValue("@userId", userId)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@pass", UserPassword)
                        bool = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                If bool = True Then
                    Logger.logActivity(context.Session("LoginName").ToString, "ShowUser", "ShowUser", "User password changed, and saved in Password History")
                End If

                Return "user updated successfully"
            End If



        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "ShowUser", "ShowUser", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    '    Protected Sub btnSaveUser_Click(sender As Object, e As EventArgs)
    '        Dim rtn As String = ""

    '        Try


    '            Dim PasswordExpirationDays = ""
    '            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                sqlCon.Open()

    '                Using com As New SqlCommand("select passwordpolicyValue from passwordpolicies where passwordpolicyName = @SettingName", sqlCon)
    '                    com.Parameters.AddWithValue("@SettingName", "PasswordExpiration")
    '                    PasswordExpirationDays = com.ExecuteScalar()

    '                End Using
    '                sqlCon.Close()
    '            End Using

    '            Dim dt As New DataTable

    '            Dim UserPassword As String
    '            UserPassword = _ClsEncryption.EncryptData(txtPassword.Text)

    '            Dim bool As Boolean = False

    '            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                sqlCon.Open()
    '                Using com As New SqlCommand("Update Users set Status = @userstatus, UserName = @userName,Password = @pass,UserEmail = @userEmail,UserContact = @userContact
    ',RoleId = @roleId,PasswordExpiryDate= @passED, UpdatedOn = @dt, UpdatedBy = @updatedby where UserId = @userid", sqlCon)

    '                    com.Parameters.AddWithValue("@userid", lblUserId.Text)
    '                    com.Parameters.AddWithValue("@passED", DateTime.Now.AddDays(PasswordExpirationDays))
    '                    com.Parameters.AddWithValue("@pass", UserPassword)
    '                    com.Parameters.AddWithValue("@userName", txtUserName.Text)
    '                    com.Parameters.AddWithValue("@roleId", ddlRoleTitle.SelectedValue)
    '                    com.Parameters.AddWithValue("@superId", ddlSupervisor.SelectedValue)
    '                    com.Parameters.AddWithValue("@userEmail", txtEmail.Text)
    '                    com.Parameters.AddWithValue("@userContact", txtContact.Text)
    '                    com.Parameters.AddWithValue("@dt", DateTime.Now)
    '                    com.Parameters.AddWithValue("@userstatus", chkStatus.Checked)
    '                    com.Parameters.AddWithValue("@updatedby", Session("UserID").ToString)

    '                    bool = com.ExecuteNonQuery()
    '                End Using
    '                sqlCon.Close()
    '            End Using

    '            Dim Channel = ""
    '            Dim options() = ddlChannels.SelectedItem
    '            For (var i = 0; i < options.length; i++) {
    '                If (options[i].selected == true) {
    '                    ChannelsName = ChannelsName + "," + options[i].value;
    '                }
    '            }
    '            If Not Channel = "" Then
    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Using com As New SqlCommand("Delete from [UserMedias] where userId = @userId", sqlCon)
    '                        com.Parameters.AddWithValue("@userId", lblUserId.Text)
    '                        com.ExecuteNonQuery()
    '                    End Using
    '                    sqlCon.Close()
    '                End Using
    '                For Each chan In Channel.TrimStart(",").Split(",")
    '                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                        sqlCon.Open()
    '                        Using com As New SqlCommand("Insert into [UserMedias] (ChannelId,userId)  values ( @channelid,@userId)", sqlCon)

    '                            com.Parameters.AddWithValue("@channelid", chan)
    '                            com.Parameters.AddWithValue("@userId", lblUserId.Text)
    '                            com.ExecuteNonQuery()
    '                        End Using
    '                        sqlCon.Close()
    '                    End Using
    '                Next

    '            End If
    '            If bool = False Then
    '                Logger.logActivity(context.Session("LoginName").ToString, "ShowUser", "ShowUser", "UserID: " & userId & " not updated")
    '                Return "user not updated"
    '            Else
    '                Logger.logActivity(context.Session("LoginName").ToString, "ShowUser", "ShowUser", "UserID: " & userId & " updated successfully")
    '                '--sidra
    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Using com As New SqlCommand("Insert into [passwordHistory] (userid,lastinsertOn,password) values ( @userId,@dt,@pass )", sqlCon)

    '                        com.Parameters.AddWithValue("@userId", userId)
    '                        com.Parameters.AddWithValue("@dt", DateTime.Now)
    '                        com.Parameters.AddWithValue("@pass", UserPassword)
    '                        bool = com.ExecuteNonQuery()
    '                    End Using
    '                    sqlCon.Close()
    '                End Using
    '                If bool = True Then
    '                    Logger.logActivity(context.Session("LoginName").ToString, "ShowUser", "ShowUser", "User password changed, and saved in Password History")
    '                End If

    '                Return "user updated successfully"
    '            End If



    '        Catch ex As Exception

    '            Logger.catchFunc(context.Session("LoginName").ToString, "ShowUser", "ShowUser", ex)
    '            Return "Exception: " & ex.Message
    '        End Try


    '        End Sub
End Class