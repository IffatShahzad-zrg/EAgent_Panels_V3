
(function (win) {
    //Private variables
    var _LOCALSTORAGE_KEY = 'WINDOW_VALIDATION';

    function WindowStateManager() {
        //this.resetWindows();
    }


    WindowStateManager.prototype.resetWindows = function () {
        localStorage.removeItem(_LOCALSTORAGE_KEY);
    };

    win.WindowStateManager = WindowStateManager;
})(window);

var WindowStateManager = new WindowStateManager();

//Resets the count in case something goes wrong in code
WindowStateManager.resetWindows()
