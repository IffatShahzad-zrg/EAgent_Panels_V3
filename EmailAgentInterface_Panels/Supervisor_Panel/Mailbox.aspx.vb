Imports System.Data.SqlClient
Public Class Mailbox
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Shared _ClsSettings As New ClsSettings
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select MailboxId,Channel,EmailId,Status,CheckPriority from Mailboxes where GroupId = @GroupId order by Channel,EmailId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@GroupId", Session("GroupId").ToString)
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    Session("dtMailboxesS") = dt
                    gvMailboxes.DataSource = dt
                    gvMailboxes.DataBind()
                End If

                Dim filterDiv As HtmlGenericControl = Me.Page.Master.FindControl("filterDiv")
                filterDiv.Attributes.Add("style", "display:none;")

                Dim topUI = Master.FindControl("topUl")
                Dim SubmenuDashboard As HtmlGenericControl = topUI.FindControl("SubmenuDashboard")
                Dim SubmenuAll As HtmlGenericControl = topUI.FindControl("SubmenuAll")
                Dim SubmenuMy As HtmlGenericControl = topUI.FindControl("SubmenuMy")
                Dim MailboxLi As HtmlGenericControl = topUI.FindControl("MailboxLi")

                MailboxLi.Attributes.Add("class", "active")
                SubmenuDashboard.Attributes.Add("class", "submenu")
                SubmenuMy.Attributes.Add("class", "submenu")
                SubmenuAll.Attributes.Add("class", "submenu")
            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "Mailbox", "Page_Load", ex)
        End Try
    End Sub

    Protected Sub gvMailboxes_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvMailboxes.PageIndex = e.NewPageIndex
        gvMailboxes.DataSource = Session("dtMailboxesS")
        gvMailboxes.DataBind()
        gvMailboxes.SelectedIndex = e.NewPageIndex
    End Sub

    Protected Sub gvMailboxes_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            'Find the iconLabel control.


            If e.Row.Cells(3).Text.Equals("True") Then
                e.Row.Cells(3).Text = "Enabled"
            ElseIf e.Row.Cells(3).Text.Equals("False") Then
                e.Row.Cells(3).Text = "Disabled"
            End If
        End If
    End Sub
End Class