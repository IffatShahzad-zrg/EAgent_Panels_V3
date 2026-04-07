<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="CasesList.aspx.vb" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master" Inherits="EmailAgentInterface_Panels.CasesList" %>
<%@ MasterType VirtualPath="~/Supervisor_Panel/SuperMasterPage.Master" %>




<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="Server">
    
<small style="float:right;vertical-align:middle;"><span class="text-success" style="font-weight: 500; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>
    <input type="hidden" id="hdnIsPostBack" value="false" runat="server" />
   <%-- <link href="../css/CasesList.css" rel="stylesheet" />--%>

     <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <asp:GridView ID="gv" AutoGenerateColumns="false" AllowPaging="true" Font-Names="Arial"
        runat="server"  OnPageIndexChanging="gv_PageIndexChanging"
        ShowHeaderWhenEmpty="True" EmptyDataText="No records Found"
        CssClass="table table-hover table-responsive" style="border:1px solid lightgrey"
        OnSelectedIndexChanged="gv_SelectedIndexChanged"
        AutoGenerateSelectButton="True" pagesize="20"
        OnRowDataBound="gv_RowDataBound" GridLines="Horizontal"> 
        <HeaderStyle CssClass="table table-bordered table-hover"/>
        <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100"/>

        <Columns>           
            <asp:BoundField DataField="CaseId" HeaderText="CaseId" />            
            <asp:BoundField DataField="Channel" HeaderText="Channel" />
            <asp:BoundField DataField="cDate" HeaderText="Last Transaction" />
            <asp:BoundField DataField="Type" HeaderText="Type" />
            <asp:TemplateField>
                <HeaderTemplate>
                    Mode
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblTypeIcon" runat="server"><span style="color: red;"><i class="fa fa-arrow-up"></i></span></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
            <asp:TemplateField>                
                <ItemTemplate>
                    <asp:Label ID="lblChannelIcon" runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField>
                <ItemTemplate>
                    <asp:Label ID="lblPriorityLevel" runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Subject" HeaderText="Subject" />
            <asp:BoundField DataField="statusCheck" HeaderText="Status" />            
            <asp:BoundField DataField="ReferenceNumber" HeaderText="Reference #" />
            <asp:BoundField DataField="CurrentUserName" HeaderText="Current User" />
            <asp:BoundField DataField="NewMsgArrived" HeaderText="New Message Arrived" />
            <asp:BoundField DataField="SmtpExceptionOccurred" HeaderText="SmtpExceptionOccurred" /> 
            <asp:BoundField DataField="Groupid" HeaderText="groupid"/>
            <asp:BoundField DataField="AssignedPriority" HeaderText="Priority Level" />
            <asp:BoundField DataField="Mailbox" HeaderText="Mailbox"/>
        </Columns>
    </asp:GridView>
        
    



    <script src="../scripts/jquery.contextMenu.js"></script>
    <link href="../css/jquery.contextMenu.css" rel="stylesheet" />
    <script src="../scripts/audio-control.js"></script>

    <script>
        $(document).ready(function () {
           <%-- window.addEventListener("load", function () {

                var shouldPlay = '<%= Session("PlayLoginSound") %>';

                if (shouldPlay === "True") {
                    var audio = document.getElementById("loginSuccessAudio");
                    if (audio) {
                        audio.play().catch(function (e) {
                            console.log("Audio blocked:", e);
                        });
                    }

                    <% Session("PlayLoginSound") = Nothing %>
                }
            });      --%>
        });

           


            function cantopenWAModal() {
                $('#cantopenWAModal').modal('show');
            };
           

    </script>
      <audio id="loginSuccessAudio" preload="auto" style="display:none">
                                <source src="../audio/Event-LoggedIn.mp3" type="audio/mpeg" />
                            </audio>
    <div class="modal fade" id="surelyOpenModal" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px; ">
                    <p>Opening this case will impact the FIFO flow.</p>
                </div>
                <div class="modal-footer" style="border-top:none; display:flex;">
                    <asp:Button OnClick="btnsureOK_Click" CausesValidation="False" runat="server" ID="Button1" BackColor="#646769" class="btn btn-grey" Text="OK" Style="border-radius: 5px; width:50%; margin-right:5px; text-align:center;" />
                    <input type="button" data-dismiss="modal" value="Cancel" id="btnOcancell" class="btn btn-grey" style="border-radius: 5px; background-color: #646769;width:50%; margin-left:5px;" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="cantopenWAModal" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                    <p>This case in pending state can not be opened.</p>
                </div>
                <div class="modal-footer" style="border-top: none">
                    <input type="button" data-dismiss="modal" value="OK" id="cancelM" onclick="window.location.reload()" class="btn btn-grey" style="border-radius: 5px; background-color: #646769" />
                </div>
            </div>
        </div>
    </div>
    <!-- Another user is working Modal -->
    <div class="modal fade" id="userWorkingModal" role="dialog">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">

                <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                    <%--<button type="button" class="close" data-dismiss="modal">&times;</button>--%>
                    <p>
                        Someone else is working on this case kindly wait.
                    </p>

                </div>
                <div class="modal-footer" style="border-top: none">
                    <%--<asp:Button OnClick="btnUserWorkingModal_Click" runat="server"  id="btnUserWorkingModal"  BackColor="#646769" class="btn btn-grey"  Text="Yes" style="border-radius:5px" />--%>
<%--                    <input type="button" data-dismiss="modal" id="btnCancle" onclick="window.location.reload()" class="btn btn-grey" value="Ok" style="border-radius: 5px; background-color: #646769" />--%>
                    <input type="button" data-dismiss="modal" id="btnCancle" class="btn btn-grey" value="Ok" />

                </div>
            </div>

        </div>
    </div>
    <script>
        $(function () {

            // ✅ Only Junk list page
            var items = (new URLSearchParams(window.location.search).get("Items") || "").toLowerCase();
            if (items !== "junk") return;

            $.contextMenu({
                selector: '.context-menu-one',
                callback: function (key, options) {

                    var caseid = $(this).attr("data-caseid");
                    var groupid = $(this).attr("data-groupid");

                    $.ajax({
                        url: 'CasesList.aspx/MarkNotJunk',
                        type: "POST",
                        data: JSON.stringify({ caseid: caseid, groupid: groupid }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            alert(data.d);
                            location.reload();
                        },
                        error: function (xhr) {
                            alert(xhr.responseText);
                        }
                    });
                },
                items: {
                    "notjunk": { name: "Mark as Not Junk", icon: "delete" }
                }
            });
        });
        $(document).ready(function () {
            $("#btnOcancell").click(function () {
                surelyOpenModal.modal("hide");
                window.location.reload();
            })
        })
        

    </script>

    <!--Edit by sidra close-->
</asp:Content>