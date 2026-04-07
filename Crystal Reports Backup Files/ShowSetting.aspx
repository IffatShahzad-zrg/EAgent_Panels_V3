<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowSetting.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowSetting" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <script>

        function makeEditable() {
            
            
            $("#txtSettingValue").val($("#lblSettingValue").text());
            $("#lblSettingValue").hide();
            $("#txtSettingValue").show();
            

            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditTrue").hide();
            //$("#btnEditFalse").hide();
        };

        function cancelSave() {
            $("#txtSettingValue").hide();
            $("#lblSettingValue").show();

            //$("#txtWorkcode").hide();
            //$("#lblWorkcode").show();

            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditTrue").show();
            //$("#btnEditFalse").show();
        }

        //function saveEdit() {
        //    var settingId = $('#lblSettingId').text();
        //    var settingName = $('#lblSettingName').text();
        //    var settingValue = $('#txtSettingValue').val();
        //    var url = "ShowSetting.aspx?settingId=" + settingId + "&settingName=" + settingName +  "&updateValue=" + settingValue;
        //    $.post(url,function (data,status) {
                
        //        if(status == "success")
        //        {
        //            if (confirm("Setting updated successfully")) {
        //                $("#btnSaveEdit").hide();
        //                $("#btnCancelSave").hide();
        //                $("#btnEditTrue").show();

        //                $("#txtSettingValue").hide();
        //                $("#lblSettingValue").text($("#txtSettingValue").val());
        //                $("#lblSettingValue").show();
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
                <label class="list-group-item-heading">Setting Name</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSettingName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:Label ID="lblSettingId" runat="server" style="display:none;" ></asp:Label>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Setting Value</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblSettingValue" runat="server" Text="SettingValue" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtSettingValue" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                    <%--@Html.Label(@Model.client_desc ?? "Not provided yet", new { id = "lblClientDesc", style = "display:block" })--%>
                    <%--@Html.TextAreaFor(model => model.client_desc, new { @class = "form-control", id = "txtClientDesc", @placeholder = @Model.client_desc, Style = "display:none;min-width:75%;" })--%>
                </div>
            </li>

            

            <%--<li class="list-group-item">
                <label class="list-group-item-heading">Added By</label>
                <div class="list-group-item-text">
                    @Html.DisplayFor(model => model.Added_by_name)
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Added On</label>
                <div class="list-group-item-text">
                    @Html.DisplayFor(model => model.added_on)
                </div>
            </li>--%>

            <li class="list-group-item">

                <div class="col-lg-12 col-md-12">
                    <%--<asp:Button ID="btnEditWCTrue" runat="server" Text="Button" CssClass="btn btn-default col-lg-12 button button4"/>--%>
                        <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Setting </button>
                   
                        <%--<button id="btnEditFalse" runat="server" class="btn btn-default col-lg-12 button button4" style="display:block;" disabled="disabled"><i class="fa fa-edit"></i>  Edit Setting </button>--%>
                   </div>
                <div class="col-lg-12 col-md-12">
                    <button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="saveEdit(); return false;"><i class="fa fa-save"></i>   Save Changes</button>
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

               <%-- <div class="col-lg-6 col-md-6">
                    
                        <button id="btnDisable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="disableWorkcode(); return false;" style="display:block;">
                            <i class="fa fa-recycle text-danger"></i> <span>Disable Workcode</span>
                        </button>

                        <button id="btnEnable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="enableWorkcode(); return false;" style="display:none;">
                            <i class="fa fa-undo text-success"></i> <span>Enable Workcode</span>
                        </button>
                    

                </div>--%>
            </li>
        </ul>
    </div>
    </form>

    
    <script>
        function saveEdit() {
        event.preventDefault();
        var addFormData = {};
        addFormData.SettingId = $('#lblSettingId').text();
        //addFormData.PasswordPolicyName = $('#lblPasswordPolicyName').text();
        addFormData.SettingValue = $('#txtSettingValue').val();

            $.ajax({
                type: "POST",
                url: "ShowSetting.aspx/ShowSetting",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                     
                    if (result == "setting updated successfully") {
                        
                        location.href = "Settings.aspx";
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");
                        location.href = "Settings.aspx";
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