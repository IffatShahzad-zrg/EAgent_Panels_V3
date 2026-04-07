<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Groups.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.Groups" %>


<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Groups
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(groupId) {
                       
            //var url = +workcode;
            //var url = "GetClientData?workcodeId=" + workcode;
            var url = "ShowGroups.aspx?groupId=" + groupId;
            $("#viewGroupModalDiv").load(url, function () {

            })            
        }


        function reloadPage() {
            location.reload();
        }

        function btnAddClick() {
            
            var url = "AddGroups.aspx";
            $("#addGroupModalDiv").load(url, function () {

            })
            
        }
    </script>
    
    <style>
            .gridViewCol {
                text-align: center;
                width: 50px;
                color: #ADC8DE;
            }
        </style>

               
            <button id="btnAddGroup" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add Group
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvGroups" AutoGenerateColumns="false" AllowPaging="true" runat="server" OnPageIndexChanging="gvGroups_PageIndexChanging"
        CssClass="table  table-bordered table-hover table-responsive" Font-Names="Arial" PageSize="10" OnRowDataBound="gvGroups_RowDataBound">
        <HeaderStyle CssClass="table table-bordered table-hover"/>
        <PagerStyle CssClass="pagination-ys" />
        <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>
                    <%--<a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick="btnViewClick('@item.client_id','@item.status')"
                                       href="#" title="View Workcode Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>--%>
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("GroupId")%>);'
                                       href="#" title="View Group Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="GroupName" HeaderText="Group" />
            <asp:BoundField DataField="Description" HeaderText="Description" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            
        </Columns>
    </asp:GridView>

    <%--group detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Group Details</h4>
                        </div>
                        <div class="modal-body" id="viewGroupModalDiv">                      

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideViewModal" class="btn btn-primary button button4" onclick="reloadPage();" data-toggle="modal" data-target="#viewModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--group detail view modal closes--%> 

     <%--  add group modal starts --%>
            <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add Group</h4>
                        </div>
                        <div class="modal-body" id="addGroupModalDiv">

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideAddModal" class="btn btn-primary button button4" data-toggle="modal" data-target="#addModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%-- add group modal closes --%>
</asp:Content>          
                    <%--gridClients.Column(format: @<a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick="btnViewClick('@item.client_id','@item.status')"
                                       href="#" title="View Client Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>,header:"View",style:"gridViewCol", columnName:"View"),     

                   
                        

         
        }

        else {
            if (ViewBag.response != null)
            { 
                    <div class="panel-footer">
                        <p>@ViewBag.response</p>
                    </div>
            }
        }--%>
