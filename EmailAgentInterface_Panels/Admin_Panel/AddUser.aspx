<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddUser.aspx.vb" Inherits="EmailAgentInterface_Panels.AddUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <script src="../scripts/ListboxMulti.js"></script>
   <link href="../css/ListboxStyleMultiSelect.css" rel="stylesheet" />
    <input type="hidden" runat="server" id="strlogtkn" />
     <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <form id="form1" runat="server">   
        <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />   
        <ul class="list-group">
           <li class="list-group-item">
                <label style="display:inline;">User Name<span class="text-danger"><b>*</b></span></label>                
                    <asp:TextBox ID="txtUserName" runat="server" placeholder="Enter User Name" style="display:inline;min-width: 90%;"></asp:TextBox>                    
                    <asp:RegularExpressionValidator ID="REVUserName" runat="server" ControlToValidate="txtUserName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />                
            </li>
           
            <li class="list-group-item">
                <label style="display:inline;">LoginName<span class="text-danger"><b>*</b></span></label> 
                    <asp:TextBox ID="txtLoginName" runat="server" placeholder="Enter Login Name" style="display:inline;min-width: 90%;" onkeyup="isUserExists()"></asp:TextBox>                    
                    <asp:label runat="server" ID="Label1" Text="" ForeColor="Red"></asp:label>
                    <asp:RegularExpressionValidator ID="REVLoginName" runat="server" ControlToValidate="txtLoginName" ValidationExpression="[\w@.\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />                
            </li>

            <li class="list-group-item">
                <label style="display:inline;">Password <span class="text-danger"><b>*</b></span>&nbsp;&nbsp;</label>                
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Password" Style="display:inline;min-width: 90%;" TextMode="Password" onkeyup="validatePassword()" onkeydown="validatePassword()"></asp:TextBox>
                    <asp:Label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:Label>              
            </li>

           
             <li class="list-group-item">
                <label>User Group<span class="text-danger"><b>*</b></span></label>                                  
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server" style="display:inline;min-width: 90%;"></asp:DropDownList>
            </li>
            <li class="list-group-item" id="liRole" style="display:none;">
                <label>User Role <span class="text-danger"><b>*</b></span></label>                                   
                    <asp:DropDownList ID="ddlRoleTitle" AutoPostBack="false" runat="server" style="display:inline;min-width: 90%;"></asp:DropDownList>
            </li>

             <li class="list-group-item" id="liSuper" style="display:none;">
                <label>Supervisor</label>  
                    <asp:DropDownList ID="ddlSupervisor" AutoPostBack="false" runat="server" style="display:inline;min-width: 90%;"></asp:DropDownList>
            </li>

           

            <li class="list-group-item" id="liChannels" style="display:none;min-width:100%;">
                <label style="display:inline;"> Channels </label>                
                    <asp:ListBox ID="ddlChannels" runat="server" SelectionMode="Multiple" DataTextField="Channel" DataValueField="ChannelId" style="display:inline;"></asp:ListBox>
            </li>
             <li class="list-group-item">
                <label style="display:inline;">User Email <span class="text-danger"><b>*</b></span></label>                
                    <asp:TextBox ID="txtEmail" TextMode="Email" runat="server" placeholder="Enter User Email" style="display:inline;min-width: 90%;"></asp:TextBox>                    
                    <asp:RegularExpressionValidator ID="REVEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </li>
            
            <li class="list-group-item">
                <label style="display:inline;">Contact No. </label>                
                    <asp:TextBox ID="txtContact" runat="server" placeholder="Enter User Contact" style="display:inline;min-width: 90%;"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="REVContact" runat="server" ControlToValidate="txtContact" ErrorMessage="Please Enter Only Numbers" ValidationExpression="^\d+$"></asp:RegularExpressionValidator>
            </li>
          
            <li>
                
                <button id="addButton" type="submit" style="color:black;" class="btn btn-block btn-lg"><i class="fa fa-pencil" ></i> Add User</button>
            </li>
        </ul>
        
    </form>


    <script>
         $('#<%=ddlGroup.ClientID %>').change(function () {
             document.getElementById("liRole").style.display = "block";
        });
        $('#<%=ddlRoleTitle.ClientID %>').change(function () {
            var roleTitle = $("[id*=ddlRoleTitle] option:selected").text();
            
            if (roleTitle == 'Agent') {
                var GroupId = $('#<%=ddlGroup.ClientID%>').val()
                $.ajax({
                    type: "POST",
                    url: "AddUser.aspx/GetSupervisors",
                    data: "{'GroupId':'" + GroupId + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        var j = jQuery.parseJSON(msg.d);
                        var options;
                        for (var i = 0; i < j.length; i++) {
                            options += '<option value="' + j[i].optionValue + '">' + j[i].optionDisplay + '</option>'
                        }
                        $('#<%=ddlSupervisor.ClientID %>').html(options);
                        document.getElementById("liSuper").style.display = "block";
                        document.getElementById("liChannels").style.display = "block";
                    },
                    error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                });
            }
            else
            {
                document.getElementById("liSuper").style.display = "none";
                document.getElementById("liChannels").style.display = "none";
            }
        });
      
        function validatePassword() {
           
             var password = document.getElementById("txtPassword").value;
                 var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
                 var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;

            if (password.length < len) {
                     document.getElementById("addButton").style.display = "none";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must be at least 8 characters.";
                     $("#txtPassword").focus();
                 }
                 else if ( comp== "Yes") {
                     if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                         document.getElementById("addButton").style.display = "none";
                        document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain both uppercase and lowercase characters";
                         $("#txtPassword").focus();
                     }
                         
                        else if (/[~`#$%\^&*[\]\\';,{}|\\":<>]/g.test(password) == true) {
                            document.getElementById("addButton").style.display = "none";
                        
                            document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Character should in given list !,+,-,=,_,/,?.";
                      
                            $("#txtPassword").focus();
                        }
                        else if (!password.match(/(.*[!,+,=,-,_,/,?])/)) {
                            document.getElementById("addButton").style.display = "none";
                         
                            document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one special character !,+,-,=,_,/,?.";
                      
                            $("#txtPassword").focus();
                        }
                       
                     else if (!password.match(/(?=.*\d)/)) {
                         document.getElementById("addButton").style.display = "none";
                        
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one digit.";
                      
                         $("#txtPassword").focus();

                     }
                     else {
                         document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                         $('txtPassword').blur();
                         document.getElementById("addButton").style.display = "block";
                    }
                 }
                
             }

        $("#addButton").click(function (event) {
            event.preventDefault();
            
            if ($("#txtLoginName").val() != "" && $("#txtUserName").val() != "" && $("#txtPassword").val() != "" && $("#ddlRoleTitle option:selected").text() != "--- Please Select Role ---" && $("#ddlType option:selected").text() != "--- Please Select Type ---" && $("#ddlGroup option:selected").text() != "--- Please Select Group ---") {
                var ChannelsName = "";
                var options = document.getElementById("ddlChannels").options;
                for (var i = 0; i < options.length; i++) {
                    if (options[i].selected == true) {
                        ChannelsName = ChannelsName + "," + options[i].value;
                    }
                }
                var addFormData = {};
                addFormData.userName = $.trim($("#txtUserName").val());
                addFormData.loginName = $.trim($("[id*=txtLoginName]").val());
                addFormData.password = $.trim($("[id*=txtPassword]").val());
                addFormData.userEmail = $.trim($("[id*=txtEmail]").val());
                addFormData.userContact = $.trim($("[id*=txtContact]").val());
                addFormData.groupId = $.trim($("[id*=ddlGroup] option:selected").val());
                addFormData.roleId = $.trim($("[id*=ddlRoleTitle] option:selected").val());
                addFormData.superId = $.trim($("[id*=ddlSupervisor] option:selected").val());
                addFormData.Channel = ChannelsName;

                $.ajax({
                    type: "POST",
                    url: "AddUser.aspx/Adduser",
                    data: JSON.stringify(addFormData),
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (msg) {
                        var audio = document.getElementById("clickSuccess");
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            setTimeout(function () {
                                alert(msg.d);
                                location.href = "Users.aspx";
                            }, 500)
                        }
                        else {
                            alert(msg.d);
                            location.href = "Users.aspx";
                        }
                       
                    },
                    
                    error: function (data, status, jqXHR) {
                        var audio = document.getElementById("clickException");
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            setTimeout(function () {
                                var err = JSON.parse(data.responseText);
                                alert(err.Message);
                            },500)
                        }
                        else {
                            var err = JSON.parse(data.responseText);
                            alert(err.Message);
                        }
                    }
                });
                return false;
            }
            else {
                var audio = document.getElementById("clickFail");
                if (audio && localStorage.getItem("audioEnabled") !== "false") {
                    audio.volume = 0.5;
                    audio.play();
                    alert("Please enter all required fields (*) to add user.");
                } else {
                    alert("Please enter all required fields (*) to add user.");
                }
            }
        });

        function isUserExists() {
            var addFormData = {};

            addFormData.loginName = $.trim($("[id*=txtLoginName]").val());

            $.ajax({
                type: "POST",
                url: "AddUser.aspx/IsUserAlreadyRegistered",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "1") {
                        var audio = document.getElementById("clickFail");
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            setTimeout(function () {
                                document.getElementById('<%= label1.ClientID %>').innerHTML = "Login name already registered!!";
                                document.getElementById("addButton").style.display = "none";
                                $("#txtLoginName").focus();
                            }, 500)
                        }
                        else {
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "Login name already registered!!";
                            document.getElementById("addButton").style.display = "none";
                            $("#txtLoginName").focus();
                        }
                        
                    }
                    else if (msg.d == "0") {
                        document.getElementById('<%= label1.ClientID %>').innerHTML = "";
                        document.getElementById("addButton").style.display = "block";
                    }
                     
                    else {
                        var audio = document.getElementById("clickFail");
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                        } else {
                            alert(msg.d);
                        }

                    }
                },
                error: function (data, status, jqXHR) {
                    var audio = document.getElementById("clickFail");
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
        $(function () {
            $('[id*=ddlChannels]').multiselect({
                includeSelectAllOption: true
            });

        });
</script>
</body>
</html>
