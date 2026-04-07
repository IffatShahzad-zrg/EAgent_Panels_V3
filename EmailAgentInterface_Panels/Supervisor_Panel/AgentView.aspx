<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AgentView.aspx.vb" Inherits="EmailAgentInterface_Panels.AgentView" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master"%>
<%@ MasterType VirtualPath="~/Supervisor_Panel/SuperMasterPage.Master" %>



<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
	<small style="float:right;vertical-align:middle;">Last Refresh:&nbsp;<span class="text-success" style="font-weight: 500; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>
    <script src="../scripts/jquery.dataTables.min.js"></script>
    <link href="../css/jquery.dataTables.min.css" rel="stylesheet" />
    <style>
       /* .table > thead > tr > th {
            background-color: white;
            color: #438eb9 !important;
        }
*/
        .modalBackground {
            background-color: gainsboro;
            opacity: 0.7;
        }

        .show {
            display: block;
        }

        .hideimage {
            display: none;
        }

    </style>

    <div id="showimage" class="hideimage modalBackground" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; z-index: 1;">
        <img src="../Images/loader-unscreen.gif" style="position: fixed; top: 39%; left: 55%; margin-top: -50px; margin-left: -100px;" />
    </div>

    <div>

        

        <table id="AgentView" style="background:transparent;" class="table">
            <thead style="color:white;">
                <tr >
                    <th>Agent</th>
                    <th>Status</th>
                    <th>Login Time</th>
                    <th>Replied Cases</th>
                    <th>Forwarded Cases</th>   
                    <th>Marked Junk</th>
                    <th>Outbound Sent</th>
                    <th>Avg Handle Time</th>
                </tr>
            </thead>
            <tbody class="table-detail" style="background:transparent;" >
            </tbody>
        </table>

    </div>

    <script>

        var time = 0;
        var seconds = 0;
        var setIntervalVAR = "";
        $(document).ready(function () {

            FetchRecords();
        });

        function FetchRecords() {
            $.ajax({
                type: "POST",
                url: "AgentView.aspx/GetAgentRecords",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: '',
                success: function (response) {
                    console.log("response.d" + response.d);
                    if (response.d != '' && response.d.substring(0, 11) != "Exception: ") {
                        var records = $.parseJSON(response.d);

                        if (records.length == 0) {
                            $("#AgentView  tbody").append("<tr style='background: transparent;text-align:center;'><td colspan='8'>No data available</td></tr>")
                        }
                        else { }
                        $.each(records, function (i, data) {
                            $("#AgentView  tbody").append("<tr style='background: transparent;'><td>" + data.Agent + "</td><td>"
                                + data.Activity + "</td><td>" + data.LoginTime + "</td><td>"
                                + data.Replied + "</td><td>" + data.Forward + "</td><td>" + data.Junk + "</td><td>"
                                + data.OutboundSent + "</td><td>" + data.AvghandleTime + "</td></tr>")
                        });
                    }
                        
                    else
                        alert(response.d);

                    $("#showimage").removeClass("show");
                    $("#showimage").addClass("hideimage");
                },
                  
                        
                   
                
                error: function (xhr, status, error) {
                    alert(xhr.responseText);
                }
            });

        }





    </script>
</asp:Content>