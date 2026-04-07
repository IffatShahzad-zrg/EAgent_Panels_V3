 <%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="PriorityText.aspx.vb" Inherits="EmailAgentInterface_Panels.PriorityText" %>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
      <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <button id="btnAdd" type="button" data-toggle="modal" data-target="#addModal" class="btn btn-default button button4">Add Key Text</button>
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
        OnRowEditing="gv_RowEditing" OnRowUpdating="gv_RowUpdating" OnRowCancelingEdit="gv_RowCancelingEdit" OnRowDataBound="gv_RowDataBound">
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
                        <asp:Label ID="lblPriorityTextId" runat="server" Text='<%# Eval("PriorityTextId") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Key Text">
                <ItemTemplate>
                    <asp:Label ID="KeyText" runat="server" Text='<%#Eval("KeyText") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtKeyText" runat="server" Text='<%# Eval("KeyText") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
                <asp:TemplateField HeaderText="Priority Level">
                    <ItemTemplate>
                        <asp:Label ID="PriorityLevel" runat="server" Text='<%# Eval("PriorityLevel") %>'></asp:Label>
                    </ItemTemplate>
                              <EditItemTemplate>
                    <asp:DropDownList ID="ddl_Priority" AutoPostBack="false" runat="server" Style="width: 100%;" SelectedValue='<%#Eval("PriorityLevel") %>'>
                        <asp:ListItem Text="--- Please Select Priority ---" Value="0" />
                        <asp:ListItem Text="1" Value="1" />
                        <asp:ListItem Text="2" Value="2" />
                        <asp:ListItem Text="3" Value="3" />
                        <asp:ListItem Text="4" Value="4" />
                        <asp:ListItem Text="5" Value="5" />
                        <asp:ListItem Text="6" Value="6" />
                        <asp:ListItem Text="7" Value="7" />
                        <asp:ListItem Text="8" Value="8" />
                        <asp:ListItem Text="9" Value="9" />
                    </asp:DropDownList>
                </EditItemTemplate>
                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Active">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkActive" runat="server" Enabled="false" Checked='<%#Eval("Status") %>'/> 
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:CheckBox ID="chk_Active" runat="server" Checked='<%#Eval("Status") %>'/> 
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Mailboxes">
                    <ItemTemplate>
                        <asp:Label ID="lbl_WorkcodeCategory" runat="server" Text='<%#Eval("EmailId") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Group">
                    <ItemTemplate>
                        <asp:Label ID="GroupId" runat="server" Text='<%#Eval("GroupName") %>'></asp:Label>
                    </ItemTemplate>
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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Key Text</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtKey" runat="server" placeholder="Enter KeyText" style="width:100%;"></asp:TextBox>
                   
                </div>
            </li>
            
                <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Priority</label>
                <div class="list-group-item-text">
                    
                    <asp:DropDownList ID="ddlPriority" AutoPostBack="false" runat="server">
                        <asp:ListItem Text="--- Please Select Priority ---" Value="0" />
                        <asp:ListItem Text="1" Value="1" />
                        <asp:ListItem Text="2" Value="2" />
                        <asp:ListItem Text="3" Value="3" />
                        <asp:ListItem Text="4" Value="4" />
                        <asp:ListItem Text="5" Value="5" />
                        <asp:ListItem Text="6" Value="6" />
                        <asp:ListItem Text="7" Value="7" />
                        <asp:ListItem Text="8" Value="8" />
                        <asp:ListItem Text="9" Value="9" />
                    </asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"> Active </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkActive" runat="server"/>                                        
                </div>
            </li> 
                         
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Select Mailboxes</label>
                <div class="list-group-item-text">
                <asp:DropDownList ID="ddlmailboxes" AutoPostBack="false" runat="server">
                    <asp:ListItem Text="--- Please Select Mailbox ---" Value="0" />
                </asp:DropDownList>
                </div>
            </li>


        </ul>
                </div>
                 <div class="modal-footer" style="border-top: none">
                 <asp:Button OnClick="btnAddKey_Click" UseSubmitBehavior="false" runat="server"  class="AddBtn" CausesValidation="False" ID="btnAddKey" Text="Add" />
                </div>
            </div>
        </div>
    </div>
          <script src="../scripts/audio-control.js"></script>

     <script>
        $("#btnAdd").click(function () {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
            }
        })
        </script>
</asp:Content>
