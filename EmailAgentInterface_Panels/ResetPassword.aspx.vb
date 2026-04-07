Imports System.Data.SqlClient
Imports System.Web.Services
Public Class ResetPassword
    Inherits System.Web.UI.Page

    Shared _ClsEncryption As New ClsEncryption
    Shared _clsDBAccess As New ClsDbAccess
    Dim _Cls_CSRF = New ClsSecurity
    Shared _ClsSettings As New ClsSettings
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Request.QueryString("id") Is Nothing Then
            hdnResetUserID.Value = Request.QueryString("id")
        End If

        If Not Page.IsPostBack Then
            lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")

            strlogtkn.Value = _Cls_CSRF.GenerateToken()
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
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function ResetPassword(ByVal password As String, ByVal confirmPassword As String, ByVal hdnResetUserID As String) As String
        Dim context As HttpContext = HttpContext.Current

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
                Dim bool As Boolean
                '--sidra
                Dim PasswordHistory = 0
                Dim passwordvalueAlredyinDB = False
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select passwordpolicyValue from passwordpolicies where passwordpolicyName = @passwordpolicyName", sqlCon)
                        com.Parameters.AddWithValue("@passwordpolicyName", "Password History")
                        PasswordHistory = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using
                'passwordHistoryCheck(PasswordHistory)

                Dim dt As New DataTable

                Dim IsEncryptionOn As String
                IsEncryptionOn = _ClsEncryption.EncryptData(password)

                If PasswordHistory > 0 Then

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select top (@no) * from PasswordHistory where  userid=@userid  order by LastInsertOn desc", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@no", PasswordHistory)
                            com.Parameters.AddWithValue("@userId", hdnResetUserID)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then

                        For Each row As DataRow In dt.Rows
                            Dim value As String = row("Password").ToString()
                            If value = IsEncryptionOn Then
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
                        Using com As New SqlCommand("Update Users set Password = @pass, PasswordExpiryDate = @passED  where userId = @userId ", sqlCon)
                            com.Parameters.AddWithValue("@pass", IsEncryptionOn)
                            com.Parameters.AddWithValue("@passED", DateTime.Now.AddDays(PasswordExpirationDays))
                            com.Parameters.AddWithValue("@userId", hdnResetUserID)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    If bool = True Then
                        Logger.logActivity("", "ResetPassword", "ResetPassword", "Password reset successfully")
                        Return "Password reset successfully"

                    Else
                        Return "Password reset unsuccessful"
                    End If

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [passwordHistory] (userid,lastinsertOn,password) values ( @userId,@dt,@pass )", sqlCon)

                            com.Parameters.AddWithValue("@userId", hdnResetUserID)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@pass", IsEncryptionOn)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                    If bool = True Then
                        Logger.logActivity("", "ResetPassword", "ResetPassword", "User password changed, and save in Password History ")
                    End If
                Else

                    Logger.logActivity("", "ResetPassword", "ResetPassword", "Err: This password already present in password history table ")
                    Return "ERROR: kindly set new password . This password already exist in history."
                End If
            Else
                Logger.logActivity("", "ResetPassword", "ResetPassword", "Not authorized")
                Return "ERROR: Not authorized."
            End If

        Catch EX As Exception
            Logger.catchFunc("", "ResetPassword", "ResetPassword", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function
End Class