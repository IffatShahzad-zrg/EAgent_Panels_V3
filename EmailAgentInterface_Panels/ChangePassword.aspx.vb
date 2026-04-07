Imports System.Data.SqlClient
Imports System.Web.Services

Public Class ChangePassword
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Public Shared _ClsEncryption As New ClsEncryption

    Dim _Cls_CSRF = New ClsSecurity
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                txtNewPassword.Attributes.Add("onkeydown", "return (event.keyCode!=13);")
                hdnRoleTitle.Value = Session("RoleTitle").ToString()

                strlogtkn.Value = _Cls_CSRF.GenerateToken()
                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select Username,Loginname,Password,userid from [users] where UserId  = @userId ", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@userId", Session("UserID").ToString)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                If dt.Rows.Count > 0 Then
                    lblLoginName.Text = dt.Rows(0)("LoginName").ToString

                    Dim UserPassword As String = dt.Rows(0)("Password").ToString

                    UserPassword = _ClsEncryption.DecryptData(UserPassword)


                    lblPassword.Text = UserPassword
                End If

                Dim dtPasswordPolicies As New DataTable()
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select passwordpolicyName,passwordpolicyValue from passwordpolicies where passwordpolicyName in 
('MinPasswordLength','EnforcePasswordComplexity','PasswordExpiration','PreviousPasswordCount')", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dtPasswordPolicies)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dtPasswordPolicies.Rows.Count > 0 Then
                    For q = 0 To dtPasswordPolicies.Rows.Count - 1
                        If dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "minpasswordlength" Then
                            hfMinPassLength.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "enforcepasswordcomplexity" Then
                            hfPassComplexity.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "passwordexpiration" Then
                            hfPassExpiration.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "previouspasswordcount" Then
                            hfPrevPassCount.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        End If
                    Next
                End If

            End If
        Catch ex As Exception


            Logger.catchFunc(Session("LoginName").ToString, "ChangePassword", "Page_Load", ex)

        End Try
    End Sub


    <WebMethod(EnableSession:=True)>
    Public Shared Function btnChangePasswordClick(password As String, oldPassword As String, previousPasswordCount As String, passwordExpirationDays As String) As String

        Dim context As HttpContext = HttpContext.Current
        Dim rtnStr = ""
        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim passwordvalueAlredyinDB = False
                Dim UserPassword As String

                UserPassword = _ClsEncryption.EncryptData(password)

                Dim dt As New DataTable
                If previousPasswordCount > 0 Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select top (@no) * from PasswordHistory where  userid=@userid  order by LastInsertOn desc", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@no", previousPasswordCount)
                            com.Parameters.AddWithValue("@userId", context.Session("UserID").ToString)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then

                        For Each row As DataRow In dt.Rows
                            Dim value As String = row("Password").ToString()
                            If value = UserPassword Then
                                passwordvalueAlredyinDB = True
                                Exit For
                            Else
                                passwordvalueAlredyinDB = False
                            End If
                        Next
                    End If

                End If
                If passwordvalueAlredyinDB = False Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Users set Password= @pass ,PasswordExpiryDate = @passED , FirstLogin=0  where UserId = @userId ", sqlCon)
                            com.Parameters.AddWithValue("@pass", UserPassword)
                            com.Parameters.AddWithValue("@passED", DateTime.Now.AddDays(passwordExpirationDays))
                            com.Parameters.AddWithValue("@userId", context.Session("UserID").ToString())
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "User password changed, Old Password: " & oldPassword & " ,New Password: " & password)

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [passwordHistory] (userid,lastinsertOn,password) values ( @userId,@dt,@pass )", sqlCon)

                            com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@pass", UserPassword)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "User password changed, and save in Password History: " & oldPassword & " ,New Password: " & password)

                Else

                    Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "Err: This password already present in password history table ")
                    Return "ERROR: kindly set new password . This password already exist in history."

                End If
                rtnStr = "1"
                Return rtnStr
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "Not authorized")
                Return "ERROR: Not authorized."
            End If
        Catch ex As Exception
            Logger.catchFunc(context.Session("UserID").ToString, "ChangePassword", "btnChangePassword", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

End Class