Imports System.Data.SqlClient
Public Class Settings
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

                Dim SettingsLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("SettingsLi")
                SettingsLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Settings", "PageLoad", ex)
        End Try
    End Sub

    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("select * from Settings order by SettingName")

        Session("dtSettings") = dt
        Session("SearchResult") = dt

        gv.DataSource = dt
        gv.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub

    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtSettings")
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
        Dim ID As Label = gv.Rows(e.RowIndex).FindControl("SettingId")
        Dim txt_Value As TextBox = gv.Rows(e.RowIndex).FindControl("txt_Value")
        Dim txt_Desc As TextBox = gv.Rows(e.RowIndex).FindControl("txt_Desc")
        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("Update Settings set SettingValue = @SettingValue,Description = @desc, UpdatedOn = @UpdatedOn, UpdatedBy = @UpdatedBy where SettingId = @SettingId", sqlCon)
                com.Parameters.AddWithValue("@SettingValue", txt_Value.Text)
                com.Parameters.AddWithValue("@desc", txt_Desc.Text)
                com.Parameters.AddWithValue("@UpdatedOn", DateTime.Now)
                com.Parameters.AddWithValue("@UpdatedBy", Context.Session("UserID").ToString)
                com.Parameters.AddWithValue("@SettingId", ID.Text)
                com.ExecuteNonQuery()
            End Using
            sqlCon.Close()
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

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable

            If txtSearch.Text = "*" OrElse String.IsNullOrEmpty(txtSearch.Text) Then
                dt = Session("dtSettings")
            Else
                dt = _clsDBAccess.getDatatable("select * from Settings where SettingName like '" & txtSearch.Text & "' order by SettingName")
            End If

            Session("SearchResult") = dt
            gv.EditIndex = -1
            gv.DataSource = dt
            gv.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Channels", "btnSearch", ex)
        End Try
    End Sub

    Protected Sub btnAddSetting_Click(sender As Object, e As EventArgs)
        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("Insert into [Settings] (SettingName, SettingValue,Description , AddedOn, AddedBy)
                                                            values ( @settingName,@settingValue,@desc,@dt,@userId )", sqlCon)

                com.Parameters.AddWithValue("@settingName", txtSettingName.Text)
                com.Parameters.AddWithValue("@settingValue", txtSettingValue.Text)
                com.Parameters.AddWithValue("@desc", txtSettingDesc.Text)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString)
                com.ExecuteNonQuery()
            End Using
            sqlCon.Close()
        End Using
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
        ShowData()
    End Sub

End Class