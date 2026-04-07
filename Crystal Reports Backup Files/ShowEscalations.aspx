<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowEscalations.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowEscalations" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <script>

        function makeEditable() {
            
            
            $("#txtDuration").val($("#lblDuration").text());
            $("#lblDuration").hide();
            $("#txtDuration").show();
            
            $("#txtLevel").val($("#lblLevel").text());
            $("#lblLevel").hide();
            $("#txtLevel").show();

            $("#txtSubject").val($("#lblSubject").text());
            $("#lblSubject").hide();
            $("#txtSubject").show();

            $("#txtTo").val($("#lblTo").text());
            $("#lblTo").hide();
            $("#txtTo").show();

            $("#txtCC").val($("#lblCC").text());
            $("#lblCC").hide();
            $("#txtCC").show();

            //$("#txtBody").val($("#lblBody").text());
            //$("#lblBody").hide();
            //$("#txtBody").show();

            $("#txtStatus").val($("#lblStatus").text());
            $("#lblStatus").hide();
            $("#txtStatus").show();

            //$("#txt").val($("#lbl").text());
            //$("#lbl").hide();
            //$("#txt").show();
            
            

            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditTrue").hide();
            //$("#btnEditFalse").hide();
        };

        function cancelSave() {
           


           
            $("#lblDuration").hide();
            $("#txtDuration").show();

            
            $("#lblLevel").hide();
            $("#txtLevel").show();

           
            $("#lblSubject").hide();
            $("#txtSubject").show();

           
            $("#lblTo").hide();
            $("#txtTo").show();

          
            $("#lblCC").hide();
            $("#txtCC").show();

           
            //$("#lblBody").hide();
            //$("#txtBody").show();

            
            $("#lblStatus").hide();
            $("#txtStatus").show();

            //$("#txtWorkcode").hide();
            //$("#lblWorkcode").show();

            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditTrue").show();
            //$("#btnEditFalse").show();
        }

        //function saveEdit() {
        //    var Id = $('#lblEscalationId').text();
        //    var EmailId = $('#lblEmailId').text();
        //    var Duration = $('#txtDuration').val();
        //    var Level = $('#txtLevel').val();
        //    var Subject = $('#txtSubject').val();
        //    var  To= $('#txtTo').val();
        //    var  CC= $('#txtCC').val();
        //    var  Body= $('#txtBody').val();
        //    var  Status= $('#txtStatus').val();
        //   // var  = $('#txt').val();

        //    var url = "ShowEscalations.aspx?escalationId=" + Id + "&emailId=" + EmailId
        //        + "&updateDuration=" + Duration + "&updateLevel=" + Level + "&updateSubject=" + Subject
        //     + "&updateTo=" + To + "&updateCC=" + CC + "&updateBody=" + Body + "&updateStatus=" + Status;
        //    $.post(url,function (data,status) {
                
        //        if(status == "success")
        //        {
        //            if (confirm("Escalation updated successfully")) {
        //                $("#btnSaveEdit").hide();
        //                $("#btnCancelSave").hide();
        //                $("#btnEditTrue").show();

        //                //$("#txtSettingValue").hide();
        //                //$("#lblSettingValue").text($("#txtSettingValue").val());
        //                //$("#lblSettingValue").show();


        //                $("#txtDuration").hide();
        //                $("#lblDuration").text($("#txtDuration").val());
        //                $("#lblDuration").show();


        //                $("#txtLevel").hide();
        //                $("#lblLevel").text($("#txtLevel").val());
        //                $("#lblLevel").show();


        //                $("#txtSubject").hide();
        //                $("#lblSubject").text($("#txtSubject").val());
        //                $("#lblSubject").show();


        //                $("#txtTo").hide();
        //                $("#lblTo").text($("#txtTo").val());
        //                $("#lblTo").show();


        //                $("#txtCC").hide();
        //                $("#lblCC").text($("#txtCC").val());
        //                $("#lblCC").show();


        //                $("#txtBody").hide();
        //                $("#lblBody").text($("#txtBody").val());
        //                $("#lblBody").show();


        //                $("#txtStatus").hide();
        //                $("#lblStatus").text($("#txtStatus").val());
        //                $("#lblStatus").show();
        //                //$("#txtWorkcode").hide();
        //                //$("#lblWorkcode").text($("#txtWorkcode").val());
        //                //$("#lblWorkcode").show();                            
        //            }
        //         }
        //    });
        //}

</script>
    
    <form id="form1" runat="server">
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">

            <li class="list-group-item">
                <label class="list-group-item-heading">Mailbox Email ID</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEmailId" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:Label ID="lblEscalationId" runat="server" style="display:none;" ></asp:Label>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Duration</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblDuration" runat="server" Text="Duration" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtDuration" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                   
                </div>
            </li>

            
            <li class="list-group-item">
                <label class="list-group-item-heading">Escalation Level</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblLevel" runat="server" Text="Level" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtLevel" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                   
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading">Subject</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSubject" runat="server" Text="Subject" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtSubject" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVSubject" runat="server" ControlToValidate="txtSubject" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading">Escalation To</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblTo" runat="server" Text="To" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtTo" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEscTo" runat="server" ControlToValidate="txtTo" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>
            
             <li class="list-group-item">
                <label class="list-group-item-heading">Escalation CC</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblCC" runat="server" Text="CC" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtCC" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVEscCC" runat="server" ControlToValidate="txtCC" ErrorMessage="Please enter valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
            </li>

<%--             <li class="list-group-item">
                <label class="list-group-item-heading">Escalation Body</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblBody" runat="server" Text="Body" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtBody" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                   
                </div>
            </li>--%>

             <li class="list-group-item">
                <label class="list-group-item-heading">Status</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblStatus" runat="server" Text="Status" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtStatus" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                   
                </div>
            </li>
            
            <li class="list-group-item">

                <div class="col-lg-12 col-md-12">
                   
                        <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Escalation </button>
                   
                      
                   </div>
                <div class="col-lg-12 col-md-12">
                    <button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="saveEdit(); return false;"><i class="fa fa-save"></i>   Save Changes</button>
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

               
            </li>
        </ul>
    </div>
    </form>

    <script>
        function saveEdit() {
            event.preventDefault();

            var addFormData = {};
            addFormData.Id = $('#lblEscalationId').text();
            addFormData.EmailId = $('#lblEmailId').text();
            addFormData.Duration = $('#txtDuration').val();
            addFormData.Level = $('#txtLevel').val();
            addFormData.Subject = $('#txtSubject').val();
            addFormData.EscTo = $('#txtTo').val();
            addFormData.EscCC = $('#txtCC').val();
            //addFormData.Body = $('#txtBody').val();
            addFormData.Status = $('#txtStatus').val();

            $.ajax({
                type: "POST",
                url: "ShowEscalations.aspx/ShowEscalation",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {

                    var result = $.trim(msg.d);

                    if (result == "escalation updated successfully") {

                        location.href = "Escalation.aspx";
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");
                        location.href = "Escalation.aspx";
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
