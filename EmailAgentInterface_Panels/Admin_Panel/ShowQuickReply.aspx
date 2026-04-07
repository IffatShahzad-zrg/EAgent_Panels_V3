<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowQuickReply.aspx.vb" ValidateRequest="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.ShowQuickReply" %>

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
                    View QuickReply
                </li>
            </ul>
        </div>
</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <script src="../tinymce/tinymce.min.js"></script>
        <script src="../scripts/audio-control.js"></script>

    <script>

        function makeEditable() {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                $('[id*=btnSave]').show();
                $('[id*=btnCancelSave]').show();
                $('[id*=btnEdit]').hide();

            }
            else {
                $('[id*=btnSave]').show();
                $('[id*=btnCancelSave]').show();
                $('[id*=btnEdit]').hide();
            }
        };

        function cancelSave() {
            var audio = document.getElementById("clickCancel");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                $('[id*=btnSave]').hide();
                $('[id*=btnCancelSave]').hide();
                $('[id*=btnEdit]').show();
            } else {
                $('[id*=btnSave]').hide();
                $('[id*=btnCancelSave]').hide();
                $('[id*=btnEdit]').show();
            }
           
           
            
        }

    </script>
    
    <div class="card" style="background-color:#f0f0f0">
            <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
        <ul>
             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Mailbox</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblMailbox" runat="server" Text="Label" style="min-width:75%;"></asp:Label>                   
                  
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Quick Reply</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblReplyId" runat="server" style="display:none;" ></asp:Label>    
                     <textarea id="txtReply" runat="server" class="mceEditor">This.</textarea>
                </div>
            </li>

            <li class="list-group-item">

                <div class="col-lg-12 col-md-12">
                        <button id="btnEdit" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Quick Reply </button>
                   
                   <button id="btnSave" class="btn btn-default col-lg-6 button button4" style="display:none;" runat="server" onserverclick="btnsave_Click"><i class="fa fa-save"></i>   Save Changes</button>


                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

                
            </li>
        </ul>
    </div>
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