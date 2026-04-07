<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Mailbox.aspx.vb" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master" Inherits="EmailAgentInterface_Panels.Mailbox" %>
<asp:Content ID="contentLocal" ContentPlaceHolderID="cphLocalScripts" Runat="Server">
    </asp:Content>





<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>


        $(document).ready(function () {
            $(document).on("click", ".btnViewModal", function (e) {
                e.preventDefault();
                var mailboxId = $(this).data("mailboxid");
                var audio = document.getElementById('clickOk');

                if (audio && localStorage.getItem("audioEnabled") !== "false") {
                    audio.currentTime = 0;
                    audio.volume = 0.5;
                    audio.play().then(function () {
                        audio.onended = function () {
                            window.location.href = "ManagePriorities.aspx?mailboxId=" + mailboxId;
                        };
                    }).catch(function (err) {
                        console.log("Audio play failed:", err);
                        window.location.href = "ManagePriorities.aspx?mailboxId=" + mailboxId;
                    });
                } else {
                    window.location.href = "ManagePriorities.aspx?mailboxId=" + mailboxId;
                }
            });
        });


        
    </script>
    
    <style>
            .gridViewCol {
                text-align: center;
                width: 50px;
                color: #ADC8DE;
            }
        </style>
      <hr/>
    <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <asp:GridView ID="gvMailboxes" AutoGenerateColumns="false" AllowPaging="true"  runat="server" pagesize="20" OnRowDataBound="gvMailboxes_RowDataBound"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvMailboxes_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"/>
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100"/>
    
        <Columns>       
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                   
                    <%--<a id="btnViewModal" onclick='btnViewClick(<%#Eval("MailboxId")%>);'
                                       href="#" title="View Mailbox Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>--%>
                    <a class="btnViewModal" data-mailboxid='<%#Eval("MailboxId")%>' href="#" title="View Mailbox Details">
    <i class="fa fa-eye text-primary"></i>
</a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Channel" HeaderText="Channel" />
            <asp:BoundField DataField="EmailId" HeaderText="Mailbox ID" />                                                                       
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="CheckPriority" HeaderText="Check Priority" />
        </Columns>
    </asp:GridView>

    
</asp:Content>
