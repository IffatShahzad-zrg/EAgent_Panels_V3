Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.Services

Public Class ShowQuickReply

    Inherits System.Web.UI.Page
    Shared _clsDBAccess As New ClsDbAccess
    Shared _ClsSettings As New ClsSettings
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim ReplyId As String = ""
            Dim ReplyText As String = ""
            Dim GroupId As String = ""

            If Not Page.IsPostBack Then

                lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")
                Dim dt As New DataTable
                If Request.QueryString("replyId") IsNot Nothing Then
                    'Logger.logActivity(Session("LoginName").ToString, "ShowQuickReply", "Page_Load", "ReplyId Received" + Request.QueryString("replyId"))
                    ReplyId = Request.QueryString("replyId")


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select q.*, EmailId from QuickReplies q inner join Mailboxes m
on q.MailboxId = m.MailboxId where replyId= @repId ", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@repId", ReplyId)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then
                        lblReplyId.Text = dt.Rows(0)("replyId").ToString
                        txtReply.Value = dt.Rows(0)("replyText").ToString
                        lblMailbox.Text = dt.Rows(0)("EmailId").ToString

                    End If

                End If
            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "ShowQuickReply", "Page_Load", ex)
            Dim script = "alert('Error processing selected reply. Kindly Retry.'); location.href='QuickReplies.aspx';"
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub


    Protected Sub btnsave_Click(sender As Object, e As EventArgs)
        Try
            Dim bool As Boolean = False
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update QuickReplies set ReplyText = @ReplyText, UpdatedOn = @UpdatedOn ,UpdatedBy=@UpdatedBy where replyId = @replyId", sqlCon)
                    com.Parameters.AddWithValue("@ReplyText", txtReply.Value)
                    com.Parameters.AddWithValue("@UpdatedOn", DateTime.Now)
                    com.Parameters.AddWithValue("@UpdatedBy", Context.Session("UserID").ToString)
                    com.Parameters.AddWithValue("@replyId", lblReplyId.Text)
                    bool = com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If Not bool = 0 Then
                Dim script As String = "
                var audio = document.getElementById('clickSuccess');
                if(audio && localStorage.getItem('audioEnabled') !== 'false'){
                    audio.volume = 0.5;
                    audio.play();
                    audio.onended = function() {
                        window.location = window.location.href;
                    };
                }"

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayAudioAndReload", script, True)
                'Response.Redirect(Request.RawUrl, False)
            End If

        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "ShowQuickReply", "btnsave_Click", ex)
            Dim script = "alert('Error processing selected reply. Kindly Retry.')}"
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub


End Class