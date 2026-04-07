Imports System.Data.SqlClient

Public Class WorkCodeCategory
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

                ShowData()
                BindMailboxes()

                Dim WorkcodesTopLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("WorkcodesTopLi")
                Dim WorkcodesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("WorkcodesSubmenuUL")
                Dim WorkCodeCategoryLi As HtmlGenericControl = WorkcodesSubmenuUL.FindControl("WorkCodeCategoryLi")

                WorkcodesTopLi.Attributes.Add("class", "active open")
                WorkcodesSubmenuUL.Attributes.Add("class", "submenu active open")
                WorkCodeCategoryLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WorkCodeCategory", "PageLoad", ex)
        End Try
    End Sub


    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("select CategoryId,CategoryName,wc.status, EmailId,g.groupname from Workcode_Category wc left join
Mailboxes m on wc.MailboxId = m.mailboxId inner join groups g on wc.groupid = g.groupid order by CategoryName")

        If dt.Rows.Count > 0 Then
            Session("dtCategory") = dt
            gv.DataSource = dt
            gv.DataBind()
        End If

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub

    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtCategory")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)
    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header OrElse e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        End If
    End Sub

    Protected Sub gv_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gv.EditIndex = e.NewEditIndex
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)
    End Sub

    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim CategoryId As Label = CType(gv.Rows(e.RowIndex).FindControl("CategoryId"), Label)
        Dim txtCategoryName As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtCategoryName"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE Workcode_Category SET Status = @Active, CategoryName = @CategoryName, UpdatedOn = @dt, UpdatedBy = @userId WHERE CategoryId = @CategoryId", sqlCon)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                com.Parameters.AddWithValue("@CategoryId", CategoryId.Text)
                com.Parameters.AddWithValue("@CategoryName", txtCategoryName.Text.Trim())
                com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                com.ExecuteNonQuery()
            End Using
        End Using

        gv.EditIndex = -1
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)

    End Sub

    Protected Sub gv_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gv.EditIndex = -1
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)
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

    Protected Sub btnAddwcCategory_Click(sender As Object, e As EventArgs)
        Dim GroupId As String = String.Empty
        Dim MailboxId As Integer = Convert.ToInt32(ddlmailboxes.SelectedValue)
        Dim CategoryName As String = txtWorkcodeCategory.Text.Trim()

        If String.IsNullOrWhiteSpace(CategoryName) OrElse MailboxId = 0 Then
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
            Using com As New SqlCommand("INSERT INTO [Workcode_Category] (GroupId, CategoryName, Status, MailboxId, AddedOn, AddedBy, ShowInTree) VALUES (@GroupId, @CategoryName, 1, @MailboxId, @AddedOn, @AddedBy, 1)", sqlCon)
                com.Parameters.AddWithValue("@GroupId", GroupId)
                com.Parameters.AddWithValue("@CategoryName", CategoryName)
                com.Parameters.AddWithValue("@MailboxId", MailboxId)
                com.Parameters.AddWithValue("@AddedOn", DateTime.Now)
                com.Parameters.AddWithValue("@AddedBy", HttpContext.Current.Session("UserID").ToString())

                Try
                    com.ExecuteNonQuery()
                Catch ex As Exception
                End Try
            End Using
        End Using
        gv.EditIndex = -1
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)

    End Sub




End Class