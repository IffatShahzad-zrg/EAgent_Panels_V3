<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Campaigns.aspx.vb" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master" Inherits="EmailAgentInterface_Panels.Campaigns" %>

<asp:Content ID="contentLocal" ContentPlaceHolderID="cphLocalScripts" Runat="Server">
    </asp:Content>





<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
     <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>
        function btnViewClick(mailboxId) {
            var audio = document.getElementById("updateCampaingnOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    var url = "ShowCampaign.aspx?CampaignId=" + mailboxId;
                    $("#viewModalDiv").load(url, function () {

                    })
                })
            }
            else {
                var url = "ShowCampaign.aspx?CampaignId=" + mailboxId;
                $("#viewModalDiv").load(url, function () {

                })
            }
        }

        
        function btnAddClick() {
            var audio = document.getElementById("updateCampaingnOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    var url = "AddCampaign.aspx";
                    $("#addModalDiv").load(url, function () {

                    })
                }, 500)
            } else {
                var url = "AddCampaign.aspx";
                $("#addModalDiv").load(url, function () {

                })
            }
            
        }
    </script>
    
    <style>
            .gridViewCol {
                text-align: center;
                width: 50px;
                color: #ADC8DE;
            }
        </style>
            <audio src="../audio/Click-OK.mp3" id="updateCampaingnOkAudio" style="display:none"></audio>

         <button id="btnAddCampaign" type="button" onclick="btnAddClick()" class="btn btn-default col-lg-12 button button4" data-toggle="modal" data-target="#addModal" >
                Add New Campaign
            </button>
           
    <asp:GridView ID="gvCampaigns" AutoGenerateColumns="false" AllowPaging="true"  runat="server" pagesize="20" OnRowDataBound="gvCampaigns_RowDataBound"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvCampaigns_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"/>
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100"/>

        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("CampaignId")%>);' href="#" title="View Campaign Details">
                        <i class="fa fa-eye text-primary"></i>
                    </a>                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="CampaignName" HeaderText="Campaign Name" />
            <asp:BoundField DataField="Description" HeaderText="Description" />
            <asp:BoundField DataField="Status" HeaderText="Status" /> 
            <asp:BoundField DataField="CampaignType" HeaderText="Campaign Type" />
            <asp:BoundField DataField="AdditionalInfo" HeaderText="Data Body" />
            <asp:BoundField DataField="Channel" HeaderText="Channel" /> 
            <asp:BoundField DataField="CampaignStatus" HeaderText="Campaign Data Status" /> 
        </Columns>
    </asp:GridView>

    <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add Campaign</h4>
                        </div>
                        <div class="modal-body" id="addModalDiv">

                        </div>
                        <div class="modal-footer">
                          
                        </div>
                    </div>
                </div>
            </div>

    <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Campaign Details</h4>
                        </div>
                        <div class="modal-body" id="viewModalDiv">                      

                        </div>
                        <div class="modal-footer">
                            
                        </div>
                    </div>
                </div>
            </div>
</asp:Content>
