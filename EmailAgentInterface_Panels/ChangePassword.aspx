<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ChangePassword.aspx.vb" Inherits="EmailAgentInterface_Panels.ChangePassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script>
        
        function validatePassword() {
            var password = document.getElementById("txtNewPassword").value;
            var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
            var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;

            if (password == '') {
                document.getElementById("btnChangePassword").style.display = "none";
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Please add password";
                $("#txtNewPassword").focus();
            }
            else if (password.length < len) {
                document.getElementById("btnChangePassword").style.display = "none";
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must be at least" + " " + len + " " + "characters.";
                $("#txtNewPassword").focus();
            }
            else if (comp == "Yes" || comp == "yes") {
                if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                    document.getElementById("btnChangePassword").style.display = "none";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain both uppercase and lowercase characters";
                    $("#txtNewPassword").focus();
                }

                else if (/[~`#$%\^&*[\]\\';,{}|\\":<>]/g.test(password) == true) {
                    document.getElementById("btnChangePassword").style.display = "none";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Character should in given list !,+,-,=,_,/,?.";
                    $("#txtNewPassword").focus();
                }
                else if (!password.match(/(.*[!,+,=,-,_,/,?])/)) {
                    document.getElementById("btnChangePassword").style.display = "none";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one special character !,+,-,=,_,/,?.";
                    $("#txtNewPassword").focus();
                }

                else if (!password.match(/(?=.*\d)/)) {
                    document.getElementById("btnChangePassword").style.display = "none";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one digit.";
                    $("#txtNewPassword").focus();

                }
                else {
                    document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                    $('txtNewPassword').blur();
                    document.getElementById("btnChangePassword").style.display = "block";
                }
            }
            else {
                document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                $('txtNewPassword').blur();
                document.getElementById("btnChangePassword").style.display = "block";
            }

        };

        function btnChangePassClick()
        {
            var roleTitle = document.getElementById('<%= hdnRoleTitle.ClientID %>').value;
            var url = 'ChangePassword.aspx/btnChangePasswordClick';
            var logoutURL = 'Logout.aspx';
            
             var obj = {};
            obj.password = document.getElementById('<%= txtNewPassword.ClientID %>').value;
            obj.oldPassword = document.getElementById('<%= lblPassword.ClientID %>').innerHTML;
            obj.passwordExpirationDays = document.getElementById('<%= hfPassExpiration.ClientID %>').value;
            obj.previousPasswordCount = document.getElementById('<%= hfPrevPassCount.ClientID %>').value;

            $.ajax({
                url: url,
                data: JSON.stringify(obj),
                type: "POST",
                headers: {
                    'slogToken': $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",                
                success: function (data) {
                   
                    if (data.d == "1") {
                        var audio = document.getElementById("clickSuccess");
                        
                        if (confirm('Password changed successfully')) {
                            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                                audio.volume = 0.5;
                                audio.play();
                                setTimeout(function () {
                                    window.location.href = logoutURL;
                                }, 500)
                            }
                        } else {
                            window.location.href = logoutURL;
                        }
                            
                    }
                   
                    
                    else if (data.d=="ERROR: kindly set new password . This password already exist in history.")
                    {
                        var successFail = document.getElementById(clickFail);
                        if (successFail && localStorage.getItem("audioEnabled") !== "false") {
                            successFail.volume = 0.5;
                            successFail.play();
                            alert("ERROR: kindly set new password . This password already exist in history.");
                        } else {
                            alert("ERROR: kindly set new password . This password already exist in history.");
                        }
                    }
                    else {
                        var exception = document.getElementById("clickException");
                        if (exception && localStorage.getItem("audioEnabled") !== "false") {
                            exception.volume = 0.5;
                            exception.play();
                            setTimeout(function () {
                                alert(data.d);
                                location.reload();
                            }, 500)

                        } else {
                            alert(data.d);
                            location.reload();
                        }
                        

                    }
                    
                },

                error: function (data, status, jqXHR) {  var err = JSON.parse(data.responseText); console.log(err.Message); }//location.reload();
            });
        }

             


             
    </script>
</head>
<body>
    <style>
        label{
            position:relative;
        }
    </style>
    <form id="form1" runat="server">
        <input type="hidden" runat="server" id="strlogtkn" />
    <div class="card" style="background-color:#f0f0f0">
             <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
        <ul class="list-group">
           
           
            <li class="list-group-item">
                <label class="list-group-item-heading">Login Name</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblLoginName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Password</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPassword" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">New Password</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtNewPassword" runat="server" AutoCompleteType="Disabled" autocomplete="off" placeholder="Enter New Password" style="min-width:75%;" onkeyup="validatePassword()" onkeydown="validatePassword()"> </asp:TextBox>                    
                <br />
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                </div>
            </li>

           
            <li>
                <a id="btnChangePassword" onclick="btnChangePassClick();" class="btn" style="color:black; border-radius:5px; display:none;"">Change Password</a>
            </li>
           
        </ul>
    </div>
        <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
        <asp:HiddenField ID="hfPassExpiration" runat="server" />
        <asp:HiddenField ID="hfPrevPassCount" runat="server" />
        <asp:HiddenField ID="hdnRoleTitle" runat="server" />
    </form>
</body>
</html>
