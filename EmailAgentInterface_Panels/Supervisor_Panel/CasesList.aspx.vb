Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.Services

Public Class CasesList
    Inherits System.Web.UI.Page

    Dim _ClsEncryption As New ClsEncryption
    Shared _ClsDbAccess As New ClsDbAccess
    Shared _ClsCommon As New ClsCommon
    Shared _ClsSecurity As New ClsSecurity
    Shared _ClsSettings As New ClsSettings
    Shared systemSettings As Dictionary(Of String, String)
    Shared ModuleName As String = "CasesList"
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim FunctionName As String = "PageLoad"

        Try
            Dim b As HtmlButton = Me.Page.Master.FindControl("btnAdvanceSearch")
            AddHandler b.ServerClick, AddressOf Me.btnSearch_Click

            If Not Page.IsPostBack Then
                If Session("PlayLoginSuccess") IsNot Nothing AndAlso Session("PlayLoginSuccess") = True Then

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayLoginSound", "window.addEventListener('load', function(){ playAudio('loginSuccessAudio'); });", True)

                    Session("PlayLoginSuccess") = False
                End If
                Refreshtime.InnerText = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")

                SetSidebarActive()




                BindCasesRepeater(getCasesListDt())

            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, FunctionName, ex)
        End Try
    End Sub

#Region "rptCases Repeater Code"
    Private Function GetListQuery() As String
        Try
            Dim IsCheckPriority As String = ""
            Dim dtCheckPriority As New DataTable

            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT CheckPriority FROM Mailboxes WHERE groupid = @groupid AND CheckPriority = 1", sqlCon)
                    com.Parameters.AddWithValue("@groupid", Session("GroupId").ToString)
                    Dim objDA As New SqlDataAdapter(com)
                    objDA.Fill(dtCheckPriority)
                End Using
            End Using

            If dtCheckPriority.Rows.Count > 0 Then
                IsCheckPriority = dtCheckPriority.Rows(0)("CheckPriority").ToString()
            End If

            Dim ListsLimit = _ClsSettings.GetSettingValue("ListViewLimit")
            Dim whereClause As String = ""
            Dim orderClause As String = ""
            Dim listItems As String = Request.QueryString("Items")?.ToString()
            Dim showType As String = Request.QueryString("Show")?.ToString()
            Dim ReadOnlyWorkcode = ""

            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT Workcode FROM Workcodes WHERE Description = @desc AND GroupId = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@desc", "Read Only")
                    com.Parameters.AddWithValue("@groupid", Session("GroupID").ToString())
                    Dim result = com.ExecuteScalar()
                    If result IsNot Nothing Then
                        ReadOnlyWorkcode = result.ToString()
                    End If
                End Using
                sqlCon.Close()
            End Using

            If showType = "My" Then
                Select Case listItems
                    Case "All"
                        whereClause = $"AND c.status IN ('New', 'Pending', 'Replied') AND  (c.workcode is NULL OR c.workcode = {ReadOnlyWorkcode}) AND c.OwnedBy = @OwnedBy"
                    Case "Pending"
                        whereClause = $"AND c.status = 'Pending' AND (c.workcode is NULL OR c.workcode = {ReadOnlyWorkcode}) c.workcode IS NULL AND c.OwnedBy = @OwnedBy"
                    Case "Replied"
                        whereClause = $"AND c.status = 'Replied' AND (c.workcode is NULL OR c.workcode = {ReadOnlyWorkcode}) AND (c.isforwarded = 0 OR c.isforwarded IS NULL) AND c.OwnedBy = @OwnedBy"
                    Case "Forward"
                        whereClause = "AND c.status = 'Replied' AND c.workcode IS NULL AND c.isforwarded = 1 AND c.OwnedBy = @OwnedBy"
                    Case Else
                        whereClause = "AND c.status IN ('New', 'Pending', 'Replied') AND c.workcode IS NULL AND c.OwnedBy = @OwnedBy"
                End Select

                If IsCheckPriority = "True" Then
                    orderClause = "ORDER BY CASE WHEN c.AssignedPriority IS NULL THEN 9998 " &
                                 "WHEN c.AssignedPriority = 0 THEN 9998 ELSE c.AssignedPriority END," &
                                 "c.LastTransactionDate DESC"
                Else
                    orderClause = " ORDER BY c.LastTransactionDate DESC"
                End If

                Return $"SELECT TOP {ListsLimit} 
                CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
                CASE WHEN c.isforwarded = 1 AND c.status = 'Replied' THEN 'Forwarded' ELSE c.status END AS [statusCheck],
                CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                FROM Case_Master c 
                LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                WHERE c.groupid = @groupid {whereClause} {orderClause}"

            End If

            If showType = "All" Then
                Select Case listItems
                    Case "Junk"
                        whereClause = "c.workcode = (SELECT w.workcode FROM [Workcodes] w WHERE w.description = @desc AND w.groupid = @groupid)"
                    Case "Drafts"
                        whereClause = "AND c.status IN ('Started','Bot')"

                        If IsCheckPriority = "True" Then
                            orderClause = "ORDER BY CASE 
                                WHEN c.AssignedPriority IS NULL THEN 9998
                                WHEN c.AssignedPriority = 0 THEN 9998
                                ELSE c.AssignedPriority 
                                END,
                                COALESCE(c.LastTransactionDate, c.CreatedDate) DESC"
                        Else
                            orderClause = "ORDER BY COALESCE(c.LastTransactionDate, c.CreatedDate) DESC"
                        End If

                        Return $"SELECT TOP {ListsLimit} 
                            CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                            NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                            FORMAT(COALESCE(c.LastTransactionDate, c.CreatedDate), 'dd-MM-yyyy hh:mm tt') AS cDate, 
                            CASE WHEN c.isforwarded = 1 AND c.status = 'Replied' THEN 'Forwarded' ELSE c.status END AS [statusCheck],
                            CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                            CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                            CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                            FROM Case_Master c 
                            LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                            WHERE c.groupid = @groupid {whereClause} {orderClause}"

                    Case "New"
                        whereClause = "AND c.status = 'New'"
                    Case "Pending"
                        whereClause = $"AND c.status = 'Pending' AND (c.workcode is NULL OR c.workcode = {ReadOnlyWorkcode})"
                    Case "Replied"
                        whereClause = $"AND c.status = 'Replied' AND (c.workcode is NULL OR c.workcode = {ReadOnlyWorkcode}) AND (c.isforwarded = 0 OR c.isforwarded IS NULL)"
                    Case "Forward"
                        whereClause = "AND c.status = 'Replied' AND c.workcode IS NULL AND c.isforwarded = 1"
                    Case Else
                        whereClause = $"AND c.status IN ('New', 'Pending', 'Replied') AND (c.workcode is NULL OR c.workcode = {ReadOnlyWorkcode})"
                End Select
            End If

            ' Determine if we should sort by priority
            Dim shouldSortByPriority As Boolean = (showType = "All" OrElse showType = "New" OrElse showType = "Pending")

            If listItems = "Archive" Then
                If IsCheckPriority = "True" AndAlso shouldSortByPriority Then
                    Return $"SELECT TOP {ListsLimit} 
                    CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                    NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                    FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
                    CASE WHEN c.isforwarded = 1 AND c.status = 'Replied' THEN 'Forwarded' ELSE c.status END AS [statusCheck],
                    CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                    CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                    CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                    FROM Case_Master c 
                    LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                    {whereClause}
                    ORDER BY 
                        CASE WHEN c.AssignedPriority IS NULL THEN 9999 
                             WHEN c.AssignedPriority = 0 THEN 9998 
                             ELSE c.AssignedPriority END, 
                        c.LastTransactionDate DESC"
                Else
                    Return $"SELECT TOP {ListsLimit} 
                    CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                    NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                    FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
                    CASE WHEN c.isforwarded = 1 AND c.status = 'Replied' THEN 'Forwarded' ELSE c.status END AS [statusCheck],
                    CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                    CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                    CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                    FROM Case_Master c 
                    LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                    {whereClause}
                    ORDER BY c.LastTransactionDate DESC"
                End If
            ElseIf listItems = "Junk" Then
                If IsCheckPriority = "True" AndAlso shouldSortByPriority Then
                    Return $"SELECT TOP {ListsLimit} 
                    CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                    NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                    FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
                    'Junk' AS [statusCheck],
                    CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                    CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                    CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                    FROM Case_Master c 
                    LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                    WHERE c.groupid = @groupid 
                    AND EXISTS (
                        SELECT 1 FROM Workcodes w 
                        WHERE w.workcode = c.workcode 
                        AND w.description = 'Junk' 
                        AND w.groupid = @groupid
                    )
                    ORDER BY 
                    CASE WHEN c.AssignedPriority IS NULL THEN 9999 
                    WHEN c.AssignedPriority = 0 THEN 9998 
                    ELSE c.AssignedPriority END, 
                    c.LastTransactionDate DESC"
                End If

                Return $"SELECT TOP {ListsLimit} 
                CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
                'Junk' AS [statusCheck],
                CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                FROM Case_Master c 
                LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                WHERE c.groupid = @groupid 
                AND EXISTS (
                    SELECT 1 FROM Workcodes w 
                    WHERE w.workcode = c.workcode 
                    AND w.description = 'Junk' 
                    AND w.groupid = @groupid
                )
                ORDER BY c.LastTransactionDate DESC"

            Else
                If shouldSortByPriority AndAlso IsCheckPriority = "True" Then
                    orderClause = " ORDER BY CASE WHEN c.AssignedPriority IS NULL THEN 9998" &
                                 "WHEN c.AssignedPriority = 0 THEN 9998 ELSE c.AssignedPriority END, " &
                                 "c.LastTransactionDate DESC"
                Else
                    orderClause = " ORDER BY c.LastTransactionDate DESC"
                End If

                Return $"SELECT TOP {ListsLimit} 
                CaseId, AssignedPriority, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
                NewMsgArrived, SmtpExceptionOccurred, c.Groupid,
                FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
                CASE WHEN c.isforwarded = 1 AND c.status = 'Replied' THEN 'Forwarded' ELSE c.status END AS [statusCheck],
                CASE WHEN c.[Type] = 'IN' THEN c.SenderName ELSE c.ReceiverName END AS [CustomerName], 
                CASE WHEN c.[Type] = 'IN' THEN c.ReceiverMailbox ELSE c.SenderAddress END AS [Mailbox], 
                CASE WHEN [OwnedBy] = 'EMS Campaign Service' THEN [OwnedBy] ELSE cu.username END AS [CurrentUserName]
                FROM Case_Master c 
                LEFT JOIN [users] cu ON c.currentuser = cu.userid  
                WHERE c.groupid = @groupid {whereClause} {orderClause}"

            End If
            If IsCheckPriority = "False" Then
                gv.Columns(15).Visible = False
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "GetListQuery", ex)
            Return $"SELECT TOP {_ClsSettings.GetSettingValue("ListViewLimit")} 
            CaseId, Channel, c.Type, SenderName, Subject, ReferenceNumber, 
            FORMAT(c.LastTransactionDate, 'dd-MM-yyyy hh:mm tt') AS cDate, 
            c.status AS [statusCheck]
            FROM Case_Master c 
            WHERE c.groupid = @groupid 
            ORDER BY c.LastTransactionDate DESC"
        End Try
    End Function

    Private Function getCasesListDt() As DataTable
        Try
            Dim a = Session("URLCheck")
            Dim b = Request.QueryString("URLCheck")

            Dim conString As String = ""
            If Request.QueryString("Items") = "Archive" Then
                conString = _ClsDbAccess.DecryptedArchiveConnection
            Else
                conString = _ClsDbAccess.DecryptedConnection
            End If
            If Request.QueryString("URLCheck") IsNot Nothing Then
                If Session("dtSearchedCasesData") IsNot Nothing Then
                    Return Session("dtSearchedCasesData")
                Else


                    Dim query = GetListQuery()
                    Dim dt As New DataTable
                    Using sqlCon = New SqlConnection(conString)
                        sqlCon.Open()

                        Using com As New SqlCommand(query, sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@groupid", Session("GroupId").ToString)
                            com.Parameters.AddWithValue("@OwnedBy", Session("UserID").ToString)
                            If Request.QueryString("Items") = "Junk" Then
                                com.Parameters.AddWithValue("@desc", "Junk")
                            End If
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using

                    Return dt
                End If
            Else
                Dim query = GetListQuery()
                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(conString)
                    sqlCon.Open()

                    Using com As New SqlCommand(query, sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@groupid", Session("GroupId").ToString)
                        com.Parameters.AddWithValue("@OwnedBy", Session("UserID").ToString)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using
                Return dt
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "getCasesListDt", ex)
            Return Nothing
        End Try
    End Function
    Private Sub BindCasesRepeater(dt As DataTable)
        Dim FunctionName As String = "BindCasesRepeater"
        Try
            If dt Is Nothing Then
                gv.DataSource = Nothing
                gv.DataBind()
                Return
            End If

            Dim dtPrint = dt
            Console.WriteLine(dtPrint)
            If dt.Rows.Count > 0 Then
                TryCast(Me.Master, SuperMasterPage).callFromChildForGV(gv, dt)
                If Session("gvPageId") IsNot Nothing Then
                    gv.PageIndex = Convert.ToInt32(Session("gvPageId"))
                    gv.DataBind()
                Else
                    gv.DataBind()
                End If
            Else
                gv.DataSource = dt
                If Session("gvPageId") IsNot Nothing Then
                    gv.PageIndex = Convert.ToInt32(Session("gvPageId"))
                    gv.DataBind()
                Else
                    gv.DataBind()
                End If
            End If

            Dim IsCheckPriority As String = "False"
            Dim dtCheckPriority As New DataTable
            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT CheckPriority FROM Mailboxes WHERE groupid = @groupid AND CheckPriority = 1", sqlCon)
                    com.Parameters.AddWithValue("@groupid", Session("GroupId").ToString())
                    Dim objDA As New SqlDataAdapter(com)
                    objDA.Fill(dtCheckPriority)
                End Using
            End Using
            If dtCheckPriority.Rows.Count > 0 Then
                IsCheckPriority = dtCheckPriority.Rows(0)("CheckPriority").ToString()
            End If

            If IsCheckPriority = "False" Then
                gv.Columns(7).Visible = False
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, FunctionName, ex)
        End Try
    End Sub


    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        Try
            gv.PageIndex = e.NewPageIndex
            Session("gvPageId") = Nothing
            Session("gvPageId") = gv.PageIndex
            If Session("dtSearchedCasesData") Is Nothing Then
                gv.DataSource = Session("dtPageChangeCall")
            Else
                gv.DataSource = Session("dtSearchedCasesData")
            End If
            gv.DataBind()
            gv.SelectedIndex = e.NewPageIndex
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "gv_PageIndexChanging", ex)
        End Try
    End Sub


    Protected Sub btnsureOK_Click(sender As Object, e As EventArgs)
        Try

            Dim row = gv.SelectedRow
            Dim caseid = row.Cells(1).Text

            Dim isUserWorkingOn As Boolean = _ClsCommon.GetUserWorkingOnCase(caseid)

            If Not isUserWorkingOn = True Then
                movetoCaseDetailPage()
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenModal", "$('#userWorkingModal').modal('show');", True)
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnsureOpenCase", ex)
        End Try
    End Sub
#End Region





    Protected Sub btnUserWorkingModal_Click(sender As Object, e As EventArgs)
        movetoCaseDetailPage()
    End Sub
    Protected Sub gv_RowCreated(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes("onmouseover") = "this.style.cursor='pointer';this.style.textDecoration='underline';"
            e.Row.Attributes("onmouseout") = "this.style.textDecoration='none';"
            e.Row.ToolTip = "Click to select case"
            e.Row.Attributes("onclick") = Me.Page.ClientScript.GetPostBackClientHyperlink(Me.gv, "Select$" & e.Row.RowIndex)
        End If
    End Sub

    Protected Sub gv_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim row = gv.SelectedRow

            Dim status = row.Cells(10).Text
            Dim channel = row.Cells(2).Text
            Dim x = row.Cells(12).Text
            If channel.ToLower() = "webchat" And status = "Pending" And Not x = "&nbsp;" Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "cantopenWAModal();", True)
            Else
                If status = "New" Or status = "Pending" Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "$('#surelyOpenModal').modal('show');", True)
                Else
                    Dim caseid = row.Cells(1).Text

                    Dim isUserWorkingOn As Boolean = _ClsCommon.GetUserWorkingOnCase(caseid)

                    If Not isUserWorkingOn = True Then
                        movetoCaseDetailPage()
                    Else
                        'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "anotherUserWorkingModal();", True)
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "$('#userWorkingModal').modal('show')", True)
                        Return
                    End If
                End If
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "gvSelectedIndexChanged", ex)
        End Try

    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.Header Then

            e.Row.Cells(0).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(2).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(4).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(13).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(14).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(15).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(16).Style.Add(HtmlTextWriterStyle.Display, "none")
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim caseId As String = DataBinder.Eval(e.Row.DataItem, "CaseId").ToString()
            Dim groupId As String = DataBinder.Eval(e.Row.DataItem, "GroupId").ToString()

            e.Row.CssClass &= " context-menu-one"
            e.Row.Attributes("data-caseid") = caseId
            e.Row.Attributes("data-groupid") = groupId
            Dim lblChannelIcon As Label = TryCast(e.Row.FindControl("lblChannelIcon"), Label)
            Dim lblPriorityLevel As Label = TryCast(e.Row.FindControl("lblPriorityLevel"), Label)
            Dim lblTypeIcon As Label = TryCast(e.Row.FindControl("lblTypeIcon"), Label)
            If e.Row.Cells(10).Text.Equals("New") Then
                e.Row.CssClass = e.Row.CssClass & " highlight-newrow"
            End If

            If e.Row.Cells(2).Text.ToLower().Equals("email") Then
                lblChannelIcon.Text = "<img src=""../Images/email.png"" style=""width:15px;height:15px""/>"
            ElseIf e.Row.Cells(2).Text.ToLower().Equals("whatsapp") Then
                lblChannelIcon.Text = "<img src=""../Images/whatsapp.png"" style=""width:15px;height:15px""/>"
            ElseIf e.Row.Cells(2).Text.ToLower().Equals("webchat") Then
                lblChannelIcon.Text = "<img src=""../Images/webchat.png"" style=""width:15px;height:15px""/>"
            ElseIf e.Row.Cells(2).Text.ToLower().Equals("facebook") Then
                lblChannelIcon.Text = "<img src=""../Images/facebook.png"" style=""width:15px;height:15px""/>"
            End If



            If e.Row.Cells(4).Text.Equals("IN") Then
                lblTypeIcon.Text = "<span style=""color: green;""><i class=""fa fa-arrow-down""></i></span>"

            ElseIf e.Row.Cells(4).Text.Equals("OUT") Then
                lblTypeIcon.Text = "<span style=""color: orange;""><i class=""fa fa-arrow-up""></i></span>"

            End If
            Dim IconsName As String = HttpContext.Current.Server.MapPath("~/Images/" & e.Row.Cells(16).Text & ".png")
            If File.Exists(IconsName) = True Then
                lblPriorityLevel.Text = "<img src=""../Images/" & e.Row.Cells(16).Text & ".png"" style=""width:20px;height:20px;""/>"
            ElseIf e.Row.Cells(16).Text = "&nbsp;" Then
                lblPriorityLevel.Text = "<img src=""../Images/0.png"" style=""width:20px;height:20px;""/>"
            Else
                lblPriorityLevel.Text = "<span style=""font-weight:bolder;font-size:larger;"">" & e.Row.Cells(16).Text & "</span>"
            End If
            If e.Row.Cells(10).Text.Equals("New") Then
                lblChannelIcon.Text += "<span style=""height: 7px;width: 7px;background-color: red;border-radius:50%;display:inline-block;""></span>"
            ElseIf e.Row.Cells(10).Text.Equals("Pending") AndAlso e.Row.Cells(13).Text.Equals("True") Then
                lblChannelIcon.Text += "<span style=""height: 7px;width: 7px;background-color: green;border-radius:50%;display:inline-block;""></span>"
            End If

            e.Row.Attributes("onmouseover") = "this.style.cursor='pointer';this.style.textDecoration='underline';"
            e.Row.Attributes("onmouseout") = "this.style.textDecoration='none';"
            e.Row.ToolTip = "Click to select case"

            e.Row.Cells(0).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(2).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(4).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(13).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(14).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(15).Style.Add(HtmlTextWriterStyle.Display, "none")
            e.Row.Cells(16).Style.Add(HtmlTextWriterStyle.Display, "none")

            e.Row.Attributes("onclick") = ClientScript.GetPostBackClientHyperlink(Me.gv, "Select$" & e.Row.RowIndex)
        End If

    End Sub
    Sub movetoCaseDetailPage()
        Try
            Dim row = gv.SelectedRow
            Dim caseid = row.Cells(1).Text

            Dim encryptedCaseid As String

            encryptedCaseid = _ClsEncryption.EncryptData(caseid)
            encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)

            Dim channel As String = _ClsCommon.GetCaseChannel(caseid)

            If channel.ToLower = "whatsapp" Then
                Logger.logActivity(Session("LoginName").ToString, ModuleName, "openCaseDetail", "Opening whatsapp case detail page for caseid: " & caseid)
                Response.Redirect("WhatsApp_Case_Detail.aspx?id=" & encryptedCaseid, False)
            ElseIf channel.ToLower = "facebook" Then
                Logger.logActivity(Session("LoginName").ToString, ModuleName, "openCaseDetail", "Opening facebook case detail page for caseid: " & caseid)
                Response.Redirect("Facebook_Case_Detail.aspx?id=" & encryptedCaseid, False)
            ElseIf channel.ToLower = "webchat" Then
                Logger.logActivity(Session("LoginName").ToString, ModuleName, "openCaseDetail", "Opening webchat case detail page for caseid: " & caseid)
                Response.Redirect("WebChat_Case_Detail.aspx?id=" & encryptedCaseid, False)

            Else
                Logger.logActivity(Session("LoginName").ToString, ModuleName, "openCaseDetail", "Opening case detail page for caseid: " & caseid)
                Response.Redirect("Case_Detail.aspx?id=" & encryptedCaseid, False)
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "movetoCaseDetail", ex)
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim dtSession = Session("dtSearchedCasesData")

            BindCasesRepeater(dtSession)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnSearch_Click", ex)
        End Try

    End Sub



    <WebMethod(EnableSession:=True)>
    Public Shared Function btnUnlockClick(selectedIds As String()) As String
        Dim context = HttpContext.Current
        Try
            If selectedIds Is Nothing OrElse selectedIds.Length = 0 Then
                Return "No IDs received"
            End If

            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()

                For Each selectedUserId As String In selectedIds
                    Using com As New SqlCommand("UPDATE case_master SET userworkingon = 0 WHERE currentuser = @userid AND userworkingon = 1", sqlCon)
                        com.Parameters.AddWithValue("@userid", selectedUserId)
                        com.ExecuteNonQuery()
                    End Using

                    Using com As New SqlCommand("UPDATE users SET islogin = 0 WHERE userid = @userid", sqlCon)
                        com.Parameters.AddWithValue("@userid", selectedUserId)
                        com.ExecuteNonQuery()
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnUnlock_Click", "UserId " & selectedUserId & " IsLogin bit set to 0")
                Next
            End Using

            Return "User(s) unlocked"
        Catch ex As Exception
            Logger.catchFunc("", ModuleName, "btnUnlock_Click", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function



    '<WebMethod(EnableSession:=True)>
    'Public Shared Function btnUnlockClick(selectedUserId) As String
    '    Dim context = HttpContext.Current

    '    Try
    '        Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("update case_master set userworkingon = 0 where currentuser = @userid and userworkingon = 1 ", sqlCon)
    '                    com.Parameters.AddWithValue("@userid", selectedUserId)
    '                    com.ExecuteNonQuery()
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using

    '        Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("Update users set islogin = @islogin where userid = @userid", sqlCon)
    '                    com.Parameters.AddWithValue("@islogin", 0)
    '                    com.Parameters.AddWithValue("@userid", selectedUserId)
    '                    com.ExecuteNonQuery()
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using

    '        Logger.logActivity(context.Session("LoginName").ToString, ModuleName, "btnUnlock_Click", "UserId's " & selectedUserId & " IsLogin bit set to 0")

    '        Return "User unlocked"
    '    Catch ex As Exception
    '        Logger.catchFunc("", ModuleName, "btnUnlock_Click", ex)
    '        Return "Exception: " & ex.Message
    '    End Try
    'End Function


    Private Sub SetSidebarActive()
        Try
            Session.Remove("homeIconPath")
            Dim master As MasterPage = Me.Page.Master
            Dim topUl As Control = master.FindControl("topUl")

            Dim TopliAll As HtmlGenericControl = topUl.FindControl("TopliAll")
            Dim TopLiMy As HtmlGenericControl = topUl.FindControl("TopLiMy")
            Dim SubmenuAll As HtmlGenericControl = topUl.FindControl("SubmenuAll")
            Dim SubmenuMy As HtmlGenericControl = topUl.FindControl("SubmenuMy")
            Dim SubmenuDashboard As HtmlGenericControl = topUl.FindControl("SubmenuDashboard")

            SubmenuDashboard.Attributes("class") = "submenu"

            Dim statusForFilter As HtmlInputControl = master.FindControl("statusForFilter")
            Dim ownerForFilter As HtmlInputControl = master.FindControl("ownerForFilter")

            Dim listItems As String = Request.QueryString("Items")
            Dim isMyView As Boolean = (Request.QueryString("Show") = "My")

            Dim currentURL As String = "CasesList.aspx?"

            If isMyView Then
                SubmenuAll.Attributes("class") = "submenu"
                SubmenuMy.Attributes("class") = "submenu active open"
                TopLiMy.Attributes("class") = "active open"
                ownerForFilter.Value = Session("UserID").ToString()
            Else
                SubmenuAll.Attributes("class") = "submenu active open"
                SubmenuMy.Attributes("class") = "submenu"
                TopliAll.Attributes("class") = "active open"
                ownerForFilter.Value = "*"
            End If

            Dim listItemMappings As New Dictionary(Of String, String) From {
            {"Pending", "Pending"},
            {"Replied", "Replied"},
            {"Forward", "Forward"},
            {"Archive", "Archive"},
            {"Junk", "Junk"},
            {"Drafts", "Drafts"},
            {"New", "New"},
            {"All", "ALL"}
        }

            Dim submenu As HtmlGenericControl = If(isMyView, SubmenuMy, SubmenuAll)
            Dim prefix As String = If(isMyView, "liMy_", "li_")
            Dim showValue As String = If(isMyView, "My", "All")

            If listItemMappings.ContainsKey(listItems) Then

                Dim activeLi As HtmlGenericControl = submenu.FindControl(prefix & listItemMappings(listItems))
                If activeLi IsNot Nothing Then activeLi.Attributes("class") = "active"
                currentURL &= $"Items={listItems}&Show={showValue}"

                statusForFilter.Value = If(listItems = "All", "*", listItems)

            Else
                Dim defaultLi As HtmlGenericControl = submenu.FindControl(prefix & "ALL")
                If defaultLi IsNot Nothing Then defaultLi.Attributes("class") = "active"
                currentURL &= $"Items=All&Show={showValue}"
                statusForFilter.Value = "*"

            End If

            Session("homeIconPath") = currentURL & "&URLCheck=1"

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "SetSidebarActive", ex)
        End Try

    End Sub

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function MarkNotJunk(caseid As String, groupid As String) As String
        Try
            Dim hdnRecentInRecId As String = ""
            Dim dtTran As New DataTable()

            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT Recid, direction FROM Email_Transactions WHERE caseid = @caseid ORDER BY createddate DESC", sqlCon)
                    com.Parameters.AddWithValue("@caseid", caseid)
                    Dim da As New SqlDataAdapter(com)
                    da.Fill(dtTran)
                End Using
                sqlCon.Close()
            End Using

            Dim preDirValue As String = ""
            Dim preReciIdValue As String = ""
            If dtTran.Rows.Count > 0 Then
                For i As Integer = 0 To dtTran.Rows.Count - 1
                    If i = 0 Then
                        preDirValue = dtTran.Rows(i)("direction").ToString()
                        preReciIdValue = dtTran.Rows(i)("Recid").ToString()
                        hdnRecentInRecId = preReciIdValue
                    Else
                        If preDirValue = "IN" AndAlso preDirValue = dtTran.Rows(i)("direction").ToString() Then
                            hdnRecentInRecId &= "," & dtTran.Rows(i)("Recid").ToString()
                        Else
                            Exit For
                        End If
                    End If
                Next
            End If

            Dim notjunkWC As String = ""
            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT Workcode FROM Workcodes WHERE description = @desc AND groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@desc", "Not Junk")
                    com.Parameters.AddWithValue("@groupid", groupid)
                    notjunkWC = Convert.ToString(com.ExecuteScalar())
                End Using
                sqlCon.Close()
            End Using

            Dim bool As Boolean = False
            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE Case_Master SET Ownedby = NULL, CurrentUser= NULL, [Status]= 'Pending', Workcode = NULL, NewMsgArrived=1, OpenedDate= NULL, ModifiedDate = NULL, RepliedDate= NULL WHERE CaseId = @caseid", sqlCon)
                    com.Parameters.AddWithValue("@caseid", caseid)
                    bool = (com.ExecuteNonQuery() > 0)
                End Using
                sqlCon.Close()
            End Using

            Dim IsRemoveJunkEntry As String = ""
            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT SettingValue FROM Settings WHERE SettingName = 'RemoveJunkEntry'", sqlCon)
                    IsRemoveJunkEntry = Convert.ToString(com.ExecuteScalar())
                End Using
                sqlCon.Close()
            End Using

            For Each rec As String In hdnRecentInRecId.Split(","c)
                Dim query As String = If(IsRemoveJunkEntry.ToLower() = "true",
                                     "UPDATE Cases_Workcodes SET caseid=@caseid, addedon=@dt, workcode=@wcode, userid=@userid WHERE recid=@recid",
                                     "INSERT INTO Cases_Workcodes (caseid, addedon, workcode, userid, recid) VALUES (@caseid,@dt,@wcode,@userid,@recid)")
                Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand(query, sqlCon)
                        com.Parameters.AddWithValue("@caseid", caseid)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@wcode", notjunkWC)
                        com.Parameters.AddWithValue("@userid", HttpContext.Current.Session("UserID").ToString())
                        com.Parameters.AddWithValue("@recid", rec)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using
            Next

            Dim GroupName As String = ""
            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("SELECT GroupName FROM Groups WHERE GroupId = (SELECT groupid FROM Case_Master WHERE CaseId = @caseid)", sqlCon)
                    com.Parameters.AddWithValue("@caseid", caseid)
                    GroupName = Convert.ToString(com.ExecuteScalar())
                End Using
                sqlCon.Close()
            End Using

            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("INSERT INTO CasesJunkUnjunk (caseid, activity, addedon, addedby, groupname) VALUES (@caseid,@activity,@dt,@addedby,@groupname)", sqlCon)
                    com.Parameters.AddWithValue("@caseid", caseid)
                    com.Parameters.AddWithValue("@activity", "UnJunk")
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@addedby", HttpContext.Current.Session("UserID").ToString() & "-" & HttpContext.Current.Session("UserName").ToString())
                    com.Parameters.AddWithValue("@groupname", GroupName)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Using sqlCon As New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE Email_Transactions SET userid = NULL WHERE CaseId = @caseid", sqlCon)
                    com.Parameters.AddWithValue("@caseid", caseid)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Logger.logActivity(HttpContext.Current.Session("LoginName").ToString(), "Case_detail", "MarkNotJunk", "CaseId: " & caseid & " marked as Not Junk")

            Return "CaseId: " & caseid & " marked as Not Junk"

        Catch ex As Exception
            Return "Exception: " & ex.Message
        End Try
    End Function




End Class

