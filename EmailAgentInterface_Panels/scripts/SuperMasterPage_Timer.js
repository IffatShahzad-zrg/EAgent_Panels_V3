

var xmlHttp = null;
var _timerSuperMasterPage;
var _timerSuperMasterPageInterval = -1;
var SetInterval_SuperMasterPage = 60000;
var _testTimer;

SuperMasterPageInterval = SetInterval_SuperMasterPage;


function StartTimerSuperMasterPage(Interval) {
    
    _timerSuperMasterPageInterval = Interval;
    InitiateXMLHttpRequestSuperMasterPage(Interval);
}

function stopTimerSuperMasterPage() {
    clearTimeout(_testTimer);

    //if (_timerSuperMasterPage != null) {
    //    clearTimeout(_timerSuperMasterPage);
    //    _timerSuperMasterPage = null;
    //    _timerSuperMasterPageInterval = -1;
    //}
}

function ResetTimerSuperMasterPage(Interval) {
    stopTimerSuperMasterPage();
    _timerSuperMasterPageInterval = Interval;
    _timerSuperMasterPage = setTimeout("InitiateXMLHttpRequestSuperMasterPage()", _timerSuperMasterPageInterval);
}

function InitiateXMLHttpRequestSuperMasterPage(Interval) {
    //_timerSuperMasterPageInterval = Interval;
    //_timerSuperMasterPage = setTimeout("InitiateXMLHttpRequestSuperMasterPage()", _timerSuperMasterPageInterval);
    _testTimer = setTimeout(function () {
        window.location.reload();
    }, Interval);

}


function FillSuperMasterPageTable() {

    //alert(1);
    //    if (xmlHttp.readyState == 4 && xmlHttp.status == 200) {
    if (_timerSuperMasterPageInterval > -1)
        _timerSuperMasterPage = setTimeout("InitiateXMLHttpRequestSuperMasterPage()", _timerSuperMasterPageInterval);

   
}

function OnFail(result) {
    if (_timerSuperMasterPageInterval > -1)
        _timerSuperMasterPage = setTimeout("InitiateXMLHttpRequestSuperMasterPage()", _timerSuperMasterPageInterval);
}