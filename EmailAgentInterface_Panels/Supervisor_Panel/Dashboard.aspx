<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master" CodeBehind="Dashboard.aspx.vb" Inherits="EmailAgentInterface_Panels.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphHead" runat="server">
    <script src="../scripts/chart.js"></script>
    <link href="../css/DashboardUI.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cphPageContent" runat="server">

<small style="float:right;vertical-align:middle;"><span class="text-success" style="font-weight: 500; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>                        
    <div id="showimage" class="hideimage modalBackground" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; z-index: 1;">
        <img src="../Images/loader-unscreen.gif" style="position: fixed; top: 39%; left: 55%; margin-top: -50px; margin-left: -100px;" />
    </div>
    <%--Emial Dashboard Work--%>
            <div id="emailDashboard" class="dashboard-section" style="display:none;">
   <div class="row">
        <div class="col-md-12 row form-inline">
            <div class="row">
                <div class="col-md-9">
                    <div class="col-md-3">
                        <div class="card text-white bg-warning mb-3 radius hei_width">
                            <div class="card-header text-center borderheadthree"><span class="fonts radius">Previous</span></div>
                            <div class="card-body">
                                <h2 class="card-text text-center h2Dashboard" id="previousqueue"><span class="fonts fontsize">00</span></h2>
                            </div>
                        </div>

                    </div>
                    <div class="col-md-3">
                        <div class="card text-white bg-warning mb-3 radius hei_width">
                            <div class="card-header text-center borderheadthree"><span class="fonts radius ">Received Today</span></div>
                            <div class="card-body">
                                <h2 class="card-text text-center h2Dashboard" id="receivedemail"><span class="fonts fontsize">00</span></h2>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-white bg-warning mb-3 radius hei_width">
                            <div class="card-header text-center borderheadthree"><span class="fonts radius">Total Queue</span></div>
                            <div class="card-body">

                                <h2 class="card-text text-center h2Dashboard" id="currentqueue"><span class="fonts fontsize">00</span></h2>
                            </div>
                        </div>

                    </div>
                    <div class="col-md-3">
                        <div class="card text-white bg-warning mb-3 radius hei_width">
                            <div class="card-header text-center borderheadthree"><span class="fonts radius ">Replied Today</span></div>
                            <div class="card-body">
                                <h2 class="card-text text-center h2Dashboard" id="Repliedemails"><span class="fonts fontsize">00</span></h2>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-3">
                    <table class="table table-sm table-borderless" id="tblEmailTopAgent">
                        <thead>
                            <tr class="primary">
                                <th scope="col" class="col-md-9">Top Agents</th>
                                <th scope="col" class="float-right col-md-3">Count</th>

                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
            </div>
            
            <div class="row">
                <div class="col-md-7">
                    <div class="col-md-4 circelcenter">
                        <p class="headingfont" style="color: #FE6B65;"><b>Agent Logged-In</b></p>
                        <span class="dot text-center" style="display: inline-block">
                            <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="Agent_Present">0</h1>
                        </span>
                    </div>

                    <div class="col-md-4 circelcenter">
                        <p class="headingfont" style="color: #F4A66B;"><b>Ready</b></p>
                        <span class="dot2 text-center">
                            <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="Ready">0</h1>
                        </span>

                    </div>


                    <div class="col-md-4 circelcenter">
                        <p class="headingfont" style="color: #FFBB53;"><b>Outbound Mode</b></p>
                        <span class="dot4 text-center">
                            <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="outboundmode">0</h1>
                        </span>
                    </div>
                    </div>
                <div class="col-md-5">
                    <canvas id="chartjs-line"></canvas>
                </div>
            </div>
            
            <div class="row">
                <div class="col-md-3">
                    <h3 style="text-align: center;">Types</h3>
                    <table class="table table-sm table-borderless" id="tblTypeCounts">
                        <thead>
                            <tr class="primary">                                
                                <th scope="col">Type</th>
                                <th scope="col" style="text-align:center;">Count</th>
                                <th scope="col" style="text-align:right;">Percentage</th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
                <div class="col-md-3">
                    <h3 style="text-align: center;">Tones</h3>
                    <table class="table table-sm table-borderless" id="tblToneCounts">
                        <thead>
                            <tr class="theadcolor">                                
                                <th scope="col">Tone</th>
                                <th scope="col" style="text-align:center;">Count</th>
                                <th scope="col" style="text-align:right;">Percentage</th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
                <div class="col-md-3">
                    <h3 style="text-align: center;">Emotions</h3>
                    <table class="table  table-sm table-borderless" id="tblEmotionCounts">
                        <thead>
                            <tr class="primary">                                
                               <th scope="col">Emotion</th>
                                <th scope="col" style="text-align:center;">Count</th>
                                <th scope="col" style="text-align:right;">Percentage</th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
                <div class="col-md-3">
                    <h3 style="text-align: center;">Top 5 Workcodes</h3>
                    <table class="table table-sm table-borderless" id="tblemailWorkcodes">
                        <thead>
                            <tr class="theadcolor">
                                <th scope="col" class="col-md-9">Workcode Description</th>
                                <th scope="col" class="float-right col-md-3">Count</th>

                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>


    </div>
</div>
    
    <%--Social Media Dashboard Work--%>
   <div id="socialMediaDashboard" class="dashboard-section" style="display:none;">
     <div class="row">
        <div class="col-md-12 row form-inline">
    <div class="row">
        <div class="col-md-8">
            <div class="col-md-12 row form-inline" style="display: flex; flex-direction: row;">
                <table class="table table-sm table-borderless" id="tblChannels">
                    <thead>
                        <tr class="primary">
                            <th scope="col" class="col-md-2">Channel</th>
                            <th scope="col" class="float-right col-md-2">Previous</th>
                            <th scope="col" class="float-right col-md-2">Received Today</th>
                            <th scope="col" class="float-right col-md-2">Current Queue</th>
                            <th scope="col" class="float-right col-md-2">Replied Today</th>
                            <th scope="col" class="float-right col-md-2">Junk Today</th>
                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>
            </div>
        </div>
        <div class="col-md-4">
            <table class="table  table-sm table-borderless" id="tblTopAgent">
                <thead>
                    <tr class="theadcolor">
                        <th scope="col" class="col-md-9">Top 3 Agents</th>
                        <th scope="col" class="float-right col-md-3">Count</th>

                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>
        </div>  
        
    </div>
    
    <div class="row">         
       <div class="col-md-6">
                <canvas id="Socialchartjs-line"></canvas>
            </div>
         
             <div class="col-md-6">
                  <h3 style="text-align: center;">Agent Average Reply Time</h3>
            <table class="table  table-sm table-borderless" id="tblaveragewhatsappreply">
                <thead>
                    <tr class="primary">
                        <th scope="col" class="float-right col-md-9">Agent Name</th>
                        <th scope="col" class="float-right col-md-3">Average Reply Time</th>
                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>
        </div>
        </div> 
       

    <div class="row">
           <div class="col-md-4">
            <table class="table  table-sm table-borderless" id="top5Customer">
                <thead>
                    <tr class="theadcolor">
                        <th scope="col" class="col-md-9">Top 5 Webchat Customers</th>
                        <th scope="col" class="float-right col-md-3">Count</th>

                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>
        </div>
        <div class="col-md-4">
            <table class="table table-sm table-borderless" id="top5CustomerWA">
                <thead>
                    <tr class="primary">
                        <th scope="col" class="col-md-9">Top 5 Whatsapp Customers</th>
                        <th scope="col" class="float-right col-md-3">Count</th>

                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>             
        </div>
          
    
        <div class="col-md-4">
            <table class="table table-sm table-borderless" id="tblWorkcodes">
                <thead>
                    <tr class="theadcolor">
                        <th scope="col" class="col-md-9">Top 5 Workcodes</th>
                        <th scope="col" class="float-right col-md-3">Count</th>

                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>             
        </div>
          
    
    </div>
    </div>
       </div>
            </div>

    
    <script>

        function showDashboard(view) {
            if (view === 'email') {
                document.getElementById('emailDashboard').style.display = 'block';
                document.getElementById('socialMediaDashboard').style.display = 'none';

            } else if (view === 'social') {
                document.getElementById('emailDashboard').style.display = 'none';

                document.getElementById('socialMediaDashboard').style.display = 'block';

            }
        }

        const urlParams = new URLSearchParams(window.location.search);
        const view = urlParams.get('view');
        showDashboard(view || 'email');

        $(document).ready(function () {
            invokingOnLoadPromise();

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/WokcodesEmailRecords",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    console.log("Raw Response:", response);
                    var data = JSON.parse(response.d)[0];

                    var complaint = data.ComplaintWorkCodes || 0;
                    var inquiry = data.InquiryWorkCodes || 0;
                    var request = data.RequestWorkCodes || 0;
                    var junk = data.JunkEmails || 0;

                    new Chart(document.getElementById("chartjs-line"), {
                        type: "line",
                        data: {
                            labels: ["Complaint", "Inquiry", "Request", "Junk"],
                            datasets: [{
                                backgroundColor: ['#28a745', '#dc3545', '#ffc107', '#17a2b8'],
                                data: [complaint, inquiry, request, junk]
                            }]
                        },
                        options: {
                            scales: {
                                y: {
                                    beginAtZero: true,
                                    ticks: {
                                        stepSize: 1
                                    }
                                }
                            },
                            plugins: {
                                legend: {
                                    display: false
                                }
                            }
                        }
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching Workcode data: " + error);
                }
            });
        });


        function CasesRecords() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/GetCasesRecords",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var records = $.parseJSON(response.d);
                        $("#previousqueue").html(records[0].Previousqueue);
                        $("#currentqueue").html(records[0].CurrentQueue);
                        $("#receivedemail").html(records[0].ReceivedEmails);
                        $("#Repliedemails").html((records[0].Replied));//+records[0].Junk)); 
                        $("#outboundinitiated").html(records[0].OutboundInitiated);

                    }

                },
                error: function (xhr, status, error) {

                    alert(error);
                }
            });

        }


        function AgentRecords() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/AgentStatus",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $("#Agent_Present").html(result[0].Agent);
                        $("#NotReady").html((result[0].NotReady) + (result[0].CallWorkStatus));
                        $("#Ready").html(result[0].Ready);
                    }
                },

                error: function (xhr, status, error) {
                    alert(error);
                }
            });

        }

        function InboundOutboundMode() {
            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/CallWorkStatus",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $("#Inboundmode").html(result[0].InBoundMode);
                        $("#outboundmode").html(result[0].OutboundMode);
                        $("#outboundsent").html(result[0].outboundsent);
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        }


        function TopFiveEmailAgent() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/TopEmailAgents",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblEmailTopAgent  tbody").append("<tr><td>" + data.Data + "</td><td style='text-align:right;'>" + data.Count + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        }


        function TopEmailWorkcodes() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/TopFiveEmailWorkcodes",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblemailWorkcodes  tbody").append("<tr><td>" + data.Data + "</td><td style='text-align:right;'>" + data.Count + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        };
        /*Type Work*/
        function TypeCategorywork() {
            $.ajax({
                url: "Dashboard.aspx/TypeCategoryWork",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: {},
                success: function (response) {
                    console.log(response);
                    $("#tblTypeCounts tbody").empty();

                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblTypeCounts tbody").append(
                                "<tr><td>" + data.Data +
                                "</td><td style='text-align:center;'>" + data.Count +
                                "</td><td style='text-align:right;'>" + data.Percentage + "%" + "</td></tr>"
                            );
                        });
                    }
                }
            })
        }

        /* Tone Work*/
        function ToneCategorywork() {
            $.ajax({
                url: "Dashboard.aspx/ToneCategoryWork",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: {},
                success: function (response) {
                    console.log(response);
                    $("#tblToneCounts tbody").empty();

                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblToneCounts tbody").append(
                                "<tr><td>" + data.Data +
                                "</td><td style='text-align:center;'>" + data.Count +
                                "</td><td style='text-align:right;'>" + data.Percentage + "%" + "</td></tr>"
                            );
                        });
                    }
                }
            })
        }

        function EmotionCategorywork() {
            $.ajax({
                url: "Dashboard.aspx/EmotionCategoryWork",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: {},
                success: function (response) {
                    console.log(response);
                    $("#tblEmotionCounts tbody").empty();

                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblEmotionCounts tbody").append(
                                "<tr><td>" + data.Data +
                                "</td><td style='text-align:center;'>" + data.Count +
                                "</td><td style='text-align:right;'>" + data.Percentage + "%" + "</td></tr>"
                            );
                        });
                    }
                }
            })
        }


        //Social Media Work

        function ChannelGrid() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/PopulateChannelsGrid",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblChannels  tbody").append("<tr><td>" + data.ChannelName + "</td><td>" + data.Previous + "</td><td>" + data.ReceivedToday + "</td><td>" + data.CurrentQueue + "</td><td>" + data.RepliedToday + "</td><td>" + data.JunkToday + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        }

        /*top 5 agent*/
        function TopFiveAgent() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/TopAgents",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblTopAgent  tbody").append("<tr><td>" + data.Data + "</td><td style='text-align:right;'>" + data.Count + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        };

        /*top workcode*/

        function TopWorkcodes() {

            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/TopFiveWorkcodes",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#tblWorkcodes  tbody").append("<tr><td>" + data.Data + "</td><td style='text-align:right;'>" + data.Count + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });
        };

        /*fetch average reply*/

        $(document).ready(function () {
            fetchSocialAvgReply();
        });
        function fetchSocialAvgReply() {
            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/WhatsAppAverageReply",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    console.log(response);
                    $("#tblaveragewhatsappreply tbody").empty();

                    if (response && response.d) {

                        var parsedData = JSON.parse(response.d);

                        if (Array.isArray(parsedData)) {
                            $.each(parsedData, function (i, data) {
                                $("#tblaveragewhatsappreply tbody").append(
                                    "<tr><td class='float-right'>" + data.Data + "</td>" +
                                    "<td class='float-right'>" + data.Count + "</td></tr>"
                                );
                            });
                        } else {
                            console.log("Parsed data is not an array:", parsedData);
                        }
                    } else {
                        console.log("No data found in response:", response);
                    }
                },
                error: function (error) {
                    console.log("Error fetching data", error);
                }
            });
        }

        /*top 5 customers*/

        function top5Customers() {
            $.ajax({
                url: "Dashboard.aspx/fetchtop5Customers",
                type: "Post",
                contentType: "application/json; charset = utf-8",
                dataType: "json",
                success: function (response) {
                    console.log(response)
                    if (response.d != '') {
                        $("#top5Customer tbody").empty();
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#top5Customer  tbody").append("<tr><td>" + data.Data + "</td><td style='text-align:right;'>" + data.Count + "</td></tr>")
                        });
                    }
                }
            })
        }

        function top5CustomersWA() {
            $.ajax({
                url: "Dashboard.aspx/fetchtop5CustomersWA",
                type: "Post",
                contentType: "application/json; charset = utf-8",
                dataType: "json",
                success: function (response) {
                    console.log(response)
                    if (response.d != '') {
                        $("#top5CustomerWA tbody").empty();
                        var result = $.parseJSON(response.d);
                        $.each(result, function (i, data) {
                            $("#top5CustomerWA  tbody").append("<tr><td>" + data.Data + "</td><td style='text-align:right;'>" + data.Count + "</td></tr>")
                        });
                    }
                }
            })
        }


        /*Workcode Records Work*/
        $(document).ready(function () {
            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/WokcodesRecords",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var data = JSON.parse(response.d)[0];

                    var inquiryWorkCodes = data.InquiryWorkCodes || 0;
                    var requestWorkCodes = data.RequestWorkCodes || 0;
                    var complaintWorkCodes = data.ComplaintWorkCodes || 0;
                    var marketingWorkCodes = data.MarketingWorkCodes || 0;
                    var junkEmails = data.JunkEmails || 0;

                    new Chart(document.getElementById("Socialchartjs-line"), {
                        type: "line",
                        data: {
                            labels: ["Inquiry", "Request", "Complaint", "Marketing", "Junk"],
                            datasets: [{
                                label: "Work Codes Count",
                                backgroundColor: ['#007bff', '#28a745', '#dc3545', '#ffc107', '#17a2b8'],
                                data: [inquiryWorkCodes, requestWorkCodes, complaintWorkCodes, marketingWorkCodes, junkEmails]
                            }]
                        },
                        options: {
                            scales: {
                                y: {
                                    beginAtZero: true,
                                    ticks: {
                                        stepSize: 1
                                    }
                                }
                            },
                            plugins: {
                                legend: {
                                    display: false
                                }
                            }
                        }
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching Workcode data: " + error);
                }
            });
        });

        function showloader() {
            $("#showimage").removeClass("hideimage");
            $("#showimage").addClass("show");
        };

        function hideloader() {
            $("#showimage").removeClass("show");
            $("#showimage").addClass("hideimage");
        };

        var onLoadPromise = new Promise(function (resolve, reject) {
            CasesRecords();
            //Workcodes(); 
            AgentRecords();
            InboundOutboundMode();
            TopFiveEmailAgent();
            TopEmailWorkcodes();
            TypeCategorywork();
            ToneCategorywork();
            EmotionCategorywork();
            ChannelGrid();
            TopFiveAgent();
            TopWorkcodes();
            fetchSocialAvgReply();
            top5Customers();
            top5CustomersWA();
        });

        async function invokingOnLoadPromise() {
            await onLoadPromise.then((data) => {
                console.log(data);
            });
            console.log("Executed");
        };




    </script>

</asp:Content>

