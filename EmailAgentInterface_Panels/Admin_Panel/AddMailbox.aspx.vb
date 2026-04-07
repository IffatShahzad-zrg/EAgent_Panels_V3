Imports System.Data.SqlClient

Public Class AddMailbox
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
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
                    Using com As New SqlCommand("select * from Groups where status != 0", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt1)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            If dt1.Rows.Count > 0 Then
                ddlGroup.DataSource = dt1
                ddlGroup.DataTextField = "GroupName"
                ddlGroup.DataValueField = "GroupId"
                ddlGroup.DataBind()
                ddlGroup.Items.Insert(0, New ListItem("--- Please Select Group ---", "0"))
            End If


            Dim dt2 As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("select * from Channels where status != 0", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.Fill(dt2)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            If dt2.Rows.Count > 0 Then
                ddlChannel.DataSource = dt2
                ddlChannel.DataTextField = "Channel"
                ddlChannel.DataValueField = "ChannelId"
                ddlChannel.DataBind()
                ddlChannel.Items.Insert(0, New ListItem("--- Please Select Channel ---", "0"))
            End If

        End If



    End Sub

    Protected Sub btnsubmit_Click(sender As Object, e As EventArgs)
        Try
            Dim bool As Boolean = False

            Dim MailboxPassword As String
            MailboxPassword = _ClsEncryption.EncryptData(txtPassword.Text)

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into [Mailboxes] (SendPriorityEmailsTo,AddDictionary,IsFetchingAllowed,ForwardToAddress,IgnoreFromAddress,IgnoreFromDomain,
                RestrictToAddress,IgnoreEmailText,ifSendAutoReply,ifAutoReplyForAll,autoreply,ServerProtocol,EmailId,groupId, allowDelete,Password,IncomingServer,OutgoingServer,Pop3Port,SmtpPort,EnableSSL, EnableOutgoingSSL, Status,AddedOn, AddedBy,Emailusername,OfficialFooter,
LastRecMailTime,LastTotalEmails,Channel)
values (@SendPriorityEmailsTo,@AddDictionary,@IsFetchingAllowed,@ForwardToAddress,@IgnoreFromAddress,@IgnoreFromDomain,@RestrictToAddress,@IgnoreEmailText,@ifSendAutoReply,@ifAutoReplyForAll, @autoreply,@ServerProtocol,@emailId,@groupId, @allowDelete,@pass,
@inserver,@outserver, @popPort,@smtpPort,@enableSSL,@enableOutSSL,1,@dt,@userId,@emailUsername,@footer,@dt,0,@channel )", sqlCon)



                    com.Parameters.AddWithValue("@autoreply", txtAutoReply.Value)
                    com.Parameters.AddWithValue("@emailId", txtEmailId.Text)
                    com.Parameters.AddWithValue("@pass", MailboxPassword)
                    com.Parameters.AddWithValue("@inserver", txtInServer.Text)
                    com.Parameters.AddWithValue("@outserver", txtOutServer.Text)
                    com.Parameters.AddWithValue("@popPort", txtPop3Port.Text)
                    com.Parameters.AddWithValue("@smtpPort", txtSmtpPort.Text)
                    com.Parameters.AddWithValue("@enableSSL", chkEnableSSL.Checked)
                    com.Parameters.AddWithValue("@IsFetchingAllowed", chkAllowFetch.Checked)
                    com.Parameters.AddWithValue("@enableOutSSL", chkEnableOutSSL.Checked)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                    com.Parameters.AddWithValue("@emailUsername", txtEmailUsername.Text)
                    com.Parameters.AddWithValue("@footer", txtFooter1.Value)
                    com.Parameters.AddWithValue("@groupId", ddlGroup.SelectedValue)
                    com.Parameters.AddWithValue("@channel", ddlChannel.SelectedItem.Text)
                    com.Parameters.AddWithValue("@allowDelete", chkAllowDelete.Checked)
                    com.Parameters.AddWithValue("@ifSendAutoReply", chkSendAutoReply.Checked)
                    com.Parameters.AddWithValue("@ifAutoReplyForAll", chkAutoReplyforAll.Checked)
                    com.Parameters.AddWithValue("@serverProtocol", ddlProtocol.SelectedValue)
                    com.Parameters.AddWithValue("@ForwardToAddress", txtForwardToAddress.Text)
                    com.Parameters.AddWithValue("@IgnoreFromAddress", txtIgnoreFromAddress.Text)
                    com.Parameters.AddWithValue("@IgnoreFromDomain", txtIgnoreFromDomain.Text)
                    com.Parameters.AddWithValue("@RestrictToAddress", txtRestrictToAddress.Text)
                    com.Parameters.AddWithValue("@IgnoreEmailText", txtIgnoreEmailText.Text)
                    com.Parameters.AddWithValue("@AddDictionary", chkDictionary.Checked)
                    com.Parameters.AddWithValue("@SendPriorityEmailsTo", txtSendPriorityEmailsTo.Text)

                    bool = com.ExecuteNonQuery()

                End Using
                sqlCon.Close()
            End Using

            If bool = False Then
                Logger.logActivity(Session("LoginName").ToString, "AddMailbox", "AddMailbox", "mailbox not added")

            Else
                Logger.logActivity(Session("LoginName").ToString, "AddMailbox", "AddMailbox", "mailbox added successfully")
                Dim script As String = "
                    var audio = document.getElementById('clickSuccess');
                    if(audio && localStorage.getItem('audioEnabled') !== 'false'){
                        audio.volume = 0.5;
                        audio.play();
                        audio.onended = function() {
                            window.location='Mailboxes.aspx';
                        };
                    }"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayAudioAndRedirect", script, True)
                'Response.Redirect("Mailboxes.aspx", False)

            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "AddMailbox", "btnsubmit_Click", ex)

        End Try
    End Sub


End Class