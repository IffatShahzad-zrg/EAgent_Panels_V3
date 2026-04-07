Imports System.Data.SqlClient
Public Class Mailboxes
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


                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select m.*, groupname from Mailboxes m inner join Groups g on m.GroupId = g.GroupId order by Channel,EmailId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    Session("dtMailboxes") = dt
                    gvMailboxes.DataSource = dt
                    gvMailboxes.DataBind()
                End If



                Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
                lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

                Dim MailboxesLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("MailboxesLi")
                MailboxesLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "Mailboxes", "Page_Load", ex)
        End Try
    End Sub

    Protected Sub gvMailboxes_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvMailboxes.PageIndex = e.NewPageIndex
        gvMailboxes.DataSource = Session("dtMailboxes")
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