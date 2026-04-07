Imports System.Data.SqlClient
Public Class Users
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Shared _ClsSettings As New ClsSettings
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            loginUserRole.Value = Session("RoleTitle")
            If Not Page.IsPostBack Then

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select u.* , r.RoleTitle, g.GroupName from [users] u left join User_Role r on u.roleId = r. RoleId left join Groups g on u.GroupId = g.GroupId order by u.username", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    Session("dtUsers") = dt
                    gvUsers.DataSource = dt
                    gvUsers.DataBind()
                End If



                Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
                lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

                Dim UsersLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("UsersLi")
                UsersLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "Users", "Page_Load", ex)
        End Try
    End Sub

    Protected Sub gvUsers_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvUsers.PageIndex = e.NewPageIndex
        gvUsers.DataSource = Session("dtUsers")
        gvUsers.DataBind()
        gvUsers.SelectedIndex = e.NewPageIndex
    End Sub

    Protected Sub gvUsers_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(4).Text.Equals("True") Then
                e.Row.Cells(4).Text = "Enabled"
            ElseIf e.Row.Cells(4).Text.Equals("False") Then
                e.Row.Cells(4).Text = "Disabled"
            End If
        End If
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try

            If txtUserName.Text = "*" Then

                gvUsers.DataSource = Session("dtUsers")
                gvUsers.DataBind()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

            Else

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select u.* , r.RoleTitle, g.GroupName from [users] u left join User_Role r on u.roleId = r. RoleId left join Groups g on u.GroupId = g.GroupId where username like @username order by u.username", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@username", "%" + txtUserName.Text + "%")
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using

                If dt.Rows.Count > 0 Then
                    gvUsers.DataSource = dt
                    gvUsers.DataBind()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

                End If
            End If
        Catch ex As Exception


            Logger.catchFunc(Session("LoginName").ToString, "Users", "btnSearch_Click", ex)
        End Try

    End Sub
End Class