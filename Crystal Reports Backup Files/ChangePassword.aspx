<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ChangePassword.aspx.vb" Inherits="EmailAgentInterface_Panels.ChangePassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script>
        //function newPassRequiredtoChange()
        //{
        //    alert('New Password Required!!');
        //}
        //     function passwordChanged() {
        //         if (confirm("Your password changed sucessfully.")) {
                    
        //             window.location.href = "Login.aspx";
        //         }
        //     }
             function validatePassword() {
                 var password = document.getElementById("txtNewPassword").value;
                 var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
                 var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;
                // alert(len +""+ password+""+ comp);
                 if (password == '') {
                     document.getElementById("btnChangePassword").style.display = "none";
                     //alert("Please add password");
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Please add password";
                     $("#txtNewPassword").focus();
                 }
                 else if (password.length < len) {
                     document.getElementById("btnChangePassword").style.display = "none";
                    // alert("Password must be at least 8 characters.");
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must be at least 8 characters.";
                     $("#txtNewPassword").focus();
                 }
                 else if ( comp== "Yes") {
                     if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                         document.getElementById("btnChangePassword").style.display = "none";
                        // alert("Password must contain both uppercase and lowercase characters.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain both uppercase and lowercase characters";
                         //alert(password);
                         $("#txtNewPassword").focus();
                     }
                         <%--  else if (!password.match(/(.*[!,%,&,+,-,@,#,$,^,*,?,_,~])/)) {
                         document.getElementById("btnChangePassword").style.display = "none";
                         //  alert("Password must contain at least one special character.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one special character.";
                       //  alert(password);
                         $("#txtPassword").focus();
                     }--%>
                          //else if (/[~`#$%\^&*[\]\\';,/{}|\\":<>/?]/g.test(password) == true) {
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
                         // alert("Password must contain at least one digit.");
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one digit.";
                        // alert(password);
                         $("#txtNewPassword").focus();

                     }
                     else {
                         document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                         $('txtNewPassword').blur();
                         document.getElementById("btnChangePassword").style.display = "block";
                    }
                 }
                
             }

        function btnChangePassClick()
        {
             var obj = {};
            obj.password = document.getElementById('<%= txtNewPassword.ClientID %>').value;
            obj.oldPassword = document.getElementById('<%= lblPassword.ClientID %>').innerHTML;
            

            var str = JSON.stringify(obj);
            $.ajax({
                url: 'ChangePassword.aspx/btnChangePasswordClick',
                data: str,
                type: "POST",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    'slogToken': $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",                
                success: function (data) {
                   
                   if (data.d == "1") {
                       
                        if (confirm('Password changed successfully'))
                        location.reload();
                        window.location.href = 'Login.aspx?Logout=Yes';
                    }
                   
                    else if (data.d == "-1") {
                        alert("Exception Occurred");
                    }
                    else if (data.d=="ERROR: kindly set new password . This password already exist in history.")
                    {
                        alert("ERROR: kindly set new password . This password already exist in history.");
                    }
                    else {
                        alert(data.d);
                        
                            window.location.href = 'Login.aspx?Logout=Yes';
                                                
                    }
                    //else {
                    //    MessageBox("Error occured while proccessing your request", "True");
                    //}
                },

                error: function (data, status, jqXHR) { alert(jqXHR); btnChangePassClick(); }
            });
        }

             


             
    </script>
</head>
<body>

    <form id="form1" runat="server">
        <input type="hidden" runat="server" id="strlogtkn" />
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">
            <li class="list-group-item">
                <label class="list-group-item-heading">User Name</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblUserName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>
           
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
                    <asp:TextBox ID="txtNewPassword" runat="server" placeholder="Enter New Password" style="min-width:75%;" onkeyup="validatePassword()" onkeydown="validatePassword()"> </asp:TextBox>                    
                <br />
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Email</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEmail" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading">Contact</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblContact" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading">Role Title</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblRoleTitle" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Group</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblGroup" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                </div>
            </li>
            <li>
                <a id="btnChangePassword" onclick="btnChangePassClick();" class="btn" style="color:black; border-radius:5px; display:none;"">Change Password</a>
                <%--<asp:Button ID="btnChangePassword" class="btn btn-grey"  style="border-radius:5px;display:none; background-color:#646769;" runat="server" Text="Change Password" OnClick="btnChangePassword_Click"/>--%>                

                <%--<asp:Button ID="btnOK" class="btn btn-grey"  style="border-radius:5px; background-color:#646769;float:right;" runat="server" Text="OK" OnClick="btnOK_Click"/>--%>                
            </li>
           
        </ul>
    </div>
        <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
    </form>
</body>
</html>
