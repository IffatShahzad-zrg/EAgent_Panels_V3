Imports System.Net.Mail
Imports System.IO
Imports System.Net.Http
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Net
Imports System.Threading.Tasks
Imports Newtonsoft.Json.Linq
Imports Newtonsoft.Json
Imports System.Web.Script.Serialization
Imports System.Net.Http.Headers

Public Class Case_Detail
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption

    Dim _Cls_CSRF = New ClsSecurity
    Shared _ClsSettings As New ClsSettings
    Shared systemSettings As Dictionary(Of String, String)
    Shared dtTone As New DataTable
    Shared dtType As New DataTable
    Shared dtFeel As New DataTable

    Public Shared ModuleName As String = "CaseDetail"

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        If Session("RoleTitle") = "Agent" Then
            _ClsSession.checkSessionAgent()
        Else
            _ClsSession.checkSessionSuperAdmin("2")
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Session("WaitScreen1stLoad") = Nothing

                If Not Request.QueryString("id") Is Nothing Then
                    hdnCaseId.Value = _ClsEncryption.DecryptData(Request.QueryString("id"))
                    hdnUserID.Value = Session("UserID").ToString()

                    systemSettings = _ClsSettings.LoadSystemSettings()

                    hdnAutoCaseExit.Value = _ClsSettings.GetSetting("autoexitfromemailcaseafter", systemSettings)
                    hdnShowthreadlimit.Value = _ClsSettings.GetSetting("showthreadlimit", systemSettings)
                    hdnShowForwardCodes.Value = _ClsSettings.GetSetting("showworkcodesonforward", systemSettings)

                    If _ClsSettings.GetSetting("showmarkasread", systemSettings).ToLower() = "true" Then
                        btnMarkReadOnly.Visible = True
                    End If


                    CaseMasterData()
                    BindDummyItem()
                    EmailTransactionsDataFunc()
                    BindDataHistoryRepeater()
                    FetchCasesWorkcodes()
                    Dim _MailboxId = ""
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select MailboxId from Mailboxes where emailid = @emailid", sqlCon)
                            com.Parameters.AddWithValue("@emailid", txtFrom.Text)
                            _MailboxId = com.ExecuteScalar()
                        End Using
                        sqlCon.Close()
                    End Using
                    hdnMailboxID.Value = _MailboxId
                    BindDdlQuickReplies(_MailboxId)
                    BindWorkcodesTree(_MailboxId)

                    Dim dt As New DataTable
                    dt = _clsDBAccess.getDatatable("Select CRN, ContactNumber, Address FROM Contacts where emailId = '" & lblSenderEmailAddress.ToolTip & "'")

                    If dt.Rows.Count > 0 Then
                        If Not IsDBNull(dt.Rows(0)("CRN")) AndAlso Not dt.Rows(0)("CRN") = "" Then
                            lblCRN.Text = If(dt.Rows(0)("CRN").ToString().Length > 8, dt.Rows(0)("CRN").ToString().Substring(0, 8) & "..", dt.Rows(0)("CRN").ToString())
                            lblCRN.ToolTip += dt.Rows(0)("CRN").ToString
                        End If

                        If Not IsDBNull(dt.Rows(0)("ContactNumber")) Then
                            lblPhone.ToolTip += dt.Rows(0)("ContactNumber").ToString
                            lblPhone.Text = If(dt.Rows(0)("ContactNumber").ToString().Length > 8, dt.Rows(0)("ContactNumber").ToString().Substring(0, 8) & "..", dt.Rows(0)("ContactNumber").ToString())
                        End If
                        If Not IsDBNull(dt.Rows(0)("Address")) Then
                            lblAddress.ToolTip += dt.Rows(0)("Address").ToString
                            lblAddress.Text = If(dt.Rows(0)("Address").ToString().Length > 8, dt.Rows(0)("Address").ToString().Substring(0, 8) & "..", dt.Rows(0)("Address").ToString())
                        End If
                    End If

                    If Not Request.QueryString("existingCase") Is Nothing Then
                        hdnexistingCase.Value = Request.QueryString("existingCase")
                        If Not Request.QueryString("existingCase") = "OutboundExisting" Then
                            btnForward.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                            btnReplyAll.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        End If
                        btnMarkReadOnly.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnMarkJunk.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnAssignTo.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        tblNotes.Style.Add("display", "none")
                    End If

                    If lblStatus.Text = "Replied" And (Request.QueryString("existingCase") Is Nothing) Then
                        btnReplyNow.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnReplyAll.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnMarkReadOnly.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnForward.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnMarkJunk.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        btnAssignTo.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                        lblRefNo.Attributes("style") &= "pointer-events:none;"
                        tblNotes.Style.Add("display", "none")



                    ElseIf lblStatus.Text = "Started" And (Request.QueryString("existingCase") Is Nothing) Then
                        btnDelCasetd.Visible = True

                        btnReplyNow.Style.Add("display", "none")
                        btnReplyAll.Style.Add("display", "none")
                        btnMarkReadOnly.Style.Add("display", "none")
                        btnForward.Style.Add("display", "none")
                        btnMarkJunk.Style.Add("display", "none")
                        btnAssignTo.Style.Add("display", "none")
                        tblNotes.Style.Add("display", "none")
                    End If

                    Dim ReadOnlyWorkcode = "", dtTranQuery = ""
                    If _ClsSettings.GetSetting("showmarkasread", systemSettings).ToLower = "true" Then
                        dtTranQuery = "Select Recid,direction FROM Email_Transactions where testflag is null and  caseid = @caseid and
                        recid not in (select recid from cases_workcodes where workcode = @ReadOnlyWorkcode and  caseid = @caseid and channel= 'EMAIL') order by createddate desc"
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("select Workcode from workcodes where description = @desc and groupid = @groupid", sqlCon)
                                com.Parameters.AddWithValue("@desc", "Read Only")
                                com.Parameters.AddWithValue("@groupId", Session("GroupID").ToString())
                                ReadOnlyWorkcode = com.ExecuteScalar()
                            End Using
                            sqlCon.Close()
                        End Using
                    Else
                        dtTranQuery = "Select Recid,direction FROM Email_Transactions where testflag is null and caseid = @caseid order by createddate desc"
                    End If

                    'If _ClsSettings.GetSetting("showmarkasread", systemSettings).ToLower = "true" Then
                    '    dtTranQuery = "SELECT Recid, direction FROM Email_Transactions WHERE testflag IS NULL AND caseid = @caseid AND recid NOT IN 
                    '    (SELECT recid FROM cases_workcodes WHERE workcode = @NoReplyWC AND caseid = @caseid) ORDER BY createddate DESC"
                    'Else
                    '    dtTranQuery = "SELECT Recid, direction FROM Email_Transactions WHERE testflag IS NULL AND Status IN ('Replied', 'MarkAsRead') AND Caseid = @caseid ORDER BY createddate DESC"

                    'End If

                    Dim dtTran As New DataTable()
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(dtTranQuery, sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                            com.Parameters.AddWithValue("@ReadOnlyWorkcode", ReadOnlyWorkcode)
                            objDA.Fill(dtTran)
                        End Using
                        sqlCon.Close()
                    End Using

                    Dim preDirValue = ""
                    Dim preReciIdValue = ""

                    If dtTran.Rows.Count > 0 Then
                        For i As Integer = 0 To dtTran.Rows.Count - 1
                            If i = 0 Then
                                preDirValue = dtTran.Rows(i)("direction").ToString()
                                preReciIdValue = dtTran.Rows(i)("Recid").ToString()
                                hdnRecentInRecId.Value = preReciIdValue
                                hdnClubbedINCount.Value = (i + 1)
                            Else
                                If preDirValue = "IN" Then
                                    If preDirValue = dtTran.Rows(i)("direction").ToString() Then
                                        hdnClubbedINCount.Value = Convert.ToInt32(hdnClubbedINCount.Value) + 1
                                        preDirValue = dtTran.Rows(i)("direction").ToString()
                                        hdnRecentInRecId.Value = hdnRecentInRecId.Value & "," & dtTran.Rows(i)("Recid").ToString()
                                    Else
                                        Exit For
                                    End If

                                End If
                            End If
                        Next
                    End If
                    If hdnClubbedINCount.Value IsNot "" Then
                        If Convert.ToInt32(hdnClubbedINCount.Value) > 1 Then
                            Logger.logActivity(Session("UserID").ToString, ModuleName, "Load", "Total " & hdnClubbedINCount.Value & " unproccessed clubed emails for caseid: " & hdnCaseId.Value)
                        End If
                    End If

                    Dim UpdateCaseQuery = "", UpdateEmailTransQuery = ""
                    If Session("RoleTitle") = "Supervisor" Then
                        hdnCaseRedirect.Value = Session("homeIconPath")
                        btnAssignTo.Visible = True

                        UpdateCaseQuery = "Update Case_Master set UserWorkingOn = 1 , CurrentUser =  @Userid ,ModifiedDate = @dt where caseId = @caseId"

                    ElseIf Session("RoleTitle") = "Agent" Then
                        hdnCaseRedirect.Value = "../Agent_Panel/NotReady.aspx"
                        callAliveTimerFunc()
                        btnAssignTo.Visible = False

                        UpdateCaseQuery = "Update Case_Master Set UserWorkingOn = 1 ,CurrentUser =  @Userid , NewMsgArrived = 0, AssignedToOwner = 0,ModifiedDate = @dt where caseId = @caseId "
                        UpdateEmailTransQuery = "Update Email_transactions Set modifieddate = @dt where recid = @recid"

                        Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Value.Split(",")

                        For Each rec As String In splithdnRecentInRecIdValue
                            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                sqlCon.Open()
                                Using com As New SqlCommand(UpdateEmailTransQuery, sqlCon)
                                    com.CommandType = CommandType.Text
                                    com.Parameters.AddWithValue("@recid", rec)
                                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                                    com.ExecuteNonQuery()
                                End Using
                                sqlCon.Close()
                            End Using
                        Next
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(UpdateCaseQuery, sqlCon)
                            com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@Userid", hdnUserID.Value)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    strlogtkn.Value = _Cls_CSRF.GenerateToken()
                End If

                If _ClsSettings.GetSetting("aifeatureallowed", systemSettings).ToLower() = "true" AndAlso (lblStatus.Text = "New" Or lblStatus.Text = "Pending") Then
                    AIli.Visible = True
                    saveAIPrompt()
                End If
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "Page_Load", ex)
        End Try
    End Sub
    Protected Sub CaseMasterData()
        Try
            Dim EMSChatFilesPath As String = ConfigurationManager.AppSettings("EMSChatFilesPath") & "\"
            Dim AttachmentsURL As String = ConfigurationManager.AppSettings("AttachmentsURL")
            Dim dt As New DataTable
            dt = _clsDBAccess.getDatatable("Select FORMAT (c.CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,
c.*, wc.description as [WorkcodeDesc] from Case_Master c left join [Workcodes] wc On c.workcode = wc.workcode where caseid  = '" & hdnCaseId.Value & "'")

            If dt.Rows.Count > 0 Then

                If dt.Rows(0)("ReferenceNumber").ToString() = "" Then
                    lblRefNo.Text = "-"
                Else
                    lblRefNo.Text = dt.Rows(0)("ReferenceNumber").ToString()
                    lblRefNo.ToolTip += dt.Rows(0)("ReferenceNumber").ToString
                End If

                lblCaseId.Text = dt.Rows(0)("CaseId").ToString()

                Dim dtLatestTransaction As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("SELECT TOP 1 EmailFrom, EmailTo, Direction, IfExisting FROM Email_Transactions WHERE CaseId = @caseId ORDER BY RecId DESC", sqlCon)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        dtLatestTransaction.Load(com.ExecuteReader())
                    End Using
                    sqlCon.Close()
                End Using
                Dim ifExsiting As Boolean = False

                If dtLatestTransaction.Rows.Count > 0 Then

                    If Not IsDBNull(dtLatestTransaction.Rows(0)("IfExisting")) Then
                        ifExsiting = Convert.ToBoolean(dtLatestTransaction.Rows(0)("IfExisting"))
                    Else
                        ifExsiting = False
                    End If

                End If
                If dt.Rows(0)("Type").ToString() = "OUT" Then
                    hdnCaseType.Value = "OUT"

                    btnMarkJunk.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"

                    lblSenderEmailAddress.Text = If(dt.Rows(0)("ReceiverMailbox").ToString().Length > 10, dt.Rows(0)("ReceiverMailbox").ToString().Substring(0, 10) & "..", dt.Rows(0)("ReceiverMailbox").ToString())
                    lblSenderEmailAddress.ToolTip = dt.Rows(0)("ReceiverMailbox").ToString()

                    If dtLatestTransaction.Rows.Count > 0 Then
                        If dtLatestTransaction.Rows(0)("Direction").ToString().ToUpper() = "OUTBOUND" AndAlso ifExsiting Then
                            txtTo.Text = dtLatestTransaction.Rows(0)("EmailTo").ToString()
                        ElseIf dtLatestTransaction.Rows(0)("Direction").ToString().ToUpper() = "OUTBOUND" Then
                            txtTo.Text = dt.Rows(0)("ReceiverMailbox").ToString()
                        Else
                            txtTo.Text = dtLatestTransaction.Rows(0)("EmailFrom").ToString()
                        End If
                    Else
                        txtTo.Text = dt.Rows(0)("ReceiverMailbox").ToString()
                    End If
                    txtFrom.Text = dt.Rows(0)("SenderAddress").ToString()

                    lblSenderName.Text = If(dt.Rows(0)("ReceiverName").ToString().Length > 15, dt.Rows(0)("ReceiverName").ToString().Substring(0, 15) & "..", dt.Rows(0)("ReceiverName").ToString())
                    lblSenderName.ToolTip = dt.Rows(0)("ReceiverName").ToString()
                Else
                    hdnCaseType.Value = "IN"

                    lblSenderEmailAddress.Text = If(dt.Rows(0)("SenderAddress").ToString().Length > 10, dt.Rows(0)("SenderAddress").ToString().Substring(0, 10) & "..", dt.Rows(0)("SenderAddress").ToString())
                    lblSenderEmailAddress.ToolTip = dt.Rows(0)("SenderAddress").ToString()

                    If dtLatestTransaction.Rows.Count > 0 Then
                        If dtLatestTransaction.Rows(0)("Direction").ToString().ToUpper() = "OUT" Then
                            txtTo.Text = dt.Rows(0)("SenderAddress").ToString()
                        ElseIf dtLatestTransaction.Rows(0)("Direction").ToString().ToUpper() = "OUTBOUND" Then
                            txtTo.Text = dtLatestTransaction.Rows(0)("EmailTo").ToString()
                        Else
                            txtTo.Text = dtLatestTransaction.Rows(0)("EmailFrom").ToString()
                        End If
                    Else
                        txtTo.Text = dt.Rows(0)("SenderAddress").ToString()
                    End If

                    'txtTo.Text = dt.Rows(0)("SenderAddress").ToString()
                    txtFrom.Text = dt.Rows(0)("ReceiverMailbox").ToString().TrimEnd(";"c)

                    lblSenderName.Text = If(dt.Rows(0)("SenderName").ToString().Length > 15, dt.Rows(0)("SenderName").ToString().Substring(0, 15) & "..", dt.Rows(0)("SenderName").ToString())
                    lblSenderName.ToolTip = dt.Rows(0)("SenderName").ToString()
                End If

                lblStatus.Text = dt.Rows(0)("Status").ToString()
                lblCaseCreatedOnDate.Text = "Case Created On: " & dt.Rows(0)("cDate").ToString

                If Not dt.Rows(0)("replieddate").ToString() = "" Then
                    btnMarkJunk.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                End If

                Dim _EmailSubject = dt.Rows(0)("Subject").ToString()
                _EmailSubject = ClsSecurity.CheckXSS(_EmailSubject, "Replace")
                lblEmailSubject.Text = _EmailSubject
            End If

            Dim _OfficialFooter As String = ""
            _OfficialFooter = _clsDBAccess.GetScalar("Select OfficialFooter from Mailboxes where emailid = '" & txtFrom.Text & "' and status = 1 ")

            Dim dt1 As New DataTable
            dt1 = _clsDBAccess.getDatatable("select top 1 recid, emailfrom, emailbody,emailtextbody, emailfromname, emailto, emailcc, emailbcc, createddate 
from Email_Transactions where CaseId  = '" & hdnCaseId.Value & "' order by recid desc")

            If dt1.Rows.Count > 0 Then
                For Each row As DataRow In dt1.Rows

                    Dim dtAttC As New DataTable
                    dtAttC = _clsDBAccess.getDatatable("select Attachmentid,CONVERT(varbinary(MAX), Content) Content,CONVERT(varbinary(MAX), REPLACE(Attachment,left(Attachment, (len(Attachment)+1) - charindex('""',reverse(Attachment))),'')) Attachment,name  from Attachments where recid = '" & row.Item("RecId").ToString & "' and (Direction != 'URL' or Direction is null)")

                    For Each attc In dtAttC.Rows
                        Dim AttachmentPath = EMSChatFilesPath & "Email/" & DateTime.Now.ToString("ddMMyyyyhhmmss") & "_" & attc.Item("Name")
                        If Not IsDBNull(attc.Item("Content")) Then

                            File.WriteAllBytes(AttachmentPath, attc.Item("Content"))
                        Else
                            Dim AttContent = attc.Item("Attachment")
                            File.WriteAllBytes(AttachmentPath, AttContent)
                        End If

                        Dim AttachmentPathBody = AttachmentPath.Replace(EMSChatFilesPath, AttachmentsURL)
                        _clsDBAccess.ExecuteNonQuery("Update [Attachments] set Content = '' , Direction= 'URL', Attachment='" & AttachmentPathBody & "' where attachmentid = '" & attc.Item("attachmentid") & "'")

                    Next

                    Dim TransactionBody As String = row.Item("EmailBody").ToString()
                    TransactionBody = ClsSecurity.CheckXSS(TransactionBody, "Replace")

                    Dim dtAtt As New DataTable
                    dtAtt = _clsDBAccess.getDatatable("select * from Attachments where RecId = '" & row.Item("RecId").ToString & "' and isembeddedimage = 1")


                    Dim startIndex As Integer = 0, endIndex As Integer = 0, endIndexToRemove As Integer = 0
                    Dim finaBase64 = "", imageExtension = ""

                    Dim RegexObj3 As New Regex("<img[^>]+", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

                    If TransactionBody.Contains(" alt=") Then
                        While TransactionBody.Contains(" alt=")
                            Dim altIndex = TransactionBody.IndexOf(" alt")
                            Dim si = TransactionBody.IndexOf("""", altIndex + 3)
                            Dim ei = TransactionBody.IndexOf("""", si + 1)
                            Dim ToRemove = TransactionBody.Substring(altIndex, (ei + 1) - altIndex)
                            TransactionBody = TransactionBody.Replace(ToRemove, String.Empty)
                        End While
                    End If

                    Dim MatchResults As Match = RegexObj3.Match(TransactionBody)

                    While MatchResults.Success
                        Try
                            TransactionBody = ShowEmbeddedImageFunction(TransactionBody, MatchResults.Value, dtAtt)

                        Catch ex As Exception
                            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "CaseMasterData", ex)
                        End Try
                        MatchResults = MatchResults.NextMatch()

                    End While

                    _OfficialFooter = _OfficialFooter & "</br>" & "From: " & row.Item("EmailFromName") & "[" & row.Item("EmailFrom") & "]" _
                                & "</br>" & "Send:" & row.Item("CreatedDate") & "</br>" & "To:" & "[" & row.Item("EmailTo") & "]" & "</br>" _
                                & "CC:" & row.Item("EmailCC") & "</br>" & "Subject:" & lblEmailSubject.Text & "</br>" & "</br>" & TransactionBody
                    If _ClsSettings.GetSetting("aifeatureallowed", systemSettings).ToLower() = "true" AndAlso (lblStatus.Text = "New" Or lblStatus.Text = "Pending") Then
                        hdnEmailTextBody.Value = row.Item("emailtextbody")
                    End If
                Next
            End If

            txtBody.Value = System.Uri.UnescapeDataString(_OfficialFooter)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "CaseMasterData", ex)
        End Try
    End Sub
    Protected Sub EmailTransactionsDataFunc()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "TransDataFunc(1);", True)
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function EmailTransactionsData(ByVal CaseId As String, ByVal count As String, ByVal MailboxId As String, ByVal UserId As String) As String
        Dim context As HttpContext = HttpContext.Current
        Try
            Dim IsCheckPriority = _clsDBAccess.GetScalar("select CheckPriority from Mailboxes where MailboxID = '" & MailboxId & "'")

            Dim dt1 As New DataTable
            Dim dt2 As New DataTable

            dt2.Columns.Add("AssignedPriority", GetType(String))
            dt2.Columns.Add("RecId", GetType(Integer))
            dt2.Columns.Add("EmailFromName", GetType(String))
            dt2.Columns.Add("EmailBody", GetType(String))
            dt2.Columns.Add("cDate", GetType(String))
            dt2.Columns.Add("Direction", GetType(String))
            dt2.Columns.Add("EmailCC", GetType(String))
            dt2.Columns.Add("EmailBCC", GetType(String))
            dt2.Columns.Add("SentBy", GetType(String))
            dt2.Columns.Add("Notes", GetType(Boolean))
            dt2.Columns.Add("IfAttach", GetType(Boolean))
            dt2.Columns.Add("EmailTo", GetType(String))

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select top " + count + " RecId,AssignedPriority,e.Status,Direction,IfExisting,IsForwarded,EmailBody,EmailTo,e.userid ,EmailFrom,EmailCC,EmailBCC,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate, u.UserName,CASE WHEN Direction = 'Outbound' THEN 'OUT' ELSE Direction  END as NewDirection from Email_Transactions e 
left join users u on e.userid = u.userid where CaseId = @caseId and testflag is null order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseId", CaseId)
                    objDA.Fill(dt1)
                End Using
                sqlCon.Close()
            End Using

            If dt1.Rows.Count > 0 Then
                For Each row As DataRow In dt1.Rows
                    Dim transactionBody As String = row.Item("EmailBody").ToString()

                    Dim dtAtt As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select * from Attachments where RecId = @recId and isembeddedimage = 1", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@recId", row.Item("RecId").ToString)
                            objDA.Fill(dtAtt)
                        End Using
                        sqlCon.Close()
                    End Using

                    Dim RegexObj3 As New Regex("<img[^>]+", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

                    If transactionBody.Contains(" alt=") Then
                        While transactionBody.Contains(" alt=")
                            Dim altIndex = transactionBody.IndexOf(" alt")
                            Dim si = transactionBody.IndexOf("""", altIndex + 3)
                            Dim ei = transactionBody.IndexOf("""", si + 1)
                            Dim ToRemove = transactionBody.Substring(altIndex, (ei + 1) - altIndex)
                            transactionBody = transactionBody.Replace(ToRemove, String.Empty)
                        End While
                    End If

                    Dim MatchResults As Match = RegexObj3.Match(transactionBody)

                    While MatchResults.Success
                        Try
                            transactionBody = ShowEmbeddedImageFunction(transactionBody, MatchResults.Value, dtAtt)
                        Catch ex As Exception
                            Logger.catchFunc("", ModuleName, "EmailTransData", ex)
                        End Try
                        MatchResults = MatchResults.NextMatch()

                    End While

                    If Not count = "1" Then
                        Dim dtNotes As New DataTable
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("select e.*,FORMAT (notesaddedon, 'dd-MM-yyyy hh:mm:ss tt') as notesdate ,u.username as notesaddedbyname from Transactions_Notes e inner join users u on e.NotesAddedBy = u.userid where RecId = @recId order by notesaddedon desc", sqlCon)
                                Dim objDA As New SqlDataAdapter
                                objDA.SelectCommand = com
                                com.Parameters.AddWithValue("@recId", row.Item("RecId").ToString)
                                objDA.Fill(dtNotes)
                            End Using
                            sqlCon.Close()
                        End Using
                        If dtNotes.Rows.Count > 0 Then
                            For Each n In dtNotes.Rows
                                dt2.Rows.Add(0, 0, "", n("Notes").ToString(), "Added On: " & n("notesdate"), "", "", "Notes", "Added By: " & n("notesaddedby").ToString() & "-" & n("notesaddedbyname"), True, False, "")
                            Next
                        End If
                    End If
                    Dim isFwd As Integer = 0
                    If IsDBNull(row.Item("IsForwarded")) Then
                        isFwd = 0
                    Else
                        If row.Item("IsForwarded") = True Then
                            isFwd = 1
                        Else
                            isFwd = 0
                        End If
                    End If

                    Dim isExist As Integer = 0
                    If IsDBNull(row.Item("IfExisting")) Then
                        isExist = 0
                    Else
                        If row.Item("IfExisting") = True Then
                            isExist = 1
                        Else
                            isExist = 0
                        End If
                    End If

                    Dim ifAttCount As Boolean = 0
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select count(AttachmentId) from Attachments where RecId = @recId", sqlCon) ' and isembeddedimage = 0", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@recId", row.Item("RecId").ToString)
                            If Not com.ExecuteScalar() = 0 Then
                                ifAttCount = 1
                            End If
                        End Using
                        sqlCon.Close()
                    End Using

                    Dim colAssPriority = "</span></td><td><span Class=""colLbl"" style=""width:auto;float:right; font-size:large; text-align:right;padding:5px;background-color:"

                    If row.Item("AssignedPriority").ToString() = "0" Then
                        colAssPriority += "#737373"
                    ElseIf row.Item("AssignedPriority").ToString() = "1" Then
                        colAssPriority += "#8F0000"
                    ElseIf row.Item("AssignedPriority").ToString() = "2" Then
                        colAssPriority += "#6D0191"
                    ElseIf row.Item("AssignedPriority").ToString() = "3" Then
                        colAssPriority += "#0F007B"
                    ElseIf row.Item("AssignedPriority").ToString() = "4" Then
                        colAssPriority += "#013C02"
                    ElseIf row.Item("AssignedPriority").ToString() = "5" Then
                        colAssPriority += "#765101"
                    ElseIf row.Item("AssignedPriority").ToString() = "6" Then
                        colAssPriority += "#CD330A"
                    ElseIf row.Item("AssignedPriority").ToString() = "7" Then
                        colAssPriority += "#4B81FB"
                    ElseIf row.Item("AssignedPriority").ToString() = "8" Then
                        colAssPriority += "#FB4BAE"
                    ElseIf row.Item("AssignedPriority").ToString() = "9" Then
                        colAssPriority += "#A15A27"
                    End If

                    colAssPriority += """>Priority Level:  " & row.Item("AssignedPriority")
                    If row.Item("NewDirection").ToString() = "IN" AndAlso Not row.Item("Status").ToString() = "MarkAsRead" Then
                        If IsCheckPriority = True Then
                            dt2.Rows.Add(colAssPriority, row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection"), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                        Else
                            dt2.Rows.Add("", row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection"), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                        End If
                    ElseIf row.Item("Direction").ToString() = "IN" AndAlso row.Item("Status").ToString() = "MarkAsRead" Then
                        If IsCheckPriority = True Then
                            dt2.Rows.Add(colAssPriority, row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection") & "-" & row.Item("Status").ToString(), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                        Else
                            dt2.Rows.Add("", row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection") & "-" & row.Item("Status").ToString(), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                        End If
                        'dt2.Rows.Add(Nothing, row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection") & "-" & row.Item("Status").ToString(), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                    ElseIf row.Item("Direction").ToString() = "OUT" AndAlso isFwd = 1 Then
                        dt2.Rows.Add(Nothing, row.Item("RecId"), "To: " & row.Item("EmailTo"), transactionBody, "Forwarded On: " & row.Item("cDate"), "Forwarded", "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "Forwarded By: " + row.Item("UserId").ToString() + "-" + row.Item("UserName") + ",", False, ifAttCount, "")
                    ElseIf row.Item("Direction").ToString() = "OUT" AndAlso Not isFwd = 1 Then
                        dt2.Rows.Add(Nothing, row.Item("RecId"), "To: " & row.Item("EmailTo"), transactionBody, "Replied On: " & row.Item("cDate"), "Replied", "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "Replied By: " + row.Item("UserId").ToString() + "-" + row.Item("UserName") + ",", False, ifAttCount, "")
                    ElseIf row.Item("Direction").ToString() = "Outbound" AndAlso Not isExist = 1 Then
                        dt2.Rows.Add(Nothing, row.Item("RecId"), "To: " & row.Item("EmailTo"), transactionBody, "Sent On: " & row.Item("cDate"), "Outbound - Initiated", "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "Sent By: " + row.Item("UserId").ToString() + "-" + row.Item("UserName") + ",", False, ifAttCount, "")
                    ElseIf row.Item("Direction").ToString() = "Outbound" AndAlso isExist = 1 AndAlso Not isFwd = 1 Then
                        dt2.Rows.Add(Nothing, row.Item("RecId"), "To: " & row.Item("EmailTo"), transactionBody, "Replied On: " & row.Item("cDate"), "Exist - Replied", "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "Replied By: " + row.Item("UserId").ToString() + "-" + row.Item("UserName") + ",", False, ifAttCount, "")
                    ElseIf row.Item("Direction").ToString() = "Outbound" AndAlso isExist = 1 AndAlso isFwd = 1 Then
                        dt2.Rows.Add(Nothing, row.Item("RecId"), "To: " & row.Item("EmailTo"), transactionBody, "Forwarded On: " & row.Item("cDate"), "Exist - Forwarded", "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "Forwarded By: " + row.Item("UserId").ToString() + "-" + row.Item("UserName") + ",", False, ifAttCount, "")
                    End If
                Next

                Dim str As String = ""

                Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
                Dim rows As New List(Of Dictionary(Of String, Object))()
                Dim rw As Dictionary(Of String, Object)
                For Each dr As DataRow In dt2.Rows
                    rw = New Dictionary(Of String, Object)()
                    For Each col As DataColumn In dt2.Columns
                        rw.Add(col.ColumnName, dr(col))
                    Next
                    rows.Add(rw)
                Next

                str = "{""Chat"":" & serializer.Serialize(rows) & " }"
                Return str

            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "EmailTransData", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function

    Private Sub BindDataHistoryRepeater()
        Try
            Dim dtRelatedCases As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("select top " & _ClsSettings.GetSetting("relatedcasecount", systemSettings) & " FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,CaseId,Type,Subject,
                    case when isforwarded = 1 and status = 'Replied' then 'Forwarded' else status end as [statusCheck]              
                from Case_Master where status != 'Started' and workcode is null and 
(( SenderAddress =@senderAdd and ReceiverMailbox = @mailboxEmail) or  ( SenderAddress =@mailboxEmail and ReceiverMailbox = @senderAdd))
and channel = 'EMAIL' and caseid != @caseid order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@mailboxEmail", txtFrom.Text)
                    com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                    com.Parameters.AddWithValue("@senderAdd", lblSenderEmailAddress.ToolTip)
                    objDA.Fill(dtRelatedCases)
                End Using
                sqlCon.Close()
            End Using

            Dim dt As New DataTable

            dt.Columns.Add("Subject", GetType(String))
            dt.Columns.Add("statusCheck", GetType(String))
            dt.Columns.Add("cDate", GetType(String))
            dt.Columns.Add("CaseId", GetType(Integer))
            dt.Columns.Add("TypeIcon", GetType(String))

            For Each row As DataRow In dtRelatedCases.Rows
                Dim TypeIcon As String = ""
                If row.Item("Type") = "IN" Then
                    TypeIcon = "<span style =""color: green;""><i Class=""fa fa-arrow-down""></i></span>"
                Else
                    TypeIcon = "<span style=""color: orange;""><i class=""fa fa-arrow-up""></i></span>"
                End If

                dt.Rows.Add(row.Item("Subject"), row.Item("statusCheck"), row.Item("cDate"), row.Item("CaseId"), TypeIcon)

            Next

            rptRelatedCases.DataSource = dt
            rptRelatedCases.DataBind()

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "BindRelatedCase", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnSelectCaseClick(caseid As String, userid As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try

            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim dt As New DataTable
                Dim dt2 As New DataTable

                dt2.Columns.Add("EmailTo", GetType(String))
                dt2.Columns.Add("EmailFromName", GetType(String))
                dt2.Columns.Add("EmailFrom", GetType(String))
                dt2.Columns.Add("EmailBody", GetType(String))
                dt2.Columns.Add("cDate", GetType(String))
                dt2.Columns.Add("Direction", GetType(String))
                dt2.Columns.Add("EmailCC", GetType(String))
                dt2.Columns.Add("EmailBCC", GetType(String))

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select top 1 FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,RecId,EmailBody,EmailTo,EmailFromName,EmailFrom ,Direction,EmailCC,EmailBCC
 from Email_transactions where caseid = @caseid order by createddate desc", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@caseid", caseid)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                Dim i As Integer = dt.Rows.Count
                If dt.Rows.Count > 0 Then
                    For Each row As DataRow In dt.Rows
                        Dim transactionBody As String = row.Item("EmailBody").ToString()
                        transactionBody = ClsSecurity.CheckXSS(transactionBody, "Replace")
                        Dim dtAtt As New DataTable
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("select * from Attachments where RecId = @recId and isembeddedimage = 1", sqlCon)
                                Dim objDA As New SqlDataAdapter
                                objDA.SelectCommand = com
                                com.Parameters.AddWithValue("@recId", row.Item("RecId").ToString)
                                objDA.Fill(dtAtt)
                            End Using
                            sqlCon.Close()
                        End Using

                        Dim startIndex As Integer = 0, endIndex As Integer = 0, endIndexToRemove As Integer = 0
                        Dim finaBase64 = "", imgExt = ""

                        Dim RegexObj3 As New Regex("<img[^>]+", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

                        If transactionBody.Contains(" alt=") Then
                            While transactionBody.Contains(" alt=")
                                Dim altIndex = transactionBody.IndexOf(" alt")
                                Dim si = transactionBody.IndexOf("""", altIndex + 3)
                                Dim ei = transactionBody.IndexOf("""", si + 1)
                                Dim ToRemove = transactionBody.Substring(altIndex, (ei + 1) - altIndex)
                                transactionBody = transactionBody.Replace(ToRemove, String.Empty)
                            End While
                        End If
                        Dim MatchResults As Match = RegexObj3.Match(transactionBody)

                        While MatchResults.Success
                            Try
                                transactionBody = ShowEmbeddedImageFunction(transactionBody, MatchResults.Value, dtAtt)
                            Catch ex As Exception

                            End Try

                            MatchResults = MatchResults.NextMatch()

                        End While

                        dt2.Rows.Add("To: " & row.Item("EmailTo"), row.Item("EmailFromName"), row.Item("EmailFrom"), transactionBody, "Date: " & row.Item("cDate"), row.Item("Direction"), "CC: " & row.Item("EmailCC"), "BCC: " & row.Item("EmailBCC"))
                    Next
                    Dim dsNew = New DataSet()
                    dsNew.Tables.Add(dt2)
                    Return "1," & dsNew.GetXml()
                Else
                    Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnSelectCase", "Not authorized")
                    Return "User authentication failed"
                End If

            End If
        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "btnSelectCase", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function
    Protected Sub btnMarkReplied_Click(sender As Object, e As EventArgs)
        Try
            Dim bool As Boolean = False

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master set UserWorkingOn = 0,RepliedDate=@dt,NewMsgArrived=0, Status = 'Replied', CurrentUser =@cUser,ModifiedDate =@dt where caseId = @caseId ", sqlCon)
                    com.Parameters.AddWithValue("@cUser", hdnUserID.Value)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If Session("RoleTitle") = "Agent" Then

                If Context.Session("PreviousState") Is Nothing Then
                    Context.Session("PreviousState") = "Timed out"
                End If
                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (CaseId,UserId,ActivityTime,Activity,Duration,PreviousState) values (@CaseId,@UserId,@dt,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW" 'ACW
            Else
                Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Value.Split(",")

                For Each rec As String In splithdnRecentInRecIdValue
                    Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("UPDATE Email_Transactions SET modifieddate = @dt WHERE recid = @recid", sqlCon)
                            com.Parameters.AddWithValue("@recid", rec)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                Next
            End If

            If bool = True Then
                If Session("RoleTitle") = "Agent" Then
                    Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
                Else
                    Response.Redirect(Session("homeIconPath"), False)
                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnMarkReplied", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnAttachClick(recid As String, userid As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim finalBase64 = ""

                Dim dt1 As New DataTable
                Dim dt2 As New DataTable

                dt2.Columns.Add("AttachmentName", GetType(String))
                dt2.Columns.Add("AttachmentContent", GetType(String))

                dt1 = _clsDBAccess.getDatatable("select [AttachmentId],[Attachment],[Direction],[ContentID],[ContentType],[Name],[IsEmbeddedImage] from Attachments where RecId = '" & recid & "'")

                If dt1.Rows.Count > 0 Then
                    Dim AttachmentName As String = ""
                    Try
                        For i As Integer = 0 To dt1.Rows.Count - 1

                            Dim originalAttString As String = dt1.Rows(i)("Attachment")
                            AttachmentName = dt1.Rows(i)("AttachmentId").ToString() & "_" & dt1.Rows(i)("Name").ToString()
                            Dim Direction = dt1.Rows(i)("Direction").ToString()
                            If Direction = "URL" Then
                                dt2.Rows.Add(AttachmentName, "javascript:call_func('" & AttachmentName & "','" & originalAttString & "','URL');")

                            Else
                                If originalAttString.Contains(">") Then
                                    Dim startIndextoRemove = 0
                                    Dim endIndextoRemove = originalAttString.IndexOf(">")

                                    Dim contentToRemove = originalAttString.Substring(startIndextoRemove, endIndextoRemove + 1 - startIndextoRemove)
                                    finalBase64 = originalAttString.Replace(contentToRemove, String.Empty)
                                Else
                                    Dim Splitted() As String = originalAttString.Split(New String() {"""", """"}, StringSplitOptions.None)

                                    finalBase64 = Splitted(Splitted.Count - 1)

                                End If
                                finalBase64 = finalBase64.Replace(" ", "")
                                finalBase64 = finalBase64.Replace("-", "+")
                                finalBase64 = finalBase64.Replace("_", "/")
                                finalBase64 = finalBase64.TrimStart

                                dt2.Rows.Add(AttachmentName, "javascript:downloadAttachmentFunc('" & AttachmentName & "','" & finalBase64 & "','Content');")
                            End If

                        Next

                        Dim str As String = ""

                        Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
                        serializer.MaxJsonLength = Int32.MaxValue
                        Dim rows As New List(Of Dictionary(Of String, Object))()
                        Dim rw As Dictionary(Of String, Object)
                        For Each dr As DataRow In dt2.Rows
                            rw = New Dictionary(Of String, Object)()
                            For Each col As DataColumn In dt2.Columns
                                rw.Add(col.ColumnName, dr(col))
                            Next
                            rows.Add(rw)
                        Next

                        str = "{""Attachments"":" & serializer.Serialize(rows) & " }"
                        Return str

                    Catch ex As Exception
                        Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "btnAttach", ex)
                        Return "Exception: " & ex.Message
                    End Try
                Else
                    Return "0"
                End If
            Else
                Logger.logActivity("", ModuleName, "btnAttach", "TokenInvalidResponse: " & tknResponce)
                Return "User authentication failed"
            End If


        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "btnAttach", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnAssignClick(ByVal AgentId As String, ByVal AgentName As String, ByVal StatusValue As String, caseId As String, CustomerEmail As String, EmailSubject As String, hdnRecentInRecId As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim Query As String = ""
                Dim bool As Boolean = False
                Dim bool1 As Boolean = False

                If StatusValue = "New" Then
                    Query = "Update Case_Master Set status= @status, UserWorkingOn = @UserWorkingOn,modifieddate = @mDate, assignedtoowner =@assignedtoowner,assigndate = @mDate, ownedby = @ownedby , NewMsgArrived = 0,openeddate=@mDate,escalationlevel=1  where caseid =@caseid"
                Else
                    Query = "Update Case_Master Set status= @status, UserWorkingOn = @UserWorkingOn,modifieddate = @mDate,assigndate = @mDate, assignedtoowner =@assignedtoowner, ownedby = @ownedby where caseid =@caseid"
                End If  'discuss

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(Query, sqlCon)
                        com.Parameters.AddWithValue("@UserWorkingOn", 0)
                        com.Parameters.AddWithValue("@status", "Pending")
                        com.Parameters.AddWithValue("@ownedby", AgentId)
                        com.Parameters.AddWithValue("@assignedtoowner", 1)
                        com.Parameters.AddWithValue("@mDate", DateTime.Now)
                        com.Parameters.AddWithValue("@caseid", caseId)
                        bool1 = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Split(",")

                For Each rec As String In splithdnRecentInRecIdValue
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Email_transactions Set modifieddate = @dt where recid = @recid", sqlCon)
                            com.Parameters.AddWithValue("@recid", rec)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                Next

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select username from users where userid = @agentid", sqlCon)
                        com.Parameters.AddWithValue("@agentid", AgentId)
                        AgentName = AgentId & " - " & com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using

                Dim SuperName = context.Session("UserID").ToString & " - " & context.Session("UserName").ToString

                Dim GroupName = ""
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select GroupName from case_master c inner join groups g on c.groupid = g.groupid where caseid = @caseid", sqlCon)
                        com.Parameters.AddWithValue("@caseid", caseId)
                        GroupName = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into EmailAssignData (CaseId,AssignedDate,AssignedTo, AssignedBy, CustomerEmail, EmailSubject,GroupName)
                    values (@caseId,@dt, @AgentName, @SuperName,@CustomerEmail,@EmailSubject,@GroupName)", sqlCon)
                        com.Parameters.AddWithValue("@AgentName", AgentName)
                        com.Parameters.AddWithValue("@SuperName", SuperName)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@caseId", caseId)
                        com.Parameters.AddWithValue("@CustomerEmail", CustomerEmail)
                        com.Parameters.AddWithValue("@EmailSubject", EmailSubject)
                        com.Parameters.AddWithValue("@GroupName", GroupName)
                        bool1 = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnAssign", "Supervisor assigned case to agent. caseId:  " & caseId & "; transactionId: " & hdnRecentInRecId & "; superId: " & HttpContext.Current.Session("UserID").ToString & "; AgentId:  " & AgentId)

                Return "1"
            Else
                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnAssign", "Not authorized")
                Return "Authentication failed"
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "btnAssign", ex)
            Return "Exception: " & ex.Message
        End Try


    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function UpdateNotesClick(ByVal NotesValue As String, ByVal recid As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                If NotesValue IsNot "" Then
                    NotesValue = ClsSecurity.CheckXSS(NotesValue, "ThrowError")
                    If NotesValue = "Invalid Input" Then
                        Return NotesValue
                    End If

                    recid = recid.Split(",")(recid.Split(",").Count - 1)
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into Transactions_Notes (Notes,notesaddedby,notesaddedon,recid) Values (@note,@UserId,@dt ,@recid)", sqlCon)
                            com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@note", NotesValue)
                            com.Parameters.AddWithValue("@recId", recid)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                End If

                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "UpdateNotes", "Notes updated for recid: " & recid)
                Return "Notes updated sucessfully."

            Else
                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "UpdateNotes", "Not authorized")
                Return "User authentication failed"
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "UpdateNotes", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function



    <WebMethod(EnableSession:=True)>
    Public Shared Function btnReplyClick(txtFromText As String, CaseId As String) As String
        Try
            Dim dt As New DataTable
            Dim dt2 As New DataTable
            Dim emailFromValue As String = ""
            Dim direction As String = ""
            Dim status As String = ""
            Dim emailToValue As String = ""

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using cmd = New SqlCommand("Select SenderAddress, ReceiverMailbox, IsForwarded from Case_Master where CaseId = @caseid", sqlCon)
                    cmd.Parameters.AddWithValue("@caseid", CaseId)
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt2)
                    End Using
                End Using

                Using com As New SqlCommand("SELECT EmailTo,EmailFrom,Status, Direction from Email_Transactions WHERE CaseId = @caseid ORDER BY RecId DESC", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseid", CaseId)
                    objDA.Fill(dt)
                End Using

            End Using

            If dt.Rows.Count > 0 Then
                emailFromValue = dt.Rows(0)("EmailFrom").ToString().Replace(",", ";")
                direction = dt.Rows(0)("Direction").ToString()
                status = dt.Rows(0)("Status").ToString()
                emailToValue = dt.Rows(0)("EmailTo").ToString.Replace(",", ";")
            End If

            If dt2.Rows.Count > 0 Then
                Dim result = New With {
                Key .SenderAddress = dt2.Rows(0)("SenderAddress").ToString().Replace("<", "").Replace(">", "").Replace(txtFromText, ""),
                Key .ReceiverMailbox = dt2.Rows(0)("ReceiverMailbox").ToString().Replace(",", ";"),
                Key .EmailFrom = emailFromValue,
                Key .Direction = direction,
                Key .Status = status,
                Key .IsForwarded = dt2.Rows(0)("IsForwarded"),
                Key .EmailTo = emailToValue
            }

                Dim js As New JavaScriptSerializer()
                Return js.Serialize(New List(Of Object) From {result})
            Else
                Dim js As New JavaScriptSerializer()
                Return js.Serialize(New With {.error = "No data found for CaseId: " & CaseId})
            End If

        Catch ex As Exception
            Dim js As New JavaScriptSerializer()
            Return js.Serialize(New With {.error = "Exception: " & ex.Message})
        End Try
    End Function



    '<WebMethod(EnableSession:=True)>
    'Public Shared Function btnReplyAllClick(RecentInRecId As String, txtFromText As String, CaseId As String) As String
    '    Try
    '        Dim dt As New DataTable

    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Using com As New SqlCommand("
    '                SELECT TOP 1 EmailTo, EmailCC, EmailBCC, EmailFrom, Status, FROM Email_Transactions WHERE CaseId = @caseid and Direction = 'IN' ORDER BY RecId DESC", sqlCon)
    '                Dim objDA As New SqlDataAdapter
    '                objDA.SelectCommand = com
    '                com.Parameters.AddWithValue("@caseid", CaseId)
    '                objDA.Fill(dt)
    '            End Using

    '            sqlCon.Close()
    '        End Using

    '        Dim result = New With {
    '            Key .EmailTo = dt.Rows(0)("EmailTo").ToString().Replace("<", "").Replace(">", "").Replace(txtFromText, ""),
    '            Key .EmailCC = dt.Rows(0)("EmailCC").ToString().Replace("<", "").Replace(">", ""),
    '            Key .EmailBCC = dt.Rows(0)("EmailBCC").ToString().Replace("<", ""),
    '            Key .EmailFrom = dt.Rows(0)("EmailFrom").ToString().Replace("<", ""),
    '            Key .Status = dt.Rows(0)("Status").ToString().Replace("<", ""),
    '            Key .Direction = dt.Rows(0)("Direction").ToString()
    '        }

    '        Dim js As New JavaScriptSerializer()
    '            Return js.Serialize(New List(Of Object) From {result})

    '    Catch ex As Exception
    '        Logger.catchFunc("", ModuleName, "ReplyAll", ex)
    '        Return "Exception: " & ex.Message
    '    End Try
    'End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnReplyAllClick(txtFromText As String, CaseId As String) As String
        Try
            Dim dt As New DataTable
            Dim dt2 As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("SELECT TOP 1 EmailTo, EmailCC, EmailBCC, EmailFrom, Status, Direction FROM Email_Transactions WHERE CaseId = @caseid ORDER BY RecId DESC", sqlCon)
                    com.Parameters.AddWithValue("@caseid", CaseId)
                    Dim objDA As New SqlDataAdapter(com)
                    objDA.Fill(dt)
                End Using

                'If dt.Rows.Count = 0 Then
                '    Using com As New SqlCommand("SELECT TOP 1 EmailTo, EmailCC, EmailBCC, EmailFrom, Status, Direction FROM Email_Transactions WHERE CaseId = @caseid AND Direction = 'OUTBOUND' ORDER BY RecId DESC", sqlCon)
                '        com.Parameters.AddWithValue("@caseid", CaseId)
                '        Dim objDA As New SqlDataAdapter(com)
                '        objDA.Fill(dt)
                '    End Using
                'End If

                Using cmd = New SqlCommand("Select SenderAddress, ReceiverMailbox from Case_Master where CaseId = @caseid", sqlCon)
                    cmd.Parameters.AddWithValue("@caseid", CaseId)
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt2)
                    End Using
                End Using

                sqlCon.Close()
            End Using

            If dt.Rows.Count > 0 Then
                Dim result = New With {
                    Key .EmailTo = dt.Rows(0)("EmailTo").ToString().Replace("<", "").Replace(">", "").Replace(txtFromText, ""),
                    Key .EmailCC = dt.Rows(0)("EmailCC").ToString().Replace("<", "").Replace(">", ""),
                    Key .EmailBCC = dt.Rows(0)("EmailBCC").ToString().Replace("<", ""),
                    Key .EmailFrom = dt.Rows(0)("EmailFrom").ToString().Replace("<", ""),
                    Key .Status = dt.Rows(0)("Status").ToString().Replace("<", ""),
                    Key .Direction = dt.Rows(0)("Direction").ToString(),
                    Key .Sender = dt2.Rows(0)("SenderAddress").ToString()
                }

                Dim js As New JavaScriptSerializer()
                Return js.Serialize(New List(Of Object) From {result})
            Else
                Return "Exception: No email found for this case."
            End If

        Catch ex As Exception
            Return "Exception: " & ex.Message
        End Try
    End Function



    <WebMethod(EnableSession:=True)>
    Public Shared Function saveCRN(ByVal recid As String, ByVal StatusValue As String, ByVal CRNValue As String, ByVal SenderEmailAddressValue As String, ByVal caseid As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim strQuery = ""

                If StatusValue = "New" Then
                    strQuery = "Update Case_Master Set NewMsgArrived = 0, openeddate=@dt, escalationlevel=1, ownedby=@ownedby, currentuser= @ownedby, status='Pending', CRN = @crn, ModifiedDate =@dt 
                    where caseid = @caseid"

                    Dim splithdnRecentInRecIdValue = recid.Split(",")

                    For Each rec As String In splithdnRecentInRecIdValue
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Update Email_transactions Set modifieddate = @dt where recid = @recid", sqlCon)
                                com.Parameters.AddWithValue("@recid", rec)
                                com.Parameters.AddWithValue("@dt", DateTime.Now)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    Next
                Else
                    strQuery = "Update Case_Master Set CRN = @crn, ModifiedDate =@dt  where caseid = @caseid"

                End If

                If CRNValue IsNot "" Then
                    CRNValue = ClsSecurity.CheckXSS(CRNValue, "ThrowError")

                    If CRNValue = "Invalid Input" Then
                        Return CRNValue
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(strQuery, sqlCon)
                            com.Parameters.AddWithValue("@crn", CRNValue)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@caseid", caseid)
                            com.Parameters.AddWithValue("@ownedby", HttpContext.Current.Session("UserID"))
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Contacts set CRN = @crn, UpdatedOn =@dt  where emailId = @sendAdd", sqlCon)
                            com.Parameters.AddWithValue("@crn", CRNValue)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@sendAdd", SenderEmailAddressValue)
                            com.ExecuteNonQuery()
                        End Using
                    End Using
                    Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "saveCRN", "CRN updated for contact: " & SenderEmailAddressValue)
                    Return "CRN updated sucessfully."
                Else
                    Return "CRN not provided"
                End If
            Else
                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "saveCRN", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "saveCRN", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function savePhone(ByVal PhoneValue As String, ByVal SenderEmailAddressValue As String, ByVal SenderNameValue As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then


                If PhoneValue IsNot "" Then
                    PhoneValue = ClsSecurity.CheckXSS(PhoneValue, "ThrowError")

                    If PhoneValue = "Invalid Input" Then
                        Return PhoneValue
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Contacts Set ContactNumber = @ContactNumber, UpdatedOn =@mDate  where emailId = @sendAdd", sqlCon)
                            com.Parameters.AddWithValue("@ContactNumber", PhoneValue)
                            com.Parameters.AddWithValue("@mDate", DateTime.Now)
                            com.Parameters.AddWithValue("@sendAdd", SenderEmailAddressValue)
                            com.ExecuteNonQuery()
                        End Using
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "savePhone", "Phone number updated for contact: " & SenderEmailAddressValue)
                    Return "Contact updated sucessfully."
                Else
                    Return "Contact not provided"
                End If
            Else
                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "savePhone", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "savePhone", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function saveAddress(ByVal AddressValue As String, ByVal SenderEmailAddressValue As String, ByVal SenderNameValue As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                If AddressValue IsNot "" Then
                    AddressValue = ClsSecurity.CheckXSS(AddressValue, "ThrowError")

                    If AddressValue = "Invalid Input" Then
                        Return AddressValue
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Contacts Set Address = @AddressValue, UpdatedOn =@mDate  where emailId = @sendAdd", sqlCon)
                            com.Parameters.AddWithValue("@AddressValue", AddressValue)
                            com.Parameters.AddWithValue("@mDate", DateTime.Now)
                            com.Parameters.AddWithValue("@sendAdd", SenderEmailAddressValue)
                            com.ExecuteNonQuery()
                        End Using
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "saveAddress", "Address updated for contact: " & SenderEmailAddressValue)
                    Return "Address updated sucessfully."
                Else
                    Return "Address not provided"
                End If

            Else
                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "saveAddress", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "saveAddress", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function saveRefNo(StatusValue As String, RefNoValue As String, recid As String, ByVal lblCaseIdValue As String, currentuser As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then
                Dim StrBldr As New StringBuilder

                If RefNoValue IsNot "" Then
                    RefNoValue = ClsSecurity.CheckXSS(RefNoValue, "ThrowError")
                    If RefNoValue = "Invalid Input" Then
                        Return RefNoValue
                    End If

                    StrBldr.Append("Update Case_Master Set ReferenceNumber=@ref")

                    If StatusValue = "New" Then
                        StrBldr.Append(", NewMsgArrived = 0, status ='Pending',ownedby =@UserId,openeddate=@dt,escalationlevel=1")
                        Dim splithdnRecentInRecIdValue = recid.Split(",")

                        For Each rec As String In splithdnRecentInRecIdValue
                            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                sqlCon.Open()
                                Using com As New SqlCommand("Update Email_transactions Set modifieddate = @dt where recid = @recid", sqlCon)
                                    com.Parameters.AddWithValue("@recid", rec)
                                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                                    com.ExecuteNonQuery()
                                End Using
                                sqlCon.Close()
                            End Using
                        Next
                    End If

                    StrBldr.Append(", ModifiedDate =@dt where caseId = @caseId")
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(StrBldr.ToString(), sqlCon)
                            com.Parameters.AddWithValue("@UserId", currentuser)
                            com.Parameters.AddWithValue("@ref", RefNoValue)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@caseId", lblCaseIdValue)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "saveRefNo", "Case data updated for caseid: " & lblCaseIdValue)

                    Return "Reference tag updated sucessfully."
                Else
                    Return "Reference tag not provided"
                End If
            Else
                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "saveRefNo", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "saveRefNo", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function
    Protected Sub btnExitCaseOnException_Click(sender As Object, e As EventArgs)
        Try
            Dim bool As Boolean = False

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master set CurrentUser =@cUser,ModifiedDate =@dt  where caseId = @caseId ", sqlCon)
                    com.Parameters.AddWithValue("@cUser", hdnUserID.Value)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If Session("RoleTitle") = "Agent" Then
                If Context.Session("PreviousState") Is Nothing Then
                    Context.Session("PreviousState") = "Timed out"
                End If

                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (CaseId,UserId,ActivityTime,Activity,Duration,PreviousState) values (@CaseId,@UserId,@dt,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW"

            End If

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master set UserWorkingOn = 0 where currentuser =@cUser and userworkingon = 1", sqlCon)
                    com.Parameters.AddWithValue("@cUser", hdnUserID.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If bool = True Then

                If Session("RoleTitle") = "Agent" Then
                    Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
                Else
                    Response.Redirect(Session("homeIconPath"), False)
                End If

            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnExitOnEx", ex)
        End Try
    End Sub
    Private Sub BindWorkcodesTree(ByVal _MailboxId As String)
        Try
            Dim lastTreeNodeIndex As Integer = -1
            Dim lastTreeChildNodeIndex As Integer = -1
            Dim LastHeader As String = ""
            Dim lastheaderList As New Dictionary(Of Integer, String)
            Dim lastchildheaderList As New Dictionary(Of Integer, String)

            Dim dt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select w.*, categoryname, subcategoryname from Workcodes w  inner join workcode_category wc 
on w.CategoryId=wc.categoryId inner join  workcode_subcategory wsc on w.SubCategoryId=wsc.subcategoryId where wc.mailboxId = @mailboxId 
And w.status =1 And ShowInTree = 1 order by categoryname", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@mailboxId", _MailboxId)
                    objDA.Fill(dt)
                End Using
                sqlCon.Close()
            End Using

            For i = 0 To dt.Rows.Count - 1
                If i = 0 Then
                    Dim tr As New TreeNode(dt.Rows(i).Item("CategoryName"))
                    lastTreeNodeIndex += 1
                    lastTreeChildNodeIndex += 1
                    lastheaderList.Add(lastTreeNodeIndex, dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim)
                    lastchildheaderList.Add(lastTreeChildNodeIndex, dt.Rows(i).Item("SubCategoryName").ToString.ToUpper.Trim + "---" + dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim)
                    TreeView1.Nodes.Add(tr)

                    Dim tr1 As New TreeNode(dt.Rows(i).Item("SubCategoryName"))
                    TreeView1.Nodes(lastTreeNodeIndex).ChildNodes.Add(tr1)

                    Dim tr2 As New TreeNode(dt.Rows(i).Item("Description") + "-" + dt.Rows(i).Item("Workcode").ToString())
                    TreeView1.Nodes(lastTreeNodeIndex).ChildNodes(lastTreeChildNodeIndex).ChildNodes.Add(tr2)

                Else
                    Try
                        For j = 0 To lastheaderList.Count - 1
                            If lastheaderList(j) = dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim Then
                                For m = 0 To lastchildheaderList.Count - 1
                                    If lastchildheaderList(m) = dt.Rows(i).Item("SubCategoryName").ToString.ToUpper.Trim + "---" + dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim Then
                                        Dim tr3 As New TreeNode(dt.Rows(i).Item("Description") + "-" + dt.Rows(i).Item("Workcode"))
                                        TreeView1.Nodes(lastheaderList.Keys(j)).ChildNodes(lastchildheaderList.Keys(m)).ChildNodes.Add(tr3)
                                        Exit Try
                                    End If
                                Next

                                Dim tr8 As New TreeNode(dt.Rows(i).Item("SubCategoryName"))
                                lastTreeChildNodeIndex += 1
                                lastchildheaderList.Add(lastTreeChildNodeIndex, dt.Rows(i).Item("SubCategoryName").ToString.ToUpper.Trim + "---" + dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim)
                                TreeView1.Nodes(lastTreeNodeIndex).ChildNodes.Add(tr8)

                                Dim tr9 As New TreeNode(dt.Rows(i).Item("Description") + "-" + dt.Rows(i).Item("Workcode"))

                                TreeView1.Nodes(lastTreeNodeIndex).ChildNodes(lastTreeChildNodeIndex).ChildNodes.Add(tr9)
                                Exit Try
                            End If
                        Next

                        lastchildheaderList = New Dictionary(Of Integer, String)
                        lastTreeChildNodeIndex = -1
                        Dim tr1 As New TreeNode(dt.Rows(i).Item("CategoryName"))
                        lastTreeNodeIndex += 1
                        lastheaderList.Add(lastTreeNodeIndex, dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim)
                        TreeView1.Nodes.Add(tr1)

                        Dim tr As New TreeNode(dt.Rows(i).Item("SubCategoryName"))
                        lastTreeChildNodeIndex += 1
                        lastchildheaderList.Add(lastTreeChildNodeIndex, dt.Rows(i).Item("SubCategoryName").ToString.ToUpper.Trim + "---" + dt.Rows(i).Item("CategoryName").ToString.ToUpper.Trim)
                        TreeView1.Nodes(lastTreeNodeIndex).ChildNodes.Add(tr)

                        Dim tr2 As New TreeNode(dt.Rows(i).Item("Description") + "-" + dt.Rows(i).Item("Workcode").ToString())

                        TreeView1.Nodes(lastTreeNodeIndex).ChildNodes(lastTreeChildNodeIndex).ChildNodes.Add(tr2)
                        Exit Try
                    Catch ex As Exception
                        Logger.catchFunc(Session("LoginName").ToString, ModuleName, "BindWorkcodesTree", ex)
                    End Try
                End If
            Next

            processNode(TreeView1.Nodes)

        Catch ex As Exception
            Logger.catchFunc(Session("UserID").ToString, ModuleName, "BindWorkcodesTree", ex)
        Finally
            If _ClsSettings.GetSetting("expandworkcodes", systemSettings).ToLower() = "true" Then
                TreeView1.ExpandAll()
            Else
                TreeView1.CollapseAll()
            End If
        End Try

    End Sub
    Protected Sub btnMarkJunk_ServerClick(sender As Object, e As EventArgs)
        Try

            Dim junkWC = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select Workcode from workcodes where description = @desc and groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@desc", "Junk")
                    com.Parameters.AddWithValue("@groupid", Session("GroupID").ToString())
                    junkWC = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim query = "", qry = ""
            If lblStatus.Text = "New" Then
                query = "Update Case_Master set NewMsgArrived = 0, openeddate=@dt, replieddate=@dt, escalationlevel=1, status=@status, Workcode =@wcode, ownedby=@ownedby ,ModifiedDate =@dt
    where caseId = @caseId"
            Else
                query = "Update Case_Master set NewMsgArrived = 0,status=@status,Workcode =@wcode ,replieddate=@dt, ModifiedDate =@dt where caseId = @caseId"

            End If

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    com.Parameters.AddWithValue("@wcode", junkWC)
                    com.Parameters.AddWithValue("@status", "Replied")
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@ownedby", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using
            Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Value.Split(",")

            Dim IsRemoveUnJunkEntry = ""

            For Each rec As String In splithdnRecentInRecIdValue
                If IsRemoveUnJunkEntry.ToLower() = "true" Then
                    qry = "Update Cases_Workcodes set caseid = @caseId, addedon =@dt ,workcode=@wcode,userid =@userid where recid = @recid"
                Else
                    qry = "Insert into Cases_Workcodes (caseid,recid,workcode,addedon,userid,channel) values(@caseid,@recid,@wcode,@dt,@userid,'EMAIL')"
                End If
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(qry, sqlCon)

                        com.Parameters.AddWithValue("@wcode", junkWC)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@recId", rec)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

            Next

            Dim GroupName = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select g.groupid,GroupName from case_master c inner join groups g on c.groupid = g.groupid where caseid = @caseid", sqlCon)
                    com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                    GroupName = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into CasesJunkUnjunk (caseid,activity,addedon,addedby,groupname) values(@caseid,@activity,@dt,@addedby,@GroupName)", sqlCon)

                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@addedby", hdnUserID.Value & "-" & Session("UserName").ToString())
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    com.Parameters.AddWithValue("@activity", "Junk")
                    com.Parameters.AddWithValue("@GroupName", GroupName)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using



            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Email_Transactions set userid =@userid where caseId = @caseId", sqlCon)
                    com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(Context.Session("LoginName").ToString, ModuleName, "btnMarkJunk", "Caseid: " & hdnCaseId.Value & " is marked as junk")

            If Session("RoleTitle") = "Agent" Then

                If Context.Session("PreviousState") Is Nothing Then
                    Context.Session("PreviousState") = "Timed out"
                End If

                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (CaseId,UserId,ActivityTime,Activity,Duration,PreviousState) values (@CaseId,@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW"

            End If


            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update case_master set userworkingon = 0  where currentuser = @cuser and userworkingon = 1", sqlCon)
                    com.Parameters.AddWithValue("@cuser", hdnUserID.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using
            If Session("RoleTitle") = "Agent" Then

                Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)

            Else
                Response.Redirect(Session("homeIconPath"), False)
            End If


        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnMarkJunk", ex)
        End Try

    End Sub
    Protected Sub btnSaveWC_Click(sender As Object, e As EventArgs)
        Try
            If hdnFwdorReply.Value = "Forward" Then
                Logger.logActivity(Context.Session("LoginName").ToString, ModuleName, "btnSaveWC", "Forward button clicked for caseid: " & hdnCaseId.Value)


                NowForwardEmail()
                Logger.logActivity(Context.Session("LoginName").ToString, ModuleName, "btnSaveWC", "Caseid: " & hdnCaseId.Value & " is marked as forwarded")

            Else
                NowSendEmail()
            End If


        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnSaveWC", ex)
        End Try

    End Sub
    Protected Sub FetchCasesWorkcodes()
        Try
            Dim dtWorkodes As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select w.description As [WorkcodeDesc] from Cases_Workcodes cw left join [Workcodes] w On cw.workcode = w.workcode 
where caseid  = @caseId order by cw.addedon desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                    objDA.Fill(dtWorkodes)
                End Using
                sqlCon.Close()
            End Using
            If dtWorkodes.Rows.Count > 0 Then

                'lblWrkCode.Text = dtWorkodes.Rows(0)("WorkcodeDesc").ToString()
                'If dtWorkodes.Rows.Count > 1 Then
                '    lblWrkCode.Text = lblWrkCode.Text + "<br />" + dtWorkodes.Rows(1)("WorkcodeDesc").ToString() + ".."
                'Else
                '    lblWrkCode.Text = lblWrkCode.Text
                'End If
                'For Each row As DataRow In dtWorkodes.Rows
                '    lblWrkCode.ToolTip += row("WorkcodeDesc").ToString() + Environment.NewLine
                'Next

                If dtWorkodes.Rows(0)("WorkcodeDesc") = "Not Junk" Then
                    btnMarkJunk.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
                End If
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "FetchCaserWorkcodes", ex)
        End Try
    End Sub
    Protected Sub btnForwardEmail_ServerClick(sender As Object, e As EventArgs)
        Try
            Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnForward", "Forward button clicked for caseid: " & hdnCaseId.Value)
            NowForwardEmail()
            Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnForward", "Caseid: " & hdnCaseId.Value & " is marked as forwarded")
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnForward", ex)
        End Try
    End Sub
    Protected Sub NowSendEmail()

        Try

            Dim EMSChatFilesPath As String = ConfigurationManager.AppSettings("EMSChatFilesPath") & "\"
            Dim AttachmentsURL As String = ConfigurationManager.AppSettings("AttachmentsURL")
            Dim _EmailId As String = "", _Password As String = "", _SmtpPort = "", _EmailUsername = "", _MailboxId = ""
            Dim _GroupId = "", _GroupName = "", _EnableOutgoingSSL = "", _OutgoingServer = "", _IfDicAllowed = ""
            Dim dtMailboxSetting As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select MailboxId,EmailId,m.GroupId,Password,GroupName,EnableOutgoingSSL,OutgoingServer,SmtpPort,EmailUsername,AddDictionary
from Mailboxes m inner join groups g on m.groupid = g.groupid where EmailId = @EmailId and m.status = 1", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@EmailId", txtFrom.Text)
                    objDA.Fill(dtMailboxSetting)
                End Using
                sqlCon.Close()
            End Using

            If dtMailboxSetting.Rows.Count > 0 Then

                _EmailId = dtMailboxSetting.Rows(0)("EmailId").ToString()
                _GroupId = dtMailboxSetting.Rows(0)("GroupId").ToString()
                _GroupName = dtMailboxSetting.Rows(0)("GroupName").ToString()
                _MailboxId = dtMailboxSetting.Rows(0)("MailboxId").ToString()
                _Password = dtMailboxSetting.Rows(0)("Password").ToString()
                _Password = _ClsEncryption.DecryptData(_Password)
                _EnableOutgoingSSL = dtMailboxSetting.Rows(0)("EnableOutgoingSSL").ToString()
                _OutgoingServer = dtMailboxSetting.Rows(0)("OutgoingServer").ToString()
                _SmtpPort = dtMailboxSetting.Rows(0)("SmtpPort").ToString()
                _EmailUsername = dtMailboxSetting.Rows(0)("EmailUsername").ToString()
                _IfDicAllowed = dtMailboxSetting.Rows(0)("AddDictionary").ToString()
            End If

            Dim txtToValue = txtTo.Text
            Dim bodyy As String = "", emailBodyInDB = "", emailtextbodyinDB = ""
            bodyy = txtBody.Value
            emailBodyInDB = txtBody.Value
            emailtextbodyinDB = txtBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace("nbsp", " ")
            emailtextbodyinDB = Regex.Replace(emailtextbodyinDB, "<.*?>", String.Empty)
            emailtextbodyinDB = Regex.Replace(emailtextbodyinDB, "[^0-9a-zA-Z\._ ]", String.Empty).Trim()
            Dim allowedFormatList = _ClsSettings.GetSetting("allowedattachmentformats", systemSettings).Split(";")

            Dim Notallowed = 0

            If FileUpload1.HasFiles Then
                For Each uploadedFile As HttpPostedFile In FileUpload1.PostedFiles
                    Dim x = IO.Path.GetExtension(uploadedFile.FileName)

                    If allowedFormatList.Contains(x, StringComparer.CurrentCultureIgnoreCase) Then
                        Notallowed = 0
                    Else
                        Notallowed = 1
                        Exit For
                    End If
                Next
            End If



            Dim whichb = hdnWhichBtn.Value

            If Notallowed = 1 Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "FileNotAllowedPopUp('" & whichb & "');", True)
                Exit Sub
            End If

            Dim filesize As Double = FileUpload1.FileContent.Length

            If filesize > (_ClsSettings.GetSetting("fileuploadsize", systemSettings) * 1048576) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "FileSizePopUp('" & whichb & "');", True)
                Exit Sub

            Else

                Dim imageExtension = "", imageExtensionType = ""
                Dim Smtp_Client As New SmtpClient(_OutgoingServer, _SmtpPort)
                Dim e_mail As New MailMessage()
                Smtp_Client.UseDefaultCredentials = False
                Smtp_Client.Credentials = New Net.NetworkCredential(_EmailId, _Password)
                Smtp_Client.EnableSsl = _EnableOutgoingSSL

                e_mail = New MailMessage()

                Dim updatedSubject As String = lblEmailSubject.Text

                e_mail.From = New MailAddress(_EmailId, _EmailUsername)
                Dim txtAddList = New List(Of String)

                If txtToValue <> "" Then
                    Dim arrysendTo() As String = txtToValue.Split(";")
                    For Each sndTo In arrysendTo
                        If sndTo = " " Or sndTo = "" Then Continue For
                        e_mail.To.Add(sndTo)
                        txtAddList.Add(sndTo.TrimStart(" "))
                    Next
                End If
                updatedSubject = updatedSubject.Replace(vbCr, "").Replace(vbLf, "")
                e_mail.Subject = updatedSubject

                If txtCc.Text <> "" Then
                    Dim arryCC() As String = txtCc.Text.Split(";")
                    For Each cc In arryCC
                        If cc = " " Or cc = "" Then Continue For
                        e_mail.CC.Add(cc)
                        txtAddList.Add(cc.TrimStart(" "))
                    Next
                End If

                If txtBcc.Text <> "" Then
                    Dim arryBCC() As String = txtBcc.Text.Split(";")
                    For Each bcc In arryBCC
                        If bcc = " " Or bcc = "" Then Continue For
                        e_mail.Bcc.Add(bcc)
                        txtAddList.Add(bcc.TrimStart(" "))
                    Next
                End If

                If _IfDicAllowed.ToLower() = "true" Then
                    Dim dtA As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select Address from EmailAddresses where MailboxId = @MailboxId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@MailboxId", _MailboxId)
                            objDA.Fill(dtA)
                        End Using
                        sqlCon.Close()
                    End Using

                    Dim FilteredAddList = New List(Of String)

                    For Each row As DataRow In dtA.Rows
                        If txtAddList.Contains(row.Item("Address").ToString, StringComparer.CurrentCultureIgnoreCase) Then
                            txtAddList.Remove(row.Item("Address").ToString)
                        End If
                    Next

                    For Each item As String In txtAddList
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Insert into EmailAddresses (Address,MailboxId) values (@Address,@MailboxId) ", sqlCon)
                                com.Parameters.AddWithValue("@Address", item)
                                com.Parameters.AddWithValue("@MailboxId", _MailboxId)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    Next
                End If
                Dim RegexObj As New Regex("<img[^>]+src=[""']([^""']+)[""']", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

                Dim MatchResults As Match = RegexObj.Match(bodyy)
                Dim o = 0
                Dim endIndex As Integer = 0
                Dim endIndexToRemove As Integer = 0
                Dim finaBase64 = ""
                Dim inlineLogoList As New List(Of LinkedResource)
                Try
                    While MatchResults.Success
                        Dim indexPosition = bodyy.IndexOf(MatchResults.Value)

                        If bodyy.Contains(MatchResults.Value) Then
                            Dim ei = bodyy.IndexOf(">", indexPosition)
                            Dim ToRemove = bodyy.Substring(indexPosition, (ei + 1) - indexPosition)
                            bodyy = bodyy.Replace(ToRemove, String.Empty)
                        End If

                        If MatchResults.Value.Contains(":") AndAlso Not (MatchResults.Value.Contains("http://") Or MatchResults.Value.Contains("https://")) Then

                            Dim arr() = MatchResults.Value.Split(":")
                            If arr(1).Contains(";") Then
                                endIndex = arr(1).IndexOf(";", 0)
                            ElseIf arr(1).Contains("@") Then
                                endIndex = arr(1).IndexOf("@", 0)
                            Else
                                endIndex = arr(arr.Count - 1).IndexOf("""")
                            End If
                            If endIndex = 0 Then
                            Else
                                imageExtensionType = arr(1).Substring(0, (endIndex) - 0)
                            End If

                            If MatchResults.Value.Contains(",") Then
                                endIndexToRemove = MatchResults.Value.IndexOf(",", 0)
                            End If

                            If imageExtensionType = "image/jpeg" Or imageExtensionType.Contains(".jpg") Then
                                imageExtensionType = "image/jpeg"
                                imageExtension = ".jpg"
                            ElseIf imageExtensionType = "image/png" Or imageExtensionType.Contains(".png") Then
                                imageExtensionType = "image/png"
                                imageExtension = ".png"
                            ElseIf imageExtensionType = "image/gif" Or imageExtensionType.Contains(".gif") Then
                                imageExtensionType = "image/gif"
                                imageExtension = ".gif"
                            End If

                            Dim contentToRemove = MatchResults.Value.Substring(0, endIndexToRemove + 1 - 0)
                            finaBase64 = MatchResults.Value.Replace(contentToRemove, String.Empty)
                            finaBase64 = finaBase64.Replace("""", String.Empty).Replace(" ", "").Replace("-", "+").Replace("_", "/")
                            finaBase64 = finaBase64.TrimStart


                            If imageExtension = "" Then
                                imageExtension = ".jpg"
                            End If

                            Dim emip = EMSChatFilesPath & "Email/" & DateTime.Now.ToString("ddMMyyyyhhmmss") & imageExtension
                            File.WriteAllBytes(emip, Convert.FromBase64String(finaBase64))
                            Dim inlineLogo = New LinkedResource(emip)
                            inlineLogo.ContentId = Guid.NewGuid().ToString()
                            inlineLogo.TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                            bodyy = bodyy.Insert(indexPosition, String.Format("<img src=""cid:{0}"" />", inlineLogo.ContentId))

                            inlineLogoList.Add(inlineLogo)

                        ElseIf MatchResults.Value.Contains("src=") Then

                            Dim arr() = MatchResults.Value.Split("""")
                            Dim srcValue = arr(3)
                            Dim emip = srcValue.Replace(AttachmentsURL, EMSChatFilesPath)
                            Dim AttachmentPath = srcValue
                            Dim inlineLogo = New LinkedResource(emip)
                            inlineLogo.ContentId = Guid.NewGuid().ToString()
                            inlineLogo.TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                            bodyy = bodyy.Insert(indexPosition, String.Format("<img src=""cid:{0}"" />", inlineLogo.ContentId))

                        End If

                        MatchResults = MatchResults.NextMatch()
                        o = o + 1
                    End While
                Catch ex As Exception
                    'Logger.catchFunc( Session("LoginName").ToString, ModuleName, "btn_Send", ex)
                End Try
                Dim View = AlternateView.CreateAlternateViewFromString(bodyy, Nothing, "text/html")
                If inlineLogoList.Count > 0 Then
                    For a As Integer = 0 To inlineLogoList.Count - 1
                        View.LinkedResources.Add(inlineLogoList(a))
                    Next
                End If
                e_mail.AlternateViews.Add(View)
                e_mail.Body = bodyy
                e_mail.IsBodyHtml = True

                If FileUpload1.HasFiles Then
                    For Each uploadedFile As HttpPostedFile In FileUpload1.PostedFiles
                        e_mail.Attachments.Add(New Attachment(uploadedFile.InputStream, uploadedFile.FileName))
                    Next
                End If

                If chkSendAttachments.Checked Then
                    Try
                        Dim dt As New DataTable
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("SELECT * FROM Attachments WHERE recid = @recid and isembeddedimage = 0", sqlCon)
                                Dim objDA As New SqlDataAdapter
                                objDA.SelectCommand = com
                                com.Parameters.AddWithValue("@recid", hdnRecentInRecId.Value.Split(",")(hdnRecentInRecId.Value.Split(",").Count - 1))
                                objDA.Fill(dt)
                            End Using
                            sqlCon.Close()
                        End Using
                        Dim bytes As Byte()
                        If dt.Rows.Count > 0 Then
                            For Each item In dt.Rows
                                Dim AttURLString = item("Attachment").ToString()

                                bytes = GetImagefromURL(AttURLString)
                                Dim stream As New MemoryStream(bytes)
                                e_mail.Attachments.Add(New Attachment(stream, item("name").ToString()))

                            Next
                        End If
                    Catch ex As Exception
                    End Try
                End If
                Smtp_Client.Send(e_mail)

                Dim bool As Boolean
                Dim emailRecId As Integer, saveEmailRecId As String = ""

                Dim vIn As String = e_mail.Body
                Dim vOut() As Byte = System.Text.Encoding.UTF8.GetBytes(vIn)

                e_mail.Body = e_mail.Body.Replace("'", "''")

                emailBodyInDB = emailBodyInDB.Replace("'", "''")

                Dim trans_Direction As String = ""
                Dim existing As Boolean = 0
                If Not Request.QueryString("existingCase") Is Nothing Then
                    trans_Direction = "Outbound"
                    If Request.QueryString("existingCase") = "OutboundExisting" Then
                        existing = True
                    Else
                        existing = False
                    End If
                Else
                    trans_Direction = "OUT"
                End If

                Dim channelid As String = _clsDBAccess.GetScalar("SELECT channelid FROM Channels WHERE channel = 'EMAIL'")

                Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Value.Split(",")
                Dim cnnt = 0
                cnnt = splithdnRecentInRecIdValue.Count

                Dim flag As Integer = 0
                Dim qqrryy As String = ""
                For Each rec As String In splithdnRecentInRecIdValue
                    If flag = 0 Then
                        qqrryy = "Insert into [Email_Transactions] (channelid,groupid,groupname,sentdate,LastIncomingRecId,IfExisting,CaseId, EmailTo , EmailCC, EmailBCC,EmailSubject,EmailBody,EmailTextBody,CreatedDate,Status,Direction,EmailFromName,EmailFrom,userid,isforwarded)
         output INSERTED.recID values (@channelid,@groupid,@groupname,@dt,@LastIncomingRecId,@IfExisting,@caseId , @emailTo, @emailCC, @emailBC, @emailSub, @emailBody,@emailTextBody,@dt,'New',@direction,@replyEmailUser,@from,@userid,0)"
                    ElseIf flag = 1 Then
                        qqrryy = "Insert into [Email_Transactions] (channelid,groupid,groupname,testflag,sentdate,LastIncomingRecId,IfExisting,CaseId, EmailTo , EmailCC, EmailBCC,EmailSubject,EmailBody,EmailTextBody,CreatedDate,Status,Direction,EmailFromName,EmailFrom,userid,isforwarded)
         output INSERTED.recID values (@channelid,@groupid,@groupname,1,@dt,@LastIncomingRecId,@IfExisting,@caseId , @emailTo, @emailCC, @emailBC, @emailSub, @emailBody,@emailTextBody,@dt,'New',@direction,@replyEmailUser,@from,@userid,0)"
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(qqrryy, sqlCon)

                            com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                            com.Parameters.AddWithValue("@emailTo", e_mail.To.ToString)
                            com.Parameters.AddWithValue("@emailCC", e_mail.CC.ToString)
                            com.Parameters.AddWithValue("@emailBC", e_mail.Bcc.ToString())
                            com.Parameters.AddWithValue("@emailSub", e_mail.Subject)
                            com.Parameters.AddWithValue("@emailBody", emailBodyInDB)
                            com.Parameters.AddWithValue("@emailTextBody", emailtextbodyinDB)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@direction", trans_Direction)
                            com.Parameters.AddWithValue("@from", txtFrom.Text)
                            com.Parameters.AddWithValue("@replyEmailUser", _EmailUsername)
                            com.Parameters.AddWithValue("@userid", Session("UserID").ToString)
                            com.Parameters.AddWithValue("@IfExisting", existing)
                            com.Parameters.AddWithValue("@LastIncomingRecId", rec)
                            com.Parameters.AddWithValue("@groupid", _GroupId)
                            com.Parameters.AddWithValue("@groupname", _GroupName)
                            com.Parameters.AddWithValue("@channelid", channelid)
                            emailRecId = Convert.ToInt32(com.ExecuteScalar())
                            bool = True
                        End Using
                        sqlCon.Close()
                    End Using
                    If flag = 0 Then
                        saveEmailRecId = emailRecId
                    Else
                        saveEmailRecId += ", " & emailRecId
                    End If
                    flag = 1
                Next

                workcodespopup(saveEmailRecId, emailRecId)

                If Not e_mail.Attachments.Count = 0 Then
                    For Each postedFile As Attachment In e_mail.Attachments

                        Dim bytes As Byte()

                        Dim fs As Stream = postedFile.ContentStream
                        Using br As New BinaryReader(fs)
                            fs.Position = 0
                            bytes = br.ReadBytes(Convert.ToInt32(fs.Length))
                        End Using

                        Dim AttachmentPath = EMSChatFilesPath & "Email/" & DateTime.Now.ToString("ddMMyyyyhhmmss") & "_" & postedFile.Name
                        File.WriteAllBytes(AttachmentPath, bytes)

                        Dim AttachmentPathBody = AttachmentPath.Replace(EMSChatFilesPath, AttachmentsURL)
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()

                            Using com As New SqlCommand("Insert into [Attachments] (Direction, RecId, isembeddedimage, Attachment, ContentType, Name) values ('URL', @emailRecID,0, @Attachment,@ContentType,@Name )", sqlCon)
                                com.Parameters.AddWithValue("@emailRecID", saveEmailRecId.Split(",")(0))
                                com.Parameters.AddWithValue("@Attachment", AttachmentPathBody)
                                com.Parameters.AddWithValue("@ContentType", postedFile.ContentType.MediaType.ToString())
                                com.Parameters.AddWithValue("@Name", postedFile.Name)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    Next

                End If

                If bool = True Then
                    Dim strQuery = ""
                    If lblStatus.Text = "New" Then
                        strQuery = "update [Case_Master] Set userworkingon = 0,NewMsgArrived = 0,SmtpExceptionOccurred = 0,lasttransactiondate = @dt, status='Pending', ReplySent = 1, 
ModifiedDate =@dt ,openeddate=@dt , escalationlevel=1 ,ownedby =@userid, currentuser=@userid, isforwarded=0 where caseId = @caseId"
                    Else
                        strQuery = "update [Case_Master] Set userworkingon = 0,SmtpExceptionOccurred = 0,lasttransactiondate = @dt,NewMsgArrived = 0,ReplySent = 1, ModifiedDate =@dt ,ownedby =@userid,
isforwarded=0 where caseId = @caseId"
                    End If

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(strQuery, sqlCon)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                            com.Parameters.AddWithValue("@status", lblStatus.Text)
                            com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    If trans_Direction = "Outbound" And existing = True Then
                        Logger.logActivity(Session("LoginName").ToString, ModuleName, "NowSendEmail", "Existing outbound email sent for the caseid: " & hdnCaseId.Value & " ,subject: " & lblEmailSubject.Text & " ,to email address: " & txtToValue & " ,cc email addresses: " & txtCc.Text & " ,bcc email addresses: " & txtBcc.Text)
                    ElseIf trans_Direction = "Outbound" And existing = False Then
                        Logger.logActivity(Session("LoginName").ToString, ModuleName, "NowSendEmail", "Outbound email generated for the caseid: " & hdnCaseId.Value & " ,subject: " & lblEmailSubject.Text & " ,to email address: " & txtToValue & " ,cc email addresses: " & txtCc.Text & " ,bcc email addresses: " & txtBcc.Text)
                    ElseIf trans_Direction = "OUT" Then
                        Logger.logActivity(Session("LoginName").ToString, ModuleName, "NowSendEmail", "Reply sent for the caseid: " & hdnCaseId.Value & " ,subject: " & lblEmailSubject.Text & " ,to email address: " & txtToValue & " ,cc email addresses: " & txtCc.Text & " ,bcc email addresses: " & txtBcc.Text)
                    End If

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "EmailSentPopUp();", True)

                End If
            End If

        Catch smtpex As SmtpException
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnSendEmail", smtpex)
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update case_master set SmtpExceptionOccurred = 1 where caseid = @caseid ", sqlCon)
                    com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "EmailSentExceptionPopUp('" & smtpex.Message.ToString() & "');", True)
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "btnSendEmail", ex)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "EmailSentExceptionPopUp('" & ex.Message.ToString().Replace("'", "") & "');", True)

        End Try
    End Sub
    Protected Sub NowForwardEmail()

        Try
            Dim EMSChatFilesPath As String = ConfigurationManager.AppSettings("EMSChatFilesPath") & "\"
            Dim AttachmentsURL As String = ConfigurationManager.AppSettings("AttachmentsURL")
            Dim _EmailId As String = "", _Password As String = "", _SmtpPort = "", _EmailUsername = "", _MailboxId = ""
            Dim _GroupId = "", _GroupName = "", _EnableOutgoingSSL = "", _OutgoingServer = "", _IfDicAllowed = ""
            Dim dtMailboxSetting As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select MailboxId,EmailId,m.GroupId,Password,GroupName,EnableOutgoingSSL,OutgoingServer,SmtpPort,EmailUsername,AddDictionary from Mailboxes m inner join groups g on m.groupid = g.groupid where EmailId = @EmailId and m.status = 1", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@EmailId", txtFrom.Text)
                    objDA.Fill(dtMailboxSetting)
                End Using
                sqlCon.Close()
            End Using

            If dtMailboxSetting.Rows.Count > 0 Then

                _EmailId = dtMailboxSetting.Rows(0)("EmailId").ToString()
                _GroupId = dtMailboxSetting.Rows(0)("GroupId").ToString()
                _GroupName = dtMailboxSetting.Rows(0)("GroupName").ToString()
                _MailboxId = dtMailboxSetting.Rows(0)("MailboxId").ToString()
                _Password = dtMailboxSetting.Rows(0)("Password").ToString()
                _Password = _ClsEncryption.DecryptData(_Password)
                _EnableOutgoingSSL = dtMailboxSetting.Rows(0)("EnableOutgoingSSL").ToString()
                _OutgoingServer = dtMailboxSetting.Rows(0)("OutgoingServer").ToString()
                _SmtpPort = dtMailboxSetting.Rows(0)("SmtpPort").ToString()
                _EmailUsername = dtMailboxSetting.Rows(0)("EmailUsername").ToString()
                _IfDicAllowed = dtMailboxSetting.Rows(0)("AddDictionary").ToString()
            End If
            Dim txtToValue = txtTo.Text
            Dim bodyy As String = "", emailBodyInDB As String = ""
            bodyy = txtBody.Value
            emailBodyInDB = txtBody.Value

            Dim allowedFormatList = _ClsSettings.GetSetting("allowedattachmentformats", systemSettings).Split(";")
            Dim Notallowed = 0
            If FileUpload1.HasFiles Then
                For Each uploadedFile As HttpPostedFile In FileUpload1.PostedFiles
                    Dim x = IO.Path.GetExtension(uploadedFile.FileName)
                    If allowedFormatList.Contains(x, StringComparer.CurrentCultureIgnoreCase) Then
                        Notallowed = 0
                    Else
                        Notallowed = 1
                        Exit For
                    End If
                Next
            End If
            Dim whichb = hdnWhichBtn.Value
            If Notallowed = 1 Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "FileNotAllowedPopUp('" & whichb & "');", True)
                Exit Sub
            End If

            Dim filesize As Double = FileUpload1.FileContent.Length
            If filesize > (_ClsSettings.GetSetting("fileuploadsize", systemSettings) * 1048576) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "FileSizePopUp('" & whichb & "');", True)
                Exit Sub
            Else

                Dim imageExtension = "", imageExtensionType = ""
                Dim Smtp_Client As New SmtpClient(_OutgoingServer, _SmtpPort)
                Dim e_mail As New MailMessage()
                Smtp_Client.UseDefaultCredentials = False
                Smtp_Client.Credentials = New Net.NetworkCredential(_EmailId, _Password)
                Smtp_Client.EnableSsl = _EnableOutgoingSSL

                e_mail = New MailMessage()

                Dim updatedSubject As String = lblEmailSubject.Text

                e_mail.From = New MailAddress(_EmailId, _EmailUsername)
                Dim txtAddList = New List(Of String)

                'If txtToValue <> "" Then
                '    Dim arrysendTo() As String = txtToValue.Split(";")
                '    For Each sndTo In arrysendTo
                '        If sndTo = " " Or sndTo = "" Then Continue For

                '        e_mail.To.Add(sndTo)
                '        txtAddList.Add(sndTo.TrimStart(" "))
                '    Next
                'End If

                If txtToValue <> "" Then
                    Dim arrysentTo() As String = txtToValue.Split(New Char() {";"c}, StringSplitOptions.RemoveEmptyEntries)

                    Dim ValidEmails = arrysentTo.Where(Function(x) Not String.IsNullOrWhiteSpace(x)).ToList()

                    If ValidEmails.Count > 1 Then
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "MutipleToEmailsNotAllowed();", True)
                        Exit Sub
                    End If

                    For Each sndTo In ValidEmails
                        e_mail.To.Add(sndTo.Trim())
                        txtAddList.Add(sndTo.Trim())
                    Next

                End If


                updatedSubject = updatedSubject.Replace(vbCr, "").Replace(vbLf, "")
                e_mail.Subject = updatedSubject

                If txtCc.Text <> "" Then
                    Dim arryCC() As String = txtCc.Text.Split(";")
                    For Each cc In arryCC
                        If cc = " " Or cc = "" Then Continue For
                        e_mail.CC.Add(cc)
                        txtAddList.Add(cc.TrimStart(" "))
                    Next
                End If

                If txtBcc.Text <> "" Then
                    Dim arryBCC() As String = txtBcc.Text.Split(";")
                    For Each bcc In arryBCC
                        If bcc = " " Or bcc = "" Then Continue For
                        txtAddList.Add(bcc)
                        e_mail.Bcc.Add(bcc.TrimStart(" "))

                    Next
                End If
                If _IfDicAllowed.ToLower() = "true" Then
                    Dim dtA As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select Address from EmailAddresses  where mailboxid = @mailboxid", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@mailboxid", _MailboxId)
                            objDA.Fill(dtA)
                        End Using
                        sqlCon.Close()
                    End Using

                    Dim FilteredAddList = New List(Of String)

                    For Each row As DataRow In dtA.Rows
                        If txtAddList.Contains(row.Item("Address").ToString, StringComparer.CurrentCultureIgnoreCase) Then
                            txtAddList.Remove(row.Item("Address").ToString)
                        End If
                    Next

                    For Each item As String In txtAddList
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Insert into EmailAddresses  (Address,mailboxid) values (@Address,@mailboxid) ", sqlCon)
                                com.Parameters.AddWithValue("@Address", item)
                                com.Parameters.AddWithValue("@mailboxid", _MailboxId)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    Next
                End If
                Dim RegexObj As New Regex("<img[^>]+src=[""']([^""']+)[""']", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

                Dim MatchResults As Match = RegexObj.Match(bodyy)
                Dim o = 0
                Dim endIndex As Integer = 0
                Dim endIndexToRemove As Integer = 0
                Dim finaBase64 = ""
                Dim inlineLogoList As New List(Of LinkedResource)
                Try
                    While MatchResults.Success
                        Dim indexPosition = bodyy.IndexOf(MatchResults.Value)

                        If bodyy.Contains(MatchResults.Value) Then
                            Dim ei = bodyy.IndexOf(">", indexPosition)
                            Dim ToRemove = bodyy.Substring(indexPosition, (ei + 1) - indexPosition)
                            bodyy = bodyy.Replace(ToRemove, String.Empty)
                        End If

                        If MatchResults.Value.Contains(":") AndAlso Not (MatchResults.Value.Contains("http://") Or MatchResults.Value.Contains("https://")) Then

                            Dim arr() = MatchResults.Value.Split(":")
                            If arr(1).Contains(";") Then
                                endIndex = arr(1).IndexOf(";", 0)
                            ElseIf arr(1).Contains("@") Then
                                endIndex = arr(1).IndexOf("@", 0)
                            Else
                                endIndex = arr(arr.Count - 1).IndexOf("""")
                            End If
                            If endIndex = 0 Then
                            Else
                                imageExtensionType = arr(1).Substring(0, (endIndex) - 0)
                            End If

                            If MatchResults.Value.Contains(",") Then
                                endIndexToRemove = MatchResults.Value.IndexOf(",", 0)
                            End If

                            If imageExtensionType = "image/jpeg" Or imageExtensionType.Contains(".jpg") Then
                                imageExtensionType = "image/jpeg"
                                imageExtension = ".jpg"
                            ElseIf imageExtensionType = "image/png" Or imageExtensionType.Contains(".png") Then
                                imageExtensionType = "image/png"
                                imageExtension = ".png"
                            ElseIf imageExtensionType = "image/gif" Or imageExtensionType.Contains(".gif") Then
                                imageExtensionType = "image/gif"
                                imageExtension = ".gif"
                            End If

                            Dim contentToRemove = MatchResults.Value.Substring(0, endIndexToRemove + 1 - 0)
                            finaBase64 = MatchResults.Value.Replace(contentToRemove, String.Empty)
                            finaBase64 = finaBase64.Replace("""", String.Empty).Replace(" ", "").Replace("-", "+").Replace("_", "/")
                            finaBase64 = finaBase64.TrimStart


                            If imageExtension = "" Then
                                imageExtension = ".jpg"
                            End If

                            Dim emip = EMSChatFilesPath & "Email/" & DateTime.Now.ToString("ddMMyyyyhhmmss") & imageExtension
                            File.WriteAllBytes(emip, Convert.FromBase64String(finaBase64))
                            Dim inlineLogo = New LinkedResource(emip)
                            inlineLogo.ContentId = Guid.NewGuid().ToString()
                            inlineLogo.TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                            bodyy = bodyy.Insert(indexPosition, String.Format("<img src=""cid:{0}"" />", inlineLogo.ContentId))

                            inlineLogoList.Add(inlineLogo)

                        ElseIf MatchResults.Value.Contains("src=") Then

                            Dim arr() = MatchResults.Value.Split("""")

                            Dim srcValue = arr(3)
                            Dim emip = srcValue.Replace(AttachmentsURL, EMSChatFilesPath)
                            Dim inlineLogo = New LinkedResource(emip)
                            inlineLogo.ContentId = Guid.NewGuid().ToString()
                            inlineLogo.TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                            bodyy = bodyy.Insert(indexPosition, String.Format("<img src=""cid:{0}"" />", inlineLogo.ContentId))

                        End If

                        MatchResults = MatchResults.NextMatch()
                        o = o + 1
                    End While
                Catch ex As Exception
                    'Logger.catchFunc( Session("LoginName").ToString, ModuleName, "btn_Send", ex)
                End Try
                Dim View = AlternateView.CreateAlternateViewFromString(bodyy, Nothing, "text/html")
                If inlineLogoList.Count > 0 Then
                    For a As Integer = 0 To inlineLogoList.Count - 1
                        View.LinkedResources.Add(inlineLogoList(a))
                    Next
                End If
                e_mail.AlternateViews.Add(View)
                e_mail.Body = bodyy
                e_mail.IsBodyHtml = True

                If FileUpload1.HasFiles Then
                    For Each uploadedFile As HttpPostedFile In FileUpload1.PostedFiles
                        If Not uploadedFile.ContentLength = 0 Then
                            e_mail.Attachments.Add(New Attachment(uploadedFile.InputStream, uploadedFile.FileName))
                        End If
                    Next
                End If
                If chkSendAttachments.Checked Then
                    Try
                        Dim dt As New DataTable
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("SELECT * FROM Attachments WHERE recid = @recid and isembeddedimage = 0", sqlCon)
                                Dim objDA As New SqlDataAdapter
                                objDA.SelectCommand = com
                                com.Parameters.AddWithValue("@recid", hdnRecentInRecId.Value.Split(",")(hdnRecentInRecId.Value.Split(",").Count - 1))
                                objDA.Fill(dt)
                            End Using
                            sqlCon.Close()
                        End Using
                        Dim bytes As Byte()
                        If dt.Rows.Count > 0 Then
                            For Each item In dt.Rows
                                Dim AttURLString = item("Attachment").ToString()

                                bytes = GetImagefromURL(AttURLString)
                                Dim stream As New MemoryStream(bytes)
                                e_mail.Attachments.Add(New Attachment(stream, item("name").ToString()))
                            Next
                        End If
                    Catch ex As Exception
                    End Try
                End If
                Smtp_Client.Send(e_mail)

                Dim bool As Boolean
                Dim emailRecId As Integer, saveEmailRecId As String = ""

                Dim vIn As String = e_mail.Body
                Dim vOut() As Byte = System.Text.Encoding.UTF8.GetBytes(vIn)

                e_mail.Body = e_mail.Body.Replace("'", "''")
                emailBodyInDB = emailBodyInDB.Replace("'", "''")

                Dim trans_Direction As String = ""
                Dim existing As Boolean = 0
                If Not Request.QueryString("existingCase") Is Nothing Then
                    trans_Direction = "Outbound"
                    If Request.QueryString("existingCase") = "OutboundExisting" Then
                        existing = True
                    Else
                        existing = False
                    End If
                Else
                    trans_Direction = "OUT"
                End If
                Dim channelid As String = _clsDBAccess.GetScalar("SELECT channelid FROM Channels WHERE channel = 'EMAIL'")

                Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Value.Split(",")
                Dim cnnt = 0
                cnnt = splithdnRecentInRecIdValue.Count


                Dim flag As Integer = 0
                Dim qry As String = ""
                For Each rec As String In splithdnRecentInRecIdValue
                    If flag = 0 Then
                        qry = "Insert into [Email_Transactions] (channelid,groupid,groupname,sentdate,LastIncomingRecId,IfExisting,CaseId, EmailTo , EmailCC, EmailBCC,EmailSubject,EmailBody,CreatedDate,
Status,Direction,EmailFromName,EmailFrom,userid,isforwarded)
         output INSERTED.recID values (@channelid,@groupid,@groupname,@dt,@LastIncomingRecId,@IfExisting,@caseId , @emailTo, @emailCC, @emailBC, @emailSub, @emailBody,@dt,'New',@direction,@replyEmailUser,
@from,@userid,1)"
                    ElseIf flag = 1 Then
                        qry = "Insert into [Email_Transactions] (channelid,groupid,groupname,testflag,sentdate,LastIncomingRecId,IfExisting,CaseId, EmailTo , EmailCC, EmailBCC,EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,EmailFrom,userid,isforwarded)
         output INSERTED.recID values (@channelid,@groupid,@groupname,1,@dt,@LastIncomingRecId,@IfExisting,@caseId , @emailTo, @emailCC, @emailBC, @emailSub, @emailBody,@dt,'New',@direction,
@replyEmailUser,@from,@userid,1)"
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(qry, sqlCon)

                            com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                            com.Parameters.AddWithValue("@emailTo", e_mail.To.ToString)
                            com.Parameters.AddWithValue("@emailCC", e_mail.CC.ToString)
                            com.Parameters.AddWithValue("@emailBC", e_mail.Bcc.ToString())
                            com.Parameters.AddWithValue("@emailSub", e_mail.Subject)
                            com.Parameters.AddWithValue("@emailBody", emailBodyInDB)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@direction", trans_Direction)
                            com.Parameters.AddWithValue("@from", txtFrom.Text)
                            com.Parameters.AddWithValue("@replyEmailUser", _EmailUsername)
                            com.Parameters.AddWithValue("@userid", Session("UserID").ToString)
                            com.Parameters.AddWithValue("@IfExisting", existing)
                            com.Parameters.AddWithValue("@LastIncomingRecId", rec)
                            com.Parameters.AddWithValue("@groupid", _GroupId)
                            com.Parameters.AddWithValue("@groupname", _GroupName)
                            com.Parameters.AddWithValue("@channelid", channelid)

                            emailRecId = Convert.ToInt32(com.ExecuteScalar())
                            bool = True
                        End Using
                        sqlCon.Close()
                    End Using

                    If flag = 0 Then
                        saveEmailRecId = emailRecId
                    Else
                        saveEmailRecId += ", " & emailRecId
                    End If

                    flag = 1
                Next

                Dim showWorkcodes As Boolean = True
                Boolean.TryParse(hdnShowForwardCodes.Value, showWorkcodes)

                If showWorkcodes Then
                    workcodespopup(saveEmailRecId, emailRecId)
                Else
                    forwardworkcodes(_GroupId, saveEmailRecId, emailRecId)
                End If




                'If _ClsSettings.GetSetting("ShowWorkcodesOnForward", systemSettings).ToLower() = "true" Then
                '    workcodespopup(saveEmailRecId, emailRecId)
                'Else
                '    forwardworkcodes(_GroupId, saveEmailRecId, emailRecId)
                'End If
                If Not e_mail.Attachments.Count = 0 Then
                    For Each postedFile As Attachment In e_mail.Attachments

                        Dim bytes As Byte()

                        Dim fs As Stream = postedFile.ContentStream
                        Using br As New BinaryReader(fs)
                            fs.Position = 0
                            bytes = br.ReadBytes(Convert.ToInt32(fs.Length))
                        End Using


                        Dim AttachmentPath = EMSChatFilesPath & "Email/" & DateTime.Now.ToString("ddMMyyyyhhmmss") & "_" & postedFile.Name
                        File.WriteAllBytes(AttachmentPath, bytes)

                        Dim AttachmentPathBody = AttachmentPath.Replace(EMSChatFilesPath, AttachmentsURL)
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()

                            Using com As New SqlCommand("Insert into [Attachments] (Direction, RecId, isembeddedimage, Attachment, ContentType, Name) values ('URL', @emailRecID,0, @Attachment,@ContentType,@Name )", sqlCon)
                                com.Parameters.AddWithValue("@emailRecID", saveEmailRecId.Split(",")(0))
                                com.Parameters.AddWithValue("@Attachment", AttachmentPathBody)
                                com.Parameters.AddWithValue("@ContentType", postedFile.ContentType.MediaType.ToString())
                                com.Parameters.AddWithValue("@Name", postedFile.Name)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    Next
                End If

                If bool = True Then

                    Dim strQuery = ""
                    If lblStatus.Text = "New" Then
                        strQuery = "update [Case_Master] Set userworkingon = 0,NewMsgArrived = 0,SmtpExceptionOccurred = 0,lasttransactiondate = @dt, status='Pending', ReplySent = 1,
ModifiedDate =@dt ,openeddate=@dt , escalationlevel=1 ,ownedby =@userid, currentuser=@userid,isforwarded = 1 where caseId = @caseId"
                    Else
                        strQuery = "update [Case_Master] Set userworkingon = 0,SmtpExceptionOccurred = 0,lasttransactiondate = @dt,NewMsgArrived = 0,ReplySent = 1,
ModifiedDate =@dt ,ownedby =@userid,isforwarded = 1 where caseId = @caseId"
                    End If

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(strQuery, sqlCon)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                            com.Parameters.AddWithValue("@status", lblStatus.Text)
                            com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using


                    Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnForward", "Email forwarded for the caseid: " & hdnCaseId.Value & " ,subject: " & lblEmailSubject.Text & " ,to email address: " & txtToValue & " ,cc email addresses: " & txtCc.Text & " ,bcc email addresses: " & txtBcc.Text)

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "EmailSentPopUp();", True)

                End If
            End If

        Catch smtpex As SmtpException
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnFoward", smtpex)
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update case_master set SmtpExceptionOccurred = 1 where caseid = @caseid ", sqlCon)
                    com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "EmailSentExceptionPopUp('" & smtpex.Message.ToString() & "');", True)
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnForward", ex)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "EmailSentExceptionPopUp('" & ex.Message.ToString().Replace("'", "") & "');", True)

        End Try
    End Sub
    Protected Sub btnMarkReadOnly_ServerClick(sender As Object, e As EventArgs)
        Try
            Dim __MailboxGroupId
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select GroupId from Mailboxes where emailid = @emailid", sqlCon)
                    com.Parameters.AddWithValue("@emailid", txtFrom.Text)
                    __MailboxGroupId = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using
            Dim ReadOnlyWorkcode = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select Workcode from workcodes where description = @desc and GroupID = @GroupID", sqlCon)
                    com.Parameters.AddWithValue("@desc", "Read Only")
                    com.Parameters.AddWithValue("@GroupID", Session("GroupID").ToString())
                    ReadOnlyWorkcode = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim strQuery = "", status = ""
            If lblStatus.Text = "New" Then
                strQuery = "Update Case_Master set NewMsgArrived = 0, openeddate=@dt, replieddate=@dt, escalationlevel=1, workcode = @workcode, status=@status, ownedby=@ownedby ,ModifiedDate =@dt where caseId = @caseId"
                status = "Replied"
            ElseIf Not lblStatus.Text = "New" Then
                strQuery = "Update Case_Master set NewMsgArrived = 0,status=@status,replieddate=@dt, ownedby=@ownedby, ModifiedDate =@dt where caseId = @caseId"
                status = "Replied"
            End If

            Dim bool As Boolean = False

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(strQuery, sqlCon)
                    com.Parameters.AddWithValue("@status", status)
                    com.Parameters.AddWithValue("@workcode", ReadOnlyWorkcode)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@ownedby", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Value.Split(",")
            Console.WriteLine(splithdnRecentInRecIdValue)

            Dim qry As String = ""
            For Each rec As Int32 In splithdnRecentInRecIdValue
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,recid,workcode,addedon,userid,channel) values(@caseid,@recid,@wcode,@dt,@userid,'EMAIL')", sqlCon)
                        com.Parameters.AddWithValue("@wcode", ReadOnlyWorkcode)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@recId", rec)
                        bool = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                'End If
            Next

            Logger.logActivity(Context.Session("LoginName").ToString, ModuleName, "btnMarkReadOnly", "Caseid: " & hdnCaseId.Value & " is marked as replied (Read Only workcode)")

            If Session("RoleTitle") = "Agent" Then

                If Context.Session("PreviousState") Is Nothing Then
                    Context.Session("PreviousState") = "Timed out"
                End If

                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (CaseId,UserId,ActivityTime,Activity,Duration,PreviousState) values (@CaseId,@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW"


                For Each rec As String In splithdnRecentInRecIdValue
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Email_transactions Set modifieddate = @dt , status = 'MarkAsRead' where recid = @recid", sqlCon)
                            com.Parameters.AddWithValue("@recid", rec)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                Next

            Else

                'Dim splithdnRecentInRecIdValue = hdnRecentInRecId.Split(",")

                For Each rec As String In splithdnRecentInRecIdValue
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Email_transactions Set modifieddate = @dt , status = 'MarkAsRead' where recid = @recid", sqlCon)
                            com.Parameters.AddWithValue("@recid", rec)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                Next
            End If

            If bool = True Then
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Update case_master set userworkingon = 0  where currentuser = @cuser and userworkingon = 1", sqlCon)

                        com.Parameters.AddWithValue("@cuser", hdnUserID.Value)
                        bool = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                If Session("RoleTitle") = "Agent" Then
                    Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
                Else
                    Response.Redirect(Session("homeIconPath"), False)
                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnNoReply", ex)
        End Try

    End Sub
    Private Sub processNode(ByVal nodes As TreeNodeCollection)
        For Each node In nodes
            node.SelectAction = TreeNodeSelectAction.None
            If node.ChildNodes.Count > 0 Then
                processNode(node.ChildNodes)
            End If
        Next
    End Sub
    Protected Sub callAliveTimerFunc()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "function", "callAliveTimeTimer(300);", True)
    End Sub


    Protected Sub workcodespopup(saveEmailRecId As String, emailRecId As String)
        Dim selectedWorkcode = "", selectedWorkcodeDet = ""

        For Each node As TreeNode In TreeView1.CheckedNodes
            node.Text = node.Text.Replace($"<span style='background-color:yellow'>", "").Replace("</span>", "")

            selectedWorkcode = node.Text.Split("-")(1)
            selectedWorkcodeDet = node.Text
            Dim splitsaveEmailRecId = saveEmailRecId.Split(",")

            For Each rec As String In splitsaveEmailRecId

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,recid,workcode,addedon,userid,channel) values(@caseid,@recid,@wcode,@dt,@userid,'EMAIL')", sqlCon)
                        com.Parameters.AddWithValue("@wcode", selectedWorkcode)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@recId", rec)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
            Next
        Next

    End Sub


    Protected Sub forwardworkcodes(_GroupId As String, saveEmailRecId As String, emailRecId As String)
        Dim fwdWC = _clsDBAccess.GetScalar("select Workcode from workcodes where description = 'Forward' and Groupid = '" & _GroupId & "'")

        Dim splitsaveEmailRecId = saveEmailRecId.Split(",")

        For Each rec As String In splitsaveEmailRecId

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,recid,workcode,addedon,userid,channel) values(@caseid,@recid,@wcode,@dt,@userid,'EMAIL')", sqlCon)
                    com.Parameters.AddWithValue("@wcode", fwdWC)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    com.Parameters.AddWithValue("@recId", rec)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using
        Next
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function GetEmailAddressList(ByVal prefixText As String, ByVal txtFromText As String) As String
        Try
            Dim dtMailboxSetting As New DataTable
            Dim _MailboxId As String = "", isDicAllowed As String = ""

            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT MailboxId, AddDictionary FROM Mailboxes WHERE EmailId = @EmailId AND status = 1", sqlCon)
                    com.Parameters.AddWithValue("@EmailId", txtFromText)
                    Dim objDA As New SqlDataAdapter(com)
                    objDA.Fill(dtMailboxSetting)
                End Using
                sqlCon.Close()
            End Using

            If dtMailboxSetting.Rows.Count > 0 Then
                isDicAllowed = dtMailboxSetting.Rows(0)("AddDictionary").ToString()
                _MailboxId = dtMailboxSetting.Rows(0)("MailboxId").ToString()
            End If

            Dim lstAddresses As New List(Of String)()
            If isDicAllowed.ToLower() = "true" Then
                Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("SELECT Address FROM EmailAddresses WHERE Address LIKE @prefix AND MailboxId = @MailboxId ORDER BY Address", sqlCon)
                        com.Parameters.AddWithValue("@MailboxId", _MailboxId)
                        com.Parameters.AddWithValue("@prefix", prefixText & "%")
                        Using reader As SqlDataReader = com.ExecuteReader()
                            While reader.Read()
                                lstAddresses.Add(reader("Address").ToString())
                            End While
                        End Using
                    End Using
                    sqlCon.Close()
                End Using
            End If

            Dim result As New With {
            .EmailAddresses = lstAddresses.ToArray(),
            .IsDicAllowed = isDicAllowed
        }
            Return New JavaScriptSerializer().Serialize(result)

        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Protected Sub BindDdlQuickReplies(MailboxID As String)
        Try
            Dim dtQuickReplies = _clsDBAccess.getDatatable("Select * from QuickReplies where  MailboxId= '" & MailboxID & "'")

            If dtQuickReplies.Rows.Count > 0 Then
                ddlQuickReplies.DataSource = dtQuickReplies
                ddlQuickReplies.DataTextField = "ReplyText"
                ddlQuickReplies.DataValueField = "ReplyText"
                ddlQuickReplies.DataBind()
                ddlQuickReplies.Items.Insert(0, New ListItem("Insert Quick Reply", ""))
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "BindDdlQuickReplies", ex)
        End Try
    End Sub
    Protected Sub btnDeleteCase_ServerClick(sender As Object, e As EventArgs)
        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Delete from Case_Master where caseId = @caseId ", sqlCon)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master set UserWorkingOn = 0 where currentuser =@cUser and userworkingon = 1", sqlCon)
                    com.Parameters.AddWithValue("@cUser", hdnUserID.Value)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Response.Redirect(Session("homeIconPath"), False)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnDeleteCase", ex)
        End Try
    End Sub
    Protected Shared Function ShowEmbeddedImageFunction(transactionBody As String, MatchResultsValue As String, dtAtt As DataTable) As String
        Dim EMSChatFilesPath As String = ConfigurationManager.AppSettings("EMSChatFilesPath")
        Dim _Casedetail As New Case_Detail
        Dim startIndex As Integer = 0, endIndex As Integer = 0, endIndexToRemove As Integer = 0
        Dim finaBase64 = "", imageExtension = ""
        Dim RegexObj4 As New Regex("<img[^>]+src=[""']([^""']+)[""'][^>]+alt=[""']([^""']+)[""'][^>]+width=[""']([^""']+)[""'][^>]+height=[""']([^""']+)[""']", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

        Dim MatchResults4 As Match = RegexObj4.Match(MatchResultsValue)
        Dim finalImgTag = ""
        If MatchResults4.Value = "" Then
            finalImgTag = MatchResultsValue + ">"
        Else
            finalImgTag = MatchResults4.Value + ">"
        End If

        Dim indexPosition = transactionBody.IndexOf(MatchResultsValue)
        Dim NewMatchResultValue As String = MatchResultsValue


        Dim arr() = NewMatchResultValue.Split(New String() {"src"}, StringSplitOptions.None)
        Dim xyz() = arr(1).Split("""")

        Dim startIndexSRC = NewMatchResultValue.IndexOf("src=")

        If NewMatchResultValue.Contains("http://") Or NewMatchResultValue.Contains("https://") Then
            If _Casedetail._ClsSettings.GetSetting("ShowEmailImagesFromURL", systemSettings) = "true" AndAlso Not NewMatchResultValue.Contains(EMSChatFilesPath) Then

                Dim srcIndex = NewMatchResultValue.IndexOf("src")
                Dim si = NewMatchResultValue.IndexOf("=", srcIndex + 2)
                Dim ei = NewMatchResultValue.IndexOf(" ", si + 1)
                Dim url = NewMatchResultValue.Substring((si + 1), ei - (si + 1))
                url = url.Replace("cid:", "")
                transactionBody = transactionBody.Replace(finalImgTag, "")
                transactionBody = transactionBody.Insert(indexPosition, String.Format("<img src=""{0}"" style=""display:block; max-width:100%;""/>", url))

            End If
        Else
            If NewMatchResultValue.Contains("../") Then
                transactionBody = transactionBody.Replace(finalImgTag, "")

                If finalImgTag.Contains(" style=""display:block;max-width:100%;""") Then
                    finalImgTag = finalImgTag
                Else
                    finalImgTag = finalImgTag.Replace(">", " style=""display:block; max-width:100%;"">")
                End If
                transactionBody = transactionBody.Insert(indexPosition, finalImgTag)
            Else
                If MatchResultsValue.Contains("base") Then

                Else
                    If xyz.Count() > 1 Then
                        If xyz(1).Contains(":") Then
                            startIndex = xyz(1).IndexOf(":", 0)
                        End If

                        If xyz(1).Contains("@") Then
                            endIndex = xyz(1).IndexOf("@", 0)
                        Else
                            If arr.Count = 2 Then
                                endIndex = xyz(1).Length
                            Else
                                endIndex = arr(arr.Count - 1).IndexOf("""")
                            End If
                        End If
                    End If
                    Dim nameFromBody = ""
                    If endIndex = 0 Then
                    ElseIf xyz(1).Length > endIndex - 1 Then
                        If startIndex = endIndex Then
                        Else
                            nameFromBody = xyz(1).Substring(startIndex + 1, (endIndex - 1) - startIndex)
                        End If
                    End If

                    If dtAtt.Rows.Count > 0 Then

                        For a As Integer = 0 To dtAtt.Rows.Count - 1

                            Dim originalAttString As String = dtAtt.Rows(a)("Attachment")
                            Dim attname As String = dtAtt.Rows(a)("Name")
                            Dim ContentType As String = dtAtt.Rows(a)("ContentType")
                            Dim ContentID As String = dtAtt.Rows(a)("ContentID")
                            Dim AttachID As String = dtAtt.Rows(a)("AttachmentID")
                            Dim Direction As String = dtAtt.Rows(a)("Direction")

                            If ContentType = "image/jpeg" Then
                                imageExtension = ".jpg"
                            ElseIf ContentType = "image/png" Then
                                imageExtension = ".png"
                            ElseIf ContentType = "image/gif" Then
                                imageExtension = ".gif"
                            End If

                            If attname = nameFromBody Then
                                transactionBody = transactionBody.Replace(finalImgTag, "")
                                transactionBody = transactionBody.Insert(indexPosition, String.Format("<img src=""{0}"" style=""display:block; max-width:100%;""/>", originalAttString))

                            Else
                                Dim srcIndex = NewMatchResultValue.IndexOf("src")
                                Dim si = NewMatchResultValue.IndexOf("=", srcIndex + 2)
                                Dim ei = NewMatchResultValue.IndexOf(" ", si + 1)
                                Dim eei = NewMatchResultValue.IndexOf("""", si + 1)
                                eei = NewMatchResultValue.IndexOf("""", eei + 1)

                                Dim srcValue = ""
                                If ei > 0 Then
                                    srcValue = NewMatchResultValue.Substring((si + 1), ei - (si + 1))
                                    srcValue = srcValue.Replace("cid:", "")
                                    srcValue = srcValue.Replace("""", "")
                                ElseIf eei > 0 Then
                                    srcValue = NewMatchResultValue.Substring((si + 1), eei - (si + 1))
                                    srcValue = srcValue.Replace("cid:", "")
                                    srcValue = srcValue.Replace("""", "")
                                End If

                                If ContentID = nameFromBody Then
                                    transactionBody = transactionBody.Replace(finalImgTag, "")
                                    transactionBody = transactionBody.Insert(indexPosition, String.Format("<img src=""{0}"" style=""display:block; max-width:100%;""/>", originalAttString))

                                ElseIf ContentID = srcValue Then

                                    transactionBody = transactionBody.Replace(finalImgTag, "")
                                    transactionBody = transactionBody.Insert(indexPosition, String.Format("<img src=""{0}"" style=""display:block; max-width:100%;""/>", originalAttString))

                                End If
                            End If
                        Next

                    End If
                End If

            End If

        End If
        Return transactionBody
    End Function
    Protected Sub btnSearchWorkcode_Click(sender As Object, e As EventArgs)
        Dim _Common As New ClsCommon()
        TreeView1.CollapseAll()
        Dim searchFor As String = txtSearchWorkcode.Text.Trim().ToUpper()
        If searchFor <> "" Then
            _Common.ClearHighlights(TreeView1.Nodes)
            _Common.HighlightNodes(TreeView1.Nodes, searchFor)
        End If
    End Sub
    Private Function GetImagefromURL(ByVal url As String) As Byte()
        Dim Stream As Stream = Nothing
        Dim buf As Byte()

        Try
            If (url.StartsWith("http:/", StringComparison.OrdinalIgnoreCase) AndAlso Not url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) Then
                url = url.Replace("http:/", "http://")
            ElseIf (url.StartsWith("https:/", StringComparison.OrdinalIgnoreCase) AndAlso Not url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) Then
                url = url.Replace("https:/", "https://")
            End If

            url = url.Replace("""", "")
            Dim myProxy As WebProxy = New WebProxy()
            Dim req As HttpWebRequest = WebRequest.Create(url)

            Dim Response As HttpWebResponse = req.GetResponse()
            Stream = Response.GetResponseStream()
            Dim br As BinaryReader = New BinaryReader(Stream)
            Using (br)

                Dim Len As Int32 = Convert.ToInt32(Response.ContentLength)
                buf = br.ReadBytes(Len)
                br.Close()
            End Using

            Stream.Close()
            Response.Close()

        Catch exp As Exception
            buf = Nothing
        End Try

        Return (buf)
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function insertSmartTemplate(selectedQuickReply As String, SenderEmailAddress As String,
    caseID As String, Status As String, RefNo As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim _CaseDetail As New Case_Detail()
        Try
            If context IsNot Nothing Then
                Dim dt As New DataTable
                If _CaseDetail._ClsSettings.GetSetting("enablesmarttemplatefeature", systemSettings).ToLower() = "true" Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select Name,Address,CRN,ContactNumber,CNIC from Contacts where emailId = @emailId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@emailId", SenderEmailAddress)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                End If

                If dt.Rows.Count > 0 Then
                    Dim Name = "", Address = "", CNIC = "", CRN = "", ContactNumber = ""

                    Name = If(IsDBNull(dt.Rows(0)("Name")), "--Name not provided--", dt.Rows(0)("Name"))
                    Address = If(IsDBNull(dt.Rows(0)("Address")), "--Address not provided--", dt.Rows(0)("Address"))
                    CNIC = If(IsDBNull(dt.Rows(0)("CNIC")), "--CNIC not provided--", dt.Rows(0)("CNIC"))
                    CRN = If(IsDBNull(dt.Rows(0)("CRN")), "--CRN not provided--", dt.Rows(0)("CRN"))
                    ContactNumber = If(IsDBNull(dt.Rows(0)("ContactNumber")), "--ContactNumber not provided--", dt.Rows(0)("ContactNumber"))
                    RefNo = If(RefNo = "", "--Reference tag not saved--", RefNo)


                    selectedQuickReply = selectedQuickReply.ToLower().Replace("{name}", Name).Replace("{address}", Address).Replace("{cnic}", CRN)
                    selectedQuickReply = selectedQuickReply.ToLower().Replace("{crn}", CRN).Replace("{phone}", ContactNumber)
                    selectedQuickReply = selectedQuickReply.ToLower().Replace("{caseid}", caseID).Replace("{status}", Status).Replace("{ref#}", RefNo)

                End If
                Return selectedQuickReply
            End If
        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "insertSmartTemp", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function bindDdlAgents() As String

        Try
            Dim Agents As String = ""
            Dim dtAgents As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select userid, username FROM [users] where RoleId = 3 And status = 1 And groupid = @groupId order by username", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", HttpContext.Current.Session("GroupID").ToString())
                    objDA.Fill(dtAgents)
                End Using
                sqlCon.Close()
            End Using
            For Each row In dtAgents.Rows
                Agents += "{""userid"": """ & row("userid") & """, ""username"": """ & row("username") & """},"
            Next
            If Agents = "" Then
                Agents = "[]"
            Else
                Agents = Agents.Remove(Agents.Length - 1)
                Agents = "[" & Agents & "]"
            End If


            Dim str As String = "{""Agents"":" & Agents & " }"

            Return str
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "bindDdlAgents", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    Private Sub saveAIPrompt()
        Try
            Dim dtPrompts = _clsDBAccess.getDatatable("SELECT * FROM AI_Prompts")
            Dim i = 0
            For Each Prompt In dtPrompts.Rows
                If Prompt("PromptName") = "TypePrompt" Then
                    dtType = _clsDBAccess.getDatatable("SELECT EmailType FROM EmailTypes WHERE Status = 1")

                    Dim TypePrompt As String = ", " ' & Prompt("PromptText")

                    TypePrompt += Prompt("PromptText").split("?")(0)
                    For Each type In dtType.Rows
                        TypePrompt += type("EmailType") & ","
                    Next

                    TypePrompt = TypePrompt.TrimEnd(",") & Prompt("PromptText").split("?")(1)
                    hdnTypePrompt.Value = TypePrompt

                ElseIf Prompt("PromptName") = "FeelPrompt" Then
                    dtFeel = _clsDBAccess.getDatatable("SELECT CustomerEmotion FROM CustomerEmotions WHERE Status = 1")

                    Dim FeelPrompt As String = ", " ' Question: " & Prompt("PromptText")
                    FeelPrompt += Prompt("PromptText").split("?")(0)
                    For Each Emotion In dtFeel.Rows
                        FeelPrompt += Emotion("CustomerEmotion") & ","
                    Next

                    FeelPrompt = FeelPrompt.TrimEnd(",") & Prompt("PromptText").split("?")(1)
                    hdnFeelPrompt.Value = FeelPrompt

                ElseIf Prompt("PromptName") = "TonePrompt" Then
                    dtTone = _clsDBAccess.getDatatable("SELECT CustomerTone FROM CustomerTones WHERE Status = 1")
                    Dim TonePrompt As String = ", " ' Question: " & Prompt("PromptText")
                    TonePrompt += Prompt("PromptText").split("?")(0)
                    For Each Emotion In dtTone.Rows
                        TonePrompt += Emotion("CustomerTone") & ","
                    Next

                    TonePrompt = TonePrompt.TrimEnd(",") & Prompt("PromptText").split("?")(1)
                    hdnTonePrompt.Value = TonePrompt

                ElseIf Prompt("PromptName") = "SummaryPrompt" Then
                    Dim SummaryPrompt As String = ", " & Prompt("PromptText")
                    hdnSummaryPrompt.Value = SummaryPrompt

                ElseIf Prompt("PromptName") = "ReplyPrompt" Then
                    Dim ReplyPrompt As String = ", " & Prompt("PromptText")
                    hdnReplyPrompt.Value = ReplyPrompt

                ElseIf Prompt("PromptName") = "RegenerateReplyPrompt" Then
                    Dim RegenerateReplyPrompt As String = ", " & Prompt("PromptText")
                    hdnRegenerateReplyPrompt.Value = RegenerateReplyPrompt
                End If
            Next
        Catch ex As Exception
            Logger.catchFunc(Context.Session("LoginName").ToString, ModuleName, "saveAIPrompt", ex)
        End Try

    End Sub

    Private Function UpdateAIResponseTime(newemailtextbody As String, endTime As DateTime, startTime As DateTime) As String
        Dim APIResponseTime = endTime.Subtract(startTime)
        Dim secondsDifference As Double = APIResponseTime.TotalMilliseconds
        Dim TotalResponseTime As Decimal = CDec(_clsDBAccess.GetScalar("select APITotalResponseTime from BH_AI where TextBody = '" & newemailtextbody & "'")) + CDec(secondsDifference)
        Return TotalResponseTime


    End Function

    Private Sub BindDummyItem()
        Dim dt2 As New DataTable
        dt2.Columns.Add("EmailTo", GetType(String))
        dt2.Columns.Add("EmailFromName", GetType(String))
        dt2.Columns.Add("EmailFrom", GetType(String))
        dt2.Columns.Add("EmailBody", GetType(String))
        dt2.Columns.Add("cDate", GetType(String))
        dt2.Columns.Add("Direction", GetType(String))
        dt2.Columns.Add("EmailCC", GetType(String))
        dt2.Columns.Add("EmailBCC", GetType(String))
        dt2.Rows.Add()
        rptInside.DataSource = dt2
        rptInside.DataBind()
    End Sub
    Protected Overrides Sub SavePageStateToPersistenceMedium(ByVal viewState As Object)
        Session("_ViewState") = viewState
    End Sub
    Protected Overrides Function LoadPageStateFromPersistenceMedium() As Object
        Return Session("_ViewState")
    End Function



    'Public Function _ClsSettings.GetSetting(ByVal key As String) As String
    '    If systemSettings IsNot Nothing AndAlso systemSettings.ContainsKey(key) Then
    '        Return systemSettings(key)
    '    End If
    '    Return String.Empty
    'End Function

    '    Protected Async Sub btnAssistServer_ServerClick(sender As Object, e As EventArgs)

    '        Try
    '            Dim logTxt = ""
    '            Dim startTime = DateTime.Now
    '            Dim newemailtextbody = hdnEmailTextBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbTab, " ").Replace("""", "`")
    '            'newemailtextbody = Regex.Replace(newemailtextbody, "[^0-9a-zA-Z\._@-: ]", String.Empty).Trim()

    '            Dim dt = _clsDBAccess.getDatatable("Select Type,Tone,Emotions,BriefSummary FROM BH_AI WHERE TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

    '            If dt.Rows.Count > 0 Then
    '                Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", "AI Assistance called and data already saved for caseid: " & hdnCaseId.Value)

    '                If dt.Rows.Count > 0 Then
    '                    For Each row In dt.Rows
    '                        lblAPIFeel.Text = row.Item("Emotions").ToString()
    '                        lblAPISummary.Text = row.Item("BriefSummary").ToString()
    '                        lblAPITone.Text = row.Item("Tone").ToString()
    '                        lblAPIType.Text = row.Item("Type").ToString()
    '                    Next
    '                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
    '                End If

    '            Else
    '                logTxt += "AI Assistance called for caseid: " & hdnCaseId.Value
    '                Dim tonePrompt = newemailtextbody & hdnTextBodyTone.Value
    '                Dim typePrompt = newemailtextbody & hdnTextBodyType.Value
    '                Dim feelPrompt = newemailtextbody & hdnTextBodyEmotion.Value
    '                Dim summaryPrompt = newemailtextbody & hdnTextBodySummary.Value

    '                Dim APIToneResponse = Await PostDataAsync(tonePrompt)
    '                APIToneResponse = APIToneResponse.ToLower()
    '                Dim endTime = DateTime.Now
    '                Dim APIResponseTime = endTime.Subtract(startTime)
    '                Dim secondsDifference As Double = APIResponseTime.TotalMilliseconds

    '                If dtTone.AsEnumerable().Any(Function(row) APIToneResponse.Contains(row.Field(Of String)("CustomerTone").ToLower())) Then
    '                    lblAPITone.Text = dtTone.AsEnumerable().
    '                              Select(Function(row) row.Field(Of String)("CustomerTone").ToLower()).
    '                              Where(Function(value) APIToneResponse.Contains(value)).
    '                              OrderBy(Function(value) APIToneResponse.IndexOf(value)).
    '                              FirstOrDefault()
    '                Else
    '                    lblAPITone.Text = "Others"
    '                End If
    '                logTxt += ", Tone: " & lblAPITone.Text
    '                _clsDBAccess.ExecuteNonQuery("Insert into BH_AI (TextBody,APICalledBy,APITotalResponseTime,AddedOn,CaseId,Channel,Tone) 
    'values ('" & newemailtextbody & "','" & hdnUserID.Value & "','" & secondsDifference & "','" & DateTime.Now & "','" & hdnCaseId.Value & "','EMAIL','" & lblAPITone.Text & "')")

    '                startTime = DateTime.Now
    '                Dim APITypeResponse = Await PostDataAsync(typePrompt)
    '                endTime = DateTime.Now
    '                APITypeResponse = APITypeResponse.ToLower()
    '                If dtType.AsEnumerable().Any(Function(row) APITypeResponse.Contains(row.Field(Of String)("EmailType").ToLower())) Then
    '                    lblAPIType.Text = dtType.AsEnumerable().
    '                              Select(Function(row) row.Field(Of String)("EmailType").ToLower()).
    '                              Where(Function(value) APITypeResponse.Contains(value)).
    '                              OrderBy(Function(value) APITypeResponse.IndexOf(value)).
    '                              FirstOrDefault()
    '                Else
    '                    lblAPIType.Text = "Others"
    '                End If

    '                logTxt += ", Type: " & lblAPIType.Text
    '                Dim TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
    '                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',Type = '" & lblAPIType.Text & "' where TextBody = '" & newemailtextbody & "'  and caseid = '" & hdnCaseId.Value & "'")

    '                startTime = DateTime.Now
    '                Dim APIFeelResponse = Await PostDataAsync(feelPrompt)
    '                endTime = DateTime.Now
    '                APIFeelResponse = APIFeelResponse.ToLower()
    '                If dtFeel.AsEnumerable().Any(Function(row) APIFeelResponse.Contains(row.Field(Of String)("CustomerEmotion").ToLower())) Then
    '                    lblAPIFeel.Text = dtFeel.AsEnumerable().
    '                              Select(Function(row) row.Field(Of String)("CustomerEmotion").ToLower()).
    '                              Where(Function(value) APIFeelResponse.Contains(value)).
    '                              OrderBy(Function(value) APIFeelResponse.IndexOf(value)).
    '                              FirstOrDefault()
    '                Else
    '                    lblAPIFeel.Text = "Others"
    '                End If

    '                logTxt += ", Feel: " & lblAPIFeel.Text
    '                TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, startTime)
    '                _clsDBAccess.ExecuteNonQuery("Update BH_AI Set APITotalResponseTime = '" & TotalResponseTime & "',Emotions = '" & lblAPIFeel.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

    '                startTime = DateTime.Now
    '                Dim APISummaryResponse = Await PostDataAsync(summaryPrompt)
    '                endTime = DateTime.Now
    '                lblAPISummary.Text = APISummaryResponse.Replace("'", "`")

    '                logTxt += ", Summary: " & lblAPISummary.Text
    '                TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
    '                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',BriefSummary = '" & lblAPISummary.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")



    '            End If
    '            Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", logTxt)
    '            btnAssistServer.Visible = False
    '            tblAIData.Visible = True

    '            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
    '        Catch ex As Exception
    '            Logger.catchFunc("", ModuleName, "btnAssistClick", ex)
    '            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
    '        End Try

    '    End Sub


    Protected Sub btnAssistServer_ServerClick(sender As Object, e As EventArgs)

        Try
            Dim AIChatBOT = _ClsSettings.GetSetting("aichatbot", systemSettings)
            'If AIChatBOT = "llama" Then
            '    llamaChatBOT()
            'ElseIf AIChatBOT = "chatgpt" Then
            '    chatgptChatBOT()
            'End If
            If AIChatBOT = "llama" Then
                ChatBOT("llama")
            ElseIf AIChatBOT = "chatgpt" Then
                ChatBOT("chatgpt")
            ElseIf AIChatBOT = "deepseek" Then
                ChatBOT("deepseek")
            End If
            btnAssistServer.Visible = False
            tblAIData.Visible = True
            trSuggest.Visible = True
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "btnAssistClick", ex)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
        End Try

    End Sub

    Private Async Sub ChatBOT(ByVal selectedChatBot As String)
        Try
            Dim logTxt = ""
            Dim startTime = DateTime.Now
            Dim newemailtextbody = hdnEmailTextBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbTab, " ").Replace("""", "`")

            Dim dt = _clsDBAccess.getDatatable("Select Type,Tone,Emotions,BriefSummary FROM BH_AI WHERE TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

            If dt.Rows.Count > 0 Then
                Logger.logActivity(Session("LoginName").ToString, ModuleName, "ChatBOT", selectedChatBot & " AI Assistance called and data already saved for caseid: " & hdnCaseId.Value)

                If dt.Rows.Count > 0 Then
                    For Each row In dt.Rows
                        lblAPIFeel.Text = row.Item("Emotions").ToString()
                        lblAPISummary.Text = row.Item("BriefSummary").ToString()
                        lblAPITone.Text = row.Item("Tone").ToString()
                        lblAPIType.Text = row.Item("Type").ToString()
                    Next
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
                End If

            Else
                logTxt += selectedChatBot & " AI Assistance called for caseid: " & hdnCaseId.Value
                Dim tonePrompt = newemailtextbody & hdnTonePrompt.Value
                Dim typePrompt = newemailtextbody & hdnTypePrompt.Value
                Dim feelPrompt = newemailtextbody & hdnFeelPrompt.Value
                Dim summaryPrompt = newemailtextbody & hdnSummaryPrompt.Value

                Dim APIToneResponse

                If selectedChatBot = "llama" Then
                    APIToneResponse = Await CallLlamaAPI(tonePrompt)
                ElseIf selectedChatBot = "chatgpt" Then
                    APIToneResponse = Await CallOpenAIAPI(tonePrompt)
                ElseIf selectedChatBot = "deepseek" Then
                    APIToneResponse = Await CallDeepseekAPI(tonePrompt)
                End If

                APIToneResponse = APIToneResponse.ToLower()
                Dim endTime = DateTime.Now
                Dim APIResponseTime = endTime.Subtract(startTime)
                Dim secondsDifference As Double = APIResponseTime.TotalMilliseconds

                If dtTone.AsEnumerable().Any(Function(row) APIToneResponse.Contains(row.Field(Of String)("CustomerTone").ToLower())) Then
                    lblAPITone.Text = SearchInResponse(dtTone, "CustomerTone", APIToneResponse)
                Else
                    lblAPITone.Text = "Others"
                End If
                logTxt += ", Tone: " & lblAPITone.Text
                _clsDBAccess.ExecuteNonQuery("Insert into BH_AI (TextBody,APICalledBy,APITotalResponseTime,AddedOn,CaseId,Channel,Tone) 
    values ('" & newemailtextbody & "','" & hdnUserID.Value & "','" & secondsDifference & "','" & DateTime.Now & "','" & hdnCaseId.Value & "','EMAIL','" & lblAPITone.Text & "')")

                startTime = DateTime.Now
                Dim APITypeResponse

                If selectedChatBot = "llama" Then
                    APITypeResponse = Await CallLlamaAPI(typePrompt)
                ElseIf selectedChatBot = "chatgpt" Then
                    APITypeResponse = Await CallOpenAIAPI(typePrompt)
                ElseIf selectedChatBot = "deepseek" Then
                    APITypeResponse = Await CallDeepseekAPI(typePrompt)
                End If
                endTime = DateTime.Now
                APITypeResponse = APITypeResponse.ToLower()
                If dtType.AsEnumerable().Any(Function(row) APITypeResponse.Contains(row.Field(Of String)("EmailType").ToLower())) Then
                    lblAPIType.Text = SearchInResponse(dtType, "EmailType", APITypeResponse)
                Else
                    lblAPIType.Text = "Others"
                End If

                logTxt += ", Type: " & lblAPIType.Text
                Dim TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',Type = '" & lblAPIType.Text & "' where TextBody = '" & newemailtextbody & "'  and caseid = '" & hdnCaseId.Value & "'")

                startTime = DateTime.Now
                Dim APIFeelResponse

                If selectedChatBot = "llama" Then
                    APIFeelResponse = Await CallLlamaAPI(feelPrompt)
                ElseIf selectedChatBot = "chatgpt" Then
                    APIFeelResponse = Await CallOpenAIAPI(feelPrompt)
                ElseIf selectedChatBot = "deepseek" Then
                    APIFeelResponse = Await CallDeepseekAPI(feelPrompt)
                End If
                endTime = DateTime.Now
                APIFeelResponse = APIFeelResponse.ToLower()
                If dtFeel.AsEnumerable().Any(Function(row) APIFeelResponse.Contains(row.Field(Of String)("CustomerEmotion").ToLower())) Then
                    lblAPIFeel.Text = SearchInResponse(dtFeel, "CustomerEmotion", APIFeelResponse)
                Else
                    lblAPIFeel.Text = "Others"
                End If

                logTxt += ", Feel: " & lblAPIFeel.Text
                TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, startTime)
                _clsDBAccess.ExecuteNonQuery("Update BH_AI Set APITotalResponseTime = '" & TotalResponseTime & "',Emotions = '" & lblAPIFeel.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

                startTime = DateTime.Now
                Dim APISummaryResponse

                If selectedChatBot = "llama" Then
                    APISummaryResponse = Await CallLlamaAPI(summaryPrompt)
                ElseIf selectedChatBot = "chatgpt" Then
                    APISummaryResponse = Await CallOpenAIAPI(summaryPrompt)
                ElseIf selectedChatBot = "deepseek" Then
                    APISummaryResponse = Await CallDeepseekAPI(summaryPrompt)
                End If
                endTime = DateTime.Now
                lblAPISummary.Text = APISummaryResponse.Replace("'", "`")

                logTxt += ", Summary: " & lblAPISummary.Text
                TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',BriefSummary = '" & lblAPISummary.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")


            End If
            Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", "ChatGPT: " & logTxt)
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "btnAssist", ex)

        End Try
    End Sub

    Private Function SearchInResponse(dt As DataTable, column_name As String, AIResponse As String)
        Return dt.AsEnumerable().
                          Select(Function(row) row.Field(Of String)(column_name).ToLower()).
                          Where(Function(value) AIResponse.Contains(value)).
                          OrderBy(Function(value) AIResponse.IndexOf(value)).
                          FirstOrDefault()
    End Function

    Private Async Function CallLlamaAPI(promptBody As String) As Task(Of String)

        Try

            Dim url As String = "http://192.168.0.175:11434/api/generate"

            Dim jsonData As String = "{""model"":""llama3.1"",""prompt"":""" & promptBody & """, ""stream"":false}"

            Using client As New HttpClient()
                Try
                    Dim content As New StringContent(jsonData, Encoding.UTF8, "application/json")
                    Dim response As HttpResponseMessage = Await client.PostAsync(url, content)


                    If response.IsSuccessStatusCode Then
                        Dim result As String = Await response.Content.ReadAsStringAsync()
                        Dim jsonResponse As JObject = JObject.Parse(result)
                        Dim AIresponse As String = jsonResponse("response").ToString()
                        Logger.logActivity("", ModuleName, "PostDataAsync", "AIResponseError: " & jsonResponse("response").ToString())
                        Return AIresponse
                    Else
                        Dim jsonResponse As JObject = JObject.Parse(Await response.Content.ReadAsStringAsync())

                        Logger.logException("", ModuleName, "PostDataAsync", "AIResponseError: " & jsonResponse("error").ToString())
                        Return "Error"
                    End If
                    Logger.logException("", ModuleName, "PostDataAsync", "No condition matched")
                    Return "Error"
                Catch ex As Exception
                    Logger.catchFunc("", ModuleName, "PostDataAsync", ex)
                    Return "Error"
                End Try
            End Using

        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "PostDataAsync", ex)
            Return "Error"
        End Try
    End Function
    Private Async Function CallOpenAIAPI(ByVal userInput As String) As Task(Of String)
        Try
            ' Replace with your endpoint, API key, and deployment name
            'Dim apiEndpoint As String = "https://emsresource.openai.azure.com/openai/deployments/EMSFirstAzureDeployment/chat/completions?api-version=2023-03-15-preview"
            'Dim apiKey As String = "27f719d2770c45908ae9e0e796df09db"

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            Dim apiEndpoint As String = "https://gpt4meast.openai.azure.com/openai/deployments/GPT4oMEast/chat/completions?api-version=2024-02-15-preview"

            Dim apiKey As String = "908684f09a20468d83df22a8dca2d62b"

            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromSeconds(30) ' Set a 30-second timeout
                client.DefaultRequestHeaders.Add("api-key", apiKey)

                ' Create the request payload
                Dim requestBody As New With {
                    .messages = New Object() {
                        New With {.role = "system", .content = "You are a helpful assistant."},
                        New With {.role = "user", .content = userInput}
                    }
                }

                Dim jsonPayload As String = JsonConvert.SerializeObject(requestBody)
                Dim content As New StringContent(jsonPayload, Encoding.UTF8, "application/json")

                Dim startTime As DateTime = DateTime.Now

                ' Send the POST request
                Dim response As HttpResponseMessage = Await client.PostAsync(apiEndpoint, content)

                'Dim endTime As DateTime = DateTime.Now
                'Dim duration As TimeSpan = endTime - startTime

                'lblResult.Text = "<b>Time taken:</b> " & duration.TotalSeconds & " seconds. <br /><br /><br />"
                'lblResult.Visible = True

                If response.IsSuccessStatusCode Then
                    'Return Await response.Content.ReadAsStringAsync()
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()

                    'lblResult.Text += "<b>Actual Response:</b> " & responseBody & " <br /><br /><br />"
                    ' Parse the JSON response to extract the message content
                    Dim jsonResponse As JObject = JObject.Parse(responseBody)
                    Dim messageContent As String = jsonResponse("choices")(0)("message")("content").ToString()

                    Return messageContent
                Else
                    Logger.logException("", ModuleName, "CallOpenAIAPI", response.StatusCode & " - " & response.ReasonPhrase)
                    Return "Error: " & response.StatusCode & " - " & response.ReasonPhrase


                End If
            End Using
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "CallOpenAIAPI", ex)
            Return "Error"
        End Try
    End Function


    Private Async Function CallDeepseekAPI(ByVal userInput As String) As Task(Of String)
        Try

            Dim client As New HttpClient()
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            Dim requestURL As String = "https://openrouter.ai/api/v1/chat/completions"

            Dim apiKey As String = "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"

            Dim requestBody As New With {
                .model = "deepseek/deepseek-chat:free",
                    .messages = New Object() {
                        New With {.role = "system", .content = "You are a helpful assistant."},
                        New With {.role = "user", .content = userInput}
                    }
                }

            Dim jsonPayload As String = JsonConvert.SerializeObject(requestBody)
            Dim content As New StringContent(jsonPayload, Encoding.UTF8, "application/json")

            Dim startTime As DateTime = DateTime.Now

            Dim Request = New HttpRequestMessage(HttpMethod.Post, requestURL)
            Request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", apiKey)
            Request.Content = content




            Dim Response = Await client.SendAsync(Request)
            Response.EnsureSuccessStatusCode()
            Dim responseBody As String = Await Response.Content.ReadAsStringAsync()
            Dim jsonResponse As JObject = JObject.Parse(responseBody)
            Dim messageContent As String = jsonResponse("choices")(0)("message")("content").ToString()

            Return messageContent

        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "CallDeepSeekAPI", ex)
            Return "Error"
        End Try
    End Function
    Protected Async Sub btnSuggest_ServerClick(sender As Object, e As EventArgs)
        Try
            Dim newemailtextbody = hdnEmailTextBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbTab, " ").Replace("""", "`")

            'newemailtextbody = Regex.Replace(newemailtextbody, "[^0-9a-zA-Z\._ ]", String.Empty).Trim()
            Dim replyPrompt = newemailtextbody & hdnReplyPrompt.Value
            Dim dt = _clsDBAccess.getDatatable("SELECT BriefReply FROM BH_AI WHERE TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    If Not row.Item("BriefReply").ToString = "" Then
                        lblAPIReply.Text = row.Item("BriefReply").ToString().Replace(vbLf, "<br>")
                        Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnSuggest", "Suggest response called and data already saved for caseid: " & hdnCaseId.Value)
                    Else
                        Dim AIChatBOT = _ClsSettings.GetSetting("aichatbot", systemSettings)
                        Dim startTime = DateTime.Now
                        If AIChatBOT = "llama" Then
                            Dim APIReplyResponse = Await CallLlamaAPI(replyPrompt)

                            lblAPIReply.Text = APIReplyResponse.Replace(vbLf, "<br>").Replace("'", "`")
                        ElseIf AIChatBOT = "chatgpt" Then
                            Dim APIReplyResponse = Await CallOpenAIAPI(replyPrompt)
                            APIReplyResponse = APIReplyResponse.Replace(vbLf, "<br>").Replace("'", "`")
                            lblAPIReply.Text = APIReplyResponse
                        ElseIf AIChatBOT = "deepseek" Then
                            Dim APIReplyResponse = Await CallDeepseekAPI(replyPrompt)
                            APIReplyResponse = APIReplyResponse.Replace(vbLf, "<br>").Replace("'", "`")
                            lblAPIReply.Text = APIReplyResponse
                        End If
                        Dim endTime = DateTime.Now


                        Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnSuggest", AIChatBOT & ": Suggest response called for caseid: " & hdnCaseId.Value & ", Response: " & lblAPIReply.Text)
                        Dim TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
                        _clsDBAccess.ExecuteNonQuery("Update BH_AI set ReplyAttempt = 1, APITotalResponseTime = '" & TotalResponseTime & "',BriefReply = '" & lblAPIReply.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

                    End If
                Next
            End If
            ReplyTr.Visible = True
            trSuggest.Visible = False
            trCopyReg.Visible = True
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "btnSuggest", ex)
        End Try
    End Sub

    Protected Async Sub btnRegenerate_Click(sender As Object, e As EventArgs)

        Try
            Dim newemailtextbody = hdnEmailTextBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbTab, " ").Replace("""", "`")
            Dim AIChatBOT = _ClsSettings.GetSetting("aichatbot", systemSettings)
            Dim regeneratePrompt = hdnRegenerateReplyPrompt.Value & newemailtextbody & hdnReplyPrompt.Value
            Dim ReplyAttempt = _clsDBAccess.GetScalar("SELECT ReplyAttempt FROM BH_AI WHERE TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

            If ReplyAttempt < _ClsSettings.GetSetting("maxaireplies", systemSettings) Then



                Dim startTime = DateTime.Now
                If AIChatBOT = "llama" Then
                    Dim APIReplyResponse = Await CallLlamaAPI(regeneratePrompt)

                    lblAPIReply.Text = APIReplyResponse.Replace("'", "`")
                ElseIf AIChatBOT = "chatgpt" Then
                    Dim APIReplyResponse = Await CallOpenAIAPI(regeneratePrompt)
                    APIReplyResponse = APIReplyResponse.Replace(vbLf, "<br>").Replace("'", "`")
                    lblAPIReply.Text = APIReplyResponse
                ElseIf AIChatBOT = "deepseek" Then
                    Dim APIReplyResponse = Await CallDeepseekAPI(regeneratePrompt)
                    APIReplyResponse = APIReplyResponse.Replace(vbLf, "<br>").Replace("'", "`")
                    lblAPIReply.Text = APIReplyResponse
                End If
                Dim endTime = DateTime.Now


                Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnSuggest", AIChatBOT & ": Suggest response called for caseid: " & hdnCaseId.Value & ", Response: " & lblAPIReply.Text)
                Dim TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
                _clsDBAccess.ExecuteNonQuery("Update BH_AI set ReplyAttempt = '" & (ReplyAttempt + 1) & "', APITotalResponseTime = '" & TotalResponseTime & "',BriefReply = '" & lblAPIReply.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")



            Else
                Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnSuggest", AIChatBOT & ": Regenerate response called but maximum tries already done for caseid: " & hdnCaseId.Value)
                trMaxAITries.Visible = True
                lblMaxAITries.Text = "Maximum regenerate allowed limit reached."
                btnRegenerate.Attributes("style") &= "pointer-events:none;background:grey;color:black  !important;"
            End If
            ReplyTr.Visible = True
            trSuggest.Visible = False
            trCopyReg.Visible = True
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "btnSuggest", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function caseTimeout() As String
        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master set UserWorkingOn = 0 where currentuser =@cUser and userworkingon = 1", sqlCon)
                    com.Parameters.AddWithValue("@cUser", HttpContext.Current.Session("UserID").ToString())
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If HttpContext.Current.Session("RoleTitle") = "Agent" Then

                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))

                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW-Stuck")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now
                HttpContext.Current.Session("PreviousState") = "ACW-Stuck"

                'HttpContext.Current.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
                Return "Agent redirected"

            Else

                Return "Supervisor redirected"
            End If

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, ModuleName, "caseTimeout", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    Private Sub Case_Detail_DataBinding(sender As Object, e As EventArgs) Handles Me.DataBinding

    End Sub
End Class

'    <WebMethod(EnableSession:=True)>
'    Public Shared Function SaveAIData(APIResponse As String, APITotalResponseTime As String, emailtextbody As String, CaseId As String, dataRequired As String) As String
'        Dim context As HttpContext = HttpContext.Current
'        Dim _Case_Detial As New Case_Detail
'        Try

'            Dim newemailtextbody = emailtextbody.Replace(vbCrLf, " ").Replace(vbLf, " ")
'            newemailtextbody = Regex.Replace(newemailtextbody, "[^0-9a-zA-Z\._ ]", String.Empty).Trim()

'            Dim briefSummary As String = String.Empty, customerTone As String = String.Empty, emailType As String = String.Empty
'            Dim customerEmotion As String = String.Empty, briefReply As String = String.Empty

'            APIResponse = APIResponse.ToLower()

'            If dataRequired = "Tone" Then

'                Dim dtTone = _clsDBAccess.getDatatable("SELECT CustomerTone FROM CustomerTones WHERE Active = 1")

'                If dtTone.AsEnumerable().Any(Function(row) APIResponse.Contains(row.Field(Of String)("CustomerTone").ToLower())) Then
'                    customerTone = dtTone.AsEnumerable().
'                              Select(Function(row) row.Field(Of String)("CustomerTone").ToLower()).
'                              Where(Function(value) APIResponse.Contains(value)).
'                              OrderBy(Function(value) APIResponse.IndexOf(value)).
'                              FirstOrDefault()
'                Else
'                    customerTone = "Others"
'                End If

'                _clsDBAccess.ExecuteNonQuery("Insert into BH_AI (TextBody,APICalledBy,APITotalResponseTime,AddedOn,CaseId,Channel,Tone) 
'values ('" & newemailtextbody & "','" & context.Session("UserID").ToString() & "','" & APITotalResponseTime & "','" & DateTime.Now & "','" & CaseId & "','EMAIL','" & customerTone & "')")

'                Return "CallType"

'            ElseIf dataRequired = "Type" Then
'                Dim dtType = _clsDBAccess.getDatatable("SELECT EmailType FROM EmailTypes WHERE Active = 1")

'                If dtType.AsEnumerable().Any(Function(row) APIResponse.Contains(row.Field(Of String)("EmailType").ToLower())) Then
'                    emailType = dtType.AsEnumerable().
'                              Select(Function(row) row.Field(Of String)("EmailType").ToLower()).
'                              Where(Function(value) APIResponse.Contains(value)).
'                              OrderBy(Function(value) APIResponse.IndexOf(value)).
'                              FirstOrDefault()
'                Else
'                    emailType = "Others"
'                End If

'                Dim TotalResponseTime = _Case_Detial.UpdateAIResponseTime(newemailtextbody, APITotalResponseTime)
'                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',Type = '" & emailType & "' where TextBody = '" & newemailtextbody & "'")
'                Return "CallEmotion"

'            ElseIf dataRequired = "Emotion" Then
'                Dim dtEmotion = _clsDBAccess.getDatatable("SELECT CustomerEmotion FROM CustomerEmotions WHERE Active = 1")

'                If dtEmotion.AsEnumerable().Any(Function(row) APIResponse.Contains(row.Field(Of String)("CustomerEmotion").ToLower())) Then
'                    customerEmotion = dtEmotion.AsEnumerable().
'                              Select(Function(row) row.Field(Of String)("CustomerEmotion").ToLower()).
'                              Where(Function(value) APIResponse.Contains(value)).
'                              OrderBy(Function(value) APIResponse.IndexOf(value)).
'                              FirstOrDefault()
'                Else
'                    customerEmotion = "Others"
'                End If

'                Dim TotalResponseTime = _Case_Detial.UpdateAIResponseTime(newemailtextbody, APITotalResponseTime)
'                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',Emotions = '" & customerEmotion & "' where TextBody = '" & newemailtextbody & "'")


'                Return "CallSummary"

'            ElseIf dataRequired = "Summary" Then
'                Dim dt1 As New DataTable
'                dt1.Columns.Add("Type", GetType(String))
'                dt1.Columns.Add("Tone", GetType(String))
'                dt1.Columns.Add("Feel", GetType(String))
'                dt1.Columns.Add("Summary", GetType(String))

'                briefSummary = APIResponse.Replace("'", "`")

'                Dim TotalResponseTime = _Case_Detial.UpdateAIResponseTime(newemailtextbody, APITotalResponseTime)
'                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',BriefSummary = '" & briefSummary & "' where TextBody = '" & newemailtextbody & "'")

'                Dim dt = _clsDBAccess.getDatatable("SELECT Type,Tone,Emotions,BriefSummary FROM BH_AI WHERE TextBody = '" & newemailtextbody & "'")

'                If dt.Rows.Count > 0 Then
'                    For Each row In dt.Rows
'                        dt1.Rows.Add(row.Item("Type"), row.Item("Tone"), row.Item("Emotions"), row.Item("BriefSummary"))
'                    Next
'                End If
'                Dim str As String = ""

'                Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
'                Dim rows As New List(Of Dictionary(Of String, Object))()
'                Dim rw As Dictionary(Of String, Object)
'                For Each dr As DataRow In dt1.Rows
'                    rw = New Dictionary(Of String, Object)()
'                    For Each col As DataColumn In dt1.Columns
'                        rw.Add(col.ColumnName, dr(col))
'                    Next
'                    rows.Add(rw)
'                Next

'                str = "ShowData,{""APIdata"":" & serializer.Serialize(rows) & " }"
'                Return str

'            ElseIf dataRequired = "Reply" Then
'                Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnAssist", "AI response to be fetched")
'                briefReply = APIResponse.Replace("'", "`")

'                Dim TotalResponseTime = _Case_Detial.UpdateAIResponseTime(newemailtextbody, APITotalResponseTime)
'                _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',BriefReply = '" & briefReply & "' where TextBody = '" & newemailtextbody & "'")

'                Dim dt As New DataTable
'                Dim dt1 As New DataTable

'                dt1.Columns.Add("Reply", GetType(String))

'                dt = _clsDBAccess.getDatatable("SELECT briefReply FROM BH_AI WHERE TextBody = '" & newemailtextbody & "'")


'                If dt.Rows.Count > 0 Then
'                    For Each row In dt.Rows
'                        dt1.Rows.Add(row.Item("briefReply"))
'                    Next

'                    Dim str As String = ""

'                    Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
'                    Dim rows As New List(Of Dictionary(Of String, Object))()
'                    Dim rw As Dictionary(Of String, Object)
'                    For Each dr As DataRow In dt1.Rows
'                        rw = New Dictionary(Of String, Object)()
'                        For Each col As DataColumn In dt1.Columns
'                            rw.Add(col.ColumnName, dr(col))
'                        Next
'                        rows.Add(rw)
'                    Next

'                    str = "ShowCompleteData,{""APIdata"":" & serializer.Serialize(rows) & " }"
'                    Return str
'                End If
'            End If


'        Catch ex As Exception

'            Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "SaveAIData", ex)
'            Return "Exception: " & ex.Message
'        End Try
'        Return Nothing
'    End Function


'<WebMethod(EnableSession:=True)>
'Public Shared Function btnAssistClick(hdnEmailTextBodyValue As String) As String

'    Dim context As HttpContext = HttpContext.Current
'    Try
'        Dim newemailtextbody = hdnEmailTextBodyValue.Replace(vbCrLf, " ").Replace(vbLf, " ")
'        newemailtextbody = Regex.Replace(newemailtextbody, "[^0-9a-zA-Z\._ ]", String.Empty).Trim()

'        Dim dt = _clsDBAccess.getDatatable("SELECT Type,Tone,Emotions,BriefSummary FROM BH_AI WHERE TextBody = '" & newemailtextbody & "'")

'        If dt.Rows.Count > 0 Then
'            Dim dt1 As New DataTable

'            dt1.Columns.Add("Type", GetType(String))
'            dt1.Columns.Add("Tone", GetType(String))
'            dt1.Columns.Add("Feel", GetType(String))
'            dt1.Columns.Add("Summary", GetType(String))

'            If dt.Rows.Count > 0 Then
'                For Each row In dt.Rows
'                    dt1.Rows.Add(row.Item("Type"), row.Item("Tone"), row.Item("Emotions"), row.Item("BriefSummary"))
'                Next
'            End If
'            Dim str As String = ""

'            Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
'            Dim rows As New List(Of Dictionary(Of String, Object))()
'            Dim rw As Dictionary(Of String, Object)
'            For Each dr As DataRow In dt1.Rows
'                rw = New Dictionary(Of String, Object)()
'                For Each col As DataColumn In dt1.Columns
'                    rw.Add(col.ColumnName, dr(col))
'                Next
'                rows.Add(rw)
'            Next

'            str = "ShowData,{""APIdata"":" & serializer.Serialize(rows) & " }"
'            Return str
'        Else
'            Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnAssist", "AI data to be fetched for Tone,Type,Feel and Summary")
'            Return "Get_AI_Data," + newemailtextbody
'        End If
'    Catch ex As Exception
'        Logger.catchFunc("", ModuleName, "btnAssistClick", ex)
'        Return "Exception: " & ex.Message
'    End Try
'End Function

'<WebMethod(EnableSession:=True)>
'Public Shared Function btnSuggestClick(emailtextbody As String) As String
'    Dim context As HttpContext = HttpContext.Current
'    Dim rtn As String = ""

'    Try
'        Dim newemailtextbody = emailtextbody.Replace(vbCrLf, " ").Replace(vbLf, " ")
'        newemailtextbody = Regex.Replace(newemailtextbody, "[^0-9a-zA-Z\._ ]", String.Empty).Trim()

'        Dim dt1 As New DataTable

'        dt1.Columns.Add("Type", GetType(String))
'        dt1.Columns.Add("Tone", GetType(String))
'        dt1.Columns.Add("Feel", GetType(String))
'        dt1.Columns.Add("Summary", GetType(String))
'        dt1.Columns.Add("Reply", GetType(String))

'        Dim dt = _clsDBAccess.getDatatable("SELECT * FROM BH_AI WHERE TextBody = '" & newemailtextbody & "'")

'        If dt.Rows.Count > 0 Then
'            For Each row In dt.Rows
'                If Not row.Item("BriefReply").ToString = "" Then
'                    dt1.Rows.Add(row.Item("Type"), row.Item("Tone"), row.Item("Emotions"), row.Item("BriefSummary"), row.Item("BriefReply"))
'                Else
'                    Return "Get_AI_Data," & newemailtextbody
'                End If
'            Next

'            Dim str As String = ""

'            Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
'            Dim rows As New List(Of Dictionary(Of String, Object))()
'            Dim rw As Dictionary(Of String, Object)
'            For Each dr As DataRow In dt1.Rows
'                rw = New Dictionary(Of String, Object)()
'                For Each col As DataColumn In dt1.Columns
'                    rw.Add(col.ColumnName, dr(col))
'                Next
'                rows.Add(rw)
'            Next

'            str = "ShowCompleteData,{""APIdata"":" & serializer.Serialize(rows) & " }"
'            Return str
'        End If

'        Return "OK"

'    Catch ex As Exception

'        Logger.catchFunc(context.Session("LoginName").ToString, ModuleName, "btnSuggestClick", ex)
'        Return "Exception: " & ex.Message
'    End Try
'    Return Nothing
'End Function



'Private Async Sub chatgptChatBOT()
'    Try
'        Dim logTxt = ""
'        Dim startTime = DateTime.Now
'        Dim newemailtextbody = hdnEmailTextBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbTab, " ").Replace("""", "`")

'        Dim dt = _clsDBAccess.getDatatable("Select Type,Tone,Emotions,BriefSummary FROM BH_AI WHERE TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

'        If dt.Rows.Count > 0 Then
'            Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", "ChatGPT AI Assistance called and data already saved for caseid: " & hdnCaseId.Value)

'            If dt.Rows.Count > 0 Then
'                For Each row In dt.Rows
'                    lblAPIFeel.Text = row.Item("Emotions").ToString()
'                    lblAPISummary.Text = row.Item("BriefSummary").ToString()
'                    lblAPITone.Text = row.Item("Tone").ToString()
'                    lblAPIType.Text = row.Item("Type").ToString()
'                Next
'                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
'            End If

'        Else
'            logTxt += "AI Assistance called for caseid: " & hdnCaseId.Value
'            Dim tonePrompt = newemailtextbody & hdnTonePrompt.Value
'            Dim typePrompt = newemailtextbody & hdnTypePrompt.Value
'            Dim feelPrompt = newemailtextbody & hdnFeelPrompt.Value
'            Dim summaryPrompt = newemailtextbody & hdnSummaryPrompt.Value

'            Dim APIToneResponse = Await CallOpenAIAPI(tonePrompt)
'            APIToneResponse = APIToneResponse.ToLower()
'            Dim endTime = DateTime.Now
'            Dim APIResponseTime = endTime.Subtract(startTime)
'            Dim secondsDifference As Double = APIResponseTime.TotalMilliseconds

'            If dtTone.AsEnumerable().Any(Function(row) APIToneResponse.Contains(row.Field(Of String)("CustomerTone").ToLower())) Then
'                lblAPITone.Text = SearchInResponse(dtTone, "CustomerTone", APIToneResponse)
'            Else
'                lblAPITone.Text = "Others"
'            End If
'            logTxt += ", Tone: " & lblAPITone.Text
'            _clsDBAccess.ExecuteNonQuery("Insert into BH_AI (TextBody,APICalledBy,APITotalResponseTime,AddedOn,CaseId,Channel,Tone) 
'values ('" & newemailtextbody & "','" & hdnUserID.Value & "','" & secondsDifference & "','" & DateTime.Now & "','" & hdnCaseId.Value & "','EMAIL','" & lblAPITone.Text & "')")

'            startTime = DateTime.Now
'            Dim APITypeResponse = Await CallOpenAIAPI(typePrompt)
'            endTime = DateTime.Now
'            APITypeResponse = APITypeResponse.ToLower()
'            If dtType.AsEnumerable().Any(Function(row) APITypeResponse.Contains(row.Field(Of String)("EmailType").ToLower())) Then
'                lblAPIType.Text = SearchInResponse(dtType, "EmailType", APITypeResponse)
'            Else
'                lblAPIType.Text = "Others"
'            End If

'            logTxt += ", Type: " & lblAPIType.Text
'            Dim TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
'            _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',Type = '" & lblAPIType.Text & "' where TextBody = '" & newemailtextbody & "'  and caseid = '" & hdnCaseId.Value & "'")

'            startTime = DateTime.Now
'            Dim APIFeelResponse = Await CallOpenAIAPI(feelPrompt)
'            endTime = DateTime.Now
'            APIFeelResponse = APIFeelResponse.ToLower()
'            If dtFeel.AsEnumerable().Any(Function(row) APIFeelResponse.Contains(row.Field(Of String)("CustomerEmotion").ToLower())) Then
'                lblAPIFeel.Text = SearchInResponse(dtFeel, "CustomerEmotion", APIFeelResponse)
'            Else
'                lblAPIFeel.Text = "Others"
'            End If

'            logTxt += ", Feel: " & lblAPIFeel.Text
'            TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, startTime)
'            _clsDBAccess.ExecuteNonQuery("Update BH_AI Set APITotalResponseTime = '" & TotalResponseTime & "',Emotions = '" & lblAPIFeel.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

'            startTime = DateTime.Now
'            Dim APISummaryResponse = Await CallOpenAIAPI(summaryPrompt)
'            endTime = DateTime.Now
'            lblAPISummary.Text = APISummaryResponse.Replace("'", "`")

'            logTxt += ", Summary: " & lblAPISummary.Text
'            TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
'            _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',BriefSummary = '" & lblAPISummary.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")



'        End If
'        Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", "ChatGPT: " & logTxt)
'    Catch ex As Exception
'        Logger.catchFunc("", ModuleName, "btnAssist", ex)

'    End Try
'End Sub
'Private Async Sub llamaChatBOT()
'    Dim logTxt = ""
'    Dim startTime = DateTime.Now
'    Dim newemailtextbody = hdnEmailTextBody.Value.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbTab, " ").Replace("""", "`")

'    Dim dt = _clsDBAccess.getDatatable("Select Type,Tone,Emotions,BriefSummary FROM BH_AI WHERE TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

'    If dt.Rows.Count > 0 Then
'        Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", "llama AI Assistance called and data already saved for caseid: " & hdnCaseId.Value)

'        If dt.Rows.Count > 0 Then
'            For Each row In dt.Rows
'                lblAPIFeel.Text = row.Item("Emotions").ToString()
'                lblAPISummary.Text = row.Item("BriefSummary").ToString()
'                lblAPITone.Text = row.Item("Tone").ToString()
'                lblAPIType.Text = row.Item("Type").ToString()
'            Next
'            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "hideloader();", True)
'        End If

'    Else
'        logTxt += "AI Assistance called for caseid: " & hdnCaseId.Value
'        Dim tonePrompt = newemailtextbody & hdnTonePrompt.Value
'        Dim typePrompt = newemailtextbody & hdnTypePrompt.Value
'        Dim feelPrompt = newemailtextbody & hdnFeelPrompt.Value
'        Dim summaryPrompt = newemailtextbody & hdnSummaryPrompt.Value

'        Dim APIToneResponse = Await PostDataAsync(tonePrompt)
'        APIToneResponse = APIToneResponse.ToLower()
'        Dim endTime = DateTime.Now
'        Dim APIResponseTime = endTime.Subtract(startTime)
'        Dim secondsDifference As Double = APIResponseTime.TotalMilliseconds

'        If dtTone.AsEnumerable().Any(Function(row) APIToneResponse.Contains(row.Field(Of String)("CustomerTone").ToLower())) Then
'            lblAPITone.Text = dtTone.AsEnumerable().
'                          Select(Function(row) row.Field(Of String)("CustomerTone").ToLower()).
'                          Where(Function(value) APIToneResponse.Contains(value)).
'                          OrderBy(Function(value) APIToneResponse.IndexOf(value)).
'                          FirstOrDefault()
'        Else
'            lblAPITone.Text = "Others"
'        End If
'        logTxt += ", Tone: " & lblAPITone.Text
'        _clsDBAccess.ExecuteNonQuery("Insert into BH_AI (TextBody,APICalledBy,APITotalResponseTime,AddedOn,CaseId,Channel,Tone) 
'values ('" & newemailtextbody & "','" & hdnUserID.Value & "','" & secondsDifference & "','" & DateTime.Now & "','" & hdnCaseId.Value & "','EMAIL','" & lblAPITone.Text & "')")

'        startTime = DateTime.Now
'        Dim APITypeResponse = Await PostDataAsync(typePrompt)
'        endTime = DateTime.Now
'        APITypeResponse = APITypeResponse.ToLower()
'        If dtType.AsEnumerable().Any(Function(row) APITypeResponse.Contains(row.Field(Of String)("EmailType").ToLower())) Then
'            lblAPIType.Text = dtType.AsEnumerable().
'                          Select(Function(row) row.Field(Of String)("EmailType").ToLower()).
'                          Where(Function(value) APITypeResponse.Contains(value)).
'                          OrderBy(Function(value) APITypeResponse.IndexOf(value)).
'                          FirstOrDefault()
'        Else
'            lblAPIType.Text = "Others"
'        End If

'        logTxt += ", Type: " & lblAPIType.Text
'        Dim TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
'        _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',Type = '" & lblAPIType.Text & "' where TextBody = '" & newemailtextbody & "'  and caseid = '" & hdnCaseId.Value & "'")

'        startTime = DateTime.Now
'        Dim APIFeelResponse = Await PostDataAsync(feelPrompt)
'        endTime = DateTime.Now
'        APIFeelResponse = APIFeelResponse.ToLower()
'        If dtFeel.AsEnumerable().Any(Function(row) APIFeelResponse.Contains(row.Field(Of String)("CustomerEmotion").ToLower())) Then
'            lblAPIFeel.Text = dtFeel.AsEnumerable().
'                          Select(Function(row) row.Field(Of String)("CustomerEmotion").ToLower()).
'                          Where(Function(value) APIFeelResponse.Contains(value)).
'                          OrderBy(Function(value) APIFeelResponse.IndexOf(value)).
'                          FirstOrDefault()
'        Else
'            lblAPIFeel.Text = "Others"
'        End If

'        logTxt += ", Feel: " & lblAPIFeel.Text
'        TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, startTime)
'        _clsDBAccess.ExecuteNonQuery("Update BH_AI Set APITotalResponseTime = '" & TotalResponseTime & "',Emotions = '" & lblAPIFeel.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")

'        startTime = DateTime.Now
'        Dim APISummaryResponse = Await PostDataAsync(summaryPrompt)
'        endTime = DateTime.Now
'        lblAPISummary.Text = APISummaryResponse.Replace("'", "`")

'        logTxt += ", Summary: " & lblAPISummary.Text
'        TotalResponseTime = UpdateAIResponseTime(newemailtextbody, endTime, endTime)
'        _clsDBAccess.ExecuteNonQuery("Update BH_AI set APITotalResponseTime = '" & TotalResponseTime & "',BriefSummary = '" & lblAPISummary.Text & "' where TextBody = '" & newemailtextbody & "' and caseid = '" & hdnCaseId.Value & "'")



'    End If
'    Logger.logActivity(Session("LoginName").ToString, ModuleName, "btnAssist", "llama: " & logTxt)
'End Sub

