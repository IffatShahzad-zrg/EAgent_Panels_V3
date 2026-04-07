<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowPasswordPolicy.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowPasswordPolicy" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <script>

        function makeEditable() {            
            
            $("#txtPasswordPolicyValue").val($("#lblPasswordPolicyValue").text());
            $("#lblPasswordPolicyValue").hide();
            $("#txtPasswordPolicyValue").show();
            
            $("#btnSaveEdit").show();
            $("#btnCancelSave").show();
            $("#btnEditTrue").hide();            
        };

        function cancelSave() {
            $("#txtPasswordPolicyValue").hide();
            $("#lblPasswordPolicyValue").show();

           

            $("#btnSaveEdit").hide();
            $("#btnCancelSave").hide();
            $("#btnEditTrue").show();
            //$("#btnEditFalse").show();
        }

        //function saveEdit() {
        //    var PasswordPolicyId = $('#lblPasswordPolicyId').text();
        //    var PasswordPolicyName = $('#lblPasswordPolicyName').text();
        //    var PasswordPolicyValue = $('#txtPasswordPolicyValue').val();
        //    var url = "ShowPasswordPolicy.aspx?passwordpolicyId=" + PasswordPolicyId + "&passwordpolicyName=" + PasswordPolicyName + "&updateValue=" + PasswordPolicyValue;
        //    $.post(url,function (data,status) {
                
        //        if(status == "success")
        //        {
        //            if (confirm("Policy updated successfully")) {
        //                $("#btnSaveEdit").hide();
        //                $("#btnCancelSave").hide();
        //                $("#btnEditTrue").show();

        //                $("#txtPasswordPolicyValue").hide();
        //                $("#lblPasswordPolicyValue").text($("#txtPasswordPolicyValue").val());
        //                $("#lblPasswordPolicyValue").show();
                                                 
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
                    <asp:Label ID="lblPasswordPolicyName" runat="server" Text="Label" style="min-width:75%;"></asp:Label>
                    <asp:Label ID="lblPasswordPolicyId" runat="server" style="display:none;" ></asp:Label>                    
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading">Setting Value</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPasswordPolicyValue" runat="server" Text="SettingValue" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtPasswordPolicyValue" runat="server" style="display:none;min-width:75%;"></asp:TextBox>
                  
                </div>
            </li>

            


            <li class="list-group-item">

                <div class="col-lg-12 col-md-12">
                   
                        <button id="btnEditTrue" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Setting </button>
                   
                      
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
        addFormData.PasswordPolicyId = $('#lblPasswordPolicyId').text();
        //addFormData.PasswordPolicyName = $('#lblPasswordPolicyName').text();
        addFormData.PasswordPolicyValue = $('#txtPasswordPolicyValue').val();

            $.ajax({
                type: "POST",
                url: "ShowPasswordPolicy.aspx/ShowPasswordPolicy",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    
                    var result = $.trim(msg.d);
                     
                    if (result == "policy updated successfully") {
                        
                        location.href = "PasswordPolicies.aspx";
                    }

                    else if (msg.d == "0") {
                        alert("Error occurred while processing request. Kindly Retry.");
                        location.href = "PasswordPolicies.aspx";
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
