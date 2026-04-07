<%@ Page Language="vb" AutoEventWireup="false" ValidateRequest="false" EnableEventValidation="false" CodeBehind="Case_Detail.aspx.vb" Inherits="EmailAgentInterface_Panels.Case_Detail" MasterPageFile="~/Supervisor_Panel/CaseDetailMaster.Master" Async="true"%>
<%@ MasterType VirtualPath="~/Supervisor_Panel/CaseDetailMaster.Master" %>

<asp:Content ID="contentPageHeader" ContentPlaceHolderID="cphHead" runat="server">
        
    <style>
           .ui-autocomplete {
            z-index: 9999 !important;
            position: absolute;
            background: white;
            border: 1px solid #ccc;
            max-height: 200px;
            overflow-y: auto;
        }
    </style>

    
    <link href="../css/CaseDetail.css" rel="stylesheet" />  
    <link href="../css/EmailCaseDetailPage.css" rel="stylesheet" />
    <script src="../scripts/jquery.MultiFile.js"></script>
    <script src="../scripts/LoginTime_Timer.js"></script>
    <script src="../scripts/PreventURLinMultilpeTabs.js"></script>  


</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="Server">
    <style>
        input[type='file'] {
            color: transparent; /* Hides your "No File Selected" */
            /*direction: rtl;*/ /* Sets the Control to Right-To-Left */
        }
    </style>
    <div class="container-fluid h-100">
        <div class="row h-100" id="mainRow">

            <div class="col-lg-2 col-md-3 col-sm-3 d-flex flex-column lefttdiv">



                <div>
                    <h4 style="padding: 10px 10px 0px 10px;">
                        <asp:Label ID="lblSenderName" runat="server" Text="Label"></asp:Label></h4>
                    <table runat="server">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Email"></asp:Label>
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
                                <asp:Label ID="lblCRN" runat="server" Text="-" onclick="updateCrnValue();" Style="cursor: pointer;" ToolTip="Click to edit: "></asp:Label>
                                <asp:TextBox ID="txtCRN" runat="server" Height="30%" onkeypress="return isScriptChar(event)" onkeydown="preventEnterKey(event);" Style="resize: none; width: 80%; display: none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" onclick="caseRedirect(); saveCrnValue();" id="btnsaveCRN" style="font-size: large; display: none; color: darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Contact"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPhone" runat="server" Text="-" onclick="updatePhoneValue();" Style="cursor: pointer;" ToolTip="Click to edit: "></asp:Label>
                                <asp:TextBox ID="txtPhone" runat="server" Width="100%" onkeypress="return isNumber(event)" onkeydown="preventEnterKey(event);" Height="30%" Style="resize: none; width: 80%; display: none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" onclick="caseRedirect(); savePhoneValue();" id="btnsavePhone" style="font-size: large; display: none; color: darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label8" runat="server" Text="Address"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblAddress" runat="server" Text="-" onclick="updateAddressValue();" Style="cursor: pointer;" ToolTip="Click to edit: "></asp:Label>
                                <asp:TextBox ID="txtAddress" runat="server" Width="100%" onkeydown="preventEnterKey(event);" Height="30%" Style="resize: none; width: 80%; display: none;"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" onclick="caseRedirect(); saveAddressValue();" id="btnsaveAddress" style="font-size: large; display: none; color: darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                    </table>

                </div>

                <div>
                    <h4>
                        <asp:Label ID="Label6" runat="server" Text="Case Information:"></asp:Label></h4>
                    <table runat="server">
                        <tr>
                            <td>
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
                            <td colspan="2">
                                <asp:Label ID="lblStatus" Enabled="false" runat="server" Text="Status"></asp:Label>
                            </td>
                        </tr>



                        <tr>
                            <td>
                                <asp:Label ID="Label21" runat="server" Text="Ref#"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRefNo" runat="server" Text="-" onclick="updateRefNoValue();" ToolTip="Click to edit: "></asp:Label>
                                <asp:TextBox ID="txtRefNo" runat="server" onkeypress="return isScriptChar(event)" onkeydown="preventEnterKey(event);" Height="30%" Style="width: 80%; resize: none; display: none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" onclick="caseRedirect(); saveRefNoValue();" id="btnsaveRefNo" style="font-size: large; display: none; color: darkgreen;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                    </table>

                    <table id="tblNotes" runat="server" style="width: 100%; background-color: white; border-radius: 31px 39px;">




                        <tr>
                            <td>

                                <asp:TextBox ID="txtNotes" placeholder="Notes..." runat="server" TextMode="MultiLine" Style="width: 80%; border: none; margin: 3px 0px 0px 8px; resize: none; height: 30px; max-height: 80px; overflow: hidden;"></asp:TextBox>



                            </td>
                            <td style="width: 15%;">
                                <a id="btnUpdateNotes" href="#" runat="server" onclick="caseRedirect(); btnUpdateNotesClick();" title="Update Notes" style="font-size: large; color: darkgreen;"><span class="fa fa-save" /></a>

                            </td>



                        </tr>

                    </table>


                </div>

                <div>

                    <table class="table" style="width: 100%;">
                        <tr>
                            <td colspan="2" align="center" id="btnDelCasetd" runat="server" visible="false">
                                <a id="btnDeleteCase" href="#" runat="server" class="btnLeftPanel" onserverclick="btnDeleteCase_ServerClick" title="Delete">Delete Case</a><%--<img src="../Images/Junk.png" style="width:30px;height:30px;"/></a>--%>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <a id="btnReplyNow" href="#" runat="server" class="action-btn btnLeftPanel" onclick="caseRedirect(); btnReplyNowClick();" title="Reply">Reply </a><%--<img src="../Images/Reply.png" style="width:30px;height:30px;"/></a>                           --%>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <a id="btnReplyAll" href="#" runat="server" class="action-btn btnLeftPanel" onclick="caseRedirect(); btnReplyAllClick();">Reply All</a>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <a id="btnForward" href="#" runat="server" class="action-btn btnLeftPanel" onclick="caseRedirect(); btnForwardClick();" title="Forward">Forward</a><%--<img src="../Images/Forward.png" style="width:30px;height:30px;"/></a>--%>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <a id="btnMarkReadOnly" href="#" runat="server" class="btnLeftPanel" onserverclick="btnMarkReadOnly_ServerClick" visible="false">Mark as Replied</a>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <a id="btnMarkJunk" href="#" runat="server" class="btnLeftPanel" onserverclick="btnMarkJunk_ServerClick" title="Junk">Mark as Junk</a><%--<img src="../Images/Junk.png" style="width:30px;height:30px;"/></a>--%>
                            </td>
                        </tr>

                        <tr id="trAssignTo">

                            <td id="assignToAgenttd" runat="server" colspan="2" align="center">
                                <a id="btnAssignTo" runat="server" href="#" class="btnLeftPanel" onclick="caseRedirect(); btnAssignToClick();" title="Assign to Agent">Assign</a><%--<img src="../Images/Assign-to-Agent-1.png" style="width:30px;height:30px;"/></a>--%>
                            </td>
                        </tr>

                        <tr>
                            <td colspan="2">
                                <select id="ddlAgents" runat="server" style="display: none; width: 100%; text-align: center; padding: 0; height: 20%;"></select>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <asp:Button ID="btnAssign" runat="server" Text="Assign" Style="display: none" class="btnLeftPanel" OnClientClick="return btnAssignClick()" ToolTip="Assign" />
                            </td>
                        </tr>

                    </table>
                </div>

            </div>



            <div class="col-lg-7 col-md-6 col-sm-6 d-flex flex-column middlediv">

                <div id="preEmailDiv" class="preEmailDiv" runat="server">
                    <div class="row">
                        <div class="col-md-9 col-lg-9 col-sm-9">

                            <h4>
                                <img src="../Images/email.png" />&nbsp;<asp:Label ID="lblEmailSubject" runat="server" Text="Subject"></asp:Label></h4>
                            <small>
                                <asp:Label ID="lblCaseCreatedOnDate" runat="server" Text="Label"></asp:Label></small>

                        </div>

                        <div class="col-md-3 col-lg-3 col-sm-3">
                            <a id="btnShowThread" href="#" onclick="ShowThreadClick();" class="btnLeftPanel">Show Thread</a>
                        </div>
                    </div>
                    <%--<div id="row">--%>
                    <ul id="chatli" style="margin: 0; height: 460px; list-style-type: none; overflow-y: scroll;">
                    </ul>
                    <%--</div>--%>
                </div>
                <div id="replyDiv" runat="server" style="display: none;">


                    <div class="email-container">
                        <table class="email-table">
                            <tr>
                                <td class="email-label">From:</td>
                                <td colspan="3">
                                    <asp:TextBox ID="txtFrom" runat="server" CssClass="email-input" Enabled="False" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="email-label">To:</td>
                                <td colspan="3">
                                    <asp:TextBox ID="txtTo" runat="server" CssClass="email-input" Enabled="false" onkeyup="GetEmailAddressList(this)" onkeydown="preventEnterKey(event);"></asp:TextBox>
                                    <button type="button" class="btn-icon fa fa-plus" data-toggle="collapse" data-target="#trCc" title="Add Cc"></button>
                                    <asp:Label ID="lblToFieldError" runat="server" Text="Only One Email Address Allowed in TO Field" ForeColor="Red" Style="display: none;"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trCc" class="collapse">
                                <td class="email-label">Cc:</td>
                                <td colspan="3">
                                    <asp:TextBox ID="txtCc" runat="server" CssClass="email-input" onkeyup="GetEmailAddressList(this)" onkeydown="preventEnterKey(event);"></asp:TextBox>
                                    <button type="button" class="btn-icon fa fa-plus" data-toggle="collapse" data-target="#trBcc" title="Add BCC"></button>
                                </td>
                            </tr>
                            <tr id="trBcc" class="collapse">
                                <td class="email-label">BCC:</td>
                                <td colspan="3">
                                    <asp:TextBox ID="txtBcc" runat="server" CssClass="email-input" onkeyup="GetEmailAddressList(this)" onkeydown="preventEnterKey(event);"></asp:TextBox>
                                </td>
                            </tr>
                            <%--<tr>
            <td>
                <asp:FileUpload ID="FileUpload1" CssClass="file-upload" runat="server" AllowMultiple="true" />
                <div id="fileInfo"></div>
            </td>
             <td class="email-label">
                <asp:CheckBox ID="chkSendAttachments" runat="server" CssClass="email-checkbox" Text="Attachments" />
            </td>
             <td>
                <asp:DropDownList ID="ddlQuickReplies" CssClass="dropdown-quick-reply" runat="server" onchange="InsertQuickReplyFunc(event)"></asp:DropDownList>
            </td>
           
            
           
            <td style="float:right;padding-right:20px;">
                <a href="#" id="btnSendAfterPopUp" runat="server" class="btn-send" style="color:white;text-decoration:none;" onclick="SendButtonClick();" title="Send">
                    Send
                </a>
                <a href="#" id="btnForwardEmail" runat="server" class="btn-forward" style="color:white;text-decoration:none;" onclick="ForwardSendButtonClick();" title="send">
                    Send
                </a>
            </td>
        </tr>--%>

                            <tr class="email-action-row">
                                <td>
                                    <asp:FileUpload ID="FileUpload1" CssClass="file-upload" runat="server" AllowMultiple="true" />
                                    <div id="fileInfo"></div>
                                </td>

                                <td class="email-label">
                                    <asp:CheckBox ID="chkSendAttachments" runat="server"
                                        CssClass="email-checkbox" Text="Attachments" />
                                </td>

                                <td>
                                    <asp:DropDownList ID="ddlQuickReplies" runat="server"
                                        CssClass="dropdown-quick-reply"
                                        onchange="InsertQuickReplyFunc(event)">
                                    </asp:DropDownList>
                                </td>

                                <td class="action-buttons">
                                    <a href="#" id="btnSendAfterPopUp" runat="server"
                                        class="btn-send"
                                        onclick="SendButtonClick();" title="Send">Send
                                    </a>

                                    <a href="#" id="btnForwardEmail" runat="server"
                                        class="btn-forward"
                                        onclick="ForwardSendButtonClick();" title="Send">Send
                                    </a>
                                </td>
                            </tr>

                        </table>
                    </div>


                    <div>
                        <table style="width: 100%">
                            <tr>
                                <td colspan="3">
                                    <textarea id="txtBody" runat="server" class="mceEditor">This.</textarea>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>

            </div>



            <div class="col-lg-3 col-md-3 col-sm-3 d-flex flex-column rightdiv">

                <div id="rightPanelNavBarDiv">
                    <ul class="nav" id="rightPanelNavBar">
                        <li class="nav-item col-md-6" id="AIli" runat="server" visible="false">
                            <a class="nav-link" href="#AI" style="text-decoration: none; color: grey; font-size: 15px; text-align: center;">AI Assistant
                            </a>
                        </li>

                        <li class="nav-item col-md-6">
                            <a class="nav-link" href="#History" style="text-decoration: none; color: green; font-size: 18px; font-weight: bolder; text-align: center;">History
                            </a>
                        </li>
                    </ul>
                    <div id="AI" style="display: none;">
                        <br />
                        <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnAssistServer" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnSuggest" EventName="Click" />
                            </Triggers>
                            <ContentTemplate>
                                <asp:Button ID="btnAssistServer" runat="server" Text="Analyze Email" OnClientClick="showloader();" OnClick="btnAssistServer_ServerClick" class="btnLeftPanel" />

                                <table class="table" runat="server" style="height: 150px;" visible="false" id="tblAIData">
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label5" runat="server" Style="color: red; font-weight: bold;">Disclaimer:</asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label10" runat="server" Style="color: #5f5f0f; font-weight: bold;">The goal is to get external feedback to improve our system. 
                                            The sytem may occasionally generate incorrect or misleading information.
                                            </asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label7" runat="server" Text="Type: " Style="color: green; font-weight: bold; padding: 15px;"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAPIType" runat="server" Text="-"></asp:Label>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Lab7" runat="server" Text="Tone: " Style="color: green; font-weight: bold; padding: 15px;"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAPITone" runat="server" Text="-"></asp:Label>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label14" runat="server" Text="Feel: " Style="color: green; font-weight: bold; padding: 15px;"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAPIFeel" runat="server" Text="-"></asp:Label>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Label ID="Label16" runat="server" Text="Summary: " Style="color: green; font-weight: bold; padding: 15px;"></asp:Label>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Label ID="lblAPISummary" runat="server" Text="-" Style="padding: 15px;"></asp:Label>
                                        </td>

                                    </tr>

                                    <tr id="ReplyTr" runat="server" visible="false">
                                        <td colspan="2">
                                            <asp:Label ID="Label20" runat="server" Text="Response: " Style="color: green; font-weight: bold; padding: 15px;"></asp:Label>
                                        </td>

                                    </tr>
                                    <tr id="trMaxAITries" visible="false">
                                        <td colspan="2">
                                            <asp:Label ID="lblMaxAITries" runat="server" Text="-" Style="padding: 15px; font-weight: bold;"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>

                                        <td colspan="2">
                                            <asp:Label ID="lblAPIReply" runat="server" Text="-" Style="padding: 15px; white-space: pre-wrap;"></asp:Label>
                                        </td>

                                    </tr>



                                </table>
                                <table runat="server" style="width: 100%;">
                                    <tr visible="false" id="trSuggest">
                                        <td colspan="2" align="center">
                                            <asp:Button ID="btnSuggest" runat="server" class="btnLeftPanel" OnClientClick="showloader();" OnClick="btnSuggest_ServerClick" Text="Generate Reply" />
                                        </td>
                                    </tr>
                                    <tr id="trCopyReg" visible="false">
                                        <td align="center">
                                            <a id="btnCopyToBody" runat="server" href="#" class="col-md-6 col-sm-12 btnLeftPanel" onclick="btnCopyClick(); return false;">Paste in reply window</a>
                                            <%-- </td>
                                         <td align="center">--%>
                                            <a id="btnRegenerate" runat="server" class="col-md-6 col-sm-12 btnLeftPanel" onclick="showloader();" onserverclick="btnRegenerate_Click">Regenerate Reply</a>
                                        </td>
                                    </tr>

                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div id="History">

                        <hr />
                        <asp:Repeater ID="rptRelatedCases" runat="server">
                            <ItemTemplate>
                                <a href="#" style="text-decoration: none; color: #012401;" class="leftRelatedCases clickRelatedCase" data-casesubject='<%# Eval("Subject") %>' data-casestatus='<%# Eval("statusCheck") %>' data-caseid='<%# Eval("CaseId")  %>'>
                                    <tr>
                                        <td><b>
                                            <asp:Label ID="Label4" runat="server" Text='<%# Eval("TypeIcon") %>'></asp:Label>
                                            &nbsp </b></td>
                                        <td>
                                            <asp:Label ID="lblon" runat="server" Text='<%# Eval("cDate") %>'></asp:Label></td>
                                        <td>,</td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblsubject" runat="server" Text='<%# Eval("Subject") %>'></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblstatus" Style="float: right;" runat="server" Text='<%# Eval("statusCheck") %>'></asp:Label></td>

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

        </div>
    </div>

    <div class="modal fade" id="SelectedCase" role="dialog">
        <div class="modal-dialog" style="overflow-y: initial !important;">
            <div class="modal-content">
                <div class="modal-header" style="border-bottom: none;">
                    <button type="button" class="close" data-dismiss="modal" onclick="caseRedirect(); ">&times;</button><br />
                    <br />
                    <h4 class="modal-title" style="font-weight: 600;">
                        <asp:Label ID="lblSelectedCaseModalSubject" runat="server" Text="" Style="color: black;"></asp:Label>
                        <small>
                            <asp:Label ID="lblSelectedCaseModalStatus" runat="server" Text="Label" Style="float: right; color: grey;"></asp:Label></small>
                    </h4>
                </div>
                <div class="modal-body" style="height: 450px; overflow-y: auto; padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                    <div id="ifff">
                        <asp:Repeater ID="rptInside" runat="server">
                            <ItemTemplate>
                                <table>
                                    <tr style="width: 100%">
                                        <td style="width: 50%"><span class="cDate"><%# Eval("cDate") %></span></td>
                                        <td style="width: 50%; float: right;"><span class="Direction"><%# Eval("Direction") %></span></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100%" colspan="2"><span class="EmailTo"><%# Eval("EmailTo") %></span></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100%;" colspan="2"><span class="EmailCC"><%# Eval("EmailCC") %></span></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100%;" colspan="2"><span class="EmailBCC"><%# Eval("EmailBCC") %></span></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="width: 100%"><span class="EmailFromName"><%# Eval("EmailFromName") %>, <%# Eval("EmailFrom") %></span></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <hr style="border: none;" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="width: 100%">
                                            <span class="EmailBody">
                                                <asp:Label Style="color: grey; width: 100%;" ID="lblInsideBody" runat="server" Text='<%# Eval("EmailBody") %>'></asp:Label>
                                            </span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="width: 100%">
                                            <hr style="border-bottom: 1px solid black" />
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div class="modal-footer" style="border-top: none"></div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="AttachmentModal" role="dialog">
        <div class="modal-dialog" style="overflow-y: initial !important;">
            <div class="modal-content">
                <div class="modal-header" style="border-bottom: none;">
                    <button type="button" class="close" data-dismiss="modal" onclick="caseRedirect(); ">&times;</button><br />
                    <br />
                    <h4 class="modal-title" style="font-weight: 600;">
                        <asp:Label ID="Label9" runat="server" Text="This email transactions has "></asp:Label>
                        <asp:Label ID="lblAttachmentCount" runat="server" Text="0" Style="color: black;"></asp:Label>
                        <asp:Label ID="Label17" runat="server" Text="attachment"></asp:Label>
                    </h4>
                </div>
                <div class="modal-body" style="height: 280px; overflow-y: auto; padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                    <div id="divAttachmentLinks" runat="server"></div>
                </div>
                <div class="modal-footer" style="border-top: none"></div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="myWorkcodesModal" role="dialog" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header" style="border-bottom: none;">
                    <%--<button type="button" class="close" data-dismiss="modal">&times;</button>--%>
                    <h2 class="modal-title" style="color:darkgrey;">Update Workcode(s)</h2>
                </div>
                <div class="modal-body" style="padding-top: 20px; padding-bottom: 20px; padding-left: 20px; padding-right: 20px">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSearchWorkcode" runat="server"></asp:TextBox>
                            <asp:Button ID="btnSearchWorkcode" runat="server" Text="Search Workcode" OnClick="btnSearchWorkcode_Click" />
                            <hr />
                            <asp:TreeView ID="TreeView1" runat="server" ShowCheckBoxes="Leaf" Style="overflow-y: scroll;" CssClass="treeview" Height="400px" NodeIndent="10" Font-Size="Medium">
                                <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" Font-Bold="True" />
                                <LeafNodeStyle  />
                                <NodeStyle Font-Size="10pt"  HorizontalPadding="1px"
                                    NodeSpacing="0px" VerticalPadding="1px"></NodeStyle>
                                <ParentNodeStyle Font-Bold="False" />
                                <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px" VerticalPadding="0px" />
                            </asp:TreeView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="modal-footer" style="border-top:none; display:flex;">

                <a href="#" onclick="UpdateCodes(this)" id="btnUpdateWorkcode" class="btn btn-grey" style="background-color:#646769; border-radius:5px; width:50%; margin-right:5px; text-align:center;">Update</a>

                <button type="button" data-dismiss="modal" class="btn btn-grey" style="width:50%; margin-left:5px;">Cancel</button>

                    <asp:Button OnClick="btnSaveWC_Click" Style="display: none;" runat="server" CausesValidation="False" ID="btnUpdateWorkcode_hdn" BackColor="#646769" class="btn btn-grey" Text="Update" OnClientClick="return playUpdateWorkcodeAudio();" />

                </div>

            </div>
        </div>
    </div>

    <div style="display: none;">
        <div id="dialog" style="font-size: 10pt; text-align: left; height: 200px; width: 200px;">
            <p>
                <br />
                Exception occured while sending response.<br />
            </p>
        </div>
        <div id="dialog1" style="font-size: 10pt; text-align: left; height: 200px; width: 200px;">
            <p>
                <br />
                File(s) size exceed(s) the limit specified!!<br />
            </p>
        </div>
        <div id="dialog2" style="font-size: 10pt; text-align: left; height: 200px; width: 200px;">
            <p>
                <br />
                Attachment(s) format(s) not allowed!!<br />
            </p>
        </div>
    </div>
       
      <div id="showimage" class="hidden modalBackground" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; z-index: 1;">           
            <img src="../Images/loader-unscreen.gif" style="position: fixed; top: 34%; left: 47%; margin-top: -50px; margin-left: -100px;" />
        </div>
    
    <input type="hidden" runat="server" id="strlogtkn" />
    <input type="hidden" runat="server" id="hdnFwdorReply" />
    <input type="hidden" runat="server" id="hdnEmailTextBody" />
    <input type="hidden" runat="server" id="hdnWhichBtn" />
    <input type="hidden" runat="server" id="hdnAutoCaseExit" />
    <input type="hidden" id="selected_CaseSubject" runat="server" />
    <input type="hidden" id="selected_CaseStatus" runat="server"  />
    <input type="hidden" id="selected_CaseId" runat="server"  />
    <input type="hidden" id="hdnCaseType" runat="server" />
    <input type="hidden" id="hdnReplySent" runat="server"  />
    <input type="hidden" id="hdnexistingCase" runat="server"  />
    <input type="hidden" id="hdnRecentInRecId" runat="server" />
    <input type="hidden" id="hdnClubbedINCount" runat="server"/>
    <input type="hidden" id="hdnCaseId" runat="server" />
    <input type="hidden" id="hdnMailboxID" runat="server" />
    <input type="hidden" id="hdnTypePrompt" runat="server"  />
    <input type="hidden" id="hdnFeelPrompt" runat="server" />
    <input type="hidden" id="hdnTonePrompt" runat="server"  />
    <input type="hidden" id="hdnSummaryPrompt" runat="server" />
    <input type="hidden" id="hdnReplyPrompt" runat="server" />
    <input type="hidden" id="hdnRegenerateReplyPrompt" runat="server" />
    <input type="hidden" id="hdnCaseRedirect" runat="server" />
    <input type="hidden" id="hdnUserID" runat="server"/>
    <input type="hidden" id="hdnShowthreadlimit" runat="server"/>
    <input type="hidden" id="hdnShowForwardCodes" runat="server"/>

    <asp:Button ID="btnMarkRepliedHdn" runat="server" Text="Button" Style="display: none;" OnClick="btnMarkReplied_Click" />
    <asp:Button ID="btnExitCaseOnException" runat="server" Text="Button" Style="display: none;" OnClick="btnExitCaseOnException_Click" />
    <asp:Button ID="btnForwardNoWC" runat="server" Style="display: none;" Text="Close" OnClick="btnForwardEmail_ServerClick" />
    <asp:Button ID="btnSaveWC" runat="server" Text="Button" Style="display: none;" OnClick="btnSaveWC_Click"/>

    <audio src="../audio/Click-OK.mp3" id="clickOkAudio" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickUpdateSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickUpdateFail" style="display:none"></audio>

   <script src="../tinymce/tinymce.min.js"></script>
    <script type="text/javascript">


        document.addEventListener("DOMContentLoaded", function () {
            const fileUpload = document.getElementById("<%= FileUpload1.ClientID %>");
            const fileInfo = document.getElementById("fileInfo");

            fileUpload.addEventListener("change", function () {
                fileInfo.innerHTML = "";
                if (fileUpload.files.length > 0) {
                    const file = fileUpload.files[0];
                    fileInfo.textContent = "Selected: " + file.name;
                } else {
                    fileInfo.textContent = "No file selected.";
                }
            });
        });

        document.addEventListener("DOMContentLoaded", function () {
            var txtTo = document.getElementById("<%= txtTo.ClientID%>");
            var lblError = document.getElementById("<%= lblToFieldError.ClientID%>");

            txtTo.addEventListener("input", function () {
                var value = txtTo.value;
                var emailList = value.split(";").filter(function (item) {
                    return item.trim() !== "";
                });

                if (emailList.length > 1) {
                    lblError.style.display = "inline";
                } else {
                    lblError.style.display = "none";
                }

            });
        });

        $('#rightPanelNavBar a').click(function () {
            $('#rightPanelNavBar a').css({ "color": "grey", "font-size": "15px", "font-weight": "normal" });
            $('#History').hide();
            $('#AI').hide();
            $('#rightPanelNavBar').show();
            $($(this).attr('href')).show();
            $(this).css({ "color": "green", "font-size": "18px", "font-weight": "bolder" });
            document.getElementById('boddy').scrollTop = 0;
        });

        var timeoutHandle = "";
        caseTimeout();


        function caseRedirect() {
            window.clearTimeout(timeoutHandle);
            caseTimeout();
        };

        function caseTimeout() {
            timeoutHandle = setTimeout(function () {
                $.ajax({

                    type: "POST",
                    url: "Case_Detail.aspx/caseTimeout",
                    data: "",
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

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

        $(document).ready(function () {
            //var heights = $(".well-new").map(function () {
            //    return $(this).height();
            //}).get();

            //maxHeight = Math.max.apply(null, heights);
            //$(".well-new").height(maxHeight);
            //$(".well-new").css({ "background-color": "white" ,"color":"black","font-family":"Arial","border-radius":"27px 31px"});
            $('a[href$=_SkipLink]').each(function () {
                $(this).remove();
            });

        });
        function btnCopyClick() {
            var wnhichBtnValue = document.getElementById("<%=hdnWhichBtn.ClientID %>").value;

             $('#<%=btnCopyToBody.ClientID %>').css("pointer-events", "none");
             $('#<%=btnCopyToBody.ClientID %>').css("background-color", "grey");
             $('#<%=btnRegenerate.ClientID %>').css("pointer-events", "none");
             $('#<%=btnRegenerate.ClientID %>').css("background-color", "grey");

             var newtxtBodyText = document.getElementById("<%=lblAPIReply.ClientID %>").innerHTML + tinymce.get('ctl00_cphPageContent_txtBody').getContent();
             tinymce.get('<%= txtBody.ClientID %>').setContent(document.getElementById("<%=lblAPIReply.ClientID %>").innerHTML + tinymce.get('ctl00_cphPageContent_txtBody').getContent());
            if (wnhichBtnValue == "")
                btnReplyNowClick();

        };


        function callAliveTimeTimer(Login_Timer_Interval) {
            StartAliveTimeTimer(Login_Timer_Interval);
        };



        function TransDataFunc(count, funcname) {

            var caseID = document.getElementById("<%=hdnCaseId.ClientID %>").value;
             var MailboxID = document.getElementById("<%=hdnMailboxID.ClientID %>").value;

             var obj = {};
             obj.CaseId = caseID;
             obj.count = count;
             obj.MailboxId = MailboxID;
             obj.UserId = document.getElementById("<%=hdnUserID.ClientID %>").value;
            $.ajax({

                type: "POST",
                url: "Case_Detail.aspx/EmailTransactionsData",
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

                            for (i = 0; i < obj.Chat.length; i++) {
                                if (obj.Chat[i].EmailBCC == "Notes") {
                                    document.getElementById('chatli').innerHTML += "<li style=\"width:100%\"><div style=\"border-bottom:thin solid black;\"><table style=\"table-layout:fixed;width:100%;\"><tr><td><span class=\"colLbl1\" style=\"width:80%\">NOTE</span></td><td><span class=\"colLbl1\" style=\"float:right;\">" + obj.Chat[i].cDate + "</span><span class=\"colLbl1\" style=\"float:right;\">" + obj.Chat[i].SentBy + "</span></td></tr><tr><td colspan=\"2\"><span class=\"colLbl1\" style=\"width:100%;word-wrap: break-word;\">" + obj.Chat[i].EmailBody + "</span></td></tr></table></div></li>";
                                }
                                else {
                                    if (obj.Chat[i].Direction == 'IN')//alert(obj.Chat[i].IfAttach);
                                    {
                                        if (obj.Chat[i].IfAttach == true) {
                                            if (count == 1 && i == 0) {
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td><td></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            }
                                            else {
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td><td></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            }
                                        }
                                        else {
                                            if (count == 1 && i == 0) {
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            }
                                            else {
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailTo + ' </span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + obj.Chat[i].AssignedPriority + '</span></td></tr></table></div><div class="col-lg-12 col-md-12 col-xs-12" style=" background-color: #3e8b57;"><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            }
                                        }
                                    }
                                    else {
                                        if (obj.Chat[i].IfAttach == true) {
                                            if (count == 1 && i == 0)
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            else
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td><td  style="width:2%;"><a href="#" style="float:right;" onclick="attachclip(' + obj.Chat[i].RecId + ');" ><img src="../Images/Attach.png" style="width:90%;height:90%;"/></a></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                        }
                                        else {
                                            if (count == 1 && i == 0)
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" style="display:block;" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                            else
                                                document.getElementById('chatli').innerHTML += '<li style="width:100%"><div><table class="chatTable"><tr><td style="width:30%;"><span class="colLbl"> ' + obj.Chat[i].EmailFromName + '</span></td><td style="width:20%;"><span class="colLbl" style="float:right;">' + obj.Chat[i].cDate + '</span></td></tr><tr><td><span class="colLbl" >' + obj.Chat[i].EmailCC + ' </span></td><td><span class="colLbl" style="float:right;">' + obj.Chat[i].Direction + '</span></td></tr><tr><td><span class="colLbl">' + obj.Chat[i].EmailBCC + '</span></td><td></td></tr></table></div><div><button type="button" id="' + obj.Chat[i].RecId + '" class="collapsible" onclick="collapsibleClick(this);"><i class="ace-icon fa fa-eye"></i></button><div class="row content" id="midblockDiv">' + obj.Chat[i].EmailBody + '</div></div></li>';
                                        }
                                    }
                                }
                            }



                            setTimeout(function () { document.getElementById('chatli').parentElement.scrollTop = document.getElementById('chatli').parentElement.scrollHeight; }, 200);

                        }
                    }
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
            });
        };






        function ShowThreadClick() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            var count = 1;
            if (document.getElementById("btnShowThread").innerText == "Show Thread") {
                document.getElementById("btnShowThread").innerText = "Hide Thread"
                count = document.getElementById("<%=hdnShowthreadlimit.ClientID %>").value;
            }
            else {
                document.getElementById("btnShowThread").innerText = "Show Thread";
                count = 1;
            }

            document.getElementById('chatli').style.display = 'block';
            document.getElementById('<%= replyDiv.ClientID %>').style.display = 'none';

            TransDataFunc(count, "ShowThreadClick");
        };


        function GetEmailAddressList(elem) {
            var prefixText = document.getElementById(elem.id).value;
            var txtFromText = document.getElementById("<%=txtFrom.ClientID %>").value;

            $("#" + elem.id).autocomplete({
                minLength: 0,
                source: function (request, response) {
                    var obj = {};
                    obj.prefixText = request.term.split(/;\s*/).pop();
                    obj.txtFromText = txtFromText;

                    $.ajax({
                        url: 'Case_Detail.aspx/GetEmailAddressList',
                        data: JSON.stringify(obj),
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            var responseData = JSON.parse(data.d);

                            isDicAllowed = responseData.IsDicAllowed;

                            let lastTerm = extractLast(request.term);
                            response($.ui.autocomplete.filter(responseData.EmailAddresses, lastTerm));
                        },
                        error: function (data, status, jqXHR) {
                            var err = JSON.parse(data.responseText);
                            alert(err.Message);
                        }
                    });
                },
                focus: function () {
                    return false;
                },
                select: function (event, ui) {
                    var terms = split(this.value);
                    terms.pop();
                    terms.push(ui.item.value);
                    terms.push("");
                    this.value = terms.join(";");
                    return false;
                }
            });
        }



        function split(val) {
            return val.split(/;/);

        };

        function extractLast(term) {

            return split(term).pop();
        };

        function UpdateCodes(elem) {
            var i = 0;
            $('#<%= TreeView1.ClientID %> input[type=checkbox]:checked').each(function () {
                i++;
            });

            if (i != 0) {
                document.getElementById('btnUpdateWorkcode').style.display = 'none';
                document.getElementById("<%= btnUpdateWorkcode_hdn.ClientID %>").click(); 
            }
            else {
                $("#myWorkcodesModal").modal("show");
            }
        };

        function EmailSentPopUp() {
            document.getElementById("<%= btnMarkRepliedHdn.ClientID %>").click();
        };

        function EmailSentExceptionPopUp(exception) {
            $("#dialog").inn = "<p><br/>" + exception + "<br/></p>";
            $("#dialog").dialog({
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
                            if (confirm(exception)) { document.getElementById("<%= btnExitCaseOnException.ClientID %>").click(); }
                        }
                    }
                }
            });
        };

        function FileSizePopUp(chck) {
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
                            var txtcctext = document.getElementById('<%=txtCc.ClientID %>').value;
                             var txtbcctext = document.getElementById('<%=txtBcc.ClientID %>').value;
                             if (chck == "ReplyNow") {
                                 btnReplyNowClick();
                             }
                             else if (chck == "Forward") {
                                 btnForwardClick();
                             }

                             else {
                                 btnReplyAllClick();
                             }
                             document.getElementById('<%=txtCc.ClientID %>').value = txtcctext;
                             document.getElementById('<%=txtBcc.ClientID %>').value = txtbcctext;
                         }
                     }
                 }
             });
        };

        function FileNotAllowedPopUp(chck) {

            $("#dialog2").dialog({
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
                            var txtcctext = document.getElementById('<%=txtCc.ClientID %>').value;
                            var txtbcctext = document.getElementById('<%=txtBcc.ClientID %>').value;

                            if (chck == "ReplyNow") {
                                btnReplyNowClick();


                            }
                            else if (chck == "Forward") {
                                btnForwardClick();
                            }

                            else {
                                btnReplyAllClick();
                            }
                            document.getElementById('<%=txtCc.ClientID %>').value = txtcctext;
                            document.getElementById('<%=txtBcc.ClientID %>').value = txtbcctext;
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

        relatedcase();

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
            $.ajax({
                url: 'Case_Detail.aspx/btnSelectCaseClick',
                data: JSON.stringify(obj),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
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
                            $(".EmailFromName", table).html("From: " + trnsaction.find("EmailFromName").text() + " , " + trnsaction.find("EmailFrom").text());
                            $(".EmailBody", table).html(trnsaction.find("EmailBody").text());
                            $("#ifff").append(table).append("<br />");
                            table = $("#ifff table").eq(0).clone(true);

                        });
                        ShowPopup();
                    }

                    else {
                        alert(data.d);
                    }
                },

                error: function (data, status, jqXHR) { alert(data.responseText); }
            });

        };


        function attachclip(recid) {

            var obj = {};
            obj.recid = recid;
            obj.userid = document.getElementById("<%= hdnUserID.ClientID %>").value;
            $.ajax({
                url: 'Case_Detail.aspx/btnAttachClick',
                data: JSON.stringify(obj),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (data) {
                    if (data.d != "") {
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
                            for (i = 0; i < obj.Attachments.length; i++) {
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

                error: function (data, status, jqXHR) { alert(data.responseText); }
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

        function playMarkReadButtonAudio() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            setTimeout(function () {
                __doPostBack('<%= btnMarkReadOnly.UniqueID %>', '');
            }, 400);
        }

        function btnForwardClick() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }

            // Highlight Forward only
            $('.action-btn').removeClass('is-active');
            $('#<%= btnForward.ClientID %>').addClass('is-active');

           // Enable other buttons
           $('#<%= btnReplyNow.ClientID %>, #<%= btnReplyAll.ClientID %>').css('pointer-events', 'auto');

           // Enable To field
           $('#<%= txtTo.ClientID %>').prop('disabled', false).val('');
           $('#<%= txtCc.ClientID %>').val('');







           // Button visibility
           $('#<%= btnForwardEmail.ClientID %>').show();
           $('#<%= btnSendAfterPopUp.ClientID %>').hide();







           // Layout toggles
           $('#chatli').hide();


           $('#<%= replyDiv.ClientID %>').show();








           document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Forward"
           document.getElementById("<%=hdnWhichBtn.ClientID %>").value = "Forward";

          <%--  $('#<%= btnForward.ClientID %>').css("pointer-events", "none");
            $('#<%= btnForward.ClientID %>').css("background-color", "grey");
            $('#<%= btnReplyNow.ClientID %>').css("pointer-events", "auto");
            $('#<%= btnReplyNow.ClientID %>').css("background-color", "rgb(72, 147, 72)");
            $('#<%= btnReplyAll.ClientID %>').css("pointer-events", "auto");
            $('#<%= btnReplyAll.ClientID %>').css("background-color", "rgb(72, 147, 72)");

    
            $('#<%= txtTo.ClientID %>').prop('disabled', false);
            document.getElementById("<%=txtTo.ClientID %>").value = '';
            document.getElementById("<%=txtCc.ClientID %>").value = '';
            document.getElementById('<%= btnForwardEmail.ClientID %>').style.display = 'block';
            document.getElementById('<%= btnSendAfterPopUp.ClientID %>').style.display = "none";--%>

          <%--  document.getElementById('chatli').style.display = 'none';
            document.getElementById('<%= replyDiv.ClientID %>').style.display = 'block';--%>

        };

        function MutipleToEmailsNotAllowed() {
            alert("Only One Email Address allowed in the 'TO' Field");
        }



        function btnReplyNowClick() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }






            // Highlight Reply Now only
            $('.action-btn').removeClass('is-active'); // remove highlight from all
            $('#<%= btnReplyNow.ClientID %>').addClass('is-active'); // highlight Reply Now

            // Enable other buttons (Forward and Reply All) if case is not 'Outbound'
            const existingCase = document.getElementById('<%= hdnexistingCase.ClientID %>').value;
            if (existingCase !== 'Outbound') {
                $('#<%= btnForward.ClientID %>, #<%= btnReplyAll.ClientID %>').css('pointer-events', 'auto');
            }

            // Reset "To" and "Cc" fields
            $('#<%= txtTo.ClientID %>').prop('disabled', true); // default disabled, will fill via AJAX



            $('#<%= txtCc.ClientID %>').val('');


            // Toggle buttons visibility
            $('#<%= btnForwardEmail.ClientID %>').hide();
            $('#<%= btnSendAfterPopUp.ClientID %>').show();

            // Toggle layout
            $('#chatli').hide();
            $('#<%= replyDiv.ClientID %>').show();

            // Hidden fields



            $('#<%= hdnFwdorReply.ClientID %>').val("Reply");
            $('#<%= hdnWhichBtn.ClientID %>').val("ReplyNow");














            $.ajax({
                url: 'Case_Detail.aspx/btnReplyClick',
                data: JSON.stringify({
                    txtFromText: document.getElementById("<%= txtFrom.ClientID %>").value,
                    CaseId: document.getElementById("<%= hdnCaseId.ClientID %>").value,
                }),
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    try {
                        var obj = typeof res.d === "string" ? JSON.parse(res.d) : res.d;
                        var sender = obj[0].SenderAddress;
                        var receiver = obj[0].ReceiverMailbox;
                        var emailFrom = obj[0].EmailFrom;
                        var direction = obj[0].Direction.toLowerCase();
                        var status = obj[0].Status.toLowerCase();
                        var emailTo = obj[0].EmailTo;
                        var hdnFwdorReply = document.getElementById("<%= hdnFwdorReply.ClientID%>").value;
                         var existCase = document.getElementById("<%= hdnexistingCase.ClientID %>").value;
                         console.log(hdnFwdorReply);
                         console.log(existCase);

                         console.log("Sender Name:", sender);
                         console.log("Receiver Mailbox:", receiver);
                         console.log("EmailFrom", emailFrom);
                         console.log("Direction", direction);
                         console.log("Status", status);
                         console.log("EmailTo", emailTo);

                         if (document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting" && direction == "outbound") {
                             document.getElementById("<%= txtTo.ClientID %>").value = emailTo;
                            $('#<%= txtTo.ClientID %>').prop('disabled', true);
                        }
                        else if (direction == "outbound") {
                            document.getElementById("<%= txtTo.ClientID %>").value = receiver;
                            $('#<%= txtTo.ClientID %>').prop('disabled', true);

                        }
                        else if (direction == "out") {
                            if (document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting") {
                                document.getElementById("<%= txtTo.ClientID %>").value = emailTo;
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                            } else {
                                document.getElementById("<%= txtTo.ClientID %>").value = receiver;
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                            }

                        }
                        else if (document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting" && direction == 'in') {
                            if (status == "markasread") {
                                document.getElementById("<%= txtTo.ClientID %>").value = emailFrom;
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                            }
                            else {
                                document.getElementById("<%= txtTo.ClientID %>").value = emailFrom;
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                            }
                        }
                        else {
                            if (direction == "in") {
                                document.getElementById("<%= txtTo.ClientID %>").value = emailFrom;
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                            }
                            else {
                                document.getElementById("<%= txtTo.ClientID %>").value = receiver;
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                            }
                        }
                    } catch (e) {
                        console.error("Invalid response format:", res.d);
                        alert("Unexpected error occurred while parsing data.");
                    }
                },
                error: function (xhr, status, error) {
                    console.error("AJAX Error:", status, error);
                    console.log("Response:", xhr.responseText);
                    alert("AJAX call failed: " + error);
                }
            });

            document.getElementById("<%= txtCc.ClientID %>").value = '';
            document.getElementById("<%= hdnWhichBtn.ClientID %>").value = "ReplyNow";
            document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Reply";
            document.getElementById('<%= btnForwardEmail.ClientID %>').style.display = 'none';
            document.getElementById('<%= btnSendAfterPopUp.ClientID %>').style.display = "block";
            document.getElementById('chatli').style.display = 'none';
            document.getElementById('<%= replyDiv.ClientID %>').style.display = "block";
        }


        function btnReplyAllClick() {
            var audio = document.getElementById("clickOkAudio");
            if (audio) {
                audio.volume = 0.5;
                audio.play();
            }
            var obj = {};
            obj.txtFromText = document.getElementById("<%=txtFrom.ClientID %>").value;
            obj.CaseId = document.getElementById("<%= hdnCaseId.ClientID %>").value
            $.ajax({
                url: 'Case_Detail.aspx/btnReplyAllClick',
                data: JSON.stringify(obj),
                type: "POST",
                contentType: "application/json; charset=utf-8",

                dataType: "json",
                success: function (msg) {
                    if (msg.d != '') {
                        if (msg.d.substring(0, 11) == "Exception: ") {
                            alert(msg.d);
                        }
                        else {

                            var txtFromAdd = document.getElementById("<%= txtFrom.ClientID %>").value;
                            var obj = JSON.parse(msg.d);

                            var tooo = obj[0].EmailTo.toLowerCase()
                                .replace(txtFromAdd.toLowerCase(), '')
                                .replace(";;", ";")
                                .replace(/^;|;$/g, "")


                            var from = obj[0].EmailFrom.toLowerCase();
                            var status = obj[0].Status.toLowerCase();
                            var emailCC = obj[0].EmailCC.trim();
                            var direction = obj[0].Direction;
                            var sender = obj[0].Sender


                            console.log(
                                "tooo is : ", tooo,
                                "From is :", from,
                                "Email CC is :", emailCC,
                                "Direction is:", direction,
                                "Sender is :", sender
                            );

                            if (tooo && document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting") {
                                console.log("Condition 1 hit");
                                $('#<%= txtTo.ClientID %>').prop('disabled', true);
                                    if (document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting" && status == "markasread") {
                                        document.getElementById("<%= txtTo.ClientID%>").value = from;
<%--                                        document.getElementById("<%=txtCc.ClientID %>").value = from + ";" + " " + tooo + ';' + " " + emailCC;--%>
                                    document.getElementById("<%=txtCc.ClientID %>").value = tooo + ';' + " " + emailCC;
                                }
                                else if (document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting" && direction == "Outbound") {
                                    document.getElementById("<%= txtTo.ClientID%>").value = tooo;
<%--                                        document.getElementById("<%=txtCc.ClientID %>").value = tooo + ';' + " " + emailCC;--%>
                                    document.getElementById("<%=txtCc.ClientID %>").value = emailCC;
                                }
                                else if (document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting" && direction == "OUT") {
                                    document.getElementById("<%= txtTo.ClientID%>").value = tooo;
<%--                                        document.getElementById("<%=txtCc.ClientID %>").value = tooo + ';' + " " + emailCC;--%>
                                    document.getElementById("<%=txtCc.ClientID %>").value = emailCC;
                                }
                                else {
                                    document.getElementById("<%= txtTo.ClientID%>").value = sender;
                                    document.getElementById("<%=txtCc.ClientID %>").value = sender + ';' + " " + emailCC;
					  
										 

                                }

                            }
                            else if (tooo) {
                                console.log("Condition 2 hit")
                                document.getElementById("<%= txtTo.ClientID%>").value = from;
                                document.getElementById("<%=txtCc.ClientID %>").value = tooo + ';' + " " + emailCC;
                            }
                            else if (from && document.getElementById("<%= hdnexistingCase.ClientID %>").value == "OutboundExisting") {
                                    console.log("Condition 3 hit");
                                    $('#<%= txtTo.ClientID %>').prop('disabled', true);
                                    document.getElementById("<%= txtTo.ClientID%>").value = from;
                                    <%--document.getElementById("<%=txtCc.ClientID %>").value = from + ';' + emailCC;--%>
                                    document.getElementById("<%=txtCc.ClientID %>").value = emailCC;
                                }
                                else {
                                    console.log("Condition 4 hit");
                                    $('#<%= txtTo.ClientID %>').prop('disabled', true);
                                    document.getElementById("<%= txtTo.ClientID%>").value = from;
                                        document.getElementById("<%=txtCc.ClientID %>").value = emailCC;
                                }

                            document.getElementById("<%=txtBcc.ClientID %>").value = obj[0].EmailBCC;
                            document.getElementById("<%=hdnWhichBtn.ClientID %>").value = "ReplyAll";
                            <%--$('#<%= btnReplyAll.ClientID %>').css("pointer-events", "none");
                            $('#<%= btnReplyAll.ClientID %>').css("background-color", "grey");
                            $('#<%= btnForward.ClientID %>').css("pointer-events", "auto");
                            $('#<%= btnForward.ClientID %>').css("background-color", "rgb(72, 147, 72)");
                            $('#<%= btnReplyNow.ClientID %>').css("pointer-events", "auto");
                            $('#<%= btnReplyNow.ClientID %>').css("background-color", "rgb(72, 147, 72)");--%>

                            document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Reply"
                         <%--   document.getElementById('<%= btnForwardEmail.ClientID %>').style.display = 'none';
                            document.getElementById('<%= btnSendAfterPopUp.ClientID %>').style.display = "block";
                            document.getElementById('chatli').style.display = 'none';
                            document.getElementById('<%= replyDiv.ClientID %>').style.display = 'block';--%>



							
$('.action-btn').removeClass('is-active');
                            $('#<%= btnReplyAll.ClientID %>').addClass('is-active');

                            // Enable other buttons
                            $('#<%= btnForward.ClientID %>, #<%= btnReplyNow.ClientID %>').css('pointer-events', 'auto');



    // Button visibility
    $('#<%= btnForwardEmail.ClientID %>').hide();
    $('#<%= btnSendAfterPopUp.ClientID %>').show();

    // Layout toggles
    $('#chatli').hide();
                            $('#<%= replyDiv.ClientID %>').show();
                            
                        }
                    }
                },

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
           

        };

        function btnUpdateNotesClick() {

          var NotesValue = $("#<%= txtNotes.ClientID %>").val();           
           
            if (NotesValue != "") {
                var obj = {};
                obj.NotesValue = NotesValue;
                obj.recid = $("#<%= hdnRecentInRecId.ClientID %>").val();
                $.ajax({
                    url: 'Case_Detail.aspx/UpdateNotesClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "Notes updated sucessfully.") {
                            alert(data.d);
                            document.getElementById("btnShowThread").innerText = "Hide Thread"
                            document.getElementById("btnShowThread").click();

                            $('#<%= txtNotes.ClientID %>').val('');
                        }

                        else {
                            alert(data.d);

                        }
                    },

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
            }
            else {
                alert("Kindly update any field.");
            }
        };

        function btnAssignToClick() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            document.getElementById("trAssignTo").style.display = "none";
             document.getElementById("<%= btnAssign.ClientID %>").style.display = "block";
            document.getElementById("<%= ddlAgents.ClientID %>").style.display = "block";

            <%--   $('#<%= btnForward.ClientID %>').css("pointer-events", "auto");
            $('#<%= btnForward.ClientID %>').css("background-color", "rgb(72, 147, 72)");
            $('#<%= btnReplyNow.ClientID %>').css("pointer-events", "auto");
            $('#<%= btnReplyNow.ClientID %>').css("background-color", "rgb(72, 147, 72)");
            $('#<%= btnReplyAll.ClientID %>').css("pointer-events", "auto");
            $('#<%= btnReplyAll.ClientID %>').css("background-color", "rgb(72, 147, 72)");--%>
            $('#<%= btnAssignTo.ClientID %>').css("pointer-events", "none");
            $('#<%= btnAssignTo.ClientID %>').css("background-color", "grey");
            $.ajax({

                type: "POST",
                url: 'Case_Detail.aspx/bindDdlAgents',
                data: {},
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                success: function (msg) {
                    var obj = JSON.parse(msg.d)                  

                    for (i = 0 ; i < obj.Agents.length ; i++) {
                       
                        $('#<%= ddlAgents.ClientID %>').append($('<option/>', {
                            value: obj.Agents[i].userid,
                            text: obj.Agents[i].username
                        }));
                        
                    }
                },
                error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }

            });
         };


        <%--function btnAssignClick() {
            var assignAudio = document.getElementById("clickOkAudio");
            if (assignAudio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                assignAudio.play();
            }
            var ddlSelValue = $("#<%= ddlAgents.ClientID %>").val();

            if (ddlSelValue == "-1") {
                var selectAgentException = document.getElementById("clickUpdateFail");
                if (selectAgentException) {
                    selectAgentException.play();
                    setTimeout(function () {
                        alert("Select any agent to assign");
                        return false; // 🔹 stop further action
                    },500)
                    
                }
                else {
                    alert("Select any agent to assign");
                    return false; // 🔹 stop further action
                }
            }
            else {
                var obj = {};
                obj.AgentName = $("#<%= ddlAgents.ClientID %> option:selected").text();
                obj.AgentId = $("#<%= ddlAgents.ClientID %>").val();
                obj.StatusValue = document.getElementById("<%= lblStatus.ClientID %>").innerText;
                obj.caseId = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
                obj.CustomerEmail = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;
                obj.EmailSubject = document.getElementById("<%= lblEmailSubject.ClientID %>").innerText;
                obj.hdnRecentInRecId = document.getElementById("<%= hdnRecentInRecId.ClientID %>").value;

        $.ajax({
            url: 'Case_Detail.aspx/btnAssignClick',
            data: JSON.stringify(obj),
            type: "POST",
            contentType: "application/json; charset=utf-8",
            headers: {
                "slogToken": $("#<%= strlogtkn.ClientID %>").val()
            },
            dataType: "json",
            success: function (data) {
                if (data.d == "1") {
                    if (confirm("Case assigned to agent.")) {
                        var audio = document.getElementById("clickUpdateSuccess");
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            setTimeout(function () {
                                window.location.href = "<%= Session("homeIconPath") %>";
                            }, 500)
                        }
                        else {
                            window.location.href = "<%= Session("homeIconPath") %>";
                        }
                    }
                }
                else {
                    var audioFailed = document.getElementById("clickUpdateFail");
                    if (audioFailed && localStorage.getItem("audioEnabled") !== "false") {
                        audioFailed.volume = 0.5;
                        audioFailed.play();
                        setTimeout(function () {
                            alert(data.d);
                        },500)
                    } else {
                        alert(data.d);
                    }
                   
                }
            },
            error: function (data, status, jqXHR) {
                var audioFailed = document.getElementById("clickUpdateFail");
                if (audioFailed && localStorage.getItem("audioEnabled") !== "false") {
                    audioFailed.volume = 0.5;
                    audioFailed.play();
                    setTimeout(function () {
                        alert(data.responseText);
                    }, 500)
                } else {
                    alert(data.responseText);
                }
            }
        });

                return false; // 🔹 important: stop page postback
            }
        }--%>


       function btnAssignClick() {
            var assignAudio = document.getElementById("clickOkAudio");
            if (assignAudio && localStorage.getItem("audioEnabled") !== "false") {
                assignAudio.volume = 0.5;
                assignAudio.play();
            }
             var ddlSelValue = $("#<%= ddlAgents.ClientID %>").val();

            if (ddlSelValue == "-1") {
                var selectAgentException = document.getElementById("clickUpdateFail");
                if (selectAgentException && localStorage.getItem("audioEnabled") !== "false") {
                    selectAgentException.volume = 0.5;
                    selectAgentException.play();
                    alert("Select any agent to assign")

                } else {
                    alert("Select any agent to assign")
                }
            }
            else {

                var obj = {};
                obj.AgentName =$("#<%= ddlAgents.ClientID %> option:selected").text();
                obj.AgentId = $("#<%= ddlAgents.ClientID %>").val();
                obj.StatusValue = document.getElementById("<%= lblStatus.ClientID %>").innerText;
                obj.caseId = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
                obj.CustomerEmail = document.getElementById("<%=lblSenderEmailAddress.ClientID %>").title;
                obj.EmailSubject = document.getElementById("<%=lblEmailSubject.ClientID %>").innerText;
                obj.hdnRecentInRecId = document.getElementById("<%=hdnRecentInRecId.ClientID %>").value;
                $.ajax({
                    url: 'Case_Detail.aspx/btnAssignClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "1") {
                            if (confirm("Case assigned to agent.")) {
                                window.location.href = "<%= Session("homeIconPath") %>";
                            }
<%--                                window.location.href = "<%= Session("homeIconPath") %>";--%>
                        }

                        else {
                            var audioFailed = document.getElementById("clickUpdateFail");
                            if (audioFailed && localStorage.getItem("audioEnabled") !== "false") {
                                audioFailed.volume = 0.5;
                                audioFailed.play();
                                setTimeout(function () {
                                    alert(data.d);
                                }, 500)
                            } else {
                                alert(data.d);
                            }
                        }
                    },
                    error: function (xhr, status, error) {
                        var audioFailed = document.getElementById("clickUpdateFail");
                        if (audioFailed && localStorage.getItem("audioEnabled") !== "false") {
                            audioFailed.volume = 0.5;
                            audioFailed.play();
                            setTimeout(function () {
                                alert(xhr.responseText);
                            }, 500)
                        } else {
                            alert(xhr.responseText);
                        }
                    }
                });
            }
        };

        function updateCrnValue() {
            $("#<%= txtCRN.ClientID %>").val(document.getElementById("<%= lblCRN.ClientID%>").title.replace("Click to edit: ",""));
            document.getElementById("<%= txtCRN.ClientID%>").style.display = "block";
            document.getElementById("<%= lblCRN.ClientID%>").style.display = "none";
            document.getElementById("btnsaveCRN").style.display = "block";
        };

        function updatePhoneValue() {
            $("#<%= txtPhone.ClientID %>").val(document.getElementById("<%= lblPhone.ClientID%>").title.replace("Click to edit: ",""));
            document.getElementById("<%= txtPhone.ClientID%>").style.display = "block";
            document.getElementById("<%= lblPhone.ClientID%>").style.display = "none";
            document.getElementById("btnsavePhone").style.display = "block";
        };

        function updateAddressValue() {
            $("#<%= txtAddress.ClientID %>").val(document.getElementById("<%= lblAddress.ClientID%>").title.replace("Click to edit: ",""));
            document.getElementById("<%= txtAddress.ClientID%>").style.display = "block";
            document.getElementById("<%= lblAddress.ClientID%>").style.display = "none";
            document.getElementById("btnsaveAddress").style.display = "block";
        };

        function updateRefNoValue() {
            $("#<%= txtRefNo.ClientID %>").val(document.getElementById("<%= lblRefNo.ClientID%>").title.replace("Click to edit: ",""));
            document.getElementById("<%= txtRefNo.ClientID%>").style.display = "block";
            document.getElementById("<%= lblRefNo.ClientID%>").style.display = "none";
            document.getElementById("btnsaveRefNo").style.display = "block";
        };

        function saveCrnValue() {
            var CRNValue = $("#<%= txtCRN.ClientID %>").val();
            var SenderEmailAddressValue = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;//innerText;
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
            var StatusValue = document.getElementById("<%= lblStatus.ClientID %>").innerText;
            var recid = document.getElementById("<%= hdnRecentInRecId.ClientID %>").value;

            if (CRNValue != "") {
                var obj = {};
                obj.CRNValue = CRNValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.caseid = caseid;
                obj.StatusValue = StatusValue;
                obj.recid = recid;

                $.ajax({
                    url: 'Case_Detail.aspx/saveCRN',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "CRN updated sucessfully.") {
                            alert(data.d);
                            $('#<%= txtCRN.ClientID %>').val('');
                            if (CRNValue.length > 8)
                                document.getElementById('<%= lblCRN.ClientID %>').innerText = CRNValue.substring(0, 8) + "..";

                            else
                                document.getElementById('<%= lblCRN.ClientID %>').innerText = CRNValue;

                            document.getElementById('<%= lblCRN.ClientID %>').title = "Click to edit: " + CRNValue;
                            document.getElementById("<%= txtCRN.ClientID%>").style.display = "none";
                            document.getElementById("<%= lblCRN.ClientID%>").style.display = "block";
                            document.getElementById("btnsaveCRN").style.display = "none";
                            document.getElementById('<%= lblStatus.ClientID %>').innerText = 'Pending';
                            $('#<%= btnMarkJunk.ClientID %>').css("pointer-events", "none");
                            $('#<%= btnMarkJunk.ClientID %>').css("background", "grey");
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
            var SenderEmailAddressValue = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;//.innerText;
            var SenderNameValue = document.getElementById("<%= lblSenderName.ClientID %>").title;

            if (PhoneValue != "") {
                var obj = {};
                obj.PhoneValue = PhoneValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.SenderNameValue = SenderNameValue;

                $.ajax({
                    url: 'Case_Detail.aspx/savePhone',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "Contact updated sucessfully.") {
                            alert(data.d);
                            $('#<%= txtPhone.ClientID %>').val('');
                            if (PhoneValue.length > 8)
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue.substring(0, 8) + "..";
                            else
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue;

                            document.getElementById('<%= lblPhone.ClientID %>').title = "Click to edit: " + PhoneValue;
                            document.getElementById("<%= txtPhone.ClientID%>").style.display = "none";
                            document.getElementById("<%= lblPhone.ClientID%>").style.display = "block";
                            document.getElementById("btnsavePhone").style.display = "none";

                        }

                        else {
                            alert(data.d);

                        }
                    },

                    error: function (data, status, jqXHR) { alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update contact");
            }
        };

        function saveAddressValue() {
            var AddressValue = $("#<%= txtAddress.ClientID %>").val();
             var SenderEmailAddressValue = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;
             var SenderNameValue = document.getElementById("<%= lblSenderName.ClientID %>").title;

             if (PhoneValue != "") {
                 var obj = {};
                 obj.AddressValue = AddressValue;
                 obj.SenderEmailAddressValue = SenderEmailAddressValue;
                 obj.SenderNameValue = SenderNameValue;

                 $.ajax({
                     url: 'Case_Detail.aspx/saveAddress',
                     data: JSON.stringify(obj),
                     type: "POST",
                     contentType: "application/json; charset=utf-8",
                     headers: {
                         "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "Address updated sucessfully.") {
                            alert(data.d);
                            $('#<%= txtAddress.ClientID %>').val('');
                            if (AddressValue.length > 8)
                                document.getElementById('<%= lblAddress.ClientID %>').innerText = AddressValue.substring(0, 8) + "..";
                            else
                                document.getElementById('<%= lblAddress.ClientID %>').innerText = AddressValue;

                            document.getElementById('<%= lblAddress.ClientID %>').title =  "Click to edit: " + AddressValue;
                            document.getElementById("<%= txtAddress.ClientID%>").style.display = "none";
                            document.getElementById("<%= lblAddress.ClientID%>").style.display = "block";
                            document.getElementById("btnsaveAddress").style.display = "none";

                        }

                        else {
                            alert(data.d);

                        }
                    },

                    error: function (data, status, jqXHR) { alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update Address");
            }
        };

        function saveRefNoValue() {
            var RefNoValue = $("#<%= txtRefNo.ClientID %>").val();
            
            if (RefNoValue != "") {
                var obj = {};
                obj.RefNoValue = RefNoValue;
                obj.lblCaseIdValue = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
                obj.currentuser = document.getElementById("<%= hdnUserID.ClientID %>").value;
                obj.StatusValue =  document.getElementById("<%= lblStatus.ClientID %>").innerText;
                obj.recid =  document.getElementById("<%= hdnRecentInRecId.ClientID %>").value;
                $.ajax({
                    url: 'Case_Detail.aspx/saveRefNo',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "Reference tag updated sucessfully.") {
                            alert(data.d);
                            $('#<%= txtRefNo.ClientID %>').val('');

                            if (RefNoValue.length > 8)
                                document.getElementById('<%= lblRefNo.ClientID %>').innerText = RefNoValue.substring(0, 8) + "..";

                            else
                                document.getElementById('<%= lblRefNo.ClientID %>').innerText = RefNoValue;

                            document.getElementById('<%= lblStatus.ClientID %>').innerText = "Pending";
                            document.getElementById('<%= lblRefNo.ClientID %>').title = "Click to edit: " + RefNoValue;
                            document.getElementById("<%= txtRefNo.ClientID%>").style.display = "none";
                            document.getElementById("<%= lblRefNo.ClientID%>").style.display = "block";
                            document.getElementById("btnsaveRefNo").style.display = "none";
                        }


                        else {
                            alert(data.d);

                        }
                    },

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
            }

            else {
                alert("Kindly update Reference Tag");
                return;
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
        function SendButtonClick() {
            var audio = document.getElementById("clickOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Reply"
                    if (confirm("Please select workcode")) {
                        $("#myWorkcodesModal").modal("show");
                    }
                }, 500)
            } else {
                document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Reply"
                if (confirm("Please select workcode")) {
                    $("#myWorkcodesModal").modal("show");
                }
            }
            
        };

        <%--function ForwardSendButtonClick() {
           
            if(document.getElementById("<%=hdnShowForwardCodes.ClientID %>").value == true){
                document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Forward"
                if (confirm("Please select workcode")) {
                    $("#myWorkcodesModal").modal("show");
                }
            }

            else {
                document.getElementById("<%= btnForwardNoWC.ClientID %>").click();
            }
        };--%>
        function ForwardSendButtonClick() {
            var audio = document.getElementById("clickOkAudio");

            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    var showForwardCodes = document.getElementById("<%=hdnShowForwardCodes.ClientID %>").value.toLowerCase() === "true";

                    if (showForwardCodes) {
                        document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Forward";
                        if (confirm("Please select workcode")) {
                            $("#myWorkcodesModal").modal("show");
                        }
                    } else {
                        document.getElementById("<%= btnForwardNoWC.ClientID %>").click();
                    }
                }, 500)
            } else {
                var showForwardCodes = document.getElementById("<%=hdnShowForwardCodes.ClientID %>").value.toLowerCase() === "true";

                if (showForwardCodes) {
                    document.getElementById('<%= hdnFwdorReply.ClientID %>').value = "Forward";
                    if (confirm("Please select workcode")) {
                        $("#myWorkcodesModal").modal("show");
                    }
                } else {
                    document.getElementById("<%= btnForwardNoWC.ClientID %>").click();
                }
            }

            
        };


        function downloadAttachmentFunc(fileName, finalBase64, Direction) {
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

        function InsertQuickReplyFunc(evt) {
            
            var selectedQuickReply = evt.target.value;
            var updatedQuickReplyText = ""
            if (selectedQuickReply != "") {
                var obj = {};
                obj.selectedQuickReply = selectedQuickReply;               
                obj.SenderEmailAddress = document.getElementById("<%=lblSenderEmailAddress.ClientID %>").title;
                obj.caseID = document.getElementById("<%= lblCaseId.ClientID %>").innerText;
                obj.Status = document.getElementById('<%= lblStatus.ClientID %>').innerText;
                obj.RefNo = document.getElementById("<%= lblRefNo.ClientID%>").title;
                $.ajax({
                    url: 'Case_Detail.aspx/insertSmartTemplate',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        updatedQuickReplyText = data.d;
                        var cursorPos = $('#ctl00_cphPageContent_txtBody').prop('selectionEnd');
                        
                        var newtxtBodyText =  updatedQuickReplyText + tinymce.get('ctl00_cphPageContent_txtBody').getContent();

                        tinymce.get('<%= txtBody.ClientID %>').setContent(newtxtBodyText);
                    },

                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
            }

        };
       


         document.addEventListener("DOMContentLoaded", function () {
             tinymce.init({
                 license_key: 'gpl',
                 selector: "textarea.mceEditor",
                 plugins: "lists searchreplace table",
                 toolbar: "blocks fontfamily fontsize undo redo bold italic underline strikethrough table align lineheight numlist bullist indent outdent",
                 statusbar: false,
                 menubar: false,
                 setup: function (editor) {
                     editor.on('init', function () {
                        //editor.getBody().style.backgroundColor = isDark ? '#1e1e1e' : '#ffffff';
                         // editor.getBody().style.color = isDark ? '#d4d4d4' : '#000000';
                        
                         editor.getBody().style.backgroundColor = '#c2c9cf';
                        
                             
                     });
                 }
             });
        });

        
        //function tinyInitialize() {
        //    tinymce.init({
               
        //        plugins: [
        //          // Core editing features
        //          'anchor', 'autolink', 'charmap', 'codesample', 'emoticons', 'image', 'link', 'lists', 'media', 'searchreplace', 'table', 'visualblocks', 'wordcount',
        //          // Your account includes a free trial of TinyMCE premium features
        //          // Try the most popular premium features until Oct 23, 2024:
        //          'checklist', 'mediaembed', 'casechange', 'export', 'formatpainter', 'pageembed', 'a11ychecker', 'tinymcespellchecker', 'permanentpen', 'powerpaste', 'advtable', 'advcode', 'editimage', 'advtemplate', 'ai', 'mentions', 'tinycomments', 'tableofcontents', 'footnotes', 'mergetags', 'autocorrect', 'typography', 'inlinecss', 'markdown',
        //        ],
        //        toolbar: 'undo redo | blocks fontfamily fontsize | bold italic underline strikethrough | link image media table mergetags | addcomment showcomments | spellcheckdialog a11ycheck typography | align lineheight | checklist numlist bullist indent outdent | emoticons charmap | removeformat',
        //        tinycomments_mode: 'embedded',
        //        tinycomments_author: 'Author name',
        //        mergetags_list: [
        //          { value: 'First.Name', title: 'First Name' },
        //          { value: 'Email', title: 'Email' },
        //        ],
        //        ai_request: (request, respondWith) => respondWith.string(() => Promise.reject('See docs to implement AI Assistant')),
        //    });
        //}

        function playUpdateWorkcodeAudio() {
            var audio = document.getElementById("clickUpdateSuccess");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.currentTime = 0;
                audio.volume = 0.5;
                audio.play();
            }

            setTimeout(function () {
                __doPostBack('<%= btnSaveWC.UniqueID %>', '');
            }, 400); // 300–500ms is ideal

            return false; // stop default postback
        }

        function preventEnterKey(event) {
            return (event.keyCode != 13);
        }

        function showloader() { $("#showimage").removeClass("hidden"); }
        function hideloader() { $("#showimage").addClass("hidden"); }
    </script>
</asp:Content>