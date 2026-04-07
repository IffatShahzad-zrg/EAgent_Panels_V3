<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Dashboard.aspx.vb" Inherits="EmailAgentInterface_Panels.Dashboard" MasterPageFile="~/Agent_Panel/AgentMasterPage.Master"%>


<asp:Content ID="Content1" ContentPlaceHolderID="cphHead" runat="server">
    <link href="../css/agentViewCss/AgentView_css.css" rel="stylesheet" />
    <%--<link href="../css/agentViewCss/style.css" rel="stylesheet" />--%>
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
    <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    OneView eAgent Interface
                </li>
                <li>
                    Dashboard
                </li>
                
            </ul>
        </div>   
    
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="cphPageContent" runat="server">


    <div id="showimage" class="hideimage modalBackground" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; z-index: 1;">
        <img src="../Images/loader-unscreen.gif" style="position: fixed; top: 39%; left: 55%; margin-top: -50px; margin-left: -100px;" />
    </div>

    <div class="row">
        <div class="col-md-12 row form-inline" style="display: flex; flex-direction: row">
            <div class="col-md-3 form-group">
                <img src="../Images/logo.png" class="navbar-brand" id="img1" style="width: 38%" />
                <%--<asp:Image class="navbar-brand" ID="img1" runat="server" Width="38%"></asp:Image>--%>
            </div>

            <div class="col-md-6 text-center form-group">
                <h1 class="navbar-brand text-center heading" runat="server" id="heading">eAgent Dashboard
                </h1>
            </div>

            <div class="col-md-3 form-group" style="display:none; flex-direction: row;">
                <h4 class="groupheading">Group: <span>CUS</span></h4>
                <div class="dropdown">
                    <img src="../Images/Menu.jpg" class="dropdown-toggle" id="dropdownMenuButton" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false" style="height: 48px" />
                    <div class="dropdown-menu" aria-labelledby="dropdownMenuButton">
                        <a class="dropdown-item" href="#">About</a>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-md-12 row form-inline" style="display: flex; flex-direction: row;">
            <div class="col-md-3 center">
                <div class="card text-white bg-primary mb-3 radius hei_width">
                    <div class="card-header text-center borderhead"><span class="fonts radius" style="font-size: 16px;">PREVIOUS QUEUE</span></div>
                    <div class="card-body">
                        <h2 class="card-text text-center" id="newemails"><span class="fonts fontsize">00</span></h2>
                    </div>
                </div>

            </div>
          
            <div class="col-md-3 center">
                <div class="card text-white bg-danger mb-3 radius hei_width">
                    <div class="card-header text-center borderheadtwo"><span class="fonts radius ">RECEIVED EMAILS</span></div>
                    <div class="card-body">
                        <h2 class="card-text text-center" id="receivedemail" ><span class="fonts fontsize">00</span></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-3 center">
                <div class="card text-white bg-warning mb-3 radius hei_width">
                    <div class="card-header text-center borderheadthree"><span class="fonts radius ">REPLIED EMAILS</span></div>
                    <div class="card-body">
                        <h2 class="card-text text-center" id="Repliedemails" ><span class="fonts fontsize">00</span></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-3 center">
                <div class="card text-white bg-success mb-3 radius hei_width">
                    <div class="card-header text-center borderheadone"><span class="fonts radius" style="font-size: 16px;">CURRENT QUEUE</span></div>
                    <div class="card-body">

                        <h2 class="card-text text-center" id="pendingemails" ><span class="fonts fontsize">00</span></h2>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <br />
    <div class="row">
        <div class="col-md-12 row form-inline" style="display: flex; flex-direction: row;">
            <div class="col-md-3 center">
                <div class="card text-white bg-warningone mb-3 radius hei_width">
                    <div class="card-header text-center borderhead4"><span class="fonts radius ">QUERY WORKCODES</span></div>
                    <div class="card-body">
                        <h2 class="card-text text-center" id="querywkcode" ><span class="fonts fontsize" style="color: white;">00</span></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-3 center">
                <div class="card text-white bg-successone mb-3 radius hei_width">
                    <div class="card-header text-center borderhead2"><span class="fonts radius">COMPLAINTS WORKCODES</span></div>
                    <div class="card-body">

                        <h2 class="card-text text-center" id="comwkcode" ><span class="fonts fontsize" style="color: white;">00</span></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-3 center">
                <div class="card text-white bg-dangerone mb-3 radius hei_width">
                    <div class="card-header text-center borderhead3"><span class="fonts radius ">REQUEST WORKCODES</span></div>
                    <div class="card-body">
                        <h2 class="card-text text-center" id="requestwcodes" ><span class="fonts fontsize" style="color: white;">00</span></h2>
                    </div>
                </div>
            </div>
            
            <div class="col-md-3 center">
                <div class="card text-white bg-primaryone mb-3 radius hei_width">
                    <div class="card-header text-center borderhead1"><span class="fonts radius">SERVICE LEVEL</span></div>
                    <div class="card-body">
                        <h2 class="card-text text-center" id="srlvl"><span class="fonts fontsize">00</span></h2>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <br />
    <div class="row col-md-12">
        <div class="col-md-9">
            <div class="col-md-12 form-inline">
                <div class="col-md-4 circelcenter">
                    <p class="headingfont" style="color: #FE6B65;"><b>AGENT LOGGED IN</b></p>
                    <span class="dot text-center" style="display: inline-block">
                        <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="Agent_Present">0</h1>
                    </span>
                </div>
                <div class="col-md-4 circelcenter">
                    <p class="headingfont" style="color: #28BDF5;"><b>NOT READY</b></p>
                    <span class="dot1 text-center">
                        <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="NotReady">0</h1>
                    </span>
                </div>
                <div class="col-md-4 circelcenter">
                    <p class="headingfont" style="color: #F4A66B;"><b>READY</b></p>
                    <span class="dot2 text-center">
                        <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="Ready">0</h1>
                    </span>

                </div>
                <div class="col-md-12 form-inline" style="margin-top: 4%">
                    <div class="col-md-4 circelcenter">
                        <p class="headingfont" style="color: #785446;"><b>INBOUND MODE</b></p>
                        <span class="dot3 text-center">
                            <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="Inboundmode">0</h1>
                        </span>
                    </div>
                    <div class="col-md-4 circelcenter">
                        <p class="headingfont" style="color: #FFBB53;"><b>OUTBOUND MODE</b></p>
                        <span class="dot4 text-center">
                            <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="outboundmode">0</h1>
                        </span>
                    </div>
                    <div class="col-md-4 circelcenter">
                        <p class="headingfont" style="color: #7A8F9D;"><b>ACW</b></p>
                        <span class="dot5 text-center">
                            <h1 class="display-4" style="color: #ffffff; margin: 24px 0 0 0;" id="callworkstatus">0</h1>
                        </span>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <div class="col-md-12">
                <table class="table table-striped table-sm table-borderless" id="tblTopAgent">
                    <thead>
                        <tr class="primary">
                            <th scope="col">TOP AGENTS</th>
                            <th scope="col" class="float-right">COUNT</th>

                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>
                <div style="clear: both"></div>
                <table class="table table-striped table-sm table-borderless" id="tblWorkcodes">
                    <thead>
                        <tr class="theadcolor">
                            <th scope="col">TOP WORKCODES</th>
                            <th scope="col" class="float-right">COUNT</th>

                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>             
            </div>
        </div>
    </div>



    <script>

        $(document).ready(function () {
            invokingOnLoadPromise();
            // CasesRecords();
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
                        $("#newemails").html(records[0].Previousqueue);
                        $("#pendingemails").html(records[0].CurrentQueue);
                        $("#receivedemail").html(records[0].ReceivedEmails);
                        $("#Repliedemails").html(records[0].RepliedEmails); 
                        $("#srlvl").html(records[0].ServiceLevel + "%"); 
                        
                    }
                   
                },
                error: function (xhr, status, error) {

                    alert(error);
                }
            });

        }
       
        function Workcodes()
        {
            $.ajax({
                type: "POST",
                url: "Dashboard.aspx/WokcodesRecords",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                data: {},
                success: function (response) {
                    if (response.d != '') {
                        var result = $.parseJSON(response.d);
                        $("#comwkcode").html(result[0].ComplainWorkCodes);
                        $("#requestwcodes").html(result[0].RequestWorkCodes);
                        $("#querywkcode").html(result[0].QueryWorkCodes);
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
                        $("#NotReady").html(result[0].NotReady);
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
                        $("#callworkstatus").html(result[0].CallWorkStatus);
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });        
        }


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
                            $("#tblTopAgent  tbody").append("<tr><td>" + data.UserName + "</td><td style='text-align:right;'>" + data.CallCount + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });        
        }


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
                            $("#tblWorkcodes  tbody").append("<tr><td>" + data.Workcode + "</td><td style='text-align:right;'>" + data.CallCount + "</td></tr>")
                        });
                    }
                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });        
        }


            function showloader()
            {
                $("#showimage").removeClass("hideimage");
                $("#showimage").addClass("show");
            }
            function hideloader()
            { 
                $("#showimage").removeClass("show");
                $("#showimage").addClass("hideimage");
            }


            //Promise 
        
            var onLoadPromise = new Promise(function(resolve, reject){              
          
                CasesRecords();
                Workcodes(); 
                AgentRecords();
                InboundOutboundMode();
                TopFiveAgent();
                TopWorkcodes();
                
            })
                               
          
            async function invokingOnLoadPromise()
            {
                //showloader();
                await onLoadPromise.then((data)=>{
                    console.log(data);                
                });
                //hideloader();
                console.log("Executed");
            }
    </script>

</asp:Content>
