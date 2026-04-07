<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddPasswordPolicy.aspx.vb" Inherits="EmailAgentInterface_Panels.AddPasswordPolicy" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
        <form id="addForm" runat="server">

        <ul class="list-group">
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Name</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPasswordPolicyName" runat="server" placeholder="Enter Policy Name" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVPolicyName" runat="server" ControlToValidate="txtPasswordPolicyName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Value</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtPasswordPolicyValue" runat="server" placeholder="Enter Policy Value" style="min-width:75%;" TextMode="MultiLine" Height="250px"></asp:TextBox>
                  
                </div>
            </li>

            <li>
                <hr />
                <button id="addButton" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add Policy</button>
            </li>
        </ul>
    </form>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>
    $("#addButton").click(function (event) {
        event.preventDefault();
        if ($("#txtPasswordPolicyName").val() != "" && $("#txtPasswordPolicyValue").val() != "") {
            
            var addFormData = {};
            addFormData.passwordpolicyName = $.trim($("[id*=txtPasswordPolicyName]").val());
            addFormData.passwordpolicyValue = $.trim($("[id*=txtPasswordPolicyValue]").val());
            //var addFormData = {
            //    //'workcode': $("#txtWorkcode").val(),
            //    "description": $("#txtDesc").val()

            //};
            $.ajax({
                type: "POST",
                url: "AddPasswordPolicy.aspx/AddPasswordPolicy",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "password policy added successfully") {
                       
                        setTimeout(
                            function () {
                                location.reload();
                            }, 0001);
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
                error: function(xhr, status, error) {

                    //var err = eval("(" + xhr.responseText + ")");
                    console.log(xhr.data);
                    console.log(xhr.responseText);
                }
            });
            return false;
        }
        else {
            alert("Please enter all required fields (*) to add policy.");
            $("#errorMsg").text("Please enter all required fields (*) to add policy.");
        }
    })
</script>
</body>
</html>
