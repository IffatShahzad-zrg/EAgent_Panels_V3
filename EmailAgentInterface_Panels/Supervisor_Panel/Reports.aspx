<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Reports.aspx.vb" Inherits="EmailAgentInterface_Panels.Reports" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="contentLocal" ContentPlaceHolderID="cphLocalScripts" Runat="Server">
    </asp:Content>
    <asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    <asp:Label ID="lblAppTitle" runat="server"></asp:Label>
                </li>
                <li>
                    Reports
                </li>                
            </ul>
            <small style="float:right;vertical-align:middle;">Last Refresh:&nbsp;<span class="text-success" style="font-weight: 500; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>
        </div>   
</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">

    <asp:TreeView ID="TreeView1" runat="server" ImageSet="XPFileExplorer" NodeIndent="15" Font-Bold="True" Font-Size="Medium" >
        <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" />
        <LeafNodeStyle ForeColor="Black" />
        <NodeStyle Font-Names="Arial" Font-Size="10pt" ForeColor="Black" HorizontalPadding="2px"
            NodeSpacing="0px" VerticalPadding="2px"></NodeStyle>
        <ParentNodeStyle Font-Bold="False" />
        <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px"
            VerticalPadding="0px" />
    </asp:TreeView>

    <div style="background-color: transparent; height: 380px; width: 90%; float: left; margin-left: 35px; padding-top: 20px">
        <div style="background-color: #011e0a; height: 35px; width: 100%; color: #dedede; box-shadow: 0 10px 10px 0 rgba(0, 0, 0, 0.2), 0 10px 30px 0 rgba(0, 18, 20, 0.79); padding-top: 5px; padding-left: 7px">
            <span style="font-size: 20px; margin-top: 5px"><b>Searching Controls</b>
            </span>
        </div>
        <div style="background-color: whitesmoke; height: 360px; width: 100%; border-style: double; box-shadow: 0 10px 10px 0 rgba(0, 0, 0, 0.2), 0 10px 30px 0 rgba(0, 18, 20, 0.79); border-color: black">
            <div style="padding-left: 0px">
                <div style="background-color: whitesmoke; width: 100%; opacity: 0.9; height: 200px; float: left; padding-top: 20px;">
                    <div class="col-sm-12">
                        <div class="col-sm-6 row" id="trStartDate" runat="server">
                            <div class="col-sm-4">
                                <asp:Label ID="LblStartDate" runat="server" style="font-weight:bold"><b>Start Date</b></asp:Label>
                            </div>
                            <div class="col-sm-8">
                                <input type="date" id="txtDate1" name="txtDate1" class="form-control"/>
                            </div>
                        </div>
                        <div class="col-sm-6 row" id="trEndDate" runat="server">
                            <div class="col-sm-4">
                                <asp:Label ID="LblEndDate" runat="server" Text="Label" style="font-weight:bold"><b>End Date</b></asp:Label>
                            </div>
                            <div class="col-sm-8">
                                <input type="date" id="txtDate" name="txtDate" class="form-control" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <br />
                    <div class="col-sm-12">
                        <div class="col-sm-6 row" id="trName" runat="server">
                            <div class="col-sm-4">
                                
                                <asp:Label ID="LblName" runat="server" Text="Label"><b>Agent Name</b></asp:Label>
                            </div>
                            <div class="col-sm-8">
                                <asp:TextBox ID="TxtName" runat="server" placeholder="Search" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>  
                    </div>              
                </div>                
            </div>
            <hr />

            <div class="col-sm-12" style="margin-top: 5%;">
                                    
                                   
                    <div style="background-color: transparent; border: 1px solid black; border-color: black; width: 100%; height: 25px;">
                        <b>
                            <asp:Label ID="LblReportName" runat="server" Text="Selected Report: "></asp:Label></b>
                        <asp:Label ID="LblReportName1" runat="server" Text="" style="display:none;"></asp:Label>
                    </div>
                                    
            </div>

            <div class="col-sm-12">
                <div class="col-sm-4"></div>
                <div class="col-sm-4">
                   
                    <asp:ImageButton ID="ImageButton1" OnClientClick="ExportToExcel(); return false" Text="Export To Excel" runat="server" Style="margin-top: 8px; height: 55px;" ImageAlign="AbsMiddle" ImageUrl="~/Images/excel.png" Visible="false" />
                    <asp:ImageButton ID="ReportShowImage" Text="Show Report" CausesValidation="false" runat="server" OnClick="ReportShowImage_Click" Style="height: 70px;" ImageAlign="AbsMiddle" ImageUrl="~/Images/ReportIcon.png" /><span style="color: indigo; font-size: 12px"><b id="btnText" runat="server">Show Report</b></span>
                </div>

                <div class="col-sm-4"></div>
            </div>
            <br />
        </div>
    </div>

    <center><asp:Label ID="lblError" runat="server" ForeColor="Red" Style=" font-size:14px"></asp:Label></center>

    <script>
        $(document).ready(function () {

            CurrentDate();
        });

        function CurrentDate() {
            document.getElementById('txtDate').valueAsDate = new Date();
            document.getElementById('txtDate1').valueAsDate = new Date();
        }

        function ExportToExcel() {
            try {
              
                var obj = {};
                obj.ReportName = $("#<%=LblReportName1.ClientID %> ").text();
                obj.Date1 = $("#txtDate").val();
                obj.Date2 = $("#txtDate1").val();
              

                if (obj.Date1 == undefined) { obj.Date1 = "" };
                if (obj.Date2 == undefined) { obj.Date2 = "" };


                var strdata = JSON.stringify(obj);

                $.ajax({
                    type: "POST",
                    url: "Reports.aspx/ExportAndDownLoad",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: strdata,
                    success: function (response) {
                        var spl = response.d.split("^");
                        if (spl[0] == "ERROR") {
                            alert(spl[1]);
                    
                            return;
                        }
                  
                        window.open("ExportExcel/" + spl[1]);
                    },
                    error: function (xhr, textStatus, errorThrown) {
                 
                        alert("error: " + errorThrown + xhr.responseText);
                    }
                });
            } catch (e) {
               
                return "";
            }
        }
    </script>
</asp:Content>