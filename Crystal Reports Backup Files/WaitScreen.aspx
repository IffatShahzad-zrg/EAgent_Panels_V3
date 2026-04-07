<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WaitScreen.aspx.vb" Inherits="EmailAgentInterface_Panels.WaitScreen" MasterPageFile="~/NotReadyMaster.Master"%>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <input type="hidden" runat="server" id="strlogtkn" />
    <link href="css/LoginPage.css" rel="stylesheet" />
  

    
    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">
                <img width="80" height="20" src="#" alt="abc" id="Logo" runat="server"/>
                <h4 style=" color: navy;font-weight: bold">Oneview eAgent Interface</h4>
                <%--<img width="300" height="100" src="https://zrg.com/images/logo.png" alt="ZRG INTERNATIONAL"/>--%>
                <%--<h2>OneView eAgent Interface</h2>--%>
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblNotReady_Wait" Text="Waiting for new Email"></asp:Label></h3>                
            </div>

    
                
                <br />
                <div class="txtBoxDiv">
                    <small style="float:right;">Last Refresh:&nbsp;<span class="text-success" style="font-weight: 700; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>
                </div>
    
        </div>
    </div>

    
<script src="scripts/WaitScreen_Timer.js"></script>
    <script>
        $(document).ready(function () {

            //timer
            var Page_Refresh_Interval = document.getElementById('<%= hiddenInterval.ClientID %>').value;            
            StartTimerWaitScreen(Page_Refresh_Interval);
        });

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

        function CancelExtraEnter() {
            if (event.keyCode == 13) return false;
        }
        function doEnterKey() {
            if ((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)) {
                document.form1.submit();
            }
        }
        function BreakClick(Name) {
            var obj = {};
            obj.NotReadyName = Name;


            var str = JSON.stringify(obj);
            $.ajax({
                url: 'WaitScreen.aspx/NotReadyAgent',
                data: str,
                type: "POST",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {

                    if (data.d == "1") {
                        window.location.href = 'NotReady_Login.aspx'
                    }
                    else if (data.d == "0") {
                        window.location.reload();
                    }
                    else {
                        alert(data.d);

                        window.location.href = 'Login.aspx?Logout=Yes';

                    }
                },

                error: function (data, status, jqXHR) { alert(jqXHR); }
            });
        }
    </script>
    <input type="hidden" id="hiddenInterval" value="" runat="server" /> 
</asp:Content>
