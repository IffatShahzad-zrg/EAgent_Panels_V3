Imports System.Data.SqlClient

Public Class AddQuickReply
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Shared _ClsSettings As New ClsSettings


    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")
            Dim dt1 As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select * from Mailboxes where status = 1", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt1)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            If dt1.Rows.Count > 0 Then
                ddlMailbox.DataSource = dt1
                ddlMailbox.DataTextField = "EmailId"
                ddlMailbox.DataValueField = "MailboxId"
                ddlMailbox.DataBind()
                ddlMailbox.Items.Insert(0, New ListItem("--- Please Select Mailbox ---", "0"))
            End If
        End If

    End Sub

    Protected Sub btnsubmit_Click(sender As Object, e As EventArgs)
        Try
            Dim bool As Boolean = False
            Dim GroupId = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select groupid from mailboxes where mailboxid = @MailboxId", sqlCon)

                    com.Parameters.AddWithValue("@MailboxId", ddlMailbox.SelectedValue)

                    GroupId = com.ExecuteScalar()

                End Using
                sqlCon.Close()
            End Using

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into [QuickReplies] (ReplyText,Groupid,Mailboxid, AddedOn, AddedBy) values ( @replyText,@Groupid,@MailboxId,@dt,@userId )", sqlCon)
                    com.Parameters.AddWithValue("@Groupid", GroupId)
                    com.Parameters.AddWithValue("@replyText", txtReply.Value)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                    com.Parameters.AddWithValue("@MailboxId", ddlMailbox.SelectedValue)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If bool = False Then
                Logger.logActivity(Session("LoginName").ToString, "AddQReply", "AddQReply", "Quick reply not added")

            Else
                Logger.logActivity(Session("LoginName").ToString, "AddQReply", "AddQReply", "Quick reply added successfully")
                'Response.Redirect("QuickReplies.aspx", False)
                Dim script As String = "
                    var audio = document.getElementById('clickSuccess');
                    if(audio && localStorage.getItem('audioEnabled') !== 'false'){
                        audio.volume = 0.5;
                        audio.play();
                        audio.onended = function() {
                            window.location='QuickReplies.aspx';
                        };
                    }"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayAudioAndRedirect", script, True)
            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "AddQuickReply", "btnsubmit_Click", ex)

        End Try
    End Sub


End Class