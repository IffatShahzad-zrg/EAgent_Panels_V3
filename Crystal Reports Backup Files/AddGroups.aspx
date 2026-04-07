<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddGroups.aspx.vb" Inherits="EmailAgentInterface_Panels.AddGroups" %>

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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Name</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtGroupName" runat="server" placeholder="Enter Group Name" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVGroupName" runat="server" ControlToValidate="txtGroupName" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                    <%--@Html.ValidationMessageFor(model => model.client_name, "", new { @class = "text-danger" })--%>
                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Description</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtDesc" runat="server" placeholder="Enter Description Here" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVDescription" runat="server" ControlToValidate="txtDesc" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>

            <li>
                <hr />
                <button id="addButton" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add Group</button>
            </li>
        </ul>
    </form>
<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>
    $("#addButton").click(function (event) {
        event.preventDefault();
        if ($("#txtGroupName").val() != "") {
            
            var addFormData = {};
            addFormData.groupName = $.trim($("[id*=txtGroupName]").val());
            addFormData.description = $.trim($("[id*=txtDesc]").val());
           
            $.ajax({
                type: "POST",
                url: "AddGroups.aspx/AddGrup",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "group added successfully") {
                        //alert("available");
                    //if (msg.d == "Workcode added successfully") {
                        //setTimeout(
                        //    function () {
                        //        location.reload();
                        //    }, 0001);

                        location.href = "Groups.aspx";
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
            alert("Please enter all required fields (*) to add group.");
            $("#errorMsg").text("Please enter all required fields (*) to add group.");
        }
    })
</script>
</body>
</html>
