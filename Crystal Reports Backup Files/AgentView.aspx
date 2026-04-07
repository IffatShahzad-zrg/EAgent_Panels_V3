<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AgentView.aspx.vb" Inherits="EmailAgentInterface_Panels.AgentView" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master"%>
<%@ MasterType VirtualPath="~/Agent_Panel/AgentMasterPage.Master" %>


<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Agent View
                </li>                
            </ul>
        </div>   
</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    
    <script src="../scripts/AgentView/jquery.dataTables.min.js"></script>
    <link href="../css/agentViewCss/jquery.dataTables.min.css" rel="stylesheet" />
    
    <style>
        .table > thead > tr > th {
            background-color: white;
            color: #438eb9 !important;
        }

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

        <%--<div class="input-group form-group">
            <select id="timeinterval" class="form-control" style="color: black;">
                <option value="-1">Please select refresh interval</option>
                <option value="0">0 Second</option>
                <option value="30">30 Seconds</option>
                <option value="60">60 Seconds</option>
                <option value="120">120 Seconds</option>
            </select>
            <br />
        </div>--%>

        <table id="AgentView" class="table table-bordered table-responsive  table-striped table-hover">
            <thead class="table-header">
                <tr class="head">
                    <th>Agent</th>
                    <th>Status</th>
                    <th>Login time</th>
                    <th>Activity duration</th>
                    <th>Acw time</th>
                    <th>Avg handle time</th>
                    <th>Pending cases</th>
                    <th>Replied cases</th>
                </tr>
            </thead>
            <tbody class="table-detail">
            </tbody>
        </table>

    </div>

    <script>

        var time = 0;
        var seconds = 0;
        var setIntervalVAR = "";
        $(document).ready(function () {

            GetTimeInterval();



            $("#timeinterval").change(function () {
                $("#showimage").removeClass("hideimage");
                $("#showimage").addClass("show");
                var SetRefreshtime = $("#timeinterval option:selected").val();
                updateIntervalTime(SetRefreshtime);
            });
        });

        //Setdefault interval time

        function GetTimeInterval() {

            $("#showimage").removeClass("hideimage");
            $("#showimage").addClass("show");

            $.ajax({
                type: "POST",
                url: "AgentView.aspx/TimeInterval",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: '',
                success: function (res) {
                    if (res.d != '') {
                        time = res.d;
                        seconds = time * 1000;
                        $("#timeinterval").val(time)
                        FetchRecords();
                        if (seconds == 0) {
                            clearInterval(setIntervalVAR)
                        }
                        else {
                            setIntervalVAR = setInterval(() => {
                                location.reload();
                            }, seconds)
                        }
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        }

        //Update interval time 
        function updateIntervalTime(intervaltime) {
            $.ajax({
                type: "POST",
                url: "AgentView.aspx/UpdateintervalTime",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: "{time: '" + intervaltime + "'}",
                success: function (res) {
                    if (res.d != '') {
                        time = res.d;                      
                        seconds = time * 1000;
                        if (seconds == 0) {
                            clearInterval(setIntervalVAR)
                        }
                        else {
                            setIntervalVAR = setInterval(() => {
                                location.reload();
                            }, seconds)
                        }
                        $("#timeinterval").val(time)
                        alert("Refresh interval time modified");
                    }

                    $("#showimage").removeClass("show");
                    $("#showimage").addClass("hideimage");
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        }

        //Agent View Records
        function FetchRecords() {          
            $.ajax({
                type: "POST",
                url: "AgentView.aspx/GetAgentRecords",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: '',
                success: function (response) {
                    if (response.d != '') {
                        var records = $.parseJSON(response.d);
                        $.each(records, function (i, data) {
                            $("#AgentView  tbody").append("<tr><td>" + data.Agent + "</td><td>" + data.Activity + "</td><td>" + data.LoginTime + "</td><td>" + data.ActivityDuration + "</td><td>" + data.AcwTime + "</td><td>" + data.AvghandleTime + "</td><td>" + data.Pending + "</td><td>" + data.Replied + "</td></tr>")
                        });
                        $("#AgentView").DataTable({
                            searching: false,
                            response: true,
                            bSort: false,
                        });
                    }
                    $("#showimage").removeClass("show");
                    $("#showimage").addClass("hideimage");                  
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });

        }





    </script>
</asp:Content>