<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ResetPassword.aspx.vb" Inherits="EmailAgentInterface_Panels.ResetPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <script src="scripts/jquery-2.1.4_min.js"></script> 
    <script src="scripts/bootstrap.min.js"></script>

    <link href="css/bootstrap_min.css" rel="stylesheet" />
    <link href="css/font-awesome/4.5.0/css/font-awesome_min.css" rel="stylesheet" />
    <link href="css/LoginPage.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width" />

    <title>OneView eAgent Reset Password</title>

    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
        
       function CancelExtraEnter() {
           if (event.keyCode == 13) return false;
       }
        function doEnterKey() {
            if ((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)) {
                document.form1.submit();
            }
        }        
    </script>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">
                <img runat="server" src="#" width="80" height="20" id="companyLogo" />
<%--                 <img width="80" height="20" src="#" alt="abc" id="Logo" runat="server"/>--%>
                <h4 style=" color: navy;font-weight: bold">Oneview eAgent Interface</h4>                
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblSignIn" Text="Reset Password"></asp:Label></h3>                
            </div>

            <form id="form1" runat="server">    
                <div class="txtBoxDiv">                    
                    <input type="password" id="txtPassword" class="form-control txtBox" placeholder="Enter Password"  onkeyup="validatePassword()" onkeydown="validatePassword()"/>     
                 <br />
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                </div>
                <div class="txtBoxDiv">                    
                    <input type="password" id="txtConfirmPassword" class="form-control txtBox" placeholder="Re-Enter Password" />
                    
                </div>
                <div class="txtBoxDiv">
                    <input type="button" id="btnReset" value="Reset Password" class="loginBtn btn btn-primary"/>                    
                </div>  
                <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
            </form>
        </div>
    </div>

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
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must be at least 8 characters.";
                     $("#txtPassword").focus();
                 }
                 else if ( comp== "Yes") {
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
                
             }
    $(function () {
        $("#btnReset").click(function () {
            var password = $("#txtPassword").val();
            var confirmPassword = $("#txtConfirmPassword").val();

            if (password == "") {
                alert("Password field in empty.");
                return false;
            }

            if (confirmPassword == "") {
                alert("ConfirmPassword field in empty.");
                return false;
            }

            if (password != confirmPassword) {
                alert("Passwords do not match.");
                return false;
            }
            else
            {
                var obj = {};
                obj.password = password;
                obj.confirmPassword = confirmPassword;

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
                    if (data.d == "1") {                        
                        if (confirm("Password reset successfully. Login now with the new password."))
                        {
                            window.location.href = 'Login.aspx';
                        }
                    }
                    
                    else if (data.d == "-1") {
                        alert("Exception Occurred");
                    }
                    else if (data.d == "ERROR: kindly set new password . This password already exist in history.") {
                        alert("ERROR: kindly set new password . This password already exist in history.");
                    }
                    else {
                        alert(data.d);
                    }
                },

                error: function (data, status, jqXHR) { alert(jqXHR); }
            });
            }
        });
    });
</script>
    
</body>
</html>
