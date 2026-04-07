Imports System.IO
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Globalization

Public Class ArchiveWhatsAppCaseDetail
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Dim _Common As New ClsCommon
    Shared _ClsSettings As New ClsSettings
    Shared systemSettings As Dictionary(Of String, String)

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession

        _ClsSession.checkSessionSuperAdmin("2")

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Request.QueryString("id") Is Nothing Then

                Dim decryptedCaseid As String

                decryptedCaseid = _ClsEncryption.DecryptData(Request.QueryString("id"))

                hdnCaseId.Value = decryptedCaseid
            End If


            hdnUserID.Value = Session("UserID").ToString()


            If Not Page.IsPostBack Then
                systemSettings = _ClsSettings.LoadSystemSettings()

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select channelid from Channels where channel = 'whatsapp'", sqlCon)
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

                Next

                CaseMasterData()
                TransactionsData()


                Dim homeIconRedirect As HtmlAnchor = Me.Page.Master.FindControl("homeIconRedirect")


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
                    If Not IsDBNull(dt.Rows(0)("CRN")) Then
                        lblCRN.ToolTip = dt.Rows(0)("CRN").ToString
                        If dt.Rows(0)("CRN").Length > 8 Then
                            lblCRN.Text = dt.Rows(0)("CRN").SubString(0, 8)
                            lblCRN.Text = lblCRN.Text + ".."
                        Else
                            lblCRN.Text = dt.Rows(0)("CRN").ToString
                        End If
                    End If
                End If



                BindDataHistoryRepeater(_pageSize)
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "Page_Load", ex)
        End Try

    End Sub

    Protected Sub CaseMasterData()
        Try
            Dim dt As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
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
                    If dt.Rows(0)("ReferenceNumber").Length > 8 Then
                        lblRefNo.Text = dt.Rows(0)("ReferenceNumber").SubString(0, 8)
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
                If dt.Rows(0)("Type").ToString() = "OUT" Then

                    hdnCaseType.Value = "OUT"

                    If dt.Rows(0)("ReceiverMailbox").Length > 20 Then
                        lblSenderContact.Text = dt.Rows(0)("ReceiverMailbox").SubString(0, 20)
                        lblSenderContact.Text = lblSenderContact.Text + ".."
                    Else
                        lblSenderContact.Text = dt.Rows(0)("ReceiverMailbox").ToString()
                    End If

                    lblSenderContact.ToolTip = dt.Rows(0)("ReceiverMailbox").ToString()



                    If dt.Rows(0)("ReceiverName").Length > 20 Then
                        lblSenderName.Text = dt.Rows(0)("ReceiverName").SubString(0, 20)
                        lblSenderName.Text = lblSenderName.Text + "..."
                    Else
                        lblSenderName.Text = dt.Rows(0)("ReceiverName").ToString()
                    End If
                    lblSenderName.ToolTip = dt.Rows(0)("ReceiverName").ToString()

                Else
                    hdnCaseType.Value = "IN"

                    If dt.Rows(0)("SenderAddress").Length > 20 Then
                        lblSenderContact.Text = dt.Rows(0)("SenderAddress").SubString(0, 20)
                        lblSenderContact.Text = lblSenderContact.Text + "..."
                    Else
                        lblSenderContact.Text = dt.Rows(0)("SenderAddress").ToString()
                    End If
                    lblSenderContact.ToolTip = dt.Rows(0)("SenderAddress").ToString()

                    If dt.Rows(0)("SenderName").Length > 20 Then
                        lblSenderName.Text = dt.Rows(0)("SenderName").SubString(0, 20)
                        lblSenderName.Text = lblSenderName.Text + "..."
                    Else
                        lblSenderName.Text = dt.Rows(0)("SenderName").ToString()
                    End If
                    lblSenderName.ToolTip = dt.Rows(0)("SenderName").ToString()
                End If

                lblStatus.Text = dt.Rows(0)("Status").ToString()

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Update Case_Master Set UserWorkingOn = 1, CurrentUser = @Userid where caseId = @caseId", sqlCon)
                        com.Parameters.AddWithValue("@Userid", hdnUserID.Value)
                        com.Parameters.AddWithValue("@caseId", hdnCaseId.Value)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
                lblDat.Text = "Created On: " & dt.Rows(0)("cDate").ToString

                lblEmailSubject.Text = dt.Rows(0)("Subject").ToString()

                If Not dt.Rows(0)("OwnedBy").ToString() = "" Then
                    Dim dt1 As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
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
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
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
            Logger.catchFunc(Session("LoginName").ToString, "WhatsAppCaseDetail", "CaseMasterData", ex)
        End Try
    End Sub

    Protected Sub TransactionsData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "script", "TransDataFunc();", True)
    End Sub





    Private Sub BindDataHistoryRepeater(_pageSize As String)
        Try
            Dim dtRelatedCases As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
                sqlCon.Open()

                Using com As New SqlCommand("Select top " & GetSetting("relatedcasecount") & " FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm tt') as cDate,CaseId,Type,Subject,OwnedBy,
                    status as [statusCheck]              
                From Case_Master Where workcode is null and 
(SenderAddress =@senderAdd Or   ReceiverMailbox = @senderAdd)
And channel = 'Whatsapp' and caseid != @caseid order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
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

                Dim ob As String = ""
                If Not row.Item("OwnedBy").ToString() = "" Then
                    Dim dt1 As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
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





    <System.Web.Services.WebMethod()>
    Public Shared Function GetCaseInfo(CaseID As String)

        Dim context As HttpContext = HttpContext.Current
        Try
            Dim query = "select e.*,FORMAT (CreatedDate, 'dd-MM-yyyy hh:mm:ss tt') as cDate , u.UserName,CASE WHEN Direction = 'Outbound' THEN 'OUT' ELSE Direction  END as NewDirection 
    from whatsapp_Transactions_Archive e left join users u on e.userid = u.userid where CaseId = @caseId and testflag is null order by createddate"
            Dim TransactionsDt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedArchiveConnection)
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





    Public Function GetSetting(ByVal key As String) As String
        If systemSettings IsNot Nothing AndAlso systemSettings.ContainsKey(key) Then
            Return systemSettings(key)
        End If
        Return String.Empty
    End Function








End Class