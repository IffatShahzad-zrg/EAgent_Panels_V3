Imports System.Data.SqlClient
Imports System.IO
Public Class ShowMailbox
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

            Dim MailboxId As String = ""
            Dim Status As String = ""

            If Not Page.IsPostBack Then

                lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")
                If Request.QueryString("mailboxId") IsNot Nothing Then
                    'Logger.logActivity( Session("LoginName").ToString, "ShowMailbox", "Page_Load", "MailboxId Received" + Request.QueryString("mailboxId"))
                    MailboxId = Request.QueryString("mailboxId")

                    Dim dt As New DataTable

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select m.*, GroupName from Mailboxes m inner join Groups g on m.GroupId = g.GroupId where mailboxId= @mailboxId ", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@mailboxId", MailboxId) 'Err: Conversion failed when converting the nvarchar value '"><script>alert(9)</script>' to data type int.
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then
                        lblMailboxId.Text = dt.Rows(0)("MailboxId").ToString
                        lblEmailId.Text = dt.Rows(0)("emailId").ToString
                        lblPop3Port.Text = dt.Rows(0)("Pop3Port").ToString


                        Dim MailboxPassword As String
                        MailboxPassword = _ClsEncryption.DecryptData(dt.Rows(0)("Password").ToString)


                        lblPassword.Text = MailboxPassword
                        lblInServer.Text = dt.Rows(0)("Incomingserver").ToString
                        lblOutServer.Text = dt.Rows(0)("Outgoingserver").ToString
                        lblSmtpPort.Text = dt.Rows(0)("smtpPort").ToString
                        chkEnableSSl.Checked = dt.Rows(0)("enableSSL").ToString
                        chkEnableOutSSl.Checked = dt.Rows(0)("enableOutgoingSSL").ToString
                        chkAllowDelete.Checked = dt.Rows(0)("AllowDelete").ToString
                        chkAutoReplyforAll.Checked = dt.Rows(0)("ifAutoReplyForAll").ToString
                        chkAllowFetch.Checked = dt.Rows(0)("IsFetchingAllowed").ToString
                        chkStatus.Checked = dt.Rows(0)("Status").ToString
                        chkSendAutoReply.Checked = dt.Rows(0)("ifSendAutoReply").ToString
                        chkDictionary.Checked = dt.Rows(0)("AddDictionary").ToString
                        lblEmailUsername.Text = dt.Rows(0)("EmailUsername").ToString()
                        lblGroup.Text = dt.Rows(0)("GroupName").ToString
                        chkPriority.Checked = dt.Rows(0)("CheckPriority").ToString
                        lblProtocol.Text = dt.Rows(0)("ServerProtocol").ToString
                        txtFooter.Value = dt.Rows(0)("OfficialFooter").ToString()
                        txtAutoReply.Value = dt.Rows(0)("AutoReply").ToString()
                        txtForwardToAddress.Text = dt.Rows(0)("ForwardToAddress").ToString()
                        txtIgnoreFromAddress.Text = dt.Rows(0)("IgnoreFromAddress").ToString()
                        txtIgnoreFromDomain.Text = dt.Rows(0)("IgnoreFromDomain").ToString()
                        txtRestrictToAddress.Text = dt.Rows(0)("RestrictToAddress").ToString()
                        txtIgnoreEmailText.Text = dt.Rows(0)("IgnoreEmailText").ToString()
                        lblForwardToAddress.Text = dt.Rows(0)("ForwardToAddress").ToString()
                        lblIgnoreFromAddress.Text = dt.Rows(0)("IgnoreFromAddress").ToString()
                        lblIgnoreFromDomain.Text = dt.Rows(0)("IgnoreFromDomain").ToString()
                        lblRestrictToAddress.Text = dt.Rows(0)("RestrictToAddress").ToString()
                        lblIgnoreEmailText.Text = dt.Rows(0)("IgnoreEmailText").ToString()
                        lblSendPriorityEmailsTo.Text = dt.Rows(0)("SendPriorityEmailsTo").ToString()
                    End If



                    Dim dt2 As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select * from Groups", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dt2)
                        End Using
                        sqlCon.Close()
                    End Using

                    If dt2.Rows.Count > 0 Then
                        ddlGroup.DataSource = dt2
                        ddlGroup.DataTextField = "GroupName"
                        ddlGroup.DataValueField = "GroupId"
                        ddlGroup.SelectedValue = dt.Rows(0)("Groupid") 'Err: There is no row at position 0.
                        ddlGroup.DataBind()
                        ddlGroup.Items.Insert(0, New ListItem("--- Please Select Group ---", "0"))
                    End If

                End If
                Dim MailboxesLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("MailboxesLi")

                MailboxesLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "ShowMailbox", "Page_Load", ex)

            Dim script = "alert('Error processing selected mailbox. Kindly Retry.')}"
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub

    Protected Sub btnsave_Click(sender As Object, e As EventArgs)
        Try

            Dim MailboxPassword As String
            MailboxPassword = _ClsEncryption.EncryptData(txtPassword.Text)

            Dim bool As Integer = 0

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update Mailboxes set  Status = @mailboxstatus, SendPriorityEmailsTo=@SendPriorityEmailsTo,AddDictionary=@AddDictionary,ForwardToAddress=@ForwardToAddress,IsFetchingAllowed=@IsFetchingAllowed,IgnoreFromAddress=@IgnoreFromAddress,IgnoreFromDomain=@IgnoreFromDomain,RestrictToAddress=@RestrictToAddress,IgnoreEmailText=@IgnoreEmailText,ServerProtocol=@ServerProtocol,ifSendAutoReply=@ifSendAutoReply,ifAutoReplyForAll=@ifAutoReplyForAll,allowDelete=@allowDelete,AutoReply= @AutoReply ,OfficialFooter=@OfficialFooter,EmailId = @EmailId,groupid=@groupid,Emailusername=@Emailusername,Password = @Password,IncomingServer=@InServer,OutgoingServer=@OutServer,Pop3Port=@Pop3Port,EnableSSL=@EnableSSL,EnableOutgoingSSL=@EnableOutSSL,CheckPriority= @CheckPriority, smtpPort=@smtpPort,UpdatedOn = @UpdatedOn ,UpdatedBy=@UpdatedBy where MailboxId = @MailboxId", sqlCon)
                    com.Parameters.AddWithValue("@EmailId", txtEmailId.Text)
                    com.Parameters.AddWithValue("@Password", MailboxPassword)
                    com.Parameters.AddWithValue("@InServer", txtInServer.Text)
                    com.Parameters.AddWithValue("@OutServer", txtOutServer.Text)
                    com.Parameters.AddWithValue("@Pop3Port", txtPop3Port.Text)
                    com.Parameters.AddWithValue("@smtpPort", txtSmtpPort.Text)
                    com.Parameters.AddWithValue("@Emailusername", txtEmailUsername.Text)
                    com.Parameters.AddWithValue("@CheckPriority", chkPriority.Checked)
                    com.Parameters.AddWithValue("@AutoReply", txtAutoReply.Value)
                    com.Parameters.AddWithValue("@OfficialFooter", txtFooter.Value)
                    com.Parameters.AddWithValue("@EnableSSL", chkEnableSSl.Checked)
                    com.Parameters.AddWithValue("@EnableOutSSL", chkEnableOutSSl.Checked)
                    com.Parameters.AddWithValue("@allowDelete", chkAllowDelete.Checked)
                    com.Parameters.AddWithValue("@AddDictionary", chkDictionary.Checked)
                    com.Parameters.AddWithValue("@ifSendAutoReply", chkSendAutoReply.Checked)

                    com.Parameters.AddWithValue("@mailboxstatus", chkStatus.Checked)
                    com.Parameters.AddWithValue("@ifAutoReplyForAll", chkAutoReplyforAll.Checked)

                    com.Parameters.AddWithValue("@UpdatedOn", DateTime.Now)
                    com.Parameters.AddWithValue("@UpdatedBy", Session("UserID").ToString)
                    com.Parameters.AddWithValue("@groupid", ddlGroup.SelectedValue)
                    com.Parameters.AddWithValue("@ServerProtocol", ddlProtocol.SelectedValue)
                    com.Parameters.AddWithValue("MailboxId", lblMailboxId.Text)
                    com.Parameters.AddWithValue("@ForwardToAddress", txtForwardToAddress.Text)
                    com.Parameters.AddWithValue("@IgnoreFromAddress", txtIgnoreFromAddress.Text)
                    com.Parameters.AddWithValue("@IgnoreFromDomain", txtIgnoreFromDomain.Text)
                    com.Parameters.AddWithValue("@RestrictToAddress", txtRestrictToAddress.Text)
                    com.Parameters.AddWithValue("@IgnoreEmailText", txtIgnoreEmailText.Text)
                    com.Parameters.AddWithValue("@IsFetchingAllowed", chkAllowFetch.Checked)
                    com.Parameters.AddWithValue("@SendPriorityEmailsTo", txtSendPriorityEmailsTo.Text)
                    bool = com.ExecuteNonQuery() 'Err: Conversion failed when converting the nvarchar value '445<img src=x onerror=alert(9)>' to data type int.
                End Using
                sqlCon.Close()
            End Using



            If Not bool = 0 Then
                'Response.Redirect(Request.RawUrl, False)
                Dim script As String = "
                var audio = document.getElementById('clickSuccess');
                if(audio && localStorage.getItem('audioEnabled') !== 'false'){
                    audio.play();
                    audio.onended = function() {
                        window.location = window.location.href;
                    };
                }"

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PlayAudioAndReload", script, True)
                'Response.Redirect("ShowMailbox.aspx?mailboxId=" + lblMailboxId.Text)
            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "ShowMailbox", "btnsave_Click", ex)
            Dim script = "alert('Error processing selected mailbox. Kindly Retry.')}"
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub

End Class