<%@ Page Language="vb" AutoEventWireup="false" ValidateRequest="false" EnableEventValidation="false" CodeBehind="ArchiveWhatsAppCaseDetail.aspx.vb" Inherits="EmailAgentInterface_Panels.ArchiveWhatsAppCaseDetail"
 
   MasterPageFile="~/Supervisor_Panel/CaseDetailMaster.Master"%>
<%@ MasterType VirtualPath="~/Supervisor_Panel/CaseDetailMaster.Master" %>

 <asp:Content ID="contentPageHeader" ContentPlaceHolderID="cphHead" runat="server">
         <script src="../scripts/LoginTime_Timer.js"></script>
     <link href="../css/WhatsappCaseDetailPage.css" rel="stylesheet" />     
    <link href="../css/chat.css" rel="stylesheet" />
  
</asp:Content>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server" >
    
    <script>
     
        function TransDataFunc() {

            var caseID = document.getElementById("<%= hdnCaseId.ClientID %>").value;
            
            var obj = {};

            obj.CaseID = caseID;
            
            $.ajax({

                type: "POST",
                url: "ArchiveWhatsAppCaseDetail.aspx/GetCaseInfo",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {
                    HideLoadingDiv();
                    if (msg.d != '') {
                        if (msg.d.substring(0, 11) == "Exception: ") {
                            alert(msg.d);

                        }
                        else {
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
                                
                            }

                        }
                    }
                },
                error: function (data, status, jqXHR) {  var err = JSON.parse(data.responseText); alert(err.Message); }
            });

        };

       
        function ShowLoadingDiv()
        {
            document.getElementById("loadingdiv").style.display = "";
        }

        function HideLoadingDiv()
        {
            document.getElementById("loadingdiv").style.display = "none";
        }


        
           

    </script>
   
    <input type="hidden" id="selected_CaseSubject" runat="server" />
    <input type="hidden" id="selected_CaseStatus" runat="server" /> 
    <input type="hidden" id="selected_CaseOwnedBy"  runat="server" />
    <input type="hidden" id="selected_CaseId" runat="server" />
    <input type="hidden" id="hdnCaseType" runat="server" />
    <input type="hidden" id="hdnCaseId" runat="server" />
     <input type="hidden" id="hdnUserID" runat="server" />
    <input type="hidden" id="hdnChannelId" runat="server" />
    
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
        <div class="col-lg-3 col-md-3 col-sm-3 lefttdiv" style="overflow:scroll">
            <div>
                <div>
                    <h4 style="padding-top:10px;"><asp:Label ID="lblSenderName" runat="server" Text="Label"></asp:Label></h4>
                    <table class="tableLeftSideUpperData table-condensed table-responsive" runat="server">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Contact" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblSenderContact" Enabled="false" runat="server" Text="-"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="CRN"></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblCRN" Enabled="false" runat="server" Text="-" ></asp:Label>
                               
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
                                
                            </td>
                        </tr>                       
                    </table>                
                    <hr style="color:black;"/>
                </div>            
                <div>
                <h4 style="padding: 10px;">
                    <asp:Label ID="Label16" runat="server" Text="History:"></asp:Label></h4>
                <br />
                <asp:Repeater ID="rptRelatedCases" runat="server">
                    <ItemTemplate>
                        <a href="#" style="text-decoration:none;color: #012401;" class="leftRelatedCases clickRelatedCase" data-casesubject='<%# Eval("Subject") %>' data-caseownedby='<%# Eval("ownedby") %>' data-casestatus='<%# Eval("statusCheck") %>'  data-caseid='<%# Eval("CaseId")  %>'>
                            <tr>
                               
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

        <div class="col-lg-9 col-md-9 col-sm-9">
            <div class="well-new">
                
                                
                <div id="preEmailDiv" class="preEmailDiv" runat="server" style="height:690px;"> 
                <div>
                   
                    <h4><img src="../Images/whatsapp.png" style="width:15px;height:15px;"/>&nbsp;<asp:Label ID="lblEmailSubject" runat="server" Text="Subject"></asp:Label></h4>
                        <small><asp:Label ID="lblDat" runat="server" Text="Label"></asp:Label></small>
                                           
                </div>
                    <div>
                    <ul id="chatli" style="width:90%;overflow-y: scroll;position:absolute;height:580px;">    </ul>
                        </div>
                </div>                
                <br />
                                                   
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
   
    
   
    <script type="text/javascript"> 
        
        
        function reloadPage() {
            location.assign("ArchiveWhatsAppCaseDetail.aspx?id=" + document.getElementById('<%= hdnCaseId.ClientID %>').value);
        };

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
        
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
                    url: 'ArchiveWhatsAppCaseDetail.aspx/GetCaseInfo',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    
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
       
        
    </script>
</asp:Content>