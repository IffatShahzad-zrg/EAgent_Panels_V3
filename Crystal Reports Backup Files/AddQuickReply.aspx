<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddQuickReply.aspx.vb" Inherits="EmailAgentInterface_Panels.AddQuickReply" %>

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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Reply Text</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtReply" runat="server" placeholder="Enter Quick Reply Text" style="min-width:75%;"></asp:TextBox>
                    
                    <%--@Html.ValidationMessageFor(model => model.client_name, "", new { @class = "text-danger" })--%>
                    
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
                <button id="addButton" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add Quick Reply</button>
            </li>
        </ul>
    </form>
<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>
    $("#addButton").click(function (event) {
        event.preventDefault();
        if ($("#txtReply").val() != "" && $("#ddlGroup option:selected").text() != "--- Please Select Group ---") {
            
            var addFormData = {};
            addFormData.replyText = $.trim($("[id*=txtReply]").val());
            addFormData.groupId = $.trim($("[id*=ddlGroup] option:selected").val());
            $.ajax({
                type: "POST",
                url: "AddQuickReply.aspx/AddReply",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "quick reply added successfully") {
                        //alert("available");
                    //if (msg.d == "Workcode added successfully") {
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
            alert("Please enter all required fields (*) to add quick reply.");
            $("#errorMsg").text("Please enter all required fields (*) to add quick reply.");
        }
    })
</script>
</body>
</html>
