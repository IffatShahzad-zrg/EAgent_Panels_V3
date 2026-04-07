<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WaitScreen.aspx.vb" Inherits="EmailAgentInterface_Panels.WaitScreen" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master"%>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <script src="../scripts/WaitScreen_Timer.js"></script>
    <link href="../css/LoginPage.css" rel="stylesheet" />
  
    <script>      

        $(document).ready(function () {
            var Page_Refresh_Interval = parseInt(
                document.getElementById('<%= hiddenInterval.ClientID %>').value,
                 10
            );
            console.log("Refresh Time : ", Page_Refresh_Interval)
            if (!isNaN(Page_Refresh_Interval) && Page_Refresh_Interval > 0) {
                setTimeout(function () {
                    location.reload();
                }, Page_Refresh_Interval);
            }
            $.ajax({
                url: '../Services/WebService1.asmx/CheckIfWhatsappAllowed',
                data: {},
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {

                    if (data.d == "Allowed") {
                        document.getElementById("btnReadyOutbound").href = "../SharedPages/OutboundModal.html"
                    }
                    else if (data.d == "NotAllowed") {
                        document.getElementById("btnReadyOutbound").href = "../SharedPages/OutboundModalEmailOnly.html"
                    }
                    else {
                        alert(data.d);
                    }

                },

                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
            });
        });

        function anotherUserWorkingModal() {
            $('#UserWorkingModal').modal('show');
        };

        function preventBack() { window.history.forward(); };
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

        function reloadPage() {
            location.href = "WaitScreen.aspx";
        };

        function OutBoundClick() {
            var audio = document.getElementById("clickTab");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.currentTime = 0;
                audio.volume = 0.5;
                audio.play().catch(function (e) { console.log("Audio blocked:", e); });
            }
            $.ajax({
                url: 'WaitScreen.aspx/OutboundClick',
                data: {},
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {

                    if (data.d == "Go to Outbound") {
                        $('#myOutboundModal').modal('show');
                    }

                    else {
                        alert(data.d);
                    }
                },

                error: function (data, status, jqXHR) { alert(jqXHR); }
            });
        };
    </script>
     <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">              
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblNotReady_Wait" Text="Inbound mode - Waiting for new Incoming"></asp:Label></h3>                
            </div>               
            <br />
            <div style="height:160px;">
                <div class="txtBoxDiv row">                    
                    <a href="#"  onclick="OutBoundClick();" style="width:95%;" id="btnReadyOutbound" class="notReadyBtn col-lg-12 col-sm-12 col-xs-12" data-dismiss="modal" data-target="#myOutboundModal" data-toggle="modal" >Go to Outbound</a>                        
                </div>
                <div class="txtBoxDiv">
                    <small style="float:right;"><span style="font-weight: 700; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>
                </div>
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
    
    <div class="modal fade" id="newCaseModal" role="dialog" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog">
            <div class="modal-content">                  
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

    <input type="hidden" id="hiddenInterval" runat="server" /> 
</asp:Content>