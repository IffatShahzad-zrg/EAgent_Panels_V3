<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="PasswordPolicies.aspx.vb" Inherits="EmailAgentInterface_Panels.PasswordPolicies" %>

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
                    <asp:Label ID="lblppId" runat="server" Text='<%# Eval("PasswordPolicyId") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="Password Policy Name">
                      <ItemTemplate>
                <asp:Label ID="ppName" runat="server" Text='<%#Eval("PasswordPolicyName") %>'></asp:Label>
            </ItemTemplate>
                 </asp:TemplateField>
            <asp:TemplateField HeaderText="Password Policy Value">
            <ItemTemplate>
                <asp:Label ID="ppValue" runat="server" Text='<%#Eval("PasswordPolicyValue") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtppValue" runat="server" Text='<%# Eval("PasswordPolicyValue") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

                <asp:TemplateField HeaderText="Description">
            <ItemTemplate>
                <asp:Label ID="ppDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtppDescription" runat="server" Text='<%# Eval("Description") %>'></asp:TextBox>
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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Name</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="policyname" runat="server" placeholder="Enter Policy Name" style="width:100%;"></asp:TextBox>
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Value</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="value" runat="server" placeholder="Enter Value" style="width:100%;"></asp:TextBox>
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>Description</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="description" runat="server" placeholder="Enter Description" style="min-width:75%;" TextMode="MultiLine" Height="250px"></asp:TextBox>
                  
                </div>
            </li>

        </ul>
                </div>
                 <div class="modal-footer" style="border-top: none">
                    <asp:Button OnClick="btnAddPassPolicy_Click" UseSubmitBehavior="false" runat="server"  class="AddBtn" CausesValidation="False" ID="btnAddPassPolicy" Text="Add" />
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
