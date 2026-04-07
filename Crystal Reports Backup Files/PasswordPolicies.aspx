<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="PasswordPolicies.aspx.vb" Inherits="EmailAgentInterface_Panels.PasswordPolicies" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHead" runat="server">
</asp:Content>
<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Password Policies
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(ppId) {
           
            var url = "ShowPasswordPolicy.aspx?passwordpolicyId=" + ppId;
            $("#viewPasswordPolicyModalDiv").load(url, function () {

            })            
        }


        function reloadPage() {
            location.reload();
        }

        function btnAddClick() {
           
            var url = "AddPasswordPolicy.aspx";
            $("#addPasswordPolicyModalDiv").load(url, function () {

            })
            
        }
    </script>
    
  
               
            <button id="btnAddPasswordPolicy" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Policy
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvPasswordPolicy" AutoGenerateColumns="false" AllowPaging="true"  runat="server" PageSize="10"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvPasswordPolicy_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"  />
        <PagerStyle CssClass="pagination-ys" />
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50" />                     
        
        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("PasswordPolicyId")%>);'
                                       href="#" title="View Policy Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="PasswordPolicyName" HeaderText="Policy" />
            <asp:BoundField DataField="PasswordPolicyValue" HeaderText="Value" />
            
        </Columns>
    </asp:GridView>

    <%--setting detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Password Policy Details</h4>
                        </div>
                        <div class="modal-body" id="viewPasswordPolicyModalDiv">                      

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideViewModal" class="btn btn-primary button button4" onclick="reloadPage();" data-toggle="modal" data-target="#viewModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--setting detail view modal closes--%> 

    <%--add setting modal starts --%>
            <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add Password Policy</h4>
                        </div>
                        <div class="modal-body" id="addPasswordPolicyModalDiv">

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideAddModal" class="btn btn-primary button button4" data-toggle="modal" data-target="#addModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--add setting modal closes --%>
</asp:Content>

