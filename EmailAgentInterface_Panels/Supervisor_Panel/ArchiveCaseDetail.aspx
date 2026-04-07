<%@ Page Language="vb" AutoEventWireup="false" ValidateRequest="false" EnableEventValidation="false" CodeBehind="ArchiveCaseDetail.aspx.vb" Inherits="EmailAgentInterface_Panels.ArchiveCaseDetail"
   MasterPageFile="~/Supervisor_Panel/CaseDetailMaster.Master"%>

<asp:Content ID="contentPageHeader" ContentPlaceHolderID="cphHead" runat="server">
     <link href="../css/EmailCaseDetailPage.css" rel="stylesheet" />
    <script src="../scripts/LoginTime_Timer.js"></script>

    <style type="text/css">
        #timeOut {
            background-color: yellow;
        }
       
        .ui-dialog .ui-dialog-buttonpane {
            text-align: center;
        }

        .ui-dialog .ui-dialog-buttonpane .ui-dialog-buttonset {
            float: none;
        }

        .ui-dialog.dialog-dialog {
            font-family: Arial;    
        }
        .noTitleStuff .ui-dialog-titlebar {
            display:none
        }         
             
    </style>    

    
</asp:Content>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    
       
    <input type="hidden" runat="server"  id="sessionTimeout" /> 
     <input type="hidden" runat="server"  id="hdnRelatedCaseCount" />
    <input type="hidden" runat="server" id="lblCreatedDateHdn" />
   
    <input type="hidden" runat="server" id="hdnshowEmailImagesFromURL" />
    <input type="hidden" id="selected_CaseSubject" runat="server" name = "selected_CaseSubject" value = '' />
    <input type="hidden" id="selected_CaseStatus" runat="server" name = "selected_CaseStatus" value = '' /> 
    <input type="hidden" id="selected_CaseId" runat="server" name = "selected_CaseId" value = '' />
    <input type="hidden" id="hdnCaseType" runat="server" name = "hdnCaseType" value = '' />
     <input type="hidden" id="hdnOwndBy" runat="server" name = "hdnOwndBy" value = '' />
    <input type="hidden" id="hdnCaseId" runat="server" name="hdnCaseId" value =''/>
    <input type="hidden" id="hdnMailboxID" runat="server" />
   <input type="hidden" id="hdnCaseRedirect" runat="server" name="hdnCaseRedirect" value='' />
    <input type="hidden" id="hdnShowThreadLimit" runat="server"  />
    <input type="hidden" id="hdnAutoExitFromEmailCaseAfter" runat="server" />
    <input type="hidden" id="hdnUserID" runat="server" name = "hdnUserID" value = '' />
   
   
    <div class="row" id="mainRow" style="border-bottom:1px solid black;">
        
        <div class="col-lg-3 col-md-3 col-sm-3 lefttdiv" style="height: 680px;">
             
            <div class="well-new">
                <div>
                    <h4 style="padding:10px 10px 0px 10px;"><asp:Label ID="lblSenderName" runat="server" Text="Label"></asp:Label></h4>
                    <table class="tableLeftSideUpperData table-condensed table-responsive" runat="server">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Email" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblSenderEmailAddress" Enabled="false" runat="server" Text="-"></asp:Label>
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
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Contact"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPhone" Enabled="false" runat="server" Text="-"></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label8" runat="server" Text="Address"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblAddress" Enabled="false" runat="server" Text="-"></asp:Label>
                                
                            </td>
                        </tr>
                    </table>
                    
                </div>
                <br />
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
                                <asp:Label ID="Label21" runat="server" Text="Ref#"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRefNo" Enabled="false" runat="server" Text="-" ></asp:Label>
                            </td>
                           
                        </tr>                       
                    </table>                
                    
                     
                </div> 
                
              
               <div>
                    <h4 style="padding:10px;"><asp:Label ID="Label16" runat="server" Text="History:"></asp:Label></h4><br />                                                
                    <asp:Repeater ID="rptRelatedCases" runat="server">
                        <ItemTemplate>
                            <a href="#" style="text-decoration:none;color: #012401;" class="leftRelatedCases clickRelatedCase" data-casesubject='<%# Eval("Subject") %>' data-casestatus='<%# Eval("statusCheck") %>' data-caseon='<%# Eval("CreatedDate")  %>'  data-caseid='<%# Eval("CaseId")  %>'>
                                <tr>
                                    <td><b><asp:Label ID="Label4" runat="server" Text='<%# Eval("TypeIcon") %>'></asp:Label> &nbsp </b></td>  
                                     <td><asp:Label ID="lblon" runat="server" Text='<%# Eval("cDate") %>'></asp:Label></td><td>,</td>                  
                                </tr>
                                <tr> 
                                    <td><asp:Label ID="lblsubject" runat="server"  Text='<%# Eval("Subject") %>'></asp:Label></td>  
                                </tr>
                                 <tr>
                                   <td><asp:Label ID="lblstatus" style="float:right;" runat="server" Text='<%# Eval("statusCheck") %>' ></asp:Label></td>
                                  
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

        <div class="col-lg-9 col-md-9 col-sm-9" >                            
            <div id="preEmailDiv" class="preEmailDiv" runat="server">  
                <div class="row">                    
                    <div class="col-md-8 col-lg-8 col-sm-8">
                           
                        <h4>
                            <img src="../Images/email.png" />&nbsp;<asp:Label ID="lblEmailSubject" runat="server" Text="Subject"></asp:Label></h4>
                        <small><asp:Label ID="lblDat" runat="server" Text="Label"></asp:Label></small> 
                           
                    </div>                                                       
                        
                    <div class="col-md-4  col-lg-4 col-sm-4">  
                        <a id="btnShowThread" href="#" onclick="ShowThreadClick();" style="border-radius:39px;text-align:center;text-decoration:none; border: none;padding:6px;margin:6px; background-color:#489348; color:white; width:50%; display:block;" >Show Thread</a>                                               
                    </div>
                </div>
                <div id ="chatlidiv">
                    <ul id="chatli" style=" width:85%;list-style-type: none;overflow-y: scroll;position:absolute;height:550px;">
                            
                    </ul>                              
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
                        <small><asp:Label ID="lblSelectedCaseModalStatus" runat="server" Text="Label" style="float:right; color:grey;"></asp:Label></small>
                    </h4>
                </div>
                <div class="modal-body" style="height: 450px; overflow-y: auto;padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <div id="ifff">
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
                    </div>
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
                        <asp:Label ID="lblAttachmentCount" runat="server" Text="0" style="color:black;"></asp:Label>            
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
       
        var _AutoExitFromEmailCaseAfter = document.getElementById('<%= hdnAutoExitFromEmailCaseAfter.ClientID%>').value;
        var timeoutHandle = setTimeout(function () {
            window.location.href = document.getElementById('<%= hdnCaseRedirect.ClientID%>').value;
            
        }, _AutoExitFromEmailCaseAfter * 1000); // 300 sec * 1000 ms/sec.

        function caseRedirect() {
            window.clearTimeout(timeoutHandle);
            timeoutHandle = setTimeout(function () {
                window.location.href = document.getElementById('<%= hdnCaseRedirect.ClientID%>').value;
            }, _AutoExitFromEmailCaseAfter * 1000);
        };
       

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

        $(document).ready(function () {
            var heights = $(".well-new").map(function () {
                return $(this).height();
            }).get();

            maxHeight = Math.max.apply(null, heights);
            $(".well-new").height(maxHeight);
            $('a[href$=_SkipLink]').each(function () {
                $(this).remove();
            });
             var obj = {};
             obj.hdnMailboxId = document.getElementById("<%=hdnMailboxID.ClientID %>").value;
          
        });
       
        function callAliveTimeTimer(Login_Timer_Interval) {
            
            StartAliveTimeTimer(Login_Timer_Interval);
        };
        function TransDataFunc(count, funcname) {

            var caseID = document.getElementById("<%=hdnCaseId.ClientID %>").value;
            var MailboxID = document.getElementById("<%=hdnMailboxID.ClientID %>").value;
           
            var obj = {};
            obj.caseid = caseID;
            obj.count = count;
            obj.MailboxID = MailboxID;
            obj.userid = document.getElementById("<%=hdnUserID.ClientID %>").value;
            obj.hdnshowEmailImagesFromURL = document.getElementById("<%=hdnshowEmailImagesFromURL.ClientID %>").value;
            $.ajax({

                type: "POST",
                url: "ArchiveCaseDetail.aspx/EmailTransactionsData",
                data: JSON.stringify(obj),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {
                    
                    if (msg.d != '' && msg.d != null) {
                        if (msg.d.substring(0, 11) == "Exception: ") {
                            alert(msg.d);

                        }
                        else {
                            var obj = JSON.parse(msg.d);

                            document.getElementById('chatli').innerHTML = "";

                            for (i = 0 ; i < obj.Chat.length ; i++) {
                                if (obj.Chat[i].EmailBCC == "Notes") {
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div class=\"col-lg-12 col-md-12 col-xs-12\" style=\"background-color:#ffffed;border-bottom:thin solid black;\"><table style=\"table-layout:fixed;width:100%;\"><tr><td><span class=\"colLbl1\" style=\"width:80%\">NOTE</span></td><td><span class=\"colLbl1\" style=\"float:right;\">" + obj.Chat[i].cDate + "</span><span class=\"colLbl1\" style=\"float:right;\">" + obj.Chat[i].SentBy + "</span></td></tr><tr><td colspan=\"2\"><span class=\"colLbl1\" style=\"width:100%;word-wrap: break-word;\">" + obj.Chat[i].EmailBody + "</span></td></tr></table></div></li>";
                                }
                                else {
                                    if (obj.Chat[i].Direction == 'IN')//alert(obj.Chat[i].IfAttach);
                                    {
                                        if (obj.Chat[i].IfAttach == true) {
                                            if (count == 1 && i == 0)                                                 
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td><td></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            else
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td><td></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                        }
                                        else {
                                            if (count == 1 && i == 0)
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC  + obj.Chat[i].AssignedPriority + '</span></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            else
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                        }
                                    }
                                    else {
                                        if (obj.Chat[i].IfAttach == true) {
                                            if (count == 1 && i == 0)
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            else
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                        }
                                        else {
                                            if (count == 1 && i == 0)
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            else
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div class="col-lg-12 col-md-12 col-xs-12" style="background-color:#3e8b57;"><table style="width:100%;"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                        }
                                    }
                                }
                            }

                            
                        }
                    }
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
            });
        };

        function ShowThreadClick() {
           
            var count = 1;
            if (document.getElementById("btnShowThread").innerText == "Show Thread") {
                document.getElementById("btnShowThread").innerText = "Hide Thread"
                count = document.getElementById("<%= hdnShowThreadLimit.ClientID %>").value;
                
            }
            else {
                document.getElementById("btnShowThread").innerText = "Show Thread";
                count = 1;
            }
            TransDataFunc(count, "ShowThreadClick");
        }
        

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
                    document.getElementById("<%= selected_CaseId.ClientID %>").value = $(this).data('caseid');
                    btnSelectCaseClick();
                }
            }
        };

        function btnSelectCaseClick() {
            document.getElementById("<%= lblSelectedCaseModalSubject.ClientID %>").innerText = document.getElementById("<%= selected_CaseSubject.ClientID %>").value;
            document.getElementById("<%= lblSelectedCaseModalStatus.ClientID %>").innerText = document.getElementById("<%= selected_CaseStatus.ClientID %>").value;

            var caseid = document.getElementById("<%= selected_CaseId.ClientID %>").value;

            var obj = {};
            obj.caseid = caseid;
            obj.userid = document.getElementById("<%=hdnUserID.ClientID %>").value;
            obj.hdnshowEmailImagesFromURL = document.getElementById("<%=hdnshowEmailImagesFromURL.ClientID %>").value;
            $.ajax({
                url: 'ArchiveCaseDetail.aspx/btnSelectCaseClick',
                data: JSON.stringify(obj),
                type: "POST",
                contentType: "application/json; charset=utf-8",
               
                dataType: "json",
                success: function (data) {
                    if (data.d.substring(0, 2) == "1,") {

                        var ddata = data.d.replace(data.d.substring(0, 2), "");

                        var xmlDoc = $.parseXML(ddata);

                        var xml = $(xmlDoc);

                        var trnsactions = xml.find("Table1");

                        var table = $("#ifff table").eq(0).clone(true);

                        $("#ifff table").eq(0).remove();
                        trnsactions.each(function () {
                            var trnsaction = $(this);
                            
                            $(".cDate", table).html(trnsaction.find("cDate").text());
                            $(".Direction", table).html(trnsaction.find("Direction").text());
                            $(".EmailTo", table).html(trnsaction.find("EmailTo").text());
                            $(".EmailCC", table).html(trnsaction.find("EmailCC").text());
                            $(".EmailBCC", table).html(trnsaction.find("EmailBCC").text());
                            $(".EmailFromName", table).html("From: " + trnsaction.find("EmailFromName").text() + " , " +trnsaction.find("EmailFrom").text());
                            $(".EmailBody", table).html(trnsaction.find("EmailBody").text());
                            $("#ifff").append(table).append("<br />");
                            table = $("#ifff table").eq(0).clone(true);

                        });
                        ShowPopup();
                    }

                    else  {
                        alert(data.d);                        
                    }
                },

                error: function (data, status, jqXHR) {  alert(data.responseText); }
            });

        };

        function attachclip(recid) {
            
            var obj = {};
            obj.recid = recid;
            obj.userid = document.getElementById("<%= hdnUserID.ClientID %>").value;
            $.ajax({
                url: 'ArchiveCaseDetail.aspx/btnAttachClick',
                data: JSON.stringify(obj),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                
                dataType: "json",
                success: function (data) {
                    if (data.d !="") {
                        if (data.d == "0") {
                            ShowAttachmentPopup();
                        }
                        else if (data.d == "Authentication Failed") {
                            alert(data.d);
                            
                        }
                        else if (data.d.substring(0, 11) == "Exception: ") {
                            alert(data.d);
                        }
                        else {
                            var obj = JSON.parse(data.d);

                            document.getElementById("<%= lblAttachmentCount.ClientID %>").innerHTML = obj.Attachments.length;
                            var divAttachmentLinks = document.getElementById("<%= divAttachmentLinks.ClientID %>");
                            divAttachmentLinks.innerHTML = "";
                            for (i = 0 ; i < obj.Attachments.length ; i++) {
                                var aTag = document.createElement('a');
                                aTag.setAttribute('href', obj.Attachments[i].AttachmentContent);
                                aTag.innerText = obj.Attachments[i].AttachmentName;
                                divAttachmentLinks.appendChild(aTag);
                                var linebreak = document.createElement("br");
                                divAttachmentLinks.appendChild(linebreak);
                                
                            }
                            ShowAttachmentPopup();
                        }
                    }
                  
                },

                error: function (data, status, jqXHR) {  alert(data.responseText); }
            });
        };
       
        function collapsibleClick(a) {

            var content = a.nextElementSibling;
            if (content.style.display === "block") {
               
                content.style.display = "none";
            } else {

                content.style.display = "block";
            }

        };

        function call_func(fileName, finalBase64, Direction) {
            var link;
            if (Direction == 'URL') {
                link = finalBase64;
            }
            else {
                
                var bytes = Base64ToBytes(finalBase64);

                var blob = new Blob([bytes], { type: "application/octetstream" });

                var isIE = false || !!document.documentMode;
                if (isIE) {
                    window.navigator.msSaveBlob(blob, fileName);
                } else {

                    var url = window.URL || window.webkitURL;
                    link = url.createObjectURL(blob);
                }
            }
            var a = $("<a />");
            a.attr("download", fileName);
            a.attr("href", link)
            a.attr("target", "_blank");

            $("#<%= divAttachmentLinks.ClientID %>").append(a);

            a[0].click();
                        
            a.remove();
            
        };
        function Base64ToBytes(base64) {
            var s = window.atob(base64);
            var bytes = new Uint8Array(s.length);
            for (var i = 0; i < s.length; i++) {
                bytes[i] = s.charCodeAt(i);
            }
            return bytes;
        };
    
       
        
     
        function preventEnterKey(event) {
            return (event.keyCode != 13);
        }
  </script>
</asp:Content>