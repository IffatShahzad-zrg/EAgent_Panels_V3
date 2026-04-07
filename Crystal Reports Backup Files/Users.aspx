<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Users.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.Users" %>
    
<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Users
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script type="text/javascript">

        $(document).ready(function () {           
            var _loginUserRole = document.getElementById('<%= loginUserRole.ClientID %>').value;

            if (_loginUserRole == "Checker") {
                $('#btnAddUser').prop('disabled', true);
            }
        });

            function btnViewClick(userId) {
                var url = "ShowUser.aspx?userId=" + userId;
                $("#viewUserModalDiv").load(url, function () {

                })
            }

            function btnAddClick() {
                var url = "AddUser.aspx";
                $("#addUserModalDiv").load(url, function () {

                })
            }

            function reloadPage()
            {
                location.reload();
            }
        </script>

     
    <button id="btnAddUser" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 col-md-12 col-sm-12 col-xs-12 button button4">
                Add User
            </button>
            <br/> <hr />
     <table  style="float:right;"><tr><td><asp:TextBox ID="txtUserName" Placeholder="Search by Username" runat="server" style=" border-radius:17px 21px; margin-right:20px;"></asp:TextBox></td>
         
    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/></td>
         </tr>
         </table>
    <br />
          <hr/>
    <asp:GridView ID="gvUsers" AutoGenerateColumns="false" AllowPaging="true" runat="server" OnPageIndexChanging="gvUsers_PageIndexChanging"
        CssClass="table  table-bordered table-hover table-responsive" Font-Names="Arial" PageSize="10" OnRowDataBound="gvUsers_RowDataBound">
        <HeaderStyle CssClass="table table-bordered table-hover"/>
        <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
        <PagerStyle CssClass="pagination-ys" />

        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>        
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("UserId")%>);'
                                       href="#" title="View User Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="UserName" HeaderText="User Name" />
            <asp:BoundField DataField="RoleTitle" HeaderText="Role" />            
            <asp:BoundField DataField="GroupName" HeaderText="Group" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="Approved" HeaderText="Approved" />
        </Columns>
    </asp:GridView>

    <%--user detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">User Details</h4>
                        </div>
                        <div class="modal-body" id="viewUserModalDiv">                      

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideViewModal" class="btn btn-primary button button4" onclick="reloadPage();" data-toggle="modal" data-target="#viewModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--user detail view modal closes--%> 

     <%--  add user modal starts --%>
            <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add User</h4>
                        </div>
                        <div class="modal-body" id="addUserModalDiv">

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideAddModal" class="btn btn-primary button button4" data-toggle="modal" data-target="#addModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
    <input type="hidden" id="loginUserRole" runat="server"/>
            <%-- add user modal closes --%>
</asp:Content>
