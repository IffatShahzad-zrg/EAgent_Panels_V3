<%@ Page Language="vb" AutoEventWireup="false" ValidateRequest="false" EnableEventValidation="false" CodeBehind="Case_Detail.aspx.vb" Inherits="EmailAgentInterface_Panels.Case_Detail"
   MasterPageFile="~/Agent_Panel/AgentCaseDetail.Master"%>
<%@ MasterType VirtualPath="~/Agent_Panel/AgentCaseDetail.Master" %>
<%@ Register Assembly="FreeTextBox" Namespace="FreeTextBoxControls" TagPrefix="FTB" %>

 <asp:Content ID="contentPageHeader" ContentPlaceHolderID="cphHead" runat="server">
    <link href="../css/CaseDetailPageUI.css" rel="stylesheet" />
    <script src="../scripts/jquery.MultiFile.js"></script>
    <script src="../scripts/spell.js"></script>

    <style type="text/css">
        #timeOut {
            background-color: yellow;
        }
        /*.leftOKButton {*/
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
        input[type='file'] {
          color: transparent;    /* Hides your "No File Selected" */
          /*direction: rtl;*/        /* Sets the Control to Right-To-Left */
        }      
    </style>    

    
</asp:Content>
<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <input type="hidden" runat="server" id="strlogtkn" />    
    <input type="hidden" runat="server"  id="sessionTimeout" />
    <input type="hidden" id="selected_CaseSubject" runat="server" name = "selected_CaseSubject" value = '' />
    <input type="hidden" id="selected_CaseStatus" runat="server" name = "selected_CaseStatus" value = '' />
    <input type="hidden" id="selected_CaseId" runat="server" name = "selected_CaseId" value = '' />
    <input type="hidden" id="hdnCaseType" runat="server" name = "hdnCaseType" value = '' />
     
    <div style="display:none;">
        <div id="dialog" style="font-size:10pt; text-align:left; height:200px;width:200px; ">
            <p><br/>Your email has been sent successfully.<br/></p>
        </div>
        <div id="dialog1" style="font-size:10pt; text-align:left; height:200px;width:200px; ">
            <p><br/>File(s) size exceed(s) the limit specified!!<br/></p>
        </div>
    </div>
    
    <div class="row" id="mainRow" style="border-bottom:1px solid black;">
        <div class="col-lg-3 col-md-3 left-side-panel" style="background-color: #87b5d096;border:1px solid black;border-bottom:none;color:darkslategrey;height:850px;">
            <div class="well-new">
                <div>
                    <h4 class="underline"><asp:Label ID="lblSenderName" runat="server" Text="Label"></asp:Label></h4>
                    <table class="tableLeftSideUpperData table-condensed" runat="server">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Email"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblSenderEmailAddress" Enabled="false" CssClass="leftDataLblborder" Width="100%" runat="server" Text="Email Address"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="CRN"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCRN" CssClass="leftDataLblborder" Enabled="false" runat="server" Text="CRN#" Width="100%"></asp:Label>
                                <asp:TextBox ID="txtCRN" runat="server" Width="100%" CssClass="leftDataLblborder" Height="30%"  style="resize:none;display:none;" MaxLength="50"></asp:TextBox>
                            </td>
                           <td>
                                <a href="#" onclick="updateCrnValue();" id="btneditCRN"><span class="fa fa-pencil" style="font-size:large;" /></a>
                                <a href="#" onclick="saveCrnValue();" id="btnsaveCRN" style="font-size:large;display:none;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Phone"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPhone" CssClass="leftDataLblborder" Enabled="false" runat="server" Text="-" Width="100%"></asp:Label>
                                <asp:TextBox ID="txtPhone" runat="server" Width="100%" CssClass="leftDataLblborder" onkeypress="return isNumber(event)" Height="30%" style="resize:none;display:none;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td>
                                <a href="#" onclick="updatePhoneValue();" id="btneditPhone"><span class="fa fa-pencil"  style="font-size:large;" /></a>
                                <a href="#" onclick="savePhoneValue();" id="btnsavePhone" style="font-size:large;display:none;"><span class="fa fa-save" /></a>
                            </td>
                        </tr>
                    </table>
                    <hr />
                </div>
                <div>
                    <h4 class="underline"><asp:Label ID="Label6" runat="server" Text="Case Information"></asp:Label></h4>
                    <table class="tableLeftSideUpperData table-condensed" runat="server">
                        <tr>
                            <td>
                                <asp:Label ID="Label18" runat="server" Text="Case Id"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCaseId" CssClass="leftDataLblborder" Enabled="false" runat="server" Text="CaseId" Width="100%"></asp:Label>
                            </td>
                        </tr>                        
                        <tr>
                            <td>
                                <asp:Label ID="Label11" runat="server" Text="Current Status"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" CssClass="leftDataLblborder" Enabled="false" runat="server" Text="Status" Width="100%"></asp:Label>
                            </td>
                        </tr>                        
                        <tr>
                            <td>
                                <asp:Label ID="Label21" runat="server" Text="Reference Tag"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRefNo" CssClass="leftDataLblborder" Enabled="false" runat="server" Text="Ref#" Width="100%"></asp:Label>
                            </td>
                        </tr>                       
                        
                        <tr>
                            <td>
                                <asp:Label ID="Label12" runat="server" Text="Assigned Workcode"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblWrkCode" CssClass="leftDataLblborder" Enabled="false" runat="server" Text="-" Width="100%"></asp:Label><br /> 
                            </td>
                        </tr>
                        <tr>                            
                            <td colspan="2">
                                <a data-toggle="modal" href="#" style="width:100%; text-align:center; border: thin solid black;padding:6px; display:block; background-color:skyblue; color:black; text-decoration:none;" data-target="#myNotesModal" title="View Detailed Notes"> View Notes</a>                                
                            </td>                            
                        </tr>
                    </table>                
                    <hr />
                </div>            
                <div>
                    <h4 class="underline"><asp:Label ID="Label16" runat="server" Text="Other Cases:"></asp:Label></h4><br />                                                
                    <asp:Repeater ID="rptRelatedCases" runat="server">
                        <ItemTemplate>
                            <a href="#" class="leftRelatedCases clickRelatedCase" data-casesubject='<%# Eval("Subject") %>' data-casestatus='<%# Eval("Status") %>' data-caseon='<%# Eval("CreatedDate")  %>'  data-caseid='<%# Eval("CaseId")  %>'>
                                            <tr>
                                                <td><b><asp:Label ID="Label19" runat="server" Text='<%# Eval("Type") %>'></asp:Label> - </b></td>
                                    <td><asp:Label ID="lblsubject" runat="server"  Text='<%# Eval("Subject") %>'></asp:Label></td>                                    
                                    <td><asp:Label ID="lblstatus" runat="server" Text='<%# Eval("Status") %>' style="float:right;"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>ON</td>
                                    <td><asp:Label ID="lblon" runat="server" Text='<%# Eval("cDate") %>'></asp:Label></td>
                                    
                                </tr>                               
                            </a>                                                
                            <tr>                                
                                <hr style="border-bottom:1px solid black"/>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
               
                     <!-- Selected Related Case Modal -->
                    <div class="modal fade" id="SelectedCase" role="dialog">
                        <div class="modal-dialog" style="overflow-y: initial !important;">                            
                            <div class="modal-content">
                                <div class="modal-header" style="border-bottom:none;">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button><br /><br />
                                    <h4 class="modal-title" style="font-weight:600;">  
                                        <asp:Label ID="lblSelectedCaseModalSubject" runat="server" Text="" style="color:black;"></asp:Label>            
                                        <small><asp:Label ID="lblSelectedCaseModalStatus" runat="server" Text="Label" style="float:right; color:grey;"></asp:Label></small>
                                    </h4>
                                </div>
                                <div class="modal-body" style="height: 280px; overflow-y: auto;padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                                    <asp:Repeater ID="rptInside" runat="server">
                                        <ItemTemplate>                        
                                            <table>
                                                <tr style="width:100%">
                                                    <td style="width:50%">Date: <%# Eval("cDate") %></td><td style="width:50%;float:right;"><%# Eval("Direction") %></td>
                                                </tr>
                                                <tr>
                                                    <td style="width:100%" colspan="2">To: <%# Eval("EmailTo") %></td>
                                                </tr>
                                                <tr>
                                                    <td style="width:100%;"colspan="2">CC: <%# Eval("EmailCC") %></td>
                                                </tr>
                                                <tr >
                                                    <td colspan="2" style="width:100%">From: <%# Eval("EmailFromName") %>, <%# Eval("EmailFrom") %></>
                                                </tr>
                                                <tr>
                                                    <td><hr style="border:none;"/></td>
                                                </tr>
                                                <tr >
                                                    <td colspan="2" style="width:100%"><asp:Label style="color:grey; width:100%;" ID="lblInsideBody" runat="server" Text='<%# Eval("EmailBody") %>'></asp:Label></td>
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
                                <div class="modal-footer" style="background-color:white;border-top:none">
                                </div>
                            </div>
                        </div>
                    </div>

                      <!-- Attachment Modal -->
                    <div class="modal fade" id="AttachmentModal" role="dialog">
                        <div class="modal-dialog" style="overflow-y: initial !important;">                            
                            <div class="modal-content">
                                <div class="modal-header" style="border-bottom:none;">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button><br /><br />
                                    <h4 class="modal-title" style="font-weight:600;"> 
                                        <asp:Label ID="Label9" runat="server" Text="This email transactions has "></asp:Label> 
                                        <asp:Label ID="lblAttachmentCount" runat="server" Text="" style="color:black;"></asp:Label>            
                                        <asp:Label ID="Label17" runat="server" Text="attachment"></asp:Label>
                                    </h4>
                                </div>
                                <div class="modal-body" style="height: 280px; overflow-y: auto;padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                                    <div id="divAttachmentLinks" runat="server"></div>                                    
                                </div>
                                <div class="modal-footer" style="background-color:white;border-top:none">
                                </div>
                            </div>
                        </div>
                    </div>
   
                    <!-- Notes Modal -->
                    <div class="modal fade" id="myNotesModal" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header" style="border-bottom:none;">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h2 class="modal-title" style="font-weight:600">Notes</h2>
                                </div>
                                <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                                    <asp:TextBox ID="lblNote" runat="server" Width="100%" CssClass="leftDataLblborderNotes" TextMode="MultiLine" Enabled="false" style="width:100%; height:300px;border-color:#b8b30b; border-radius:5px;resize:none"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                   
                    <asp:Button ID="btnSelectCase" runat="server" Text="Button" Style="display:none;" OnClick="btnSelectCase_Click"/>
                   
                    <div style="margin-top: 20px; overflow-x:scroll;">
                        <table style="width: 100%;">
                            <tr>
                                <td>
                                    <asp:LinkButton CssClass="leftRelatedCases" ID="lbFirst" runat="server" OnClick="lbFirst_Click1">First</asp:LinkButton>
                                </td>
                                <td>
                                    <asp:DataList ID="rptPaging" runat="server" OnItemCommand="rptPaging_ItemCommand" OnItemDataBound="rptPaging_ItemDataBound" RepeatDirection="Horizontal">
                                        <ItemTemplate>
                                            <asp:LinkButton CssClass="leftRelatedCases" ID="lbPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>' CommandName="newPage" Text='<%# Eval("PageText") %> ' Width="20px"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </td>
                                <td>
                                    <asp:LinkButton ID="lbLast" CssClass="leftRelatedCases" runat="server" OnClick="lbLast_Click1">Last</asp:LinkButton>
                                </td>
                                </tr><tr>
                                <td colspan="3">
                                    <br />
                                    <asp:Label ID="lblpage" CssClass="leftRelatedCases" runat="server" Text=""  style="float:right"></asp:Label>
                                </td>
                            </tr>
                        </table>                    
                    </div>

                </div>
            </div>            
        </div>

        <div class="col-lg-6 col-md-6" style="border:1px solid black; border-bottom:none; overflow-y:scroll;">
            <div class="well-new">
                <div class="row">                    
                    <div class="col-md-9">
                        <small><asp:Label ID="lblDat" runat="server" Text="Label"></asp:Label></small>
                        <h4><asp:Label ID="lblEmailSubject" runat="server" Text="Subject"></asp:Label></h4>
                    </div>
                    <div class="col-md-3">  
                        <a id="btnShowThread" href="#" runat="server" style="text-decoration:none; border: thin solid black;padding:6px;margin:6px; background-color:skyblue; color:black; width:100%; display:block;" onserverclick="btnShowThread_ServerClick">Show Thread</a>                      
                        <asp:Button ID="btnMarkRepliedHdn" runat="server" Text="Button" Style="display:none;" OnClick="btnMarkReplied_Click" />
                        <asp:Button ID="btnMarkPendingHdn" runat="server" Text="Button" Style="display:none;" OnClick="btnMarkPending_Click" />                        
                    </div>
                </div>
                                
                <div id="preEmailDiv" runat="server" style="overflow-y:scroll; border:1px solid;"> 
                    <input type="hidden" id="AttachedEmailTransaction" runat="server" name = "AttachedEmailTransaction" value = '' />
                    <asp:Button ID="btnAttachCase" runat="server" Text="Button" Style="display:none;" OnClick="btnAttachCase_Click" />              
                    <asp:Repeater ID="rptCases" runat="server" OnItemDataBound="rptCases_ItemDataBound">
                        <ItemTemplate>
                            <div class="row" style="border-top:thin solid white;background-color:#f1f1f1; width:100%;" id="rptCasesDivRow" runat="server"><%--438eb9--%>
                                <div class="col-lg-1 col-md-1 col-xs-1" style="float:right;width:2%; flex: 0 0 2%; max-width: 2%;">
                                    <a href="#" style="color:blue; float:right; font-weight:bolder" runat="server" id="attClipLink" class="clickAttachCase" data-recid='<%# Eval("RecId") %>'><i class="ace-icon fa fa-paperclip"></i></a>
                                </div>
                                <div class="col-lg-11 col-md-11 col-xs-11" style="background-color:#438eb9;width:96%; flex: 0 0 96%; max-width: 96%;">
                                    <span class="collapsibleLabel" style="float:left;"><%# Eval("cDate") %></span>
                                    <span class="collapsibleLabel" style="float:left;">CC: <%# Eval("EmailCC") %></span>
                                    <span class="collapsibleLabel" style="float:right;"><%# Eval("Direction") %></span>
                                </div>
                            </div>
                             <div class="row" style="background-color:#f1f1f1; width:100%;" id="Div1" runat="server">            
                                
                                <div class="col-lg-11 col-md-11 col-xs-11" style="background-color:#f1f1f1;width:98%; flex: 0 0 98%; max-width: 98%;">
                                    <button type="button" name="na" id="na" style="float:left;" class="collapsible"><%# Eval("EmailFromName") %></button>                            
                                    <div class="content"><%# Eval("EmailBody") %></div>                                
                                </div>
                            </div>         
                        </ItemTemplate>
                    </asp:Repeater>

                </div>
                
                <br />                                   

                <div id="replyDiv" runat="server">  
                    <div style="border:1px solid">
                        <table style="margin:5px 20px 5px 20px"><tr>
                            <td>
                                <div>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="From"></asp:Label>                                
                                            </td>
                                            <td>
                                                 <asp:TextBox ID="txtFrom" runat="server" Enabled="False"></asp:TextBox>                          
                                            </td>                            
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label5" runat="server" Text="To"></asp:Label>                                
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtTo" runat="server" Enabled="False"></asp:TextBox> 
                                               <button type="button" id="buttonccplussymbol" runat="server" class="fa fa-plus" data-toggle="collapse" data-target="#trCc"></button>
                                            </td>
                                        </tr>                       
                                        <tr id="trCc" class="collapse">
                                            <td>
                                                <asp:Label ID="Label13" runat="server" Text="Cc"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCc" runat="server"></asp:TextBox>
                                                <button type="button" class="fa fa-plus" data-toggle="collapse" data-target="#trBcc"></button>
                                            </td>
                                        </tr>
                        
                                        <tr id="trBcc" class="collapse">
                                            <td>
                                                <asp:Label ID="Label14" runat="server" Text="Bcc"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtBcc" runat="server"></asp:TextBox>                                
                                            </td>
                                        </tr>                        
                        
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" Text="Attachment"></asp:Label>
                                            </td>
                                            <td>
                                                
                                                <%--<asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>--%>                                                
                                                <%--<asp:Button ID="Button1" runat="server" Text="Button" />--%>                                                
                                                <asp:FileUpload ID="FileUpload1" class="multi" ToolTip="Attach any file" runat="server" AllowMultiple="true" ValidateRequestMode="Enabled"/>        
                                                <%--<asp:CustomValidator ID="customValidatorUpload" runat="server" ErrorMessage="File size exceeded the limit!!" ControlToValidate="FileUpload1" OnServerValidate="checkfilesize" Display="Dynamic" />--%>
<%--<asp:Button ID="button_fileUpload" runat="server" Text="Upload File" OnClick="button_fileUpload_Click" Enabled="false" />--%>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlQuickReplies" style="border:1px solid black;background-color:#fff;color:#000;font-family:Arial;" runat="server" Height="10%" Width="100%" AutoPostBack="True" OnSelectedIndexChanged="ddlQuickReplies_SelectedIndexChanged"></asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>                            
                    </table>
                </div> 

                    <table style="width:100%">
                        <tr>
                            <td colspan="2">
                                <asp:Button ID="btnShowToolBar" runat="server" OnClick="btnShowToolBar_Click" style="float:right;" Text="Show/Hide ToolBar" ToolTip="Show/Hide ToolBar" />
                                <asp:UpdatePanel runat="server">
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnShowToolBar" EventName="Click" />
                                    </Triggers>
                                    <ContentTemplate>
                                        <FTB:FreeTextBox ID="txtBody" runat="server" EnableHtmlMode="False" EnableToolbars="False" ToolbarBackColor="#0066CC" toolbarlayout="ParagraphMenu,FontFacesMenu,FontSizesMenu,FontForeColorsMenu,FontForeColorPicker,FontBackColorsMenu,FontBackColorPicker
                                            |Bold,Italic,Underline,Strikethrough,Superscript,Subscript,RemoveFormat|
                                            |JustifyLeft,JustifyRight,JustifyCenter,JustifyFull;BulletedList,NumbeedList,Indent,Outdent;CreateLink,Unlink,InsertImage|
                                            |Cut,Copy,Paste,Delete;Undo,Redo,Print,Save|
                                            |InsertRule,InsertDate,InsertTime|
                                            |Preview,SelectAll,WordClean,NetSpell" UseToolbarBackGroundImage="True" Width="100%">                                            
                                        </FTB:FreeTextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Button ID="btnSendEmail" runat="server" BackColor="SkyBlue" ForeColor="Black" style="float:right;" Text="Send" />
                            </td>                                
                        </tr>
                    </table>                         
                </div>                                   
            </div>
        </div>

        <div class="col-lg-3 col-md-3 right-side-panel" style="border:1px solid black; border-bottom:none;">
            <div class="well-new">
                <div>
                    <h4 class="underline" style="font:bold Arial;"><asp:Label ID="Label4" runat="server" Text="Progress:"></asp:Label></h4>
                    <table class="tablerightSideData table-condensed" runat="server" style="width:100%;">
                        <tr>
                            <td class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                <asp:Label ID="Label20" runat="server" Text="Assign Reference Tag"></asp:Label>
                            </td>
                                
                            
                            </tr><tr>
                                <td class="col-lg-12 col-md-12 col-sm-12 col-xs-12"><asp:TextBox ID="txtRefNo" runat="server" Width="100%" CssClass="rightDataLblborder" Height="30%" style="border-color:black;resize:none;" MaxLength="50"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                <asp:Label ID="Label10" runat="server" Text="Assign Workcode"></asp:Label>
                                </td>
                            
                            <%--</td>
                            <td  class="col-lg-8">  NodeWrap="true" --%>
                            </tr><tr>
                                <td class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                <asp:TreeView ID="TreeView1" runat="server" style="overflow:scroll;" CssClass="rightDataLblborder" Height="180px" NodeIndent="10" Font-Size="Medium">
                                    <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" Font-Bold="True" />
                                    <LeafNodeStyle ForeColor="Black" />
                                    <NodeStyle Font-Names="Arial" Font-Size="10pt" ForeColor="Black" HorizontalPadding="1px"
                                        NodeSpacing="0px" VerticalPadding="1px"></NodeStyle>
                                    <ParentNodeStyle Font-Bold="False" />
                                    <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px" VerticalPadding="0px" />
                                </asp:TreeView>
                                    </td>
                                <%--<asp:DropDownList ID="ddlWorkcodes" CssClass="rightDataLblborder" runat="server" Width="100%" Height="30%" AutoPostBack="True" OnSelectedIndexChanged="ddlWorkcodes_SelectedIndexChanged"></asp:DropDownList>--%>                         
                            <%--</td>--%>
                        </tr>                      
                        <%--<tr>
                            <td>
                                <asp:Label ID="Label19" runat="server" Text="Update CRN"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCRN" runat="server" Width="100%" CssClass="rightDataLblborder" Height="30%" style="border-color:black;resize:none;"></asp:TextBox>
                            </td>
                        </tr>--%>
                        
                        <tr>
                            <td class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                <asp:Label ID="Label15" runat="server" Text="Add Notes"></asp:Label>
                            </td>
                            
                            </tr><tr>
                                <td class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                <asp:TextBox ID="txtNotes" runat="server" CssClass="rightDataLblborder" Width="100%" TextMode="MultiLine" style="resize:none;"></asp:TextBox>
                            </td>
                        </tr>
                    </table>        
                    <table class="tablerightSideData table-condensed" style="width:100%;">
                        <tr>    
                            <td align='center'>
                                <a id="btnUpdate" href="#" onclick="btnUpdateClick();" style="width:100%;text-decoration:none; display:block;border: thin solid black;padding:6px; background-color:skyblue; color:black;">Update</a>                                
                            </td>
                        </tr>
                    </table>                       
                </div>

                <hr style="border-bottom:1px solid black;"/>       
           
                <table class="tablerightSideData table-condensed" style="width:100%;">
                   <tr>                       
                       <td align='center' colspan="2">
                           <a id="btnReplyNow" href="#" runat="server" style=" text-decoration:none; border: thin solid black;padding:6px; background-color:skyblue; color:black; width:100%; display:block;"  onclick="btnReplyNowClick();">Reply Now &nbsp <i class="fa fa-plus"></i></a>
                       </td>
                    </tr>
                    <tr>                        
                       <td align='center' colspan="2">
                           <a id="btnMarkReplied" href="#" onclick="btnRepliedClick();" style="width:100%; text-decoration:none; display:block;border: thin solid black;padding:6px; background-color:skyblue; color:black;" runat="server">Mark as Replied</a>
                           <a id="btnMarkPending" href="#" onclick="btnPendingClick();" style="width:100%; text-decoration:none; border: thin solid black;padding:6px; background-color:skyblue; color:black;display:none;" runat="server">Mark Pending</a>
                       </td>
                   </tr>
                   <tr>                       
                       <td id="donetd" runat="server" colspan="2">
                           <%--<a id="btnDone" runat="server" href="#"  style=" text-decoration:none; text-align:center; border: thin solid black;padding:6px; background-color:skyblue; color:black; width:100%; display:block;" onclick="btnDoneClick();" >Send to Supervisor</a>--%>
                           <a id="btnSendToSupervisor" runat="server" href="#"  style=" text-decoration:none; text-align:center; border: thin solid black;padding:6px; background-color:skyblue; color:black; width:100%; display:block;" onclick="btnSendToSuperClick();" >Send to Supervisor</a>
                       </td>
                       <td id="assigntd" runat="server" colspan="2">                           
                           <a id="btnAssignTo" runat="server" href="#" style=" text-decoration:none; text-align:center; border: thin solid black;padding:6px; background-color:skyblue; color:black; width:100%; display:block;" onclick="btnAssignToClick();">Assign to Agent</a>
                       </td>
                   </tr>
                   <tr>
                       <td colspan="2">
                        <asp:DropDownList ID="ddlAgents" runat="server" AutoPostBack="false" style="display:none;" CssClass="rightDataLblborder" Width="100%" Height="25%"></asp:DropDownList>
                       </td>
                   </tr>
                   <tr>
                       <td colspan="2">
                           <asp:Button ID="btnAssign" runat="server" Text="Assign" style=" text-decoration:none; display:none;border: thin solid black;padding:6px; background-color:skyblue; color:black;width:100%" OnClientClick="btnAssignClick()" />
                       </td>
                   </tr>
               </table>
            </div>

            <!-- Require Workcode Modal -->
            <div class="modal fade" id="RequireWCModal" role="dialog">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <p>
                                Please select workcode in order to mark case Replied
                            </p>
                        </div>
                        <div class="modal-footer" style="background-color:white;border-top:none">                          
                            <input type="button"  data-dismiss="modal"   id="btnCancle"   class="btn btn-grey"  value="Ok" style="border-radius:5px;background-color:#646769" />
                        </div>
                    </div>      
                </div>
            </div>
            
            <asp:Button ID="btnReleaseCase" runat="server" Style="display:none;" Text="Close"   OnClick="btnReleaseCase_Click"/>
                              
            <div class="modal fade" id="SessionTimeoutModal" role="dialog">
                <div class="modal-dialog">                  
                    <div class="modal-content">     
                        <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">                   
                                <p>Your session timed out. Kindly reselect case.</p>           
                        </div>
                        <div class="modal-footer" style="background-color:white;border-top:none">
                            <asp:Button ID="Button3" runat="server" Text="Ok"  OnClick="Button3_Click"/>                
                        </div>
                    </div>      
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">       
        var IdealTimeOut = '<%= Session("Timeout") %>';//60 secondsin web.config
        var idleSecondsTimer = null;
        var idleSecondsCounter = 0;
        document.onclick = function () { idleSecondsCounter = 0; };
        document.onmousemove = function () { idleSecondsCounter = 0; };
        document.onkeypress = function () { idleSecondsCounter = 0; };
        idleSecondsTimer = window.setInterval(CheckIdleTime, 3000);
 
        $(document).ready(function () {
            var heights = $(".well-new").map(function () {
                return $(this).height();
            }).get();

            maxHeight = Math.max.apply(null, heights);

            $(".well-new").height(maxHeight);

            $('a[href$=_SkipLink]').each(function () {
                $(this).remove();
            });

        });

        function CheckIdleTime() {
            idleSecondsCounter++;
            var oPanel = document.getElementById("timeOut");
            if (oPanel) {
                oPanel.innerHTML = (IdealTimeOut - idleSecondsCounter);
            }
            if (idleSecondsCounter >= IdealTimeOut) {
                window.clearInterval(idleSecondsTimer);
                document.getElementById("<%= btnReleaseCase.ClientID %>").click();
            }
        };

        function EmailSentPopUp() {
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
                            $(this).dialog("close");
                        }
                    }
                }
            });
        };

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

        function HidePopup() {
            //alert("test alert");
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
                document.getElementById("<%= btnSelectCase.ClientID %>").click();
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
                    document.getElementById("<%= btnSelectCase.ClientID %>").click();
                }
            }
        };

        var elements1 = document.getElementsByClassName("clickAttachCase");
        for (var i = 0, len = elements1.length; i < len; i++) {
            elements1[i].onclick = function () {
                event.preventDefault();
                document.getElementById("<%= AttachedEmailTransaction.ClientID %>").value = $(this).data('recid');
                document.getElementById("<%= btnAttachCase.ClientID %>").click();
            }
        }

        var coll = document.getElementsByClassName("collapsible");
        var i;

        for (i = 0; i < coll.length; i++) {
            coll[i].addEventListener("click", function () {
                this.classList.toggle("active");
                var content = this.nextElementSibling;
                if (content.style.display === "block") {
                    content.style.display = "none";
                } else {
                    content.style.display = "block";
                }
            });
        }

        function btnReplyNowClick() {
            var btnReplyNowText = document.getElementById("<%= btnReplyNow.ClientID %>").innerHTML;

            if (btnReplyNowText == 'Reply Now &nbsp; <i class="fa fa-plus"></i>') {
                document.getElementById('<%= preEmailDiv.ClientID %>').style.height = '250px';
                document.getElementById('<%= preEmailDiv.ClientID %>').style.display = 'block';
                document.getElementById('<%= replyDiv.ClientID %>').style.display = 'block';
                document.getElementById('<%= btnReplyNow.ClientID %>').innerHTML = 'Reply Now &nbsp; <i class="fa fa-minus"></i>';
            }
            else {
                document.getElementById('<%= btnReplyNow.ClientID %>').innerHTML = 'Reply Now &nbsp; <i class="fa fa-plus"></i>';
                document.getElementById('<%= preEmailDiv.ClientID %>').style.height = '730px';
                document.getElementById('<%= preEmailDiv.ClientID %>').style.display = 'block';
                document.getElementById('<%= replyDiv.ClientID %>').style.display = 'none';
            }
        };

        function btnUpdateClick() {
                      
            var RefNoValue = $("#<%= txtRefNo.ClientID %>").val();
            var NotesValue = $("#<%= txtNotes.ClientID %>").val();
            var lblNotesValue = document.getElementById("<%= lblNote.ClientID %>").innerText;
            
            if (RefNoValue != "" || NotesValue != "") {
                var obj = {};                
                obj.RefNoValue = RefNoValue;
                obj.NotesValue = NotesValue;
                obj.lblNotesValue = lblNotesValue;
              //  obj.SenderEmailAddressValue = SenderEmailAddressValue;
               // obj.SenderNameValue = SenderNameValue;

                $.ajax({
                    url: 'Case_Detail.aspx/btnUpdateClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d.substring(0, 2) == "1,") {
                            //if (data.d == "1") {
                            alert('Data updated sucessfully.');

                            $('#<%= txtRefNo.ClientID %>').val('');
                            $('#<%= txtNotes.ClientID %>').val('');

                           
                            if (RefNoValue != "")
                                document.getElementById('<%= lblRefNo.ClientID %>').innerText = RefNoValue;
                            var noteData = data.d.replace(data.d.substring(0, 2), "");
                            document.getElementById('<%= lblNote.ClientID %>').innerHTML = noteData.replace(';', '');
                        }
                        else if (data.d == "0") {
                            alert("Exception occurred!");
                        }
                        else {
                            alert(data.d);
                            window.location.href = '../Login.aspx?Logout=Yes';
                        }
                    },

                    error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update any field.");
            }

        };
        function btnRepliedClick() {
            if (document.getElementById("<%= lblWrkCode.ClientID %>").innerText == "-")
                RequireWCModal();
            else
                getConfirmationForReply();
        };

        function btnPendingClick() {
            getConfirmationForPending();
        };

         function RequireWCModal() {
             $('#RequireWCModal').modal('show');
         };

         function getConfirmationForReply() {
             if (confirm("Are you sure to mark it Replied?")) {
                 document.getElementById("<%= btnMarkRepliedHdn.ClientID %>").click();
             }
         };

         function getConfirmationForPending() {
             if (confirm("Are you sure to mark it pending?")) {
                 document.getElementById("<%= btnMarkPendingHdn.ClientID %>").click();
             }
         };

        function btnSendToSuperClick() {
             $.ajax({
                 url: 'Case_Detail.aspx/SendToSuperClick',
                 data: "",
                 type: "POST",
                 contentType: "application/json; charset=utf-8",
                 headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                 dataType: "json",
                 success: function (data) {
                     if (data.d == "1") {
                         if (confirm("Case sent to supervisor."))
                             window.location.href = '../NotReady_Login.aspx'
                     }
                     else if (data.d == "0") {
                         alert("Exception Occurred!");
                     }
                     else {
                         alert(data.d);
                         window.location.href = '../Login.aspx?Logout=Yes';
                     }
                 },

                 error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText);  }
             });
         };

         function btnAssignToClick() {             
             document.getElementById("<%= btnAssignTo.ClientID %>").style.display = "none";
             document.getElementById("<%= btnAssign.ClientID %>").style.display = "block";
             document.getElementById("<%= ddlAgents.ClientID %>").style.display = "block";             
         };

         function btnAssignClick() {
             var ddlSelValue = $( "#<%= ddlAgents.ClientID %>" ).val();
             
             if (ddlSelValue == "-1") {
                 alert("Select any agent to assign")
             }
             else {
                var obj = {};
                obj.AgentId = ddlSelValue;

                 $.ajax({
                     url: 'Case_Detail.aspx/btnAssignClick',
                     data: JSON.stringify(obj),
                     type: "POST",
                     contentType: "application/json; charset=utf-8",
                     headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                     dataType: "json",
                     success: function (data) {
                         //if (data.d == 0) {
                         //    window.location.href = '../NotReady_Login.aspx'
                         //}
                         //else
                         if (data.d == 1) {
                             if(confirm("Case assigned to agent."))
                                 window.location.href = "<%= Session("homeIconPath") %>";
                         }
                         else if (data.d == "0") {
                             alert("Exception Occurred!")
                         }
                         else {
                             alert(data.d);

                             window.location.href = '../Login.aspx?Logout=Yes';

                         }
                     },

                     error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
                 });
         
             }
         };

        function pageSessionTimeout() {
            $('#SessionTimeoutModal').modal('show');          
        };

        function updateCrnValue() {
            $("#<%= txtCRN.ClientID %>").val(document.getElementById("<%= lblCRN.ClientID%>").innerText);            
            document.getElementById("<%= txtCRN.ClientID%>").style.display = "block";
            document.getElementById("btneditCRN").style.display = "none";
            document.getElementById("<%= lblCRN.ClientID%>").style.display = "none";
            document.getElementById("btnsaveCRN").style.display = "block";
        };

        function updatePhoneValue() {
            $("#<%= txtPhone.ClientID %>").val(document.getElementById("<%= lblPhone.ClientID%>").innerText);            
            document.getElementById("<%= txtPhone.ClientID%>").style.display = "block";
            document.getElementById("btneditPhone").style.display = "none";
            document.getElementById("<%= lblPhone.ClientID%>").style.display = "none";
            document.getElementById("btnsavePhone").style.display = "block";
        };

        function saveCrnValue() {
            var CRNValue = $("#<%= txtCRN.ClientID %>").val();
            var SenderEmailAddressValue = document.getElementById("<%= lblSenderEmailAddress.ClientID %>").title;//innerText;
            var caseid = document.getElementById("<%= lblCaseId.ClientID %>").innerText;

            if (CRNValue != "") {
                var obj = {};
                obj.CRNValue = CRNValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.caseid = caseid;

                $.ajax({
                    url: 'Case_Detail.aspx/btnsaveCRNClick',
                    data: JSON.stringify(obj),
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (data) {
                        if (data.d == "1") {
                            alert('CRN updated sucessfully.');
                            $('#<%= txtCRN.ClientID %>').val('');

                            if (CRNValue != "")
                                document.getElementById('<%= lblCRN.ClientID %>').innerText = CRNValue;

                            document.getElementById("<%= txtCRN.ClientID%>").style.display = "none";
                            document.getElementById("btneditCRN").style.display = "block";
                            document.getElementById("<%= lblCRN.ClientID%>").style.display = "block";
                            document.getElementById("btnsaveCRN").style.display = "none";
                        }
                        else if (data.d == "0") {
                            alert("Exception occurred!");
                        }
                        else {
                            alert(data.d);
                            window.location.href = '../Login.aspx?Logout=Yes';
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

            if (PhoneValue != "") {
                var obj = {};
                obj.PhoneValue = PhoneValue;
                obj.SenderEmailAddressValue = SenderEmailAddressValue;
                obj.SenderNameValue = SenderNameValue;

                $.ajax({
                    url: 'Case_Detail.aspx/btnsavePhoneClick',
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
                            if (PhoneValue != "")
                                document.getElementById('<%= lblPhone.ClientID %>').innerText = PhoneValue;

                            document.getElementById("<%= txtPhone.ClientID%>").style.display = "none";
                            document.getElementById("btneditPhone").style.display = "block";
                            document.getElementById("<%= lblPhone.ClientID%>").style.display = "block";
                            document.getElementById("btnsavePhone").style.display = "none";
                        }
                        else if (data.d == "0") {
                            alert("Exception occurred!");
                        }
                        else {
                            alert(data.d);
                            window.location.href = '../Login.aspx?Logout=Yes';
                        }
                    },

                    error: function (data, status, jqXHR) { alert(jqXHR); alert(data.responseText); }
                });
            }
            else {
                alert("Kindly update Phone number");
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
    </script>
</asp:Content>