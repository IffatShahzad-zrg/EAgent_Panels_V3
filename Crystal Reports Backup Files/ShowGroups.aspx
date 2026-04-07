<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowGroups.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowGroups" %>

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

            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditTrue").hide();
            //$("#btnEditWCFalse").hide();
        };

        function cancelSave() {
            $("#txtDesc").hide();
            $("#lblDesc").show();

            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditTrue").show();
            
        }

        //function saveEdit() {
        //    var groupId = $('#lblGroupId').text();
        //    //var groupName = $('#txtGroupName').val();
        //    var desc = $('#txtDesc').val();
        //    var url = "ShowGroups.aspx?groupId=" + groupId + "&updateDesc=" + desc;
            
        //        $.post(url,function (data,status) {
                
        //            if(status == "success")
        //            {
        //                if(confirm("Group updated successfully"))
        //                {
        //                    $("#btnSaveEdit").hide();
        //                    $("#btnCancelSave").hide();
        //                    $("#btnEditTrue").show();

        //                    $("#txtDesc").hide();
        //                    $("#lblDesc").text($("#txtDesc").val());
        //                    $("#lblDesc").show();
        //                    //$("#txtWorkcode").hide();
        //                    //$("#lblWorkcode").text($("#txtWorkcode").val());
        //                    //$("#lblWorkcode").show();                            

                           
        //                }
        //            }

        //            //else{
        //            //    alert(result);
        //            //}
        //        });
        //}

        function disableGroup() {
            var groupId = $('#lblGroupId').text();
            if (confirm('Do you want to disable this group?')) {

                var url = "ShowGroups.aspx?groupId=" + groupId + "&statusCheck=false";
                $.post(url,function (data,status) {
                
                    if (status == "success") {
                        if (confirm('Group disabled successfully!!')) {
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
        function enableGroup()
        {
            var groupId = $('#lblGroupId').text();
            if (confirm('Do you want to enable this group?')) {
                var url = "ShowGroups.aspx?groupId=" + groupId + "&statusCheck=true";
                $.post(url,function (data,status) {
                
                    if(status == "success")
                    {
                        if (confirm('Group enabled successfully!!')) {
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

</script>
    <%--<style>
        a[aria-expanded=true] .glyphicon-plus {
            display: none;
        }

        a[aria-expanded=false] .glyphicon-minus {
            display: none;
        }
    </style>--%>

    <form id="form1" runat="server">
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">

            <li class="list-group-item">
                <label class="list-group-item-heading">Group</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblGroupId" runat="server" Text="Label" style="display:none;" ></asp:Label>
                    <asp:Label ID="lblGroupName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <%--<asp:TextBox ID="txtWorkcode" runat="server" style="display:none;"></asp:TextBox>--%>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Description</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblDesc" runat="server" Text="Description" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtDesc" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                    <br />
                    <asp:RegularExpressionValidator ID="REVDescription" runat="server" ControlToValidate="txtDesc" ValidationExpression="[\w\-\s]+" ErrorMessage="*Valid characters: Alphabets and Numbers." />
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

                <div class="col-lg-6 col-md-6">
                    <%--<asp:Button ID="btnEditWCTrue" runat="server" Text="Button" CssClass="btn btn-default col-lg-12 button button4"/>--%>
                        <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Group </button>
                   
                        <button id="btnEditFalse" runat="server" class="btn btn-default col-lg-12 button button4" style="display:block;" disabled="disabled"><i class="fa fa-edit"></i>  Edit Workcode </button>
                   
                    <button id="btnSaveEdit" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="saveEdit(); return false;"><i class="fa fa-save"></i>   Save Changes</button>
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

                <div class="col-lg-6 col-md-6">
                    
                        <button id="btnDisable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="disableGroup(); return false;" style="display:block;">
                            <i class="fa fa-recycle text-danger"></i> <span>Disable Group</span>
                        </button>

                        <button id="btnEnable" runat="server" class="btn btn-default col-lg-12 button button4" onclick="enableGroup(); return false;" style="display:none;">
                            <i class="fa fa-undo text-success"></i> <span>Enable Group</span>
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
        addFormData.groupId = $('#lblGroupId').text();
        addFormData.Description = $('#txtDesc').val();

            $.ajax({
                type: "POST",
                url: "ShowGroups.aspx/ShowGroup",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                     
                    if (result == "group updated successfully") {
                        
                        location.href = "Groups.aspx";
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");
                        location.href = "Groups.aspx";
                    }
                    else {
                        alert(mag.d);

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