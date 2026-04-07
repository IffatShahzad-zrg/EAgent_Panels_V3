<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddMailbox.aspx.vb" ValidateRequest="false" Inherits="EmailAgentInterface_Panels.AddMailbox" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" %>

<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    <asp:Label ID="lblAppTitle" runat="server"></asp:Label>
                </li>
                <li>
                    <a href="Mailboxes.aspx">Mailboxes</a>
                </li>
                <li>
                    Add Mailbox
                </li>
            </ul>
            

        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
     <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <script src="../tinymce/tinymce.min.js"></script>
     <br />     
        <ul class="list-group" style="column-count: 3; column-rule: 2px solid #ddd; column-width:30px;">
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email ID</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtEmailId" runat="server" placeholder="Enter Mailbox Email ID" style="min-width:100%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RFV1" runat="server" ErrorMessage="Enter Mailbox Email ID" ControlToValidate="txtEmailId"></asp:RequiredFieldValidator>
                   
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email Username</label>
                <div class="list-group-item-text">                    
                    <asp:TextBox ID="txtEmailUsername" runat="server" placeholder="Enter Email Username" style="min-width:100%;"></asp:TextBox>                    
                    <br />
                    <asp:RequiredFieldValidator ID="RFV2" runat="server" ErrorMessage="Enter Email Username" ControlToValidate="txtEmailUsername"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="REVEmailUserName" runat="server" ControlToValidate="txtEmailUsername" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Password</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Mailbox Password" style="min-width:100%;" TextMode="Password"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RFV3" runat="server" ErrorMessage="Enter Mailbox Password" ControlToValidate="txtPassword"></asp:RequiredFieldValidator>
                    
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Incoming Server</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtInServer" runat="server" placeholder="Enter Incoming Server" style="min-width:100%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RFV4" runat="server" ErrorMessage="Enter Mailbox Server" ControlToValidate="txtInServer"></asp:RequiredFieldValidator>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Outgoing Server</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtOutServer" runat="server" placeholder="Enter Outgoing Server" style="min-width:100%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Mailbox Server" ControlToValidate="txtOutServer"></asp:RequiredFieldValidator>
                    
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Pop3/Imap4 Port</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPop3Port" runat="server" placeholder="Enter Pop3/Imap4 Port" style="min-width:100%;"></asp:TextBox>                 
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Pop3/Imap4 Port" ControlToValidate="txtPop3Port"></asp:RequiredFieldValidator>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Smtp Port</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtSmtpPort" runat="server" placeholder="Enter Smtp Here" style="min-width:100%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Smtp Port" ControlToValidate="txtSmtpPort"></asp:RequiredFieldValidator>
                   
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading"> Forward To Address</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtForwardToAddress" runat="server" style="min-width:100%;"></asp:TextBox>                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send Prioritized Emails To Address</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtSendPriorityEmailsTo" runat="server" style="min-width:100%;"></asp:TextBox>                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Ignore From Address</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtIgnoreFromAddress" runat="server" style="min-width:100%;"></asp:TextBox>
                    
                </div>
            </li>
            <li class="list-group-item"  style="break-before:column;">
                <label class="list-group-item-heading"> Ignore From Domain</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtIgnoreFromDomain" runat="server" style="min-width:100%;"></asp:TextBox>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Restrict To Address</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtRestrictToAddress" runat="server" style="min-width:100%;"></asp:TextBox>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Ignore Email Text</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtIgnoreEmailText" runat="server" style="min-width:100%;"></asp:TextBox>
                   
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Enable Incoming SSl </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkEnableSSL" runat="server"  style="min-width:100%;"/>                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Enable Outgoing SSl </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkEnableOutSSL" runat="server"  style="min-width:100%;"/>                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Allow Fetching </label>
                <div class="list-group-item-text">
                  <asp:CheckBox ID="chkAllowFetch" runat="server"  style="min-width:100%;"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Allow Delete </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkAllowDelete" runat="server"  style="min-width:100%;"/>
                </div>
            </li>
              <li class="list-group-item">
                <label class="list-group-item-heading"> Enable Address Dictionary </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkDictionary" runat="server"  style="min-width:100%;"/>                    
                </div>
            </li>
           
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send Auto Reply </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkSendAutoReply" runat="server"  style="min-width:100%;"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send AutoReply for each transaction </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkAutoReplyforAll" runat="server"  style="min-width:100%;"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Protocol</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtProtocol" runat="server" placeholder="Select protocol" style="min-width:100%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlProtocol" AutoPostBack="false" runat="server">                        
                        <asp:ListItem Text="Pop3" Value="Pop3" />
                        <asp:ListItem Text="Imap4" Value="Imap4" />
                        <asp:ListItem Text="EWS" Value="EWS" />
                    </asp:DropDownList>
                </div>
            </li>
          <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Channel</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtChannel" runat="server" placeholder="Select channel" style="min-width:100%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlChannel" AutoPostBack="false" runat="server">                        
                        
                    </asp:DropDownList>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtGroup" runat="server" placeholder="Select Group" style="min-width:100%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>
            <li class="list-group-item" style="break-before:column;">
                <label class="list-group-item-heading">Auto Reply</label>
                <div class="list-group-item-text">                    
                     <textarea id="txtAutoReply" runat="server" class="mceEditor">This.</textarea>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Footer</label>
                <div class="list-group-item-text">                    
                   <textarea id="txtFooter1" runat="server" class="mceEditor">This.</textarea>
                </div>
            </li>

            <li>
                <hr />
                
                
                <button id="btnsubmit" class="btn btn-block btn-lg" runat="server" onserverclick="btnsubmit_Click"><i class="fa fa-pencil"></i> Add Mailbox</button>
            </li>
        </ul>
    
   <script>
       tinyInitialize();
       function tinyInitialize() {
           tinymce.init({
               plugins: 'lists searchreplace table',
               toolbar: 'blocks fontfamily fontsize undo redo bold italic underline strikethrough table align lineheight numlist bullist indent outdent',
               statusbar: false,
               menubar: false,
               
               selector: "textarea.mceEditor"
               
           });
       };
   </script>
</asp:Content>