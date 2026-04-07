Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO
Imports System.Net.Mail
Imports System.Web.Hosting

Public Class Login
    Inherits System.Web.UI.Page

    Public _CheckIpAddressOnLogin As String = ConfigurationManager.AppSettings("CheckIpAddressOnLogin")
    Public _ShowCaptcha As String = ConfigurationManager.AppSettings("ShowCaptcha")
    Shared _ClsSettings As New ClsSettings
    Dim _ClsEncryption As New ClsEncryption
    Shared _clsDBAccess As New ClsDbAccess
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Logger.Initialize()

        Try
            Dim ip = Request.ServerVariables("REMOTE_HOST")

            Logger.logActivity("", "Login", "Page_Init", "Url entered via ip: " & ip)

            If _CheckIpAddressOnLogin = "1" Then

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select IpAddress from IpAddresses where IpAddress = @IpAddress", sqlCon)

                            com.Parameters.AddWithValue("@IpAddress", ip)
                            If IsDBNull(com.ExecuteScalar()) Then

                                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "alert('Ip address not registered!');window.open('blank.html','_self');", True)
                                Exit Sub
                            Else
                                If com.ExecuteScalar() = Nothing Then

                                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "alert('Ip address not registered!');window.open('blank.html','_self');", True)
                                    Exit Sub
                                End If
                            End If
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using
            End If
            If Not Session("AlreadyOpened") Is Nothing Then
                Dim _LastOpenedPageURL As String = Session("LastOpenedPageURL")
                Dim _LastURLPageName As String = Session("LastURLPageName")
                If Not _LastURLPageName.ToLower() = "login.aspx" AndAlso Not _LastURLPageName = "" AndAlso Not _LastOpenedPageURL = "" Then

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "UrlInUsePopup();", True)

                    Exit Sub
                End If
                If _ShowCaptcha = "0" Then
                    divCaptcha.Visible = False
                End If
            Else
                Dim LastOpenedPageURL As String = HttpContext.Current.Request.Url.AbsoluteUri
                Dim _LastURLPageName = System.Web.VirtualPathUtility.GetFileName(System.Web.HttpContext.Current.Request.Url.AbsolutePath)
                Session("LastOpenedPageURL") = LastOpenedPageURL
                Session("LastURLPageName") = _LastURLPageName
                Session("AlreadyOpened") = "True"
                If _ShowCaptcha = "0" Then
                    divCaptcha.Visible = False
                End If
            End If
        Catch ex As Exception
            If Not ex.Message = "Thread was being aborted." Then
                Logger.catchFunc("", "Login", "Page_Init", ex)

                lblErrors.Text = ex.Message
                lblErrors.Style.Add("display", "block")

                Exit Sub
            End If
        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not IsPostBack Then
                lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")

                If Request.QueryString("value") IsNot Nothing Then

                    Dim LoginNamePassed = System.Uri.UnescapeDataString(Request.QueryString("value"))
                    showLoginScreen()
                    Try
                        LoginNamePassed = New ClsEncryption().DecryptData(LoginNamePassed)
                        Logger.logActivity("", "Login", "PageLoad", "Loginname passed in URL: " & LoginNamePassed)
                    Catch
                        lblErrors.Text = "Invalid Username"
                        LoginNamePassed = ""
                        txtPassword.Value = ""
                        outCaptcha.Text = ""
                        lblCaptcha.Text = GenerateCaptcha()
                        ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
                    End Try

                    ByPassLoginFunc(LoginNamePassed)

                Else
                    showLoginScreen()
                End If

            End If
        Catch ex As Exception
            Logger.catchFunc("", "Login", "Page_Load", ex)


        End Try
    End Sub

    Protected Sub showLoginScreen()
        lblCaptcha.Text = GenerateCaptcha()

        lblCounter.Text = 0
        LoginScreen.Style.Add("display", "none")
        ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "setTimeout('splashFunc()', 3000);", True)
        txtLoginName.Focus()
        Dim dtSetting As New DataTable
        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("Select settingvalue,SettingName from Settings where settingname in ( @set2,@set3)", sqlCon)
                Dim objDA As New SqlDataAdapter
                objDA.SelectCommand = com
                com.Parameters.AddWithValue("@set2", "LoginPageImage")
                com.Parameters.AddWithValue("@set3", "SplashImage")

                objDA.Fill(dtSetting)

            End Using
            sqlCon.Close()
        End Using

        For Each row As DataRow In dtSetting.Rows
            If row.Item("SettingName").tolower() = "loginpageimage" Then
                imgLoginPage.Src = row.Item("SettingValue")
            ElseIf row.Item("SettingName").tolower() = "splashimage" Then
                imgSplashScreen.Src = row.Item("SettingValue")
            End If
        Next
    End Sub

    Protected Sub ByPassLoginFunc(LoginNamePassed As String)
        Try
            Dim ip = Context.Request.ServerVariables("REMOTE_HOST")
            Dim _Login As New Login()
            Dim CurrentLoginIPAddress = Context.Request.UserHostAddress
            Dim CurrentBrowserInfo = _Login.getBrowserInfo()

            Dim LockAccountDays As Integer = 0
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select passwordpolicyValue from passwordpolicies where passwordpolicyName = 'AccountInactivation'", sqlCon)
                        LockAccountDays = com.ExecuteScalar()
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            Dim dtLoginApproved As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select userid,username from users where loginname =@loginname And status = 1 and approved = 1", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@loginname", LoginNamePassed)
                        objDA.Fill(dtLoginApproved)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using


            If Not dtLoginApproved.Rows.Count > 0 Then
                Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: Invalid Loginname or user not enabled.")
                lblErrors.Text = "Invalid Loginname or user not enabled."
                LoginNamePassed = ""
                txtPassword.Value = ""
                outCaptcha.Text = ""
                lblCaptcha.Text = GenerateCaptcha()
                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
                Exit Sub

            Else

                Dim dtLogin As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("Select u.* , r.RoleTitle, g.GroupName,g.defaultgroupid from [users] u left join User_Role r on u.roleId = r. RoleId 
    Left join Groups g on u.GroupId = g.GroupId where u.loginname =@loginname and u.status = @status", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@loginname", LoginNamePassed)
                            com.Parameters.AddWithValue("@status", 1)
                            objDA.Fill(dtLogin)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dtLogin.Rows.Count > 0 Then

                    Context.Session("chkLogin") = dtLogin.Rows.Item(0).ItemArray(0)
                    Dim Session_id As Guid = Guid.NewGuid()
                    Context.Session("SessionID") = Session_id.ToString()
                    Context.Session("IsLogin") = True
                    Context.Session("LoginName") = dtLogin.Rows(0)("LoginName").ToString
                    Context.Session("UserName") = dtLogin.Rows(0)("UserName").ToString
                    Context.Session("Group") = dtLogin.Rows(0)("GroupName").ToString
                    Context.Session("GroupID") = dtLogin.Rows(0)("GroupId").ToString
                    Context.Session("UserID") = dtLogin.Rows(0)("UserID").ToString
                    Context.Session("UserSuperId") = dtLogin.Rows(0)("SuperID").ToString
                    Context.Session("RoleTitle") = dtLogin.Rows(0)("RoleTitle").ToString
                    Context.Session("PasswordExpiryDate") = dtLogin.Rows(0)("PasswordExpiryDate").ToString
                    Context.Session("PreviousLastLoginIPAddress") = dtLogin.Rows(0)("LastLoginIPAddress").ToString
                    Context.Session("PreviousBrowserInfo") = dtLogin.Rows(0)("LastBrowserInfo").ToString
                    Context.Session("PreviousIsLogin") = dtLogin.Rows(0)("IsLogin").ToString
                    Context.Session("FirstLogin") = dtLogin.Rows(0)("FirstLogin").ToString
                    Context.Session("LastLoginTime") = dtLogin.Rows(0)("LastLoginTime").ToString


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Try
                            Using com As New SqlCommand("Update case_master set userworkingon = @userworkingon where currentuser = @currentuser and userworkingon =1", sqlCon)
                                com.Parameters.AddWithValue("@userworkingon", 0)
                                com.Parameters.AddWithValue("@currentuser", dtLogin.Rows(0)("UserID").ToString)
                                com.ExecuteNonQuery()
                            End Using
                        Finally
                            sqlCon.Close()
                        End Try
                    End Using

                    If Context.Session("LastLoginTime") IsNot "" Then
                        Dim diff = (DateDiff("d", Context.Session("LastLoginTime"), DateTime.Now))
                        If diff >= LockAccountDays Then
                            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                sqlCon.Open()
                                Try
                                    Using com As New SqlCommand("Update users Set Approved = 0  where loginname = @userid ", sqlCon)
                                        com.Parameters.AddWithValue("@userid", LoginNamePassed)
                                        com.ExecuteNonQuery()
                                    End Using
                                Finally
                                    sqlCon.Close()
                                End Try
                            End Using
                            Dim messag = LoginNamePassed & " account is locked because it is not in use from last " & diff & " days."

                            sendLockEmail(ip, LoginNamePassed, messag, dtLogin.Rows(0)("defaultgroupid").ToString)

                            Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: " & messag)
                            Context.Session.Clear()
                            Context.Session.RemoveAll()
                            Context.Session.Abandon()

                            Context.Session("AlreadyOpened") = Nothing
                            Context.Session("LastOpenedPageURL") = Nothing
                            Context.Session("LastURLPageName") = Nothing

                            lblErrors.Text = "Your account is locked because it is not in use from last " & diff & " days."
                            LoginNamePassed = ""
                            txtPassword.Value = ""
                            outCaptcha.Text = ""
                            lblCaptcha.Text = GenerateCaptcha()
                            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
                            Exit Sub
                            'Logout wala call karlo
                        End If
                    End If


                    Dim PasswordExpiryDate As Date = Context.Session("PasswordExpiryDate")
                    Dim PassExpiryDiff = PasswordExpiryDate - DateTime.Now.Date
                    Dim scriptPassExpire = " alert('Your password has been expired');"

                    If PassExpiryDiff.TotalDays <= 0 Then
                        Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: User navigating to change password tab")
                        ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptPassExpire, True)
                        pnlChangePasswordPopUp.Visible = True
                        Exit Sub
                    ElseIf Context.Session("RoleTitle") = "Admin" Or Context.Session("RoleTitle") = "Maker" Or Context.Session("RoleTitle") = "Checker" Then
                        Context.Session("CurrentBrowserInfoSuper") = CurrentBrowserInfo
                        Context.Session("LastLoginIPAddress") = CurrentLoginIPAddress
                        Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: User logged in.")
                        adminLoginFunc(CurrentLoginIPAddress, PassExpiryDiff.TotalDays, CurrentBrowserInfo, ip, LoginNamePassed)
                        Exit Sub
                    ElseIf Context.Session("RoleTitle") = "Supervisor" Then
                        Context.Session("LastLoginIPAddress") = CurrentLoginIPAddress
                        Context.Session("CurrentBrowserInfoSuper") = CurrentBrowserInfo

                        Dim redirct = MaxUsersCheckFunc(ip, LoginNamePassed, dtLogin)
                        If Not redirct = False Then
                            Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: User logged in.")
                            superLoginFunc(CurrentLoginIPAddress, CurrentBrowserInfo, PassExpiryDiff.TotalDays, ip, LoginNamePassed)
                            Exit Sub
                        Else
                            lblErrors.Text = "Login not allowed currently, Maximum users reached."
                            LoginNamePassed = ""
                            txtPassword.Value = ""
                            outCaptcha.Text = ""
                            lblCaptcha.Text = GenerateCaptcha()
                            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
                            Exit Sub
                        End If

                    ElseIf Context.Session("RoleTitle") = "Agent" Then
                        Dim redirct = _Login.MaxUsersCheckFunc(ip, LoginNamePassed, dtLogin)
                        If Not redirct = False Then
                            Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: User logged in.")

                            'Directory.CreateDirectory(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTemp/" & Context.Session("UserID"))
                            'Directory.CreateDirectory(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTempETD/" & Context.Session("UserID"))

                            '_Login.DeleteFilesFromFolder(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTemp/" & Context.Session("UserID"))
                            '_Login.DeleteFilesFromFolder(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTempETD/" & Context.Session("UserID"))

                            If (Context.Session("PreviousIsLogin") = False) Or ((Context.Session("PreviousIsLogin") = True) And (Context.Session("PreviousLastLoginIPAddress") = CurrentLoginIPAddress) And (Context.Session("PreviousBrowserInfo") = CurrentBrowserInfo)) Then

                                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                    sqlCon.Open()
                                    Try
                                        Using com As New SqlCommand("Update users set islogin = @islogin,LastLoginTime=@LastLoginTime , LastLoginIPAddress = @LastLoginIPAddress,LastBrowserInfo =@CurrentBrowserInfo where userid = @userid ", sqlCon)
                                            com.Parameters.AddWithValue("@LastLoginTime", DateTime.Now)
                                            com.Parameters.AddWithValue("@islogin", 1)
                                            com.Parameters.AddWithValue("@LastLoginIPAddress", CurrentLoginIPAddress)
                                            com.Parameters.AddWithValue("@CurrentBrowserInfo", CurrentBrowserInfo)
                                            com.Parameters.AddWithValue("@userid", Context.Session("UserID"))
                                            com.ExecuteNonQuery()
                                        End Using
                                    Finally
                                        sqlCon.Close()
                                    End Try
                                End Using

                                Dim dtactivity As New DataTable
                                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                    sqlCon.Open()
                                    Using com As New SqlCommand("select top 1 activity,DATEDIFF(SECOND,activitytime,getdate()) as timedifference from agent_activity_log where userid = @UserId order by activitytime desc", sqlCon)
                                        Dim objDA As New SqlDataAdapter
                                        objDA.SelectCommand = com
                                        com.Parameters.AddWithValue("@UserId", Context.Session("UserID"))
                                        objDA.Fill(dtactivity)
                                    End Using
                                    sqlCon.Close()
                                    sqlCon.Dispose()
                                End Using
                                If Not dtactivity(0) Is Nothing Then
                                    If Not dtactivity(0)("activity") = "Logout" Then
                                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                            sqlCon.Open()
                                            Using com As New SqlCommand("Insert into agent_activity_log (UserId,ActivityTime,Activity,Duration,PreviousState) values(@UserId,@dt,@act,@dur,@prev) ", sqlCon)
                                                com.Parameters.AddWithValue("@UserId", Context.Session("UserID"))
                                                com.Parameters.AddWithValue("@dt", DateTime.Now.ToString())
                                                com.Parameters.AddWithValue("@act", "Logout")
                                                com.Parameters.AddWithValue("@dur", dtactivity(0)("timedifference"))
                                                com.Parameters.AddWithValue("@prev", dtactivity(0)("activity"))
                                                com.ExecuteNonQuery()
                                            End Using
                                            sqlCon.Close()
                                            sqlCon.Dispose()
                                        End Using
                                    End If
                                End If

                                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                    sqlCon.Open()
                                    Try
                                        Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)
                                            com.Parameters.AddWithValue("@UserId", Context.Session("UserID"))
                                            com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                                            com.Parameters.AddWithValue("@Activity", "Login")
                                            com.Parameters.AddWithValue("@Duration", 0)
                                            com.Parameters.AddWithValue("@PreviousState", "Logout")
                                            com.ExecuteNonQuery()
                                        End Using
                                    Finally
                                        sqlCon.Close()
                                    End Try
                                End Using

                                Context.Session("PreviousState") = "Login"

                                Context.Session("ActTimeBegin") = DateTime.Now

                                Dim scriptDiff0_5 = "if (confirm('Your password will expire in " & PassExpiryDiff.TotalDays & " day(s)')) { location.assign('Agent_Panel/NotReady.aspx'); }"

                                If PassExpiryDiff.TotalDays <= 5 AndAlso PassExpiryDiff.TotalDays > 0 Then
                                    Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Agent navigating to NotReady page")
                                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptDiff0_5, True)
                                    'Return "Your Password will expire soon"
                                ElseIf PassExpiryDiff.TotalDays > 5 Then
                                    Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login ByPass: Agent navigating to NotReady page")

                                    Response.Redirect("Agent_Panel/NotReady.aspx", False)
                                End If

                            Else
                                'Dim scriptInvalidIP = "alert('" + LoginName + " is login from different station. Contact your administrator.');"
                                Logger.logActivity(LoginNamePassed, "Login", "LoginByPass", "Login attempt from different station")
                                'ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptInvalidIP, True)
                                lblErrors.Text = LoginNamePassed & " is login from different station. Contact your administrator."
                                LoginNamePassed = ""
                                txtPassword.Value = ""
                                outCaptcha.Text = ""
                                lblCaptcha.Text = GenerateCaptcha()
                                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
                                Exit Sub
                            End If
                        Else
                            lblErrors.Text = "Login Not allowed currently, Maximum users reached."
                            LoginNamePassed = ""
                            txtPassword.Value = ""
                            outCaptcha.Text = ""
                            lblCaptcha.Text = GenerateCaptcha()
                            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
                            Exit Sub
                        End If
                    End If




                End If

            End If



        Catch ex As Exception
            If Not ex.Message = "Thread was being aborted." Then

                Logger.catchFunc("", "Login", "LoginByPass", ex)
                lblErrors.Text = "Exception: " & ex.Message
                LoginNamePassed = ""
                txtPassword.Value = ""
                outCaptcha.Text = ""
                lblCaptcha.Text = GenerateCaptcha()
                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
            End If
        End Try
    End Sub

    'Protected Sub btnLogin_Click(sender As Object, e As EventArgs)

    '    Try
    '        RegenerateSessionID()
    '        Dim ip = Request.ServerVariables("REMOTE_HOST")
    '        Dim _Login As New Login()
    '        Dim CurrentLoginIPAddress = Request.UserHostAddress
    '        Dim CurrentBrowserInfo = _Login.getBrowserInfo()

    '        If _ShowCaptcha = "1" Then
    '            If outCaptcha.Text = String.Empty Then

    '                lblErrors.Text = "Please provide a valid image text."
    '                txtLoginName.Value = ""
    '                txtPassword.Value = ""
    '                outCaptcha.Text = ""
    '                lblCaptcha.Text = GenerateCaptcha()
    '                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                Exit Sub
    '            End If

    '            If randomVariable1.Value IsNot Nothing Then
    '                Dim ranVar1 = randomVariable1.Value
    '                ranVar1 = _ClsEncryption.DecryptData(ranVar1)
    '                If Not outCaptcha.Text = ranVar1 Then
    '                    lblErrors.Text = "Please provide a valid image text."
    '                    txtLoginName.Value = ""
    '                    txtPassword.Value = ""
    '                    outCaptcha.Text = ""
    '                    lblCaptcha.Text = GenerateCaptcha()
    '                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                    Exit Sub
    '                End If
    '            End If

    '        End If

    '        Dim dtPasswordPolicies As New DataTable()
    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("select passwordpolicyName,passwordpolicyValue from passwordpolicies where passwordpolicyName in ('AccountInactivation','RateLimit')", sqlCon)
    '                    Dim objDA As New SqlDataAdapter
    '                    objDA.SelectCommand = com
    '                    objDA.Fill(dtPasswordPolicies)
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using

    '        Dim passwordPolicyAttemptCounter As Integer = 0
    '        Dim LockAccountDays As Integer = 0
    '        If dtPasswordPolicies.Rows.Count > 0 Then
    '            For q = 0 To dtPasswordPolicies.Rows.Count - 1
    '                If dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "accountinactivation" Then
    '                    LockAccountDays = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
    '                ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "ratelimit" Then
    '                    passwordPolicyAttemptCounter = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
    '                End If
    '            Next
    '        End If

    '        Dim dtLoginEnabled As New DataTable
    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("select userid,username,LoginAttemptsDone from users where loginname =@loginname And status = 1 and approved = 1", sqlCon)
    '                    Dim objDA As New SqlDataAdapter
    '                    objDA.SelectCommand = com
    '                    com.Parameters.AddWithValue("@loginname", txtLoginName.Value)
    '                    objDA.Fill(dtLoginEnabled)
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using


    '        If Not dtLoginEnabled.Rows.Count > 0 Then
    '            Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User Authentication: Invalid Loginname / user not enabled or locked")
    '            lblErrors.Text = "Invalid Username/Password"
    '            txtLoginName.Value = ""
    '            txtPassword.Value = ""
    '            outCaptcha.Text = ""
    '            lblCaptcha.Text = GenerateCaptcha()
    '            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '            Exit Sub
    '        Else

    '            If lblCounter.Text = "0" Then
    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Try
    '                        Using com As New SqlCommand("Update users set LoginAttemptsDone = @invalidAttempts where loginname = @loginname", sqlCon)
    '                            com.Parameters.AddWithValue("@invalidAttempts", 0)
    '                            com.Parameters.AddWithValue("@loginname", txtLoginName.Value)
    '                            com.ExecuteNonQuery()
    '                        End Using
    '                    Finally
    '                        sqlCon.Close()
    '                    End Try
    '                End Using
    '                lblCounter.Text = "1"
    '            End If

    '        End If

    '        Dim UserPassword As String
    '        UserPassword = _ClsEncryption.EncryptData(txtPassword.Value)

    '        Dim dtLogin As New DataTable
    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("Select u.* , r.RoleTitle, g.GroupName,g.defaultgroupid from [users] u left join User_Role r on u.roleId = r. RoleId 
    'Left join Groups g on u.GroupId = g.GroupId where u.loginname =@loginname AND u.password = @password and u.status = @status", sqlCon)
    '                    Dim objDA As New SqlDataAdapter
    '                    objDA.SelectCommand = com
    '                    com.Parameters.AddWithValue("@loginname", txtLoginName.Value)
    '                    com.Parameters.AddWithValue("@password", UserPassword)
    '                    com.Parameters.AddWithValue("@status", 1)
    '                    objDA.Fill(dtLogin)
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using

    '        If dtLogin.Rows.Count > 0 Then

    '            Session("chkLogin") = dtLogin.Rows.Item(0).ItemArray(0)
    '            Dim Session_id As Guid = Guid.NewGuid()
    '            Session("SessionID") = Session_id.ToString()
    '            Session("IsLogin") = True
    '            Session("LoginName") = dtLogin.Rows(0)("LoginName").ToString
    '            Session("UserName") = dtLogin.Rows(0)("UserName").ToString
    '            Session("Group") = dtLogin.Rows(0)("GroupName").ToString
    '            Session("GroupID") = dtLogin.Rows(0)("GroupId").ToString
    '            Session("UserID") = dtLogin.Rows(0)("UserID").ToString
    '            Session("UserSuperId") = dtLogin.Rows(0)("SuperID").ToString
    '            Session("RoleTitle") = dtLogin.Rows(0)("RoleTitle").ToString
    '            Session("PasswordExpiryDate") = dtLogin.Rows(0)("PasswordExpiryDate").ToString
    '            Session("PreviousLastLoginIPAddress") = dtLogin.Rows(0)("LastLoginIPAddress").ToString
    '            Session("PreviousBrowserInfo") = dtLogin.Rows(0)("LastBrowserInfo").ToString
    '            Session("PreviousIsLogin") = dtLogin.Rows(0)("IsLogin").ToString
    '            Session("FirstLogin") = dtLogin.Rows(0)("FirstLogin").ToString
    '            Session("LastLoginTime") = dtLogin.Rows(0)("LastLoginTime").ToString

    '            Dim bool1 As Boolean = False
    '            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                sqlCon.Open()
    '                Try
    '                    Using com As New SqlCommand("Update case_master set userworkingon = 0 where currentuser = @currentuser and userworkingon =1", sqlCon)
    '                        com.Parameters.AddWithValue("@currentuser", dtLogin.Rows(0)("UserID").ToString)
    '                        bool1 = com.ExecuteNonQuery()
    '                    End Using
    '                Finally
    '                    sqlCon.Close()
    '                End Try
    '            End Using

    '            If Session("LastLoginTime") IsNot "" Then
    '                Dim diff = (DateDiff("d", Session("LastLoginTime"), DateTime.Now))
    '                If diff >= LockAccountDays Then
    '                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                        sqlCon.Open()
    '                        Try
    '                            Using com As New SqlCommand("Update users Set Approved = 0  where loginname = @userid ", sqlCon)
    '                                com.Parameters.AddWithValue("@userid", txtLoginName.Value)
    '                                com.ExecuteNonQuery()
    '                            End Using
    '                        Finally
    '                            sqlCon.Close()
    '                        End Try
    '                    End Using
    '                    Dim messag = txtLoginName.Value & " account is locked because it is not in use from last " & diff & " days."

    '                    sendLockEmail(ip, txtLoginName.Value, messag, dtLogin.Rows(0)("defaultgroupid").ToString)

    '                    Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", messag)
    '                    Session.Clear()
    '                    Session.RemoveAll()
    '                    Session.Abandon()

    '                    Session("AlreadyOpened") = Nothing
    '                    Session("LastOpenedPageURL") = Nothing
    '                    Session("LastURLPageName") = Nothing

    '                    lblErrors.Text = "Your account is locked because it is not in use from last " & diff & " days."
    '                    txtLoginName.Value = ""
    '                    txtPassword.Value = ""
    '                    outCaptcha.Text = ""
    '                    lblCaptcha.Text = GenerateCaptcha()
    '                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                    Exit Sub
    '                    'Logout wala call karlo
    '                End If
    '            End If

    '            If Session("FirstLogin") IsNot "" Then
    '                If Session("FirstLogin") = False Then

    '                    Dim PasswordExpiryDate As Date = Session("PasswordExpiryDate")
    '                    Dim diff = PasswordExpiryDate - DateTime.Now.Date
    '                    Dim scriptPassExpire = " alert('Your password has been expired');"

    '                    If diff.TotalDays <= 0 Then
    '                        Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User navigating to change password tab")
    '                        'Return "User navigating to change password tab"
    '                        ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptPassExpire, True)
    '                        pnlChangePasswordPopUp.Visible = True
    '                        Exit Sub
    '                    ElseIf Session("RoleTitle") = "Admin" Or Session("RoleTitle") = "Maker" Or Session("RoleTitle") = "Checker" Then
    '                        Session("CurrentBrowserInfoSuper") = CurrentBrowserInfo
    '                        Session("LastLoginIPAddress") = CurrentLoginIPAddress
    '                        Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User logged in.")
    '                        adminLoginFunc(CurrentLoginIPAddress, diff, CurrentBrowserInfo, ip, txtLoginName.Value)
    '                        Exit Sub
    '                    ElseIf Session("RoleTitle") = "Supervisor" Then
    '                        Session("LastLoginIPAddress") = CurrentLoginIPAddress
    '                        Session("CurrentBrowserInfoSuper") = CurrentBrowserInfo

    '                        Dim redirct = MaxUsersCheckFunc(ip, txtLoginName.Value, dtLogin)
    '                        If Not redirct = False Then
    '                            Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User logged in.")
    '                            superLoginFunc(CurrentLoginIPAddress, CurrentBrowserInfo, diff, ip, txtLoginName.Value)
    '                            Exit Sub
    '                        Else
    '                            lblErrors.Text = "Login not allowed currently, Maximum users reached."
    '                            txtLoginName.Value = ""
    '                            txtPassword.Value = ""
    '                            outCaptcha.Text = ""
    '                            lblCaptcha.Text = GenerateCaptcha()
    '                            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                            Exit Sub
    '                        End If

    '                    ElseIf Session("RoleTitle") = "Agent" Then
    '                        Dim redirct = _Login.MaxUsersCheckFunc(ip, txtLoginName.Value, dtLogin)
    '                        If Not redirct = False Then
    '                            Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User logged in.")

    '                            Directory.CreateDirectory(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTemp/" & Session("UserID"))
    '                            Directory.CreateDirectory(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTempETD/" & Session("UserID"))

    '                            _Login.DeleteFilesFromFolder(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTemp/" & Session("UserID"))
    '                            _Login.DeleteFilesFromFolder(HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTempETD/" & Session("UserID"))

    '                            If (Session("PreviousIsLogin") = False) Or ((Session("PreviousIsLogin") = True) And (Session("PreviousLastLoginIPAddress") = CurrentLoginIPAddress) And (Session("PreviousBrowserInfo") = CurrentBrowserInfo)) Then

    '                                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                                    sqlCon.Open()
    '                                    Try
    '                                        Using com As New SqlCommand("Update users set islogin = @islogin,LastLoginTime=@LastLoginTime , LastLoginIPAddress = @LastLoginIPAddress,LastBrowserInfo =@CurrentBrowserInfo where userid = @userid ", sqlCon)
    '                                            com.Parameters.AddWithValue("@LastLoginTime", DateTime.Now)
    '                                            com.Parameters.AddWithValue("@islogin", 1)
    '                                            com.Parameters.AddWithValue("@LastLoginIPAddress", CurrentLoginIPAddress)
    '                                            com.Parameters.AddWithValue("@CurrentBrowserInfo", CurrentBrowserInfo)
    '                                            com.Parameters.AddWithValue("@userid", Session("UserID"))
    '                                            com.ExecuteNonQuery()
    '                                        End Using
    '                                    Finally
    '                                        sqlCon.Close()
    '                                    End Try
    '                                End Using

    '                                Dim dtactivity As New DataTable
    '                                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                                    sqlCon.Open()
    '                                    Using com As New SqlCommand("select top 1 activity,DATEDIFF(SECOND,activitytime,getdate()) as timedifference from agent_activity_log where userid = @UserId order by activitytime desc", sqlCon)
    '                                        Dim objDA As New SqlDataAdapter
    '                                        objDA.SelectCommand = com
    '                                        com.Parameters.AddWithValue("@UserId", Session("UserID"))
    '                                        objDA.Fill(dtactivity)
    '                                    End Using
    '                                    sqlCon.Close()
    '                                    sqlCon.Dispose()
    '                                End Using
    '                                If Not dtactivity(0) Is Nothing Then
    '                                    If Not dtactivity(0)("activity") = "Logout" Then
    '                                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                                            sqlCon.Open()
    '                                            Using com As New SqlCommand("Insert into agent_activity_log (UserId,ActivityTime,Activity,Duration,PreviousState) values(@UserId,@dt,@act,@dur,@prev) ", sqlCon)
    '                                                com.Parameters.AddWithValue("@UserId", Session("UserID"))
    '                                                com.Parameters.AddWithValue("@dt", DateTime.Now.ToString())
    '                                                com.Parameters.AddWithValue("@act", "Logout")
    '                                                com.Parameters.AddWithValue("@dur", dtactivity(0)("timedifference"))
    '                                                com.Parameters.AddWithValue("@prev", dtactivity(0)("activity"))
    '                                                com.ExecuteNonQuery()
    '                                            End Using
    '                                            sqlCon.Close()
    '                                            sqlCon.Dispose()
    '                                        End Using
    '                                    End If
    '                                End If

    '                                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                                    sqlCon.Open()
    '                                    Try
    '                                        Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)
    '                                            com.Parameters.AddWithValue("@UserId", Session("UserID"))
    '                                            com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
    '                                            com.Parameters.AddWithValue("@Activity", "Login")
    '                                            com.Parameters.AddWithValue("@Duration", 0)
    '                                            com.Parameters.AddWithValue("@PreviousState", "Logout")
    '                                            com.ExecuteNonQuery()
    '                                        End Using
    '                                    Finally
    '                                        sqlCon.Close()
    '                                    End Try
    '                                End Using

    '                                Session("PreviousState") = "Login"

    '                                Session("ActTimeBegin") = DateTime.Now

    '                                Dim scriptDiff0_5 = "if (confirm('Your password will expire in " & diff.TotalDays & " day(s)')) { location.assign('Agent_Panel/NotReady.aspx'); }"

    '                                If diff.TotalDays <= 5 AndAlso diff.TotalDays > 0 Then
    '                                    Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "Agent navigating to NotReady page")
    '                                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptDiff0_5, True)
    '                                    'Return "Your Password will expire soon"
    '                                ElseIf diff.TotalDays > 5 Then
    '                                    Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "Agent navigating to NotReady page")

    '                                    Response.Redirect("Agent_Panel/NotReady.aspx", False)
    '                                End If

    '                            Else
    '                                'Dim scriptInvalidIP = "alert('" + LoginName + " is login from different station. Contact your administrator.');"
    '                                Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "Login attempt from different station")
    '                                'ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptInvalidIP, True)
    '                                lblErrors.Text = txtLoginName.Value & " is login from different station. Contact your administrator."
    '                                txtLoginName.Value = ""
    '                                txtPassword.Value = ""
    '                                outCaptcha.Text = ""
    '                                lblCaptcha.Text = GenerateCaptcha()
    '                                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                                Exit Sub
    '                            End If
    '                        Else
    '                            lblErrors.Text = "Login Not allowed currently, Maximum users reached."
    '                            txtLoginName.Value = ""
    '                            txtPassword.Value = ""
    '                            outCaptcha.Text = ""
    '                            lblCaptcha.Text = GenerateCaptcha()
    '                            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                            Exit Sub
    '                        End If
    '                    End If
    '                Else
    '                    Dim scriptDiff0 = "alert('You are logging first time. Kindly change your password');"
    '                    Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User navigating to change password tab to False First Login Bit")
    '                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptDiff0, True)
    '                    pnlChangePasswordPopUp.Visible = True
    '                    Exit Sub
    '                    'Return "User navigating to change password tab to False First Login Bit"
    '                End If
    '            Else
    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Try
    '                        Using com As New SqlCommand("Update users set FirstLogin = 1  where userid = @userid ", sqlCon)
    '                            com.Parameters.AddWithValue("@userid", Session("UserID"))
    '                            com.ExecuteNonQuery()
    '                        End Using
    '                    Finally
    '                        sqlCon.Close()
    '                    End Try
    '                End Using
    '                Dim scriptDiff0 = "alert('You are logging first time. Kindly change your password');"
    '                Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User navigating to change password tab to False First Login Bit")
    '                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptDiff0, True)
    '                pnlChangePasswordPopUp.Visible = True
    '                Exit Sub
    '            End If
    '        Else
    '            Dim invalidAttempts As Integer = 0
    '            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                sqlCon.Open()
    '                Using com As New SqlCommand("Select LoginAttemptsDone from Users where loginname = @loginname", sqlCon)
    '                    com.Parameters.AddWithValue("@loginname", txtLoginName.Value)
    '                    invalidAttempts = com.ExecuteScalar()
    '                End Using
    '                sqlCon.Close()
    '            End Using

    '            If invalidAttempts >= passwordPolicyAttemptCounter Then

    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Try
    '                        Using com As New SqlCommand("Update users set Approved = 0  where loginname = @loginname ", sqlCon)
    '                            com.Parameters.AddWithValue("@loginname", txtLoginName.Value)
    '                            com.ExecuteNonQuery()
    '                        End Using
    '                    Finally
    '                        sqlCon.Close()
    '                    End Try
    '                End Using
    '                Dim messag = "Account Lock b/c of Invalid Password Attempts"
    '                Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User Authentication: Account Lock b/c of Invalid Password Attempts")
    '                Dim dtt = New DataTable()
    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Try
    '                        Using com As New SqlCommand("select u.groupid as groupid, g.defaultgroupid as defaultgroupid from [users] u left join groups g on u.groupid= g.groupid where u.LoginName =@loginame", sqlCon)
    '                            Dim objDA As New SqlDataAdapter
    '                            objDA.SelectCommand = com
    '                            com.Parameters.AddWithValue("@loginame", txtLoginName.Value)
    '                            com.Parameters.AddWithValue("@status", 1)
    '                            com.Parameters.AddWithValue("@approved", 1)
    '                            objDA.Fill(dtt)

    '                        End Using
    '                    Finally
    '                        sqlCon.Close()
    '                    End Try
    '                End Using


    '                sendLockEmail(ip, txtLoginName.Value, messag, dtt.Rows(0)("defaultgroupid").ToString)
    '                Session.Clear()
    '                Session.RemoveAll()
    '                Session.Abandon()

    '                Session("AlreadyOpened") = Nothing
    '                Session("LastOpenedPageURL") = Nothing
    '                Session("LastURLPageName") = Nothing

    '                lblErrors.Text = "Account is locked"
    '                txtLoginName.Value = ""
    '                txtPassword.Value = ""
    '                outCaptcha.Text = ""
    '                lblCaptcha.Text = GenerateCaptcha()
    '                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                Exit Sub
    '                'Logout call
    '            Else
    '                invalidAttempts += 1
    '                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                    sqlCon.Open()
    '                    Try
    '                        Using com As New SqlCommand("Update users set LoginAttemptsDone = @invalidAttempts where loginname = @loginname", sqlCon)
    '                            com.Parameters.AddWithValue("@invalidAttempts", invalidAttempts)
    '                            com.Parameters.AddWithValue("@loginname", txtLoginName.Value)
    '                            com.ExecuteNonQuery()
    '                        End Using
    '                    Finally
    '                        sqlCon.Close()
    '                    End Try
    '                End Using

    '                Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User Authentication: Invalid Password - Attempt No:" & invalidAttempts)
    '                lblErrors.Text = "Invalid Username/Password"
    '                txtLoginName.Value = ""
    '                txtPassword.Value = ""
    '                outCaptcha.Text = ""
    '                lblCaptcha.Text = GenerateCaptcha()
    '                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '                Exit Sub
    '            End If


    '        End If



    '    Catch ex As Exception
    '        If Not ex.Message = "Thread was being aborted." Then

    '            Logger.catchFunc("", "Login", "btnLogin", ex)
    '            lblErrors.Text = "Exception: " & ex.Message
    '            txtLoginName.Value = ""
    '            txtPassword.Value = ""
    '            outCaptcha.Text = ""
    '            lblCaptcha.Text = GenerateCaptcha()
    '            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    '        End If
    '    End Try
    'End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        Try
            RegenerateSessionID()

            Dim loginName As String = txtLoginName.Value
            Dim password As String = txtPassword.Value
            Dim ip As String = Request.ServerVariables("REMOTE_HOST")
            Dim currentLoginIPAddress As String = Request.UserHostAddress
            Dim currentBrowserInfo As String = New Login().getBrowserInfo()

            If _ShowCaptcha = "1" AndAlso Not ValidateCaptcha() Then Exit Sub

            Dim dtPP As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select passwordpolicyName,passwordpolicyValue from passwordpolicies where passwordpolicyName in ('AccountInactivation','RateLimit')", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    objDA.Fill(dtPP)
                End Using
            End Using

            Dim passwordPolicyAttemptCounter As Integer = 0, LockAccountDays As Integer = 0
            If dtPP.Rows.Count > 0 Then
                For q = 0 To dtPP.Rows.Count - 1
                    If dtPP.Rows(q)("passwordpolicyName").ToString().ToLower() = "accountinactivation" Then
                        LockAccountDays = dtPP.Rows(q)("passwordpolicyValue").ToString()
                    ElseIf dtPP.Rows(q)("passwordpolicyName").ToString().ToLower() = "ratelimit" Then
                        passwordPolicyAttemptCounter = dtPP.Rows(q)("passwordpolicyValue").ToString()
                    End If
                Next
            End If

            'Dim dtEnabled As DataTable = GetUserLoginDetails(loginName)
            'If dtEnabled.Rows.Count = 0 Then
            '    HandleInvalidLogin("Invalid Username/Password")
            '    Exit Sub
            'End If

            If lblCounter.Text = "0" Then
                ResetLoginAttempts(loginName)
                lblCounter.Text = "1"
            End If

            Dim encryptedPassword As String = _ClsEncryption.EncryptData(password)

            Dim dtLogin As DataTable = GetUserData(loginName, encryptedPassword)
            If dtLogin.Rows.Count = 0 Then
                HandleFailedLoginAttempt(loginName, passwordPolicyAttemptCounter)
                Exit Sub
            End If
            Dim isApproved As Boolean = Convert.ToBoolean(dtLogin.Rows(0)("approved"))
            Dim isActive As Boolean = Convert.ToBoolean(dtLogin.Rows(0)("status"))

            If isActive = False Then
                HandleError("User is inactive")
                Exit Sub
            End If

            If isApproved = False Then
                HandleError("Account is locked")
                Exit Sub
            End If
            ProcessSuccessfulLogin(dtLogin, currentLoginIPAddress, currentBrowserInfo, LockAccountDays, ip)

        Catch ex As Exception
            If Not ex.Message.Contains("Thread was being aborted.") Then
                Logger.catchFunc("", "Login", "btnLogin", ex)
                HandleError("Exception: " & ex.Message)
            End If
        End Try
    End Sub

    Private Function ValidateCaptcha() As Boolean
        If String.IsNullOrEmpty(outCaptcha.Text) OrElse
       (randomVariable1.Value IsNot Nothing AndAlso _ClsEncryption.DecryptData(randomVariable1.Value) <> outCaptcha.Text) Then
            HandleError("Please provide a valid image text.")
            Return False
        End If
        Return True
    End Function

    Private Function GetUserLoginDetails(loginName As String) As DataTable
        Dim dt As New DataTable()

        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("SELECT userid, username, LoginAttemptsDone FROM users WHERE loginname = @loginname AND status = 1 AND approved = 1", sqlCon)
                com.Parameters.AddWithValue("@loginname", loginName)
                Dim objDA As New SqlDataAdapter(com)
                objDA.Fill(dt)
            End Using
        End Using

        Return dt
    End Function

    Private Sub HandleInvalidLogin(errorMessage As String)
        Logger.logActivity(txtLoginName.Value, "Login", "btnLogin", "User Authentication: " & errorMessage)

        lblErrors.Text = errorMessage
        txtLoginName.Value = ""
        txtPassword.Value = ""
        outCaptcha.Text = ""
        lblCaptcha.Text = GenerateCaptcha()

        ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "splashFunc()", True)
    End Sub

    Private Sub ResetLoginAttempts(loginName As String)
        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE users SET LoginAttemptsDone = 0 WHERE loginname = @loginname", sqlCon)
                com.Parameters.AddWithValue("@loginname", loginName)
                com.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Function GetUserData(loginName As String, password As String) As DataTable
        Dim dt As New DataTable()

        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("SELECT u.*, r.RoleTitle, g.GroupName, g.defaultgroupid 
                                     FROM users u 
                                     LEFT JOIN User_Role r ON u.roleId = r.RoleId 
                                     LEFT JOIN Groups g ON u.GroupId = g.GroupId 
                                     WHERE u.loginname = @loginname AND u.password = @password AND u.status = 1", sqlCon)
                com.Parameters.AddWithValue("@loginname", loginName)
                com.Parameters.AddWithValue("@password", password)
                Dim objDA As New SqlDataAdapter(com)
                objDA.Fill(dt)
            End Using
        End Using

        Return dt
    End Function

    Private Sub HandleFailedLoginAttempt(loginName As String, maxAttempts As Integer)
        Dim invalidAttempts As Integer
        Dim isApproved As Boolean = True

        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("SELECT LoginAttemptsDone, Approved FROM Users WHERE loginname = @loginname", sqlCon)
                com.Parameters.AddWithValue("@loginname", loginName)
                Using reader As SqlDataReader = com.ExecuteReader()
                    If reader.Read() Then
                        invalidAttempts = Convert.ToInt32(reader("LoginAttemptsDone"))
                        isApproved = Convert.ToBoolean(reader("Approved"))
                    End If
                End Using
            End Using
        End Using

        If isApproved = False Then
            Logger.logActivity(loginName, "Login", "btnLogin", "Login attempt on locked account")
            HandleError("Account is locked")
        End If

        invalidAttempts += 1

        If invalidAttempts >= maxAttempts Then
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE users SET Approved = 0 WHERE loginname = @loginname", sqlCon)
                    com.Parameters.AddWithValue("@loginname", loginName)
                    com.ExecuteNonQuery()
                End Using
            End Using

            Logger.logActivity(loginName, "Login", "btnLogin", "User Authentication: Account Locked due to Invalid Password Attempts")
            HandleError("Account is locked")
        Else
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE users SET LoginAttemptsDone = @invalidAttempts WHERE loginname = @loginname", sqlCon)
                    com.Parameters.AddWithValue("@invalidAttempts", invalidAttempts)
                    com.Parameters.AddWithValue("@loginname", loginName)
                    com.ExecuteNonQuery()
                End Using
            End Using

            Logger.logActivity(loginName, "Login", "btnLogin", $"Invalid Password - Attempt No: {invalidAttempts}")
            HandleError("Invalid Username/Password")
        End If
    End Sub



    Private Sub ProcessSuccessfulLogin(dtLogin As DataTable, currentLoginIPAddress As String, currentBrowserInfo As String, lockAccountDays As Integer, ip As String)

        Dim userRow As DataRow = dtLogin.Rows(0)

        Session("chkLogin") = userRow("UserID").ToString()
        Session("SessionID") = Guid.NewGuid().ToString()
        Session("IsLogin") = True
        Session("LoginName") = userRow("LoginName").ToString()
        Session("UserName") = userRow("UserName").ToString()
        Session("Group") = userRow("GroupName").ToString()
        Session("GroupID") = userRow("GroupId").ToString()
        Session("UserID") = userRow("UserID").ToString()
        Session("UserSuperId") = userRow("SuperID").ToString()
        Session("RoleTitle") = userRow("RoleTitle").ToString()
        Session("PasswordExpiryDate") = userRow("PasswordExpiryDate").ToString()
        Session("PreviousLastLoginIPAddress") = userRow("LastLoginIPAddress").ToString()
        Session("PreviousBrowserInfo") = userRow("LastBrowserInfo").ToString()
        Session("PreviousIsLogin") = userRow("IsLogin").ToString()
        Session("FirstLogin") = userRow("FirstLogin").ToString()
        Session("LastLoginTime") = userRow("LastLoginTime").ToString()

        ' Update userworkingon
        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE case_master SET userworkingon = 0 WHERE currentuser = @currentuser AND userworkingon = 1", sqlCon)
                com.Parameters.AddWithValue("@currentuser", userRow("UserID").ToString())
                com.ExecuteNonQuery()
            End Using
        End Using

        ' Account Lock Check
        If Session("LastLoginTime") IsNot Nothing AndAlso Session("LastLoginTime").ToString() <> "" Then
            Dim diffDays As Integer = DateDiff(DateInterval.Day, Convert.ToDateTime(Session("LastLoginTime")), DateTime.Now)
            If diffDays >= lockAccountDays Then
                LockUserAccount(ip, userRow("LoginName").ToString(), diffDays, userRow("defaultgroupid").ToString())
                Exit Sub
            End If
        End If

        ' Password Expiry Check
        If Session("FirstLogin") IsNot Nothing AndAlso Session("FirstLogin").ToString() <> "" Then
            If Convert.ToBoolean(Session("FirstLogin")) = False Then
                Dim expiryDate As Date = Convert.ToDateTime(Session("PasswordExpiryDate"))
                Dim daysLeft As Integer = (expiryDate - DateTime.Now.Date).Days

                If daysLeft <= 0 Then
                    Logger.logActivity(userRow("LoginName").ToString(), "Login", "btnLogin", "User navigating to change password tab")
                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "alert('Your password has expired');", True)
                    pnlChangePasswordPopUp.Visible = True
                    Exit Sub
                Else
                    ' Handle Login by Role
                    Select Case Session("RoleTitle").ToString()
                        Case "Admin", "Maker", "Checker"
                            Session("CurrentBrowserInfoSuper") = currentBrowserInfo
                            Session("LastLoginIPAddress") = currentLoginIPAddress
                            Logger.logActivity(userRow("LoginName").ToString(), "Login", "btnLogin", "User logged in.")
                            adminLoginFunc(currentLoginIPAddress, daysLeft, currentBrowserInfo, ip, userRow("LoginName").ToString())
                            Exit Sub

                        Case "Supervisor"
                            Session("CurrentBrowserInfoSuper") = currentBrowserInfo
                            Session("LastLoginIPAddress") = currentLoginIPAddress

                            If MaxUsersCheckFunc(ip, userRow("LoginName").ToString(), dtLogin) Then
                                Logger.logActivity(userRow("LoginName").ToString(), "Login", "btnLogin", "Supervisor logged in.")
                                superLoginFunc(currentLoginIPAddress, currentBrowserInfo, daysLeft, ip, userRow("LoginName").ToString())
                                Exit Sub
                            Else
                                HandleError("Login not allowed currently, Maximum users reached.")
                                Exit Sub
                            End If

                        Case "Agent"
                            If MaxUsersCheckFunc(ip, userRow("LoginName").ToString(), dtLogin) Then
                                Logger.logActivity(userRow("LoginName").ToString(), "Login", "btnLogin", "Agent logged in.")
                                agentLoginFunc()
                                Exit Sub
                            Else
                                HandleError("Login not allowed currently, Maximum users reached.")
                                Exit Sub
                            End If
                    End Select
                End If
            Else
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("Update users set FirstLogin = 1  where userid = @userid ", sqlCon)
                            com.Parameters.AddWithValue("@userid", Context.Session("UserID"))
                            com.ExecuteNonQuery()
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using
                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", "alert('You are logging for the first time. Kindly change your password.');", True)
                pnlChangePasswordPopUp.Visible = True
                Exit Sub
            End If

        End If


    End Sub

    Private Sub LockUserAccount(ip As String, loginName As String, daysInactive As Integer, groupId As String)
        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE users SET Approved = 0 WHERE loginname = @loginname", sqlCon)
                com.Parameters.AddWithValue("@loginname", loginName)
                com.ExecuteNonQuery()
            End Using
        End Using

        Dim message As String = $"{loginName} account is locked due to {daysInactive} days of inactivity."
        sendLockEmail(ip, loginName, message, groupId)
        Logger.logActivity(loginName, "Login", "btnLogin", message)

        ' Clear session & show error
        Session.Clear()
        Session.Abandon()
        HandleError("Your account is locked due to inactivity.")
    End Sub

    Private Sub agentLoginFunc()
        Dim userId As String = Session("UserID").ToString()
        Dim basePath As String = HostingEnvironment.ApplicationPhysicalPath & "EmbeddedImagesTemp/"

        Directory.CreateDirectory(basePath & userId)
        Directory.CreateDirectory(basePath & "EmbeddedImagesTempETD/" & userId)

        DeleteFilesFromFolder(basePath & userId)
        DeleteFilesFromFolder(basePath & "EmbeddedImagesTempETD/" & userId)

        UpdateAgentLogin(Session("UserID"), DateTime.Now)

        Dim expiryDays As Integer = (Convert.ToDateTime(Session("PasswordExpiryDate")) - DateTime.Now.Date).Days
        If expiryDays <= 5 AndAlso expiryDays > 0 Then
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", $"if (confirm('Your password will expire in {expiryDays} day(s)')) {{ location.assign('Agent_Panel/NotReady.aspx'); }}", True)
        Else
            Session("PlayLoginSuccess") = True
            Response.Redirect("Agent_Panel/NotReady.aspx", False)
            Context.ApplicationInstance.CompleteRequest()
        End If
    End Sub

    Private Sub UpdateAgentLogin(userId As String, loginTime As DateTime)

        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE users SET islogin = @islogin, LastLoginTime = @LastLoginTime WHERE userid = @userid", sqlCon)
                com.Parameters.AddWithValue("@islogin", 1)
                com.Parameters.AddWithValue("@LastLoginTime", loginTime)
                com.Parameters.AddWithValue("@userid", userId)
                com.ExecuteNonQuery()
            End Using
        End Using

        Dim dtActivity As New DataTable()
        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("SELECT TOP 1 activity, DATEDIFF(SECOND, activitytime, GETDATE()) AS timedifference FROM agent_activity_log WHERE userid = @UserId ORDER BY activitytime DESC", sqlCon)
                com.Parameters.AddWithValue("@UserId", userId)
                Dim objDA As New SqlDataAdapter(com)
                objDA.Fill(dtActivity)
            End Using
        End Using


        If dtActivity.Rows.Count > 0 AndAlso dtActivity.Rows(0)("activity").ToString() <> "Logout" Then
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("INSERT INTO agent_activity_log (UserId, ActivityTime, Activity, Duration, PreviousState) VALUES (@UserId, @dt, @act, @dur, @prev)", sqlCon)
                    com.Parameters.AddWithValue("@UserId", userId)
                    com.Parameters.AddWithValue("@dt", loginTime)
                    com.Parameters.AddWithValue("@act", "Logout")
                    com.Parameters.AddWithValue("@dur", dtActivity.Rows(0)("timedifference"))
                    com.Parameters.AddWithValue("@prev", dtActivity.Rows(0)("activity"))
                    com.ExecuteNonQuery()
                End Using
            End Using
        End If

        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("INSERT INTO agent_activity_log (UserId, ActivityTime, Activity, Duration, PreviousState) VALUES (@UserId, @ActivityTime, @Activity, @Duration, @PreviousState)", sqlCon)
                com.Parameters.AddWithValue("@UserId", userId)
                com.Parameters.AddWithValue("@ActivityTime", loginTime)
                com.Parameters.AddWithValue("@Activity", "Login")
                com.Parameters.AddWithValue("@Duration", 0)
                com.Parameters.AddWithValue("@PreviousState", "Logout")
                com.ExecuteNonQuery()
            End Using
        End Using

        Session("PreviousState") = "Login"
        Session("ActTimeBegin") = loginTime
    End Sub

    Private Sub HandleError(errorMessage As String)
        lblErrors.Text = errorMessage
        txtLoginName.Value = ""
        txtPassword.Value = ""
        outCaptcha.Text = ""
        lblCaptcha.Text = GenerateCaptcha()

        Dim script As String = "
        (function(){
            var audio = document.getElementById('loginFailed');
            if(audio){
                audio.currentTime = 0;
                var playPromise = audio.play();
                if(playPromise !== undefined){
                    playPromise.catch(function(err){
                        console.log('Audio blocked:', err);
                    });
                }
            }
            splashFunc();
        })();"

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "loginFailedAudio", script, True)
    End Sub



    Protected Sub btnVerifyEmailForgot_Click(sender As Object, e As EventArgs)
        Try

            Dim registeredEmail = "", VerifiedUserId = "", _emailID = "", _smtpServerPort = ""
            Dim _smtpServerHost = "", _emailUsername = "", _emailPassword = "", _emailEnableSsl = ""

            Dim dtt = New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select u.useremail as useremail,u.userid as veruserid,u.groupid , g.defaultgroupid as defaultgroupid from [users] u left join groups g on u.groupid= g.groupid where u.Status = @status and u.Approved = @approved and u.LoginName =@loginame", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@loginame", nameTxt.Value)
                        com.Parameters.AddWithValue("@status", 1)
                        com.Parameters.AddWithValue("@approved", 1)
                        objDA.Fill(dtt)

                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            If dtt.Rows.Count > 0 Then
                registeredEmail = dtt.Rows(0)("useremail")
                VerifiedUserId = dtt.Rows(0)("veruserid")

                If registeredEmail = "" Or String.IsNullOrEmpty(registeredEmail) Then
                    Dim script = "if(confirm('Email address not present with your registered information! Kindly contact adminstration.')){location.assign('Login.aspx');}"
                    Logger.logActivity("", "Login", "btnVerifyEmailForgot_Click", "Email address missing")
                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
                    Exit Sub
                End If
            Else
                Dim script = "if(confirm('Provided information do not match with your registered information!!!')){location.assign('Login.aspx');}"
                Logger.logActivity("", "Login", "btnVerifyEmailForgot_Click", "Invalid Information")
                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
                Exit Sub
            End If

            If registeredEmail = emailTxt.Value Then
                Dim dtMailbox As New DataTable()
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select * from mailboxes where status = 1 and groupid = @groupId and channel = @channel", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@groupId", dtt.Rows(0)("defaultgroupid").ToString)
                        com.Parameters.AddWithValue("@channel", "EMAIL")
                        objDA.Fill(dtMailbox)
                    End Using
                    sqlCon.Close()
                End Using

                _emailID = dtMailbox.Rows(0)("EmailId").ToString()
                _emailPassword = dtMailbox.Rows(0)("Password").ToString()

                If ConfigurationManager.AppSettings("IsEncryptionOn") = "1" Then
                    _emailPassword = _ClsEncryption.DecryptData(_emailPassword)
                Else
                    _emailPassword = _emailPassword
                End If
                _emailEnableSsl = dtMailbox.Rows(0)("EnableOutgoingSSL").ToString()
                _smtpServerHost = dtMailbox.Rows(0)("OutgoingServer").ToString()
                _smtpServerPort = dtMailbox.Rows(0)("SmtpPort").ToString()
                _emailUsername = dtMailbox.Rows(0)("EmailUsername").ToString()

                Dim resetPasswordLink = ""
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select settingvalue,SettingName from Settings where settingname = 'resetpasswordlink'", sqlCon)
                        resetPasswordLink = com.ExecuteScalar
                    End Using
                    sqlCon.Close()
                End Using

                Dim sslCheck = ""
                Dim Str As String = "<b>Hello!</b><br/><br/><br/>Hey, Did you forget your password? Click the button to reset it.<br/><br/><br/>"
                Str += "<a href=""" & resetPasswordLink & "?id=" & VerifiedUserId & """ style=""text-align:center; border:thin solid black; padding:6px; background-color:skyblue; color:black; display:block;"">Reset Password</a>"
                Str += "<br/><br/><br/> Thank You.<br/><br/>"

                Dim Smtp_Server As New SmtpClient
                Dim e_mail As New MailMessage()
                Smtp_Server.UseDefaultCredentials = False
                Smtp_Server.Credentials = New Net.NetworkCredential(_emailID.ToString(), _emailPassword.ToString())
                Smtp_Server.Port = Convert.ToInt32(_smtpServerPort)
                Smtp_Server.EnableSsl = sslCheck = _emailEnableSsl
                Smtp_Server.Host = _smtpServerHost

                e_mail = New MailMessage()
                e_mail.From = New MailAddress(_emailID)
                e_mail.To.Add(emailTxt.Value)
                e_mail.Subject = "Forgot Password Request"
                e_mail.IsBodyHtml = True
                e_mail.Body = Str
                Smtp_Server.Send(e_mail)

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlaySuccessAudio", "playAudio('clickSuccess');", True)
                'Dim script = "if(confirm('Follow the link sent via Email to reset password')){location.assign('Login.aspx');}"
                Logger.logActivity("", "Login", "btnVerifyEmailForgot_Click", "Link Sent")
                'ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SuccessPopup", "setTimeout(function(){ if(confirm('Follow the link sent via Email to reset password')){ location.assign('Login.aspx'); } }, 600);", True)
            Else
                'Dim script = "if(confirm('Provided information do not match with your registered information!!!')){location.assign('Login.aspx');}"
                Logger.logActivity("", "Login", "btnVerifyEmailForgot_Click", "Invalid Information")
                'ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayFailAudio", "playAudio('clickFail');", True)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "FailPopup", "setTimeout(function(){ if(confirm('Provided information do not match with your registered information!!!')){ location.assign('Login.aspx'); } }, 600);", True)
            End If

        Catch ex As Exception
            Logger.catchFunc("", "Login", "btnVerifyEmailForgot_Click", ex)

            'Dim script = "if(confirm('" & ex.Message & "')){location.assign('Login.aspx');}"
            'ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayExceptionAudio", "playAudio('clickException');", True)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ExceptionPopup", $"setTimeout(function(){{ if(confirm('{ex.Message.Replace("'", "\'")}')){{ location.assign('Login.aspx'); }} }}, 600);", True)
        End Try
    End Sub


    Protected Sub superLoginFunc(ByVal CurrentLoginIPAddress As String, ByVal CurrentBrowserInfo As String, ByVal daysLeft As Integer, ByVal ip As String, ByVal LoginName As String)

        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE users SET islogin = @islogin, LastLoginTime = @LastLoginTime, LastBrowserInfo = @CurrentBrowserInfo, LastLoginIPAddress = @LastLoginIPAddress WHERE userid = @userid", sqlCon)
                com.Parameters.Add("@LastLoginTime", SqlDbType.DateTime).Value = DateTime.Now
                com.Parameters.Add("@islogin", SqlDbType.Bit).Value = 1
                com.Parameters.Add("@LastLoginIPAddress", SqlDbType.VarChar, 50).Value = CurrentLoginIPAddress
                com.Parameters.Add("@CurrentBrowserInfo", SqlDbType.VarChar, 255).Value = CurrentBrowserInfo
                com.Parameters.Add("@userid", SqlDbType.Int).Value = Session("UserID")
                com.ExecuteNonQuery()
            End Using
        End Using

        Logger.logActivity(LoginName, "Login", "btnLogin_Click", "Supervisor navigating to CasesList")

        If daysLeft <= 5 AndAlso daysLeft > 0 Then
            Dim scriptDiff0_5 = $"if (confirm('Your password will expire in {daysLeft} day(s)')) {{ location.assign('Supervisor_Panel/CasesList.aspx?Items=All&Show=All'); }}"
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", scriptDiff0_5, True)
        ElseIf daysLeft > 5 Then
            'Session("PlayLoginSound") = True
            Session("PlayLoginSuccess") = True
            Response.Redirect("Supervisor_Panel/CasesList.aspx?Items=All", False)
            Context.ApplicationInstance.CompleteRequest()
        End If
    End Sub

    Protected Sub adminLoginFunc(ByVal CurrentLoginIPAddress As String, ByVal diff As Integer, ByVal CurrentBrowserInfo As String, ByVal ip As String, ByVal LoginName As String)

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Try
                Using com As New SqlCommand("Update users set islogin = @islogin ,LastLoginTime=@LastLoginTime,LastBrowserInfo=@CurrentBrowserInfo, LastLoginIPAddress = @LastLoginIPAddress where userid = @userid ", sqlCon)
                    com.Parameters.AddWithValue("@LastLoginTime", DateTime.Now)
                    com.Parameters.AddWithValue("@islogin", 1)
                    com.Parameters.AddWithValue("@LastLoginIPAddress", CurrentLoginIPAddress)
                    com.Parameters.AddWithValue("@CurrentBrowserInfo", CurrentBrowserInfo)
                    com.Parameters.AddWithValue("@userid", HttpContext.Current.Session("UserID"))
                    com.ExecuteNonQuery()
                End Using
            Finally
                sqlCon.Close()
            End Try
        End Using

        If diff > 0 Then
            Logger.logActivity(LoginName, "Login", "btnLogin_Click", "Admin navigating to Groups tab")
            Session("PlayLoginSuccess") = True
            Response.Redirect("Admin_Panel/Groups.aspx", False)
            Context.ApplicationInstance.CompleteRequest()
        End If
    End Sub

    Protected Function getBrowserInfo() As String
        Dim browser = HttpContext.Current.Request.Browser
        Dim a = browser.Browser & " " & browser.ClrVersion.ToString()
        Dim b = HttpContext.Current.Request.UserAgent
        Return b
    End Function

    Protected Sub sendLockEmail(ip As String, txtLoginName As String, Messag As String, defaultgroupid As String)
        Try


            Dim _MailID = "", _MailUserPassword = "", _MailSmtpServerPort = "", _SslConnection = "", _MailServer = "", _MailUsername = "",
                SendLockEmailToAddresses = ""
            Dim dtMailbox As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select top 1 * from mailboxes where status = 1 and groupid = @groupId ", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", defaultgroupid)
                    objDA.Fill(dtMailbox)
                End Using
                sqlCon.Close()
            End Using

            _MailID = dtMailbox.Rows(0)("EmailId").ToString()
            _MailUserPassword = dtMailbox.Rows(0)("Password").ToString()

            _MailUserPassword = _ClsEncryption.DecryptData(_MailUserPassword)

            _SslConnection = dtMailbox.Rows(0)("EnableOutgoingSSL").ToString()
            _MailServer = dtMailbox.Rows(0)("OutgoingServer").ToString()
            _MailSmtpServerPort = dtMailbox.Rows(0)("SmtpPort").ToString()
            _MailUsername = dtMailbox.Rows(0)("EmailUsername").ToString()
            SendLockEmailToAddresses = dtMailbox.Rows(0)("ForwardToAddress").ToString()

            Dim Smtp_Server As New SmtpClient
            Dim e_mail As New MailMessage()
            Smtp_Server.UseDefaultCredentials = False
            Smtp_Server.Credentials = New Net.NetworkCredential(_MailID, _MailUserPassword.ToString())
            Smtp_Server.Port = Convert.ToInt32(_MailSmtpServerPort)
            Smtp_Server.EnableSsl = _SslConnection
            Smtp_Server.Host = _MailServer

            e_mail = New MailMessage()
            e_mail.From = New Net.Mail.MailAddress(_MailID)
            For i = 0 To SendLockEmailToAddresses.Split(";").Count - 1
                e_mail.To.Add(SendLockEmailToAddresses.Split(";")(i))

            Next
            e_mail.Subject = "User Account Locked"
            e_mail.IsBodyHtml = True
            e_mail.Body = "User account locked:<br/><br/><br/>Login name: " & txtLoginName & "<br/>Ip Address: " & ip & "<br/>Message: " & Messag
            Smtp_Server.Send(e_mail)
            Logger.logActivity(txtLoginName, "Login", "sendLockEmail", "Account locked email sent")
        Catch ex As Exception
            Logger.catchFunc(txtLoginName, "Login", "sendLockEmail", ex)
        End Try
    End Sub

    Protected Function MaxUsersCheckFunc(ip As String, loginname As String, DtLogin As DataTable) As Boolean
        Try

            Dim fileReader = File.ReadAllText(HostingEnvironment.ApplicationPhysicalPath & "key.lic")

            If _ClsEncryption.DecryptData(fileReader.Split("|")(0)) = "groups" Then
                Dim CurrentlyLoginUsers = 0, MaxUsersAllowed = 0
                Dim groupInitials As String = DtLogin.Rows(0)("GroupName").substring(0, 3)

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("Select count(userid) as CurrentlyLoginUsers from Users where groupid = @groupid and islogin =1 and roleid != 1", sqlCon)
                            com.Parameters.AddWithValue("@groupid", DtLogin.Rows(0)("GroupId"))
                            CurrentlyLoginUsers = com.ExecuteScalar()
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                'CurrentlyLoginUsers = Convert.ToInt32(dtGroupLoginUsers.Rows(0)("CurrentlyLoginUsers"))
                Logger.logActivity(loginname, "Login", "MaxUsers", "Total logged-in users for " & groupInitials & " before this user are: " & CurrentlyLoginUsers)

                For Each line In fileReader.Split(Environment.NewLine)
                    Dim gname = _ClsEncryption.DecryptData(line.Split("|")(0))
                    If gname = groupInitials.ToLower() Then
                        MaxUsersAllowed = Convert.ToInt32(_ClsEncryption.DecryptData(line.Split("|")(2)))
                        Exit For
                    End If
                Next

                Dim NextLoginUsers = CurrentlyLoginUsers + 1
                If NextLoginUsers > MaxUsersAllowed Then
                    Logger.logActivity(txtLoginName.Value, "Login", "btnLogin_Click", "Login not allowed currently, Maximum users reached.")
                    lblErrors.Text = "Login not allowed currently, Maximum users reached."
                    lblErrors.Visible = True
                    Return False
                Else
                    Logger.logActivity(loginname, "Login", "MaxUsers", "Total logged-in users for " & groupInitials & " after this user are: " & NextLoginUsers)
                    Return True
                End If

            Else

                Dim CurrentlyLoginUsers = 0, MaxUsersAllowed = 0

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("SELECT count(userid) as CurrentlyLoginUsers FROM [Users] where islogin =1 and roleid != 1", sqlCon)
                            CurrentlyLoginUsers = com.ExecuteScalar()
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                Logger.logActivity(loginname, "Login", "MaxUser", "Total logged-in users before this user are: " & CurrentlyLoginUsers)
                MaxUsersAllowed = Convert.ToInt32(_ClsEncryption.DecryptData(fileReader.Split("|")(2)))

                Dim NextLoginUsers = CurrentlyLoginUsers + 1
                If NextLoginUsers > MaxUsersAllowed Then
                    Logger.logActivity(txtLoginName.Value, "Login", "btnLogin_Click", "Login not allowed currently, Maximum users reached.")
                    lblErrors.Text = "Login not allowed currently, Maximum users reached."
                    lblErrors.Visible = True
                    Return False

                Else
                    Logger.logActivity(loginname, "Login", "MaxUser", "Total logged-in users after this user are: " & NextLoginUsers)
                    Return True
                End If
            End If

        Catch ex As Exception
            Logger.logActivity(loginname, "Login", "MaxUsers", ex.Message)
        End Try
        Return Nothing
    End Function

    Sub DeleteFilesFromFolder(Folder As String)
        Try
            If Directory.Exists(Folder) Then
                For Each _file As String In Directory.GetFiles(Folder)
                    File.Delete(_file)
                Next
                For Each _folder As String In Directory.GetDirectories(Folder)

                    DeleteFilesFromFolder(_folder)
                Next

            End If
        Catch ex As Exception
            Logger.catchFunc("", "Login", "DeleteFilesFromFolder", ex)
        End Try
    End Sub
    Protected Sub RegenerateSessionID()
        Dim oHTTPContext As HttpContext = HttpContext.Current

        Dim oSessionIdManager As New SessionIDManager
        Dim sOldId As String = oSessionIdManager.GetSessionID(oHTTPContext)
        Dim sNewId As String = oSessionIdManager.CreateSessionID(oHTTPContext)

        Dim bIsRedir As Boolean = False
        Dim bIsAdd As Boolean = False
        oSessionIdManager.SaveSessionID(oHTTPContext, sNewId, bIsRedir, bIsAdd)

        Dim oAppContext As HttpApplication = HttpContext.Current.ApplicationInstance

        Dim oModules As HttpModuleCollection = oAppContext.Modules

        Dim oSessionStateModule As SessionStateModule =
          DirectCast(oModules.Get("Session"), SessionStateModule)

        Dim oFields() As Reflection.FieldInfo =
          oSessionStateModule.GetType.GetFields(Reflection.BindingFlags.NonPublic Or
                                                Reflection.BindingFlags.Instance)

        Dim oStore As SessionStateStoreProviderBase = Nothing
        Dim oRqIdField As Reflection.FieldInfo = Nothing
        Dim oRqItem As SessionStateStoreData = Nothing
        Dim oRqLockIdField As Reflection.FieldInfo = Nothing
        Dim oRqStateNotFoundField As Reflection.FieldInfo = Nothing

        For Each oField As Reflection.FieldInfo In oFields
            If (oField.Name.Equals("_store")) Then
                oStore = DirectCast(oField.GetValue(oSessionStateModule),
                                    SessionStateStoreProviderBase)
            End If
            If (oField.Name.Equals("_rqId")) Then
                oRqIdField = oField
            End If
            If (oField.Name.Equals("_rqLockId")) Then
                oRqLockIdField = oField
            End If
            If (oField.Name.Equals("_rqSessionStateNotFound")) Then
                oRqStateNotFoundField = oField
            End If
            If (oField.Name.Equals("_rqItem")) Then
                oRqItem = DirectCast(oField.GetValue(oSessionStateModule),
                                     SessionStateStoreData)
            End If
        Next

        If oStore IsNot Nothing Then

            Dim oLockId As Object = Nothing

            If oRqLockIdField IsNot Nothing Then
                oLockId = oRqLockIdField.GetValue(oSessionStateModule)
            End If

            If (oLockId IsNot Nothing) And (Not String.IsNullOrEmpty(sOldId)) Then
                oStore.ReleaseItemExclusive(oHTTPContext, sOldId, oLockId)
                oStore.RemoveItem(oHTTPContext, sOldId, oLockId, oRqItem)
            End If

            oRqStateNotFoundField.SetValue(oSessionStateModule, True)
            oRqIdField.SetValue(oSessionStateModule, sNewId)

        End If
    End Sub

    Private Function GenerateCaptcha() As String
        Try
            Dim bmap As Bitmap = New Bitmap(118, 50)
            Dim grfs As Graphics = Graphics.FromImage(bmap)
            grfs.Clear(Color.White)
            Dim rnd As Random = New Random()
            grfs.DrawLine(Pens.Black, rnd.[Next](0, 50), rnd.[Next](10, 30), rnd.[Next](0, 200), rnd.[Next](0, 50))
            grfs.DrawRectangle(Pens.Blue, rnd.[Next](0, 20), rnd.[Next](0, 20), rnd.[Next](50, 80), rnd.[Next](0, 20))
            grfs.DrawLine(Pens.Red, rnd.[Next](0, 50), rnd.[Next](10, 30), rnd.[Next](0, 200), rnd.[Next](0, 20))
            Dim str As String = String.Format("{0:X}", rnd.[Next](100000, 999999))


            randomVariable1.Value = _ClsEncryption.EncryptData(str)
            Return str


        Catch ex As Exception
            Logger.catchFunc("", "Login", "GenerateCaptcha", ex)
            Return ""
        End Try
    End Function
End Class