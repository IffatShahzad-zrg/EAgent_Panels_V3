<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowUser.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
    
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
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
            var userId = $('#lblUserId').text();
            if (confirm('Do you want to approve this user?')) {
                var url = "ShowUser.aspx?uId=" + userId + "&approveCheck=true";
                $.post(url, function (data, status) {
                    if (status == "success") {
                        if (confirm('User approved successfully!!')) {
                            window.location.href='Users.aspx';
                        }
                    }
                });
            }

            else {
            }
        }

        function makeEditable() {           
            
            $("#txtUserName").val($("#lblUserName").text());
            $("#lblUserName").hide();
            $("#txtUserName").show();            
            
            $("#txtPassword").val($("#lblPassword").text());
            $("#lblPassword").hide();
            $("#txtPassword").show();
            
            $("#txtEmail").val($("#lblEmail").text());
            $("#lblEmail").hide();
            $("#txtEmail").show();

            $("#txtContact").val($("#lblContact").text());
            $("#lblContact").hide();
            $("#txtContact").show();

            $("#ddlRoleTitle option:selected").text($("#lblRoleTitle").text());
            $("#lblRoleTitle").hide();
            $("#ddlRoleTitle").show();

            $("#ddlGroup option:selected").text($("#lblGroup").text());
            $("#lblGroup").hide();
            $("#ddlGroup").show();

            $("#ddlSupervisor option:selected").text($("#lblSupervisor").text());
            $("#lblSupervisor").hide();
            $("#ddlSupervisor").show();

            $("#ddlType option:selected").text($("#lblType").text());
            $("#lblType").hide();
            $("#ddlType").show();

            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditTrue").hide();
            //$("#btnEditWCFalse").hide();
        };

        function cancelSave() {
            $("#lblUserName").show();
            $("#txtUserName").hide();

            $("#lblPassword").show();
            $("#txtPassword").hide();
            
            $("#lblEmail").show();
            $("#txtEmail").hide();

            $("#lblContact").show();
            $("#txtContact").hide();

            $("#lblRoleTitle").show();
            $("#ddlRoleTitle").hide();

            $("#lblGroup").show();
            $("#ddlGroup").hide();
            
            $("#lblSupervisor").show();
            $("#ddlSupervisor").hide();

            $("#lblType").show();
            $("#ddlType").hide();
            
            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditTrue").show();
            //$("#btnEditWCFalse").show();
        }

        //function saveEdit() {
        //    var userId = $('#lblUserId').text();
        //    var userName = $('#txtUserName').val();
        //    var password = $('#txtPassword').val();
            
        //    var email = $('#txtEmail').val();
        //    var contact = $('#txtContact').val();
        //    var groupId = $('#ddlGroup option:selected').val();
        //    var roleId = $('#ddlRoleTitle option:selected').val();
        //    var superId = $('#ddlSupervisor option:selected').val();
        //    var type = $('#ddlType option:selected').val();
           
        //    var url = "ShowUser.aspx?uIdUpdate=" + userId + "&updateUser=Yes" + "&userName=" + userName + "&Password=" + password + "&email=" + email + "&contact=" + contact + "&roleId=" + roleId + "&groupId=" + groupId + "&superId=" + superId + "&type=" + type;
            
        //        $.post(url,function (data,status) {
                
        //            if(status == "success")
        //            {
        //                if(confirm("User updated successfully"))
        //                {
        //                    //$("#btnSaveEdit").hide();
        //                    //$("#btnCancelSave").hide();
        //                    //$("#btnEditTrue").show();

        //                    //$("#txtUserName").hide();
        //                    //$("#lblUserName").text($("#txtUserName").val());
        //                    //$("#lblUserName").show();

        //                    //$("#txtPassword").hide();
        //                    //$("#lblPasswod").text(password);
        //                    //$("#lblPassword").show();

        //                    //$("#txtEmail").hide();
        //                    //$("#lblEmail").text($("#txtEmail").val());
        //                    //$("#lblEmail").show();
                            
        //                    //$("#txtContact").hide();
        //                    //$("#lblContact").text($("#txtContact").val());
        //                    //$("#lblContact").show();

        //                    //$("#ddlGroup").hide();
        //                    //$("#lblGroup").text($("#ddlGroup option:selected").text());
        //                    //$("#lblGroup").show();

        //                    //$("#ddlRoleTitle").hide();
        //                    //$("#lblRoleTitle").text($("#ddlRoleTitle option:selected").text());
        //                    //$("#lblRoleTitle").show();

        //                    //$("#ddlSupervisor").hide();
        //                    //$("#lblSupervisor").text($("#ddlSupervisor option:selected").text());
        //                    //$("#lblSupervisor").show();

        //                    //$("#ddlType").hide();
        //                    //$("#lblType").text($("#ddlType option:selected").text());
        //                    //$("#lblType").show();
        //                    location.href = "Users.aspx";
        //                }
        //            }

        //            //else{
        //            //    alert(result);
        //            //}
        //        });
        //}

        function disableUser() {
            var userId = $('#lblUserId').text();
            if (confirm('Do you want to disable this user?')) {

                var url = "ShowUser.aspx?uIdStatus=" + userId + "&statusCheck=false";
                $.post(url,function (data,status) {
                
                    if (status == "success") {
                        if (confirm('User disabled successfully!!')) {
                            $("#btnEnable").show();
                            $("#btnDisable").hide();
                            $("#btnEditTrue").prop('disabled', true);
                            $("#btnSaveEdit").prop('disabled', true);
                        }
                    }
                });
            }

            else {

            }
        }

        function enableUser()
        {
            var userId = $('#lblUserId').text();
            if (confirm('Do you want to enable this user?')) {
                var url = "ShowUser.aspx?uIdStatus=" + userId + "&statusCheck=true";
                $.post(url,function (data,status) {
                
                    if(status == "success")
                    {
                        if (confirm('User enabled successfully!!')) {
                            $("#btnDisable").show();
                            $("#btnEnable").hide();
                            $("#btnEditTrue").prop('disabled', false);
                            $("#btnSaveEdit").prop('disabled', false);
                        }
                    }

                    //else {
                        //if (confirm(result)) {
                        //}
                    //}
                });
            }

            else {
                
            }
        }
        function validatePassword() {
            var password = document.getElementById("txtPassword").value;
            var len = document.getElementById('<%= hfMinPassLength.ClientID %>').value;
            var comp = document.getElementById('<%= hfPassComplexity.ClientID %>').value;
            //alert(8);
            // alert(len +""+ password+""+ comp);
            if (password == '') {
                document.getElementById("btnSaveEdit").style.display = "none";
                //alert("Please add password");
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Please add password";
                $("#txtPassword").focus();
            }
            else if (password.length < len) {
             //   alert(password.length)
                document.getElementById("btnSaveEdit").style.display = "none";
                // alert("Password must be at least 8 characters.");
                document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must be at least 8 characters.";
                $("#txtPassword").focus();
            }
            else if (comp == "Yes") {
                if (!password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) {
                    document.getElementById("btnSaveEdit").style.display = "none";
                    // alert("Password must contain both uppercase and lowercase characters.");
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain both uppercase and lowercase characters";
                    //alert(password);
                    $("#txtPassword").focus();
                }
                    <%-- else if (!password.match(/(.*[!,%,&,+,-,@,#,$,^,*,?,_,~])/)) {
                         document.getElementById("btnSaveEdit").style.display = "none";
                         //  alert("Password must contain at least one special character.");
                          document.getElementById('<%= lblWarning.ClientID %>').innerHTML  = "Password must contain at least one special character.";
                       //  alert(password);
                         $("#txtPassword").focus();
                     }--%>
                //else if (/[~`#$%\^&*[\]\\';,{}|\\":<>/?]/g.test(password) == true) {
                else if (/[~`#$%\^&*[\]\\';,{}|\\":<>]/g.test(password) == true) {
                    document.getElementById("btnSaveEdit").style.display = "none";
                        
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Character should in given list !,+,-,=,_,/,?.";
                      
                    $("#txtNewPassword").focus();
                }
                else if (!password.match(/(.*[!,+,=,-,_,/,?])/)) {
                    document.getElementById("btnSaveEdit").style.display = "none";
                         
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one special character !,+,-,=,_,/,?.";
                      
                    $("#txtPassword").focus();
                }
                       

                else if (!password.match(/(?=.*\d)/)) {
                    document.getElementById("btnSaveEdit").style.display = "none";
                    // alert("Password must contain at least one digit.");
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Password must contain at least one digit.";
                    // alert(password);
                    $("#txtPassword").focus();

                }
                else {
                    document.getElementById('<%= lblWarning.ClientID %>').style.color = "green";
                    document.getElementById('<%= lblWarning.ClientID %>').innerHTML = "Valid Password!";
                    $('txtPassword').blur();
                    if (document.getElementById("btnEditTrue").style.display == "none")
                    document.getElementById("btnSaveEdit").style.display = "block";
                }
            }
        }

</script>
    
    <form id="form2" runat="server">
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> User Name</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblUserId" runat="server" Text="Label" style="min-width:75%;display:none;"></asp:Label>
                    <asp:Label ID="lblUserName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtUserName" runat="server" placeholder="Enter User Name" style="display:none;min-width:75%;"></asp:TextBox>    
                    <br />                 
                    <asp:RegularExpressionValidator ID="REVUserName" runat="server" ControlToValidate="txtUserName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Login Name</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblLoginName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <%--<asp:TextBox ID="txtLoginName" runat="server" placeholder="Enter Login Name" style="min-width:75%;"></asp:TextBox>--%>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Password</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPassword" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtPassword" runat="server" placeholder="Enter Password" style="min-width:75%;display:none;" TextMode="Password"  onkeyup="validatePassword()" onkeydown="validatePassword()"></asp:TextBox>                    
                <br />
                    <asp:label runat="server" ID="lblWarning" Text="" ForeColor="Red"></asp:label>
                     </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Email</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEmail" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtEmail" TextMode="Email" runat="server" placeholder="Enter User Email" style="display:none;min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading">Contact</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblContact" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtContact" runat="server" placeholder="Enter User Contact" style="min-width:75%;display:none;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVContact" runat="server" ControlToValidate="txtContact" ErrorMessage="Please Enter Only Numbers" ValidationExpression="^\d+$"></asp:RegularExpressionValidator>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Role Title</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblRoleTitle" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <%--<asp:TextBox ID="txtRoleTitle" runat="server" placeholder="User Role" style="min-width:75%;display:none;"></asp:TextBox>--%>
                    <asp:DropDownList ID="ddlRoleTitle" AutoPostBack="false" runat="server" style="min-width:75%;display:none;"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblGroup" runat="server" Text="Label" style="min-width:75%;"></asp:Label>                   
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server" style="min-width:75%;display:none;"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"> Supervisor</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSupervisor" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:DropDownList ID="ddlSupervisor" AutoPostBack="false" runat="server" style="min-width:75%;display:none;"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Type</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblType" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <%--<asp:TextBox ID="txtGroup" runat="server" placeholder="Select Group" style="min-width:75%;display:none;"></asp:TextBox>--%>
                    <asp:DropDownList ID="ddlType" AutoPostBack="false" runat="server" style="min-width:75%;display:none;">
                         <asp:ListItem Text="--- Please Select Type ---" Value="0" />
                        <asp:ListItem Text="IN" Value="IN" />
                        <asp:ListItem Text="OUT" Value="OUT" />
                        <asp:ListItem Text="BOTH" Value="BOTH" />
                    </asp:DropDownList>
                </div>
            </li>
            
            <li class="list-group-item">
                <div class="col-lg-12 col-md-12" id="ApproveDiv">
                    <button id="btnApprove" runat="server" class="btn btn-default col-lg-12 button button4" onclick="approveUser(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Approve User </button>
                </div>
                <div class="col-lg-12 col-md-12" id="EditSaveDiv">
                    <div class="col-lg-6 col-md-6">
                        <%--<asp:Button ID="btnEditWCTrue" runat="server" Text="Button" CssClass="btn btn-default col-lg-12 button button4"/>--%>
                            <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit User </button>
                   
                            <button id="btnEditFalse" runat="server" class="btn btn-default col-lg-12 button button4" style="display:block;" disabled="disabled"><i class="fa fa-edit"></i>  Edit User </button>
                   
                        <button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="saveEdit(); return false;"><i class="fa fa-save"></i>   Save Changes</button>
                        <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                    </div>

                    <div class="col-lg-6 col-md-6">
                    
                            <button id="btnDisable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="disableUser(); return false;" style="display:block;">
                                <i class="fa fa-recycle text-danger"></i> <span>Disable User</span>
                            </button>

                            <button id="btnEnable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="enableUser(); return false;" style="display:none;">
                                <i class="fa fa-undo text-success"></i> <span>Enable User</span>
                            </button>         
                    </div>
                </div>
                
            </li>
        </ul>
    </div>
        <input type="hidden" id="approvedValue" runat="server"/>
        <input type="hidden" id="loginUserRole" runat="server"/>
         <asp:HiddenField ID="hfMinPassLength" runat="server" />
        <asp:HiddenField ID="hfPassComplexity" runat="server" />
    </form>

<%--
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>--%>
    <script>
        function saveEdit() {
        event.preventDefault();
        //alert($("#ddlRoleTitle option:selected").text());
        //if ($("#txtLoginName").val() != "" && $("#txtUserName").val() != "" && $("#txtPassword").val() != "" && $("#ddlRoleTitle option:selected").text() != "--- Please Select Role ---" && $("#ddlType option:selected").text() != "--- Please Select Type ---" && $("#ddlGroup option:selected").text() != "--- Please Select Group ---") {
        
            
        var addFormData = {};
        addFormData.userId = $.trim($("[id*=lblUserId]").text());
            addFormData.userName = $.trim($("[id*=txtUserName]").val());
            
            addFormData.password = $.trim($("[id*=txtPassword]").val());
            addFormData.userEmail = $.trim($("[id*=txtEmail]").val());
            addFormData.userContact = $.trim($("[id*=txtContact]").val());
            addFormData.groupId = $.trim($("[id*=ddlGroup] option:selected").val());
            addFormData.roleId = $.trim($("[id*=ddlRoleTitle] option:selected").val());
            addFormData.superId = $.trim($("[id*=ddlSupervisor] option:selected").val());
            addFormData.Type = $.trim($("[id*=ddlType] option:selected").val());
            
            $.ajax({
                type: "POST",
                url: "ShowUser.aspx/ShowUser",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "user updated successfully") {
                        
                    //if (msg.d == "Workcode added successfully") {
                        //setTimeout(
                        //    function () {
                        //        location.reload();
                        //    }, 0001);

                        location.href = "Users.aspx";
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");
                        location.href = "Users.aspx";
                    }
                    else if (msg.d == "ERROR: kindly set new password . This password already exist in history.") {
                        alert("ERROR: kindly set new password . This password already exist in history.");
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
                error: function(xhr, status, error) {

                    //var err = eval("(" + xhr.responseText + ")");
                    console.log(xhr.data);
                    console.log(xhr.responseText);
                }
            });
            return false;
        //}
        //else {
        //    alert("Please enter all required fields (*) to add user.");
        //    $("#errorMsg").text("Please enter all required fields (*) to add user.");
        //}
    };
</script>

</body>
</html>