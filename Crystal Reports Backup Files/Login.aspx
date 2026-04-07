<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="EmailAgentInterface_Panels.Login" %>
<%--<%= Helpers.AntiForgery.GetHtml() %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <%--<script src="~/Scripts/jquery-1.8.2.min.js"></script>--%>
    <script src="scripts/jquery-2.1.4_min.js"></script> 
    <script src="scripts/bootstrap.min.js"></script>

    <link href="css/bootstrap_min.css" rel="stylesheet" />
    <link href="css/font-awesome/4.5.0/css/font-awesome_min.css" rel="stylesheet" />
    <link href="css/LoginPage.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width" />

    <title>OneView eAgent Panels Login</title>

    <script type="text/javascript">
        function encodeMyHtml() {
            var htmlToEncode = document.getElementById('<%= txtPassword.ClientID%>').value;
            // save content after encoding
            var encodedHtml = escape(htmlToEncode);
            alert(encodedHtml);
            alert($('<span></span>').text(htmlToEncode).html())
            // Later when displaying it back, decode it.
            var ohtml = unescape(encodedHtml);
            alert(ohtml);
        }

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

       function CancelExtraEnter() {
           if (event.keyCode == 13) return false;
       }
        function doEnterKey() {
            if ((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)) {
                document.form1.submit();
            }
        }

        function ChangePasswordClick() {
            $('#changePasswordModal').modal('show');
            var url = "ChangePassword.aspx";
                 $("#changePasswordModalDiv").load(url, function () {

                 })
             }
    </script>
</head>
<body>
    <%--Change Password modal--%>

        <div class="modal fade" tabindex="-1" id="changePasswordModal" data-keyboard="false" data-backdrop="static">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                        <div class="modal-header" style="border-bottom:none;">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h2 class="modal-title" style="font-weight:600">Change your password</h2>
                    </div>
                    <div class="modal-body" style="padding-top:1px;padding-bottom:1px;padding-left:10px;padding-right:10px" id="changePasswordModalDiv"></div>
                    <div class="modal-footer" style="background-color:white;border-top:none"></div>
                       
                </div>
            </div>
        </div>

    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">
                <img style="width:30%; height:10%;" src="#" alt="abc" id="Logo" runat="server"/>
                <h4 style=" color: navy;font-weight: bold">Oneview eAgent Interface</h4>
                <%--<img width="300" height="100" src="https://zrg.com/images/logo.png" alt="ZRG INTERNATIONAL"/>--%>
                <%--<h2>OneView eAgent Interface</h2>--%>
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblSignIn" Text="Sign In"></asp:Label></h3>                
            </div>

            <form id="form1" runat="server">
    
                <div class="txtBoxDiv">                    
                    <asp:TextBox ID="txtLoginName" runat="server" CssClass="form-control txtBox" Placeholder="UserName"></asp:TextBox>     
                </div>
                <div class="txtBoxDiv">
                    <div class="col-lg-8 col-sm-8 col-xs-12">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control txtBox" TextMode="Password" Placeholder="Password" ValidateRequestMode="Enabled" CausesValidation="True"></asp:TextBox>
                    </div>
                    <div class="col-lg-4 col-sm-4 col-xs-12">
                        <asp:CheckBox ID="CheckBox1" runat="server" CssClass="form-control" OnCheckedChanged="CheckBox1_CheckedChanged" AutoPostBack="true" Text="Show Password" />
                    </div>
                </div>
                <div class="txtBoxDiv">
                    <img src="Verification.aspx" />
                    <asp:TextBox ID="txtCaptcha" runat="server" autocomplete="off" CssClass="form-control txtBox" Placeholder="Image Text Here"></asp:TextBox>              
                </div>
                <br />
                <div class="txtBoxDiv">
                   <%-- <asp:Button ID="Button1" runat="server" Text="Button"
            OnClientClick="return encodeMyHtml()"/>--%>
                    <asp:Button ID="btnLogin" runat="server" Text="Login" class="loginBtn btn btn-primary"/>    
                </div>
                <div class="txtBoxDiv">
                     <a href="#" data-toggle="modal" runat="server" data-target="#myModal" id="forgetAnchor" style="float:right;">Forgot Password?</a>  
                </div>
                <div class="txtBoxDiv">
                    <asp:Label ID="lblErrors" runat="server" CssClass="ErrorLabel" Text="" Visible="false"></asp:Label>                
                </div>




                <!-- Forgot Password Modal -->
        <div class="modal fade" id="myModal" role="dialog" data-backdrop="false">
            <div class="modal-dialog">
              <div class="modal-content">
                <div class="modal-header" style="border-bottom:none;">
                  <button type="button" class="close" data-dismiss="modal">&times;</button>
                  <h2 class="modal-title" style="font-weight:600">Forgot Password?</h2>
                </div>
                <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                    <label for="nameTxt" style="width:20%;" >Login Name</label>
                  <input type="text"  runat="server" name="nameTxt" id="nameTxt"  placeholder="Enter your registered login name for verification" style="width:75%; border-color:#b8b30b; border-radius:5px;resize:none" />

                    <br /><br />
                      <label for="emailTxt" style="width:20%;">Email </label>
                  <input type="text"  runat="server" name="emailTxt" id="emailTxt"  placeholder="Enter your registered email address for verification" style="width:75%; border-color:#b8b30b; border-radius:5px;resize:none" />
                  
                  
                  
           
                </div>
                <div class="modal-footer" style="background-color:white;border-top:none">
                 <asp:button OnClick="btnVerifyEmailForgot_Click" runat="server"  CausesValidation="False" id="btnVerifyEmailForgot"  BackColor="#D3D3D3" class="btn btn-grey"  Text="Verify" style="border-radius:5px" />

                </div>
                  <div class="txtBoxDiv">
                    <asp:Label ID="lblErrors1" runat="server" CssClass="ErrorLabel" Text="" Visible="false"></asp:Label>                
                </div>
              </div>
      
            </div>
        </div>
            </form>
        </div>
    </div>



    
</body>
</html>
