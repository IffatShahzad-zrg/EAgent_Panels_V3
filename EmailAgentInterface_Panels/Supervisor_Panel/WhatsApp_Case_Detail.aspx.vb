Imports System.IO
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Globalization
Imports System.Threading.Tasks
Imports System.Net.Http
Imports Newtonsoft.Json.Linq
Imports System.Net
Imports Newtonsoft.Json
Imports System.Net.Http.Headers
Imports System.Web.Script.Services

Public Class WhatsApp_Case_Detail
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Dim _Cls_CSRF = New ClsSecurity
    Shared systemSettings As Dictionary(Of String, String)
    Shared _ClsSettings As New ClsSettings
    Public Shared ModuleName As String = "WhatsApp_CaseDetail"

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        If Session("RoleTitle") = "Agent" Then
            _ClsSession.checkSessionAgent()
        Else
            _ClsSession.checkSessionSuperAdmin("2")
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Session("WaitScreen1stLoad") = Nothing

                If Not Request.QueryString("id") Is Nothing Then

                    Dim decryptedCaseid As String

                    decryptedCaseid = _ClsEncryption.DecryptData(Request.QueryString("id"))

                    hdnCaseId.Value = decryptedCaseid
                End If

                hdnUserID.Value = Session("UserID").ToString()

                systemSettings = _ClsSettings.LoadSystemSettings()
                hdnAutoCaseExit.Value = GetSetting("autoexitfromwacaseafter")
                tdTranslateReply.Visible = GetSetting("iswhatsapptranslationon")
                Dim allowVoice = _ClsSettings.GetSettingValue("IsSendWhatsAppVoiceMessageOn") & ""
                tdWAVoiceMsg.Visible = (allowVoice = "1" Or allowVoice.ToLower() = "true")


                Dim translateSettingValue = GetSetting("iswhatsapptranslationon")

                If translateSettingValue IsNot Nothing AndAlso translateSettingValue.Trim().ToLower = "true" Then
                    hdnTranslateOn.Value = "true"
                Else
                    hdnTranslateOn.Value = "false"
                End If


                If Not Context.Request.QueryString("existingCase") Is Nothing Then
                    hdntransDirection.Value = "Outbound"
                    btnMarkReplied.InnerText = "Mark as Done"

                    _clsDBAccess.ExecuteNonQuery("Update Case_Master set UserWorkingOn = 1 ,status = 'Pending' where caseId = '" & hdnCaseId.Value & "'")
                Else
                    hdntransDirection.Value = "OUT"
                    _clsDBAccess.ExecuteNonQuery("Update Case_Master set UserWorkingOn = 1 where caseId = '" & hdnCaseId.Value & "'")
                End If


                If Session("RoleTitle") = "Supervisor" Then
                    hdnCaseRedirect.Value = Session("homeIconPath")
                ElseIf Session("RoleTitle") = "Agent" Then
                    hdnCaseRedirect.Value = "../Agent_Panel/NotReady.aspx"
                    callAliveTimerFunc()
                End If

                hdnChannelId.Value = _clsDBAccess.GetScalar("Select channelid from Channels where channel = 'whatsapp'")

                txtRefNo.Attributes.Add("onkeydown", "return (event.keyCode!=13);")
                txtCRN.Attributes.Add("onkeydown", "return (event.keyCode!=13);")

                strlogtkn.Value = _Cls_CSRF.GenerateToken()
                CaseMasterData()
                FetchCasesWorkcodes()
                TransactionsData()

                If lblStatus.Text = "Pending" And Request.QueryString("existingCase") Is Nothing Then
                    btnMarkJunk.Attributes("style") &= "pointer-events:visible; "
                Else
                    btnMarkJunk.Attributes("style") &= "pointer-events:none; background:grey; color:black;"
                End If

                Dim homeIconRedirect As HtmlAnchor = Me.Page.Master.FindControl("homeIconRedirect")
                If lblStatus.Text = "Replied" AndAlso Request.QueryString("existingCase") Is Nothing Then
                    btneditRefNo.Style.Add("pointer-events", "none")
                    refnopencil.Style.Add("color", "black")

                    txtBody.Enabled = False
                    ddlQuickReplies.Enabled = False

                    arrowImage.Style.Add("pointer-events", "none")
                    attachimage.Style.Add("pointer-events", "none")
                Else
                    homeIconRedirect.Visible = False
                End If


                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select CRN FROM Contacts where ContactNumber = @ContactNumber", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@ContactNumber", lblSenderContact.ToolTip)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                If dt.Rows.Count > 0 Then
                    If Not IsDBNull(dt.Rows(0)("CRN")) AndAlso Not dt.Rows(0)("CRN") = "" Then
                        lblCRN.Text = If(dt.Rows(0)("CRN").ToString().Length > 8, dt.Rows(0)("CRN").ToString().Substring(0, 8) & "..", dt.Rows(0)("CRN").ToString())
                        lblCRN.ToolTip += dt.Rows(0)("CRN").ToString
                    End If
                End If
                Dim dtMailbox As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select MailboxId,Groupid from Mailboxes where emailid = @emailid", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@emailid", txtFrom.Value)
                        objDA.Fill(dtMailbox)
                    End Using
                    sqlCon.Close()
                End Using

                hdnGroupID.Value = dtMailbox.Rows(0)("Groupid")
                BindddlQuickReplies(dtMailbox.Rows(0)("MailboxId"))
                BindWorkcodesTree(dtMailbox.Rows(0)("MailboxId"))
                BindDataHistoryRepeater()
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "Page_Load", ex)
        End Try

    End Sub

    Protected Sub CaseMasterData()
        Try
            Dim dt As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,ChatId,CaseId,ReferenceNumber,[Type],ReceiverMailbox,SenderAddress,SenderName,OwnedBy,
    replieddate,status,Subject,ReceiverName from Case_Master where caseid  = @caseId", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    objDA.Fill(dt)
                End Using
                sqlCon.Close()
            End Using

            If dt.Rows.Count > 0 Then

                If Not IsDBNull(dt.Rows(0)("ReferenceNumber")) AndAlso Not dt.Rows(0)("ReferenceNumber") = "" Then
                    lblRefNo.Text = If(dt.Rows(0)("ReferenceNumber").ToString().Length > 8, dt.Rows(0)("ReferenceNumber").ToString().Substring(0, 8) & "..", dt.Rows(0)("ReferenceNumber").ToString())
                    lblRefNo.ToolTip += dt.Rows(0)("ReferenceNumber").ToString
                End If

                lblCaseId.Text = dt.Rows(0)("CaseId").ToString()

                If Not IsDBNull(dt.Rows(0)("ChatId")) AndAlso Not dt.Rows(0)("ChatId") = "" Then
                    lblChatId.Text = If(dt.Rows(0)("ChatId").ToString().Length > 10, dt.Rows(0)("ChatId").ToString().Substring(0, 10) & "..", dt.Rows(0)("ChatId").ToString())
                    lblChatId.ToolTip += dt.Rows(0)("ChatId").ToString
                End If
                If dt.Rows(0)("Type").ToString() = "OUT" Then

                    hdnCaseType.Value = "OUT"

                    If Not IsDBNull(dt.Rows(0)("ReceiverMailbox")) AndAlso Not dt.Rows(0)("ReceiverMailbox") = "" Then
                        lblSenderContact.Text = If(dt.Rows(0)("ReceiverMailbox").ToString().Length > 20, dt.Rows(0)("ReceiverMailbox").ToString().Substring(0, 20) & "..", dt.Rows(0)("ReceiverMailbox").ToString())
                        lblSenderContact.ToolTip += dt.Rows(0)("ReceiverMailbox").ToString
                    End If


                    lblSenderContact.ToolTip = dt.Rows(0)("ReceiverMailbox").ToString()

                    txtTo.Value = dt.Rows(0)("ReceiverMailbox").ToString()
                    txtFrom.Value = dt.Rows(0)("SenderAddress").ToString()
                    txtFromName.Value = dt.Rows(0)("SenderName").ToString()

                    If Not IsDBNull(dt.Rows(0)("ReceiverName")) AndAlso Not dt.Rows(0)("ReceiverName") = "" Then
                        lblSenderName.Text = If(dt.Rows(0)("ReceiverName").ToString().Length > 20, dt.Rows(0)("ReceiverName").ToString().Substring(0, 20) & "..", dt.Rows(0)("ReceiverName").ToString())
                        lblSenderName.ToolTip += dt.Rows(0)("ReceiverName").ToString
                    End If

                Else
                    hdnCaseType.Value = "IN"

                    If Not IsDBNull(dt.Rows(0)("SenderAddress")) AndAlso Not dt.Rows(0)("SenderAddress") = "" Then
                        lblSenderContact.Text = If(dt.Rows(0)("SenderAddress").ToString().Length > 20, dt.Rows(0)("SenderAddress").ToString().Substring(0, 20) & "..", dt.Rows(0)("SenderAddress").ToString())
                        lblSenderContact.ToolTip += dt.Rows(0)("SenderAddress").ToString
                    End If

                    txtTo.Value = dt.Rows(0)("SenderAddress").ToString()
                    txtFrom.Value = dt.Rows(0)("ReceiverMailbox").ToString()
                    txtFromName.Value = dt.Rows(0)("ReceiverName").ToString()

                    If Not IsDBNull(dt.Rows(0)("SenderName")) AndAlso Not dt.Rows(0)("SenderName") = "" Then
                        lblSenderName.Text = If(dt.Rows(0)("SenderName").ToString().Length > 20, dt.Rows(0)("SenderName").ToString().Substring(0, 20) & "..", dt.Rows(0)("SenderName").ToString())
                        lblSenderName.ToolTip += dt.Rows(0)("SenderName").ToString
                    End If

                End If

                hdnOwndBy.Value = dt.Rows(0)("OwnedBy").ToString()
                lblStatus.Text = dt.Rows(0)("Status").ToString()
                Dim qry = ""
                If lblStatus.Text = "New" Then
                    qry = "Update Case_Master Set status='Pending', UserWorkingOn = 1, CurrentUser = @Userid, NewMsgArrived = 0, AssignedToOwner = 0,ModifiedDate = @dt where caseId = @caseId "
                    lblStatus.Text = "Pending"
                Else
                    qry = "Update Case_Master Set UserWorkingOn = 1, CurrentUser = @Userid where caseId = @caseId "
                End If

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(qry, sqlCon)
                        com.Parameters.AddWithValue("@Userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                lblDat.Text = "Created On: " & dt.Rows(0)("cDate").ToString

                lblEmailSubject.Text = dt.Rows(0)("Subject").ToString()

                If Not dt.Rows(0)("OwnedBy").ToString() = "" Then
                    Dim dt1 As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select UserName from Users where userid  = @userId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@userId", dt.Rows(0)("OwnedBy").ToString())
                            objDA.Fill(dt1)
                        End Using
                        sqlCon.Close()
                    End Using

                    lblOwnedBy.Text = dt1.Rows(0)("UserName").ToString() & " (" & dt.Rows(0)("OwnedBy").ToString() & ")"
                End If
                Dim dt2 As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select * from Transactions_notes where caseid  = @caseid", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@caseid", dt.Rows(0)("CaseId").ToString())
                        objDA.Fill(dt2)
                    End Using
                    sqlCon.Close()
                End Using

                If dt2.Rows.Count > 0 Then

                    If Not IsDBNull(dt2.Rows(0)("Notes")) AndAlso Not dt2.Rows(0)("Notes") = "" Then
                        lblNote.Text = If(dt2.Rows(0)("Notes").ToString().Length > 25, dt2.Rows(0)("Notes").ToString().Substring(0, 25) & "..", dt2.Rows(0)("Notes").ToString())
                        lblNote.ToolTip += dt2.Rows(0)("Notes").ToString
                    End If

                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "CaseMasterData", ex)
        End Try
    End Sub

    Protected Sub TransactionsData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "TransDataFunc();", True)
    End Sub

    Protected Sub BindddlQuickReplies(ByVal MailboxId As String)
        Try
            Dim dtQuickReplies As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT ReplyText,ReplyId from QuickReplies where MailboxId = @MailboxId", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@MailboxId", MailboxId)
                    objDA.Fill(dtQuickReplies)
                End Using
                sqlCon.Close()
            End Using

            If dtQuickReplies.Rows.Count > 0 Then
                ddlQuickReplies.DataSource = dtQuickReplies
                ddlQuickReplies.DataTextField = "ReplyText"
                ddlQuickReplies.DataValueField = "ReplyId"
                ddlQuickReplies.DataBind()
                ' ddlQuickReplies.Items.Insert(0, New ListItem("Insert Quick Reply", ""))
                'ddlQuickReplies.Items.Insert(0, New ListItem("Insert Quick Reply", ""))
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "BindDdlQuickReplies", ex)
        End Try
    End Sub

    Protected Sub ddlQuickReplies_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim currentTxtBody As String = txtBody.Text
        Dim newTxtBody As String = ddlQuickReplies.SelectedItem.Text

        txtBody.Text = newTxtBody & "   " & currentTxtBody

        'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "resizeTextBox();", True)
    End Sub

    Private Sub BindDataHistoryRepeater()
        Try
            Dim dtRelatedCases As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("Select top " & GetSetting("relatedcasecount") & " FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,CaseId,Type,Subject,OwnedBy,
                        status as [statusCheck]              
                    From Case_Master where status != 'Started' and workcode is null and 
    (( SenderAddress =@senderAdd and ReceiverMailbox = @mailboxEmail) or  ( SenderAddress =@mailboxEmail and ReceiverMailbox = @senderAdd))
    and channel = 'Whatsapp' and caseid != @caseid order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@mailboxEmail", txtFrom.Value)
                    com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                    com.Parameters.AddWithValue("@senderAdd", lblSenderContact.ToolTip)
                    objDA.Fill(dtRelatedCases)
                End Using
                sqlCon.Close()
            End Using

            Dim dt As New DataTable

            dt.Columns.Add("Subject", GetType(String))
            dt.Columns.Add("statusCheck", GetType(String))
            dt.Columns.Add("ownedby", GetType(String))
            dt.Columns.Add("cDate", GetType(String))
            dt.Columns.Add("CaseId", GetType(Integer))
            dt.Columns.Add("TypeIcon", GetType(String))

            For Each row As DataRow In dtRelatedCases.Rows
                Dim TypeIcon As String = "", ChannelIcon As String = ""
                If row.Item("Type") = "IN" Then
                    TypeIcon = "<span style =""color: green;""><i Class=""fa fa-arrow-down""></i></span>"
                Else
                    TypeIcon = "<span style=""color: orange;""><i class=""fa fa-arrow-up""></i></span>"
                End If

                Dim ob As String = " , " & " (" & row.Item("OwnedBy").ToString() & ")"
                If Not row.Item("OwnedBy").ToString() = "" AndAlso Not row.Item("OwnedBy").ToString() = "EMS Campaign Service" Then
                    Dim dt1 As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select UserName from Users where userid  = @userId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@userId", row.Item("OwnedBy").ToString())
                            objDA.Fill(dt1)
                        End Using
                        sqlCon.Close()
                    End Using

                    ob = " , " & dt1.Rows(0)("UserName").ToString() & " (" & row.Item("OwnedBy").ToString() & ")"
                End If
                dt.Rows.Add(row.Item("Subject"), row.Item("statusCheck"), ob, row.Item("cDate"), row.Item("CaseId"), TypeIcon)

            Next

            rptRelatedCases.DataSource = dt
            rptRelatedCases.DataBind()

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "BindDataIntoRelatedCaseRepeater", ex)
        End Try
    End Sub
    Protected Sub btnMarkReplied_Click(sender As Object, e As EventArgs)
        Try

            Dim selectedWorkcode = ""
            Dim selectedWorkcodeDet = ""
            For Each node As TreeNode In TreeView1.CheckedNodes
                selectedWorkcode = node.Text.Split("-")(1)
                selectedWorkcodeDet = node.Text

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) values(@caseid,@wcode,@dt,@userid,'Whatsapp')", sqlCon)
                        com.Parameters.AddWithValue("@wcode", selectedWorkcode)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        'com.Parameters.AddWithValue("@recId", recid)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
            Next

            If Not txtNotes.Text = "" Then
                Dim qry = "Insert into Transactions_Notes (Notes,notesaddedby,notesaddedon,caseid) Values (@note,@UserId,@mDate ,@caseid)"

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(qry.ToString(), sqlCon)
                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@mDate", DateTime.Now)
                        com.Parameters.AddWithValue("@note", txtNotes.Text)
                        'com.Parameters.AddWithValue("@recId", recid)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                Logger.logActivity(Context.Session("LoginName").ToString, "WhatsappCaseDetail", "btnMarkReplied", "Notes inserted for caseid: " & hdnCaseId.Value)
            End If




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
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState")) '"Ready"
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW" 'ACW

            End If
            Dim bool As Boolean = False
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master  set UserWorkingOn = @UserWorkingOn, RepliedDate=@dt,NewMsgArrived=0, Status = @Status, CurrentUser =@cUser,ModifiedDate =@dt  where caseId = @caseId ", sqlCon)
                    com.Parameters.AddWithValue("@Status", "Replied")
                    com.Parameters.AddWithValue("@cUser", hdnUserID.Value)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    com.Parameters.AddWithValue("@UserWorkingOn", 0)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(Context.Session("LoginName").ToString, "WhatsappCaseDetail", "btnMarkReplied", "Caseid: " & hdnCaseId.Value & " marked as replied.")
            If bool = True Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayAudio", "document.getElementById('clickUpdateSuccess').play();", True)

                'If Session("RoleTitle") = "Agent" Then
                '    Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
                'Else
                '    Response.Redirect(Session("homeIconPath"), False)
                'End If
                Dim redirectUrl As String
                If Session("RoleTitle") = "Agent" Then
                    redirectUrl = "../Agent_Panel/NotReady.aspx"
                Else
                    redirectUrl = Session("homeIconPath").ToString()
                End If
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Redirect", "setTimeout(function(){ window.location='" & redirectUrl & "'; }, 1000);", True)

            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "btnMarkReplied_Click", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsaveCRNClick(ByVal OwnedByValue As String, ByVal StatusValue As String, ByVal UserID As String, ByVal CRNValue As String, ByVal SenderEmailAddressValue As String, ByVal caseid As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim bool As Boolean = False
                Dim bool1 As Boolean = False

                Dim strQuery = "", stats = "", ownby = ""

                If StatusValue = "New" Then
                    strQuery = "Update Case_Master Set NewMsgArrived = 0, openeddate=@mDate, escalationlevel=1, ownedby=@ownedby, currentuser= @ownedby, status=@status, CRN = @crn, ModifiedDate =@mDate  where caseid = @caseid"
                    stats = "Pending"
                    ownby = UserID
                Else
                    strQuery = "Update Case_Master Set CRN = @crn, ModifiedDate =@mDate  where caseid = @caseid"
                    stats = StatusValue
                    ownby = OwnedByValue
                End If

                If CRNValue IsNot "" Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(strQuery, sqlCon)
                            com.Parameters.AddWithValue("@crn", CRNValue)
                            com.Parameters.AddWithValue("@mDate", DateTime.Now)
                            com.Parameters.AddWithValue("@caseid", caseid)
                            com.Parameters.AddWithValue("@status", stats)
                            com.Parameters.AddWithValue("@ownedby", ownby)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Contacts set CRN = @crn, UpdatedOn =@mDate  where emailId = @sendAdd", sqlCon)
                            com.Parameters.AddWithValue("@crn", CRNValue)
                            com.Parameters.AddWithValue("@mDate", DateTime.Now)
                            com.Parameters.AddWithValue("@sendAdd", SenderEmailAddressValue)
                            bool1 = com.ExecuteNonQuery()
                        End Using
                    End Using

                    If bool = True And bool1 = True Then
                        Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnsaveCRNClick", "CRN updated for contact: " & SenderEmailAddressValue)
                        Return "CRN updated sucessfully"
                    Else
                        Return "Update unsuccessful"
                    End If
                End If

            Else
                Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnsaveCRNClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnsaveCRNClick", EX)
            Return "Exception: " & EX.Message
        End Try
        Return Nothing
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsaveRefNoClick(StatusValue As String, RefNoValue As String, ByVal lblCaseIdValue As String, currentuser As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim StrBldr As New StringBuilder
                Dim Query As String = ""
                Dim UpdateCriteria As Integer = 0
                Dim bool As Boolean = False

                If RefNoValue IsNot "" Then
                    StrBldr.Append("Update Case_Master Set ReferenceNumber=@ref")
                    If StatusValue = "New" Then
                        StrBldr.Append(", NewMsgArrived = 0, status ='Pending',ownedby =@UserId,openeddate=@mDate,escalationlevel=1")
                    End If
                    StrBldr.Append(", ModifiedDate =@mDate where caseId = @caseId")
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(StrBldr.ToString(), sqlCon)
                            com.Parameters.AddWithValue("@UserId", currentuser)
                            com.Parameters.AddWithValue("@ref", RefNoValue)
                            com.Parameters.AddWithValue("@mDate", DateTime.Now)
                            com.Parameters.AddWithValue("@caseId", lblCaseIdValue)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                End If

                If bool = True Then
                    Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnsaveRefNoClick", "Reference tag updated for caseid: " & lblCaseIdValue)
                    Return "Reference tag updated sucessfully"
                Else
                    Return "Update unsuccessful"
                End If
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnsaveRefNoClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnsaveRefNoClick", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function
    Private Sub BindWorkcodesTree(ByVal MailboxId As String)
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
                    com.Parameters.AddWithValue("@mailboxId", MailboxId)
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

                    Dim tr2 As New TreeNode(dt.Rows(i).Item("Description") + "-" + dt.Rows(i).Item("Workcode"))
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

                        Dim tr2 As New TreeNode(dt.Rows(i).Item("Description") + "-" + dt.Rows(i).Item("Workcode"))

                        TreeView1.Nodes(lastTreeNodeIndex).ChildNodes(lastTreeChildNodeIndex).ChildNodes.Add(tr2)
                        Exit Try
                    Catch ex As Exception
                        Dim a = 1
                    End Try
                End If
            Next

            processNode(TreeView1.Nodes)

        Catch ex As Exception
            Logger.catchFunc("", "WhatsappCase_Detail", "BindWorkcodesTree", ex)
        Finally
            If GetSetting("expandworkcodes") = "true" Then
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
                    com.Parameters.AddWithValue("@groupId", hdnGroupID.Value)
                    junkWC = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim strQuery = "", stats = "", ownby = ""
            If lblStatus.Text = "New" Then
                strQuery = "Update Case_Master set NewMsgArrived = 0, openeddate=@mDate, replieddate=@mDate, escalationlevel=1, status=@status, Workcode =@wcode, ownedby=@ownedby ,ModifiedDate =@mDate where caseId = @caseId"
                stats = "Replied"
                ownby = hdnUserID.Value
            Else
                strQuery = "Update Case_Master set NewMsgArrived = 0,status=@status,Workcode =@wcode ,replieddate=@mDate, ModifiedDate =@mDate where caseId = @caseId"
                stats = "Replied"
            End If

            Dim bool As Boolean = False
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(strQuery, sqlCon)
                    com.Parameters.AddWithValue("@wcode", junkWC)
                    com.Parameters.AddWithValue("@status", stats)
                    com.Parameters.AddWithValue("@mDate", DateTime.Now)
                    com.Parameters.AddWithValue("@ownedby", ownby)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) values(@caseid,@wcode,@dt,@userid,'Whatsapp')", sqlCon)
                    com.Parameters.AddWithValue("@wcode", junkWC)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using


            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Whatsapp_Transactions set userid =@userid where caseId = @caseId", sqlCon)
                    com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(Context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnMarkJunk", "Caseid: " & hdnCaseId.Value & " is marked as junk")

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

                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", Session("PreviousState")) '"Ready"
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW"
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
            Logger.catchFunc("", "WhatsAppCaseDetail", "btnMarkJunk", ex)
        End Try

    End Sub

    Protected Sub FetchCasesWorkcodes()
        Try
            Dim dtWorkodes As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select top 5  wc.description As [WorkcodeDesc] from Cases_Workcodes cw
    left join [Workcodes] wc On cw.workcode = wc.workcode where caseid  = @caseId order by cw.addedon desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                    objDA.Fill(dtWorkodes)
                End Using
                sqlCon.Close()
            End Using
            If dtWorkodes.Rows.Count > 0 Then

                lblWrkCode.Text = dtWorkodes.Rows(0)("WorkcodeDesc").ToString()
                If dtWorkodes.Rows.Count > 1 Then
                    lblWrkCode.Text = lblWrkCode.Text + "<br />" + dtWorkodes.Rows(1)("WorkcodeDesc").ToString() + "..."
                Else
                    lblWrkCode.Text = lblWrkCode.Text + "..."
                End If
                For Each row As DataRow In dtWorkodes.Rows
                    lblWrkCode.ToolTip += row("WorkcodeDesc").ToString() + Environment.NewLine
                Next

            Else
                lblWrkCode.Text = "-"
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "FetchCaserWorkcodes", ex)
        End Try
    End Sub

    <System.Web.Services.WebMethod()>
    Public Shared Function GetMessage(CaseID As String)
        Dim context As HttpContext = HttpContext.Current
        Try
            Dim query As String = "Select FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate,* from whatsapp_Transactions where CaseID = @CaseID and Direction= @Direction and (IsRead = @IsRead or isRead is null) order by createdDate"
            Dim TransactionsDt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@CaseID", CaseID)
                    com.Parameters.AddWithValue("@Direction", "IN")
                    com.Parameters.AddWithValue("@IsRead", "0")
                    objDA.Fill(TransactionsDt)
                End Using
                sqlCon.Close()
            End Using

            query = "update Case_Master set NewMsgArrived = 0 where caseID = '" & CaseID & "'"
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Dim status As String = ""

            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using cmd As New SqlCommand("SELECT Status FROM Case_Master WHERE CaseId = @CaseId", sqlCon)
                    cmd.Parameters.AddWithValue("@CaseId", CaseID)

                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        status = result.ToString()
                    End If
                End Using
            End Using

            Dim histArr As String = ""

            For i = 0 To TransactionsDt.Rows.Count - 1
                query = "update whatsapp_Transactions set IsRead = @IsRead where recid = @recid"
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(query, sqlCon)
                        com.Parameters.AddWithValue("@IsRead", "1")
                        com.Parameters.AddWithValue("@recid", TransactionsDt.Rows(i)("Recid"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                If TransactionsDt.Rows(i)("Type").ToString.ToUpper = "DOCUMENT" Then
                    histArr += "{""RecID"":""" & TransactionsDt.Rows(i)("Recid") & """,""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody") & """, ""Type"": """ & TransactionsDt.Rows(i)("Type") & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """,""FileName"":""" & IO.Path.GetFileName(TransactionsDt.Rows(i)("EmailBody").ToString & "") & """},"

                Else
                    histArr += "{""RecID"":""" & TransactionsDt.Rows(i)("Recid") & """,""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody") & """, ""Type"": """ & TransactionsDt.Rows(i)("Type") & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """},"

                End If

                Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "GetMessage", "New message received for caseid: " & CaseID & "  saved with recid: " & TransactionsDt.Rows(i)("Recid") & " of Type " & TransactionsDt.Rows(i)("Type") & " with Body " & TransactionsDt.Rows(i)("EmailBody") & "")
            Next



            If histArr = "" Then
                histArr = "[]"
            Else
                histArr = histArr.Remove(histArr.Length - 1)
                histArr = "[" & histArr & "]"
            End If

            Return histArr.Replace(vbLf, "\n")
        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "GetMessage", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <System.Web.Services.WebMethod()>
    <System.Web.Script.Services.ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function DetectAndSaveLanguage(ByVal recId As Integer, ByVal text As String) As String
        Try
            If String.IsNullOrWhiteSpace(text) Then Return ""

            Dim prompt As String =
                "Detect the language of the following text and return only the language name. " &
                $"Text: {text}"

            Dim obj As New WhatsApp_Case_Detail()
            Dim selectedChatBot As String = _ClsSettings.GetSetting("aichatbot", systemSettings)
            Dim response As String = ""

            If selectedChatBot = "chatgpt" Then
                response = Task.Run(Function() obj.CallOpenAIAPI(prompt)).Result()
            ElseIf selectedChatBot = "deepseek" Then
                response = Task.Run(Function() obj.CallDeepseekAPI(prompt)).Result()
            ElseIf selectedChatBot = "llama" Then
                response = Task.Run(Function() obj.CallLlamaAPI(prompt)).Result()
            Else
                Return "No Chatbot found"
            End If

            response = response.Trim()

            Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using cmd As New SqlCommand("UPDATE WhatsApp_Transactions SET LanguageDetected = @languageDetected WHERE RecId = @recid", con)
                    cmd.Parameters.AddWithValue("@languageDetected", response)
                    cmd.Parameters.AddWithValue("@recid", recId)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return response

        Catch ex As Exception
            Logger.catchFunc("", "WhatsApp_Case_Detail.vb", "DetectAndSaveLanguage", ex)
            Return "Error while detecting language."
        End Try
    End Function



    <System.Web.Services.WebMethod()>
    <System.Web.Script.Services.ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function TranslateText(ByVal text As String, ByVal recId As Integer) As String
        Try
            If String.IsNullOrWhiteSpace(text) Then Return ""

            Dim prompt As String =
                "You are a professional translator. Translate the following text into English. " &
                "Return only the translated text, no explanation or labels. " &
                $"Text: {text}"

            Dim obj As New WhatsApp_Case_Detail()
            Dim selectedChatBot As String = _ClsSettings.GetSetting("aichatbot", systemSettings)
            Dim response = ""
            If selectedChatBot = "chatgpt" Then
                response = Task.Run(Function() obj.CallOpenAIAPI(prompt)).Result()
            ElseIf selectedChatBot = "deepseek" Then
                response = Task.Run(Function() obj.CallDeepseekAPI(prompt)).Result()
            ElseIf selectedChatBot = "llama" Then
                response = Task.Run(Function() obj.CallLlamaAPI(prompt)).Result()
            Else
                Return "No Chatbot founded"
            End If

            Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using cmd As New SqlCommand("UPDATE WhatsApp_Transactions SET TranslatedMessage = @translatedMessages WHERE RecId = @recid", con)
                    cmd.Parameters.AddWithValue("@translatedMessages", response)
                    cmd.Parameters.AddWithValue("@recid", recId)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return response
        Catch ex As Exception
            Logger.catchFunc("", "WhatsApp_Case_Detail.vb", "TranslateText", ex)
            Return "CallChatGPT failed."
        End Try
    End Function

    <System.Web.Services.WebMethod()>
    <System.Web.Script.Services.ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function TranslateOutgoingText(ByVal text As String, ByVal targetLang As String) As String
        Try
            If String.IsNullOrWhiteSpace(text) Then Return ""

            If String.IsNullOrWhiteSpace(targetLang) OrElse targetLang.ToLower() = "unknown" Then
                targetLang = "English"
            End If

            Dim prompt As String =
                $"You are a professional translator. Translate the following text into {targetLang} naturally and conversationally. " &
                "Return only the translated text, no explanation or labels. " &
                $"Text: {text}"

            Dim obj As New WhatsApp_Case_Detail()
            Dim selectedChatBot As String = _ClsSettings.GetSetting("aichatbot", systemSettings)
            Dim response As String = ""

            If selectedChatBot = "chatgpt" Then
                response = Task.Run(Function() obj.CallOpenAIAPI(prompt)).Result()
            ElseIf selectedChatBot = "deepseek" Then
                response = Task.Run(Function() obj.CallDeepseekAPI(prompt)).Result()
            ElseIf selectedChatBot = "llama" Then
                response = Task.Run(Function() obj.CallLlamaAPI(prompt)).Result()
            Else
                Return "No Chatbot found"
            End If

            Return response.Trim()

        Catch ex As Exception
            Logger.catchFunc("", "WhatsApp_Case_Detail.vb", "TranslateOutgoingText", ex)
            Return "Translation failed."
        End Try
    End Function


    <System.Web.Services.WebMethod()>
    Public Shared Function GetCaseInfo(CaseID As String)

        Dim context As HttpContext = HttpContext.Current
        Try
            Dim query = "select e.*,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate , u.UserName,CASE WHEN Direction = 'Outbound' THEN 'OUT' ELSE Direction  END as NewDirection 
        from Whatsapp_Transactions e left join users u on e.userid = u.userid where CaseId = @caseId and testflag is null order by createddate"
            Dim TransactionsDt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseid", CaseID)
                    objDA.Fill(TransactionsDt)
                End Using
                sqlCon.Close()
            End Using

            Dim histArr As String = ""

            For i = 0 To TransactionsDt.Rows.Count - 1
                query = "update whatsapp_Transactions set IsRead = @IsRead where recid = @recid"
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(query, sqlCon)
                        com.Parameters.AddWithValue("@IsRead", "1")
                        com.Parameters.AddWithValue("@recid", TransactionsDt.Rows(i)("Recid"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                If TransactionsDt.Rows(i)("Type").ToString.ToUpper = "DOCUMENT" Then
                    histArr += "{""Direction"":""" & TransactionsDt.Rows(i)("NewDirection") & """,""RecID"":""" & TransactionsDt.Rows(i)("recid") & """, ""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody") & """, ""Type"": """ & TransactionsDt.Rows(i)("Type") & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """, ""UserName"": """ & TransactionsDt.Rows(i)("UserName") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """,""FileName"":""" & IO.Path.GetFileName(TransactionsDt.Rows(i)("EmailBody").ToString & "") & """},"
                Else
                    histArr += "{""Direction"":""" & TransactionsDt.Rows(i)("NewDirection") & """,""RecID"":""" & TransactionsDt.Rows(i)("recid") & """,""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody").ToString.Replace("""", "\""") & """, ""Type"": """ & TransactionsDt.Rows(i)("Type") & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """, ""UserName"": """ & TransactionsDt.Rows(i)("UserName") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """},"
                End If
            Next

            If histArr = "" Then
                histArr = "[]"
            Else
                histArr = histArr.Remove(histArr.Length - 1)
                histArr = "[" & histArr & "]"
            End If

            histArr = histArr.Replace(vbCrLf, "\n")
            histArr = histArr.Replace(vbLf, "\n").Replace("\", "\\")

            Dim str As String = "{""Chat"":" & histArr & " }"
            Return str

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "GetCaseInfo", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function SendMessage(transDirection As String, EmailTo As String, ChatID As String, CaseID As String, SenderName As String, Body As String, subject As String, fromn As String, AgentID As String, GroupId As String, ChannelId As String, Status As String, Msg As String, Translated As String)

        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim GroupName = ""
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select groupname from Groups where groupid = @groupid", sqlCon)
                        com.Parameters.AddWithValue("@groupid", GroupId)
                        GroupName = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using

                Dim dtt = DateTime.Now
                dtt = DateTime.ParseExact(dtt.ToString("yyyy-MM-dd HH:mm:ss"), "yyyy-MM-dd HH:mm:ss", Nothing)

                Dim existing As Boolean = 0
                Dim emailRecId As Integer
                'existingCase

                If Msg = "WaitResponse" Then
                    Body = "Hello!, " & Environment.NewLine & "Are you still there?"
                ElseIf Msg = "FinalThankyouMsg" Then
                    Body = "Thank you for contacting. Hope to see you again soon. Bye..."
                End If
                Dim query As String = "Insert into Whatsapp_Transactions (Sent,EmailTo,ChatId,modifieddate,IfExisting,CaseId, Type , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
    EmailFrom,userid,groupid,channelid,GroupName,TranslatedMessage)
    output INSERTED.recID values (0,@emailto,@chatid,@dateT,@IfExisting,@caseId ,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName,@translatedMessage)"

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(query, sqlCon)
                        com.Parameters.AddWithValue("@chatid", ChatID)
                        com.Parameters.AddWithValue("@dateT", dtt)
                        com.Parameters.AddWithValue("@IfExisting", existing)
                        com.Parameters.AddWithValue("@caseId", CaseID)
                        com.Parameters.AddWithValue("@type", "chat")
                        com.Parameters.AddWithValue("@subject", subject)
                        com.Parameters.AddWithValue("@body", Body)
                        com.Parameters.AddWithValue("@direction", transDirection)
                        com.Parameters.AddWithValue("@emailto", EmailTo)
                        com.Parameters.AddWithValue("@from", fromn)
                        com.Parameters.AddWithValue("@fromName", SenderName)
                        com.Parameters.AddWithValue("@userid", AgentID)
                        com.Parameters.AddWithValue("@groupid", GroupId)
                        com.Parameters.AddWithValue("@channelid", ChannelId)
                        com.Parameters.AddWithValue("@GroupName", GroupName)
                        com.Parameters.AddWithValue("@translatedMessage", Translated)

                        emailRecId = Convert.ToInt32(com.ExecuteScalar())
                    End Using
                    sqlCon.Close()
                End Using

                Dim stats = "", strQuery = ""
                If Status = "New" Then
                    strQuery = "update [Case_Master] Set userworkingon = 0,NewMsgArrived = 0, status=@status,lasttransactiondate = @dt, ReplySent = @ReplySent, ModifiedDate =@dt ,openeddate=@dt , escalationlevel=1 ,ownedby =@userid, currentuser=@userid where caseId = @caseId"
                    stats = "Pending"
                Else
                    strQuery = "update [Case_Master] Set userworkingon = 0,SmtpExceptionOccurred = 0,NewMsgArrived = 0,lasttransactiondate = @dt,ReplySent = @ReplySent, ModifiedDate =@dt ,ownedby =@userid where caseId = @caseId"
                    stats = Status
                End If

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(strQuery, sqlCon)
                        com.Parameters.AddWithValue("@ReplySent", 1)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@caseId", CaseID)
                        com.Parameters.AddWithValue("@status", stats)
                        com.Parameters.AddWithValue("@userid", AgentID)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "SendMessage", "Whatsapp msg saved in db for caseid: " & CaseID & " ,Msg: " & Body)
                Return "{""RecID"": " & emailRecId & ",""Status"": ""OK"",""cDate"":""" & dtt & """,""lblStatus"":""" & stats & """,""Body"":""" & Body.Replace(vbCrLf, "\n").Replace(vbLf, "\n").Replace("\", "\\") & """}"
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "btnUpdateClick", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "WhatsAppCaseDetail", "SendMessage", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function


    <System.Web.Services.WebMethod()>
    Public Shared Function SendFile(transDirection As String, CaseID As String, SenderName As String, subject As String, fromn As String, EmailTo As String, ChatID As String, FileBytes As String, FileName As String, AgentID As String, GroupId As String, ChannelId As String, Status As String)
        Dim context As HttpContext = HttpContext.Current

        Try
            ' Get group name
            Dim GroupName As String = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select groupname from Groups where groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@groupid", GroupId)
                    GroupName = com.ExecuteScalar()
                End Using
            End Using

            Dim bytes() As Byte = Convert.FromBase64String(FileBytes)
            Dim fileExt As String = IO.Path.GetExtension(FileName)
            Dim timestamp As String = Format(Now, "yyyyMMddHHmmssfff")
            Dim savePath As String = Path.Combine(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString(), "Whatsapp", CaseID)

            If Not Directory.Exists(savePath) Then Directory.CreateDirectory(savePath)

            Dim finalFileName As String = timestamp & fileExt
            Dim originalFilePath As String = Path.Combine(savePath, finalFileName)
            File.WriteAllBytes(originalFilePath, bytes)

            Dim extLower As String = fileExt.ToLower()
            Dim tyype As String = "unknown"
            If extLower = ".ogg" Or extLower = ".opus" Or extLower = ".mp3" Or extLower = ".wav" Or extLower = ".webm" Or extLower = ".amr" Then
                tyype = "audio"
            ElseIf extLower = ".jpg" Or extLower = ".jpeg" Or extLower = ".png" Or extLower = ".gif" Then
                tyype = "image"
            ElseIf extLower = ".mp4" Or extLower = ".mov" Or extLower = ".avi" Or extLower = ".mkv" Or extLower = ".wmv" Then
                tyype = "video"
            ElseIf extLower = ".pdf" Or extLower = ".txt" Or extLower = ".doc" Or extLower = ".docx" Then
                tyype = "document"
            End If

            Dim mp3FileName As String = timestamp & ".mp3"
            Dim mp3FilePath As String = Path.Combine(savePath, mp3FileName)

            If tyype = "audio" And extLower <> ".mp3" Then
                Dim ffmpegPath As String = "C:\eAgent\ffmpeg-8.0.1-full_build\bin\ffmpeg.exe"
                Dim psi As New ProcessStartInfo(ffmpegPath)

                psi.Arguments = $"-i ""{originalFilePath}"" -vn -ar 44100 -ac 1 -b:a 128k ""{mp3FilePath}"""
                psi.CreateNoWindow = True
                psi.UseShellExecute = False
                Dim proc As Process = Process.Start(psi)
                proc.WaitForExit()

                finalFileName = mp3FileName
            End If

            Dim Body As String = ConfigurationManager.AppSettings("AttachmentsURL").ToString() &
                             "Whatsapp/" & CaseID & "/" & finalFileName
            Dim CreatedDate As String = Format(Now(), "dd-MM-yyyy hh:mm:ss tt")

            Dim emailRecId As Integer
            Dim existing As Boolean = False
            Dim insertQuery As String =
            "INSERT INTO Whatsapp_Transactions (sent, EmailTo, IfExisting, CaseId, ChatId, Type, EmailSubject, EmailBody, CreatedDate, Status, Direction, EmailFromName, EmailFrom, userid, groupid, channelid, GroupName) " &
            "OUTPUT INSERTED.recID " &
            "VALUES (0,@EmailTo,@IfExisting,@CaseId,@ChatId,@Type,@Subject,@Body,@DateT,'New',@Direction,@FromName,@From,@UserID,@GroupId,@ChannelId,@GroupName)"

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(insertQuery, sqlCon)
                    com.Parameters.AddWithValue("@EmailTo", EmailTo)
                    com.Parameters.AddWithValue("@IfExisting", existing)
                    com.Parameters.AddWithValue("@CaseId", CaseID)
                    com.Parameters.AddWithValue("@ChatId", ChatID)
                    com.Parameters.AddWithValue("@Type", tyype)
                    com.Parameters.AddWithValue("@Subject", subject)
                    com.Parameters.AddWithValue("@Body", Body)
                    com.Parameters.AddWithValue("@DateT", DateTime.Now)
                    com.Parameters.AddWithValue("@Direction", transDirection)
                    com.Parameters.AddWithValue("@From", fromn)
                    com.Parameters.AddWithValue("@FromName", SenderName)
                    com.Parameters.AddWithValue("@UserID", AgentID)
                    com.Parameters.AddWithValue("@GroupID", GroupId)
                    com.Parameters.AddWithValue("@ChannelID", ChannelId)
                    com.Parameters.AddWithValue("@GroupName", GroupName)

                    emailRecId = Convert.ToInt32(com.ExecuteScalar())
                End Using
            End Using

            Dim stats As String = If(Status = "New", "Pending", Status)
            Dim updateQuery As String = If(Status = "New",
            "UPDATE Case_Master SET NewMsgArrived = 0, status=@status, lasttransactiondate=@dt, ReplySent=1, ModifiedDate=@dt, openeddate=@dt, escalationlevel=1, ownedby=@userid, currentuser=@userid WHERE caseId=@caseId",
            "UPDATE Case_Master SET userworkingon=0, SmtpExceptionOccurred=0, NewMsgArrived=0, lasttransactiondate=@dt, ReplySent=1, ModifiedDate=@dt, ownedby=@userid WHERE caseId=@caseId")

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(updateQuery, sqlCon)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.Parameters.AddWithValue("@status", stats)
                    com.Parameters.AddWithValue("@userid", AgentID)
                    com.ExecuteNonQuery()
                End Using
            End Using

            Logger.logActivity(context.Session("LoginName").ToString(), "WhatsAppCaseDetail", "SendFile", "WhatsApp file saved: " & Body)

            Return "{""RecID"":" & emailRecId &
               ",""Status"":""OK"",""FileURL"":""" & Body &
               """,""FileName"":""" & finalFileName &
               """,""CreatedDate"":""" & CreatedDate &
               """,""lblStatus"":""" & stats &
               """,""Type"":""" & tyype & """}"

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString(), "WhatsAppCaseDetail", "SendFile", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function


    Private Sub processNode(ByVal nodes As TreeNodeCollection)
        For Each node In nodes
            node.SelectAction = TreeNodeSelectAction.None
            If node.ChildNodes.Count > 0 Then
                processNode(node.ChildNodes)
            End If
        Next
    End Sub

    Protected Sub callAliveTimerFunc()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "function", "callAliveTimeTimer(60);", True)
    End Sub

    Protected Sub btnSearchWorkcode_Click(sender As Object, e As EventArgs)
        Dim _Common As New ClsCommon()
        TreeView1.CollapseAll()
        Dim searchFor As String = txtSearchWorkcode.Text.Trim().ToUpper()
        If searchFor <> "" Then
            _Common.ClearHighlights(TreeView1.Nodes)
            _Common.HighlightNodes(TreeView1.Nodes, searchFor)
        End If
    End Sub



    Public Function GetSetting(ByVal key As String) As String
        If systemSettings IsNot Nothing AndAlso systemSettings.ContainsKey(key) Then
            Return systemSettings(key)
        End If
        Return String.Empty
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function caseTimeout(CaseID As String, UserID As String) As String

        Try


            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) 
    select @caseId,workcode,getdate(),@userid,'Whatsapp' from workcodes where description = 'Abondoned'", sqlCon)

                    com.Parameters.AddWithValue("@userid", UserID)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If HttpContext.Current.Session("RoleTitle") = "Agent" Then

                If HttpContext.Current.Session("PreviousState") Is Nothing Then
                    HttpContext.Current.Session("PreviousState") = "Timed out"
                End If

                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (CaseId,UserId,ActivityTime,Activity,Duration,PreviousState) values (@CaseId,@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)
                        com.Parameters.AddWithValue("@UserId", UserID)
                        com.Parameters.AddWithValue("@CaseId", CaseID)
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW-Stuck")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                HttpContext.Current.Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = "ACW-Stuck"

            End If
            Dim bool As Boolean = False
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Case_Master  set UserWorkingOn = 0, RepliedDate=@dt,NewMsgArrived=0, Status = @Status, CurrentUser =@cUser,ModifiedDate =@dt  where caseId = @caseId ", sqlCon)
                    com.Parameters.AddWithValue("@Status", "Replied")
                    com.Parameters.AddWithValue("@cUser", UserID)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(HttpContext.Current.Session("LoginName").ToString, "WhatsappCaseDetail", "caseTimeout", "Caseid: " & CaseID & " marked as abondoned/replied by the system ")
            If bool = True Then

                If HttpContext.Current.Session("RoleTitle") = "Agent" Then
                    Return "Agent redirected"
                Else
                    Return "Supervisor redirected"
                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "WhatsAppCaseDetail", "caseTimeout", ex)
        End Try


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
End Class