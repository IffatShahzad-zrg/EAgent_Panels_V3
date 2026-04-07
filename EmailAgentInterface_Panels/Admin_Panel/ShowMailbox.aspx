<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowMailbox.aspx.vb" ValidateRequest="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.ShowMailbox" %>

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
                    View Mailbox
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">

    <script src="../tinymce/tinymce.min.js">
    </script>

    <script>

        //tinymce.init({
        //    selector: 'textarea',
        //    icons_url: '../tinymce/icons/default/icons.min.js',
        //    skin_url: '../tinymce/skins/ui/oxide',
        //    content_css: '../tinymce/skins/content/default/content.min.css'
        //});

        document.addEventListener("DOMContentLoaded", function () {
            tinymce.init({
                selector: "textarea.mceEditor",
                skin_url: "../tinymce/skins/ui/oxide",
                content_css: "../tinymce/skins/content/default/content.min.css",
                icons_url: "../tinymce/icons/default/icons.min.js",
                theme_url: "../tinymce/themes/silver/theme.min.js",
                plugins: "lists searchreplace table",
                toolbar: "blocks fontfamily fontsize undo redo bold italic underline strikethrough table align lineheight numlist bullist indent outdent",
                plugin_base_url: "../tinymce/plugins/",
                statusbar: false,
                menubar: false,
                readonly: true, 
                setup: function (editor) {
                    editor.on('init', function () {
                        editor.getBody().setAttribute('contenteditable', false);
                    });
                }
            });
        });




        function makeEditable(e) {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
            }
            e.preventDefault();

            var footerEditor = tinymce.get('<%= txtFooter.ClientID %>');
            var autoReplyEditor = tinymce.get('<%= txtAutoReply.ClientID %>');

            $('[id*=txtEmailId]').val($('[id*=lblEmailId]').text());
            $('[id*=lblEmailId]').hide();
            $('[id*=txtEmailId]').show();

            $('[id*=txtEmailUsername]').val($('[id*=lblEmailUsername]').text());            
            $('[id*=lblEmailUsername]').hide();
            $('[id*=txtEmailUsername]').show();

            $('[id*=lblFooter]').hide();
            $('[id*=lblAutoReply]').hide();

            $('[id*=txtPassword]').val($('[id*=lblPassword]').text());
            $('[id*=lblPassword]').hide();
            $('[id*=txtPassword]').show();
          
            $('[id*=txtInServer]').val($('[id*=lblInServer]').text());
            $('[id*=lblInServer]').hide();
            $('[id*=txtInServer]').show();

            $('[id*=txtOutServer]').val($('[id*=lblOutServer]').text());
            $('[id*=lblOutServer]').hide();
            $('[id*=txtOutServer]').show();
           
            $('[id*=txtPop3Port]').val($('[id*=lblPop3Port]').text());
            $('[id*=lblPop3Port]').hide();
            $('[id*=txtPop3Port]').show();
            
            $('[id*=txtSmtpPort]').val($('[id*=lblSmtpPort]').text());
            $('[id*=lblSmtpPort]').hide();
            $('[id*=txtSmtpPort]').show();

            $('[id*=txtForwardToAddress]').val($('[id*=lblForwardToAddress]').text());
            $('[id*=lblForwardToAddress]').hide();
            $('[id*=txtForwardToAddress]').show();

            $('[id*=txtIgnoreFromAddress]').val($('[id*=lblIgnoreFromAddress]').text());
            $('[id*=lblIgnoreFromAddress]').hide();
            $('[id*=txtIgnoreFromAddress]').show();

 $('[id*=txtSendPriorityEmailsTo]').val($('[id*=lblSendPriorityEmailsTo]').text());
            $('[id*=lblSendPriorityEmailsTo]').hide();
            $('[id*=txtSendPriorityEmailsTo]').show();

            $('[id*=txtIgnoreFromDomain]').val($('[id*=lblIgnoreFromDomain]').text());
            $('[id*=lblIgnoreFromDomain]').hide();
            $('[id*=txtIgnoreFromDomain]').show();

            $('[id*=txtRestrictToAddress]').val($('[id*=lblRestrictToAddress]').text());
            $('[id*=lblRestrictToAddress]').hide();
            $('[id*=txtRestrictToAddress]').show();

            $('[id*=txtIgnoreEmailText]').val($('[id*=lblIgnoreEmailText]').text());
            $('[id*=lblIgnoreEmailText]').hide();
            $('[id*=txtIgnoreEmailText]').show();
            
            $('[id*=chkEnableSSl]').attr("onclick", "return true");
            $('[id*=chkEnableOutSSl]').attr("onclick", "return true");
            $('[id*=chkAllowDelete]').attr("onclick", "return true");
            $('[id*=chkPriority]').attr("onclick", "return true");
            $('[id*=chkSendAutoReply]').attr("onclick", "return true");
            $('[id*=chkAutoReplyforAll]').attr("onclick", "return true");
			$('[id*=chkAllowFetch]').attr("onclick", "return true");														
			$('[id*=chkDictionary]').attr("onclick", "return true");
            $('[id*=chkStatus]').attr("onclick", "return true");
                                                    

            $("#ddlGroup option:selected").text($("#lblGroup").text());
            $('[id*=lblGroup]').hide();
            $('[id*=ddlGroup]').show();

            $("#ddlProtocol option:selected").text($("#lblProtocol").text());
            $('[id*=lblProtocol]').hide();
            $('[id*=ddlProtocol]').show();

            if (footerEditor) {
                footerEditor.mode.set('design');
                footerEditor.getBody().setAttribute('contenteditable', true);
            }

            if (autoReplyEditor) {
                autoReplyEditor.mode.set('design');
                autoReplyEditor.getBody().setAttribute('contenteditable', true);
            }

            $('[id*=btnSave]').show();
            $('[id*=btnCancelSave]').show();
            $('[id*=btnEdit]').hide();

        };

        function cancelSave() {
            var audio = document.getElementById("clickCancel");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
            }
            var footerEditor = tinymce.get('<%= txtFooter.ClientID %>');
            var autoReplyEditor = tinymce.get('<%= txtAutoReply.ClientID %>');

            $('[id*=lblEmailId]').show();
            $('[id*=txtEmailId]').hide();
         
            $('[id*=lblEmailUsername]').show();
            $('[id*=txtEmailUsername]').hide();

            $('[id*=lblPassword]').show();
            $('[id*=txtPassword]').hide();
         
            $('[id*=lblServer]').show();
            $('[id*=txtServer]').hide();
           
            $('[id*=lblPop3Port]').show();
            $('[id*=txtPop3Port]').hide();

            $('[id*=lblGroup]').show();
            $('[id*=ddlGroup]').hide();

            $('[id*=lblProtocol]').show();
            $('[id*=ddlProtocol]').hide();


            $('[id*=lblSmtpPort]').show();
            $('[id*=txtSmtpPort]').hide();
            
                  
            $('[id*=lblForwardToAddress]').show();
            $('[id*=txtForwardToAddress]').hide();

            $('[id*=lblIgnoreFromAddress]').show();
            $('[id*=txtIgnoreFromAddress]').hide();

            $('[id*=lblIgnoreFromDomain]').show();
            $('[id*=txtIgnoreFromDomain]').hide();
            
            $('[id*=lblSendPriorityEmailsTo]').show();
            $('[id*=txtSendPriorityEmailsTo]').hide();
            
            $('[id*=lblRestrictToAddress]').show();
            $('[id*=txtRestrictToAddress]').hide();

            $('[id*=lblIgnoreEmailText]').show();
            $('[id*=txtIgnoreEmailText]').hide();
            
            $('[id*=chkEnableSSl]').attr("onclick", "return false");
            $('[id*=chkEnableOutSSl]').attr("onclick", "return false");
            $('[id*=chkAllowDelete]').attr("onclick", "return false");
            $('[id*=chkSendAutoReply]').attr("onclick", "return false");
            $('[id*=chkAutoReplyforAll]').attr("onclick", "return false");
            $('[id*=chkAllowFetch]').attr("onclick", "return false");                                                         
            $('[id*=chkDictionary]').attr("onclick", "return false");
            $('[id*=chkPriority]').attr("onclick", "return false");
            $('[id*=chkStatus]').attr("onclick", "return false");



            if (footerEditor) {
                footerEditor.mode.set('design');
                footerEditor.getBody().setAttribute('contenteditable', false);
            }

            if (autoReplyEditor) {
                autoReplyEditor.mode.set('design');
                autoReplyEditor.getBody().setAttribute('contenteditable', false);
            }

            $('[id*=btnSave]').hide();
            $('[id*=btnCancelSave]').hide();
            $('[id*=btnEdit]').show();
            
        }

        

    </script>
     <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
        <ul class="list-group"  style="column-count: 3; column-rule: 2px solid #ddd; column-width:30px; word-wrap:break-word;">
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email ID</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblMailboxId" runat="server" Text="Label" style="min-width:100%;display:none;"></asp:Label>
                    <asp:Label ID="lblEmailId" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtEmailId" runat="server" placeholder="Enter Mailbox Email ID" style="display:none;min-width:100%;"></asp:TextBox>                     
                    <br />
<%--                    <asp:RegularExpressionValidator ID="REVEmailId" runat="server" ControlToValidate="txtEmailId" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>--%>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email Username</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEmailUsername" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtEmailUsername" runat="server" placeholder="Enter Email Username" style="min-width:100%;display:none;"></asp:TextBox>                    
                    <br />
                    <asp:RegularExpressionValidator ID="REVEmailUserName" runat="server" ControlToValidate="txtEmailUsername" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Password</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPassword" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Password" style="min-width:100%;display:none;" TextMode="Password"></asp:TextBox>                    
                </div>
            </li>
                       
            <li class="list-group-item">
                <label class="list-group-item-heading">Incoming Server</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblInServer" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtInServer"  runat="server" placeholder="Enter Incoming Server" style="display:none;min-width:100%;"></asp:TextBox>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Outgoing Server</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblOutServer" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtOutServer"  runat="server" placeholder="Enter Outgoing Server" style="display:none;min-width:100%;"></asp:TextBox>
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading">Pop3/Imap4 Port</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPop3Port" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtPop3Port" runat="server" placeholder="Enter Pop3/Imap4 Port" style="min-width:100%;display:none;"></asp:TextBox>

                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Smtp Port</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSmtpPort" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtSmtpPort" runat="server" placeholder="Enter Smtp Port" style="min-width:100%;display:none;"></asp:TextBox>

                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Forward To Address</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblForwardToAddress" runat="server" Text="Label" style="min-width:100%;"></asp:Label>                    
                    <asp:TextBox ID="txtForwardToAddress" runat="server" style="min-width:100%;display:none;"></asp:TextBox>                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send Prioritized Emails To Address</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSendPriorityEmailsTo" runat="server" Text="Label" style="min-width:100%;"></asp:Label>      
                    <asp:TextBox ID="txtSendPriorityEmailsTo" runat="server" style="min-width:100%;display:none;"></asp:TextBox>                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Ignore From Address</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblIgnoreFromAddress" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtIgnoreFromAddress" runat="server" style="min-width:100%;display:none;"></asp:TextBox>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Ignore From Domain</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblIgnoreFromDomain" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtIgnoreFromDomain" runat="server" style="min-width:100%;display:none;"></asp:TextBox>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Restrict To Address</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblRestrictToAddress" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtRestrictToAddress" runat="server" style="min-width:100%;display:none;"></asp:TextBox>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Ignore Email Text</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblIgnoreEmailText" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtIgnoreEmailText" runat="server" style="min-width:100%;display:none;"></asp:TextBox>
                   
                </div>
            </li>
           
            <li class="list-group-item"  style="break-before:column; ">
                <label class="list-group-item-heading">Enable Incoming SSL</label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkEnableSSl" runat="server" onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Enable Outgoing SSL</label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkEnableOutSSl" runat="server" onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Allow Fetch </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkAllowFetch" runat="server"  onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Allow Delete </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkAllowDelete" runat="server"  onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Add Dictionary </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkDictionary" runat="server"  onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Check Priority </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkPriority" runat="server"  onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send Auto Reply </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkSendAutoReply" runat="server"  onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send AutoReply for each transaction </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkAutoReplyforAll" runat="server"  onClick="return false"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Status </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkStatus" runat="server"  onClick="return false"/>
                   
                </div>
            </li>
             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblGroup" runat="server" Text="Label" style="min-width:100%;"></asp:Label>                   
                    <asp:Label ID="lblGroupId" runat="server" Text="Label" style="display:none;"></asp:Label>                   
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server" style="min-width:100%;display:none;"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Protocol</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblProtocol" runat="server" Text="Label" style="min-width:100%;"></asp:Label>                   
                    <asp:DropDownList ID="ddlProtocol" AutoPostBack="false" runat="server" style="min-width:100%;display:none;">
                        <asp:ListItem Text="Imap4" Value="Imap4" />
                        <asp:ListItem Text="Pop3" Value="Pop3" />
                        <asp:ListItem Text="EWS" Value="EWS" />
                    </asp:DropDownList>
                </div>
            </li>

             <li class="list-group-item" style="break-before:column; ">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Footer</label>
                <div class="list-group-item-text">
                   <textarea id="txtFooter" runat="server" class="mceEditor">This.</textarea>
                </div>
            </li>
             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Auto Reply</label>
                <div class="list-group-item-text">
                    <textarea id="txtAutoReply" runat="server" class="mceEditor">This.</textarea>
                </div>
            </li>

            <li class="list-group-item">

                     <button id="btnEdit" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(event); return false;" style="display:block;"><i class="fa fa-edit"></i>Edit Mailbox </button>
                   
                    <button id="btnSave" class="btn btn-default col-lg-6 button button4" style="display:none;" runat="server" onserverclick="btnsave_Click"><i class="fa fa-save"></i>   Save Changes</button>
                    
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
               
            </li>

        </ul>
</asp:Content>