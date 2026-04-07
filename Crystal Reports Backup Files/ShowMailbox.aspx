<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowMailbox.aspx.vb" ValidateRequest="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.ShowMailbox" %>
<%@ Register Assembly="FreeTextBox" Namespace="FreeTextBoxControls" TagPrefix="FTB" %>

<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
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
    <script>

        function makeEditable() {
            $('[id*=txtEmailId]').val($('[id*=lblEmailId]').text());
            //document.getElementById('<%=lblEmailId.ClientID%>').style.display = "none";
            //document.getElementById('<%=txtEmailId.ClientID%>').style.display = "block";
            //$("#txtEmailId").val($("#lblEmailId").text());
            $('[id*=lblEmailId]').hide();
            $('[id*=txtEmailId]').show();

            $('[id*=txtEmailUsername]').val($('[id*=lblEmailUsername]').text());            
            $('[id*=lblEmailUsername]').hide();
            $('[id*=txtEmailUsername]').show();

            //document.getElementById("<%=txtFooter.ClientID%>").text = $('[id*=lblFooter]').text(); 
            //$('[id*=txtFooter]').text($('[id*=lblFooter]').text());
            $('[id*=lblFooter]').hide();
            //$('[id*=txtFooter]').show();
           
            //document.getElementById("<%=txtFooter.ClientID%>").style.visibility = true;
           
            $('[id*=txtPassword]').val($('[id*=lblPassword]').text());
            $('[id*=lblPassword]').hide();
            $('[id*=txtPassword]').show();
          
            $('[id*=txtServer]').val($('[id*=lblServer]').text());
            $('[id*=lblServer]').hide();
            $('[id*=txtServer]').show();
           
            $('[id*=txtPop3Port]').val($('[id*=lblPop3Port]').text());
            $('[id*=lblPop3Port]').hide();
            $('[id*=txtPop3Port]').show();


            $('[id*=txtSmtpPort]').val($('[id*=lblSmtpPort]').text());
            $('[id*=lblSmtpPort]').hide();
            $('[id*=txtSmtpPort]').show();
            
            $('[id*=chkEnableSSl]').attr("onclick", "return true");
            //$("#chkEnableSSl").prop('disabled', false);

            $("#ddlGroup option:selected").text($("#lblGroup").text());
            $('[id*=lblGroup]').hide();
            $('[id*=ddlGroup]').show();


            //$("#btnSaveEdit").show();
            //$("#btnCancelSave").show();
            //$("#btnEditTrue").hide();

            $('[id*=btnSaveEdit]').show();
            $('[id*=btnCancelSave]').show();
            $('[id*=btnEditTrue]').hide();

            //$("#btnEditWCFalse").hide();
        };

        function cancelSave() {
            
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


            $('[id*=lblSmtpPort]').show();
            $('[id*=txtSmtpPort]').hide();
            
            $('[id*=chkEnableSSl]').attr("onclick", "return false");
           
            $('[id*=btnSaveEdit]').hide();
            $('[id*=btnCancelSave]').hide();
            $('[id*=btnEditTrue]').show();
            
        }

        function disableMailbox() {
            var mailboxId = $('[id*=lblMailboxId]').text();
            if (confirm('Do you want to disable this mailbox?')) {

                var url = "ShowMailbox.aspx?mailboxId=" + mailboxId + "&statusCheck=false";
                $.post(url,function (data,status) {
                
                    if (status == "success") {
                        if (confirm('Mailbox disabled successfully!!')) {
                            $('[id*=btnEnable]').show();
                            $('[id*=btnDisable]').hide();
                            $('[id*=btnEditTrue]').prop('disabled', true);
                            $('[id*=btnSaveEdit]').prop('disabled', true);
                        }
                    }
                });
            }

            else {

            }
        }
        function enableMailbox()
        {
            var mailboxId = $('[id*=lblMailboxId]').text();
            if (confirm('Do you want to enable this mailbox?')) {
                var url = "ShowMailbox.aspx?mailboxId=" + mailboxId + "&statusCheck=true";
                $.post(url,function (data,status) {
                
                    if(status == "success")
                    {
                        if (confirm('Mailbox enabled successfully!!')) {
                            $('[id*=btnDisable]').show();
                            $('[id*=btnEnable]').hide();
                            $('[id*=btnEditTrue]').prop('disabled', false);
                            $('[id*=btnSaveEdit]').prop('disabled', false);
                        }
                    }

                    //else {
                        //if (confirm(result)) {
                        //}
                    //}
                });
            }

            else {
                
            }
        }

</script>

    
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email ID</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblMailboxId" runat="server" Text="Label" style="min-width:75%;display:none;"></asp:Label>
                    <asp:Label ID="lblEmailId" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtEmailId" runat="server" placeholder="Enter Mailbox Email ID" style="display:none;min-width:75%;"></asp:TextBox>                     
                    <br />
                    <asp:RegularExpressionValidator ID="REVEmailId" runat="server" ControlToValidate="txtEmailId" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email Username</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEmailUsername" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtEmailUsername" runat="server" placeholder="Enter Email Username" style="min-width:75%;display:none;"></asp:TextBox>                    
                    <br />
                    <asp:RegularExpressionValidator ID="REVEmailUserName" runat="server" ControlToValidate="txtEmailUsername" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Password</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPassword" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Password" style="min-width:75%;display:none;" TextMode="Password"></asp:TextBox>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Footer</label>
                <div class="list-group-item-text">
                    <%--<asp:Label ID="lblFooter" runat="server" Text="Label" style="min-width:75%;"></asp:Label>--%>
                    <FTB:FreeTextBox ID="txtFooter" runat="server" Width="75%" EnableHtmlMode="False"></FTB:FreeTextBox>
                    <%--<asp:TextBox ID="txtFooter" runat="server" placeholder="Enter Official Footer" style="min-width:75%;display:none;" TextMode="MultiLine" Height="250px"></asp:TextBox>--%>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Mailbox Server</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblServer" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtServer" TextMode="Email" runat="server" placeholder="Enter Mail Server" style="display:none;min-width:75%;"></asp:TextBox>
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading">Pop3 Port</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPop3Port" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtPop3Port" runat="server" placeholder="Enter Pop3 Port" style="min-width:75%;display:none;"></asp:TextBox>

                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Smtp Port</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSmtpPort" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtSmtpPort" runat="server" placeholder="Enter Smtp Port" style="min-width:75%;display:none;"></asp:TextBox>

                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Enable SSL</label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkEnableSSl" runat="server" onClick="return false"/>
                    </div>
            </li>
             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblGroup" runat="server" Text="Label" style="min-width:75%;"></asp:Label>                   
                    <asp:Label ID="lblGroupId" runat="server" Text="Label" style="display:none;"></asp:Label>                   
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server" style="min-width:75%;display:none;"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">

                <div class="col-lg-6 col-md-6">
                    <%--<asp:Button ID="btnEditWCTrue" runat="server" Text="Button" CssClass="btn btn-default col-lg-12 button button4"/>--%>
                        <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Mailbox </button>
                   
                        <button id="btnEditFalse" runat="server" class="btn btn-default col-lg-12 button button4" style="display:block;" disabled="disabled"><i class="fa fa-edit"></i>  Edit Mailbox </button>
                   
                    <button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" runat="server" onserverclick="btnsave_Click"><i class="fa fa-save"></i>   Save Changes</button>
                    <%--<button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="saveEdit(); return false;"><i class="fa fa-save"></i>   Save Changes</button>--%>
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

                <div class="col-lg-6 col-md-6">
                    
                        <button id="btnDisable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="disableMailbox(); return false;" style="display:block;">
                            <i class="fa fa-recycle text-danger"></i> <span>Disable Mailbox</span>
                        </button>

                        <button id="btnEnable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="enableMailbox(); return false;" style="display:none;">
                            <i class="fa fa-undo text-success"></i> <span>Enable Mailbox</span>
                        </button>
                    

                    
                </div>
            </li>
        </ul>
    </div>
</asp:Content>