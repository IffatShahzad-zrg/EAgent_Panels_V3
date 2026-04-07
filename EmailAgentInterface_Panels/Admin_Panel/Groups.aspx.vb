Imports System.Data.SqlClient
Imports System.Web.Services

Public Class Groups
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
                Dim dt = _clsDBAccess.getDatatable("select * from Groups where status = 1")

                If dt.Rows.Count > 0 Then
                    ddlDefaultGroup.DataSource = dt
                    ddlDefaultGroup.DataTextField = "GroupName"
                    ddlDefaultGroup.DataValueField = "GroupId"
                    ddlDefaultGroup.DataBind()
                    ddlDefaultGroup.Items.Insert(0, New ListItem("--- Please Select Default Group ---", "0"))
                End If

                Dim GroupsLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("GroupsLi")
                GroupsLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Groups", "PageLoad", ex)
        End Try
    End Sub

    Protected Sub ShowData()
        Try
            Dim dt = _clsDBAccess.getDatatable("SELECT g.GroupId,g.GroupName,g.Description,g.Status,g1.GroupName as DefaultGroupname
FROM Groups g inner join groups g1 on g.DefaultGroupId = g1.GroupId ORDER BY g.GroupName")

            If dt.Rows.Count > 0 Then
                Session("dtGroups") = dt
                gv.DataSource = dt
                gv.DataBind()
            End If

            Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
            lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Groups", "ShowData", ex)
        End Try
    End Sub

    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtGroups")
        gv.DataBind()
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
        Dim GroupId As Label = CType(gv.Rows(e.RowIndex).FindControl("GroupId"), Label)
        Dim txt_Description As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txt_Description"), TextBox)
        Dim chk_Active As CheckBox = CType(gv.Rows(e.RowIndex).FindControl("chk_Active"), CheckBox)

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("UPDATE Groups SET Status = @Active, Description = @Description, UpdatedOn = @dt, UpdatedBy = @userid WHERE GroupId = @GroupId", sqlCon)
                com.Parameters.AddWithValue("@Description", txt_Description.Text)
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userid", Session("UserID").ToString())
                com.Parameters.AddWithValue("@GroupId", GroupId.Text)
                com.Parameters.AddWithValue("@Active", chk_Active.Checked)
                com.ExecuteNonQuery()
            End Using
            sqlCon.Close()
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

    'Protected Sub btnAddGroup_Click(sender As Object, e As EventArgs)
    '    Try
    '        If String.IsNullOrWhiteSpace(txtGroupName.Text) OrElse String.IsNullOrWhiteSpace(REVDescription.Text) OrElse ddlDefaultGroup.SelectedValue = "0" Then
    '            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill in all required fields.');", True)
    '            Return
    '        End If

    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Using com As New SqlCommand("INSERT INTO [Groups] (GroupName, Description, Status, DefaultGroupId, AddedOn, AddedBy) 
    '                                                    VALUES (@GroupName, @Description, 1, @DefaultGroupId, @dt, @userId)", sqlCon)

    '                com.Parameters.AddWithValue("@GroupName", txtGroupName.Text.Trim())
    '                com.Parameters.AddWithValue("@Description", REVDescription.Text.Trim())
    '                com.Parameters.AddWithValue("@DefaultGroupId", ddlDefaultGroup.SelectedValue)
    '                com.Parameters.AddWithValue("@dt", DateTime.Now)
    '                com.Parameters.AddWithValue("@userId", Session("UserID").ToString())

    '                Try
    '                    com.ExecuteNonQuery()
    '                Catch ex As Exception
    '                End Try
    '            End Using
    '            sqlCon.Close()
    '        End Using
    '        ShowData()
    '    Catch ex As Exception
    '        Logger.catchFunc(Session("LoginName").ToString, "Groups", "AddGroup", ex)
    '    End Try
    'End Sub

    <WebMethod()>
    Public Shared Function CheckExistGroup(groupName As String) As Boolean
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            con.Open()
            Using cmd As New SqlCommand("Select Count(*) from Groups where GroupName = @groupname", con)
                cmd.Parameters.AddWithValue("@groupname", groupName)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    <WebMethod(EnableSession:=True)>
    Public Shared Function AddGroups(groupName As String, groupDescription As String, defaultGroup As String) As Boolean
        Dim userId As String = HttpContext.Current.Session("UserID")
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            con.Open()
            Using cmd As New SqlCommand("Insert into Groups (GroupName, Description, Status, DefaultGroupId, AddedOn, AddedBy) values (@groupname, @description, 1, @defaultid,@dt,@userid)", con)
                cmd.Parameters.AddWithValue("@groupname", groupName)
                cmd.Parameters.AddWithValue("@description", groupDescription)
                cmd.Parameters.AddWithValue("@defaultid", defaultGroup)
                cmd.Parameters.AddWithValue("@dt", DateTime.Now)
                cmd.Parameters.AddWithValue("@userid", userId)
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function


End Class