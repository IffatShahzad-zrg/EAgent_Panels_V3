<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AdvanceQuery.aspx.vb" Inherits="EmailAgentInterface_Panels.AdvanceQuery" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Advance Query</title>
    <script>
        (function () {
            const theme = localStorage.getItem('nightMode') === 'true'
                ? 'dark'
                : 'light';
            document.documentElement.setAttribute('data-theme', theme);
        })();
</script>		
    <script src="../scripts/jquery.min.js"></script>
    <script src="../scripts/jquery.dataTables.min.js"></script>
      <script src="../scripts/jqueryDataTableToExcel.js"></script>
     <script src="../scripts/bootstrap.min.js"></script>
     <script src="../scripts/theme-toggle.js"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <link href="../css/bootstrap_min.css" rel="stylesheet" /> 
    <link href="../css/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../css/buttons.dataTables.min.css" rel="stylesheet" />
     <link href="../css/theme-toggle.css" rel="stylesheet" />    
    <style>
         html[data-theme="light"]  .card-header {
            background-color: darkgreen/*rgb(227 24 54)*/;
            color: white;
        }
          html[data-theme="dark"]  .card-header ,html[data-theme="dark"]  #logDIV{
    
    color: white;
}

        html[data-theme="light"] .card-header:hover {
            /*background-color: darkgreen*//*rgb(227 24 54)*/;
            background-color: green;
        }

        html[data-theme="dark"] .card-header:hover, html[data-theme="dark"] .card {
    /*background-color: darkgreen*//*rgb(227 24 54)*/
    background-color: #282c28;
    
}

        .hide {
            display: none;
        }
        
        .show {
            display: block;
        }

        table.dataTable tbody th, table.dataTable tbody td {
            padding: 1px 10px;
        }

        body {
            overflow-x: hidden;
        }

       
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .form-check-label {
            cursor: pointer;
        }

        .dt-buttons {
            float: right !important;
        }

        .dt-buttons .buttons-excel {
            color: white !important;
            /*background-color: rgba(16, 114, 60, 0.8) !important;*/
            background-color:#438EB9;
            border: 1px solid #438EB9 !important;
            border-radius: 3px !important;
        }
        ::-webkit-scrollbar {
          width: 8px;
        }
        
        ::-webkit-scrollbar-thumb {
          background: #888; 
        }

        ::-webkit-scrollbar-thumb:hover {
          background: #555; 
        }

               /* .theme-switch {
            position: relative;
            display: inline-block;
            width: 50px;
            height: 25px;
            cursor:pointer;
             margin-top:10px;
            font-size:22px;
        }*/


        /*.theme-switch input {
            opacity: 0;
            width: 0;
            height: 0;
        }*/
/*
        .theme-switch .slider {
            position: absolute;
            cursor: pointer;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background-color: #ccc;
            transition: 0.4s;
            border-radius: 34px;
        }
*/
       /* .theme-switch .slider::before {
            position: absolute;
            content: "";
            height: 22px;
            width: 22px;
            left: 3px;
            bottom: 3px;
            background-color: white;
            transition: 0.4s;
            border-radius: 50%;
            box-shadow: 0 2px 4px rgba(0,0,0,0.2);
        }
*/
        /*.theme-switch input:checked + .slider {
            background-color: #22c55e;*/ /* green when ON */
        /*}

        .theme-switch input:checked + .slider::before {
            transform: translateX(22px);
        }*/

    </style>
</head>

<body>
<%--    <button class="theme-toggle" id="nightModeToggle" type="button"></button>        --%>
      <div style ="height:50px;"><label class="theme-switch" title="Dark Mode" style="float:right;">
                                <input type="checkbox" id="nightModeToggle"/>
                                <span class="slider"></span>
                            </label>
				
    <button onclick="scrollSmoothToBottom()" style="background:none;border:none;width:30px;height:20px;margin-top:15px;">
        <img src="../Images/arrow-down.png"  style="width:100%;height:100%;"/>
    </button>
          </div>
    <form id="form1" runat="server">
        <input type="hidden" runat="server" id="hdnAllowDelete" />
        <input type="hidden" runat="server" id="hdnRowCount" />
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div id="showimage" class="hide modalBackground" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; z-index: 1;">           
            <img src="../Images/loader-unscreen.gif" style="position: fixed; top: 34%; left: 47%; margin-top: -50px; margin-left: -100px;" />
        </div>
        <div id="navbar">
            <ul class="nav" >
              <li class="nav-item col-md-6">
                <a class="nav-link card-header text-left" href="#LogsViewer"><h4 class="text-left">Logs Viewer</h4></a>
              </li>
  
              <li class="nav-item col-md-6">
                <a class="nav-link card-header text-left" href="#DatabaseViewer" ><h4 class="text-left">Database Viewer</h4></a>
              </li>
            </ul>
        </div>
        <div id="LogsViewer">
            <div class="card container-fluid">
                <div class="card-body">
                    <div class="row" style="padding:20px 22px 8px 22px;">                       
                                <div class="col-md-4">                                   
                                    <div class="form-group form-inline">
                                        
                                        <input type="date" id="txtDate" runat="server" style="width:100%;"/>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group form-inline" >
                                       
                                        <select style="height:25px;width:100%;" id="sltApplication" runat="server">
                                            <option value="campaignservicedebug">Campaign Service Debug Logs</option>
                                            <option value="campaignserviceerror">Campaign Service Error Logs</option>
                                            <option value="checkuser">Check User Logs</option>
                                            <option value="serviceerror">EMS Service Error Logs</option>
                                            <option value="escalationservice">Escalation Logs</option>
                                            <option value="fetchedemails">Fetched Emails Logs</option> 
                                            <option value="lostandfound">Lost & Found Logs</option>
                                            <option value="panelactivity">Panel Activity Logs</option>
                                            <option value="panelerror">Panel Error Logs</option>
                                            <option value="panelfifoactivity">Panel Fifo Activity Logs</option>
                                            <option value="previousqueue">Previous Queue Logs</option>
                                            <option value="processservice">Process Emails Logs</option>
                                            <option value="retrieveservice">Retrieve Logs</option>                                  
                                            <option value="whatsappservicedebug">WhatsaApp Service Debug Logs</option>                                            
                                            <option value="whatsappserviceerror">WhatsaApp Service Error Logs</option> 
															 
                                        </select>
                                    </div>
                                </div>
                           
                        <div class="col-md-4" >
                            <%--<div class="col-md-6">--%>
                                <button type="button" id="btnGetLogs" class="btn btn-sm" style="background-color:#365333;color:#ffffff;display:inline">Get Logs</button>
                            <%--</div>
                            <div class="col-md-6">--%>
                                <asp:Button ID="btnExportLogs" runat="server" class="btn btn-sm" Text="Export Logs" style="background-color:#365333;color:#ffffff;" OnClick="btnExportLogs_Click" />
                            <%--</div>--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="DatabaseViewer">
            <div class="card container-fluid">
               
                
                <div class="card-body">
                    <div class="col-md-12 form-inline" >
                        <div class="col-md-1">
                            <label class="text-left" style="display: inline-block;font-weight:400;">Select Table</label>
                        </div>
                        <div class="col-md-11">
                            <br /><br />
                            <div class="row">
                                <div class="col-md-3">
                                    <div  style="float:left;">
                                        <label style="font-weight:400;">
                                            <input type="radio"  name="data" value="Email_Transactions" />
                                            Email_Transactions
                                        </label>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                <div class="form-check" style="float:left;">
                                    <label class="form-check-label" style="font-weight:400;">
                                        <input type="radio" class="form-check-input" name="data" value="Case_Master" />
                                        Case_Master</label>
                                </div>
                            </div>                            
                                <div class="col-md-3">
                                    <div class="form-check" style="float:left;">
                                        <label class="form-check-label" style="font-weight:400;">
                                            <input type="radio" class="form-check-input" name="data" value="EmailAssignData" />
                                            EmailAssignData</label>
                                    </div>
                                </div>                            
                                <div class="col-md-3">
                                    <div class="form-check" style="float:left;">
                                        <label class="form-check-label" style="font-weight:400;">
                                            <input type="radio" class="form-check-input" name="data" value="Users" />
                                            Users</label>
                                    </div>
                                </div> 
                            </div>
                            <br /><br />
                            
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-check" style="float:left;">
                                        <label class="form-check-label" style="font-weight:400;">
                                            <input type="radio" class="form-check-input" name="data" value="Agent_Activity_Log" />
                                            Agent_Activity_Log</label>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-check" style="float:left;">
                                        <label class="form-check-label" style="font-weight:400;">
                                            <input type="radio" class="form-check-input" name="data" value="Contacts" />
                                            Contacts</label>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-check" style="float:left;">
                                        <label class="form-check-label" style="font-weight:400;">
                                            <input type="radio" class="form-check-input" name="data" value="IpAddresses" />
                                            Ip Addresses
                                        </label>
                                    </div>
                                </div>
                                <div class="col-md-3" runat="server" id="divCustomOption" visible="false">
                                    <div class="form-check" style="float:left;">
                                        <label class="form-check-label" style="font-weight:400;">
                                            <input type="radio" class="form-check-input" name="data" value="Custom" />
                                            Custom
                                        </label>
                                    </div>
                                </div>
                            </div>
                            
                              <br /><br />                         
                            
                            
                        </div>
                    </div>
                    <br /><br />
                    <div class="col-md-12 form-inline">

                        <div class="col-md-1" style="width:90%;">
                            <label class="text-left" style="display: inline-block;font-weight:400;">Where</label>
                        </div>
                        <div class="col-md-9" style="width:80%;">
                            <input type="text" runat="server" id="claues" class="form-group col-md-12" />
                        </div>
                        <div class="col-md-2">
                            <div class="col-md-6">
                                <input type="button" value="Run" class="btn btn-sm" style="float:right;background-color:#365333;color:#ffffff;" id="Run" />
                            </div>
                            <div class="col-md-6">
                                <input type="button" value="Get Counts" class="btn btn-sm" id="ShowCounts" style="background-color:#365333;color:#ffffff;" />
                            </div>
                            
                        </div>
                    </div>

                    
                </div>
            </div>
        </div>
       <div id="countDIV" class="col-md-12 text-center mt-4 hide">
                        <label id="lblRecordsCount"></label>
                    </div>
        
                    <div id="btnDiv" class="hide">
                        <button type='button' onclick="reverseLog()" style="background:none;border:none;width:30px;height:20px;float:right;">
                            <img src="../Images/replace.jpg"  style="width:100%;height:100%;"/>
                        </button>
                    </div>
        <div id="logDIV" class="col-md-12 mt-4 hide container" style="overflow-x:scroll;white-space: pre;">
                        
                    </div>
                    <div id="tables" class="col-md-12 mt-4 hide">
                        <%--<asp:PlaceHolder ID = "PlaceHolder1" runat="server" />--%>
                        <table id="BindRecords" class="table-sm table-responsive nowrap">
                            <thead>
                                <tr></tr>
                            </thead>
                            <tbody>
                            </tbody>
                        </table>
                    </div>
        <asp:HiddenField ID="rdlvalue" runat="server" />
    </form>
    <button onclick="scrollSmoothToTop()" style="background:none;border:none;width:30px;height:20px;">
        <img src="../Images/arrow-up.png"  style="width:100%;height:100%;color:green;"/>        
    </button>
</body>

</html>

<script>
    

    const scrollingElement = (document.scrollingElement || document.body);
    // Require jQuery
    const scrollSmoothToBottom = () => {
        $(scrollingElement).animate({
            scrollTop: document.body.scrollHeight,
        }, 500);
    }

    const scrollSmoothToTop = () => {
        $(scrollingElement).animate({
            scrollTop: 0,
        }, 500);
    }

    function reverseLog() {
        var str = document.getElementById("logDIV").innerText;
        document.getElementById("logDIV").innerHTML = '<p>' + str.split("\n").reverse().join("\n"); + '</p>';
        $("#btnDiv").addClass("show");
        $("#logDIV").addClass("show");
        $("#countDIV").addClass("hide");
        $("#tables").addClass("hide");
        $("#tables").removeClass("show");
         hideloader();
       
    }
    

    $('#navbar a').click(function () {
        $("#tables").addClass("hide");
        $("#tables").removeClass("show");
        $("#countDIV").removeClass("show");
        $("#countDIV").addClass("hide");
        $("#logDIV").removeClass("show");
        $("#logDIV").addClass("hide");
        $("#btnDiv").removeClass("show");
        $("#btnDiv").addClass("hide");
        $('#LogsViewer').hide();
        $('#DatabaseViewer').hide();
        $('#navbar').show();
        $($(this).attr('href')).show();
        
    });
    

    $(document).ready(function () {
        $('#LogsViewer').hide();
        $('#DatabaseViewer').hide();
        
        var Datavalue = '';
        var Clause = '';
        var Query = '';
        $('[type="radio"]').change(function () {

            if (this.checked) {
                $('[type="radio"]').not(this).prop('checked', false);
                Datavalue = this.value;
                $("#rdlvalue").val(Datavalue);
            }
            $("#claues").val("");
            
            $("#countDIV").addClass("hide");
            $("#logDIV").addClass("hide");
            $("#logDIV").removeClass("show");
            $("#btnDiv").removeClass("show");
            $("#btnDiv").addClass("hide");
            $("#tables").addClass("hide");
            $("#tables").removeClass("show");
        });
        $("#Run").click(() => {
            Clause = $("#claues").val();
            if (Datavalue == '') {
                alert("please select table");
            }
          
            else {
                $("#logDIV").addClass("hide");
                $("#logDIV").removeClass("show");
                $("#btnDiv").removeClass("show");
                $("#btnDiv").addClass("hide");
                $("#showimage").removeClass("hide");
                GetdatabaseRecords(Datavalue, Clause);
            }
        });
        
        $("#ShowCounts").click(function (e) {
            e.preventDefault();
            var tableName = $('[type="radio"]:checked').val();
            if (tableName == undefined) {
                alert("Please select table.");
            }
            else {
                showloader();
                var whereClause = $("#claues").val();
                PageMethods.GetCount(tableName, whereClause, function (res) {
                    if (res.length > 0) {
                        if (res[0] == "success") {
                            $("#countDIV").removeClass("hide");
                            $("#tables").addClass("hide");
                            $("#logDIV").addClass("hide");
                            $("#logDIV").removeClass("show");
                            $("#btnDiv").removeClass("show");
                            $("#btnDiv").addClass("hide");
                            $("#tables").removeClass("show");
                            $("#lblRecordsCount").html("<b>" + res[1] + "</b> records exist in " + tableName);
                            hideloader();
                        }
                        else if (res[0] == "norecordfound") {
                            alert(res[1]);
                            hideloader();
                        }
                        else if (res[0] == "exception") {
                            alert("Exception: " + res[1]);
                            hideloader();
                        }
                    }
                }, function (xhr, status, error) {
                     var err = JSON.parse(xhr.responseText); alert(err.Message);
                   
                    hideloader();
                });
            }
        });

        $("#btnGetLogs").click(function (e) {
            e.preventDefault();
            
            var toDate = $("#txtDate").val();
            var appName = $("#sltApplication option:selected").val();
          
            if (toDate == "") {
                alert("Please select date");
                $("#txtDate").val();
            }
            else {
                showloader();
                PageMethods.GetLogs(toDate, appName, function (res) {
                    if (res.length > 0) {
                        if (res[0] == "success") {
                            
                            document.getElementById("logDIV").innerHTML = '<p>' + res[1] + '</p>';
                            
                            $("#btnDiv").addClass("show");
                            $("#logDIV").addClass("show");
                            $("#countDIV").addClass("hide");
                            $("#tables").addClass("hide");
                            $("#tables").removeClass("show");
                            hideloader();
                           
                        }
                        else if (res[0] == "nologsfound") {
                            alert(res[1]);
                            hideloader();
                        }
                        else if (res[0] == "exception") {
                            alert("Exception: " + res[1]);
                            hideloader();
                        }
                       
                    }
                    else {
                        alert("Something went wrong for more information kindly check log files.");
                        hideloader();
                    }
                

                }, function (xhr, status, error) {
                   
                   var err = JSON.parse(xhr.responseText); alert(err.Message); 
                    hideloader();
                });
            }
        });

        $("#btnExportLogs").click(function (e) {
            e.preventDefault();
            
            var toDate = $("#txtDate").val();
            var appName = $("#sltApplication option:selected").val();
          
                if (toDate == "") {
                alert("Please select to date");
                $("#txtDate").val();
            }
            else {
                showloader();
                PageMethods.ExportLogs(toDate, appName, function (res) {
                    hideloader();
                    

                }, function (xhr, status, error) {

                                                  
                    var err = JSON.parse(xhr.responseText); alert(err.Message); 
                            
                    hideloader();
                });
            }
        });
    });
    function GetdatabaseRecords(Data, clause) {

        PageMethods.GetRecords(Data, clause,document.getElementById("<%=hdnAllowDelete.ClientID %>").value,document.getElementById("<%=hdnRowCount.ClientID %>").value, (res) => {
            if (res != "[]") {
                var splitedRes = res.split('|')
                if ($.trim(splitedRes[0]) == "CustomSuccess") {
                    $("#lblRecordsCount").html("Query run successfully. <b>" + $.trim(splitedRes[1]) + "</b> rows affected.");
                    $("#showimage").addClass("hide");
                    $("#countDIV").removeClass("hide");
                    $("#tables").addClass("hide");
                    $("#tables").removeClass("show");
                }
                else if ($.trim(splitedRes[0]) == "Delete query is not allowed.") {
                    $("#lblRecordsCount").html("Delete query is not allowed.");
                    $("#showimage").addClass("hide");
                    $("#countDIV").removeClass("hide");
                    $("#tables").addClass("hide");
                    $("#tables").removeClass("show");
                }
                else if ($.trim(splitedRes[0]) != "False") {
                    binddata(res, Data);
                    
                }
                else {
                    $("#lblRecordsCount").html("Rows are <b>" + $.trim(splitedRes[1]) + "</b> that is exceeding the limit. Please narrow your query");
                    $("#showimage").addClass("hide");
                    $("#countDIV").removeClass("hide");
                    $("#tables").addClass("hide");
                    $("#tables").removeClass("show");
                }
            }
            else {

                var a = $("#BindRecords thead tr th").length;
                if (a > 0) {
                    $("#BindRecords").removeClass("table-bordered");
                    $("#BindRecords").DataTable().destroy();
                    $("#BindRecords thead tr").html("");
                    $("#BindRecords tbody").html("");
                }
                alert("No records found");
               
                $("#showimage").addClass("hide");
            }

        }, (xhr, status, error) => {
            alert(error);
        });
    }
   

    function binddata(res, Data) {
        var a = $("#BindRecords thead tr th").length;
        if (a > 0) {
            $("#BindRecords").DataTable().destroy();
        }
        $("#BindRecords thead tr").html("");
        $("#BindRecords tbody").html("");
        $("#tables").addClass("show");
        var result = $.parseJSON(res);
        var index;

        for (index = 0; index < 1; index++) {
            var obj = result[index];
            $.each(obj, function (value, key) {
                $("#BindRecords thead tr:eq(0)").append("<th>" + value + "</th>");
            });
        }
        for (index = 0; index < result.length; index++) {
            var obj = result[index];
            var tr = document.createElement("tr");
            $.each(obj, function (value, key) {
                var newTD = document.createElement("td");
                var dateReg = /^\d{4}([./-])\d{2}\1\d{2}$/;
                var splitedData = key == null ? " " : key.toString().split('T');
                var isValidDate = splitedData[0].match(dateReg);
                if (isValidDate != null) {
                    var correctDate = dateFormat(key);
                    newTD.innerHTML = correctDate;
                }
                else {
                    newTD.innerHTML = key
                }
                tr.append(newTD);
            });
            $("#BindRecords tbody ").append(tr);
            tr = document.createElement("tr");
        }
        $("#BindRecords").DataTable({
            searching: false,
            responsive: true,
            bSort: false,
            "dom": 'lBfrtip',
            buttons: [
                {
                    extend: 'excelHtml5',
                    text: 'Export to Excel',
                    title: Data + ' - ' + onlyDateFormat(new Date()),                    
                    download: 'open',
                    orientation: 'landscape',
                    exportOptions: {
                        columns: ':visible'
                    }
                }]
        });
        $("#BindRecords").addClass("table-bordered");
        $("#showimage").addClass("hide");
        $("#countDIV").addClass("hide");
        hideloader();
    }
   
    function onlyDateFormat(str) {
        var date = new Date(str),
            mnth = ("0" + (date.getMonth() + 1)).slice(-2),
            day = ("0" + date.getDate()).slice(-2);
        var correctDate = [day, mnth, date.getFullYear()].join("-");
        return correctDate
    }
    function dateFormat(str) {
        var date = new Date(str),
            mnth = ("0" + (date.getMonth() + 1)).slice(-2),
            day = ("0" + date.getDate()).slice(-2);
        var time = formatAMPM(date);
        var correctDate = [day, mnth, date.getFullYear()].join("-");
        return correctDate + " " + time;
    }
    function formatAMPM(date) {
        var hours = date.getHours();
        var minutes = date.getMinutes();
        var ampm = hours >= 12 ? 'PM' : 'AM';
        hours = hours % 12;
        hours = hours ? hours : 12;
        minutes = minutes < 10 ? '0' + minutes : minutes;
        var strTime = hours + ':' + minutes + ' ' + ampm;
        return strTime;
    }
    function showloader() { $("#showimage").removeClass("hide"); }
    function hideloader() { $("#showimage").addClass("hide"); }

</script>
