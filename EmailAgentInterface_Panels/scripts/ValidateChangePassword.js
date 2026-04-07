function validatePassword() {
    console.log("B");
    var password = document.getElementById('ctl00_txtNewPassword').value;
    var len = document.getElementById('ctl00_hfMinPassLength').value;
    var comp = document.getElementById('ctl00_hfPassComplexity').value;
    var warning = document.getElementById('ctl00_lblWarning');
    console.log(password); console.log(len); console.log(comp); console.log(warning);
    if (password.length < len) {
        console.log("BB");
    document.getElementById("btnChangePassword").style.display = "none";
    warning.innerHTML = "Password must be at least 8 characters.";
    $("ctl00_txtNewPassword").focus();
}
else if (comp == "Yes") {
    if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
        document.getElementById("btnChangePassword").style.display = "none";
        warning.innerHTML = "Password must contain both uppercase and lowercase characters";
        $("ctl00_txtNewPassword").focus();
    }

    else if (/[~`#$%\^&*[\]\\';,{}|\\":<>]/g.test(password) == true) {
        document.getElementById("btnChangePassword").style.display = "none";
        warning.innerHTML = "Character should in given list !,+,-,=,_,/,?.";
        $("ctl00_txtNewPassword").focus();
    }
    else if (!password.match(/(.*[!,+,=,-,_,/,?])/)) {
        document.getElementById("btnChangePassword").style.display = "none";
        warning.innerHTML = "Password must contain at least one special character !,+,-,=,_,/,?.";
        $("ctl00_txtNewPassword").focus();
    }

    else if (!password.match(/(?=.*\d)/)) {
        document.getElementById("btnChangePassword").style.display = "none";
        warning.innerHTML = "Password must contain at least one digit.";
        $("ctl00_txtNewPassword").focus();

    }
    else {
        warning.style.color = "green";
        warning.innerHTML = "Valid Password!";
        $("ctl00_txtNewPassword").blur();
        document.getElementById("btnChangePassword").style.display = "block";
    }
}

};