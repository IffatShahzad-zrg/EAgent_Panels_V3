<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddEscalation.aspx.vb" Inherits="EmailAgentInterface_Panels.AddEscalation" %>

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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> MailBox EmailId </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtEmailId" runat="server" placeholder="Enter MailBox EmailId" style="min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEmailId" runat="server" ControlToValidate="txtEmailId" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Duration </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtDuration" runat="server" placeholder="Enter Duration" style="min-width:75%;" ></asp:TextBox>
                    
                    </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Escalation Level </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtLevel" runat="server" placeholder="Enter Escalation Level" style="min-width:75%;" ></asp:TextBox>
                    
                    </div>
            </li>

              <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Subject </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtSubject" runat="server" placeholder="Enter Subject " style="min-width:75%;" ></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVSubject" runat="server" ControlToValidate="txtSubject" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

              <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Escalation To  </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtTo" runat="server" placeholder="Enter Escalation To " style="min-width:75%;" TextMode="Email"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator ID="RFVEscTo" runat="server" ControlToValidate="txtTo" ErrorMessage="Please enter valid email"></asp:RequiredFieldValidator>--%>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEscTo" runat="server" ControlToValidate="txtTo" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    
                </div>
            </li>
              <li class="list-group-item">
                <label class="list-group-item-heading"> Escalation CC </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtCC" runat="server" placeholder="Enter Escalation CC" style="min-width:75%;resize:none;" TextMode="MultiLine" Height="100px" ></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEscCC" runat="server" ControlToValidate="txtCC" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>
            <%--  <li class="list-group-item">
                <label class="list-group-item-heading">Escalation Body  </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtBody" runat="server" placeholder="Enter Escalation Body" style="min-width:75%;resize:none;" TextMode="MultiLine" Height="250px" ></asp:TextBox>
                    
                    </div>
            </li>--%>
              <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Status </label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtStatus" runat="server" text="True" style="min-width:75%;" ></asp:TextBox>
                    
                    </div>
            </li>

            <li>
                <hr />
                <button id="addButton" type="submit" class="btn btn-primary btn-block btn-lg"><i class="fa fa-pencil"></i> Add Setting</button>
            </li>
        </ul>
    </form>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/json2/20130526/json2.min.js"></script>
    <script>
    $("#addButton").click(function (event) {
        event.preventDefault();
        if ($("#txtEmailId").val() != "" && $("#txtDuration").val() != "" && $("#txtLevel").val() != "" && $("#txtSubject").val() != "" && $("#txtTo").val() != "" && $("#txtStatus").val() != "") {
            
            var addFormData = {};
            addFormData.EmailId = $.trim($("[id*=txtEmailId]").val());
            addFormData.Duration = $.trim($("[id*=txtDuration]").val());
            addFormData.Level = $.trim($("[id*=txtLevel]").val());
            addFormData.Subject = $.trim($("[id*=txtSubject]").val());

            addFormData.esTo = $.trim($("[id*=txtTo]").val());
            addFormData.CC = $.trim($("[id*=txtCC]").val());
            //addFormData.Body = $.trim($("[id*=txtBody]").val());
            addFormData.Status = $.trim($("[id*=txtStatus]").val());
            //var addFormData = {
            //    //'workcode': $("#txtWorkcode").val(),
            //    "description": $("#txtDesc").val()

            //};
            $.ajax({
                type: "POST",
                url: "AddEscalation.aspx/AddEscalation",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                    
                    if (result == "escalation added successfully") {
                       
                        //setTimeout(
                        //    function () {
                        //        location.reload();
                        //    }, 0001);

                        location.href = "Escalation.aspx";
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
            alert("Please enter all required fields (*) to add escalation.");
            $("#errorMsg").text("Please enter all required fields (*) to add escalation.");
        }
    })
</script>
</body>
</html>
