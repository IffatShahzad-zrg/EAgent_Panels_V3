<%@ Page Language="vb" AutoEventWireup="false" ValidateRequest="false" EnableEventValidation="false" CodeBehind="Facebook_Case_Detail.aspx.vb" Inherits="EmailAgentInterface_Panels.Facebook_Case_Detail"
 
   MasterPageFile="~/Supervisor_Panel/CaseDetailMaster.Master"%>
<%@ MasterType VirtualPath="~/Supervisor_Panel/CaseDetailMaster.Master" %>

 <asp:Content ID="contentPageHeader" ContentPlaceHolderID="cphHead" runat="server">
         <script src="../scripts/LoginTime_Timer.js"></script>
     <script src="../scripts/Settings.js"></script>
      <script src="../scripts/sweetalert.min.js"></script>
     <link href="../css/WhatsappCaseDetailPage.css" rel="stylesheet" />     
    <link href="../css/chat.css" rel="stylesheet" />
  
</asp:Content>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server" >
    
    <script>
        var WaitResponseTimer;
        var FinalThankyouMsgTimer;
         var GetNewMessageTimer;                      

         function sendIsCustomerThereMsg() {
             SendMessage("WaitResponse");
             window.clearTimeout(WaitResponseTimer);
             FinalThankyouMsgTimer = setTimeout("CustomerAbondonedAlert()", document.getElementById('<%= hdnFinalThankyouMsg.ClientID %>').value * 1000);
         };
     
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
         ws.onopen = function () {
            
        };                        
        
        ws.close = function () {
            alert("Connection closed");
        };

        ws.onmessage = function (evt) {
            GetNewMessageFunc();
        };

        function GetNewMessageFunc() {
            window.clearTimeout(GetNewMessageTimer);                                      

            var obj = {};

            obj.CaseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;

            $.ajax({

                type: "POST",
                url: "Facebook_Case_Detail.aspx/GetMessage",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {
                    if (msg.d != '') {
                        var obj = JSON.parse(msg.d)

                        for (i = 0 ; i < obj.length ; i++) {
                            if (obj[i].Type.toUpperCase() == 'IMAGE')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><img src='" + obj[i].Body + "' style=\"height:350px;object-fit:contain;\" /><p>" + obj[i].Caption + "</p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'PTT' || obj[i].Type.toUpperCase() == 'AUDIO')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><audio controls style=\"width:100%\"><source src='" + obj[i].Body + "' /></audio><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'VIDEO')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj[i].Body + "' /></video><p>" + obj[i].Caption + "</p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'LOCATION')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p><a href=\"https://www.google.com/maps?q=" + obj[i].Body.split(';')[0] + ',' + obj[i].Body.split(';')[1] + "&hl=es&z=14&amp;\" target=\"_blank\"><img src='../Images/location.jpg' style='width:30px;'/> Location</a></p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else if (obj[i].Type.toUpperCase() == 'DOCUMENT')
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p><a href=\"" + obj[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj[i].FileName + "</a></p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            else
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p style=\"word-break:break-word;\">" + obj[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj[i].CreatedDate + "</small></p></div></div></li>";
                            
                            CreatedDate = obj[i].CreatedDate;
                            RecID = obj[i].RecID;
                            document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight;
                        }
                            
                        if (obj.length > 0) {
                            
                            $("#myWorkcodesModal").modal("hide");
                            window.clearTimeout(WaitResponseTimer);
                            window.clearTimeout(FinalThankyouMsgTimer);
                            var audio = new Audio("../Images/Ring2.mpeg");
                           
                        }
                        GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                            
                                                          
                    }
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }

            });
        };

            
        function TransDataFunc() {

            var caseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;
            
            var obj = {};

            obj.CaseID = caseID;
            
            $.ajax({

                type: "POST",
                url: "Facebook_Case_Detail.aspx/GetCaseInfo",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {
                    HideLoadingDiv();
                    if (msg.d != '') {
                          
                        var obj = JSON.parse(msg.d);

                        document.getElementById('chatli').innerHTML = "";

                        for (i = 0 ; i < obj.Chat.length ; i++) {

                            if (obj.Chat[i].Type.toUpperCase() == 'INTERACTIVE' || obj.Chat[i].Type.toUpperCase() == 'BUTTON') {
                                document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj-lftn macro\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                            }
                            else {
                                if (obj.Chat[i].Direction == "IN") {                
                                    
                                    if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\" /><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'PTT' || obj.Chat[i].Type.toUpperCase() == 'AUDIO')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><audio controls style=\"width:100%\"><source src='" + obj.Chat[i].Body + "' /></audio><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'LOCATION')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p><a href=\"https://www.google.com/maps?q=" + obj.Chat[i].Body.split(';')[0] + ',' + obj.Chat[i].Body.split(';')[1] + "&hl=es&z=14&amp;\" target=\"_blank\"><img src='../Images/location.jpg' style='width:30px;'/> Location</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    
                                    else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else
                                    
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                }
                                else {
                                    
                                    if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\"/><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>"
                                    else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>"
                                    else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>";
                                    else
                                        document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>"
                                }
                            }
                            CreatedDate = obj.Chat[i].CreatedDate;
                            RecID = obj.Chat[i].RecID;
                        }

                        setTimeout(function () { document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight; }, 200);
                        GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                    }
                     
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }

            });

        };                                   

        function SendMessage(Msg)
        {
            var Boody = ""
            if (Msg == 'msg' && document.getElementById("<%= txtBody.ClientID%>").value.trim() == "")
                return;
            caseRedirect();
            
                                                                                                   
            var obj = {};
            
            obj.CaseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;
            obj.ChatID =document.getElementById("<%= lblChatId.ClientID%>").title;
            obj.SenderName = document.getElementById("<%= txtFromName.ClientID%>").value;
            obj.EmailTo = document.getElementById("<%= lblSenderAddress.ClientID%>").title;
            obj.Body = document.getElementById("<%= txtBody.ClientID%>").value;
            obj.subject = document.getElementById("<%= lblEmailSubject.ClientID%>").innerText;
            obj.fromn = document.getElementById("<%= txtFrom.Clientid%>").value;
            obj.AgentID = document.getElementById("<%= hdnUserID.Clientid%>").value;
            obj.ChannelId = document.getElementById("<%= hdnChannelId.Clientid%>").value; 
            obj.GroupId = document.getElementById("<%= hdnGroupID.Clientid%>").value;
            obj.Status = document.getElementById("<%= lblStatus.Clientid%>").innerText;
                                                
            obj.Msg = Msg;
            ShowLoadingDiv();
            window.clearTimeout(WaitResponseTimer);
            $.ajax({

                type: "POST",
                url: "Facebook_Case_Detail.aspx/SendMessage",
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
                       
                        document.getElementById('chatli').innerHTML = document.getElementById('chatli').innerHTML + "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p style=\"word-break:break-word;\">" + json.Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + json.cDate + "</small></p></div></div></div></li>"
                        document.getElementById('<%= lblStatus.ClientID %>').innerText = json.lblStatus;
                        setTimeout(function () { document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight; document.getElementById("<%= txtBody.ClientID%>").value = ""; }, 200);

                        
                        WaitResponseTimer = setTimeout("sendIsCustomerThereMsg()", document.getElementById('<%= hdnWaitForResponse.ClientID %>').value * 1000);
                        GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                        ws.send("CheckMsg");
                        
                    }
                    
                },
               
                   
                error: function (data, status, jqXHR) {  HideLoadingDiv();var err = JSON.parse(data.responseText); alert(err.Message); }

            });
        };

        function sendByEnter(e) {

            var evtobj = window.event? event : e;
            if (evtobj.keyCode == 13 && evtobj.ctrlKey)
            {
                document.getElementById("messagetxtbx").value += "\n";
            }
            else if (e.keyCode == 13)
                SendMessage();

        };


        function SendFile() {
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
                obj.ChatID = document.getElementById("<%= lblChatId.ClientID%>").title;
                obj.SenderName = document.getElementById("<%= txtFromName.ClientID%>").value;
                obj.EmailTo = document.getElementById("<%= lblSenderAddress.ClientID%>").title;
                obj.Body = document.getElementById("<%= txtBody.ClientID%>").value;
               
                obj.subject = document.getElementById("<%= lblEmailSubject.ClientID%>").innerText;
                obj.fromn = document.getElementById("<%= txtFrom.Clientid%>").value;
                obj.AgentID = document.getElementById("<%= hdnUserID.Clientid%>").value;
                obj.ChannelId = document.getElementById("<%= hdnChannelId.Clientid%>").value;
                obj.GroupId = document.getElementById("<%= hdnGroupID.Clientid%>").value;
                obj.Status = document.getElementById("<%= lblStatus.Clientid%>").innerText;
                obj.FileBytes = btoa(new Uint8Array(arrayBuffer).reduce((data, byte) => data + String.fromCharCode(byte), ''));
                obj.FileName = document.getElementById("myfile").files[0].name;

                window.clearTimeout(WaitResponseTimer);

                $.ajax({

                    type: "POST",
                    url: "Facebook_Case_Detail.aspx/SendFile",
                    data: JSON.stringify(obj),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: true,
                    success: function (msg) {
                        if (msg.d.substring(0, 11) == "Exception: ") {
                            alert(msg.d);

                        }
                        else {
                            $('#<%= btnMarkReplied.ClientID %>').css("pointer-events", "auto");
                            $('#<%= btnMarkReplied.ClientID %>').css("background-color", "rgb(72, 147, 72)");

                            $('#<%= btnMarkJunk.ClientID %>').css("pointer-events", "none");
                            $('#<%= btnMarkJunk.ClientID %>').css("background", "grey");
                            HideLoadingDiv();
                            var json = JSON.parse(msg.d);
                            if (json.Status == 'OK') {
                            
                                if (json.Type.toUpperCase() == 'IMAGE')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><img src='" + json.FileURL + "' style=\"height:350px;object-fit:contain;\"/><p><small>" + json.CreatedDate + "</small></p></div></div></div></li>"
                                else if (json.Type.toUpperCase() == 'DOCUMENT')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p><a href=\"" + json.Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + json.FileName + "</a></p><p><small>" + json.CreatedDate + "</small></p></div></div></div></li>"
                                else if (json.Type.toUpperCase() == 'VIDEO')
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + json.FileURL + "' /></video><p><small>" + json.CreatedDate + "</small></p></div></div></div></li>";
                                else
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p style=\"word-break:break-word;\">" + json.Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + json.CreatedDate + "</small></p></div></div></div></li>"
                                document.getElementById('<%= lblStatus.ClientID %>').innerText = json.lblStatus;
                                setTimeout(function () { document.getElementById('chatli').scrollTop = document.getElementById('chatli').scrollHeight; document.getElementById("<%= txtBody.Clientid%>").value = ""; }, 200);
                                GetNewMessageTimer = setTimeout("GetNewMessageFunc()", 2 * 1000);
                                                                 
                                WaitResponseTimer = setTimeout("sendIsCustomerThereMsg()", document.getElementById('<%= hdnWaitForResponse.ClientID %>').value * 1000);
                                ws.send("CheckMsg");
                        
                            }
                        }
                    },
                    error: function (data, status, jqXHR) { HideLoadingDiv(); var err = JSON.parse(data.responseText); alert(err.Message); }

                });

            }

            reader.readAsArrayBuffer(document.getElementById("myfile").files[0]);
            
        };


        function ShowLoadingDiv()
        {
            document.getElementById("loadingdiv").style.display = "";
        };

        function HideLoadingDiv()
        {
            document.getElementById("loadingdiv").style.display = "none";
        };
        
        function SaveData()
        {

            var obj = {};
            obj.AgentID = localStorage.getItem("UserID");
            obj.CaseID = QueryString.i;
            obj.CRN = document.getElementById('crntxtbx').value;
            obj.Company = document.getElementById('companytxtbx').value;
            obj.Notes = document.getElementById('notestxtbx').value;
            obj.WorkCodes = document.getElementById('wcodestxtbx').value;
            obj.Status = document.getElementById('statusselect').value;
            obj.Subject = document.getElementById('subjecttxtbx').value;

            $.ajax({

                type: "POST",
                url: "chat.aspx/SaveData",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {
                    
                    if (msg.d.substring(0, 11) == "Exception: ") {
                        alert(msg.d);

                    }
                    else {
                        if (msg.d == 'OK') {
                            if (obj.Status.toUpperCase() == "CLOSED")
                                ws.send("FeedBack|" + obj.CaseID);
                        }
                    }
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }

            });

        };

    </script>

    <input type="hidden" runat="server" id="strlogtkn" />    
    <input type="hidden" runat="server"  id="sessionTimeout" />
    <input type="hidden" runat="server"  id="hdnfileUploadSizeMB" />
    <input type="hidden" id="selected_CaseSubject" runat="server" />
    <input type="hidden" id="selected_CaseStatus" runat="server" /> 
    <input type="hidden" id="selected_CaseOwnedBy"  runat="server" />
    <input type="hidden" id="selected_CaseId" runat="server" />
                                                                
     <input type="hidden" id="hdnOwndBy" runat="server" />
    <input type="hidden" id="hdnCaseType" runat="server" />
    <input type="hidden" id="hdnExpandWorkcodes" runat="server" />
    <input type="hidden" id="hdnCaseId" runat="server" />
     <input type="hidden" id="hdnUserID" runat="server" />
    <input type="hidden" id="hdnChannelId" runat="server" />
    <input type="hidden" id="hdnGroupID" runat="server" />
    <input type="hidden" id="hdnCaseRedirect" runat="server" />
    <input type="hidden" id="hdnAutoExitFromFacebookCaseAfter" runat="server" />
    <input id="txtFrom" type="hidden" runat="server"/>                          
    <input id="txtFromName" type="hidden" runat="server"/>                          
    <input id="txtTo" runat="server" type="hidden"/>    
    <input type="hidden"  runat="server" id="hdnWaitForResponse" />  
    <input type="hidden"  runat="server" id="hdnFinalThankyouMsg" />

    <asp:Button ID="btnMarkRepliedHdn" runat="server" Text="Button" Style="display:none;" OnClick="btnMarkReplied_Click" />
    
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
    
    <div class="row" id="mainRow" >
        <div class="col-lg-2 col-md-2 col-sm-2 lefttdiv">
            <div>
                <div>
                    <h4 style="padding-top:10px;"><asp:Label ID="lblSenderAddress" runat="server" Text="Label"></asp:Label></h4>
                    <table class="tableLeftSideUpperData table-condensed table-responsive" runat="server">
                        <%--<tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Number" ></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblSenderEmailAddress" Enabled="false" runat="server" Text="-"></asp:Label>
                            </td>
                        </tr>--%>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Phone"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPhone" Enabled="false" runat="server" Text="-"></asp:Label>
                                <asp:TextBox ID="txtPhone" runat="server" Width="100%" onkeypress="return isNumber(event)" Height="30%" style="resize:none;width:80%;display:none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" runat="server" onclick="caseRedirect(); updatePhoneValue();" id="btneditPhone"><span class="fa fa-pencil"  style="font-size:large;color:darkgreen;" /></a>
                                <a href="#" onclick="caseRedirect(); savePhoneValue();" id="btnsavePhone" style="font-size:large;display:none;color:darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="CRN"></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblCRN" Enabled="false" runat="server" Text="-" ></asp:Label>
                                <asp:TextBox ID="txtCRN" runat="server" Height="30%" onkeypress="return isScriptChar(event)"  style="resize:none;width:80%;display:none;" MaxLength="50"></asp:TextBox>
                            </td>
                           <td>
                                <a href="#" runat="server" onclick="caseRedirect(); updateCrnValue();" id="btneditCRN"><span class="fa fa-pencil" style="font-size:large;color:darkgreen;" /></a>
                                <a href="#" onclick="caseRedirect(); saveCrnValue();" id="btnsaveCRN" style="font-size:large;display:none;color:darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                       
                    </table>
                    <hr style="color:black;"/>
                </div>
                <div >
                    <h4><asp:Label ID="Label6" runat="server" Text="Case Information:"></asp:Label></h4>
                    <table class="tableLeftSideUpperData table-condensed" runat="server">
                        <tr>
                            <td >
                                <asp:Label ID="Label18" runat="server" Text="Case Id"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblCaseId" Enabled="false" runat="server" Text="CaseId"></asp:Label>
                            </td>
                        </tr>
                             <tr>
                            <td >
                                <asp:Label ID="Label7" runat="server" Text="Chat Id"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblChatId" Enabled="false" runat="server" Text="ChatId"></asp:Label>
                            </td>
                        </tr>               
                        <tr>
                            <td>
                                <asp:Label ID="Label11" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" Enabled="false" runat="server" Text="Status"></asp:Label>
                            </td>
                        </tr>                        
                            <tr>
                            <td>
                                <asp:Label ID="Label5" runat="server" Text="Owned By"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblOwnedBy" Enabled="false" runat="server" Text="-" ></asp:Label><br /> 
                            </td>
                        </tr>                   
                        
                        <tr>
                            <td>
                                <asp:Label ID="Label12" runat="server" Text="Workcode(s)"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblWrkCode" Enabled="false" runat="server" Text="-" ></asp:Label><br /> 
                            </td>
                        </tr> 
                        <tr>
                            <td>
                                <asp:Label ID="Label8" runat="server" Text="Notes"></asp:Label>
                            </td>
                           
                            <td>
                                <asp:Label ID="lblNote" Enabled="false" runat="server" Text="-" ></asp:Label> 
                            </td>
                        </tr> 
                        <tr>
                            <td>
                                <asp:Label ID="Label21" runat="server" Text="Ref Tag"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRefNo" Enabled="false" runat="server" Text="-" ></asp:Label>
                                <asp:TextBox ID="txtRefNo" runat="server" onkeypress="return isScriptChar(event)" Height="30%" style="width:80%;resize:none;display:none;" MaxLength="50"></asp:TextBox>                                    
                            </td>
                            <td>
                                <a href="#" runat="server" onclick="caseRedirect(); updateRefNoValue();" id="btneditRefNo"><span class="fa fa-pencil" id="refnopencil" runat="server" style="font-size:large;color:darkgreen;" /></a>
                                <a href="#" onclick="caseRedirect(); saveRefNoValue();" id="btnsaveRefNo" style="font-size:large;display:none;color:darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>                       
                    </table>                
                    <hr style="color:black;"/>
                </div>            
                <table class="tablerightSideData table-condensed" style="width:100%;">
                   
                   <tr>                       
                       <td align='center' colspan="2">
                           <a id="btnMarkJunk" href="#" runat="server" style=" border-radius:39px; text-decoration:none; padding:6px; background-color:#489348; color:white; width:100%; display:block;"  onserverclick="btnMarkJunk_ServerClick">Mark as Junk</a>
                       </td>
                   </tr> 
                   
                   
                   <tr>
                       <td align='center' colspan="2">
                           <a href="#" id="btnMarkReplied" runat="server" style="border-radius:39px;text-decoration:none; padding:6px; background-color:grey; color:white; width:100%; display:block;pointer-events:none;" onclick="SendClickCallWorkcodePopup();">Mark as Replied</a>
                            
                       </td>
                   </tr>
                   
               </table>
            </div>            
        </div>

        <div class="col-lg-7 col-md-7 col-sm-7">
            <div class="well-new">
                
                                
                <div id="preEmailDiv" class="preEmailDiv" runat="server"> 
                <div>
                   
                     <h4><img src="../Images/facebook.png" style="width:15px;height:15px;"/>&nbsp;<asp:Label ID="lblEmailSubject" runat="server" Text="Subject"></asp:Label></h4>
                        <small><asp:Label ID="lblDat" runat="server" Text="Label"></asp:Label></small>
                                           
                </div>
                    <div>
                    <ul id="chatli" style="width:90%;overflow-y: scroll;position:absolute;height:480px;">    </ul>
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
                                    <asp:TextBox ID="txtBody" CssClass="txtBody" placeholder="Type New Message..."  runat="server"  TextMode="MultiLine" ForeColor="Black" Height="80px"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                
                            </td>
                            <td  style="width:5%;">
                                <asp:DropDownList ID="ddlQuickReplies" style="font-family:Arial; border:none;padding:0;float:right; color:black; height:100%;width:65%;" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlQuickReplies_SelectedIndexChanged" ToolTip="Quick Replies"></asp:DropDownList>
                            </td>
                            
                             <td  style="width:5%;">
                                <img src="../Images/clip-512.png" id="attachimage" runat="server" style="padding-right:5px;height: 30px; cursor:pointer; float:right;" onclick="document.getElementById('myfile').click();" title="Send File" />
                                <input type="file" id="myfile" style="display:none;" onchange="SendFile();"/>
                            </td>
                            <td  style="width:5%;">
                               
                                <img src="../Images/arrow.png" id="arrowImage" runat="server" style="float:right;height: 30px; cursor:pointer;" onclick="SendMessage('msg');" title="Send Message" />
                            </td>
                        </tr>
                                          
                    </table>       
                </div>                                   
            </div>
        </div>

        <div class="col-lg-3 col-md-3 col-sm-3 righttdiv">
            <div>
                <h4 style="padding: 10px;">
                    <asp:Label ID="Label16" runat="server" Text="History:"></asp:Label></h4>
                <br />
                <asp:Repeater ID="rptRelatedCases" runat="server">
                    <ItemTemplate>
                        <a href="#" style="text-decoration:none;color: #012401;" class="leftRelatedCases clickRelatedCase" data-casesubject='<%# Eval("Subject") %>' data-caseownedby='<%# Eval("ownedby") %>' data-casestatus='<%# Eval("statusCheck") %>' data-caseon='<%# Eval("CreatedDate")  %>' data-caseid='<%# Eval("CaseId")  %>'>
                            <tr>
                                <td><b>
                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("ChannelIcon") %>'></asp:Label>
                                    &nbsp </b></td>
                                <td>
                                    <asp:Label ID="lblon" runat="server" Text='<%# Eval("cDate") %>'></asp:Label>,</td>
                                
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblsubject" runat="server" Text='<%# Eval("Subject") %>'></asp:Label></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("statusCheck") %>'></asp:Label></td>

                            </tr>
                        </a>
                        <tr>
                            <hr />
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>           
        
    </div>
     
    <div class="modal fade" id="SelectedCase" role="dialog" >
        <div class="modal-dialog" style="overflow-y: initial !important;">                            
            <div class="modal-content" style=" width:100%;">
                <div class="modal-header" style="border-bottom:none;">
                    <button type="button" class="close" data-dismiss="modal" onclick="caseRedirect(); ">&times;</button><br /><br />
                    <h4 class="modal-title" style="font-weight:600;">  
                        <asp:Label ID="lblSelectedCaseModalSubject" runat="server" Text="" style="color:black;"></asp:Label>            
                        
                        <small><asp:Label ID="lblSelectedCaseModalOwnedby" runat="server" Text=", Iffat " style="float:right; color:grey;"></asp:Label></small>
                        <small><asp:Label ID="lblSelectedCaseModalStatus" runat="server" Text="Label" style="float:right; color:grey;"></asp:Label></small>
                    </h4>
                </div>
                <div class="modal-body"  style="height: 500px;overflow-y: auto;">
                    <ul id="selectedcasechatli" style="width:90%;position:absolute;height:480px;list-style-type: none;">    </ul>
                    <%--<div id="ifff">
                    <asp:Repeater ID="rptInside" runat="server">
                        <ItemTemplate>                        
                            <table>
                                <tr style="width:100%">
                                    <td style="width:50%"><span class="cDate"><%# Eval("cDate") %></span></td>
                                    <td style="width:50%;float:right;"><span class="Direction"><%# Eval("Direction") %></span></td>
                                </tr>
                                <tr>
                                    <td style="width:100%" colspan="2"><span class="EmailTo"><%# Eval("EmailTo") %></span></td>
                                </tr>
                                <tr>
                                    <td style="width:100%;"colspan="2"><span class="EmailCC"><%# Eval("EmailCC") %></span></td>
                                </tr>
                                 <tr>
                                    <td style="width:100%;"colspan="2"><span class="EmailBCC"><%# Eval("EmailBCC") %></span></td>
                                </tr>
                                <tr >
                                    <td colspan="2" style="width:100%"><span class="EmailFromName"><%# Eval("EmailFromName") %>, <%# Eval("EmailFrom") %></span></td>
                                </tr>
                                <tr>
                                    <td><hr style="border:none;"/></td>
                                </tr>
                                <tr >
                                    <td colspan="2" style="width:100%">
                                        <span class="EmailBody">
                                            <asp:Label style="color:grey; width:100%;" ID="lblInsideBody" runat="server" Text='<%# Eval("EmailBody") %>'></asp:Label>
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="width:100%">
                                        <hr style="border-bottom:1px solid black"/>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>
                    </asp:Repeater>
                        </div>--%>
                </div>
                <div class="modal-footer" style="background-color:white;border-top:none"></div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="AttachmentModal" role="dialog">
        <div class="modal-dialog" style="overflow-y: initial !important;">                            
            <div class="modal-content">
                <div class="modal-header" style="border-bottom:none;">
                    <button type="button" class="close" data-dismiss="modal" onclick="caseRedirect(); ">&times;</button><br /><br />
                    <h4 class="modal-title" style="font-weight:600;"> 
                        <asp:Label ID="Label9" runat="server" Text="This email transactions has "></asp:Label> 
                        <asp:Label ID="lblAttachmentCount" runat="server" Text="" style="color:black;"></asp:Label>            
                        <asp:Label ID="Label17" runat="server" Text="attachment"></asp:Label>
                    </h4>
                </div>
                <div class="modal-body" style="height: 280px; overflow-y: auto;padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <div id="divAttachmentLinks" runat="server"></div>                                    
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
                   
                    <h2 class="modal-title" style="font-weight:600">Update Workcode(s)</h2>
                </div>
                <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSearchWorkcode" runat="server"></asp:TextBox>
                                    <asp:Button ID="btnSearchWorkcode" runat="server" Text="Search Workcode" onclick="btnSearchWorkcode_Click"/>
                                    <hr />
                                    <asp:TreeView ID="TreeView1" runat="server" ShowCheckBoxes="Leaf" style="overflow:scroll;" CssClass="rightDataLblborder" Height="330px" NodeIndent="10" Font-Size="Medium" >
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
                     <button type="button" data-dismiss="modal" class="btn btn-grey">Cancel</button>
                </div>
            </div>      
        </div>
        </div>
   
    <script type="text/javascript"> 
                                                                                               
        var _AutoExitFromFacebookCaseAfter = document.getElementById('<%= hdnAutoExitFromFacebookCaseAfter.ClientID%>').value;

                                           
        var timeoutHandle = setTimeout(function () {
            window.location.href = document.getElementById('<%= hdnCaseRedirect.ClientID%>').value;
            
        }, _AutoExitFromFacebookCaseAfter * 1000); 

        function resizeTextBox() {
            var txt = document.getElementById('<%= txtBody.ClientID%>')
            txt.style.height = "1px";
            txt.style.height = (1 + txt.scrollHeight) + "px";
        }

        function caseRedirect() {
           
            window.clearTimeout(timeoutHandle);
           
            timeoutHandle = setTimeout(function () {
                window.location.href = document.getElementById('<%= hdnCaseRedirect.ClientID%>').value;
            }, _AutoExitFromFacebookCaseAfter * 1000);
            
        };

        function reloadPage() {
            location.assign("Facebook_Case_Detail.aspx?id=" + document.getElementById('<%= hdnCaseId.ClientID %>').value);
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
        
       

       
        function FileSizePopUp() {
            $("#dialog1").dialog({
                dialogClass: 'noTitleStuff',
                resizable: false,
                dialogClass: 'no-close dialog-dialog',
                closeOnEscape: false,
                open: function (event, ui) {
                    $(".ui-dialog-titlebar-close", ui.dialog | ui).hide();
                    $(".ui-dialog-titlebar").hide();
                },
                buttons: {
                    OK: {
                        class: 'leftOKButton',
                        text: 'OK',
                        click: function () {
                            $(this).dialog("close");
                        }
                    }
                }
            });
        };        

        function ShowPopup() {
            $("#SelectedCase").modal("show");
        };

        function ShowAttachmentPopup() {
            $("#AttachmentModal").modal("show");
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
            document.getElementById("<%= lblSelectedCaseModalSubject.ClientID %>").innerText = document.getElementById("<%= selected_CaseSubject.ClientID %>").value;
            document.getElementById("<%= lblSelectedCaseModalStatus.ClientID %>").innerText = document.getElementById("<%= selected_CaseStatus.ClientID %>").value;
            document.getElementById("<%= lblSelectedCaseModalOwnedby.ClientID %>").innerText = document.getElementById("<%= selected_CaseOwnedBy.ClientID %>").value;
            var caseid = document.getElementById("<%= selected_CaseId.ClientID %>").value;
                       
                var obj = {};
                obj.CaseID = caseid;

                $.ajax({
                    url: 'Facebook_Case_Detail.aspx/GetCaseInfo',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        
                        if (data.d.substring(0, 11) == "Exception: ") {
                            alert(data.d);

                        }
                        else {
                            var obj = JSON.parse(data.d);

                            document.getElementById('selectedcasechatli').innerHTML = "";

                            for (i = 0 ; i < obj.Chat.length ; i++) {

                                if (obj.Chat[i].Direction == "IN") {
                                    
                                    if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\" /><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'PTT' || obj.Chat[i].Type.toUpperCase() == 'AUDIO')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><audio controls style=\"width:100%\"><source src='" + obj.Chat[i].Body + "' /></audio><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'LOCATION')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p><a href=\"https://www.google.com/maps/@" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/location.jpg' style='width:30px;'/> Location</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                    else
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:2px\"><div class=\"text text-l msj macro\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></li>";
                                }
                                else {

                                    if (obj.Chat[i].Type.toUpperCase() == 'IMAGE')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><img src='" + obj.Chat[i].Body + "' style=\"height:350px;object-fit:contain;\"/><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>"
                                    else if (obj.Chat[i].Type.toUpperCase() == 'DOCUMENT')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p><a href=\"" + obj.Chat[i].Body + "\" target=\"_blank\"><img src='../Images/attachment.jpg' style='width:30px;'/> Attachment " + obj.Chat[i].FileName + "</a></p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>"
                                    else if (obj.Chat[i].Type.toUpperCase() == 'VIDEO')
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:auto\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><video controls style=\"height:350px;object-fit:contain;\"><source src='" + obj.Chat[i].Body + "' /></video><p>" + obj.Chat[i].Caption + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>";

                                    else
                                        document.getElementById('selectedcasechatli').innerHTML += "<li style=\"width:100%\"><div style=\"padding:20px\"><div class=\"msj-rta macro\"><div class=\"text text-r\"><p style=\"word-break:break-word;\">" + obj.Chat[i].Body.replace(/\\n/g, '<br/>') + "</p><p><small>" + obj.Chat[i].CreatedDate + "</small></p></div></div></div></li>"
                                }

                                ShowPopup();

                            }
                        }
                    
                    },

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
            
        }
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
            var SenderEmailAddressValue = document.getElementById("<%= lblChatId.ClientID %>").title;//innerText;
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
                    url: 'Facebook_Case_Detail.aspx/btnsaveCRNClick',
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

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
            }
            else {
                alert("Kindly update CRN");
            }
        };
        function savePhoneValue() {
            var PhoneValue = $("#<%= txtPhone.ClientID %>").val();
            var SenderEmailAddressValue = document.getElementById("<%= lblSenderAddress.ClientID %>").title;//.innerText;
            var SenderNameValue = document.getElementById("<%= lblSenderAddress.ClientID %>").title;//innerText;
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;

            if (PhoneValue != "") {
                var obj = {};
                obj.PhoneValue = PhoneValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.SenderNameValue = SenderNameValue;

                $.ajax({
                    url: 'Facebook_Case_Detail.aspx/btnsavePhoneClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "1") {
                            alert('Phone number updated sucessfully.');
                            $('#<%= txtPhone.ClientID %>').val('');
                            if (PhoneValue.length > 8) 
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue.substring(0, 8) + "..";
                                
                            
                            else
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue;

                            document.getElementById('<%= lblPhone.ClientID %>').title = PhoneValue;
                            document.getElementById("<%= txtPhone.ClientID%>").style.display = "none";
                            document.getElementById("<%= btneditPhone.ClientID%>").style.display = "block";
                            document.getElementById("<%= lblPhone.ClientID%>").style.display = "block";
                            document.getElementById("btnsavePhone").style.display = "none";

                        }
                        else  {
                            alert(data.d);
                        }
                        
                    },

                    error: function (data, status, jqXHR) {alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update Phone number");
            }
        };

        
        function saveRefNoValue() {
            var RefNoValue = $("#<%= txtRefNo.ClientID %>").val();
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
            var currentuser = document.getElementById("<%= hdnUserID.ClientID %>").value;
            var StatusValue = document.getElementById("<%= lblStatus.ClientID %>").innerText;

            if (RefNoValue != "") {
                var obj = {};
                obj.RefNoValue = RefNoValue;
                obj.lblCaseIdValue = caseid;
                obj.currentuser = currentuser;
                obj.StatusValue = StatusValue;
                obj.recid = recid;
                $.ajax({
                    url: 'Facebook_Case_Detail.aspx/btnsaveRefNoClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "1") {
                            alert('Reference tag updated sucessfully.');
                                          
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
                                              
                        else  {
                            alert(data.d);
                           
                        }

                        
                    },

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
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
           
            if (confirm("Are you sure to mark case as replied?\r\n\r\nPlease select workcode")) {
                
                $("#myWorkcodesModal").modal("show");               
            }

        };
    </script>
</asp:Content>