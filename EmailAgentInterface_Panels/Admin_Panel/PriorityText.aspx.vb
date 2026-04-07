Imports System.Data.SqlClient

Public Class PriorityText
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Shared _ClsSettings As New ClsSettings
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then

                ShowData()
                BindMailboxes()

                Dim PriorityTextLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("PriorityTextLi")
                PriorityTextLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "PriorityText", "PageLoad", ex)
        End Try
    End Sub

    Public Class Mailbox
        Public Property MailboxId As Integer
        Public Property EmailId As String
    End Class

    Private Sub BindMailboxes()
        Dim mailboxes = GetMailboxes()
        ddlmailboxes.DataSource = mailboxes
        ddlmailboxes.DataTextField = "EmailId"
        ddlmailboxes.DataValueField = "MailboxId"
        ddlmailboxes.DataBind()

        ddlmailboxes.Items.Insert(0, New ListItem("--- Please Select Mailbox ---", "0"))
    End Sub

    Private Function GetMailboxes() As List(Of Mailbox)
        Dim mailboxes As New List(Of Mailbox)()


        Dim dt = _clsDBAccess.getDatatable("SELECT MailboxId, EmailId FROM Mailboxes where Status = 1")

        For Each row As DataRow In dt.Rows
            mailboxes.Add(New Mailbox() With {
                .MailboxId = Convert.ToInt32(row("MailboxId")),
                .EmailId = Convert.ToString(row("EmailId"))
        })
        Next

        Return mailboxes
    End Function


    Protected Sub btnAddKey_Click(sender As Object, e As EventArgs)
        Dim GroupId As String = String.Empty
        Dim MailboxId As Integer = Convert.ToInt32(ddlmailboxes.SelectedValue)
        Dim IsActive As Boolean = chkActive.Checked

        If String.IsNullOrWhiteSpace(txtKey.Text) OrElse MailboxId = 0 OrElse ddlPriority.SelectedValue = "0" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill in all required fields.');", True)
            Return
        End If

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("SELECT GroupId FROM Mailboxes WHERE MailboxId = @MailboxId", sqlCon)
                com.Parameters.AddWithValue("@MailboxId", MailboxId)
                GroupId = Convert.ToString(com.ExecuteScalar())
            End Using
        End Using

        If String.IsNullOrEmpty(GroupId) Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Invalid Mailbox selection. Please try again.');", True)
            Return
        End If

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("INSERT INTO [PriorityText] (PriorityLevel, KeyText, Status, MailboxId, DepartmentId, GroupId, AddedOn, AddedBy) VALUES (@PriorityLevel, @KeyText, @Active, @MailboxId, 1, @GroupId, @dt, @userId)", sqlCon)

                com.Parameters.AddWithValue("@KeyText", txtKey.Text.Trim())
                com.Parameters.AddWithValue("@PriorityLevel", ddlPriority.SelectedValue)
                com.Parameters.AddWithValue("@Active", IsActive)
                com.Parameters.AddWithValue("@MailboxId", MailboxId)
                com.Parameters.AddWithValue("@GroupId", GroupId)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString)

                Try
                    com.ExecuteNonQuery()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
                    ShowData()
                Catch ex As Exception
                End Try
            End Using
        End Using
    End Sub


    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("SELECT * FROM PriorityText AS PT
                                    INNER JOIN Mailboxes AS M ON PT.MailboxId = M.MailboxId
                                    INNER JOIN Groups AS G ON PT.GroupId = G.GroupId")

        Session("dtIR") = dt
        Session("SearchResultIR") = dt

        gv.DataSource = dt
        gv.DataBind()


        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub


    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("SearchResultIR")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        'If e.Row.RowType = DataControlRowType.Header OrElse e.Row.RowType = DataControlRowType.DataRow Then
        '    e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        'End If
    End Sub

    Protected Sub gv_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gv.EditIndex = e.NewEditIndex
        gv.DataSource = Session("SearchResultIR")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

    End Sub
    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim ddlPriority As DropDownList = gv.Rows(e.RowIndex).FindControl("ddl_Priority")
        Dim txtKeyText As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtKeyText"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)
        Dim lblPriorityTextId As Label = CType(gv.Rows(e.RowIndex).FindControl("lblPriorityTextId"), Label)

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE PriorityText SET KeyText = @KeyText, PriorityLevel = @PriorityLevel, Status = @Active, UpdatedOn = @dt, UpdatedBy = @userId WHERE PriorityTextId = @PriorityTextId", sqlCon)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                com.Parameters.AddWithValue("@KeyText", txtKeyText.Text)
                com.Parameters.AddWithValue("@PriorityLevel", ddlPriority.SelectedValue)
                com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                com.Parameters.AddWithValue("@PriorityTextId", lblPriorityTextId.Text)
                com.ExecuteNonQuery()
            End Using
        End Using

        gv.EditIndex = -1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)

        ShowData()
    End Sub



    Protected Sub gv_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gv.EditIndex = -1
        gv.DataSource = Session("SearchResultIR")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable
            Dim query As String

            If txtSearch.Text = "*" OrElse String.IsNullOrWhiteSpace(txtSearch.Text) Then
                query = "SELECT * FROM PriorityText AS PT
                     INNER JOIN Mailboxes AS M ON PT.MailboxId = M.MailboxId
                     INNER JOIN Groups AS G ON PT.GroupId = G.GroupId"
            Else
                query = "SELECT * FROM PriorityText AS PT
                     INNER JOIN Mailboxes AS M ON PT.MailboxId = M.MailboxId
                     INNER JOIN Groups AS G ON PT.GroupId = G.GroupId
                     WHERE PT.PriorityLevel LIKE @Search OR PT.KeyText LIKE @Search"
            End If

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using com As New SqlCommand(query, sqlCon)
                    If txtSearch.Text <> "*" AndAlso Not String.IsNullOrWhiteSpace(txtSearch.Text) Then
                        com.Parameters.AddWithValue("@Search", "%" & txtSearch.Text & "%")
                    End If

                    Dim da As New SqlDataAdapter(com)
                    dt = New DataTable()
                    da.Fill(dt)
                End Using
            End Using

            Session("SearchResultIR") = dt
            gv.EditIndex = -1
            gv.DataSource = dt
            gv.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "PriorityText", "btnSearch", ex)
        End Try
    End Sub


End Class