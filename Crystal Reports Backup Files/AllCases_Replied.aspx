<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AllCases_Replied.aspx.vb" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master" Inherits="EmailAgentInterface_Panels.AllCases_Replied" %>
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
                    Replied
                </li>
            </ul>
        </div>
</asp:Content>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <%--<div>
        <script src="../scripts/daterangepicker.jQuery.js"></script>
        <link href="../css/ui.daterangepicker.css" rel="stylesheet" />
      
        <script type="text/javascript">
            $(document).ready(function (){
                       
                if ($(window.parent.document).find('iframe').size()) {
                    var inframe = true;
                }
                $("[id$=txtDate]").daterangepicker(
                     {
                         text: 'My Range',
                         showOn: "both",
                         //beforeShow: customRange,
                         dateStart: '03/07/08',
                         dateEnd: 'Today',
                         dateFormat: "dd/M/yy",
                         firstDay: 1,
                         changeFirstDay: false,
                         datepickerOptions: {
                             changeMonth: true,
                             changeYear: true
                         },
                         onOpen: function () { if (inframe) { $(window.parent.document).find('iframe:eq(1)').width(700).height('35em'); alert('click'); } },
                         onClose: function () { if (inframe) { $(window.parent.document).find('iframe:eq(1)').width('100%').height('5em'); alert('inframe'); } }
                     });
            });
            
                        
        </script>
        <asp:Label ID="Label1" runat="server" Text="Change Date"></asp:Label>
        <input id="txtDate" type="text" runat="server"/>
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/>
    </div>--%>
    <link href="../css/GridviewPagination.css" rel="stylesheet" />

    <asp:GridView ID="gvAllCases_Replied" AutoGenerateColumns="False" AllowPaging="True" 
        runat="server" OnPageIndexChanging="gvAllCases_Replied_PageIndexChanging" Font-Names="Arial"
ShowHeaderWhenEmpty="True" EmptyDataText="No records Found" 
    OnSelectedIndexChanged="gvAllCases_Replied_SelectedIndexChanged"
        AutoGenerateSelectButton="True" PageSize="16"
        OnRowDataBound="gvAllCases_Replied_RowDataBound" GridLines="Horizontal"
            CssClass="table table-hover table-responsive table-condensed" style="border:1px solid lightgrey">
        <HeaderStyle CssClass="table table-bordered table-hover" />
        <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="50"/>
        <PagerStyle CssClass="pagination-ys" />
        <Columns>
           <asp:BoundField DataField="CaseId" ItemStyle-Width="0%"/>
            <asp:BoundField DataField="Channel" ItemStyle-Width="0%"/>
            <asp:BoundField DataField="rDate" HeaderText="RepliedDate" ItemStyle-Width="5%"/>
            <asp:BoundField DataField="cDate" HeaderText="CreatedDate"  ItemStyle-Width="20%"/>
            <%--<asp:BoundField DataField="CaseId" HeaderText="CaseId" Visible="false" />--%>
            <asp:BoundField DataField="SenderName" HeaderText="SenderName"  ItemStyle-Width="5%"/>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Label ID="lblChannelIcon" runat="server"><i class="fa fa-comment"></i><span style="height: 7px;width: 7px;
  background-color: red;border-radius: 50%;display: inline-block;"></span></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Subject" HeaderText="Subject"  ItemStyle-Width="25%"/>
            <asp:BoundField DataField="Status" HeaderText="Status"  ItemStyle-Width="10%"/>
            <asp:BoundField DataField="WorkcodeDesc" HeaderText="Workcode"  ItemStyle-Width="10%"/>
            <asp:BoundField DataField="ReferenceNumber" HeaderText="Reference#"  ItemStyle-Width="5%"/>
            <asp:BoundField DataField="CurrentUserName" HeaderText="Current User"  ItemStyle-Width="10%"/>
            <asp:BoundField DataField="OwnedByName" HeaderText="Owned By"  ItemStyle-Width="10%"/>
            
        </Columns>
    </asp:GridView>
     <script>
     function anotherUserWorkingModal() {
         $('#UserWorkingModal').modal('show');
     }

     function reloadIfWorking()
     {
         location.reload();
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
                 <input type="button"  data-dismiss="modal" id="btnCancle"   class="btn btn-grey"  value="Ok" style="border-radius:5px;background-color:#646769" />

        </div>
      </div>
      
    </div>
  </div>

        <!--Edit by sidra close-->
</asp:Content>