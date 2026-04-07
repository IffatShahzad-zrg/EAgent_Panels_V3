Imports System.IO
Imports System.Drawing
Imports System.Web.Hosting
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Net

Public Class ArchiveCaseDetail
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Public Shared _Common As New ClsCommon()

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                preEmailDiv.Attributes.Add("style", "display:block;height:680px; border:1px solid;")

                If Not Request.QueryString("id") Is Nothing Then

                    Dim decryptedCaseid As String

                    decryptedCaseid = _ClsEncryption.DecryptData(Request.QueryString("id"))

                    hdnCaseId.Value = decryptedCaseid
                End If

                Dim dtSetting As New DataTable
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
                    If row.Item("SettingName").tolower() = "relatedcasecount" Then
                        hdnRelatedCaseCount.Value = row.Item("SettingValue")


                    ElseIf row.Item("SettingName").tolower() = "autoexitfromemailcaseafter" Then
                        hdnAutoExitFromEmailCaseAfter.Value = row.Item("SettingValue")



                    ElseIf row.Item("SettingName").tolower() = "showthreadlimit" Then
                        hdnShowThreadLimit.Value = row.Item("SettingValue")

                    ElseIf row.Item("SettingName").tolower() = "showemailimagesfromurl" Then
                        hdnshowEmailImagesFromURL.Value = row.Item("SettingValue")

                    End If
                Next


                hdnUserID.Value = Session("UserID").ToString()



                CaseMasterData()
                BindDummyItem()
                EmailTransactionsDataFunc()
                BindDataHistoryRepeater(hdnRelatedCaseCount.Value)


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
                    If Not IsDBNull(dt.Rows(0)("CRN")) Then
                        lblCRN.ToolTip = dt.Rows(0)("CRN").ToString
                        If dt.Rows(0)("CRN").Length > 8 Then
                            lblCRN.Text = dt.Rows(0)("CRN").SubString(0, 8)
                            lblCRN.Text = lblCRN.Text + ".."
                        Else
                            If dt.Rows(0)("CRN").Length > 0 Then
                                lblCRN.Text = dt.Rows(0)("CRN").ToString
                            End If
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


                hdnCaseRedirect.Value = Session("homeIconPath")




                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Update Case_Master set UserWorkingOn = 1 , CurrentUser =  @Userid ,ModifiedDate = @ModifiedDate where caseId = @caseId", sqlCon)

                        com.Parameters.AddWithValue("@NewMsgArrived", 0)
                        com.Parameters.AddWithValue("@AssignedToOwner", 0)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.Parameters.AddWithValue("@ModifiedDate", DateTime.Now)
                        com.Parameters.AddWithValue("@Userid", Session("UserID").ToString)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "ArchiveCaseDetail", "Page_Load", ex)
        End Try

    End Sub
    Protected Sub CaseMasterData()
        Try
            Dim EMSChatFilesPath As String = ConfigurationManager.AppSettings("EMSChatFilesPath") & "\"
            Dim AttachmentsURL As String = ConfigurationManager.AppSettings("AttachmentsURL")
            Dim dt As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,FORMAT (SentDate, 'dd-MM-yyyy hh:mm tt') as sDate,* from Case_Master_Archive where caseid  = @caseId", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                    objDA.Fill(dt)
                End Using
                sqlCon.Close()
            End Using
            If dt.Rows.Count > 0 Then

                If dt.Rows(0)("ReferenceNumber").ToString() = "" Then
                    lblRefNo.Text = "-"
                Else
                    lblRefNo.Text = dt.Rows(0)("ReferenceNumber").ToString()
                End If

                lblCaseId.Text = dt.Rows(0)("CaseId").ToString()


                If dt.Rows(0)("Type").ToString() = "OUT" Then
                    hdnCaseType.Value = "OUT"
                    hdnMailboxID.Value = dt.Rows(0)("SenderAddress")
                    If dt.Rows(0)("ReceiverMailbox").Length > 10 Then
                        lblSenderEmailAddress.Text = dt.Rows(0)("ReceiverMailbox").SubString(0, 10)
                        lblSenderEmailAddress.Text = lblSenderEmailAddress.Text + ".."
                    Else
                        lblSenderEmailAddress.Text = dt.Rows(0)("ReceiverMailbox").ToString()
                    End If
                    lblSenderEmailAddress.ToolTip = dt.Rows(0)("ReceiverMailbox").ToString()


                    If dt.Rows(0)("ReceiverName").Length > 10 Then
                        lblSenderName.Text = dt.Rows(0)("ReceiverName").SubString(0, 10)
                        lblSenderName.Text = lblSenderName.Text + ".."
                    Else
                        lblSenderName.Text = dt.Rows(0)("ReceiverName").ToString()
                    End If
                    lblSenderName.ToolTip = dt.Rows(0)("ReceiverName").ToString()
                Else
                    hdnCaseType.Value = "IN"
                    hdnMailboxID.Value = dt.Rows(0)("ReceiverMailbox")
                    If dt.Rows(0)("SenderAddress").Length > 10 Then
                        lblSenderEmailAddress.Text = dt.Rows(0)("SenderAddress").SubString(0, 10)
                        lblSenderEmailAddress.Text = lblSenderEmailAddress.Text + ".."
                    Else
                        lblSenderEmailAddress.Text = dt.Rows(0)("SenderAddress").ToString()
                    End If
                    lblSenderEmailAddress.ToolTip = dt.Rows(0)("SenderAddress").ToString()

                    If dt.Rows(0)("SenderName").Length > 15 Then
                        lblSenderName.Text = dt.Rows(0)("SenderName").SubString(0, 15)
                        lblSenderName.Text = lblSenderName.Text + "..."
                    Else
                        lblSenderName.Text = dt.Rows(0)("SenderName").ToString()
                    End If
                    lblSenderName.ToolTip = dt.Rows(0)("SenderName").ToString()
                End If

                hdnOwndBy.Value = dt.Rows(0)("OwnedBy").ToString()
                lblStatus.Text = dt.Rows(0)("Status").ToString()
                lblCreatedDateHdn.Value = dt.Rows(0)("createddate").ToString
                lblDat.Text = "Sent On: " & dt.Rows(0)("sDate").ToString


                Dim _EmailSubject = dt.Rows(0)("Subject").ToString()
                _EmailSubject = ClsSecurity.CheckXSS(_EmailSubject, "Replace")
                lblEmailSubject.Text = _EmailSubject
            End If



        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "ArchiveCaseDetail", "CaseMasterData", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function EmailTransactionsData(ByVal caseid As String, ByVal userid As String, ByVal count As String, ByVal MailboxID As String, ByVal hdnshowEmailImagesFromURL As String) As String
        Dim context As HttpContext = HttpContext.Current
        Try
            Dim IsCheckPriority = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select CheckPriority from Mailboxes where EmailID = @MailboxID", sqlCon)
                    com.Parameters.AddWithValue("@MailboxID", MailboxID)
                    IsCheckPriority = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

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

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select top " + count + " RecId,AssignedPriority,Direction,IfExisting,IsForwarded,EmailBody,EmailTo,e.userid ,EmailFrom,EmailCC,EmailBCC,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate, u.UserName,CASE WHEN Direction = 'Outbound' THEN 'OUT' ELSE Direction  END as NewDirection from Email_Transactions_Archive e 
left join users u on e.userid = u.userid where CaseId = @caseId and testflag is null order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseId", caseid)
                    objDA.Fill(dt1)
                End Using
                sqlCon.Close()
            End Using

            If dt1.Rows.Count > 0 Then
                For Each row As DataRow In dt1.Rows
                    Dim transactionBody As String = row.Item("EmailBody").ToString()

                    Dim dtAtt As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select * from Attachments_Archive where RecId = @recId and isembeddedimage = 1", sqlCon)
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
                            transactionBody = ShowEmbeddedImageFunction(transactionBody, MatchResults.Value, hdnshowEmailImagesFromURL, dtAtt)
                        Catch ex As Exception
                            'Logger.catchFunc( Session("LoginName").ToString, "ArchiveCaseDetail", "EmailTransData", ex)
                        End Try
                        MatchResults = MatchResults.NextMatch()

                    End While

                    If Not count = "1" Then
                        Dim dtNotes As New DataTable
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("select e.*,FORMAT (notesaddedon, 'dd-MM-yyyy hh:mm:ss tt') as notesdate ,u.username as notesaddedbyname from Transactions_Notes_Archive e inner join users u on e.NotesAddedBy = u.userid where RecId = @recId order by notesaddedon desc", sqlCon)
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
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select count(AttachmentId) from Attachments_Archive where RecId = @recId", sqlCon) ' and isembeddedimage = 0", sqlCon)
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
                    If row.Item("NewDirection").ToString() = "IN" Then
                        If IsCheckPriority = True Then
                            dt2.Rows.Add(colAssPriority, row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection"), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                        Else
                            dt2.Rows.Add("", row.Item("RecId"), "From: " & row.Item("EmailFrom"), transactionBody, "Received On: " & row.Item("cDate"), row.Item("NewDirection"), "Cc: " & row.Item("EmailCC"), "Bcc: " & row.Item("EmailBCC"), "", False, ifAttCount, "To: " & row.Item("EmailTo"))
                        End If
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
            Logger.catchFunc(context.Session("LoginName").ToString, "ArchiveCaseDetail", "EmailTransactionsData", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function
    Private Sub BindDataHistoryRepeater(_RelatedCasesCount As String)
        Try
            Dim dtRelatedCases As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                sqlCon.Open()

                Using com As New SqlCommand("Select top " & _RelatedCasesCount & " FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,Subject,Channel,Status,createddate,caseid,[Type] from Case_Master_Archive 
where workcode is null and caseid in (select distinct(caseid) from Email_Transactions_Archive where 
 (EmailFrom =@senderAdd or EmailTo = @senderAdd)) order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@senderAdd", lblSenderEmailAddress.ToolTip)
                    objDA.Fill(dtRelatedCases)
                End Using
                sqlCon.Close()
            End Using

            Dim dt As New DataTable

            dt.Columns.Add("Subject", GetType(String))
            dt.Columns.Add("statusCheck", GetType(String))
            dt.Columns.Add("CreatedDate", GetType(String))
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

                dt.Rows.Add(row.Item("Subject"), row.Item("status"), row.Item("CreatedDate"), row.Item("cDate"), row.Item("CaseId"), TypeIcon)

            Next

            rptRelatedCases.DataSource = dt
            rptRelatedCases.DataBind()

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "ArchiveCaseDetail", "BindDataIntoRelatedCaseRepeater", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function btnSelectCaseClick(caseid As String, userid As String, ByVal hdnshowEmailImagesFromURL As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try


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

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select top 1 FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,RecId,EmailBody,EmailTo,EmailFromName,EmailFrom ,Direction,EmailCC,EmailBCC
 from Email_transactions_Archive where caseid = @caseid order by createddate desc", sqlCon)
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
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select * from Attachments_Archive where RecId = @recId and isembeddedimage = 1", sqlCon)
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
                            transactionBody = ShowEmbeddedImageFunction(transactionBody, MatchResults.Value, hdnshowEmailImagesFromURL, dtAtt)
                        Catch ex As Exception

                        End Try


                        MatchResults = MatchResults.NextMatch()

                    End While

                    dt2.Rows.Add("To: " & row.Item("EmailTo"), row.Item("EmailFromName"), row.Item("EmailFrom"), transactionBody, "Date: " & row.Item("cDate"), row.Item("Direction"), "CC: " & row.Item("EmailCC"), "BCC: " & row.Item("EmailBCC"))
                Next
                Dim dsNew = New DataSet()
                dsNew.Tables.Add(dt2)  ' Add to the destination dataset.
                Return "1," & dsNew.GetXml()
            End If
        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "ArchiveCaseDetail", "btnSelectCase_Click", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function


    <WebMethod(EnableSession:=True)>
    Public Shared Function btnAttachClick(recid As String, userid As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try

            Dim finalBase64 = "" ', ContentType As String = "", fileExtension As String = ""

                Dim dt1 As New DataTable
                Dim dt2 As New DataTable

                dt2.Columns.Add("AttachmentName", GetType(String))
                dt2.Columns.Add("AttachmentContent", GetType(String))


            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select [AttachmentId],[Attachment],[Direction],[ContentID],[ContentType],[Name],[IsEmbeddedImage] from Attachments_Archive where RecId = @recId", sqlCon) 'iff and isembeddedimage != 1" 'iff
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@recId", recid)
                    objDA.Fill(dt1)
                End Using
                sqlCon.Close()
            End Using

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

                                dt2.Rows.Add(AttachmentName, "javascript:call_func('" & AttachmentName & "','" & finalBase64 & "','Content');")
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
                        Logger.catchFunc(context.Session("LoginName").ToString, "ArchiveCaseDetail", "btnAttachCaseClick", ex)
                        Return "Exception: " & ex.Message
                    End Try
                Else
                    Return "0"
                End If


        Catch ex As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "ArchiveCaseDetail", "btnAttachCaseClick", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function
    Protected Sub EmailTransactionsDataFunc()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "TransDataFunc(1);", True)
    End Sub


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




    Protected Shared Function ShowEmbeddedImageFunction(transactionBody As String, MatchResultsValue As String, showEmailImagesFromURL As String, dtAtt As DataTable) As String
        Dim EMSChatFilesPath As String = ConfigurationManager.AppSettings("EMSChatFilesPath")
        Dim o = 0
        Dim startIndex As Integer = 0
        Dim endIndex As Integer = 0
        Dim endIndexToRemove As Integer = 0
        Dim finaBase64 = ""
        Dim imageExtension = ""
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
            'img mai url hai src mai

            If showEmailImagesFromURL = "1" AndAlso Not NewMatchResultValue.Contains(EMSChatFilesPath) Then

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
                                endIndex = xyz(1).Length '.IndexOf("""")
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
                                'If Direction = "URL" Then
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



    Protected Overrides Function LoadPageStateFromPersistenceMedium() As Object
        Return Session("_ViewState")

    End Function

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
    Protected Overrides Sub SavePageStateToPersistenceMedium(ByVal viewState As Object)

        Session("_ViewState") = viewState

    End Sub


End Class