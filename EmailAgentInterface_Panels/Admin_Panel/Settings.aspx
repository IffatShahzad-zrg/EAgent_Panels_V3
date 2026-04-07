<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Settings.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.Settings" %>



<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <button id="btnAdd" type="button" data-toggle="modal" data-target="#addModal" class="btn btn-default button button4">
        Add New
    </button>
    <br /><hr />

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
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Label ID="SettingId" runat="server" Text='<%#Eval("SettingId") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Setting">
                <ItemTemplate>
                    <asp:Label ID="lbl_Name" runat="server" Text='<%#Eval("SettingName") %>'></asp:Label>
                </ItemTemplate>

            </asp:TemplateField>
            <asp:TemplateField HeaderText="Value">
                <ItemTemplate>
                    <asp:Label ID="lbl_Value" runat="server" Text='<%#Eval("SettingValue") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txt_Value" runat="server" Text='<%#Eval("SettingValue") %>' Style="width: 100%;"></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Description">
                <ItemTemplate>
                    <asp:Label ID="lbl_Desc" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txt_Desc" runat="server" Text='<%#Eval("Description") %>' Style="width: 100%;"></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <div class="modal fade" id="addModal" role="dialog" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header" style="border-bottom: none;">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h2 class="modal-title">Add</h2>
                </div>
                <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                    <ul class="list-group">

                        <li class="list-group-item">
                            <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Name</label>
                            <div class="list-group-item-text">
                                <asp:TextBox ID="txtSettingName" runat="server" placeholder="Enter Setting Name" Style="width: 100%;"></asp:TextBox>
                                <br />
                                <asp:RegularExpressionValidator ID="REVSettingName" runat="server" ControlToValidate="txtSettingName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                            </div>
                        </li>

                        <li class="list-group-item">
                            <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Value</label>
                            <div class="list-group-item-text">
                                <asp:TextBox ID="txtSettingValue" runat="server" placeholder="Enter Setting Value" Style="width: 100%;" TextMode="MultiLine" ></asp:TextBox>
                            </div>
                        </li>
                        <li class="list-group-item">
                            <label class="list-group-item-heading">Description</label>
                            <div class="list-group-item-text">
                                <asp:TextBox ID="txtSettingDesc" runat="server" placeholder="Enter Setting Description" Style="width: 100%;" TextMode="MultiLine" ></asp:TextBox>
                            </div>
                        </li>
                    </ul>
                </div>
                <div class="modal-footer" style="border-top: none">
                    <asp:Button OnClick="btnAddSetting_Click" UseSubmitBehavior="false" runat="server"  class="AddBtn" CausesValidation="False" ID="btnAddSetting" Text="Add" />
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
                     
                    

                  
                                                                                                                 