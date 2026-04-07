<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ServiceLog.aspx.vb" Inherits="EmailAgentInterface_Panels.ServiceLog" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master"%>
<%@ MasterType VirtualPath="~/Agent_Panel/AgentMasterPage.Master" %>

    <asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Service Log
                </li>                
            </ul>
        </div>   
</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <asp:GridView ID="gvServiceLog" AutoGenerateColumns="false" AllowPaging="true" runat="server"
         OnPageIndexChanging="gvServiceLog_PageIndexChanging" Font-Names="Arial"
        ShowHeaderWhenEmpty="True" EmptyDataText="No records Found"
        GridLines="Horizontal" PageSize="16"
        CssClass="table table-hover table-responsive" style="border:1px solid lightgrey">
        <HeaderStyle CssClass="table table-bordered table-hover"/>
        <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
        <PagerStyle CssClass="pagination-ys" />
        <Columns>          
            <asp:BoundField DataField="LogTime" HeaderText="Log Time" />
            <asp:BoundField DataField="ModuleName" HeaderText="Module Name" />
            <asp:BoundField DataField="ProcedureName" HeaderText="Procedure Name" />            
            <asp:BoundField DataField="LogText" HeaderText="Text" />
        </Columns>
    </asp:GridView>
</asp:Content>
