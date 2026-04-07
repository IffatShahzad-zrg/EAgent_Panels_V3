Imports System.IO
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Globalization

Public Class Facebook_Case_Detail
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Dim _Cls_CSRF = New ClsSecurity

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

            Session("WaitScreen1stLoad") = Nothing

            If Not Request.QueryString("id") Is Nothing Then

                Dim decryptedCaseid As String

                decryptedCaseid = _ClsEncryption.DecryptData(Request.QueryString("id"))

                hdnCaseId.Value = decryptedCaseid
            End If

            hdnUserID.Value = Session("UserID").ToString()

            If Session("RoleTitle") = "Supervisor" Then
                hdnCaseRedirect.Value = Session("homeIconPath")

            ElseIf Session("RoleTitle") = "Agent" Then
                hdnCaseRedirect.Value = "../Agent_Panel/NotReady.aspx"
                callAliveTimerFunc()
            End If

            If Not Page.IsPostBack Then
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select channelid from Channels where channel = 'facebook'", sqlCon)
                        hdnChannelId.Value = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using

                Dim dtSetting As New DataTable
                Dim _pageSize As Integer = 0
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select * from Settings", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dtSetting)
                    End Using
                    sqlCon.Close()
                End Using

                For Each row As DataRow In dtSetting.Rows
                    If row.Item("SettingName").tolower() = "relatedcasepagesize" Then
                        _pageSize = row.Item("SettingValue")
                    End If
                    If row.Item("SettingName").tolower() = "fileuploadsize" Then
                        hdnfileUploadSizeMB.Value = row.Item("SettingValue")
                    End If
                    If row.Item("SettingName").tolower() = "autoexitfromfacebookcaseafter" Then
                        hdnAutoExitFromFacebookCaseAfter.Value = row.Item("SettingValue")
                    End If
                    If row.Item("SettingName").tolower() = "expandworkcodes" Then
                        hdnExpandWorkcodes.Value = row.Item("SettingValue")
                    End If
                    If row.Item("SettingName").tolower() = "waitforresponse" Then
                        hdnWaitForResponse.Value = row.Item("SettingValue")
                    End If
                    If row.Item("SettingName").tolower() = "finalresponsewait" Then
                        hdnFinalThankyouMsg.Value = row.Item("SettingValue")
                    End If
                Next

                txtRefNo.Attributes.Add("onkeydown", "return (event.keyCode!=13);")
                txtCRN.Attributes.Add("onkeydown", "return (event.keyCode!=13);")



                strlogtkn.Value = _Cls_CSRF.GenerateToken()
                CaseMasterData()
                FetchCasesWorkcodes()
                TransactionsData()

                If lblStatus.Text = "Pending" Then
                    btnMarkJunk.Style.Add("pointer-events", "visible")
                    btnMarkJunk.Style.Add("background-color", "#489348")
                Else
                    btnMarkJunk.Style.Add("pointer-events", "none")
                    btnMarkJunk.Style.Add("background", "grey")
                End If


                Dim homeIconRedirect As HtmlAnchor = Me.Page.Master.FindControl("homeIconRedirect")
                If lblStatus.Text = "Replied" Then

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
                    Using com As New SqlCommand("Select ContactNumber,CRN FROM Contacts where emailId = @emailId", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@emailId", lblSenderAddress.ToolTip)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                If dt.Rows.Count > 0 Then
                    If Not IsDBNull(dt.Rows(0)("CRN")) Then
                        lblCRN.ToolTip = dt.Rows(0)("CRN").ToString
                        If dt.Rows(0)("CRN").Length > 10 Then
                            lblCRN.Text = dt.Rows(0)("CRN").SubString(0, 10)
                            lblCRN.Text = lblCRN.Text + ".."
                        Else
                            lblCRN.Text = dt.Rows(0)("CRN").ToString
                        End If
                    End If
                    If Not IsDBNull(dt.Rows(0)("ContactNumber")) Then
                        lblPhone.ToolTip = dt.Rows(0)("ContactNumber").ToString
                        If dt.Rows(0)("ContactNumber").Length > 8 Then
                            lblPhone.Text = dt.Rows(0)("ContactNumber").SubString(0, 8)
                            lblPhone.Text = lblPhone.Text + ".."
                        Else
                            lblPhone.Text = dt.Rows(0)("ContactNumber").ToString
                        End If
                    End If
                End If

                Dim __MailboxGroupId
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select GroupId from Mailboxes where emailid = @emailid", sqlCon)
                        com.Parameters.AddWithValue("@emailid", txtFrom.Value)
                        __MailboxGroupId = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using

                hdnGroupID.Value = __MailboxGroupId
                BindddlQuickReplies(__MailboxGroupId)
                BindWorkcodesTree(__MailboxGroupId)
                BindDataHistoryRepeater(__MailboxGroupId, _pageSize)
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "FBCase_Detail", "Page_Load", ex)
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

                If Not dt.Rows(0)("ReferenceNumber").ToString() = "" Then
                    If dt.Rows(0)("ReferenceNumber").Length > 10 Then
                        lblRefNo.Text = dt.Rows(0)("ReferenceNumber").SubString(0, 10)
                        lblRefNo.Text = lblRefNo.Text + ".."
                    Else
                        lblRefNo.Text = dt.Rows(0)("ReferenceNumber").ToString
                    End If
                    lblRefNo.ToolTip = dt.Rows(0)("ReferenceNumber").ToString
                End If

                lblCaseId.Text = dt.Rows(0)("CaseId").ToString()

                If Not dt.Rows(0)("ChatId").ToString() = "" Then
                    If dt.Rows(0)("ChatId").Length > 10 Then
                        lblChatId.Text = dt.Rows(0)("ChatId").SubString(0, 10)
                        lblChatId.Text = lblChatId.Text + "..."
                    Else
                        lblChatId.Text = dt.Rows(0)("ChatId").ToString
                    End If
                    lblChatId.ToolTip = dt.Rows(0)("ChatId").ToString
                End If

                hdnCaseType.Value = "IN"

                'If dt.Rows(0)("SenderAddress").Length > 20 Then
                '    lblSenderEmailAddress.Text = dt.Rows(0)("SenderAddress").SubString(0, 20)
                '    lblSenderEmailAddress.Text = lblSenderEmailAddress.Text + "..."
                'Else
                '    lblSenderEmailAddress.Text = dt.Rows(0)("SenderAddress").ToString()
                'End If
                'lblSenderEmailAddress.ToolTip = dt.Rows(0)("SenderAddress").ToString()

                txtTo.Value = dt.Rows(0)("SenderAddress").ToString()
                txtFrom.Value = dt.Rows(0)("ReceiverMailbox").ToString()
                txtFromName.Value = dt.Rows(0)("ReceiverName").ToString()
                If dt.Rows(0)("SenderName").Length > 20 Then
                    lblSenderAddress.Text = dt.Rows(0)("SenderName").SubString(0, 20)
                    lblSenderAddress.Text = lblSenderAddress.Text + "..."
                Else
                    lblSenderAddress.Text = dt.Rows(0)("SenderName").ToString()
                End If
                lblSenderAddress.ToolTip = dt.Rows(0)("SenderName").ToString()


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
                    If dt2.Rows(0)("Notes").Length > 25 Then
                        lblNote.Text = dt2.Rows(0)("Notes").SubString(0, 25)
                        lblNote.Text = lblNote.Text + "..."
                    Else
                        lblNote.Text = dt2.Rows(0)("Notes").ToString()
                    End If
                    lblNote.ToolTip = dt2.Rows(0)("Notes").ToString()
                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "facebook_Case_Detail", "CaseMasterData", ex)
        End Try
    End Sub

    Protected Sub TransactionsData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "TransDataFunc();", True)
    End Sub

    Protected Sub BindddlQuickReplies(ByVal __MailboxGroupId As String)
        Try
            Dim dtQuickReplies As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT * from QuickReplies where groupId = @groupId", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", __MailboxGroupId)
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
                ddlQuickReplies.Items.Insert(0, New ListItem("", ""))
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "facebook_Case_Detail", "BindDdlQuickReplies", ex)
        End Try
    End Sub

    Protected Sub ddlQuickReplies_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim currentTxtBody As String = txtBody.Text
        Dim newTxtBody As String = ddlQuickReplies.SelectedItem.Text

        txtBody.Text = newTxtBody & "   " & currentTxtBody

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "resizeTextBox();", True)
    End Sub

    Private Sub BindDataHistoryRepeater(__MailboxGroupId As String, _pageSize As String)
        Try
            Dim dtRelatedCases As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()





                Using com As New SqlCommand("select top " & _pageSize & " FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,CaseId,CreatedDate,Channel,Type,Subject,case
    when isforwarded = 1 and status = 'Replied' then 'Forwarded' else status end as [statusCheck],Ownedby
from Case_Master where workcode is null and ( SenderAddress =@senderAdd or ReceiverMailbox = @senderAdd) and groupid = @groupid and channel = 'Facebook' order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", __MailboxGroupId)
                    com.Parameters.AddWithValue("@senderAdd", lblSenderAddress.ToolTip)
                    objDA.Fill(dtRelatedCases)
                End Using
                sqlCon.Close()
            End Using

            Dim dt As New DataTable

            dt.Columns.Add("Subject", GetType(String))
            dt.Columns.Add("statusCheck", GetType(String))
            dt.Columns.Add("ownedby", GetType(String))
            dt.Columns.Add("CreatedDate", GetType(String))
            dt.Columns.Add("cDate", GetType(String))
            dt.Columns.Add("CaseId", GetType(Integer))
            dt.Columns.Add("TypeIcon", GetType(String))
            dt.Columns.Add("ChannelIcon", GetType(String))

            For Each row As DataRow In dtRelatedCases.Rows
                Dim TypeIcon As String = "", ChannelIcon As String = ""
                If row.Item("Type") = "IN" Then
                    TypeIcon = "<span style =""color: green;""><i Class=""fa fa-arrow-down""></i></span>"
                Else
                    TypeIcon = "<span style=""color: orange;""><i class=""fa fa-arrow-up""></i></span>"
                End If
                If row.Item("Channel").ToString.ToLower().Equals("email") Then
                    ChannelIcon = "<i class=""fa fa-envelope-o""></i>"
                ElseIf row.Item("Channel").ToString.ToLower().Equals("webchat") Then
                    ChannelIcon = "<i class=""fa fa-comment-o""></i>"
                ElseIf row.Item("Channel").ToString.ToLower().Equals("facebook") Then
                    ChannelIcon = "<span style =""font-size: x-large;""><img src=""../Images/facebook.png"" style=""width:12px;height:12px""/></span>"
                End If
                Dim ob As String = ""
                If Not row.Item("OwnedBy").ToString() = "" Then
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
                dt.Rows.Add(row.Item("Subject"), row.Item("statusCheck"), ob, row.Item("CreatedDate"), row.Item("cDate"), row.Item("CaseId"), TypeIcon, ChannelIcon)

            Next

            rptRelatedCases.DataSource = dt
            rptRelatedCases.DataBind()

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "facebook_Case_Detail", "BindDataIntoRelatedCaseRepeater", ex)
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
                    Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) values(@caseid,@wcode,@dt,@userid,'Facebook')", sqlCon)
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

                Logger.logActivity(Context.Session("LoginName").ToString, "facebookCaseDetail", "btnMarkReplied", "Notes inserted for caseid: " & hdnCaseId.Value)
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

                        com.Parameters.AddWithValue("@UserId", hdnUserID.Value)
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

            Logger.logActivity(Context.Session("LoginName").ToString, "facebookCaseDetail", "btnMarkReplied", "Caseid: " & hdnCaseId.Value & " marked as replied.")
            If bool = True Then

                If Session("RoleTitle") = "Agent" Then
                    Me.Page.Response.Redirect("../Agent_Panel/NotReady.aspx", False)
                Else
                    Response.Redirect(Session("homeIconPath"), False)
                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "facebook_Case_Detail", "btnMarkReplied_Click", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsaveCRNClick(ByVal OwnedByValue As String, ByVal StatusValue As String, ByVal CRNValue As String, ByVal SenderEmailAddressValue As String, ByVal caseid As String) As String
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
                        Logger.logActivity(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnsaveCRNClick", "CRN updated for contact: " & SenderEmailAddressValue)
                        Return "CRN updated sucessfully"
                    Else
                        Return "Update unsuccessful"
                    End If
                End If

            Else
                Logger.logActivity(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnsaveCRNClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnsaveCRNClick", EX)
            Return "Exception: " & EX.Message
        End Try
        Return Nothing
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
                            'com.Parameters.AddWithValue("@sendName", SenderNameValue)
                            bool = com.ExecuteNonQuery()
                        End Using
                    End Using

                    If bool = True Then
                        rtn = "1"
                    Else
                        rtn = "Update unsuccessful"
                    End If
                End If

                Logger.logActivity(context.Session("LoginName").ToString, "Facebook_Case_Detail", "btnsavePhoneClick", "Phone number updated for contact: " & SenderEmailAddressValue)

                Return rtn
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "Facebook_Case_Detail", "btnsavePhoneClick", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "Facebook_Case_Detail", "btnsavePhoneClick", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnsaveRefNoClick(StatusValue As String, RefNoValue As String, recid As String, ByVal lblCaseIdValue As String, currentuser As String) As String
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
                    Logger.logActivity(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnsaveRefNoClick", "Reference tag updated for caseid: " & lblCaseIdValue)
                    Return "1"
                Else
                    Return "Update unsuccessful"
                End If
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnsaveRefNoClick", "Not authorized")
                Return "Authentication Failed"
            End If

        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnsaveRefNoClick", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function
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
            Logger.catchFunc(Session("UserID").ToString, "FacebookCase_Detail", "BindWorkcodesTree", ex)
        Finally
            If hdnExpandWorkcodes.Value = "True" Then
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
                Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) values(@caseid,@wcode,@dt,@userid,'Facebook')", sqlCon)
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
                Using com As New SqlCommand("Update facebook_Transactions set userid =@userid where caseId = @caseId", sqlCon)
                    com.Parameters.AddWithValue("@userid", hdnUserID.Value)
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(Context.Session("LoginName").ToString, "facebook_Case_Detail", "btnMarkJunk", "Caseid: " & hdnCaseId.Value & " is marked as junk")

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
            Logger.catchFunc(Session("UserID").ToString, "facebook_Case_Detail", "btnMarkJunk", ex)
        End Try

    End Sub

    Protected Sub FetchCasesWorkcodes()
        Try
            Dim dtWorkodes As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select top 5  cw.*, wc.description As [WorkcodeDesc], wcc.categoryname as wcCategory from Cases_Workcodes cw
left join [Workcodes] wc On cw.workcode = wc.workcode left join Workcode_Category wcc on wc.CategoryId = wcc.CategoryId 
where caseid  = @caseId order by cw.addedon desc", sqlCon)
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
            Logger.catchFunc(Session("LoginName").ToString, "facebook_Case_Detail", "FetchCaserWorkcodes", ex)
        End Try
    End Sub

    <System.Web.Services.WebMethod()>
    Public Shared Function GetMessage(CaseID As String)
        Dim context As HttpContext = HttpContext.Current
        Try

            Dim query As String = "Select FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate,* from facebook_Transactions where CaseID = @CaseID and Direction= @Direction and (IsRead = @IsRead or isRead is null) order by createdDate"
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

            Dim histArr As String = ""

            For i = 0 To TransactionsDt.Rows.Count - 1
                query = "update Facebook_Transactions set IsRead = @IsRead where recid = @recid"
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
                Logger.logActivity(context.Session("LoginName").ToString, "facebookCaseDetail", "GetMessage", "New message received for caseid: " & CaseID & "  saved with recid: " & TransactionsDt.Rows(i)("Recid") & " of Type " & TransactionsDt.Rows(i)("Type") & " with Body " & TransactionsDt.Rows(i)("EmailBody") & "")
            Next



            If histArr = "" Then
                histArr = "[]"
            Else
                histArr = histArr.Remove(histArr.Length - 1)
                histArr = "[" & histArr & "]"
            End If

            Return histArr.Replace(vbLf, "\n")
        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "facebookCaseDetail", "GetMessage", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function GetCaseInfo(CaseID As String)

        Dim context As HttpContext = HttpContext.Current
        Try
            Dim query = "select e.*,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate , u.UserName,CASE WHEN Direction = 'Outbound' THEN 'OUT' ELSE Direction  END as NewDirection 
    from facebook_Transactions e left join users u on e.userid = u.userid where CaseId = @caseId and testflag is null order by createddate"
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
                query = "update Facebook_Transactions set IsRead = @IsRead where recid = @recid"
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
            Logger.catchFunc(context.Session("LoginName").ToString, "facebookCaseDetail", "GetCaseInfo", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function SendMessage(EmailTo As String, ChatID As String, CaseID As String, SenderName As String, Body As String, subject As String, fromn As String, AgentID As String, GroupId As String, ChannelId As String, Status As String, Msg As String)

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



                If Msg = "WaitResponse" Then
                    Body = "Hello!, " & Environment.NewLine & "Are you still there?"
                ElseIf Msg = "FinalThankyouMsg"
                    Body = "Thank you for contacting. Hope to see you again soon. Bye..."
                End If
                Dim query As String = "Insert into facebook_Transactions (Sent,EmailTo,ChatId,modifieddate,IfExisting,CaseId, Type , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
EmailFrom,userid,groupid,channelid,GroupName)
output INSERTED.recID values (0,@emailto,@chatid,@dateT,@IfExisting,@caseId ,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName)"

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
                        com.Parameters.AddWithValue("@direction", "OUT")
                        com.Parameters.AddWithValue("@emailto", EmailTo)
                        com.Parameters.AddWithValue("@from", fromn)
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
                    strQuery = "update [Case_Master] Set NewMsgArrived = 0, status=@status,lasttransactiondate = @dt, ReplySent = @ReplySent, ModifiedDate =@dt ,openeddate=@dt , escalationlevel=1 ,ownedby =@userid, currentuser=@userid where caseId = @caseId"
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

                Return "{""RecID"": " & emailRecId & ",""Status"": ""OK"",""cDate"":""" & dtt & """,""lblStatus"":""" & stats & """,""Body"":""" & Body.Replace(vbCrLf, "\n").Replace(vbLf, "\n").Replace("\", "\\") & """}"
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "facebook_Case_Detail", "btnUpdateClick", "Not authorized")
                Return "ERROR Not authorized."
            End If

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "facebookCaseDetail", "SendMessage", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function SendFile(CaseID As String, SenderName As String, subject As String, fromn As String, EmailTo As String, ChatID As String, FileBytes As String, FileName As String, AgentID As String, GroupId As String, ChannelId As String, Status As String)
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
            If Not Directory.Exists(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Facebook\" & CaseID) Then
                Directory.CreateDirectory(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Facebook\" & CaseID)
            End If
            File.WriteAllBytes(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Facebook\" & CaseID & "\" & FinalFileName, bytes)

            Dim Body As String = ConfigurationManager.AppSettings("AttachmentsURL").ToString & "Facebook/" & CaseID & "/" & FinalFileName

            Dim CreatedDate As String = Format(Now, "dd-MM-yyyy hh:mm:ss tt")
            Dim tyype As String = ""
            Dim existing As Boolean = 0
            Dim emailRecId As Integer


            If mimeType.Contains("image") Then
                tyype = "image"


            ElseIf mimeType.ToLower().Contains("document") Or mimeType.ToLower().Contains("text/plain") Or mimeType.ToLower().Contains("pdf") Then
                tyype = "document"

            End If
            Dim query As String = "Insert into facebook_Transactions (sent,EmailTo,IfExisting,CaseId,ChatId, Type , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
EmailFrom,userid, groupid, channelid, GroupName)
output INSERTED.recID values (0,@emailto,@IfExisting,@caseId,@chatId,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName)"

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    com.Parameters.AddWithValue("@emailto", EmailTo)
                    com.Parameters.AddWithValue("@dateT", DateTime.Now)
                    com.Parameters.AddWithValue("@IfExisting", existing)
                    com.Parameters.AddWithValue("@caseId", CaseID)
                    com.Parameters.AddWithValue("@chatId", ChatID)
                    com.Parameters.AddWithValue("@type", tyype)
                    com.Parameters.AddWithValue("@subject", subject)
                    com.Parameters.AddWithValue("@body", Body)
                    com.Parameters.AddWithValue("@direction", "OUT")
                    com.Parameters.AddWithValue("@from", fromn)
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
                strQuery = "update [Case_Master] Set NewMsgArrived = 0, status=@status,lasttransactiondate = @dt,ReplySent = @ReplySent, ModifiedDate =@dt ,openeddate=@dt , escalationlevel=1 ,ownedby =@userid, currentuser=@userid where caseId = @caseId"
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


            Return "{""RecID"":" & emailRecId & ",""Status"":""OK"",""FileURL"":""" & Body & """,""FileName"":""" & FinalFileName & """,""CreatedDate"":""" & CreatedDate & """,""lblStatus"":""" & stats & """, ""Type"": """ & tyype & """}"

        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "facebookCaseDetail", "SendFile", ex)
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
End Class