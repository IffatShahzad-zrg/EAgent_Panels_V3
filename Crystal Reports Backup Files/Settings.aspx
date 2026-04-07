<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Settings.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.Settings" %>


<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Settings
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(settingId) {
           
            var url = "ShowSetting.aspx?settingId=" + settingId;
            $("#viewSettingModalDiv").load(url, function () {

            })            
        }


        function reloadPage() {
            location.reload();
        }

        function btnAddClick() {
           
            var url = "AddSetting.aspx";
            $("#addSettingModalDiv").load(url, function () {

            })
            
        }
    </script>
               
            <button id="btnAddSetting" type="button" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Setting
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvSettings" AutoGenerateColumns="false" AllowPaging="true"  runat="server" PageSize="10"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvSettings_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"  />
        <PagerStyle CssClass="pagination-ys" />
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50" />                     
        
        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("SettingId")%>);'
                                       href="#" title="View Setting Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="SettingName" HeaderText="Setting" />
            <asp:BoundField DataField="SettingValue" HeaderText="Value" />
            
        </Columns>
    </asp:GridView>

    <%--setting detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Setting Details</h4>
                        </div>
                        <div class="modal-body" id="viewSettingModalDiv">                      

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
                            <h4 class="modal-title">Add Setting</h4>
                        </div>
                        <div class="modal-body" id="addSettingModalDiv">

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
