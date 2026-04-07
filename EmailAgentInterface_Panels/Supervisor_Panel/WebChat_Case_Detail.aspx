<%@ Page Language="vb" AutoEventWireup="false" ValidateRequest="false" EnableEventValidation="false" CodeBehind="WebChat_Case_Detail.aspx.vb" Inherits="EmailAgentInterface_Panels.WebChat_Case_Detail"
   MasterPageFile="~/Supervisor_Panel/CaseDetailMaster.Master"%>
<%@ MasterType VirtualPath="~/Supervisor_Panel/CaseDetailMaster.Master" %>

 <asp:Content ID="contentPageHeader" ContentPlaceHolderID="cphHead" runat="server">
         <script src="../scripts/LoginTime_Timer.js"></script>
     <script src="../scripts/Settings.js"></script>
     <script src="../scripts/sweetalert.min.js"></script>   
     <link href="../css/chat.css" rel="stylesheet" />
     <link href="../css/CaseDetail.css" rel="stylesheet" />
     <link href="../css/WebChatCaseDetailPage.css" rel="stylesheet" />     
    
  
</asp:Content>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server" >
    
    <script>

        function playAudio(audioId) {
            var enabled = localStorage.getItem("audioEnabled") !== "false";
            if (!enabled) return;

            var audio = document.getElementById(audioId);
            if (audio) {
                audio.currentTime = 0;
                audio.volume = 0.5;
                audio.play().catch(() => { });
            }
        }

        var WaitResponseTimer;
        var FinalThankyouMsgTimer;
        var GetNewMessageTimer;
        function sendIsCustomerThereMsg() {
            SendMessage("WaitResponse");

            FinalThankyouMsgTimer = setTimeout("CustomerAbondonedAlert()", document.getElementById('<%= hdnFinalThankyouMsg.ClientID %>').value * 1000);
        }

        function CustomerAbondonedAlert() {

            swal({
                title: "Customer has abondoned the case!",
                text: "Update workcode(s) and mark case as replied.",
                type: "success",
                allowOutsideClick: false
            }).then(function () {

                $("#myWorkcodesModal").modal("show");
            });
        };

        var eventer;
        var ws = new WebSocket(WsURL);

        ws.close = function () {
            alert("Connection closed");

        };

        ws.onmessage = function (evt) {

            GetNewMessageFunc();
        };

        ws.onopen = function () {

        };

        var CreatedDate;

        function GetNewMessageFunc() {
            window.clearTimeout(GetNewMessageTimer);

            var obj = {};

            obj.CaseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;
            obj.CreatedDate = CreatedDate;

            $.ajax({

                type: "POST",
                url: "WebChat_Case_Detail.aspx/GetMessage",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {

                    if (msg.d != '') {

                        var obj = JSON.parse(msg.d)



                        for (i = 0; i < obj.length; i++) {
                            if (obj[i].Type.toUpperCase() == 'IMAGE')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><img src='" + obj[i].Body + "' style=\"height:350px;object-fit:contain;\" /><p>" + obj[i].Caption + "</p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'PTT' || obj[i].Type.toUpperCase() == 'AUDIO')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><audio controls style=\"width:100%\"><source src='" + obj[i].Body + "' /></audio><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'VIDEO')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj[i].Body + "' /></video><p>" + obj[i].Caption + "</p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'LOCATION')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><p><a href=\"https://www.google.com/maps?q=" + obj[i].Body.split(';')[0] + ',' + obj[i].Body.split(';')[1] + "&hl=es&z=14&amp;\" target=\"_blank\"><img src='../Images/location.jpg' style='width:30px;'/> Location</a></p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'DOCUMENT')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><p><a href=\"" + obj[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj[i].FileName + "</a></p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><p style=\"word-break:break-word;\">" + obj[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";

                            CreatedDate = obj[i].CreatedDate;
                        }
                        if (obj.length > 0) {

                            $("#myWorkcodesModal").modal("hide");
                            window.clearTimeout(WaitResponseTimer);
                            window.clearTimeout(FinalThankyouMsgTimer);
                            var audio = new Audio("../Images/Ring2.mpeg");
                            audio.play();

                            document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight;
                        }
                        GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                    }
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }

            });
        };

        function WebchatTransDataFunc() {

            var caseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;

            var obj = {};

            obj.CaseID = caseID;

            $.ajax({

                type: "POST",
                url: "WebChat_Case_Detail.aspx/GetCaseInfo",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {

                    HideLoadingDiv();
                    if (msg.d != '') {
                        var obj = JSON.parse(msg.d);

                        document.getElementById('chatli').innerHTML = "";

                        for (i = 0; i < obj.Chat.length; i++) {

                            if (obj.Chat[i].UserID == "") {

                                if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\" /><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                else if (obj.Chat[i].Type.toUpperCase() == 'PTT' || obj.Chat[i].Type.toUpperCase() == 'AUDIO')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><audio controls style=\"width:100%\"><source src='" + obj.Chat[i].Body + "' /></audio><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                else if (obj.Chat[i].Type.toUpperCase() == 'LOCATION')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><p><a href=\"https://www.google.com/maps?q=" + obj.Chat[i].Body.split(';')[0] + ',' + obj.Chat[i].Body.split(';')[1] + "&hl=es&z=14&amp;\" target=\"_blank\"><img src='../Images/location.jpg' style='width:30px;'/> Location</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";

                                else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                else

                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text  msj macro\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            }
                            else {

                                if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><img src='" + obj.Chat[i].Body + "' style=\"width:height:350px;object-fit:contain;\"/><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>"
                                else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "  (<u>" + obj.Chat[i].UserID + "</u>)</small></p></div></div></li>"
                                else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                else
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>"
                            }

                            CreatedDate = obj.Chat[i].CreatedDate;
                        }

                        setTimeout(function () { document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight; }, 200);
                        GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                    }
                },
                error: function (data, status, jqXHR) { HideLoadingDiv(); var err = JSON.parse(data.responseText); alert(err.Message); }
            });

        };

        function SendMessage(Msg) {

            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }

            var Boody = ""
            if (Msg == 'msg' && document.getElementById("<%= txtBody.ClientID%>").value.trim() == "")
                return;
            caseRedirect();
            ShowLoadingDiv();
            var obj = {};

            obj.CaseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;
            obj.SenderName = document.getElementById("<%= txtFromName.ClientID%>").value;
            obj.Body = document.getElementById("<%= txtBody.ClientID%>").value;
            obj.subject = document.getElementById("<%= lblEmailSubject.ClientID%>").innerText;
            obj.Sender = document.getElementById("<%= txtFrom.Clientid%>").value;
            obj.AgentID = document.getElementById("<%= hdnUserID.Clientid%>").value;
            obj.ChannelId = document.getElementById("<%= hdnChannelId.Clientid%>").value;
            obj.GroupId = document.getElementById("<%= hdnGroupID.Clientid%>").value;
            obj.Status = document.getElementById("<%= lblStatus.Clientid%>").innerText;
            obj.Msg = Msg;
            obj.receiver = document.getElementById("<%= lblSenderEmailAddress.Clientid%>").title;

            window.clearTimeout(WaitResponseTimer);
            $.ajax({

                type: "POST",
                url: "WebChat_Case_Detail.aspx/SendMessage",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                success: function (msg) {

                    $('#<%= btnMarkReplied.ClientID %>').css("pointer-events", "auto");
                    $('#<%= btnMarkReplied.ClientID %>').css("background-color", "rgb(72, 147, 72)");

                    $('#<%= btnMarkJunk.ClientID %>').css("pointer-events", "none");
                    $('#<%= btnMarkJunk.ClientID %>').css("background", "grey");
                    HideLoadingDiv();

                    var json = JSON.parse(msg.d);

                    if (json.Status == 'OK') {

                        document.getElementById('chatli').innerHTML = document.getElementById('chatli').innerHTML + "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p style=\"word-break:break-word;\">" + json.Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + json.cDate + "</small></p></div></div></li>"
                        document.getElementById('<%= lblStatus.ClientID %>').innerText = json.lblStatus;
                        setTimeout(function () { document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight; document.getElementById("<%= txtBody.ClientID%>").value = ""; }, 200);


                        WaitResponseTimer = setTimeout("sendIsCustomerThereMsg()", document.getElementById('<%= hdnWaitForResponse.ClientID %>').value * 1000);
                        GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                        ws.send("CheckMsg");
                    }

                },
                error: function (data, status, jqXHR) { HideLoadingDiv(); var err = JSON.parse(data.responseText); alert(err.Message); }

            });
        };




        function SendFile() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }

            if (document.getElementById("myfile").files.length == 0)
                return;
            caseRedirect();
            ShowLoadingDiv();

            var reader = new FileReader();

            reader.onload = function () {

                var arrayBuffer = this.result;
                array = new Uint8Array(arrayBuffer);

                var obj = {};



                obj.CaseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;
                obj.SenderName = document.getElementById("<%= txtFromName.ClientID%>").value;
                obj.hdnRecentInRecId = document.getElementById("<%= hdnRecentInRecId.ClientID%>").value;
                obj.subject = document.getElementById("<%= lblEmailSubject.ClientID%>").innerText;
                obj.Sender = document.getElementById("<%= txtFrom.Clientid%>").value;
                obj.AgentID = document.getElementById("<%= hdnUserID.Clientid%>").value;
                obj.ChannelId = document.getElementById("<%= hdnChannelId.Clientid%>").value;
                obj.GroupId = document.getElementById("<%= hdnGroupID.Clientid%>").value;
                obj.Status = document.getElementById("<%= lblStatus.Clientid%>").innerText;
                obj.receiver = document.getElementById("<%= lblSenderEmailAddress.Clientid%>").title;

                obj.FileBytes = btoa(new Uint8Array(arrayBuffer).reduce((data, byte) => data + String.fromCharCode(byte), ''));
                obj.FileName = document.getElementById("myfile").files[0].name;
                window.clearTimeout(WaitResponseTimer);
                $.ajax({

                    type: "POST",
                    url: "WebChat_Case_Detail.aspx/SendFile",
                    data: JSON.stringify(obj),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: true,
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                      },
                      success: function (msg) {
                          $('#<%= btnMarkReplied.ClientID %>').css("pointer-events", "auto");
                          $('#<%= btnMarkReplied.ClientID %>').css("background-color", "rgb(72, 147, 72)");

                          $('#<%= btnMarkJunk.ClientID %>').css("pointer-events", "none");
                          $('#<%= btnMarkJunk.ClientID %>').css("background", "grey");
                          HideLoadingDiv();
                          var json = JSON.parse(msg.d);
                          if (json.Status == 'OK') {

                              if (json.Type.toUpperCase() == 'IMAGE')
                                  document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><img src='" + json.FileURL + "' style=\"height:350px;object-fit:contain;\"/><p><small>" + json.CreatedDate + "</small></p></div></div></li>"
                              else if (json.Type.toUpperCase() == 'DOCUMENT')
                                  document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p><a href=\"" + json.FileURL + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + json.FileName + "</a></p><p><small>" + json.CreatedDate + "  (<u>" + json.UserID + "</u>)</small></p></div></div></li>"
                              else if (json.Type.toUpperCase() == 'VIDEO')
                                  document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + json.FileURL + "' /></video><p>" + json.Caption + "</p><p><small>" + json.CreatedDate + "</small></p></div></div></li>";
                              else
                                  document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p style=\"word-break:break-word;\">" + json.FileURL.replace(/\\n/g, '<br/>') + "</p><p><small>" + json.CreatedDate + "</small></p></div></div></li>"
                              document.getElementById('<%= lblStatus.ClientID %>').innerText = json.lblStatus;
                            setTimeout(function () { document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight; document.getElementById("<%= txtBody.Clientid%>").value = ""; }, 200);
                            GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                            WaitResponseTimer = setTimeout("sendIsCustomerThereMsg()", document.getElementById('<%= hdnWaitForResponse.ClientID %>').value * 1000);
                              ws.send("CheckMsg");
                          }
                      },
                      error: function (data, status, jqXHR) { HideLoadingDiv(); var err = JSON.parse(data.responseText); alert(err.Message); }

                  });



            }

            reader.readAsArrayBuffer(document.getElementById("myfile").files[0]);

        }


        function ShowLoadingDiv() {
            document.getElementById("loadingdiv").style.display = "";
        }

        function HideLoadingDiv() {
            document.getElementById("loadingdiv").style.display = "none";
        }




    </script>

    <input type="hidden" runat="server" id="strlogtkn" />    
    <input type="hidden" runat="server"  id="sessionTimeout" />
    <input type="hidden" id="selected_CaseOwnedBy"  runat="server" />
    <input type="hidden" id="selected_CaseSubject" runat="server" name = "selected_CaseSubject" value = '' />
    <input type="hidden" id="selected_CaseStatus" runat="server" name = "selected_CaseStatus" value = '' />  
    <input type="hidden" id="selected_CaseId" runat="server" name = "selected_CaseId" value = '' />
    <input type="hidden" runat="server"  id="hdnfileUploadSizeMB" />
     <input type="hidden" id="hdnOwndBy" runat="server" name = "hdnOwndBy" value = '' />
    <input type="hidden" id="hdnReplySent" runat="server" name = "hdnReplySent" value = '' />
    <input type="hidden" id="hdnExpandWorkcodes" runat="server" />
     <input type="hidden" id="hdnRecentInRecId" runat="server" name = "hdnRecentInRecId" value = '' />
     <input type="hidden" id="hdnSimINCount" runat="server" name = "hdnSimINCount" value = '' />
    <input type="hidden" id="hdnCaseId" runat="server" name="hdnCaseId" value =''/>
     <input type="hidden" id="hdnUserID" runat="server" name = "hdnUserID" value = '' />
    <input type="hidden" id="hdnChannelId" runat="server" />
    <input type="hidden" id="hdnGroupID" runat="server" />
    <input type="hidden" id="AttachedEmailTransaction" runat="server" name = "AttachedEmailTransaction" value = '' />  
    <input type="hidden" id="hdnCaseRedirect" runat="server" name="hdnCaseRedirect" value='' />
    <input type="hidden" id="hdnAutoCaseExit" runat="server"  />
    <input id="txtFrom" type="hidden" runat="server"/>                          
    <input id="txtFromName" type="hidden" runat="server"/>                          
    <input id="txtTo" runat="server" type="hidden"/>    
    <input type="hidden"  runat="server" id="hdnWaitForResponse" /> 
    <input type="hidden" runat="server" id="hdnFinalThankyouMsg" />                                           
    
    <audio src="../audio/Click-OK.mp3" id="clickOkAudio" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancelAudio" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickUpdateSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickUpdateFail" style="display:none"></audio>

    <asp:Button ID="btnMarkRepliedHdn" runat="server" Text="Button" Style="display:none;" OnClick="btnMarkReplied_Click" />
    <%--<asp:Button ID="btnExitCaseOnException" runat="server" Text="Button" Style="display:none;" OnClick="btnExitCaseOnException_Click" />--%> 
  
    <div style="display:none;">
       
        <div id="dialog1" style="font-size:10pt; text-align:left; height:200px;width:200px; ">
            <p><br/>File(s) size exceed(s) the limit specified!!<br/></p>
        </div>
    </div>

     <!--Loading Div-->
        <div id="loadingdiv" class="row" style="position:fixed;height:100%;width:100%;z-index:2;">
            <div class="col-lg-12" style="background-color:silver;opacity:0.7">
                <div class="row" style="height:30%">
                </div>
                <div class="row">
                    <div class="col-lg-4"></div>
                    <div class="col-lg-4"><center><img src="../Images/loading_apple.gif" style="width:100px;"/></center></div>
                    <div class="col-lg-4"></div>

                </div>
            </div>
        </div>

    <div class="container-fluid h-100">
        <div class="row h-100" id="mainRow">

								   
            <div class="col-lg-2 col-md-3 col-sm-3 d-flex flex-column lefttdiv">
								   
                <div>
                    <h4 style="padding: 10px 10px 0px 10px;">
                        <asp:Label ID="lblSenderName" runat="server" Text="Label"></asp:Label></h4>
                    <table runat="server">
                       
             
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Address" ></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblSenderEmailAddress" Enabled="false" runat="server" Text="-"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="CRN"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCRN" Enabled="false" runat="server" Text="-"></asp:Label>
                                <asp:TextBox ID="txtCRN" runat="server" Height="30%" onkeypress="return isScriptChar(event)" Style="resize: none; width: 80%; display: none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" runat="server" onclick="caseRedirect(); updateCrnValue();" id="btneditCRN"><span class="fa fa-pencil" style="color: black;" /></a>
                                <a href="#" onclick="caseRedirect(); saveCrnValue();" id="btnsaveCRN" style="display: none;"><span class="fa fa-save" style="black"/></a>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Phone"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPhone" Enabled="false" runat="server" Text="-"></asp:Label>
                                <asp:TextBox ID="txtPhone" runat="server" Width="100%" onkeypress="return isNumber(event)" Height="30%" Style="resize: none; width: 80%; display: none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" runat="server" onclick="caseRedirect(); updatePhoneValue();" id="btneditPhone"><span class="fa fa-pencil" style="color: black;" /></a>
                                <a href="#" onclick="caseRedirect(); savePhoneValue();" id="btnsavePhone" style="display: none;" ><span class="fa fa-save" style="color: black;"/></a>
                            </td>
                        </tr>

                    </table>
                   
                </div>
                <div>
                    <h4>
                        <asp:Label ID="Label6" runat="server" Text="Case Information:"></asp:Label></h4>
                    <table runat="server">
                        <tr>
                            <td >
                                <asp:Label ID="Label18" runat="server" Text="CaseId"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblCaseId" Enabled="false" runat="server" Text="CaseId"></asp:Label>
                            </td>
                        </tr>
                                            
                        <tr>
                            <td>
                                <asp:Label ID="Label11" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblStatus" Enabled="false" runat="server" Text="Status"></asp:Label>
                            </td>
                        </tr>                        
                                              
                       <tr>
                            <td>
                                <asp:Label ID="Label5" runat="server" Text="OwnedBy"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblOwnedBy" Enabled="false" runat="server" Text="-"></asp:Label><br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label12" runat="server" Text="Workcodes"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblWrkCode" Enabled="false" runat="server" Text="-"></asp:Label><br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label7" runat="server" Text="Notes"></asp:Label>
                            </td>

                            <td colspan="2">
                                <asp:Label ID="lblNote" Enabled="false" runat="server" Text="-"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label21" runat="server" Text="Ref Tag"></asp:Label>
                            </td>
                            <td>
                            <asp:Label ID="lblRefNo" Enabled="false" runat="server" Text="-"></asp:Label>
                                <asp:TextBox ID="txtRefNo" runat="server" onkeypress="return isScriptChar(event)" Height="30%" Style="width: 80%; resize: none; display: none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" runat="server" onclick="caseRedirect(); updateRefNoValue();" id="btneditRefNo"><span class="fa fa-pencil" id="refnopencil" runat="server" style="color:black"/></a>
                                <a href="#" onclick="caseRedirect(); saveRefNoValue();" id="btnsaveRefNo" style="display: none;"><span class="fa fa-save" style="color:black;" /></a>
                            </td>
                        </tr>
                    </table>

                </div>
                <table class="table" style="width: 100%;">
				   
                    <tr>
                        <td align='center' colspan="2">
                            <a id="btnMarkJunk" href="#" runat="server" class="btnLeftPanel" style="pointer-events:none;" onserverclick="btnMarkJunk_ServerClick">Mark as Junk</a>
                        </td>
                    </tr>
						
													   
																													 
							 
						 

                    <tr> 
                        <td align='center' colspan="2">
                            <a id="A3" href="#" runat="server" style=" padding:6px; width:100%; display:none;"></a>                           
                        </td> 
                   </tr>                   
                   
                   <tr>
                       <td align='center' colspan="2">
                           <%--<a href="#" id="btnMarkReplied" runat="server" style="border-radius:39px;text-decoration:none; padding:6px; background-color:#489348; color:white; width:100%; display:block;" onclick="SendClickCallWorkcodePopup();">Mark as Replied</a>--%>
                           <a href="#" id="btnMarkReplied" runat="server" class="btnLeftPanel" style="pointer-events:none;" onclick="SendClickCallWorkcodePopup();">Mark as Replied</a>
                        </td>
                    </tr>
                </table>
            </div>															   
		

         <div class="col-lg-7 col-md-6 col-sm-6 d-flex flex-column middlediv">


                <div id="preEmailDiv" class="preEmailDiv" runat="server">
                    <div>

                        <h4>
                            <img src="../Images/webchat.png" style="width: 15px; height: 15px;" />&nbsp;<asp:Label ID="lblEmailSubject" runat="server" Text="Subject"></asp:Label></h4>
                        <small>
                            <asp:Label ID="lblDat" runat="server" Text="Label"></asp:Label></small>

                    </div>
                    <div>
                        <ul id="chatli" style="overflow-y: scroll; height: 480px;"></ul>
                    </div>
                </div>                
                <br />
                <div id="replyDiv" runat="server">  
                     
                    <table style="width:100%;background-color:white;border-radius:31px 39px; ">
                        
                        <tr>                           
                            <td>                                                       
                                <asp:UpdatePanel runat="server" style="padding-left:20px;">
                                    <Triggers>                                       
                                        <asp:AsyncPostBackTrigger ControlID="ddlQuickReplies" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                    <ContentTemplate>                                                                              
                                            <%--<asp:TextBox ID="txtBody" CssClass="txtBody" placeholder="Type New Message..."  runat="server" onkeydown="revertResizeTextBox();"  onkeyup="resizeTextBox();"  TextMode="MultiLine"></asp:TextBox>                                       --%>
                                        <asp:TextBox ID="txtBody" CssClass="txtBody" placeholder="Type New Message..." style="background-color: grey;"  runat="server" TextMode="MultiLine" Height="80px"></asp:TextBox>                                       
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                
                            </td>
                            <td  style="width:5%;">
                                <asp:DropDownList ID="ddlQuickReplies" style="font-family:Arial;border:none;height:100%;width:65%;" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlQuickReplies_SelectedIndexChanged" onchange="playQuickReplySound();" onclick="playClickQuickReplySound"></asp:DropDownList>
                            </td>
                             <td  style="width:5%;">

                                <img src="../Images/clip-512.png" id="attachimage" runat="server" style="padding-right:5px;height: 30px; cursor:pointer; float:right;" onclick="document.getElementById('myfile').click();"/>
                                <input type="file" id="myfile" style="display:none;" onchange="SendFile();"/>
                            </td>
                            <td  style="width:5%;">
                                <img src="../Images/arrow.png" id="arrowImage" runat="server" style="float:right;height: 30px; cursor:pointer;" onclick="SendMessage('msg');" title="Send Message" />
																											   
                            </td>
                           
                            
                        </tr>
                                          
                    </table>       
                </div>                                   
            </div>
       

       <div class="col-lg-3 col-md-3 col-sm-3 d-flex flex-column rightdiv">
								   
                <div>
											   
                    <h4 style="padding:10px;"><asp:Label ID="Label16" runat="server" Text="History:"></asp:Label></h4><br />                                                
						  
                    <asp:Repeater ID="rptRelatedCases" runat="server">
                        <ItemTemplate>
                            <a href="#" style="color: #012401;" class="clickRelatedCase" data-casesubject='<%# Eval("Subject") %>' data-caseownedby='<%# Eval("ownedby") %>' data-casestatus='<%# Eval("statusCheck") %>'   data-caseid='<%# Eval("CaseId")  %>'>
									

										
																														  
											  
									 
                                <tr>
                                   
                                     <td><asp:Label ID="lblon" runat="server" Text='<%# Eval("cDate") %>'></asp:Label></td><td>,</td>                  
																																 
                                </tr>
                                <tr> 
										
                                    <td><asp:Label ID="lblsubject" runat="server"  Text='<%# Eval("Subject") %>'></asp:Label></td>  

                                </tr>
                                 <tr>
                                   <td><asp:Label ID="lblstatus" runat="server" Text='<%# Eval("statusCheck") %>' ></asp:Label></td>
                                  
                                 </tr>                               
                            </a>                                                
                            <tr>                                
                                <hr/>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>                    
                </div>
            </div>           
        </div>
    </div>
     
    <div class="modal fade" id="SelectedCase" role="dialog">
        <div class="modal-dialog" style="overflow-y: initial !important;">                            
            <div class="modal-content">
                <div class="modal-header" style="border-bottom:none;">
                    <button type="button" class="close" data-dismiss="modal" onclick="caseRedirect(); ">&times;</button><br /><br />
                    <h4 class="modal-title" style="font-weight:600;">  
                        <asp:Label ID="lblSelectedCaseModalSubject" runat="server" Text="" style="color:black;"></asp:Label> 
                        <small><asp:Label ID="lblSelectedCaseModalOwnedby" runat="server" Text=", Iffat " style="float:right; color:grey;"></asp:Label></small>           
                        <small><asp:Label ID="lblSelectedCaseModalStatus" runat="server" Text="Label" style="float:right; color:grey;"></asp:Label></small>
                    </h4>
                </div>
                <div class="modal-body" style="height: 450px; overflow-y: auto;padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <ul id="selectedcasechatli" style="width:90%;position:absolute;height:480px;list-style-type: none;">    </ul>
                </div>
                <div class="modal-footer" style="background-color:white;border-top:none"></div>
            </div>
        </div>
    </div>
       
    <div class="modal fade" id="myWorkcodesModal" role="dialog"  data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header" style="border-bottom:none;">
                   
                    <h2 class="modal-title" style="color:darkgrey;">Update Workcode(s)</h2>
                </div>
                <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSearchWorkcode" runat="server"></asp:TextBox>
                                    <asp:Button ID="btnSearchWorkcode" runat="server" Text="Search Workcode" onclick="btnSearchWorkcode_Click"/>
                                    <hr />
                                    <asp:TreeView ID="TreeView1" runat="server" ShowCheckBoxes="Leaf" style="overflow:scroll;"  CssClass="treeview" Height="450px" NodeIndent="10" Font-Size="Medium" >
                                        <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" Font-Bold="True" />
                                        <LeafNodeStyle ForeColor="Black" />
                                        <NodeStyle Font-Names="Arial" Font-Size="10pt" ForeColor="Black" HorizontalPadding="1px"
                                            NodeSpacing="0px" VerticalPadding="1px"></NodeStyle>
                                        <ParentNodeStyle Font-Bold="False" />
                                        <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px" VerticalPadding="0px" />
                                    </asp:TreeView>

                                    <br />
                                    <h3>Add Notes (Optional)</h3>
                                    <div style="border-radius:39px;border:1px solid grey;">
                                        <asp:TextBox ID="txtNotes" runat="server" Width="80%" TextMode="MultiLine" style="border:none;resize:none;margin:10px;"></asp:TextBox>
                                    </div>
                                       
                                </ContentTemplate>
                            </asp:UpdatePanel>
                </div>
                <div class="modal-footer" style="background-color:white;border-top:none">
                    <a href="#" onclick="btnUpdateWcClick(this)" id="btnUpdateWorkcode" class="btn btn-grey"  style="background-color:#646769;border-radius:5px" >Update</a>
                     <button type="button" data-dismiss="modal" class="btn btn-grey" onclick="cancelModal()">Cancel</button>
                </div>
            </div>      
        </div>
        </div>
   
    <script type="text/javascript"> 
        var timeoutHandle = "";
        caseTimeout();


        function caseRedirect() {
            window.clearTimeout(timeoutHandle);
            caseTimeout();
        };

        function caseTimeout() {
            var obj = {};
            obj.CaseID = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
            obj.UserID = document.getElementById("<%= hdnUserID.ClientID %>").value;

            timeoutHandle = setTimeout(function () {
                $.ajax({

                    type: "POST",
                    url: "WhatsApp_Case_Detail.aspx/caseTimeout",
                    data: JSON.stringify(obj),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: true,
                    success: function (msg) {
                        if (msg.d.startsWith("Exception: "))
                            alert(msg.d);
                        else if (msg.d = "Supervisor redirected" || msg.d == "Agent redirected")
                            window.location.href = document.getElementById('<%= hdnCaseRedirect.ClientID%>').value;
                    },
                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });

            }, document.getElementById('<%= hdnAutoCaseExit.ClientID%>').value * 1000);
        };

        function resizeTextBox() {
            var txt = document.getElementById('<%= txtBody.ClientID%>')
            txt.style.height = "1px";
            txt.style.height = (1 + txt.scrollHeight) + "px";
        }
        function revertResizeTextBox() {
            var txt = document.getElementById('<%= txtBody.ClientID%>')

            txt.style.height = (txt.scrollHeight - 1) + "px";
        }



        function reloadPage() {
            location.assign("WebChat_Case_Detail.aspx?id=" + document.getElementById('<%= hdnCaseId.ClientID %>').value);
        };

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

        function callAliveTimeTimer(Login_Timer_Interval) {
            StartAliveTimeTimer(Login_Timer_Interval);
        };

        function btnUpdateWcClick(elem) {
            var i = 0;
            $('#<%= TreeView1.ClientID %> input[type=checkbox]:checked').each(function () {
               i++;
           });

           if (i != 0) {
               SendMessage("FinalThankyouMsg");
               document.getElementById("<%= btnMarkRepliedHdn.ClientID %>").click();
            }
            else {
                $("#myWorkcodesModal").modal("show");
            }
        }


        function ShowPopup() {
            $("#SelectedCase").modal("show");
        };

        var elements = document.getElementsByClassName("clickRelatedCase");
        for (var i = 0, len = elements.length; i < len; i++) {
            elements[i].onclick = function () {
                event.preventDefault();
                document.getElementById("<%= selected_CaseSubject.ClientID %>").value = $(this).data('casesubject');
                document.getElementById("<%= selected_CaseStatus.ClientID %>").value = $(this).data('casestatus');
                document.getElementById("<%= selected_CaseOwnedBy.ClientID %>").value = $(this).data('caseownedby');
                document.getElementById("<%= selected_CaseId.ClientID %>").value = $(this).data('caseid');
                btnSelectCaseClick();
            }
        }

        function relatedcase() {
            var elements = document.getElementsByClassName("clickRelatedCase");
            for (var i = 0, len = elements.length; i < len; i++) {
                elements[i].onclick = function () {
                    event.preventDefault();
                    document.getElementById("<%= selected_CaseSubject.ClientID %>").value = $(this).data('casesubject');
                    document.getElementById("<%= selected_CaseStatus.ClientID %>").value = $(this).data('casestatus');
                    document.getElementById("<%= selected_CaseOwnedBy.ClientID %>").value = $(this).data('caseownedby');
                    document.getElementById("<%= selected_CaseId.ClientID %>").value = $(this).data('caseid');
                    btnSelectCaseClick();
                }
            }
        };

        function btnSelectCaseClick() {
              
            document.getElementById("<%= lblSelectedCaseModalOwnedby.ClientID %>").innerText = document.getElementById("<%= selected_CaseOwnedBy.ClientID %>").value;
            

            document.getElementById("<%= lblSelectedCaseModalSubject.ClientID %>").innerText = document.getElementById("<%= selected_CaseSubject.ClientID %>").value;
            document.getElementById("<%= lblSelectedCaseModalStatus.ClientID %>").innerText = document.getElementById("<%= selected_CaseStatus.ClientID %>").value;

            var caseid = document.getElementById("<%= selected_CaseId.ClientID %>").value;
            var obj = {};
            obj.CaseID = caseid;
            
            $.ajax({
                url: 'WebChat_Case_Detail.aspx/GetCaseInfo',
                data: JSON.stringify(obj),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    var obj = JSON.parse(msg.d);

                    document.getElementById('selectedcasechatli').innerHTML = "";

                    for (i = 0 ; i < obj.Chat.length ; i++) {

                        if (obj.Chat[i].UserID == "") {
                           
                            if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text msj macro\"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\" /><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj.Chat[i].Type.toUpperCase() == 'PTT' || obj.Chat[i].Type.toUpperCase() == 'AUDIO')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text msj macro\"><audio controls style=\"width:100%\"><source src='" + obj.Chat[i].Body + "' /></audio><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text msj macro\"><video controls style=\"width:height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj.Chat[i].Type.toUpperCase() == 'LOCATION')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text msj macro\"><p><a href=\"https://www.google.com/maps?q=" + obj.Chat[i].Body.split(';')[0] + ',' + obj.Chat[i].Body.split(';')[1] + "&hl=es&z=14&amp;\" target=\"_blank\"><img src='../Images/location.jpg' style='width:30px;'/> Location</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";

                            else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text msj macro\"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            else

                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text msj macro\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                        }
                        else {
                            
                            if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\"/><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>"
                            else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "  (<u>" + obj.Chat[i].UserID + "</u>)</small></p></div></div></li>"
                            else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            else
                                document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro text \"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>"
                        }
                        ShowPopup();
                    }
                },

                error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
            });

        };

        function updateCrnValue() {
            $("#<%= txtCRN.ClientID %>").val(document.getElementById("<%= lblCRN.ClientID%>").title);            
            document.getElementById("<%= txtCRN.ClientID%>").style.display = "block";
            document.getElementById("<%= btneditCRN.ClientID%>").style.display = "none";
            document.getElementById("<%= lblCRN.ClientID%>").style.display = "none";
            document.getElementById("btnsaveCRN").style.display = "block";
        };

        function updatePhoneValue() {
            $("#<%= txtPhone.ClientID %>").val(document.getElementById("<%= lblPhone.ClientID%>").title);            
            document.getElementById("<%= txtPhone.ClientID%>").style.display = "block";
            document.getElementById("<%= btneditPhone.ClientID%>").style.display = "none";
            document.getElementById("<%= lblPhone.ClientID%>").style.display = "none";
            document.getElementById("btnsavePhone").style.display = "block";
        };

        function updateRefNoValue() {
            $("#<%= txtRefNo.ClientID %>").val(document.getElementById("<%= lblRefNo.ClientID%>").title);            
            document.getElementById("<%= txtRefNo.ClientID%>").style.display = "block";
            document.getElementById("<%= btneditRefNo.ClientID%>").style.display = "none";
            document.getElementById("<%= lblRefNo.ClientID%>").style.display = "none";
            document.getElementById("btnsaveRefNo").style.display = "block";
        };

        function saveCrnValue() {
            var CRNValue = $("#<%= txtCRN.ClientID %>").val();
            var SenderEmailAddressValue = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;//innerText;
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
            var StatusValue = document.getElementById("<%= lblStatus.ClientID %>").innerText;
            var OwnedByValue = document.getElementById("<%= hdnOwndBy.ClientID %>").value;

            if (CRNValue != "") {
                var obj = {};
                obj.CRNValue = CRNValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.caseid = caseid;
                obj.StatusValue = StatusValue;
                obj.OwnedByValue = OwnedByValue

                $.ajax({
                    url: 'WebChat_Case_Detail.aspx/btnsaveCRNClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "CRN updated sucessfully") {
                            alert(data.d);
                            $('#<%= txtCRN.ClientID %>').val('');
                            
                            if (CRNValue.length > 10)
                                document.getElementById('<%= lblCRN.ClientID %>').innerText = CRNValue.substring(0, 10) + "...";
                            else
                                document.getElementById('<%= lblCRN.ClientID %>').innerText = CRNValue;

                            document.getElementById('<%= lblCRN.ClientID %>').title = CRNValue;
                            document.getElementById("<%= txtCRN.ClientID%>").style.display = "none";
                            document.getElementById("<%= btneditCRN.ClientID%>").style.display = "block";
                            document.getElementById("<%= lblCRN.ClientID%>").style.display = "block";
                            document.getElementById("btnsaveCRN").style.display = "none";       
                        }
                            
                        else {
                            alert(data.d);                            
                        }
                    },

                    error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update CRN");
            }

        };

        function savePhoneValue() {
            var PhoneValue = $("#<%= txtPhone.ClientID %>").val();
            var SenderEmailAddressValue = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;//.innerText;
            var SenderNameValue = document.getElementById("<%= lblSenderName.ClientID %>").title;//innerText;
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;

            if (PhoneValue != "") {
                var obj = {};
                obj.PhoneValue = PhoneValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.SenderNameValue = SenderNameValue;

                $.ajax({
                    url: 'WebChat_Case_Detail.aspx/btnsavePhoneClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "Phone number updated sucessfully") {
                            alert(data.d);
                            $('#<%= txtPhone.ClientID %>').val('');
                            
                            if (PhoneValue.length > 10)
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue.substring(0, 10) + "...";
                            else
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue;

                            document.getElementById('<%= lblPhone.ClientID %>').title = PhoneValue;
                            document.getElementById("<%= txtPhone.ClientID%>").style.display = "none";
                            document.getElementById("<%= btneditPhone.ClientID%>").style.display = "block";
                            document.getElementById("<%= lblPhone.ClientID%>").style.display = "block";
                            document.getElementById("btnsavePhone").style.display = "none";

                        }
                            
                        
                        else {
                            alert(data.d);
                            
                        }
                    },

                    error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update Phone number");
            }
        };

        function saveRefNoValue() {
            var RefNoValue = $("#<%= txtRefNo.ClientID %>").val();
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
            var currentuser =  document.getElementById("<%= hdnUserID.ClientID %>").value;
             var StatusValue = document.getElementById("<%= lblStatus.ClientID %>").innerText;
            var recid = document.getElementById("<%= hdnRecentInRecId.ClientID %>").value;  

                if (RefNoValue != "") {
                var obj = {};
                obj.RefNoValue = RefNoValue;
                obj.lblCaseIdValue = caseid;
                obj.currentuser = currentuser;
                obj.StatusValue = StatusValue;
                obj.recid = recid;
                $.ajax({
                    url: 'WebChat_Case_Detail.aspx/btnsaveRefNoClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "Reference tag updated sucessfully") {
                            alert(data.d);
                            $('#<%= txtRefNo.ClientID %>').val('');

                            if (RefNoValue.length > 10)
                                document.getElementById('<%= lblRefNo.ClientID %>').innerText = RefNoValue.substring(0, 10) + "...";
                            else
                                document.getElementById('<%= lblRefNo.ClientID %>').innerText = RefNoValue;

                            document.getElementById('<%= lblRefNo.ClientID %>').title = RefNoValue;
                            document.getElementById("<%= txtRefNo.ClientID%>").style.display = "none";
                            document.getElementById("<%= btneditRefNo.ClientID%>").style.display = "block";
                            document.getElementById("<%= lblRefNo.ClientID%>").style.display = "block";
                            document.getElementById("btnsaveRefNo").style.display = "none";
                            
                        }
                            
                        else {
                            alert(data.d);
                           
                        }
                    },

                    error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update Reference Tag");
            }

        };

        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        };

        function isScriptChar(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            
            if (charCode == 60 || charCode == 62) {
                return false;
            }
            return true;
        };

       
        function SendClickCallWorkcodePopup() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    if (confirm("Are you sure to mark case as replied?\r\n\r\nPlease select workcode")) {

                        $("#myWorkcodesModal").modal("show");
                    }
                }, 500)
            } else {
                if (confirm("Are you sure to mark case as replied?\r\n\r\nPlease select workcode")) {

                    $("#myWorkcodesModal").modal("show");
                }
            }
            

        };

        function playJunkButtonAudio() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            setTimeout(function () {
                __doPostBack('<%= btnMarkJunk.UniqueID %>', '');
            }, 400);
        }
        function cancelModal() {
            var audio = document.getElementById("clickCancelAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
        }

        function playQuickReplySound() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
        }
        function playClickQuickReplySound() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
        }

    </script>
</asp:Content>