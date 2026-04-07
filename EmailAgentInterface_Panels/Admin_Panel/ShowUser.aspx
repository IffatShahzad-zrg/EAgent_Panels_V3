    <%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowUser.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
    
<body>
    <script src="../scripts/ListboxMulti.js"></script>
   <link href="../css/ListboxStyleMultiSelect.css" rel="stylesheet" />
   
    <script>
        $(document).ready(function () {
            var _approvedValue = document.getElementById('<%= approvedValue.ClientID %>').value;
            var _loginUserRole = document.getElementById('<%= loginUserRole.ClientID %>').value;
            
            if (_approvedValue == "False") {
                if (_loginUserRole == "Maker") {
                    $("#ApproveDiv").show();
                    $("#ApproveDiv").children().prop('disabled', true);
                    $("#EditSaveDiv").hide();
                }

                else {
                    $("#ApproveDiv").show();
                    $("#EditSaveDiv").hide();
                }
            }

            else {
                if (_loginUserRole == "Checker") {
                    $("#ApproveDiv").hide();
                    $("#EditSaveDiv").show();
                    $("#EditSaveDiv").children().children().prop('disabled', true);
                }
                else {
                   
                    $("#ApproveDiv").hide();
                    $("#EditSaveDiv").show();
                }
            }
        });

        function approveUser() {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            var userId = $('#lblUserId').text();
            if (confirm('Do you want to approve this user?')) {
                var url = "ShowUser.aspx?uId=" + userId + "&approveCheck=true";
                $.post(url, function (data, status) {
                    if (status == "success") {
                        if (confirm('User approved successfully!!')) {
                            var audio = document.getElementById("clickSuccess");
                            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                                audio.volume = 0.5;
                                audio.play();
                                setTimeout(function () {
                                    window.location.href = 'Users.aspx';
                                }, 500)
                            } else {
                                window.location.href = 'Users.aspx';
                            }
                            
                        }
                    }
                });
            }

            else {
            }
        }

        function makeEditable() {
            var audio = document.getElementById("clickOk");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            document.getElementById("liLoginName").style.display = "none";
            document.getElementById("liGroup").style.display = "none";

            $("#txtUserName").val($("#lblUserName").text());
            $("#lblUserName").hide();
            $("#txtUserName").show();

            $("#txtPassword").val($("#lblPassword1").text());
            $("#lblPassword").hide();
            $("#txtPassword").show();

            $("#txtEmail").val($("#lblEmail").text());
            $("#lblEmail").hide();
            $("#txtEmail").show();

            $("#txtContact").val($("#lblContact").text());
            $("#lblContact").hide();
            $("#txtContact").show();

            $("#lblChannels").hide();
            $("#divDdlChannels").show();

            var selectedChannels = $("#lblChannels").text();
            $("#ddlChannels option").each(function () {
                var channelText = $(this).text();
                if (selectedChannels.includes(channelText)) {
                    $(this).prop("selected", true);
                }
            });

            $("#ddlSupervisor option:selected").text($("#lblSupervisor").text());
            $("#lblSupervisor").hide();
            $("#ddlSupervisor").show();

            $('[id*=chkStatus]').attr("onclick", "return true");

            $("#btnSave").show();
            $("#btnCancelSave").show();
            $("#btnEdit").hide();
        };


        function cancelSave() {
            var audio = document.getElementById("clickCancel");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
            }
            document.getElementById("liLoginName").style.display = "block";
            document.getElementById("liGroup").style.display = "block";

            $("#lblUserName").show();
            $("#txtUserName").hide();

            $("#lblPassword").show();
            $("#txtPassword").hide();
            
            $("#lblEmail").show();
            $("#txtEmail").hide();

            $("#lblContact").show();
            $("#txtContact").hide();

            $('[id*=chkStatus]').attr("onclick", "return false");

            $("#lblChannels").show();
            $("#divDdlChannels").hide();
            
            $("#lblSupervisor").show();
            $("#ddlSupervisor").hide();

            
            $("#btnSave").hide();
            $("#btnCancelSave").hide();
            $("#btnEdit").show();
            
        }

      
        function validatePassword() {
            var password = document.getElementById("txtPassword").value;
            var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
            var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;
            if (password.length < len) {
                document.getElementById("btnSave").style.display = "none";
                console.log(len);
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must be at least" + " " + len + " " + "characters.";
                document.getElementById('<%= lblWarning.ClientID %>').style.color = "red";
                $("#txtPassword").focus();
            }
            else if (comp == "Yes" || comp == "yes") {
                if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                    document.getElementById("btnSave").style.display = "none";

                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain both uppercase and lowercase characters";

                    $("#txtPassword").focus();
                }

                else if (/[~`#$%\^&*[\]\\';,{}|\\":<>]/g.test(password) == true) {
                    document.getElementById("btnSave").style.display = "none";

                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Character should in given list !,+,-,=,_,/,?.";

                    $("#txtPassword").focus();
                }
                else if (!password.match(/(.*[!,+,=,-,_,/,?])/)) {
                    document.getElementById("btnSave").style.display = "none";

                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one special character !,+,-,=,_,/,?.";

                    $("#txtPassword").focus();
                }


                else if (!password.match(/(?=.*\d)/)) {
                    document.getElementById("btnSave").style.display = "none";

                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one digit.";

                    $("#txtPassword").focus();

                }
                else {
                    document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                    $('txtPassword').blur();
                    if (document.getElementById("btnEdit").style.display == "none")
                        document.getElementById("btnSave").style.display = "block";
                }
            }
            else {
                document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                $('txtPassword').blur();
                if (document.getElementById("btnEdit").style.display == "none")
                    document.getElementById("btnSave").style.display = "block";
            }
        }

        $(function () {
            $('[id*=ddlChannels]').multiselect({
                includeSelectAllOption: true
            });

        });

    </script>
        <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <form id="form2" runat="server">
        <asp:Label ID="lblUserId" runat="server" Text="Label" style="min-width:90%;display:none;"></asp:Label>
         <asp:Label ID="lblPassword1" runat="server" Text="Label" style="min-width:90%;display:none;"></asp:Label>
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group" >
             <li class="list-group-item" id="liRole">
                <label style="display:inline;">User Role: </label>                
                    <asp:Label ID="lblRoleTitle" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label> 
            </li>
            <li class="list-group-item">
                <label style="display:inline;">UserName:<span class="text-danger"><b>*</b></span> </label> 
                    <asp:Label ID="lblUserName" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>
                    <asp:TextBox ID="txtUserName" runat="server" style="display:none;min-width:90%;"></asp:TextBox>  
                    <asp:RegularExpressionValidator ID="REVUserName" runat="server" ControlToValidate="txtUserName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                
            </li>
           
            <li class="list-group-item" id="liLoginName">
                <label style="display:inline;">Login Name: </label>
                    <asp:Label ID="lblLoginName" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>
            </li>

            <li class="list-group-item">
                <label style="display:inline;">Password: <span class="text-danger"><b>*</b></span></label>
                
                    <asp:Label ID="lblPassword" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>
                                                                                                                                                  
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Password" style="min-width:90%;display:none;" TextMode="Password"  onkeyup="validatePassword()" onkeydown="validatePassword()"></asp:TextBox>                    
                
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                     
            </li>

            <li class="list-group-item">
                <label style="display:inline;">User Email:<span class="text-danger"><b>*</b></span></label>                
                    <asp:Label ID="lblEmail" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>
                    <asp:TextBox ID="txtEmail" TextMode="Email" runat="server" placeholder="Enter User Email" style="display:none;min-width:90%;"></asp:TextBox>
                   
                    <asp:RegularExpressionValidator ID="REVEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                
            </li>
            
            <li class="list-group-item">
                <label style="display:inline;">Contact No:</label>                
                    <asp:Label ID="lblContact" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>
                    <asp:TextBox ID="txtContact" runat="server" placeholder="Enter User Contact" style="min-width:90%;display:none;"></asp:TextBox>
                    
                    <asp:RegularExpressionValidator ID="REVContact" runat="server" ControlToValidate="txtContact" ErrorMessage="Please Enter Only Numbers" ValidationExpression="^\d+$"></asp:RegularExpressionValidator>
              </li>  
           

            <li class="list-group-item" id="liGroup">
                <label style="display:inline;">Group: </label>                
                    <asp:Label ID="lblGroup" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>  
               
            </li>

            

            <li class="list-group-item" id="liSuper" runat="server">
                <label style="display:inline;"> Supervisor: </label>
                
                    <asp:Label ID="lblSupervisor" runat="server" Text="Label" style="display:inline;min-width: 90%;"></asp:Label>
                    <asp:DropDownList ID="ddlSupervisor" AutoPostBack="false" runat="server" style="min-width:90%;display:none;"></asp:DropDownList>
                
            </li>
            <li class="list-group-item" id="liChannel" runat="server">
                <label style="display:inline;">Channels: <span class="text-danger"><b>*</b></span></label>
                
                    <asp:Label ID="lblChannels" runat="server" style="display:inline;min-width: 90%;"></asp:Label>                   
               
                <div id="divDdlChannels" style="display:none;">
                    <asp:ListBox ID="ddlChannels" runat="server" SelectionMode="Multiple" DataTextField="Channel" style="display:inline;min-width: 90%;" DataValueField="ChannelId"></asp:ListBox>                  
                </div>
            </li>
         
            <li class="list-group-item">
                <label style="display:inline;">Status:</label>                
                    <asp:CheckBox ID="chkStatus" runat="server"  onClick="return false"/>                 
                
            </li>
           </ul>
        
                <div class="col-lg-12 col-md-12" id="ApproveDiv">
                    <button id="btnApprove" runat="server" class="btn btn-default col-lg-12 button button4" onclick="approveUser(); return false;" style="display:block;">Approve User </button>
                </div>
                <div class="col-lg-12 col-md-12" id="EditSaveDiv">
                   
                         <button id="btnEdit" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;">Edit User </button>
                    
                        <button id="btnSave" class="btn col-lg-6" style="display:none;" onclick="save(); return false;">Save Changes</button>
                        <button id="btnCancelSave" class="btn col-lg-6 " style="display:none;" onclick="cancelSave(); return false;">Cancel</button>
                   
                </div>
                
            
        
    </div>
        <input type="hidden" id="approvedValue" runat="server"/>
        <input type="hidden" id="loginUserRole" runat="server"/>
         <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
    </form>


    <script>
        function save() {
            event.preventDefault();

            
            
            var addFormData = {};
            addFormData.userId = $.trim($("[id*=lblUserId]").text());
            addFormData.userName = $.trim($("#txtUserName").val());
            addFormData.password = $.trim($("[id*=txtPassword]").val());
            addFormData.userEmail = $.trim($("[id*=txtEmail]").val());
            addFormData.userContact = $.trim($("[id*=txtContact]").val()); 
            addFormData.checkStatus = document.getElementById('chkStatus').checked;
            if (document.getElementById('<%= lblRoleTitle.ClientID %>').innerText == 'Agent')
            {
                var ChannelsName = "";
                var options = document.getElementById("ddlChannels").options;
                for (var i = 0; i < options.length; i++) {
                    if (options[i].selected == true) {
                        ChannelsName = ChannelsName + "," + options[i].value;
                    }
                }

                addFormData.Channel = ChannelsName;
                addFormData.superId = $.trim($("[id*=ddlSupervisor] option:selected").val());
                
            }
            else {
                addFormData.Channel = "Supervisor";
                addFormData.superId = "Supervisor";                
            }
            $.ajax({
                type: "POST",
                url: "ShowUser.aspx/ShowUser",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                
                dataType: "json",
                success: function (msg) {
                    var audio = document.getElementById("clickSuccess");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        setTimeout(function () {
                            alert(msg.d);

                            location.href = "Users.aspx";
                        },500)
                        
                    } else {
                        alert(msg.d);

                        location.href = "Users.aspx";
                    }
                    

                },
                error: function (data, status, jqXHR) {
                    var audio = document.getElementById("clickException");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        var err = JSON.parse(data.responseText); alert(err.Message);
                    } else {
                        var err = JSON.parse(data.responseText); alert(err.Message);
                    }
                }
            });
            return false;

        };
</script>

</body>
</html>