Imports System.Data.SqlClient

Public Class IntelligentRouting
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
                BindGroups()

                Dim IntelligentRoutingLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("IntelligentRoutingLi")
                IntelligentRoutingLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "IntelligentRouting", "PageLoad", ex)
        End Try
    End Sub

    Public Class Groups
        Public Property GroupId As Integer
        Public Property GroupName As String
    End Class

    Private Function GetGroups() As List(Of Groups)
        Dim groups As New List(Of Groups)()

        Dim dt = _clsDBAccess.getDatatable("SELECT GroupId, GroupName FROM Groups WHERE Status = 1")

        For Each row As DataRow In dt.Rows
            groups.Add(New Groups() With {
                .GroupId = Convert.ToInt32(row("GroupId")),
                .GroupName = Convert.ToString(row("GroupName"))
            })
        Next

        Return groups
    End Function

    Private Sub BindGroups()
        Dim categories = GetGroups()
        ddlgroup.DataSource = categories
        ddlgroup.DataTextField = "GroupName"
        ddlgroup.DataValueField = "GroupId"
        ddlgroup.DataBind()

        ddlgroup.Items.Insert(0, New ListItem("--- Please Select Category ---", "0"))
    End Sub

    Protected Sub btnAddIntelligentRouting_Click(sender As Object, e As EventArgs)
        Dim GroupId As Integer = Convert.ToInt32(ddlgroup.SelectedValue)
        Dim IsActive As Boolean = chkActive.Checked

        If String.IsNullOrWhiteSpace(txtRouting.Text) OrElse GroupId = 0 Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill in all required fields.');", True)
            Return
        End If


        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("INSERT INTO IntelligentRouting (RoutingText, Status, GroupId, AddedOn, AddedBy) VALUES (@RoutingText,@Active,@GroupId,@AddedOn, @AddedBy)", sqlCon)
                com.Parameters.AddWithValue("@GroupId", GroupId)
                com.Parameters.AddWithValue("@RoutingText", txtRouting.Text)
                com.Parameters.AddWithValue("@Active", IsActive)
                com.Parameters.AddWithValue("@AddedOn", DateTime.Now)
                com.Parameters.AddWithValue("@AddedBy", HttpContext.Current.Session("UserID")?.ToString())

                Try
                    com.ExecuteNonQuery()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
                    ShowData()
                Catch ex As Exception
                End Try
            End Using
        End Using
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable

            If String.IsNullOrEmpty(txtSearch.Text) Then
                dt = Session("dtIR")
            Else
                dt = _clsDBAccess.getDatatable("SELECT IR.*, G.GroupName 
                                            FROM IntelligentRouting AS IR
                                            INNER JOIN Groups AS G ON IR.GroupId = G.GroupId
                                            WHERE IR.RoutingText LIKE '" & txtSearch.Text & "'
                                            ORDER BY IR.RoutingText")
            End If

            Session("SearchResultIR") = dt
            gv.EditIndex = -1
            gv.DataSource = dt
            gv.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "IntelligentRouting", "btnSearch", ex)
        End Try
    End Sub

    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("SELECT IR.*, G.GroupName 
                                        FROM IntelligentRouting AS IR
                                        INNER JOIN Groups AS G ON IR.GroupId = G.GroupId
                                        ORDER BY IR.RoutingText")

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
        If e.Row.RowType = DataControlRowType.DataRow AndAlso (e.Row.RowState And DataControlRowState.Edit) > 0 Then
            Dim ddlGroup As DropDownList = CType(e.Row.FindControl("ddleditgroup"), DropDownList)

            ddlGroup.DataSource = GetGroups()
            ddlGroup.DataTextField = "GroupName"
            ddlGroup.DataValueField = "GroupId"
            ddlGroup.DataBind()

            Dim groupId As String = DataBinder.Eval(e.Row.DataItem, "GroupId").ToString()
            ddlGroup.SelectedValue = groupId
        End If
    End Sub

    Protected Sub gv_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gv.EditIndex = e.NewEditIndex
        gv.DataSource = Session("SearchResultIR")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

    End Sub


    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim ddleditgroup As DropDownList = CType(gv.Rows(e.RowIndex).FindControl("ddleditgroup"), DropDownList)
        Dim txtRoutingText As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtRoutingText"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)
        Dim lblRoutingTextId As Label = CType(gv.Rows(e.RowIndex).FindControl("lblRoutingTextId"), Label)

        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE IntelligentRouting SET RoutingText = @RoutingText, Status = @Active, GroupId = @GroupId, UpdatedOn = @dt, UpdatedBy = @userId WHERE RoutingTextId = @RoutingTextId", sqlCon)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                    com.Parameters.AddWithValue("@RoutingText", txtRoutingText.Text)
                    com.Parameters.AddWithValue("@GroupId", ddleditgroup.SelectedValue)
                    com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                    com.Parameters.AddWithValue("@RoutingTextId", lblRoutingTextId.Text)
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", $"alert('Error: {ex.Message}');", True)
        End Try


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





End Class