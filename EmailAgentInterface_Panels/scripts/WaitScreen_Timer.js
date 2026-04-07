
var xmlHttp = null;
var _timerWaitScreen;
var _timerWaitScreenInterval = -1;
var SetInterval_WaitScreen = 60000;
var _testTimer;

WaitScreenInterval = SetInterval_WaitScreen;


function StartTimerWaitScreen(Interval) {

    _timerWaitScreenInterval = Interval;
    InitiateXMLHttpRequestWaitScreen(Interval);
}

function stopTimerWaitScreen() {
    clearTimeout(_testTimer);
    //if (_timerWaitScreen != null) {
    //    clearTimeout(_timerWaitScreen);
    //    _timerWaitScreen = null;
    //    _timerWaitScreenInterval = -1;
    //}
}

function ResetTimerWaitScreen(Interval) {
    stopTimerWaitScreen();
    _timerWaitScreenInterval = Interval;
    _timerWaitScreen = setTimeout("InitiateXMLHttpRequestWaitScreen()", _timerWaitScreenInterval);
}

function InitiateXMLHttpRequestWaitScreen(Interval) {

    _testTimer = setTimeout(function () {
        window.location.reload();
    }, Interval);


    //setTimeout(function () {
    //    window.location.reload();
    //}, Interval);

}


function FillWaitScreenTable() {

    //alert(1);
    //    if (xmlHttp.readyState == 4 && xmlHttp.status == 200) {
    if (_timerWaitScreenInterval > -1)
        _timerWaitScreen = setTimeout("InitiateXMLHttpRequestWaitScreen()", _timerWaitScreenInterval);


}

function OnFail(result) {
    if (_timerWaitScreenInterval > -1)
        _timerWaitScreen = setTimeout("InitiateXMLHttpRequestWaitScreen()", _timerWaitScreenInterval);
}