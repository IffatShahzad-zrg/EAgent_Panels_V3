
Imports System.Data.SqlClient

Public Class WorkCodes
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
                BindSubCategory()

                Dim WorkcodesTopLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("WorkcodesTopLi")
                Dim WorkcodesSubmenuUL As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("WorkcodesSubmenuUL")
                Dim WorkCodesLi As HtmlGenericControl = WorkcodesSubmenuUL.FindControl("WorkCodesLi")

                WorkcodesTopLi.Attributes.Add("class", "active open")
                WorkcodesSubmenuUL.Attributes.Add("class", "submenu active open")
                WorkCodesLi.Attributes.Add("class", "active")
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WorkCodes", "PageLoad", ex)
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

    Public Class SubCategory
        Public Property SubCategoryId As Integer
        Public Property SubCategoryName As String
    End Class

    Private Sub BindSubCategory()
        Dim subcategory = GetSubCategory()
        ddlsubcategory.DataSource = subcategory
        ddlsubcategory.DataTextField = "SubCategoryName"
        ddlsubcategory.DataValueField = "SubCategoryId"
        ddlsubcategory.DataBind()
        ddlsubcategory.Items.Insert(0, New ListItem("--- Please Select Category ---", "0"))
    End Sub

    Private Function GetSubCategory() As List(Of SubCategory)
        Dim dt = _clsDBAccess.getDatatable("SELECT SubCategoryId, SubCategoryName FROM Workcode_SubCategory WHERE Status = 1")
        Dim subcategory As New List(Of SubCategory)()
        For Each row As DataRow In dt.Rows
            subcategory.Add(New SubCategory() With {
                .SubCategoryId = Convert.ToInt32(row("SubCategoryId")),
                .SubCategoryName = Convert.ToString(row("SubCategoryName"))
            })
        Next
        Return subcategory
    End Function


    Protected Sub btnAddWorkCode_Click(Sender As Object, e As EventArgs)
        Dim GroupId As String = String.Empty
        Dim MailboxId As Integer = Convert.ToInt32(ddlmailboxes.SelectedValue)
        Dim CategoryId As Integer = Convert.ToInt32(ddlcategory.SelectedValue)
        Dim SubCategory As Integer = Convert.ToInt32(ddlsubcategory.SelectedValue)
        Dim WorkCode As String = txtWorkcode.Text.Trim()
        Dim Description As String = txtDescription.Text.Trim()

        If String.IsNullOrWhiteSpace(WorkCode) OrElse
       String.IsNullOrWhiteSpace(Description) OrElse
       MailboxId = 0 OrElse
       CategoryId = 0 OrElse
       SubCategory = 0 Then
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
            Using com As New SqlCommand("INSERT INTO Workcodes (GroupId, WorkCode, Description, Status, MailboxId, CategoryId, SubCategoryId, AddedOn, AddedBy) VALUES (@GroupId, @WorkCode, @Description, 1, @MailboxId, @CategoryId, @SubCategoryId, @AddedOn, @AddedBy)", sqlCon)
                com.Parameters.AddWithValue("@GroupId", GroupId)
                com.Parameters.AddWithValue("@WorkCode", WorkCode)
                com.Parameters.AddWithValue("@Description", Description)
                com.Parameters.AddWithValue("@MailboxId", MailboxId)
                com.Parameters.AddWithValue("@CategoryId", CategoryId)
                com.Parameters.AddWithValue("@SubCategoryId", SubCategory)
                com.Parameters.AddWithValue("@AddedOn", DateTime.Now)
                com.Parameters.AddWithValue("@AddedBy", HttpContext.Current.Session("UserID")?.ToString())

                Try
                    com.ExecuteNonQuery()
                Catch ex As Exception
                End Try
            End Using
        End Using
        gv.EditIndex = -1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
        ShowData()
    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            If txtSearch.Text = "" Then
                gv.DataSource = Session("dtWorkCode")
                gv.DataBind()
            Else

                Dim dt = _clsDBAccess.getDatatable("select * from Workcodes W
                                                   LEFT JOIN Mailboxes M ON W.MailboxId = M.MailboxId
                                                   LEFT JOIN Groups G ON W.GroupId = G.GroupId
                                                   LEFT JOIN WorkCode_Category C ON W.CategoryId = C.CategoryId
                                                   LEFT JOIN WorkCode_SubCategory S ON W.SubCategoryId = S.SubCategoryId where W.WorkCode like '" & txtSearch.Text & "' order by W.WorkCode")

                Session("SearchResult") = dt
                gv.EditIndex = -1
                gv.DataSource = dt
                gv.DataBind()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WorkCodes", "btnSearch", ex)

        End Try
    End Sub


    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("SELECT * FROM Workcodes AS W
                                        INNER JOIN Workcode_Category AS WC ON W.CategoryId = WC.CategoryId
                                        INNER JOIN Mailboxes AS M ON W.MailboxId = M.MailboxId
                                        INNER JOIN Workcode_SubCategory AS WSC ON W.SubCategoryId = WSC.SubCategoryId
                                        INNER JOIN Groups AS G ON W.GroupId = G.GroupId")

        Session("dtChannels") = dt
        Session("SearchResult") = dt

        gv.DataSource = dt
        gv.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub


    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtWorkcode")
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
        gv.DataSource = Session("SearchResult")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

    End Sub

    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim WorkCode As Label = CType(gv.Rows(e.RowIndex).FindControl("WorkCode"), Label)
        Dim txtDescription As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtDescription"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE Workcodes SET Status = @Active, Description = @Description, UpdatedOn = @dt, UpdatedBy = @userId WHERE WorkCode = @WorkCode", sqlCon)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                com.Parameters.AddWithValue("@WorkCode", WorkCode.Text)
                com.Parameters.AddWithValue("@Description", txtDescription.Text.Trim())
                com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                com.ExecuteNonQuery()
            End Using
        End Using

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


End Class