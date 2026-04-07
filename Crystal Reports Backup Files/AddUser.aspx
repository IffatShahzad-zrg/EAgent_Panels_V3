<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddUser.aspx.vb" Inherits="EmailAgentInterface_Panels.AddUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <form id="form1" runat="server">      
        <ul class="list-group">
           <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> User Name</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtUserName" runat="server" placeholder="Enter User Name" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVUserName" runat="server" ControlToValidate="txtUserName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Login Name</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtLoginName" runat="server" placeholder="Enter Login Name" style="min-width:75%;" onkeyup="isUserExists()"></asp:TextBox>
                    <br />
                    <asp:label runat="server" ID="Label1" Text="" ForeColor="Red"></asp:label>
                    <asp:RegularExpressionValidator ID="REVLoginName" runat="server" ControlToValidate="txtLoginName" ValidationExpression="[\w@.\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Password</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Password" style="min-width:75%;" TextMode="Password"  onkeyup="validatePassword()" onkeydown="validatePassword()"></asp:TextBox>                    
                  <br />
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                     </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Email</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtEmail" TextMode="Email" runat="server" placeholder="Enter User Email" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading">Contact</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtContact" runat="server" placeholder="Enter User Contact" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVContact" runat="server" ControlToValidate="txtContact" ErrorMessage="Please Enter Only Numbers" ValidationExpression="^\d+$"></asp:RegularExpressionValidator>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Role Title</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtRoleTitle" runat="server" placeholder="User Role" style="min-width:75%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlRoleTitle" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading">Supervisor</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtSupervisor" runat="server" placeholder="Select Supervisor" style="min-width:75%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlSupervisor" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtGroup" runat="server" placeholder="Select Group" style="min-width:75%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Type</label>
                <div class="list-group-item-text">
                    
                    <asp:DropDownList ID="ddlType" AutoPostBack="false" runat="server">
                        <asp:ListItem Text="--- Please Select Type ---" Value="0" />
                        <asp:ListItem Text="IN" Value="IN" />
                        <asp:ListItem Text="OUT" Value="OUT" />
                        <asp:ListItem Text="BOTH" Value="BOTH" />
                    </asp:DropDownList>
                </div>
            </li>

            <li>
                <hr />
                <button id="addButton" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add User</button>
            </li>
        </ul>
        <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
    </form>
<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>

         //--sidra
         function validatePassword() {
             var password = document.getElementById("txtPassword").value;
                 var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
                 var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;
                // alert(len +""+ password+""+ comp);
                 if (password == '') {
                     document.getElementById("addButton").style.display = "none";
                     //alert("Please add password");
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Please add password";
                     $("#txtPassword").focus();
                 }
                 else if (password.length < len) {
                     document.getElementById("addButton").style.display = "none";
                    // alert("Password must be at least 8 characters.");
                     document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must be at least 8 characters.";
                     $("#txtPassword").focus();
                 }
                 else if ( comp== "Yes") {
                     if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                         document.getElementById("addButton").style.display = "none";
                        // alert("Password must contain both uppercase and lowercase characters.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain both uppercase and lowercase characters";
                         //alert(password);
                         $("#txtPassword").focus();
                     }
                         <%--  else if (!password.match(/(.*[!,%,&,+,-,@,#,$,^,*,?,_,~])/)) {
                         document.getElementById("addButton").style.display = "none";
                         //  alert("Password must contain at least one special character.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one special character.";
                       //  alert(password);
                         $("#txtPassword").focus();
                     }--%>
                          //else if (/[~`#$%\^&*[\]\\';,/{}|\\":<>/?]/g.test(password) == true) {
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
                         // alert("Password must contain at least one digit.");
                         document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one digit.";
                        // alert(password);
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
            //alert($("#ddlRoleTitle option:selected").text());
            if ($("#txtLoginName").val() != "" && $("#txtUserName").val() != "" && $("#txtPassword").val() != "" && $("#ddlRoleTitle option:selected").text() != "--- Please Select Role ---" && $("#ddlType option:selected").text() != "--- Please Select Type ---" && $("#ddlGroup option:selected").text() != "--- Please Select Group ---") {

                var addFormData = {};
                addFormData.userName = $.trim($("[id*=txtUserName]").val());
                addFormData.loginName = $.trim($("[id*=txtLoginName]").val());
                addFormData.password = $.trim($("[id*=txtPassword]").val());
                addFormData.userEmail = $.trim($("[id*=txtEmail]").val());
                addFormData.userContact = $.trim($("[id*=txtContact]").val());
                addFormData.groupId = $.trim($("[id*=ddlGroup] option:selected").val());
                addFormData.roleId = $.trim($("[id*=ddlRoleTitle] option:selected").val());
                addFormData.superId = $.trim($("[id*=ddlSupervisor] option:selected").val());
                addFormData.Type = $.trim($("[id*=ddlType] option:selected").val());
                //var addFormData = {
                //    //'workcode': $("#txtWorkcode").val(),
                //    "description": $("#txtDesc").val()

                //};
                $.ajax({
                    type: "POST",
                    url: "AddUser.aspx/Adduser",
                    data: JSON.stringify(addFormData),
                    contentType: "application/json; charset=utf-8",
                    headers: {
                        //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                        "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                    },
                    dataType: "json",
                    success: function (msg) {

                        var result = $.trim(msg.d);

                        if (result == "user added successfully") {

                            //if (msg.d == "Workcode added successfully") {
                            //setTimeout(
                            //    function () {
                            //        location.reload();
                            //    }, 0001);

                            location.href = "Users.aspx";
                        }

                        else if (msg.d == "0") {
                            alert("Error Occurred");
                        }
                        else {
                            alert(msg.d);

                            window.location.href = '../Login.aspx?Logout=Yes';

                        }
                    },
                    //error: function (msge) {
                    //    alert("Error Occurred");
                    //    var model = JSON.parse(msge);
                    //    alert(model.data.responseText);
                    error: function (xhr, status, error) {

                        //var err = eval("(" + xhr.responseText + ")");
                        console.log(xhr.data);
                        console.log(xhr.responseText);
                    }
                });
                return false;
            }
            else {
                alert("Please enter all required fields (*) to add user.");
                $("#errorMsg").text("Please enter all required fields (*) to add user.");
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
                        document.getElementById('<%= label1.ClientID %>').innerHTML = "Login name already registered!!";
                        document.getElementById("addButton").style.display = "none";                        
                        $("#txtLoginName").focus();
                        
                    }
                    else if (msg.d == "0") {
                        document.getElementById('<%= label1.ClientID %>').innerHTML = "";
                        document.getElementById("addButton").style.display = "block";                        
                        //$("#txtLoginName").focus();
                    }
                    else if (msg.d == "-1") {
                        alert("Error Occurred");
                    }
                    else {
                        alert(msg.d);

                        window.location.href = '../Login.aspx?Logout=Yes';

                    }
                },
                error: function (xhr, status, error) {
                    console.log(xhr.data);
                    console.log(xhr.responseText);
                }
            });
            return false;

        };
</script>
</body>
</html>
