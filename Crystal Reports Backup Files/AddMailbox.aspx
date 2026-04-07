<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddMailbox.aspx.vb" ValidateRequest="false" Inherits="EmailAgentInterface_Panels.AddMailbox" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" %>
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
                    Add Mailbox
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <input type="hidden" runat="server" id="strlogtkn" />
        <ul class="list-group">
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email ID</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtEmailId" runat="server" placeholder="Enter Mailbox Email ID" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RFV1" runat="server" ErrorMessage="Enter Mailbox Email ID" ControlToValidate="txtEmailId"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="REVEmailId" runat="server" ControlToValidate="txtEmailId" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    <%--@Html.ValidationMessageFor(model => model.client_name, "", new { @class = "text-danger" })--%>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Email Username</label>
                <div class="list-group-item-text">                    
                    <asp:TextBox ID="txtEmailUsername" runat="server" placeholder="Enter Email Username" style="min-width:75%;"></asp:TextBox>                    
                    <br />
                    <asp:RequiredFieldValidator ID="RFV2" runat="server" ErrorMessage="Enter Email Username" ControlToValidate="txtEmailUsername"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="REVEmailUserName" runat="server" ControlToValidate="txtEmailUsername" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Password</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Mailbox Password" style="min-width:75%;" TextMode="Password"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RFV3" runat="server" ErrorMessage="Enter Mailbox Password" ControlToValidate="txtPassword"></asp:RequiredFieldValidator>
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Footer</label>
                <div class="list-group-item-text">                    
                    <FTB:FreeTextBox ID="txtFooter1" runat="server" EnableHtmlMode="False" Width="75%"></FTB:FreeTextBox>
                    <%--<asp:TextBox ID="txtFooter" runat="server" placeholder="Enter Official Footer" style="min-width:75%;display:none;" TextMode="MultiLine" Height="250px"></asp:TextBox>--%>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Server</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtServer" runat="server" placeholder="Enter Mailbox Server" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RFV4" runat="server" ErrorMessage="Enter Mailbox Server" ControlToValidate="txtServer"></asp:RequiredFieldValidator>
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Protocol</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtProtocol" runat="server" placeholder="Select protocol" style="min-width:75%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlProtocol" AutoPostBack="false" runat="server">                        
                        <asp:ListItem Text="Pop3" Value="Pop3" />
                        <asp:ListItem Text="Imap4" Value="Imap4" />
                    </asp:DropDownList>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Pop3/Imap4 Port</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPop3Port" runat="server" placeholder="Enter Pop3 Port" style="min-width:75%;"></asp:TextBox>                 
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Pop3 Port" ControlToValidate="txtPop3Port"></asp:RequiredFieldValidator>
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Smtp Port</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtSmtpPort" runat="server" placeholder="Enter Smtp Here" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Smtp Port" ControlToValidate="txtSmtpPort"></asp:RequiredFieldValidator>
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Enable SSl </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkEnableSSL" runat="server"  style="min-width:75%;"/>
                    
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Allow Delete </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkAllowDelete" runat="server"  style="min-width:75%;"/>
                    
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtGroup" runat="server" placeholder="Select Group" style="min-width:75%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>

            <li>
                <hr />
                <%--<asp:Button ID="addButton" runat="server" Text="Add" OnClick="btnsubmit_Click"/>
                <button id="btnsubmit" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add Mailbox</button>--%>
                
                <button id="btnsubmit" class="btn btn-primary btn-block btn-lg" runat="server" onserverclick="btnsubmit_Click"><i class="fa fa-pencil"></i> Add Mailbox</button>
            </li>
        </ul>
    
   
<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>
    $("#addButton").click(function (event) {
        event.preventDefault();
        if ($("#txtEmailId").val() != "" && $("#txtPassword").val() != "" && $("#ddlGroup option:selected").text() != "--- Please Select Group ---" && $("#ddlProtocol option:selected").text() != "--- Please Select Protocol ---" && $("#txtServer").val() != "" && $("#txtPop3Port").val() != "" && $("#txtSmtpPort").val() != "") {
            
            var addFormData = {};
            addFormData.emailID = $.trim($("[id*=txtEmailId]").val());
            addFormData.password = $.trim($("[id*=txtPassword]").val());
            addFormData.server = $.trim($("[id*=txtServer]").val());
            addFormData.pop3Port = $.trim($("[id*=txtPop3Port]").val());
            addFormData.smtpPort = $.trim($("[id*=txtSmtpPort]").val());
            addFormData.emailUsername = $.trim($("[id*=txtEmailUsername]").val());
            addFormData.groupId = $.trim($("[id*=ddlGroup] option:selected").val());
            addFormData.allowDelete = $('#chkAllowDelete').is(':checked');
            addFormData.protocol = $.trim($("[id*=ddlGroup] option:selected").val());
            //alert($('[id*=txtFooter1]').text());
            //alert($('[id*=txtFooter1]').i());
            //alert(encodeURIComponent($('[id*=txtFooter1]').text()));
            addFormData.footer = encodeURIComponent($('[id*=txtFooter1]').text());
            addFormData.enableSSL = $('#chkEnableSSL').is(':checked');
            
            $.ajax({
                type: "POST",
                url: "AddMailbox.aspx/AddMailbox",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "mailbox added successfully") {
                        //alert("available");
                    //if (msg.d == "Workcode added successfully") {
                        setTimeout(
                            function () {
                                window.location.href = "Mailboxes.aspx";
                            }, 0001);
                    }
                    else if (msg.d == "0")
                    {
                        alert("Error Occurred");
                    }
                    else {
                        alert(msg.d);

                        window.location.href = '../Login.aspx?Logout=Yes';

                    }
                },
                
                error: function(xhr, txtSmtpPort, error) {

                    console.log(xhr.data);
                    console.log(xhr.responseText);
                }
            });
            return false;
        }
        else {
            alert("Please enter all required fields (*) to add mailbox.");
            $("#errorMsg").text("Please enter all required fields (*) to add mailbox.");
        }
    })
    </script>
</asp:Content>