Imports System.Data.SqlClient

Public Class WorkCodeSubCategory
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
                BindCategory()

                Dim WorkcodesTopLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("WorkcodesTopLi")
                Dim WorkcodesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("WorkcodesSubmenuUL")
                Dim WorkCodeSubCategoryLi As HtmlGenericControl = WorkcodesSubmenuUL.FindControl("WorkCodeSubCategoryLi")

                WorkcodesTopLi.Attributes.Add("class", "active open")
                WorkcodesSubmenuUL.Attributes.Add("class", "submenu active open")
                WorkCodeSubCategoryLi.Attributes.Add("class", "active")


            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WorkCodeSubCategory", "PageLoad", ex)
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


    Public Class Category
        Public Property CategoryId As Integer
        Public Property CategoryName As String
    End Class

    Private Sub BindCategory()
        Dim categories = GetCategory()
        ddlcategory.DataSource = categories
        ddlcategory.DataTextField = "CategoryName"
        ddlcategory.DataValueField = "CategoryId"
        ddlcategory.DataBind()

        ddlcategory.Items.Insert(0, New ListItem("--- Please Select Category ---", "0"))
    End Sub

    Private Function GetCategory() As List(Of Category)
        Dim category As New List(Of Category)()

        Dim dt = _clsDBAccess.getDatatable("SELECT CategoryId, CategoryName FROM Workcode_Category WHERE Status = 1")

        For Each row As DataRow In dt.Rows
            category.Add(New Category() With {
                .CategoryId = Convert.ToInt32(row("CategoryId")),
                .CategoryName = Convert.ToString(row("CategoryName"))
            })
        Next

        Return category
    End Function

    Protected Sub btnAddSubCategory_Click(sender As Object, e As EventArgs)
        Dim GroupId As String = String.Empty
        Dim MailboxId As Integer = Convert.ToInt32(ddlmailboxes.SelectedValue)
        Dim CategoryId As Integer = Convert.ToInt32(ddlcategory.SelectedValue)
        Dim SubCategoryName As String = txtWorkcodeSubCategory.Text.Trim()

        If String.IsNullOrWhiteSpace(SubCategoryName) OrElse MailboxId = 0 OrElse CategoryId = 0 Then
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

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("INSERT INTO Workcode_SubCategory (GroupId, SubCategoryName, Status, MailboxId, CategoryId, AddedOn, AddedBy) VALUES (@GroupId, @SubCategoryName, 1, @MailboxId, @CategoryId, @AddedOn, @AddedBy)", sqlCon)
                com.Parameters.AddWithValue("@GroupId", GroupId)
                com.Parameters.AddWithValue("@SubCategoryName", SubCategoryName)
                com.Parameters.AddWithValue("@MailboxId", MailboxId)
                com.Parameters.AddWithValue("@CategoryId", CategoryId)
                com.Parameters.AddWithValue("@AddedOn", DateTime.Now)
                com.Parameters.AddWithValue("@AddedBy", HttpContext.Current.Session("UserID")?.ToString())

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




    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("select sc.SubCategoryId,sc.SubCategoryName, EmailId,categoryname,g.groupname,sc.Status from Workcode_SubCategory sc inner join Workcode_category wc on sc.CategoryId = wc.CategoryId 
left join Mailboxes m on sc.MailboxId = m.mailboxId inner join groups g on sc.groupid = g.groupid order by SubCategoryName")

        If dt.Rows.Count > 0 Then
            Session("dtSubCategory") = dt
            gv.DataSource = dt
            gv.DataBind()
        End If

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub

    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtSubCategory")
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
        Dim SubCategoryId As Label = CType(gv.Rows(e.RowIndex).FindControl("SubCategoryId"), Label)
        Dim txtSubCategoryName As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtSubCategoryName"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE Workcode_SubCategory SET Status = @Active, SubCategoryName = @SubCategoryName, UpdatedOn = @dt, UpdatedBy = @userId WHERE subCategoryId = @subCategoryId", sqlCon)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                com.Parameters.AddWithValue("@subCategoryId", SubCategoryId.Text)
                com.Parameters.AddWithValue("@SubCategoryName", txtSubCategoryName.Text.Trim())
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










End Class