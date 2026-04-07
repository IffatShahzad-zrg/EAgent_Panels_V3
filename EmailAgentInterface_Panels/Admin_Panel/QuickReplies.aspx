<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="QuickReplies.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.QuickReplies" %>



<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
     <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <script>

        function btnViewClick(replyId) {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
                setTimeout(function () {
                    var url = "ShowQuickReply.aspx?replyId=" + replyId;
                    window.location.href = url;
                }, 500)
            } else {
                var url = "ShowQuickReply.aspx?replyId=" + replyId;
                window.location.href = url;
            }
            
        }


        function btnAddClick() {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.play();
                setTimeout(function () {
                    var url = "AddQuickReply.aspx";
                    window.location.href = url;
                }, 500)
            } else {
                var url = "AddQuickReply.aspx";
                window.location.href = url;
            }

        }
    </script>
  
               
            <button id="btnAddQuickReply" type="button" onclick="btnAddClick()" class="btn btn-default col-lg-12 button button4">
                Add New Quick Reply
            </button>
            <br/>            <br/>            <hr/>
    <asp:GridView ID="gvReplies" AutoGenerateColumns="false" AllowPaging="true"  runat="server" pagesize="20"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvReplies_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"/>
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100"/>

        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <a id="btnViewModal" onclick='btnViewClick(<%#Eval("ReplyId")%>);'
                                       href="#" title="View Reply Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ReplyText" HeaderText="Quick Reply" />
            <asp:BoundField DataField="EmailId" HeaderText="Mailbox" />
            <asp:BoundField DataField="GroupName" HeaderText="Group" />
        </Columns>
    </asp:GridView>

  
</asp:Content>
