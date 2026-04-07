<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ResetPassword.aspx.vb" Inherits="EmailAgentInterface_Panels.ResetPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <script src="scripts/jquery.min.js"></script> 
    <script src="scripts/bootstrap.min.js"></script>

    <link href="css/bootstrap_min.css" rel="stylesheet" />
    <link href="css/font-awesome/4.5.0/css/font-awesome_min.css" rel="stylesheet" />
    <link href="css/LoginPage.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width" />

    <title>Reset Password</title>

    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
          
    </script>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <input type="hidden" runat="server" id="hdnResetUserID" />
    
    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">
                <%--<img runat="server" src="#" width="80" height="20" id="companyLogo" />--%>
<%--                 <img width="80" height="20" src="#" alt="abc" id="Logo" runat="server"/>--%>
                <h4 style=" color: navy;font-weight: bold"><asp:Label ID="lblAppTitle" runat="server"></asp:Label></h4>                
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblSignIn" Text="Reset Password"></asp:Label></h3>                
            </div>

            <form id="form1" runat="server">    
                <div class="txtBoxDiv">                    
                    <input type="password" id="txtPassword" class="form-control txtBox" placeholder="Enter Password" onkeyup="validatePassword()" onkeydown="validatePassword()"/>     
                 <br />
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                </div>
                <div class="txtBoxDiv">                    
                    <input type="password" id="txtConfirmPassword" class="form-control txtBox" placeholder="Re-Enter Password" />
                    
                </div>
                <div class="txtBoxDiv">
                    <input type="button" id="btnReset" value="Reset Password" class="notReadyBtn btn"/>                    
                </div>  
                <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
            </form>
        </div>
    </div>
     <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
<script type="text/javascript">

     function validatePassword() {
                 var password = document.getElementById("txtPassword").value;
                 var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
                 var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;
                // alert(len +""+ password+""+ comp);
                 if (password == '') {
                     document.getElementById("btnReset").style.display = "none";
                     //alert("Please add password");
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Please add password";
                     $("#txtPassword").focus();
                 }
                 else if (password.length < len) {
                     document.getElementById("btnReset").style.display = "none";
                    // alert("Password must be at least 8 characters.");
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must be at least" + " " + len + " " + " characters.";
                     $("#txtPassword").focus();
                 }
                 else if (comp == "Yes" || comp == "yes") {
                     if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                         document.getElementById("btnReset").style.display = "none";
                        // alert("Password must contain both uppercase and lowercase characters.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain both uppercase and lowercase characters";
                         //alert(password);
                         $("#txtPassword").focus();
                     }
                         <%--else if (!password.match(/(.*[!,%,&,+,-,@,#,$,^,*,?,_,~])/)) {
                         document.getElementById("btnReset").style.display = "none";
                         //  alert("Password must contain at least one special character.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one special character.";
                       //  alert(password);
                         $("#txtPassword").focus();
                     }--%>
                         // else if (/[~`#$%\^&*[\]\\';,/{}|\\":<>/?]/g.test(password) == true) {
                         else if (/[~`#$%\^&*[\]\\';,{}|\\":<>]/g.test(password) == true) {
                             document.getElementById("btnReset").style.display = "none";
                        
                            document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Character should in given list !,+,-,=,_,/,?.";
                      
                            $("#txtNewPassword").focus();
                        }
                        else if (!password.match(/(.*[!,+,=,-,_,/,?])/)) {
                            document.getElementById("btnReset").style.display = "none";
                         
                            document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one special character !,+,-,=,_,/,?.";
                      
                            $("#txtPassword").focus();
                        }
                       
                     else if (!password.match(/(?=.*\d)/)) {
                         document.getElementById("btnReset").style.display = "none";
                         // alert("Password must contain at least one digit.");
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one digit.";
                        // alert(password);
                         $("#txtPassword").focus();

                     }
                     else {
                         document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                         $('txtPassword').blur();
                         document.getElementById("btnReset").style.display = "block";
                    }
                 }
                 else {
                     document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                     $('txtNewPassword').blur();
                     document.getElementById("btnReset").style.display = "block";
                 }
                
             }
    $(function () {
        $("#btnReset").click(function () {

            var audio = document.getElementById("clickOk");
            var validationAudio = document.getElementById("clickFail")
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }

            var password = $("#txtPassword").val();
            var confirmPassword = $("#txtConfirmPassword").val();

            if (password == "") {
                if (validationAudio && localStorage.getItem("audioEnabled") !== "false") {
                    validatePassword.volume = 0.5;
                    validatePassword.play();
                    setTimeout(function () {
                        alert("Password field in empty.");
                        return false;
                    }, 500)
                }
                else {
                    alert("Password field in empty.");
                    return false;
                }
                
            }

            if (confirmPassword == "") {
                if (validationAudio && localStorage.getItem("audioEnabled") !== "false") {
                    validatePassword.volume = 0.5;
                    validatePassword.play();
                    setTimeout(function () {
                        alert("ConfirmPassword field in empty.");
                        return false;
                    }, 500)
                }
                else {
                    alert("ConfirmPassword field in empty.");
                    return false;
                }
            }

            if (password != confirmPassword) {
                if (validationAudio && localStorage.getItem("audioEnabled") !== "false") {
                    validatePassword.volume = 0.5;
                    validatePassword.play();
                    setTimeout(function () {
                        alert("Passwords do not match.");
                        return false;
                    }, 500)
                }
                else {
                    alert("Passwords do not match.");
                    return false;
                }
            }
            else
            {
                var obj = {};
                obj.password = password;
                obj.confirmPassword = confirmPassword;
                obj.hdnResetUserID = $("#<%= hdnResetUserID.ClientID %>").val();

            var str = JSON.stringify(obj);
            $.ajax({
                url: 'ResetPassword.aspx/ResetPassword',
                data: str,
                type: "POST",
                headers: {                    
                    'slogToken': $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {                    
                    if (data.d == "Password reset successfully") {
                        var audio = document.getElementById("clickSuccess");
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            setTimeout(function () {
                                if (confirm("Password reset successfully. Login now with the new password.")) {
                                    window.location.href = 'Login.aspx';
                                }
                            },500)
                        } else {
                            if (confirm("Password reset successfully. Login now with the new password.")) {
                                window.location.href = 'Login.aspx';
                            }
                        }

                    }
                  
                    else {
                        var passUpdateFail = document.getElementById("clickFail");
                        if (passUpdateFail && localStorage.getItem("audioEnabled") !== "false") {
                            passUpdateFail.volume = 0.5;
                            passUpdateFail.play();
                            alert(data.d);
                        } else {
                            alert(data.d);
                        }
                        
                    }
                },

                error: function (data, status, jqXHR) {
                    var exceptionAudio = document.getElementById("clickException");
                    if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                        exceptionAudio.volume = 0.5;
                        exceptionAudio.play();
                        alert(jqXHR);
                    }
                    else {
                        alert(jqXHR);
                    }
                }
            });
            }
        });
    });
</script>
    
</body>
</html>
