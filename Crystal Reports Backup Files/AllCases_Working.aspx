<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AllCases_Working.aspx.vb" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master" Inherits="EmailAgentInterface_Panels.AllCases_Working" %>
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
                    Pending
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <asp:GridView ID="gvAllCases_Working" AutoGenerateColumns="false" AllowPaging="true" runat="server" OnPageIndexChanging="gvAllCases_Working_PageIndexChanging"
    OnSelectedIndexChanged="gvAllCases_Working_SelectedIndexChanged"
ShowHeaderWhenEmpty="True" EmptyDataText="No records Found"
        AutoGenerateSelectButton="True" Font-Names="Arial"
        OnRowDataBound="gvAllCases_Working_RowDataBound" GridLines="Horizontal" PageSize="16"
            CssClass="table table-hover table-responsive" style="auto;border:1px solid lightgrey">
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
            <asp:BoundField DataField="NewMsgArrived" HeaderText="New Message Arrived" />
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
      <%--  <div class="modal-header" style="border-bottom:none;">
          <button type="button" class="close" data-dismiss="modal">&times;</button>
          <h2 class="modal-title" style="font-weight:600">Share your thoughts</h2>
        </div>--%>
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

        <!--Edit by sidra close-->
</asp:Content>