Imports System.Net.Mail
Imports System.Data.SqlClient
Imports System.ServiceProcess
Imports System.IO

Public Class SuperMasterPage
    Inherits System.Web.UI.MasterPage

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Dim _ClsSecurity = New ClsSecurity
    Shared _ClsCommon As New ClsCommon
    Shared _ClsSettings As New ClsSettings
    Shared systemSettings As Dictionary(Of String, String)

    Shared ModuleName As String = "SuperMasterPage"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            lblUserNameNavBar.Text = Session("UserName")

            If Not Page.IsPostBack Then
                lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")

                Dim _AutoExitFromWACaseAfter As String = "", _AutoExitFromWebchatCaseAfter = "", _ServiceMachineIp = ""

                txtAQPass.Attributes.Add("onkeydown", "return (event.keyCode!=13);")


                _AutoExitFromWACaseAfter = _ClsSettings.GetSettingValue("autoexitfromwacaseafter").ToString()

                _AutoExitFromWebchatCaseAfter = _ClsSettings.GetSettingValue("autoexitfromwebchatcaseafter").ToString()

                _ServiceMachineIp = _ClsSettings.GetSettingValue("servicemachineip").ToString()

                hdnFeedbackReceiverAddresses.Value = _ClsSettings.GetSettingValue("feedbackreceiveraddresses").ToString()

                FeedbackOption.Visible = _ClsSettings.GetSettingValue("sendfeedback")

                advQry.Visible = _ClsSettings.GetSettingValue("showadvancequery")

                MailboxLi.Visible = _ClsSettings.GetSettingValue("ShowKeyText")

                CampaignsLi.Visible = _ClsSettings.GetSettingValue("ShowCampaignTab")

                li_Archive.Visible = _ClsSettings.GetSettingValue("IsArchivingOn")

                'Dim isArchivingOn As String = System.Configuration.ConfigurationManager.AppSettings("IsArchivingOn")

                'li_Archive.Visible = (isArchivingOn = "1")

                SetTimeInterval(_ClsSettings.GetSettingValue("autorefreshtimer").ToString())

                Dim groupid = Session("GroupId").ToString

                Dim dtAll As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("SP_AgentMasterPage_All_Counts", sqlCon)
                            com.CommandType = CommandType.StoredProcedure
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@GroupId", groupid)
                            objDA.Fill(dtAll)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                lblAll_NewCnt.Text = dtAll.Rows(0)("AllCases_New")
                lblAll_WorkCnt.Text = dtAll.Rows(0)("AllCases_Pending")

                Try
                    If _ServiceMachineIp = "Local" Then
                        For Each s As ServiceController In ServiceController.GetServices()
                            If s.DisplayName = "EAgentService" AndAlso s.Status = ServiceControllerStatus.Running Then
                                lblConnected.Text = "Email service running"
                            ElseIf s.DisplayName = "EAgentService" AndAlso s.Status = ServiceControllerStatus.Stopped Then
                                lblConnected.Text = "Email service stopped"
                            ElseIf s.DisplayName = "EAgentService" AndAlso s.Status = ServiceControllerStatus.Paused Then
                                lblConnected.Text = "Email service paused"
                            End If
                        Next

                    Else
                        Dim s As ServiceController = New ServiceController("EAgentService", _ServiceMachineIp)
                        If s.Status = ServiceControllerStatus.Running Then
                            lblConnected.Text = "Email service running"
                        ElseIf s.Status = ServiceControllerStatus.Stopped Then
                            lblConnected.Text = "Email service stopped"
                        ElseIf s.Status = ServiceControllerStatus.Paused Then
                            lblConnected.Text = "Email service paused"
                        End If

                    End If
                Catch ex As Exception
                    'Logger.catchFunc( Session("LoginName").ToString, ModuleName, "Page_load", ex)
                End Try

                Dim dtMailbox As New DataTable()
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select FORMAT (LastRecMailTime, 'dd-MM-yyyy hh:mm tt') as lastMailTime,EmailId from mailboxes where status = 1 and channel = 'EMAIL' and groupid = @groupId ", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@groupId", groupid)
                        objDA.Fill(dtMailbox)
                    End Using
                    sqlCon.Close()
                End Using

                lblLastRecMailTime.Text = "Last fetched email: " & dtMailbox(0)("lastMailTime")


                Try
                    Dim dt As New DataTable()
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select Top 1 FORMAT (Createddate, 'dd-MM-yyyy hh:mm tt') as cd FROM Email_Transactions_Archive where groupid = @groupId order by createddate desc", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@groupId", Session("GroupId").ToString)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using

                    If dt.Rows.Count > 0 Then
                        lblLastArchivedTransTime.Text += dt.Rows(0)("cd")
                    End If
                Catch ex As Exception

                End Try

                txtNewPassword.Attributes.Add("onkeydown", "return (event.keyCode!=13);")

                strlogtkn.Value = _ClsSecurity.GenerateToken()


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


                filterPanelFill()

                Dim _Common As New ClsCommon
                _Common.MarkAbondonedCases(Request.ServerVariables("REMOTE_HOST"), groupid, _AutoExitFromWACaseAfter, _AutoExitFromWebchatCaseAfter)
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "Page_Load", ex)
        End Try
    End Sub

    Public Sub callFromChildForGV(gv, dt)
        Try
            If Session("URLCheck") IsNot Nothing AndAlso Session("URLCheck").ToString() = VirtualPathUtility.GetFileName(HttpContext.Current.Request.Url.AbsolutePath) AndAlso Request.QueryString("URLCheck") IsNot Nothing Then
                If Session("dtSearchedCasesData") IsNot Nothing Then

                    tblFilter.Style.Add("display", "block")

                    ddpLimit.SelectedValue = Session("_FilterValues.getlimit").ToString
                    ddlMode.SelectedValue = Session("_FilterValues.getmode").ToString
                    ddlChannel.SelectedValue = Session("_FilterValues.getchannel").ToString
                    txtSubjectSearch.Text = Session("_FilterValues.getsubject").ToString
                    txtCustName.Text = Session("_FilterValues.getname").ToString
                    txtCustEmail.Value = Session("_FilterValues.getemail").ToString
                    txtCreatedDate.Value = Session("_FilterValues.getcreateddate").ToString
                    txtRepliedDate.Value = Session("_FilterValues.getreplieddate").ToString
                    txtCaseId.Text = Session("_FilterValues.getcaseid").ToString
                    txtRefNo.Text = Session("_FilterValues.getrefno").ToString

                    gv.DataSource = Session("dtSearchedCasesData")
                Else
                    Session("dtSearchedCasesData") = Nothing
                    Session("dtPageChangeCall") = dt
                    gv.DataSource = dt
                End If
            Else
                Session("URLCheck") = VirtualPathUtility.GetFileName(HttpContext.Current.Request.Url.AbsolutePath)

                Session("dtSearchedCasesData") = Nothing
                Session("dtPageChangeCall") = dt
                gv.DataSource = dt
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "callFromChildForGV", ex)
        End Try
    End Sub

    Protected Sub btnSendFeedback_Click(sender As Object, e As EventArgs)

        Try
            Dim dtMailbox As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select EmailId,Password,EnableOutgoingSSL,OutgoingServer,SmtpPort,EmailUsername from mailboxes where status = 1 and channel = 'EMAIL' and groupid = @groupId ", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", Session("GroupId").ToString)
                    objDA.Fill(dtMailbox)
                End Using
                sqlCon.Close()
            End Using

            Dim MailboxPassword = dtMailbox.Rows(0)("Password").ToString()

            MailboxPassword = _ClsEncryption.DecryptData(MailboxPassword)

            Dim _stmpserverHost As String = dtMailbox.Rows(0)("OutgoingServer").ToString()
            Dim _stmpServerport As String = dtMailbox.Rows(0)("SmtpPort").ToString()
            Dim _emailid As String = dtMailbox.Rows(0)("EmailId").ToString()
            Dim _ncpassword As String = MailboxPassword
            Dim _Enablessl As String = dtMailbox.Rows(0)("EnableOutgoingSSL").ToString()
            Dim _emailusername As String = dtMailbox.Rows(0)("EmailUsername").ToString()
            Dim _devEmailId As String = hdnFeedbackReceiverAddresses.Value

            Dim Smtp_Client As New SmtpClient(_stmpserverHost, _stmpServerport)
            Dim e_mail As New MailMessage()
            Smtp_Client.UseDefaultCredentials = False

            Smtp_Client.Credentials = New Net.NetworkCredential(_emailid, _ncpassword)
            Smtp_Client.EnableSsl = _Enablessl

            e_mail = New MailMessage()
            e_mail.From = New MailAddress(_emailid, _emailusername)

            Dim arrysendTo() As String = _devEmailId.Split(";")
            For Each sndTo In arrysendTo
                If Not sndTo = "" Then
                    e_mail.To.Add(sndTo)
                End If
            Next

            e_mail.Subject = _ClsSettings.GetSettingValue("AppTitle") & " Feedback"
            e_mail.IsBodyHtml = False

            Dim userid As String = "", emailid As String = "", fullname As String = ""
            Dim query As String = "  select userid,username,useremail from [Users] where loginname='" & Session("LoginName") & "'"
            Dim dt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand(query, sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            If dt.Rows.Count > 0 Then

                Dim row As DataRow
                Dim i As Integer = 0
                For Each row In dt.Rows
                    userid = row("userid").ToString
                    emailid = row("useremail").ToString
                    fullname = row("username").ToString
                Next
            End If
            Dim hostip As String = Request.ServerVariables("REMOTE_ADDR")

            Dim feedbackMsg = txtSendFeedback.Text
            e_mail.Body = "Date: " & DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") & Environment.NewLine & "From: " & fullname & Environment.NewLine & Environment.NewLine &
                "Message: " & Environment.NewLine & feedbackMsg & Environment.NewLine & Environment.NewLine & "Email: " & emailid & Environment.NewLine & "User ID: " & userid & Environment.NewLine &
                 "User station IP: " & hostip.ToString & Environment.NewLine & Environment.NewLine & "End of feedback message"


            Smtp_Client.Send(e_mail)
            Logger.logActivity(Session("LoginName").ToString, ModuleName, "sendFeedback", "Feedback sent, To: " & hdnFeedbackReceiverAddresses.Value & ",
From Mailbox: " & _emailid & ", UserId: " & userid & ", EmailId: " & emailid & ", Fullname: " & fullname)
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "sendFeedback", ex)

        Finally
            txtSendFeedback.Text = ""
            Response.Redirect(Session("homeIconPath"), True)
        End Try

    End Sub

    Protected Sub filterPanelFill()
        Try

            Dim dtChannel = New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select * from Channels where status != 0 order by Channel", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dtChannel)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            If dtChannel.Rows.Count > 0 Then
                ddlChannel.Items.Clear()
                ddlChannel.DataTextField = "Channel"
                ddlChannel.DataValueField = "ChannelId"
                ddlChannel.DataSource = dtChannel
                ddlChannel.DataBind()
                ddlChannel.Items.Insert(0, New ListItem("Select", ""))
            End If

            Dim dtLoggedIn = New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT [userID] , CONCAT( FORMAT (lastlogintime, 'dd-MM-yyyy hh:mm:ss tt'),' - ' ,[Username] , ' (' , [LoginName] , ')') as detail FROM [users] u inner join user_role r on u.roleid = r.roleid  
where groupid = @groupid and islogin = @islogin and r.RoleTitle != @roleTitle order by lastlogintime desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@roleTitle", "Admin")
                    com.Parameters.AddWithValue("@islogin", 1)
                    com.Parameters.AddWithValue("@groupid", Session("GroupId").ToString)
                    objDA.Fill(dtLoggedIn)
                    For Each col As DataColumn In dtLoggedIn.Columns
                        Page.ClientScript.RegisterStartupScript(Me.GetType(), "col" & col.ColumnName, "console.log('Column: " & col.ColumnName & "');", True)
                    Next

                End Using
                sqlCon.Close()
            End Using

            'If dtLoggedIn.Rows.Count > 0 Then
            '    lblLoggedInAgents.Text = dtLoggedIn.Rows.Count & " Users Logged-In"
            '    rdlUnlockUsers.Items.Clear()
            '    rdlUnlockUsers.DataSource = dtLoggedIn
            '    rdlUnlockUsers.DataTextField = "detail"
            '    rdlUnlockUsers.DataValueField = "userID"
            '    rdlUnlockUsers.DataBind()

            'Else

            '    lblLoggedInAgents.Text = "No Users Logged-In"
            'End If

            If dtLoggedIn.Rows.Count > 0 Then
                lblLoggedInAgents.Text = dtLoggedIn.Rows.Count & " Users Logged-In"
                cblUnlockUsers.Items.Clear()
                cblUnlockUsers.DataSource = dtLoggedIn
                cblUnlockUsers.DataTextField = "detail"
                cblUnlockUsers.DataValueField = "userID"
                cblUnlockUsers.DataBind()

                For Each item As ListItem In cblUnlockUsers.Items
                    item.Attributes("data-userid") = item.Value
                Next
            Else
                lblLoggedInAgents.Text = "No Users Logged-In"
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "filterPanelFill", ex)
        End Try
    End Sub

    Protected Sub btnAdvanceSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim SearchCriteria As Integer = 0
            Dim StrBldr As New StringBuilder
            Dim clause As String = String.Empty

            Dim limit = ddpLimit.SelectedItem.ToString()
            If limit = "Select" Then
                limit = "100"
            End If
            Session("_FilterValues.getlimit") = limit

            Dim channel = ddlChannel.SelectedItem.ToString()
            If Not ddlChannel.SelectedItem.ToString() = "Select" Then
                SearchCriteria = 1
                StrBldr.Append("c.Channel = @channel")
            End If
            Session("_FilterValues.getchannel") = channel

            Dim mode = ddlMode.SelectedItem.ToString()

            If mode = "IN/OUT" Then
            Else
                SearchCriteria += 1
                StrBldr.Append(" c.Type = @mode")
            End If
            Session("_FilterValues.getmode") = mode

            If Not txtRefNo.Text = "" Then

                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" c.ReferenceNumber Like @RefNo")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and c.ReferenceNumber like @RefNo")
                End If
            End If
            Session("_FilterValues.getrefno") = txtRefNo.Text

            If txtCaseId.Text = "" Then
            Else
                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" c.caseid = @CaseId")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and c.caseid = @CaseId")
                End If
            End If
            Session("_FilterValues.getcaseid") = txtCaseId.Text



            If txtSubjectSearch.Text = "" Then
            Else
                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" c.Subject Like @SubjectSearch")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and c.Subject like @SubjectSearch")
                End If
            End If
            Session("_FilterValues.getsubject") = txtSubjectSearch.Text

            If Not txtCustEmail.Value = "" Then

                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append("(c.SenderAddress Like @CustEmail or c.ReceiverMailbox like @CustEmail)")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and (c.SenderAddress like @CustEmail or c.ReceiverMailbox like @CustEmail)")
                End If
            End If
            Session("_FilterValues.getemail") = txtCustEmail.Value

            If Not txtCustName.Text = "" Then

                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append("(c.SenderName Like @CustName or c.ReceiverName like @CustName)")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and (c.SenderName like @CustName or c.ReceiverName like @CustName)")
                End If
            End If
            Session("_FilterValues.getname") = txtCustName.Text

            Dim _CreatedDate() As String

            Dim _CreatedStartDate As DateTime = DateTime.Now
            Dim _CreatedEndDate As DateTime = DateTime.Now
            If txtCreatedDate.Value = " - " OrElse txtCreatedDate.Value = "" Then
            Else
                _CreatedDate = txtCreatedDate.Value.Split("-")




                If _CreatedDate.Length > 1 Then
                    _CreatedStartDate = _CreatedDate(0)
                    _CreatedStartDate += " 00:00:00"
                    _CreatedEndDate = _CreatedDate(1)
                    _CreatedEndDate += " 23:59:59"
                Else
                    _CreatedStartDate = _CreatedDate(0)
                    _CreatedStartDate += " 00:00:00"
                    _CreatedEndDate = _CreatedDate(0)
                    _CreatedEndDate += " 23:59:59"
                End If

                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" c.CreatedDate Between @CreatedStartDate and @CreatedEndDate")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and c.CreatedDate Between @CreatedStartDate and  @CreatedEndDate")
                End If
            End If
            Session("_FilterValues.getcreateddate") = txtCreatedDate.Value

            Dim _RepliedDate() As String

            Dim _RepliedStartDate As DateTime = DateTime.Now
            Dim _RepliedEndDate As DateTime = DateTime.Now

            If txtRepliedDate.Value = "-" OrElse txtRepliedDate.Value = "" Then
            Else
                _RepliedDate = txtRepliedDate.Value.Split("-")

                If _RepliedDate.Length > 1 Then
                    _RepliedStartDate = _RepliedDate(0)
                    _RepliedStartDate += " 00:00:00"
                    _RepliedEndDate = _RepliedDate(1)
                    _RepliedEndDate += " 23:59:59"
                Else
                    _RepliedStartDate = _RepliedDate(0)
                    _RepliedStartDate += " 00:00:00"
                    _RepliedEndDate = _RepliedDate(0)
                    _RepliedEndDate += " 23:59:59"
                End If

                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" c.RepliedDate Between @RepliedStartDate and @RepliedEndDate")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and c.RepliedDate Between @RepliedStartDate and @RepliedEndDate")
                End If
            End If
            Session("_FilterValues.getreplieddate") = txtRepliedDate.Value

            Dim statefilter = ""
            If statusForFilter.Value = "*" Then
                statefilter = "c.status != @Started and c.workcode IS NULL "
            ElseIf statusForFilter.Value = "Replied" Then
                statefilter = "c.Status = @Replied and c.workcode is NULL and (c.isforwarded = 0 or c.isforwarded is NULL)"
            ElseIf statusForFilter.Value = "Forward" Then
                statefilter = "c.Status = @Replied and c.workcode is NULL and (c.isforwarded = 1)"
            ElseIf statusForFilter.Value = "Junk" Then
                statefilter = "c.Status = @Replied and c.workcode is NOT NULL"
            ElseIf statusForFilter.Value = "Archive" Then
                statefilter = "c.status != @Started"
            Else
                statefilter = "c.Status = @statusForFilterValue"
            End If

            If SearchCriteria = 0 Then
                SearchCriteria += 1
                StrBldr.Append(statefilter)
            ElseIf SearchCriteria >= 1 Then
                StrBldr.Append(" and " & statefilter)
            End If

            If Not ownerForFilter.Value = "*" Then
                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" c.OwnedBy = @ownerForFilterValue")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and c.OwnedBy = @ownerForFilterValue")
                End If
            End If

            If SearchCriteria = 0 Then
                SearchCriteria += 1
                StrBldr.Append(" c.groupid = @groupid")
            ElseIf SearchCriteria >= 1 Then
                StrBldr.Append(" and c.groupid = @groupid")
            End If

            Dim qry = "", conString = ""
            If statusForFilter.Value = "Archive" Then
                qry = "SELECT top " & limit & " CaseId,AssignedPriority,Type,SenderName,Subject,Channel,0 as newMsgArrived,FORMAT (LastTransactionDate, 'dd-MM-yyyy hh:mm tt') as cDate,
case when [Type] = 'IN' then SenderName else ReceiverName end as [CustomerName],
case when [workcode] is null and [Status] = 'Replied' and isforwarded = 1 then 'Forwarded'
when  [workcode] is null and [Status] = 'Replied' and isforwarded = 0 then 'Replied'  
when  [workcode] is null and [Status] = 'Replied' and isforwarded is null then 'Replied' 
 else 'Junk' end as [StatusCheck], case when [Type] = 'IN' then ReceiverMailbox else SenderAddress end as [Mailbox]
FROM Case_Master_Archive c  
	 where caseid in (select distinct(caseid) from Email_Transactions_Archive where groupid = @groupid	  
	 UNION ALL select distinct(caseid) from Whatsapp_Transactions_Archive where groupid = @groupid
	 UNION ALL select distinct(caseid) from webChat_Transactions_Archive where groupid = @groupid) and " & StrBldr.ToString() & " order by createddate desc"

                conString = _clsDBAccess.DecryptedArchiveConnection


            Else

                conString = _clsDBAccess.DecryptedConnection
                qry = "SELECT top " & limit & " FORMAT (c.RepliedDate, 'dd-MM-yyyy hh:mm tt') as rDate, c.*, Format(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') as cDate,
case when c.isforwarded = 1 and c.status = 'Replied' then 'Forwarded' else c.status end as [statusCheck],'Junk' as status_Junk,
case when c.[Type] = 'IN' then c.SenderName else c.ReceiverName end as [CustomerName],
case when c.[Type] = 'IN' then c.ReceiverMailbox else c.SenderAddress end as [Mailbox], 
cu.username as [CurrentUserName] from Case_Master c left join 
[users] ou on c.ownedby = ou.userid left join [users] cu on c.currentuser = cu.userid 
     where " & StrBldr.ToString() & " order by c.LastTransactionDate desc"
            End If

            Dim dt As New DataTable
            Using sqlCon = New SqlConnection(conString)
                sqlCon.Open()
                Try

                    Using com As New SqlCommand(qry, sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@mode", mode)
                        com.Parameters.AddWithValue("@RefNo", "%" & txtRefNo.Text.Replace("'", "''") & "%")
                        com.Parameters.AddWithValue("@CaseId", txtCaseId.Text)
                        com.Parameters.AddWithValue("@SubjectSearch", "%" & txtSubjectSearch.Text.Replace("'", "''") & "%")
                        com.Parameters.AddWithValue("@CustEmail", "%" & txtCustEmail.Value.Replace("'", "''") & "%")
                        com.Parameters.AddWithValue("@CustName", "%" & txtCustName.Text.Replace("'", "''") & "%")
                        com.Parameters.AddWithValue("@CreatedStartDate", _CreatedStartDate)
                        com.Parameters.AddWithValue("@CreatedEndDate", _CreatedEndDate)
                        com.Parameters.AddWithValue("@RepliedStartDate", _RepliedStartDate)
                        com.Parameters.AddWithValue("@RepliedEndDate", _RepliedEndDate)
                        com.Parameters.AddWithValue("@Started", "Started")
                        com.Parameters.AddWithValue("@Replied", "Replied")
                        com.Parameters.AddWithValue("@statusForFilterValue", statusForFilter.Value)
                        com.Parameters.AddWithValue("@ownerForFilterValue", ownerForFilter.Value)
                        com.Parameters.AddWithValue("@channel", channel)
                        com.Parameters.AddWithValue("@groupid", Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            Session("dtSearchedCasesData") = dt

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnAdvanceSearch", ex)

        End Try

    End Sub

    Protected Sub chkFilters_CheckedChanged(sender As Object, e As EventArgs)
        If chkFilters.Checked = True Then
            'If Not statusForFilter.Value = "Replied" Then
            '    txtRepliedDate.Disabled = True
            '    txtResDateTD.Disabled = True
            'End If
            'If statusForFilter.Value = "Junk" Then
            '    lblResDateTD.InnerText = "Marked Junk On"

            '    lblResDateTD.Disabled = False
            '    txtResDateTD.Disabled = True
            '    txtRepliedDate.Disabled = False
            'End If
            'If statusForFilter.Value = "Forward" Then
            '    lblResDateTD.InnerText = "Forwarded On"

            '    lblResDateTD.Disabled = False
            '    txtResDateTD.Disabled = True
            '    txtRepliedDate.Disabled = False
            'End If
            tblFilter.Style.Add("display", "block")
            txtCustEmail.Value = ""

        ElseIf chkFilters.Checked = False Then
            tblFilter.Style.Add("display", "none")
        End If
    End Sub

    Public Sub SetTimeInterval(ByVal _AutoRefreshTimer As String)
        'If Refreshtime IsNot Nothing Then
        '    Refreshtime.InnerText = DateTime.Now
        hiddenInterval.Value = (Convert.ToInt32(_AutoRefreshTimer) * 1000).ToString()
        'End If
    End Sub

    Protected Sub callAliveTimerFunc()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "function", "callAliveTimeTimer(60);", True)
    End Sub

End Class

