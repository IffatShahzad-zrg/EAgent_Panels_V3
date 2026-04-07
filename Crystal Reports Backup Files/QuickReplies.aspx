<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="QuickReplies.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.QuickReplies" %>

    
<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Quick Replies
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(replyId) {
           
            var url = "ShowQuickReply.aspx?replyId=" + replyId;
            $("#viewQuickReplyModalDiv").load(url, function () {

            })            
        }


        function reloadPage() {
            location.reload();
        }

        function btnAddClick() {
           
            var url = "AddQuickReply.aspx";
            $("#addQuickReplyModalDiv").load(url, function () {

            })
            
        }
    </script>
  
               
            <button id="btnAddQuickReply" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Quick Reply
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvReplies" AutoGenerateColumns="false" AllowPaging="true"  runat="server" PageSize="10"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvReplies_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"/>
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
           <PagerStyle CssClass="pagination-ys" />
        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("ReplyId")%>);'
                                       href="#" title="View Reply Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ReplyText" HeaderText="Quick Reply" />
            <asp:BoundField DataField="GroupName" HeaderText="Group" />
        </Columns>
    </asp:GridView>

    <%--reply detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Quick Reply Details</h4>
                        </div>
                        <div class="modal-body" id="viewQuickReplyModalDiv">                      

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideViewModal" class="btn btn-primary button button4" onclick="reloadPage();" data-toggle="modal" data-target="#viewModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--reply detail view modal closes--%> 

    <%--add reply modal starts --%>
            <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add Quick Reply</h4>
                        </div>
                        <div class="modal-body" id="addQuickReplyModalDiv">

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideAddModal" class="btn btn-primary button button4" data-toggle="modal" data-target="#addModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--add reply modal closes --%>
</asp:Content>
