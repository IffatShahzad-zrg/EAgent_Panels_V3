<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="NotReady.aspx.vb" Inherits="EmailAgentInterface_Panels.NotReady" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master"%>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server"> 
   
    <link href="../css/LoginPage.css" rel="stylesheet" />
    
    <div class="modal fade" id="newCaseModal" role="dialog" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog">
            <div class="modal-content">                  
            </div>      
        </div>
    </div> 
     
    <div class="modal fade" id="UserWorkingModal" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <p>
                        Someone else is working on this case kindly wait.
                    </p>           
                </div>
                <div class="modal-footer" style="background-color:white;border-top:none">
                    <input type="button"  data-dismiss="modal" id="btnCancle"  onclick="window.location.reload()" class="btn btn-grey"  value="Ok" style="border-radius:5px;background-color:#646769" />
                </div>
            </div>      
        </div>
    </div>
    
    <div class="modal fade" id="myOutboundModal" role="dialog" data-keyboard="false"  data-backdrop="static">
        <div class="modal-dialog">
            <div class="modal-content" style="width:auto">            
            </div>      
        </div>
    </div>

    <div class="modal fade" id="newWACaseModal" role="dialog" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog">
            <div class="modal-content">                  
            </div>      
        </div>
    </div>  
         
    <div class="modal fade" id="existingCaseModal" role="dialog" data-backdrop="static">
        <div class="modal-dialog">
            <div class="modal-content" style="width:650px;">
            </div>
        </div>
    </div>

    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">          
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblNotReady_Wait" Text="Not Ready - "></asp:Label></h3>                
            </div>            
            <br />
            <div style="height:160px;">
                <div class="txtBoxDiv row">
                    <a id="btnReady" runat="server" class="notReadyBtn col-lg-6 col-sm-12 col-s-12" onclick="btnToReadyClick();">Ready for Inbound</a>
                    <a href="#" style="text-decoration:none;float:right;" class="notReadyBtn col-lg-6 col-sm-12 col-s-12" id="btnReadyOutbound" runat="server" data-dismiss="modal" data-target="#myOutboundModal" data-toggle="modal">Go to Outbound</a>
                </div>
                <div class="txtBoxDiv">        
                    <asp:Timer runat="server" id="Timer1" interval="1000" />
                    <asp:UpdatePanel runat="server" id="TimedPanel" updatemode="Conditional">
                        <Triggers>
                            <asp:AsyncPostBackTrigger controlid="Timer1" eventname="Tick" />
                        </Triggers>

                        <ContentTemplate>
                            <asp:Label ID="lblNotReadyTimer" runat="server" CssClass="NotReadyTimerLabel" Text=""></asp:Label>    
                        </ContentTemplate>
                    </asp:UpdatePanel>              
                    <asp:Label ID="lbl" runat="server" CssClass="NotReadyTimerLabel" Text="" Visible="false"></asp:Label>                
                </div>
            </div>
        </div>
    </div>

    <div id="showimage" class="hidden modalBackground" style="position:fixed; top: 0; left: 0; width: 100%; height: 100%; z-index: 1;">        
            <img src="../Images/loader-unscreen.gif" style="position:fixed; top: 34%; left: 47%; margin-top: -50px; margin-left: -100px;" />
        </div>
      <audio id="loginSuccessAudio" preload="auto" style="display:none">
                                <source src="../audio/Event-LoggedIn.mp3" type="audio/mpeg" />
                            </audio>
             <audio src="../audio/Click-OK.mp3" id="clickOkAudio" style="display:none"></audio>
        <audio src="../audio/Click-Cancel.mp3" id="clickCancelAudio" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickUpdateSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickUpdateFail" style="display:none"></audio>
        <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
        <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <script src="../scripts/audio-control.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            var shouldPlay = '<%= If(Session("PlayLoginSuccess") IsNot Nothing AndAlso Session("PlayLoginSuccess") = True, "true", "false") %>';

            if (shouldPlay === "true") {
                if (typeof playAudio === "function") {
                    playAudio("loginSuccessAudio");
                } else {
                    console.error("playAudio not loaded");
                }

                <% Session("PlayLoginSuccess") = Nothing %>
            }
            $.ajax({
                url: '../Services/WebService1.asmx/CheckIfWhatsappAllowed',
                data: {},
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    if (data.d == "Allowed") {
                        document.getElementById("<%= btnReadyOutbound.ClientID%>").href = "../SharedPages/OutboundModal.html";
                    }
                    else if (data.d == "NotAllowed") {
                        document.getElementById("<%= btnReadyOutbound.ClientID%>").href = "../SharedPages/OutboundModalEmailOnly.html";
                    }
                    else {
                        alert(data.d);
                    }

                },

                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
            });

                $("#<%= btnReadyOutbound.ClientID %>").click(function () {
                    var audio = document.getElementById("clickTab");
                     if (audio && localStorage.getItem("audioEnabled") !== "false") {
                         audio.currentTime = 0;
                         audio.volume = 0.5;
                         audio.play().catch(function (e) { console.log("Audio blocked:", e); });
                     }
                 });
        });

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
       
       
        function anotherUserWorkingModal() {
            $('#UserWorkingModal').modal('show');
        };
       
      
            
        function btnToReadyClick() {
            var audio = document.getElementById("clickTab");

            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }

            $('#<%= btnReady.ClientID %>').attr('disabled', 'disabled');
            $('#<%= btnReadyOutbound.ClientID %>').attr('disabled', 'disabled');
            showloader();
            
            var timer = $find('<%= Timer1.ClientID %>');
            timer._stopTimer();

            var obj = {};
            obj.UserState = 'Ready-Inbound';
            obj.TimeElapsed = document.getElementById('<%= lblNotReadyTimer.ClientID %>').innerHTML;

            var str = JSON.stringify(obj);
            $.ajax({
                url: 'NotReady.aspx/ToReadyAgent',
                data: str,
                type: "POST",
                headers: {
                    'slogToken': $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {                    
                    if (data.d == "Go to WaitScreen") {
                        window.location.href = 'WaitScreen.aspx'
                    }
                    else if (data.d.substring(0, 7) == "Success") {
                        var s = data.d.substring(8);
                        window.location = s;
                    }                  
                    else {
                        hideloader();
                        alert(data.d);
                    }
                    return false;
                },

                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
            });
        };


        function showloader() { $("#showimage").removeClass("hidden"); }
        function hideloader() { $("#showimage").addClass("hidden"); }
        
    </script>

    <input type="hidden" runat="server" id="strlogtkn" />
    
    </asp:Content>