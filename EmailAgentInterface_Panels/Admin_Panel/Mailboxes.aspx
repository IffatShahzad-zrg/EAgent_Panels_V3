<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Mailboxes.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.Mailboxes" %>




<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(mailboxId) {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
                setTimeout(function () {
                    var url = "ShowMailbox.aspx?mailboxId=" + mailboxId;

                    window.location.href = url;
                }, 500)
            } else {
                var url = "ShowMailbox.aspx?mailboxId=" + mailboxId;

                window.location.href = url;
            }
            
       
        }


        

        function btnAddClick() {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
                setTimeout(function () {
                    var url = "AddMailbox.aspx";
                    window.location.href = url;
                }, 500)
            }
            else {
                var url = "AddMailbox.aspx";
                window.location.href = url;
            }
           
        }
    </script>
    
    <style>
            .gridViewCol {
                text-align: center;
                width: 50px;
                color: #ADC8DE;
            }
        </style>

     <button id="btnAddMailbox" type="button" onclick="btnAddClick()"
                    class="btn btn-default col-lg-12 button button4">
                Add New Mailbox
            </button>
            <br/>            <br/>            <hr/>
    <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <asp:GridView ID="gvMailboxes" AutoGenerateColumns="false" AllowPaging="true"  runat="server" pagesize="20" OnRowDataBound="gvMailboxes_RowDataBound"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvMailboxes_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"/>
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100"/>

        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                   
                    <a id="btnViewModal" onclick='btnViewClick(<%#Eval("MailboxId")%>);'
                                       href="#" title="View Mailbox Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Channel" HeaderText="Channel" />
            <asp:BoundField DataField="EmailId" HeaderText="Mailbox ID" />
            <asp:BoundField DataField="IncomingServer" HeaderText="Incoming Server" />
            <asp:BoundField DataField="OutgoingServer" HeaderText="Outgoing Server" />
            <asp:BoundField DataField="GroupName" HeaderText="Group" />                                                                                          
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="IsFetchingAllowed" HeaderText="Fetching Allowed" />
        </Columns>
    </asp:GridView>

    
</asp:Content>
