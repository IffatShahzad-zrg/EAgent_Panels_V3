Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports System.Web.Services

Public Class WebChat_Case_Detail
    Inherits System.Web.UI.Page

    Dim _ClsEncryption As New ClsEncryption
    Shared _clsDBAccess As New ClsDbAccess
    Dim _Cls_CSRF = New ClsSecurity
    Shared systemSettings As Dictionary(Of String, String)
    Shared _ClsSettings As New ClsSettings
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

                    Dim decryptedCaseid = _ClsEncryption.DecryptData(Request.QueryString("id"))
                    hdnCaseId.Value = decryptedCaseid
                End If
                hdnUserID.Value = Session("UserID").ToString()
                systemSettings = _ClsSettings.LoadSystemSettings()
                hdnAutoCaseExit.Value = GetSetting("autoexitfromwebchatcaseafter")

                Dim raw As String = _ClsSettings.GetSettingValue("ShowWebChatAttachmentIcon").ToLower()
                Dim flag As Boolean = (raw = "true")
                attachimage.Visible = flag


                'attachimage.Visible = GetSetting("ShowWebChatAttachmentIcon") = "true"

                If Session("RoleTitle") = "Supervisor" Then
                    hdnCaseRedirect.Value = Session("homeIconPath")

                ElseIf Session("RoleTitle") = "Agent" Then
                    hdnCaseRedirect.Value = "../Agent_Panel/NotReady.aspx"
                    callAliveTimerFunc()
                End If


                hdnChannelId.Value = _clsDBAccess.GetScalar("Select channelid from Channels where channel = 'webchat'")


                'For Each row As DataRow In dtSetting.Rows
                '    If row.Item("SettingName").tolower() = "relatedcasepagesize" Then
                '        _pageSize = row.Item("SettingValue")
                '    End If
                '    If row.Item("SettingName").tolower() = "fileuploadsize" Then
                '        hdnfileUploadSizeMB.Value = row.Item("SettingValue")
                '    End If
                '    If row.Item("SettingName").tolower() = "autoexitfromwebchatcaseafter" Then
                '        hdnAutoExitFromWebchatCaseAfter.Value = row.Item("SettingValue")
                '    End If
                '    If row.Item("SettingName").tolower() = "expandworkcodes" Then
                '        hdnExpandWorkcodes.Value = row.Item("SettingValue")
                '    End If
                '    If row.Item("SettingName").tolower() = "waitforresponsechat" Then
                '        hdnWaitForResponse.Value = row.Item("SettingValue")
                '    End If
                '    If row.Item("SettingName").tolower() = "finalresponsewaitchat" Then
                '        hdnFinalThankyouMsg.Value = row.Item("SettingValue")
                '    End If
                'Next
                hdnWaitForResponse.Value = GetSetting("waitforresponsechat")
                hdnFinalThankyouMsg.Value = GetSetting("finalresponsewaitchat")

                txtPhone.Attributes.Add("onkeydown", "return (event.keyCode!=13);")
                txtRefNo.Attributes.Add("onkeydown", "return (event.keyCode!=13);")
                txtCRN.Attributes.Add("onkeydown", "return (event.keyCode!=13);")


                strlogtkn.Value = _Cls_CSRF.GenerateToken()
                CaseMasterData()
                FetchCasesWorkcodes()
                Webchat_TransactionsData()

                If lblStatus.Text = "Pending" Then
                    btnMarkJunk.Attributes("style") &= "pointer-events:visible; background-color:#489348;"
                Else
                    btnMarkJunk.Attributes("style") &= "pointer-events:none; background:grey;"
                End If

                Dim homeIconRedirect As HtmlAnchor = Me.Page.Master.FindControl("homeIconRedirect")
                If lblStatus.Text = "Replied" Then

                    btneditRefNo.Style.Add("pointer-events", "none")
                    refnopencil.Style.Add("color", "black")

                    txtBody.Enabled = False

                    arrowImage.Style.Add("pointer-events", "none")
                    attachimage.Style.Add("pointer-events", "none")
                Else
                    homeIconRedirect.Visible = False
                End If

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select ContactNumber,CRN FROM Contacts where emailId = @emailId", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@emailId", lblSenderEmailAddress.ToolTip)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                If dt.Rows.Count > 0 Then
                    If Not IsDBNull(dt.Rows(0)("CRN")) AndAlso Not dt.Rows(0)("CRN") = "" Then
                        lblCRN.Text = If(dt.Rows(0)("CRN").ToString().Length > 8, dt.Rows(0)("CRN").ToString().Substring(0, 8) & "..", dt.Rows(0)("CRN").ToString())
                        lblCRN.ToolTip += dt.Rows(0)("CRN").ToString
                    End If

                    If Not IsDBNull(dt.Rows(0)("ContactNumber")) AndAlso Not dt.Rows(0)("ContactNumber") = "" Then
                        lblPhone.Text = If(dt.Rows(0)("ContactNumber").ToString().Length > 8, dt.Rows(0)("ContactNumber").ToString().Substring(0, 8) & "..", dt.Rows(0)("ContactNumber").ToString())
                        lblPhone.ToolTip += dt.Rows(0)("ContactNumber").ToString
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
            Logger.catchFunc("", "WebchatCaseDetail", "Page_Load", ex)
        End Try

    End Sub

    Protected Sub CaseMasterData()
        Try
            Dim dt As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,CaseId,ReferenceNumber,[Type],ReceiverMailbox,SenderAddress,SenderName,OwnedBy,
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

                If Not IsDBNull(dt.Rows(0)("SenderAddress")) AndAlso Not dt.Rows(0)("SenderAddress") = "" Then
                    lblSenderEmailAddress.Text = If(dt.Rows(0)("SenderAddress").ToString().Length > 20, dt.Rows(0)("SenderAddress").ToString().Substring(0, 20) & "..", dt.Rows(0)("SenderAddress").ToString())
                    lblSenderEmailAddress.ToolTip += dt.Rows(0)("SenderAddress").ToString
                End If

                txtTo.Value = dt.Rows(0)("SenderAddress").ToString()
                txtFrom.Value = dt.Rows(0)("ReceiverMailbox").ToString()
                txtFromName.Value = dt.Rows(0)("ReceiverName").ToString()

                If Not IsDBNull(dt.Rows(0)("SenderName")) AndAlso Not dt.Rows(0)("SenderName") = "" Then
                    lblSenderName.Text = If(dt.Rows(0)("SenderName").ToString().Length > 20, dt.Rows(0)("SenderName").ToString().Substring(0, 20) & "..", dt.Rows(0)("SenderName").ToString())
                    lblSenderName.ToolTip += dt.Rows(0)("SenderName").ToString
                End If


                hdnOwndBy.Value = dt.Rows(0)("OwnedBy").ToString()

                lblStatus.Text = dt.Rows(0)("Status").ToString()

                Dim qry = ""
                If lblStatus.Text = "New" Then
                    qry = "Update Case_Master Set status='Pending', UserWorkingOn = 1, CurrentUser = @Userid, NewMsgArrived = @NewMsgArrived, AssignedToOwner = @AssignedToOwner,ModifiedDate = @dt where caseId = @caseId "
                    lblStatus.Text = "Pending"
                Else
                    qry = "Update Case_Master Set UserWorkingOn = 1, CurrentUser = @Userid where caseId = @caseId "
                End If

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(qry, sqlCon)
                        com.Parameters.AddWithValue("@NewMsgArrived", 0)
                        com.Parameters.AddWithValue("@Userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@AssignedToOwner", 0)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                lblDat.Text = "Created On: " & dt.Rows(0)("cDate").ToString
                'lblEmailSubject.Text = "<i class=""fa fa-comment-o""></i>  " & dt.Rows(0)("Subject").ToString()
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
            Logger.catchFunc("", "WebchatCaseDetail", "CaseMasterData", ex)
        End Try
    End Sub

    Protected Sub Webchat_TransactionsData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "WebchatTransDataFunc();", True)
    End Sub

    Protected Sub BindddlQuickReplies(ByVal MailboxId As String)
        Try
            Dim dtQuickReplies As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT * from QuickReplies where MailboxId = @MailboxId", sqlCon)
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
                ddlQuickReplies.Items.Insert(0, New ListItem("Insert Quick Reply", ""))
            End If

        Catch ex As Exception
            Logger.catchFunc("", "WebchatCaseDetail", "BindDdlQuickReplies", ex)
        End Try
    End Sub

    Protected Sub ddlQuickReplies_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim currentTxtBody As String = txtBody.Text
        Dim newTxtBody As String = ddlQuickReplies.SelectedItem.Text

        txtBody.Text = newTxtBody & "   " & currentTxtBody

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "resizeTextBox();", True)
    End Sub

    Private Sub BindDataHistoryRepeater()
        Try
            Dim dtRelatedCases As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("select top " & GetSetting("relatedcasecount") & " FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,CaseId,Type,Subject,OwnedBy,
                    status as [statusCheck]              
                from Case_Master where workcode is null and 
(( SenderAddress =@senderAdd and ReceiverMailbox = @mailboxEmail) or  ( SenderAddress =@mailboxEmail and ReceiverMailbox = @senderAdd))
and channel = 'Webchat' and caseid != @caseid order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@mailboxEmail", txtFrom.Value)
                    com.Parameters.AddWithValue("@caseid", hdnCaseId.Value)
                    com.Parameters.AddWithValue("@senderAdd", lblSenderEmailAddress.ToolTip)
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
            Logger.catchFunc(Session("LoginName").ToString, "WebchatCaseDetail", "BindDataIntoRelatedCaseRepeater", ex)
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
                    Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) values(@caseid,@wcode,@dt,@userid,'Webchat')", sqlCon)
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
                Dim qry = "Insert into Transactions_Notes (Notes,notesaddedby,notesaddedon,caseid) Values (@note,@UserId,@mDate,@caseid)"

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(qry.ToString(), sqlCon)
                        com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                        com.Parameters.AddWithValue("@CaseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@mDate", DateTime.Now)
                        com.Parameters.AddWithValue("@note", txtNotes.Text)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                Logger.logActivity(Context.Session("LoginName").ToString, "WebchatCaseDetail", "btnMarkReplied", "Notes inserted for caseid: " & hdnCaseId.Value)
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
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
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
                    com.Parameters.AddWithValue("@UserWorkingOn", 0)
                    com.Parameters.AddWithValue("@cUser", hdnUserID.Value)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            'If bool = True Then

            '    If Session("RoleTitle") = "Agent" Then
            '        Me.Page.Response.Redirect("../AgentNotReady.aspx", False)
            '    Else
            '        Response.Redirect(Session("homeIconPath"), False)
            '    End If
            'End If


            'If bool = True Then
            '    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayAudio", "document.getElementById('clickUpdateSuccess').play();", True)

            '    'If Session("RoleTitle") = "Agent" Then
            '    '    Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
            '    'Else
            '    '    Response.Redirect(Session("homeIconPath"), False)
            '    'End If
            '    Dim redirectUrl As String
            '    If Session("RoleTitle") = "Agent" Then
            '        redirectUrl = "../Agent_Panel/NotReady.aspx"
            '    Else
            '        redirectUrl = Session("homeIconPath").ToString()
            '    End If
            '    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Redirect", "setTimeout(function(){ window.location='" & redirectUrl & "'; }, 1000);", True)

            'End If

            If bool = True Then

                ' respects mute / unmute
                ScriptManager.RegisterStartupScript(
                    Me,
                    Me.GetType(),
                    "PlayAudio",
                    "playAudio('clickUpdateSuccess');",
                    True
                )

                Dim redirectUrl As String
                If Session("RoleTitle") = "Agent" Then
                    redirectUrl = "../Agent_Panel/NotReady.aspx"
                Else
                    redirectUrl = Session("homeIconPath").ToString()
                End If

                ScriptManager.RegisterStartupScript(
                    Me,
                    Me.GetType(),
                    "Redirect",
                    "setTimeout(function(){ window.location='" & redirectUrl & "'; }, 1000);",
                    True
                )

            End If


        Catch ex As Exception
            Logger.catchFunc("", "WebchatCaseDetail", "btnMarkReplied_Click", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsaveCRNClick(ByVal OwnedByValue As String, ByVal StatusValue As String, ByVal CRNValue As String, ByVal SenderEmailAddressValue As String, ByVal caseid As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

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
                    ownby = HttpContext.Current.Session("UserID")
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
                        rtn = "CRN updated sucessfully"
                    Else
                        rtn = "Update unsuccessful"
                    End If
                End If

                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "btnsaveCRNClick", "CRN updated for contact: " & SenderEmailAddressValue)

                Return rtn
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "btnsaveCRNClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc("", "WebchatCaseDetail", "btnsaveCRNClick", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsavePhoneClick(ByVal PhoneValue As String, ByVal SenderEmailAddressValue As String, ByVal SenderNameValue As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim bool As Boolean = False
                Dim bool1 As Boolean = False

                If PhoneValue IsNot "" Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Contacts Set ContactNumber = @ContactNumber, UpdatedOn =@mDate  where emailId = @sendAdd", sqlCon)
                            com.Parameters.AddWithValue("@ContactNumber", PhoneValue)
                            com.Parameters.AddWithValue("@mDate", DateTime.Now)
                            com.Parameters.AddWithValue("@sendAdd", SenderEmailAddressValue)
                            bool = com.ExecuteNonQuery()
                        End Using
                    End Using

                    If bool = True Then
                        rtn = "Phone number updated sucessfully"
                    Else
                        rtn = "Update unsuccessful"
                    End If
                End If

                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "btnsavePhoneClick", "Phone number updated for contact: " & SenderEmailAddressValue)

                Return rtn
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "btnsavePhoneClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc("", "WebchatCaseDetail", "btnsavePhoneClick", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsaveRefNoClick(StatusValue As String, RefNoValue As String, recid As String, ByVal lblCaseIdValue As String, currentuser As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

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
                    rtn = "Reference tag updated sucessfully"
                Else
                    rtn = "Update unsuccessful"
                End If

                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "btnsaveRefNoClick", "Case data updated for caseid: " & lblCaseIdValue)

                Return rtn
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "btnsaveRefNoClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc("", "WebchatCaseDetail", "btnsaveRefNoClick", EX)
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
            Logger.catchFunc("", "WebchatDetail", "BindWorkcodesTree", ex)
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
                Using com As New SqlCommand("Update Webchat_Transactions set userid =@userid where caseId = @caseId", sqlCon)
                    com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(Context.Session("LoginName").ToString, "WebchatCaseDetail", "btnMarkJunk", "Caseid: " & hdnCaseId.Value & " is marked as junk")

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
            Logger.catchFunc("", "WebchatCaseDetail", "btnMarkJunk", ex)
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
            Logger.catchFunc(Session("LoginName").ToString, "WebchatCaseDetail", "FetchCaserWorkcodes", ex)
        End Try
    End Sub

    <System.Web.Services.WebMethod()>
    Public Shared Function GetMessage(CaseID As String, CreatedDate As String)
        Dim context As HttpContext = HttpContext.Current
        Try

            CreatedDate = DateTime.ParseExact(CreatedDate, "dd-MM-yyyy hh:mm:ss tt", CultureInfo.InvariantCulture)
            Dim query = "select w.MessageType,w.EmailBody,w.UserID,w.Caption,CreatedDate,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate , u.UserName 
    from webChat_Transactions w left join users u on w.userid = u.userid where w.CaseID = '" & CaseID & "' and (w.UserId is null or w.UserId = '') and w.CreatedDate > '" & CreatedDate & "' order by createdDate"
            ' Dim query As String = "Select FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate,* from webChat_Transactions where CaseID = '" & CaseID & "' and (UserId is null or UserId = '') and CreatedDate > '" & CreatedDate & "' order by createdDate"
            Dim TransactionsDt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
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

            Dim histArr As String = ""


            For i = 0 To TransactionsDt.Rows.Count - 1
                Dim tyype = ""
                If TransactionsDt.Rows(i)("MessageType").ToString.ToUpper = "TEXT" Then
                    tyype = "chat"
                ElseIf TransactionsDt.Rows(i)("MessageType").ToString.ToUpper = "ATTACHMENT-IMG" Then
                    tyype = "image"
                Else
                    Dim mimeType = MimeMapping.GetMimeMapping(TransactionsDt.Rows(i)("EmailBody").ToString)



                    If mimeType.Contains("image") Then
                        tyype = "image"
                    ElseIf mimeType.Contains("video") Then
                        tyype = "video"
                    ElseIf mimeType.Contains("document") Then
                        tyype = "DOCUMENT"
                    ElseIf mimeType.Contains("pdf") Then
                        tyype = "DOCUMENT"
                    ElseIf mimeType.Contains("xlsx") Then
                        tyype = "DOCUMENT"
                    ElseIf mimeType.Contains("text") Then
                        tyype = "DOCUMENT"
                    End If
                End If
                If tyype = "DOCUMENT" Then
                    histArr += "{""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """,""CreatedDate1"":""" & TransactionsDt.Rows(i)("CreatedDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody") & """, ""Type"": """ & tyype & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """, ""UserName"": """ & TransactionsDt.Rows(i)("UserName") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """,""FileName"":""" & IO.Path.GetFileName(TransactionsDt.Rows(i)("EmailBody").ToString & "") & """},"
                Else
                    histArr += "{""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """,""CreatedDate1"":""" & TransactionsDt.Rows(i)("CreatedDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody").ToString.Replace("""", "\""") & """, ""Type"": """ & tyype & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """, ""UserName"": """ & TransactionsDt.Rows(i)("UserName") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """},"
                End If
                Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "GetMessage", "New message received for caseid: " & CaseID & " of Type " & tyype & " with Body " & TransactionsDt.Rows(i)("EmailBody") & "")
            Next

            If histArr = "" Then
                histArr = "[]"
            Else
                histArr = histArr.Remove(histArr.Length - 1)
                histArr = "[" & histArr & "]"
            End If

            Return histArr.Replace(vbLf, "\n")
        Catch ex As Exception
            Logger.catchFunc("", "WebchatCaseDetail", "GetMessage", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function GetCaseInfo(CaseID As String)
        Dim context As HttpContext = HttpContext.Current
        Try

            Dim query As String = ""

            query = "select w.MessageType,w.EmailBody,w.UserID,w.Caption,CreatedDate,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate , u.UserName 
    from webChat_Transactions w left join users u on w.userid = u.userid where CaseId = @caseId and testflag is null order by createddate"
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
                Dim tyype = ""
                If TransactionsDt.Rows(i)("MessageType").ToString.ToUpper = "TEXT" Then
                    tyype = "chat"
                ElseIf TransactionsDt.Rows(i)("MessageType").ToString.ToUpper = "ATTACHMENT-IMG" Then
                    tyype = "image"
                Else
                    Dim mimeType = MimeMapping.GetMimeMapping(TransactionsDt.Rows(i)("EmailBody").ToString)



                    If mimeType.Contains("image") Then
                        tyype = "image"
                    ElseIf mimeType.Contains("video") Then
                        tyype = "video"
                    ElseIf mimeType.Contains("document") Then
                        tyype = "DOCUMENT"
                    ElseIf mimeType.Contains("pdf") Then
                        tyype = "DOCUMENT"
                    ElseIf mimeType.Contains("xlsx") Then
                        tyype = "DOCUMENT"
                    ElseIf mimeType.Contains("text") Then
                        tyype = "DOCUMENT"
                    End If
                    'Dim ext = ""
                    'ext = TransactionsDt.Rows(i)("MessageType").ToString.Split(".")((TransactionsDt.Rows(i)("MessageType").ToString.Split(".").Count) - 1)
                    'If ext = "xlsx" Then
                    '    tyype = "DOCUMENT"
                    'ElseIf ext = "sql" Then
                    '    tyype = "DOCUMENT"
                    'Else
                    '    tyype = "DOCUMENT"
                    'End If
                End If
                If tyype = "DOCUMENT" Then
                    histArr += "{""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """,""CreatedDate1"":""" & TransactionsDt.Rows(i)("CreatedDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody") & """, ""Type"": """ & tyype & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """, ""UserName"": """ & TransactionsDt.Rows(i)("UserName") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """,""FileName"":""" & IO.Path.GetFileName(TransactionsDt.Rows(i)("EmailBody").ToString & "") & """},"
                Else
                    histArr += "{""CreatedDate"":""" & TransactionsDt.Rows(i)("cDate") & """,""CreatedDate1"":""" & TransactionsDt.Rows(i)("CreatedDate") & """, ""Body"": """ & TransactionsDt.Rows(i)("EmailBody").ToString.Replace("""", "\""") & """, ""Type"": """ & tyype & """, ""UserID"": """ & TransactionsDt.Rows(i)("UserID") & """, ""UserName"": """ & TransactionsDt.Rows(i)("UserName") & """,""Caption"":""" & TransactionsDt.Rows(i)("Caption") & """},"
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
            Logger.catchFunc("", "WebchatCaseDetail", "GetCaseInfo", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function SendMessage(CaseID As String, receiver As String, SenderName As String, Body As String, subject As String, Sender As String, AgentID As String, GroupId As String, ChannelId As String, Status As String, Msg As String)

        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try

            Dim GroupName = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select groupname from Groups where groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@groupid", GroupId)
                    GroupName = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim CreatedDate As String = Format(Now, "dd-MM-yyyy hh:mm:ss tt")

            Dim trans_Direction As String = "OUT"
            If Msg = "WaitResponse" Then
                Body = "Hello!, " & Environment.NewLine & "Are you still there?"
            ElseIf Msg = "FinalThankyouMsg" Then
                Body = "Thank you for contacting. Hope to see you again soon. Bye..."
            End If
            Dim existing As Boolean = 0
            Dim emailRecId As Integer

            Dim dtt = DateTime.Now
            dtt = DateTime.ParseExact(dtt.ToString("yyyy-MM-dd HH:mm:ss"), "yyyy-MM-dd HH:mm:ss", Nothing)


            Dim query As String = "Insert into webChat_Transactions (EmailTo,IfExisting,CaseId, MessageType , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
EmailFrom,userid,groupid,channelid,GroupName,addedinchat)
output INSERTED.recID values (@emailto,@IfExisting,@caseId ,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName,0)"

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    com.Parameters.AddWithValue("@dateT", dtt)
                    com.Parameters.AddWithValue("@IfExisting", existing)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.Parameters.AddWithValue("@type", "Text")
                    com.Parameters.AddWithValue("@subject", subject)
                    com.Parameters.AddWithValue("@body", Body)
                    com.Parameters.AddWithValue("@direction", trans_Direction)
                    com.Parameters.AddWithValue("@emailto", receiver)
                    com.Parameters.AddWithValue("@from", Sender)
                    com.Parameters.AddWithValue("@fromName", SenderName)
                    com.Parameters.AddWithValue("@userid", AgentID)
                    com.Parameters.AddWithValue("@groupid", GroupId)
                    com.Parameters.AddWithValue("@channelid", ChannelId)
                    com.Parameters.AddWithValue("@GroupName", GroupName)
                    emailRecId = Convert.ToInt32(com.ExecuteScalar())
                End Using
                sqlCon.Close()
            End Using

            Dim stats = "", strQuery = ""
            If Status = "New" Then
                strQuery = "update [Case_Master] Set userworkingon = 0,NewMsgArrived = 0, status=@status, ReplySent = @ReplySent, ModifiedDate =@ModifiedDate ,openeddate=@ModifiedDate , escalationlevel=1 ,ownedby =@userid, currentuser=@userid where caseId = @caseId"
                stats = "Pending"
            Else
                strQuery = "update [Case_Master] Set userworkingon = 0,SmtpExceptionOccurred = 0,NewMsgArrived = 0,ReplySent = @ReplySent, ModifiedDate =@ModifiedDate ,ownedby =@userid where caseId = @caseId"
                stats = Status
            End If

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(strQuery, sqlCon)
                    com.Parameters.AddWithValue("@ReplySent", 1)
                    com.Parameters.AddWithValue("@ModifiedDate", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.Parameters.AddWithValue("@status", stats)
                    com.Parameters.AddWithValue("@userid", AgentID)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(context.Session("LoginName").ToString, "WebchatCaseDetail", "SendMessage", "Webchat msg saved in db for caseid: " & CaseID & " ,Msg: " & Body)
            Return "{""Status"": ""OK"",""cDate"":""" & CreatedDate & """,""lblStatus"":""" & stats & """,""Body"":""" & Body.Replace(vbCrLf, "\n").Replace(vbLf, "\n").Replace("\", "\\") & """}"

        Catch ex As Exception
            Logger.catchFunc(context.Session("UserID").ToString, "WebchatCaseDetail", "SendMessage", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function SendFile(CaseID As String, receiver As String, SenderName As String, hdnRecentInRecId As String, subject As String, Sender As String, AgentID As String, GroupId As String, ChannelId As String, Status As String, FileBytes As String, FileName As String)

        Dim context As HttpContext = HttpContext.Current
        Try
            Dim GroupName = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select groupname from Groups where groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@groupid", GroupId)
                    GroupName = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim bytes() As Byte = Convert.FromBase64String(FileBytes)
            Dim fileExt = IO.Path.GetExtension(FileName)
            Dim FinalFileName As String = Format(Now, "yyyyMMddHHmmssfff") & fileExt
            Dim mimeType = MimeMapping.GetMimeMapping(FinalFileName)
            If Not Directory.Exists(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Webchat\" & CaseID) Then
                Directory.CreateDirectory(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Webchat\" & CaseID)
            End If
            File.WriteAllBytes(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Webchat\" & CaseID & "\" & FinalFileName, bytes)

            Dim Body As String = ConfigurationManager.AppSettings("AttachmentsURL").ToString & "Webchat/" & CaseID & "/" & FinalFileName

            Dim CreatedDate As String = Format(Now, "dd-MM-yyyy hh:mm:ss tt")
            Dim trans_Direction As String = "OUT", tyype As String = "", tyyype As String = ""
            Dim existing As Boolean = 0
            Dim emailRecId As Integer


            If mimeType.Contains("image") Then
                tyype = "Attachment-IMG"
                tyyype = "image"
            ElseIf mimeType.ToLower().Contains("video") Then
                tyype = "Attachment-OTHER"
                tyyype = "video"
            ElseIf mimeType.Contains("document") Then
                tyype = "Attachment-OTHER"
                tyyype = "document"
            ElseIf mimeType.Contains("pdf") Then
                tyype = "Attachment-OTHER"
                tyyype = "document"
            ElseIf mimeType.Contains("xlsx") Then
                tyype = "Attachment-OTHER"
                tyyype = "document"
            End If


            'Dim FromIP = context.Request.UserHostAddress

            Dim query As String = "Insert into webChat_Transactions (EmailTo,IfExisting,CaseId, MessageType , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
EmailFrom,userid,groupid,channelid,GroupName,addedinchat)
output INSERTED.recID values (@emailto,@IfExisting,@caseId ,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName,0)"

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    com.Parameters.AddWithValue("@dateT", DateTime.Now)
                    com.Parameters.AddWithValue("@IfExisting", existing)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.Parameters.AddWithValue("@type", tyype)
                    com.Parameters.AddWithValue("@subject", subject)
                    com.Parameters.AddWithValue("@body", Body)
                    com.Parameters.AddWithValue("@direction", trans_Direction)
                    com.Parameters.AddWithValue("@emailto", receiver)
                    com.Parameters.AddWithValue("@from", Sender)
                    com.Parameters.AddWithValue("@fromName", SenderName)
                    com.Parameters.AddWithValue("@userid", AgentID)
                    com.Parameters.AddWithValue("@groupid", GroupId)
                    com.Parameters.AddWithValue("@channelid", ChannelId)
                    com.Parameters.AddWithValue("@GroupName", GroupName)

                    emailRecId = Convert.ToInt32(com.ExecuteScalar())
                End Using
                sqlCon.Close()
            End Using

            Dim stats = "", strQuery = ""
            If Status = "New" Then
                strQuery = "update [Case_Master] Set userworkingon = 0,NewMsgArrived = 0, status=@status, ReplySent = @ReplySent, ModifiedDate =@ModifiedDate ,openeddate=@ModifiedDate , escalationlevel=1 ,ownedby =@userid, currentuser=@userid where caseId = @caseId"
                stats = "Pending"
            Else
                strQuery = "update [Case_Master] Set userworkingon = 0,SmtpExceptionOccurred = 0,NewMsgArrived = 0,ReplySent = @ReplySent, ModifiedDate =@ModifiedDate ,ownedby =@userid where caseId = @caseId"
                stats = Status
            End If

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(strQuery, sqlCon)
                    com.Parameters.AddWithValue("@ReplySent", 1)
                    com.Parameters.AddWithValue("@ModifiedDate", DateTime.Now)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.Parameters.AddWithValue("@status", stats)
                    com.Parameters.AddWithValue("@userid", AgentID)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(context.Session("LoginName").ToString, "WebChatCaseDetail", "SendMessage", "Webchat file URL saved In db For caseid: " & CaseID & " ,URL: " & Body)
            Return "{""Status"":""OK"",""FileURL"":""" & Body & """,""FileName"":""" & FinalFileName & """,""CreatedDate"":""" & CreatedDate & """,""lblStatus"":""" & stats & """, ""Type"": """ & tyyype & """}"


        Catch ex As Exception
            Logger.catchFunc(context.Session("UserID").ToString, "WebchatCaseDetail", "SendFile", ex)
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
End Class