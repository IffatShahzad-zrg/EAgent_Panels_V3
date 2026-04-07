
var xmlHttp = null;
var _timerAliveTime;
var _timerAliveTimeInterval = -1;
var SetInterval_AliveTime = 60000;
var _testTimer;

AliveTimeInterval = SetInterval_AliveTime;
function StartAliveTimeTimerAgent(Interval) {

    _timerAliveTimeInterval = Interval;
    InitiateXMLHttpRequestAliveTimeAgent(Interval);
}

function StartAliveTimeTimer(Interval) {
   
    _timerAliveTimeInterval = Interval;
    InitiateXMLHttpRequestAliveTime(Interval);
}

function stopTimerAliveTime() {
    clearTimeout(_testTimer);    
}

function ResetTimerAliveTime(Interval) {
    stopTimerAliveTime();
    _timerAliveTimeInterval = Interval;
    _timerAliveTime = setTimeout("InitiateXMLHttpRequestAliveTime()", _timerAliveTimeInterval);
}

function InitiateXMLHttpRequestAliveTime(Interval) {
    
        $.ajax({
            url: '../Agent_Panel/AliveTimerPage.aspx/UpdateAliveTimer',
            data: {},
            type: "POST",
           
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {

                 if (data.d.substring(0, 11) == "Exception: ") {
                    alert(data.d);
                }
            },

            error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
        });
        _testTimer = setTimeout(function () {
        
        InitiateXMLHttpRequestAliveTime(Interval);
    }, (Interval * 1000));


}

function InitiateXMLHttpRequestAliveTimeAgent(Interval) {

    $.ajax({
        url: 'AliveTimerPage.aspx/UpdateAliveTimer',
        data: {},
        type: "POST",

        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {

            if (data.d == "1") {
                
            }
            
        },

        error: function (data, status, jqXHR) { hideloader(); var err = JSON.parse(data.responseText); alert(err.Message); }
    });
    _testTimer = setTimeout(function () {
        //window.location.reload();
        InitiateXMLHttpRequestAliveTimeAgent(Interval);
    }, (Interval * 1000));


}


function FillAliveTimeTable() {

    //alert(1);
    //    if (xmlHttp.readyState == 4 && xmlHttp.status == 200) {
    if (_timerAliveTimeInterval > -1)
        _timerAliveTime = setTimeout("InitiateXMLHttpRequestAliveTime()", _timerAliveTimeInterval);


}

function OnFail(result) {
    if (_timerAliveTimeInterval > -1)
        _timerAliveTime = setTimeout("InitiateXMLHttpRequestAliveTime()", _timerAliveTimeInterval);
}