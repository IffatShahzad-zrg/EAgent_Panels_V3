Imports System.Data.SqlClient
Public Class QuickReplies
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

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select q.ReplyId,q.ReplyText, EmailId,GroupName from QuickReplies q inner join Groups g on q.GroupId = g.GroupId inner join Mailboxes m on q.MailboxId = m.MailboxId order by ReplyText", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    Session("dtReplies") = dt
                    gvReplies.DataSource = dt
                    gvReplies.DataBind()
                End If

                Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
                lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

                Dim QuickRepliesLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("QuickRepliesLi")
                QuickRepliesLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "QuickReplies", "Page_Load", ex)
        End Try
    End Sub

    Protected Sub gvReplies_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvReplies.PageIndex = e.NewPageIndex
        gvReplies.DataSource = Session("dtReplies")
        gvReplies.DataBind()
        gvReplies.SelectedIndex = e.NewPageIndex
    End Sub
End Class