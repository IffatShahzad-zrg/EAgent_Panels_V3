<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="WorkCodeSubCategory.aspx.vb" Inherits="EmailAgentInterface_Panels.WorkCodeSubCategory" %>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="server">
        <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
           <link href="../css/GridviewPagination.css" rel="stylesheet" />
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
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Label ID="SubCategoryId" runat="server" Text='<%#Eval("SubCategoryId") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SubCategory Name">
                <ItemTemplate>
                    <asp:Label ID="SubCategoryName" runat="server" Text='<%# Eval("SubCategoryName") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtSubCategoryName" runat="server" Text='<%# Eval("SubCategoryName") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

             <asp:TemplateField HeaderText="Group">
                <ItemTemplate>
                    <asp:Label ID="lbl_Group" runat="server" Text='<%#Eval("groupname") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Mailboxes">
                <ItemTemplate>
                    <asp:Label ID="lbl_WorkcodeCategory" runat="server" Text='<%#Eval("EmailId") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

                    <asp:TemplateField HeaderText="Category">
                <ItemTemplate>
                    <asp:Label ID="Category" runat="server" Text='<%#Eval("CategoryName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>


            <asp:TemplateField HeaderText="Active">
                <ItemTemplate>
                    <asp:CheckBox ID="chkActive" runat="server" Enabled="false" Checked='<%#Eval("Status") %>'/> 
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox ID="chk_Active" runat="server" Checked='<%#Eval("Status") %>'/> 
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>

    </asp:GridView>
    
    
    <br />
    <hr /> 

    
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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> WorkCodes SubCategories</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtWorkcodeSubCategory" runat="server" placeholder="Enter WorkCode SubCategory" style="width:100%;"></asp:TextBox>
                   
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

              <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Select Category</label>
                <div class="list-group-item-text">
                <asp:DropDownList ID="ddlcategory" AutoPostBack="false" runat="server">
                    <asp:ListItem Text="--- Please Select Category ---" Value="0" />
                </asp:DropDownList>
                </div>
            </li>

        </ul>
                </div>
                 <div class="modal-footer" style="border-top: none">
                     <asp:Button OnClick="btnAddSubCategory_Click" UseSubmitBehavior="false" runat="server"  class="AddBtn" CausesValidation="False" ID="btnAddSubCategory" Text="Add" />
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
