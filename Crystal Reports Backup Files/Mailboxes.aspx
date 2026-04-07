<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Mailboxes.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.Mailboxes" %>

<%--<asp:Content ID="contentNavBar" ContentPlaceHolderID="cphNavBar" Runat="Server">
     <ul class="nav nav-list">

        <li>
            <a href="Users.aspx">
                <i class="menu-icon fa fa-building-o"></i>
                <span class="menu-text">Users</span>
            </a>

            <b class="arrow"></b>

        </li>
        <li>
            <a href="Groups.aspx">
                <i class="menu-icon fa fa-tag"></i>
                <span class="menu-text">Groups </span>
            </a>

            <b class="arrow"></b>


        </li>
        <li>
            <a href="WorkCodes.aspx">
                <i class="menu-icon fa fa-tags"></i>
                <span class="menu-text">Workcodes</span>
            </a>

            <b class="arrow"></b>
        </li>
         <li class="active">
            <a href="Mailboxes.aspx">
                <i class="menu-icon fa fa-mail-reply-all"></i>
                <span class="menu-text">Mailboxes</span>
            </a>

            <b class="arrow"></b>
        </li>
        <li>
            <a href="QuickReplies.aspx">
                <i class="menu-icon fa fa-reply"></i>
                <span class="menu-text">Quick Replies </span>
            </a>

            <b class="arrow"></b>
        </li>
         <li>
            <a href="Settings.aspx">
                <i class="menu-icon fa fa-cogs"></i>
                <span class="menu-text">Settings</span>
            </a>

            <b class="arrow"></b>
        </li>
        
    </ul>
</asp:Content>--%>
    
<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Mailboxes
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(mailboxId) {
           
            var url = "ShowMailbox.aspx?mailboxId=" + mailboxId;
            
            window.location.href = url;

            //$("#viewMailboxModalDiv").load(url, function () {

            //})            
        }


        function reloadPage() {
            location.reload();
        }

        function btnAddClick() {
           
            var url = "AddMailbox.aspx";
            window.location.href = url;
           
        }
    </script>
    
    <style>
            .gridViewCol {
                text-align: center;
                width: 50px;
                color: #ADC8DE;
            }
        </style>

               
           <%-- <button id="btnAddMailbox" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Mailbox
            </button>--%>
     <button id="btnAddMailbox" type="button" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Mailbox
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvMailboxes" AutoGenerateColumns="false" AllowPaging="true"  runat="server" PageSize="10" OnRowDataBound="gvMailboxes_RowDataBound"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvMailboxes_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"/>
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
        <PagerStyle CssClass="pagination-ys" />
        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <%--<a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("MailboxId")%>);'
                                       href="#" title="View Mailbox Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>--%>
                    <a id="btnViewModal" onclick='btnViewClick(<%#Eval("MailboxId")%>);'
                                       href="#" title="View Mailbox Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="EmailId" HeaderText="Mailbox ID" />
            <asp:BoundField DataField="Server" HeaderText="Mailbox Server" />
            <asp:BoundField DataField="GroupName" HeaderText="Group" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            
        </Columns>
    </asp:GridView>

    <%--mailbox detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Mailbox Details</h4>
                        </div>
                        <div class="modal-body" id="viewMailboxModalDiv">                      

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideViewModal" class="btn btn-primary button button4" onclick="reloadPage();" data-toggle="modal" data-target="#viewModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--mailbox detail view modal closes--%> 

    <%--add mailbox modal starts --%>
            <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add Mailbox</h4>
                        </div>
                        <div class="modal-body" id="addMailboxModalDiv">

                        </div>
                        <div class="modal-footer">
                            <button type="button" id="btnHideAddModal" class="btn btn-primary button button4" data-toggle="modal" data-target="#addModal">
                                OK
                            </button>
                        </div>
                    </div>
                </div>
            </div>
            <%--add mailbox modal closes --%>
</asp:Content>
