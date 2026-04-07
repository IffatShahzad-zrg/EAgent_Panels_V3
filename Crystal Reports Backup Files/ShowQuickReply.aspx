<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowQuickReply.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowQuickReply" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <script>

        function makeEditable() {            
            
            $("#txtReplyText").val($("#lblReplyText").text());
            $("#lblReplyText").hide();
            $("#txtReplyText").show();

            $("#ddlGroup option:selected").text($("#lblGroup").text());
            $("#lblGroup").hide();
            $("#ddlGroup").show();
            
            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditTrue").hide();
            //$("#btnEditFalse").hide();
        };

        function cancelSave() {
            $("#txtReplyText").hide();
            $("#lblReplyText").show();

            $("#lblGroup").show();
            $("#ddlGroup").hide();

            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditTrue").show();
            //$("#btnEditFalse").show();
        }

        //function saveEdit() {
        //    var replyId = $('#lblReplyId').text();
        //    var replyText = $('#txtReplyText').val();
        //    var groupId = $('#ddlGroup option:selected').val();

        //    var url = "ShowQuickReply.aspx?replyUId=" + replyId + "&updateText=" + replyText + "&groupId=" + groupId;
        //    $.post(url,function (data,status) {
                
        //        if(status == "success")
        //        {
        //            if (confirm("Quick Reply updated successfully")) {
        //                $("#btnSaveEdit").hide();
        //                $("#btnCancelSave").hide();
        //                $("#btnEditTrue").show();

        //                $("#ddlGroup").hide();
        //                $("#lblGroup").text($("#ddlGroup option:selected").text());
        //                $("#lblGroup").show();


        //                $("#txtReplyText").hide();
        //                $("#lblReplyText").text($("#txtReplyText").val());
        //                $("#lblReplyText").show();
                                                 
        //            }
        //         }
        //    });
        //}

</script>
    <form id="form1" runat="server">
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">
                 
            <li class="list-group-item">
                <label class="list-group-item-heading">Reply Text</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblReplyText" runat="server" Text="ReplyText" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtReplyText" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                    <asp:Label ID="lblReplyId" runat="server" style="display:none;" ></asp:Label>                    
                    <%--@Html.Label(@Model.client_desc ?? "Not provided yet", new { id = "lblClientDesc", style = "display:block" })--%>
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @class = "form-control", id = "txtClientDesc", @placeholder = @Model.client_desc, Style = "display:none;min-width:75%;" })--%>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblGroup" runat="server" Text="Label" style="min-width:75%;"></asp:Label>                   
                    <asp:Label ID="lblGroupId" runat="server" Text="Label" style="display:none;"></asp:Label>                   
                    <asp:DropDownList ID="ddlGroup" AutoPostBack="false" runat="server" style="min-width:75%;display:none;"></asp:DropDownList>
                </div>
            </li>

            <li class="list-group-item">

                <div class="col-lg-12 col-md-12">
            
                        <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Quick Reply </button>
                   
                        <%--<button id="btnEditFalse" runat="server" class="btn btn-default col-lg-12 button button4" style="display:block;" disabled="disabled"><i class="fa fa-edit"></i>  Edit Setting </button>--%>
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
        
        addFormData.replyId = $('#lblReplyId').text();
            addFormData.replyText = $('#txtReplyText').val();
            addFormData.groupId = $('#ddlGroup option:selected').val();

            $.ajax({
                type: "POST",
                url: "ShowQuickReply.aspx/ShowQuickReply",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                     
                    if (result == "reply updated successfully") {
                        
                        location.href = "QuickReplies.aspx";
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");

                        location.href = "QuickReplies.aspx";
                    }
                    else {
                        alert(msg.d);

                        window.location.href = '../Login.aspx?Logout=Yes';

                    }
                },
                error: function(xhr, status, error) {

                    console.log(xhr.data);
                    console.log(xhr.responseText);
                }
            });
            return false;
        
    };
</script>
</body>
</html>