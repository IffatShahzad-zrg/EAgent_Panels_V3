<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="Escalation.aspx.vb" Inherits="EmailAgentInterface_Panels.Escalation" %>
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
                   Escalations
                </li>
            </ul>
        </div>
</asp:Content>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(escalationId) {
           
            var url = "ShowEscalations.aspx?escalationId=" + escalationId;
            $("#viewEscalationModalDiv").load(url, function () {

            })            
        }


        function reloadPage() {
            location.reload();
        }

        function btnAddClick() {
           
            var url = "AddEscalation.aspx";
            $("#addEscalationModalDiv").load(url, function () {

            })
            
        }
    </script>
    
    <%--<style>
            .gridViewCol {
                text-align: center;
                width: 50px;
                color: #ADC8DE;
            }
        </style>--%>

               
            <button id="btnAddEscalation" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Escalation
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvEscalation" AutoGenerateColumns="false" AllowPaging="true"  runat="server" PageSize="10"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvEscalation_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"  />
        <PagerStyle CssClass="pagination-ys" />
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50" />                     
        
        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("Id")%>);'
                                       href="#" title="View Escalation Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="MailboxEmailId" HeaderText="EmailId" />
            <asp:BoundField DataField="Duration" HeaderText="Duration" />
             <asp:BoundField DataField="EscalationLevel" HeaderText="Level" />
            <asp:BoundField DataField="Subject" HeaderText="Subject" />
             <asp:BoundField DataField="EscalationTo" HeaderText="To" />
             <asp:BoundField DataField="EscalationCC" HeaderText="CC" />
             <%--<asp:BoundField DataField="EscalationBody" HeaderText="Body" />--%>
            <asp:BoundField DataField="Status" HeaderText="Status" />
            
        </Columns>
    </asp:GridView>

    <%--setting detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Escalation Details</h4>
                        </div>
                        <div class="modal-body" id="viewEscalationModalDiv">                      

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
                            <h4 class="modal-title">Add Escalation</h4>
                        </div>
                        <div class="modal-body" id="addEscalationModalDiv">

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

