Imports System.Data.SqlClient

Public Class Escalation
    Inherits System.Web.UI.Page
    Shared _ClsSettings As New ClsSettings
    Shared _clsDBAccess As New ClsDbAccess
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then

                BindMailbox()
                ShowData()

                Dim ChannelLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("EscalationLi")
                ChannelLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Channels", "PageLoad", ex)
        End Try
    End Sub

    Public Class Mailbox
        Public Property EmailId As String
    End Class

    Private Sub BindMailbox()
        Dim mail = GetMailboxes()
        ddlmailbox.DataSource = mail
        ddlmailbox.DataTextField = "EmailId"
        ddlmailbox.DataValueField = "EmailId"
        ddlmailbox.DataBind()

        ddlmailbox.Items.Insert(0, New ListItem("--- Please Select Mailbox ---", "0"))
    End Sub

    Private Function GetMailboxes() As List(Of Mailbox)
        Dim mailbox As New List(Of Mailbox)()

        Dim dt = _clsDBAccess.getDatatable("Select EmailId from Mailboxes Where Channel = 'Email'")

        For Each row As DataRow In dt.Rows
            mailbox.Add(New Mailbox() With {
                .EmailId = row("EmailId").ToString()
            })
        Next

        Return mailbox
    End Function


    Protected Sub btnAddEscalation_Click(sender As Object, e As EventArgs)

        Dim mailbox As String = ddlmailbox.SelectedValue

        If String.IsNullOrWhiteSpace(mailbox) OrElse
           String.IsNullOrWhiteSpace(duration.Text) OrElse
           String.IsNullOrWhiteSpace(esLevel.Text) OrElse
           String.IsNullOrWhiteSpace(subject.Text) OrElse
           String.IsNullOrWhiteSpace(esTo.Text) OrElse
           String.IsNullOrWhiteSpace(ecCC.Text) Then

            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill in all required fields.');", True)
            Return
        End If

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("INSERT INTO [Escalation] (MailboxEmailId, Duration, EscalationLevel, Subject, EscalationTo, EscalationCC, AddedOn, AddedBy) VALUES (@MailboxEmailId, @Duration, @EscalationLevel, @Subject, @EscalationTo, @EscalationCC, @dt, @userId)", sqlCon)

                com.Parameters.AddWithValue("@MailboxEmailId", mailbox)
                com.Parameters.AddWithValue("@Duration", duration.Text.Trim())
                com.Parameters.AddWithValue("@EscalationLevel", esLevel.Text.Trim())
                com.Parameters.AddWithValue("@Subject", subject.Text.Trim())
                com.Parameters.AddWithValue("@EscalationTo", esTo.Text.Trim())
                com.Parameters.AddWithValue("@EscalationCC", ecCC.Text.Trim())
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


    'Protected Sub ShowData()
    '    Dim dt = _clsDBAccess.getDatatable("SELECT * FROM Escalation AS E INNER JOIN Mailboxes AS M ON E.MailboxEmailId = M.EmailId")

    '    If dt.Rows.Count > 0 Then
    '        Session("dtEscalation") = dt
    '        gv.DataSource = dt
    '        gv.DataBind()
    '    End If

    '    Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
    '    lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    'End Sub

    Protected Sub ShowData()
        Try
            Dim dt = _clsDBAccess.getDatatable("SELECT E.Id,E.MailboxEmailId,E.Duration,E.EscalationLevel,E.Subject,E.EscalationTo,E.EscalationCC,ISNULL(E.Status, 0) AS Status,M.EmailId AS MailboxName
            FROM Escalation AS E INNER JOIN Mailboxes AS M ON E.MailboxEmailId = M.EmailId")

            Session("dtChannels") = dt
            Session("SearchResult") = dt

            gv.DataSource = dt
            gv.DataBind()

            Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
            lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
        Catch ex As Exception
            Response.Write("<span style='color:red;'>ShowData Error: " & ex.Message & "</span>")
        End Try
    End Sub



    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtChannels")
        gv.DataBind()
        gv.SelectedIndex = e.NewPageIndex
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        'If e.Row.RowType = DataControlRowType.Header OrElse e.Row.RowType = DataControlRowType.DataRow Then
        '    e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        'End If
    End Sub

    Protected Sub gv_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gv.EditIndex = e.NewEditIndex
        gv.DataSource = Session("SearchResult")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

    End Sub


    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim txtduration As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtduration"), TextBox)
        Dim txteslevel As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txteslevel"), TextBox)
        Dim txtsubject As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtsubject"), TextBox)
        Dim txtesto As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtesto"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)
        Dim lblesId As Label = CType(gv.Rows(e.RowIndex).FindControl("lblesId"), Label)
        Dim txtescc As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtescc"), TextBox)

        If lblesId IsNot Nothing Then
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE Escalation SET Duration = @Duration, EscalationLevel = @EscalationLevel, Subject = @Subject, EscalationTo=@EscalationTo, EscalationCC = @EscalationCC, Status = @Active, UpdatedOn = @dt, UpdatedBy = @userId WHERE Id = @Id", sqlCon)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                    com.Parameters.AddWithValue("@Duration", txtduration.Text)
                    com.Parameters.AddWithValue("@EscalationLevel", txteslevel.Text)
                    com.Parameters.AddWithValue("@Subject", txtsubject.Text)
                    com.Parameters.AddWithValue("@EscalationTo", txtesto.Text)
                    com.Parameters.AddWithValue("@EscalationCC", txtescc.Text)
                    com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                    com.Parameters.AddWithValue("@Id", lblesId.Text)
                    com.ExecuteNonQuery()
                End Using
            End Using
        End If

        gv.EditIndex = -1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
        ShowData()
    End Sub

    Protected Sub gv_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gv.EditIndex = -1
        gv.DataSource = Session("SearchResult")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)
    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable

            If txtSearch.Text = "*" OrElse String.IsNullOrEmpty(txtSearch.Text) Then
                dt = Session("dtChannels")
            Else
                dt = _clsDBAccess.getDatatable("
                SELECT E.Id,
                       E.MailboxEmailId,
                       E.Duration,
                       E.EscalationLevel,
                       E.Subject,
                       E.EscalationTo,
                       E.EscalationCC,
                       ISNULL(E.Status, 0) AS Status,
                       M.EmailId AS MailboxName
                FROM Escalation AS E
                INNER JOIN Mailboxes AS M ON E.MailboxEmailId = M.EmailId
                WHERE E.EscalationLevel LIKE '%" & txtSearch.Text & "%'
                ORDER BY E.EscalationLevel")
            End If

            Session("SearchResult") = dt
            gv.EditIndex = -1
            gv.DataSource = dt
            gv.DataBind()

            Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
            lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Escalation", "btnSearch", ex)
        End Try
    End Sub


End Class