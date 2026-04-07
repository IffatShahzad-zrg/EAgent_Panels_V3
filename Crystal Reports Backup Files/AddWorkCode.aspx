<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddWorkCode.aspx.vb" Inherits="EmailAgentInterface_Panels.AddWorkCode" %>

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
                    <asp:TextBox ID="txtWorkcode" runat="server" placeholder="Enter Workcode" style="min-width:75%;"></asp:TextBox>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Description</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtDesc" runat="server" placeholder="Enter Description Here" style="min-width:75%;"></asp:TextBox>
                    
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @id = "txtClientDesc", @class = "form-control", @placeholder = @Model.client_desc, Style = "min-width:75%;" })--%>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtGroup" runat="server" placeholder="Select Group" style="min-width:75%;display:none;"></asp:TextBox>
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server"></asp:DropDownList>
                </div>
            </li>
            <li>
                <hr />
                <button id="addButton" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add Workcode</button>
            </li>
        </ul>
    </form>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>
    $("#addButton").click(function (event) {
        event.preventDefault();
        if ($("#txtWorkcode").val() != "" && $("#ddlGroup option:selected").text() != "--- Please Select Group ---") {
            
            var addFormData = {};
            addFormData.workcode = $.trim($("[id*=txtWorkcode]").val());
            addFormData.description = $.trim($("[id*=txtDesc]").val());
            addFormData.groupId = $.trim($("[id*=ddlGroup] option:selected").val());
            //var addFormData = {
            //    //'workcode': $("#txtWorkcode").val(),
            //    "description": $("#txtDesc").val()

            //};
            $.ajax({
                type: "POST",
                url: "AddWorkCode.aspx/AddWrkCode",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "workcode added successfully") {
                        //alert("available");
                    //if (msg.d == "Workcode added successfully") {
                        //setTimeout(
                        //    function () {
                        //        location.reload();
                        //    }, 0001);

                        location.href = "WorkCodes.aspx";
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
            alert("Please enter all required fields (*) to add workcode.");
            $("#errorMsg").text("Please enter all required fields (*) to add workcode.");
        }
    })
</script>
</body>
</html>
