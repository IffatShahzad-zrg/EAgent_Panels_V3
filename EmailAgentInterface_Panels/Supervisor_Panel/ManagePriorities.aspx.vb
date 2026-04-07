Imports System.Data.SqlClient
Imports System.Web.Services

Public Class ManagePriorities
    Inherits System.Web.UI.Page

    Shared _ClsSettings As New ClsSettings
    Shared _clsDBAccess As New ClsDbAccess
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim MailboxId As String = ""
            If Not Page.IsPostBack Then
                lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")
                Refreshtime.InnerText = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")
                If Request.QueryString("mailboxId") IsNot Nothing Then
                    MailboxId = Request.QueryString("mailboxId")
                    hdnMailboxId.Value = MailboxId
                End If
                Dim dt As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select EmailId,Channel from Mailboxes where MailboxId = @MailboxId ", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@MailboxId", MailboxId)
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    lblMailbox.InnerText = dt.Rows(0)("EmailId")
                    lblChannel.InnerText = dt.Rows(0)("Channel")
                End If
                dt = New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select * from PriorityText where MailboxId = @MailboxId order by KeyText,PriorityLevel ", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@MailboxId", MailboxId)
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    Session("dtManagePriorities") = dt
                    gvPriorityText.DataSource = dt
                    gvPriorityText.DataBind()
                End If

                Dim dtA As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select SendPriorityEmailsTo,IgnoreAddressesForPriority from Mailboxes where MailboxId = @MailboxId", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@MailboxId", MailboxId)
                        objDA.Fill(dtA)
                    End Using
                    sqlCon.Close()
                End Using
                If dtA.Rows.Count > 0 Then
                    txtSend.Text = dtA.Rows(0)("SendPriorityEmailsTo").ToString
                    txtIgnore.Text = dtA.Rows(0)("IgnoreAddressesForPriority").ToString
                End If

                Dim filterDiv As HtmlGenericControl = Me.Page.Master.FindControl("filterDiv")
                filterDiv.Attributes.Add("style", "display:none;")

                Dim AllCasesTopLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("AllCasesTopLi")
                'Dim AllCasesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("AllCasesSubmenuUL")
                Dim AllCasesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("SubmenuAll")
                'Dim MyCasesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("MyCasesSubmenuUL")
                Dim MyCasesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("SubmenuMy")
                Dim AllCasesSubmenuUL_ALL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("AllCasesSubmenuUL_ALL")
                'Dim DashboardSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("DashboardSubmenuUL")
                Dim DashboardSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("SubmenuDashboard")
                'Dim MailboxLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("MailboxLi")
                Dim MailboxLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("MailboxLi")
                'AllCasesSubmenuUL.Attributes.Add("class", "submenu")
                'MyCasesSubmenuUL.Attributes.Add("class", "submenu")
                'DashboardSubmenuUL.Attributes.Add("class", "submenu")
                'MailboxLi.Attributes.Add("class", "active")

                If AllCasesSubmenuUL IsNot Nothing Then AllCasesSubmenuUL.Attributes.Add("class", "submenu")
                If MyCasesSubmenuUL IsNot Nothing Then MyCasesSubmenuUL.Attributes.Add("class", "submenu")
                If DashboardSubmenuUL IsNot Nothing Then DashboardSubmenuUL.Attributes.Add("class", "submenu")
                If MailboxLi IsNot Nothing Then MailboxLi.Attributes.Add("class", "active")


            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "ManagePriorities", "Page_Load", ex)
        End Try
    End Sub

    Protected Sub gvPriorityText_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvPriorityText.PageIndex = e.NewPageIndex
        gvPriorityText.DataSource = Session("dtManagePriorities")
        gvPriorityText.DataBind()
        gvPriorityText.SelectedIndex = e.NewPageIndex
    End Sub



    Protected Sub gvPriorityText_Sorting(sender As Object, e As GridViewSortEventArgs)
        Dim dt As DataTable
        dt = CType(Session("dtManagePriorities"), DataTable)
        dt.DefaultView.Sort = e.SortExpression
        gvPriorityText.DataSource = Session("dtManagePriorities")
        gvPriorityText.DataBind()

    End Sub


    <WebMethod(EnableSession:=vbTrue)>
    Public Shared Function AddPriorityItem(ByVal KeyText As String, ByVal PriorityLevel As String, ByVal Active As String, ByVal Mailboxid As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try
            Dim EntriesCount As String = ""

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select count(prioritytextid) as EntriesCount from prioritytext where mailboxid = @mailboxid", sqlCon)
                        com.Parameters.AddWithValue("@mailboxid", HttpContext.Current.Session("GroupId").ToString)
                        EntriesCount = com.ExecuteScalar()
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            Dim KeyTextCountLimit = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select settingvalue from settings where settingname = @settingname", sqlCon)
                    com.Parameters.AddWithValue("@settingname", "KeyTextCountLimit")
                    KeyTextCountLimit = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using
            If EntriesCount > KeyTextCountLimit Then
                Return KeyTextCountLimit & " active entries already registered for selected mailbox"
            End If

            Dim a As String = ""
            Dim bool As Boolean = False

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("INSERT INTO [PriorityText] ([PriorityLevel],[KeyText],[Status],[MailboxId],[AddedOn],[AddedBy]) VALUES (@PriorityLevel,@KeyText,@Status,@mailboxid,@dt,@userId) ", sqlCon)

                    com.Parameters.AddWithValue("@PriorityLevel", PriorityLevel)
                    com.Parameters.AddWithValue("@KeyText", KeyText)
                    com.Parameters.AddWithValue("@mailboxid", Mailboxid)
                    com.Parameters.AddWithValue("@Status", Active)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If bool = False Then
                Logger.logActivity(context.Session("LoginName").ToString, "ManagePriorities", "AddPriorityItem", "Priority text Not added")
                Return "0"
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "ManagePriorities", "AddPriorityItem", "Priority text added successfully")
                Return "Priority text added successfully"
            End If



        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "ManagePriorities", "AddPriorityItem", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function IsAlreadyRegistered(ByVal KeyText As String) As String

        Dim rtn As String = ""

        Try

            Dim dt As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select LOWER(KeyText) as KeyText from [PriorityText] where groupid = @groupid  order by keytext", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@groupid", HttpContext.Current.Session("GroupId").ToString)
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                Dim foundIP = (From rows In dt.AsEnumerable
                               Where rows.Field(Of String)("KeyText") = KeyText.ToLower).Any

                If foundIP Then
                    Return "1"
                Else
                    Return "0"
                End If


        Catch ex As Exception

            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "ManagePriorities", "IsAlreadyRegistered", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function
    <System.Web.Services.WebMethod()>
    Public Shared Function SaveMailboxData(SendPriorityEmailsTo As String, IgnoreAddressesForPriority As String, MailboxId As Integer) As String

        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using cmd As New SqlCommand("
                UPDATE Mailboxes
                SET
                    SendPriorityEmailsTo = @SendPriorityEmailsTo,
                    IgnoreAddressesForPriority = @IgnoreAddressesForPriority,
                    UpdatedOn = GETDATE()
                WHERE MailboxId = @MailboxId", sqlCon)

                    cmd.Parameters.AddWithValue("@SendPriorityEmailsTo", SendPriorityEmailsTo)
                    cmd.Parameters.AddWithValue("@IgnoreAddressesForPriority", IgnoreAddressesForPriority)
                    cmd.Parameters.AddWithValue("@MailboxId", MailboxId)

                    sqlCon.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return "Priority settings updated successfully"

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

End Class