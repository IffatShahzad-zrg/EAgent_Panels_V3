<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddQuickReply.aspx.vb" ValidateRequest="false" Inherits="EmailAgentInterface_Panels.AddQuickReply" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" %>

<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                   <asp:Label ID="lblAppTitle" runat="server"></asp:Label>
                </li>
                <li>
                    <a href="QuickReplies.aspx">Quick Replies</a>
                </li>
                <li>
                    Add QuickReply
                </li>
            </ul>

        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <script src="../tinymce/tinymce.min.js"></script>
  
        <ul class="list-group">
           
          
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Mailbox</label>
                <div class="list-group-item-text">
                    <asp:DropDownList ID="ddlMailbox" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Quick Reply</label>
                <div class="list-group-item-text">                    
                    <%--<FTB:FreeTextBox ID="txtReply" runat="server" EnableHtmlMode="False" Width="75%" DesignModeCss="../css/Freetextbox.css"></FTB:FreeTextBox>--%>
                   <textarea id="txtReply" runat="server" class="mceEditor">This.</textarea>
                </div>
            </li>

            <li>
                <hr />               
                
                <button id="btnsubmit" class="btn" runat="server" onserverclick="btnsubmit_Click"><i class="fa fa-pencil"></i> Add Quick Reply</button>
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