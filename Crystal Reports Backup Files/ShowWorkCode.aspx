<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowWorkCode.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowWorkCode" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />

    <script>

        function makeEditable() {
            
            
            $("#txtDesc").val($("#lblDesc").text());
            $("#lblDesc").hide();
            $("#txtDesc").show();
            
            
            $("#ddlGroup option:selected").text($("#lblGroup").text());
            $("#lblGroup").hide();
            $("#ddlGroup").show();

            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditWCTrue").hide();
            $("#btnEditWCFalse").hide();
        };

        function cancelSave() {
            $("#txtDesc").hide();
            $("#lblDesc").show();

            $("#lblGroup").show();
            $("#ddlGroup").hide();

            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditWCTrue").show();
            $("#btnEditWCFalse").show();
        }

        

        function disableWorkcode() {
            var workcode = $('#lblWorkcode').text();
            if (confirm('Do you want to disable this workcode?')) {

                var url = "ShowWorkCode.aspx?workcodeS=" + workcode + "&statusCheck=false";
                $.post(url,function (data,status) {
                
                    if (status == "success") {
                        if (confirm('Workcode disabled successfully!!')) {
                            $("#btnEnable").show();
                            $("#btnDisable").hide();
                            $("#btnEditWCTrue").prop('disabled', true);
                            $("#btnSaveEdit").prop('disabled', true);
                        }
                    }
                });
            }

            else {

            }
        }
        function enableWorkcode()
        {
            var workcode = $('#lblWorkcode').text();
            if (confirm('Do you want to enable this workcode?')) {
                var url = "ShowWorkCode.aspx?workcodeS=" + workcode + "&statusCheck=true";
                $.post(url,function (data,status) {
                
                    if(status == "success")
                    {
                        if (confirm('Workcode enabled successfully!!')) {
                            $("#btnDisable").show();
                            $("#btnEnable").hide();
                            $("#btnEditWCTrue").prop('disabled', false);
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

</script>
    <style>
        a[aria-expanded=true] .glyphicon-plus {
            display: none;
        }

        a[aria-expanded=false] .glyphicon-minus {
            display: none;
        }
    </style>

    <form id="form1" runat="server">
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">

            <li class="list-group-item">
                <label class="list-group-item-heading">WorkCode Name</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblWorkcode" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <%--<asp:TextBox ID="txtWorkcode" runat="server" style="display:none;" style="min-width:75%;"></asp:TextBox>--%>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Description</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblDesc" runat="server" Text="Description" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtDesc" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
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

                <div class="col-lg-6 col-md-6">
                    <%--<asp:Button ID="btnEditWCTrue" runat="server" Text="Button" CssClass="btn btn-default col-lg-12 button button4"/>--%>
                        <button id="btnEditWCTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Workcode </button>
                   
                        <button id="btnEditWCFalse" runat="server" class="btn btn-default col-lg-12 button button4" style="display:block;" disabled="disabled"><i class="fa fa-edit"></i>  Edit Workcode </button>
                   
                    <button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="saveEdit(); return false;"><i class="fa fa-save"></i>   Save Changes</button>
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

                <div class="col-lg-6 col-md-6">
                    
                        <button id="btnDisable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="disableWorkcode(); return false;" style="display:block;">
                            <i class="fa fa-recycle text-danger"></i> <span>Disable Workcode</span>
                        </button>

                        <button id="btnEnable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="enableWorkcode(); return false;" style="display:none;">
                            <i class="fa fa-undo text-success"></i> <span>Enable Workcode</span>
                        </button>
                    

                </div>
            </li>
        </ul>
    </div>
    </form>
    <script>
        function saveEdit() {
            event.preventDefault();
            var addFormData = {};
            addFormData.workcode = $('#lblWorkcode').text();
            addFormData.desc = $('#txtDesc').val();
            addFormData.groupId = $('#ddlGroup option:selected').val();

            $.ajax({
                type: "POST",
                url: "ShowWorkCode.aspx/ShowWorkCode",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {

                    var result = $.trim(msg.d);

                    if (result == "Workcode updated successfully") {

                        if (confirm("Workcode updated successfully")) {
                            $("#btnSaveEdit").hide();
                            $("#btnCancelSave").hide();
                            $("#btnEditWCTrue").show();

                            $("#txtDesc").hide();
                            $("#lblDesc").text($("#txtDesc").val());
                            $("#lblDesc").show();

                            $("#ddlGroup").hide();
                            $("#lblGroup").text($("#ddlGroup option:selected").text());
                            $("#lblGroup").show();


                        }
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");
                        location.href="WorkCodes.aspx"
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

        };
    </script>
</body>
</html>