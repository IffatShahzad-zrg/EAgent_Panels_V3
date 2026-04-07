<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="Escalation.aspx.vb" Inherits="EmailAgentInterface_Panels.Escalation" %>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="server">
              <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <button id="btnAdd" type="button" data-toggle="modal" data-target="#addModal" class="btn btn-default button button4">Add New</button>
    <br />
    <hr /> 
       <table style="float: right;">
        <tr>
            <td>
                <asp:TextBox ID="txtSearch" Placeholder="Search" runat="server" Style="border-radius: 17px 21px; margin-right: 20px;"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            </td>
        </tr>
    </table>

        <br />
    <hr />


     <asp:GridView ID="gv" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="20"
        CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gv_PageIndexChanging"
        OnRowEditing="gv_RowEditing" OnRowUpdating="gv_RowUpdating" OnRowCancelingEdit="gv_RowCancelingEdit" OnRowDataBound="gv_RowDataBound" DataKeyNames="Id">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial" />
        <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100" />

        <Columns>
            <asp:TemplateField>

                <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit"><i class="fa fa-pencil"></i></asp:LinkButton>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update"><i class="fa fa-save"></i></asp:LinkButton>
                    <asp:LinkButton ID="btnCancel" runat="server" CommandName="Cancel">&nbsp;&nbsp;&nbsp;<i class="fa fa-remove"></i></asp:LinkButton>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="PriorityTextId" Visible="false">
                <ItemTemplate>
                    <asp:Label ID="lblesId" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="Escalation for Mailbox">
                      <ItemTemplate>
                <asp:Label ID="mailbox" runat="server" Text='<%#Eval("MailboxName") %>'></asp:Label>
            </ItemTemplate>
                 </asp:TemplateField>
            <asp:TemplateField HeaderText="Duration">
            <ItemTemplate>
                <asp:Label ID="duration" runat="server" Text='<%#Eval("Duration") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtduration" runat="server" Text='<%# Eval("Duration") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

                <asp:TemplateField HeaderText="Escalation Level">
            <ItemTemplate>
                <asp:Label ID="eslevel" runat="server" Text='<%#Eval("EscalationLevel") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txteslevel" runat="server" Text='<%# Eval("EscalationLevel") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

             <asp:TemplateField HeaderText="Subject">
            <ItemTemplate>
                <asp:Label ID="subject" runat="server" Text='<%#Eval("Subject") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtsubject" runat="server" Text='<%# Eval("Subject") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

                  <asp:TemplateField HeaderText="Escalation To">
            <ItemTemplate>
                <asp:Label ID="esto" runat="server" Text='<%#Eval("EscalationTo") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtesto" runat="server" Text='<%# Eval("EscalationTo") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>    

            <asp:TemplateField HeaderText="Escalation CC">
            <ItemTemplate>
                <asp:Label ID="escc" runat="server" Text='<%#Eval("EscalationCC") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtescc" runat="server" Text='<%# Eval("EscalationCC") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>  

        <asp:TemplateField HeaderText="Active">
        <ItemTemplate>
            <asp:CheckBox ID="chkActive" runat="server" Enabled="false" 
            Checked='<%# If(Eval("Status") Is DBNull.Value, False, Convert.ToBoolean(Eval("Status"))) %>' />
        </ItemTemplate>
        <EditItemTemplate>
            <asp:CheckBox ID="chk_Active" runat="server" 
            Checked='<%# If(Eval("Status") Is DBNull.Value, False, Convert.ToBoolean(Eval("Status"))) %>' />
        </EditItemTemplate>
        </asp:TemplateField>


        </Columns>

    </asp:GridView>



        <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">× </button>
                    <h4 class="modal-title">Add</h4>
                </div>
                <div class="modal-body" id="addModalDiv">
                    <ul class="list-group">

               <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Select Mailbox</label>
                <div class="list-group-item-text">
                <asp:DropDownList ID="ddlmailbox" AutoPostBack="false" runat="server">
                    <asp:ListItem Text="--- Please Select Mailbox ---" Value="0" />
                </asp:DropDownList>
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Duration (In Hours)</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="duration" runat="server" placeholder="Enter Duration in Hours" style="width:100%;"></asp:TextBox>
                </div>
            </li>
            
             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Escalation Level</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="esLevel" runat="server" placeholder="Enter Escalation Level" style="width:100%;"></asp:TextBox>
                </div>
            </li>
             
               <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Subject</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="subject" runat="server" placeholder="Enter Subject" style="width:100%;"></asp:TextBox>
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Escalation To</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="esTo" runat="server" placeholder="Enter Escalation To" style="width:100%;"></asp:TextBox>
                </div>
            </li>
                            
              <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Escalation CC</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="ecCC" runat="server" placeholder="Enter Escalation CC" style="width:100%;"></asp:TextBox>
                </div>
            </li>

         <%--    <li class="list-group-item">
                <label class="list-group-item-heading"> Active </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkActive" runat="server"/>                                        
                </div>
            </li> --%>


        </ul>
                </div>
                 <div class="modal-footer" style="border-top: none">
                    <asp:Button OnClick="btnAddEscalation_Click" UseSubmitBehavior="false" runat="server"  class="AddBtn" CausesValidation="False" ID="btnAddEscalation" Text="Add" />
                </div>
            </div>
        </div>
    </div>
    <script src="../scripts/audio-control.js"></script>
    <script>
        $("#btnAdd").click(function () {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
        })
    </script>
</asp:Content>
