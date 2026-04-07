<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AllCases_Closed.aspx.vb" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master" Inherits="EmailAgentInterface_Panels.AllCases_Closed" %>
<%@ MasterType VirtualPath="~/Agent_Panel/AgentMasterPage.Master" %>
    
<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
    
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    All Cases
                </li>
                <li>
                    Closed
                </li>
            </ul>            
        </div>    
    
</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    
    <link href="../css/GridviewPagination.css" rel="stylesheet" />

    <asp:GridView ID="gvAllCases_Closed" AutoGenerateColumns="false" AllowPaging="true" 
        ShowHeaderWhenEmpty="True" EmptyDataText="No records Found"
        runat="server" OnPageIndexChanging="gvAllCases_Closed_PageIndexChanging" Font-Names="Arial"
        OnSelectedIndexChanged="gvAllCases_Closed_SelectedIndexChanged"
        AutoGenerateSelectButton="True" PageSize="16"
        OnRowDataBound="gvAllCases_Closed_RowDataBound" GridLines="Horizontal"
        CssClass="table table-hover table-responsive" style="border:1px solid lightgrey">
        <HeaderStyle CssClass="table table-bordered table-hover"/>
        <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
        <PagerStyle CssClass="pagination-ys" />
        <Columns>
           <asp:BoundField DataField="CaseId" HeaderText="CaseId" />            
            <asp:BoundField DataField="Channel" HeaderText="Channel" />
            <asp:BoundField DataField="cDate" HeaderText="CreatedDate" />
            <%--<asp:BoundField DataField="CaseId" HeaderText="CaseId" Visible="false" />--%>
            <asp:BoundField DataField="SenderName" HeaderText="SenderName" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Label ID="lblChannelIcon" runat="server"><i class="fa fa-comment"></i><span style="height: 7px;width: 7px;
  background-color: red;border-radius: 50%;display: inline-block;"></span></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Subject" HeaderText="Subject" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="WorkcodeDesc" HeaderText="Workcode" />
            <asp:BoundField DataField="ReferenceNumber" HeaderText="Reference#" />
            <asp:BoundField DataField="CurrentUserName" HeaderText="Current User" />
            <asp:BoundField DataField="OwnedByName" HeaderText="Owned By" />
            
        </Columns>
    </asp:GridView>
   
    <script>
     function anotherUserWorkingModal() {
         $('#UserWorkingModal').modal('show');
    }
         </script>
      <!-- Another user is working Modal -->
         <div class="modal fade" id="UserWorkingModal" role="dialog">
    <div class="modal-dialog">
    
      <!-- Modal content-->
      <div class="modal-content">
     
        <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
        <button type="button" class="close" data-dismiss="modal">&times;</button>
              <p>
              Someone else is working on this case kindly wait.
          </p>
           
        </div>
        <div class="modal-footer" style="background-color:white;border-top:none">
                          <%--<asp:Button OnClick="btnUserWorkingModal_Click" runat="server"  id="btnUserWorkingModal"  BackColor="#646769" class="btn btn-grey"  Text="Yes" style="border-radius:5px" />--%>
                 <input type="button"  data-dismiss="modal"   id="btnCancle"   class="btn btn-grey"  value="Ok" style="border-radius:5px;background-color:#646769" />

        </div>
      </div>
      
    </div>
  </div>

</asp:Content>