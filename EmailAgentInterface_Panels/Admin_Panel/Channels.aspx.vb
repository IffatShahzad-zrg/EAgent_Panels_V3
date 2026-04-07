Imports System.Data.SqlClient
Public Class Channels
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


                Dim ChannelLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("ChannelsLi")
                ChannelLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Channels", "PageLoad", ex)
        End Try
    End Sub

    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("select * from Channels order by Channel")

        Session("dtChannels") = dt
        Session("SearchResult") = dt

        gv.DataSource = dt
        gv.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub

    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtChannels")
        gv.DataBind()
        gv.SelectedIndex = e.NewPageIndex
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)
    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        End If
    End Sub

    Protected Sub gv_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gv.EditIndex = e.NewEditIndex
        gv.DataSource = Session("SearchResult")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)
    End Sub

    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim ChannelId As Label = gv.Rows(e.RowIndex).FindControl("ChannelId")
        Dim ddl_Priority As DropDownList = gv.Rows(e.RowIndex).FindControl("ddl_Priority")
        Dim chk_Active As CheckBox = gv.Rows(e.RowIndex).FindControl("chk_Active")

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("Update Channels set Status = @Active, Priority = @Priority, UpdatedOn = @dt, UpdatedBy = @userid where ChannelId = @ChannelId", sqlCon)
                com.Parameters.AddWithValue("@Priority", ddl_Priority.SelectedValue)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userid", Session("UserID").ToString)
                com.Parameters.AddWithValue("@ChannelId", ChannelId.Text)
                com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                com.ExecuteNonQuery()
            End Using
            sqlCon.Close()
        End Using

        'Dim dt As DataTable = _clsDBAccess.getDatatable("select * from Channels order by Channel")
        'Session("dtChannels") = dt

        'If String.IsNullOrEmpty(txtSearch.Text) OrElse txtSearch.Text = "*" Then
        '    Session("SearchResult") = dt
        'Else
        '    Session("SearchResult") = _clsDBAccess.getDatatable("select * from Channels where Channel like '" & txtSearch.Text & "' order by Channel")
        'End If

        'gv.DataSource = Session("SearchResult")
        'gv.DataBind()
        gv.EditIndex = -1
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)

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
                dt = _clsDBAccess.getDatatable("select * from Channels where Channel like '" & txtSearch.Text & "' order by Channel")
            End If

            Session("SearchResult") = dt
            gv.EditIndex = -1
            gv.DataSource = dt
            gv.DataBind()
            ScriptManager.RegisterStartupScript(
        Me,
        Me.GetType(),
        "playUpdateSound",
        "if (typeof playAudio === 'function') { playAudio('clickOk'); }",
        True
    )
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Channels", "btnSearch", ex)
        End Try
    End Sub


    Protected Sub btnAddChannel_Click(sender As Object, e As EventArgs)
        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("Insert into [Channels] (Channel,Priority ,Status, AddedOn, AddedBy) values ( @Channel,@Priority,1,@dt,@userId )", sqlCon)

                com.Parameters.AddWithValue("@Channel", txtChannel.Text)
                com.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString)
                com.ExecuteNonQuery()
            End Using
            sqlCon.Close()
        End Using
        ShowData()
        ScriptManager.RegisterStartupScript(
        Me,
        Me.GetType(),
        "playUpdateSound",
        "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }",
        True
    )
    End Sub
End Class