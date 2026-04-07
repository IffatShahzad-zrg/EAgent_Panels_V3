<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="EmailAgentInterface_Panels.Login" %>
<%--<%= Helpers.AntiForgery.GetHtml() %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
        <link href="css/bootstap.css" rel="stylesheet" />   
<link href="css/font-awesome/4.5.0/css/font-awesome_min.css" rel="stylesheet" />
     <link href="css/AfterLoginScreenUI.css" rel="stylesheet" />
<link href="css/LoginPagen.css" rel="stylesheet" />

    <script src="scripts/jquery.min.js"></script> 
    <script src="scripts/bootstrap.min.js"></script>
    <script src="scripts/ResetURLinMultilpeTabs.js"></script>
   
	
    <meta name="viewport" content="width=device-width" />
    <meta name="viewport" content="width=device-width" />
     <title>OneView eAgent</title>   
        <link rel="shortcut icon" href="Images/favicon.ico"/>
        <%--<script src="../scripts/audio-control.js"></script>--%>
    <script src="<%= ResolveUrl("~/scripts/audio-control.js") %>"></script>

    <script type="text/javascript">

        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };


       $(function () {

            bindEnterKey("#txtLoginName");
            bindEnterKey("#txtPassword");
            bindEnterKey("#outCaptcha");

           $("#<%= forgetAnchor.ClientID %>").click(function () {
               var audio = document.getElementById("clickOk");
               if (audio && localStorage.getItem("audioEnabled") !== "false") {
                   audio.currentTime = 0;
                   audio.play().catch(function (e) { console.log("Audio blocked:", e); });
               }
           });

           ChangePasswordClick();
       });

        function bindEnterKey(selector) {
            $(selector).on("keypress", function (e) {
                if (e.which === 13) {
                    $("#btnLogin").click();
                    return false;
                }
            });
        }

            function ChangePasswordClick() {

                $('#changePasswordModal').modal('show');

                var url = "ChangePassword.aspx";
                $("#changePasswordModalDiv").load(url, function () {

                });
            };
            function myFunction() {
                var x = document.getElementById("txtPassword");
                if (x.type === "password") {
                    x.type = "text";
                } else {
                    x.type = "password";
                }
            }

            function splashFunc() {


                $('#SplashScreen').css('display', 'none');
                $('#LoginScreen').css('display', 'block');
            };

            function UrlInUsePopup() {

                if (confirm('Session already running! Do you want to reset session?')) {
                    //$('#SplashScreen').css('display', 'block');
                    $('#LoginScreen').css('display', 'none');
                    location.href = "Logout.aspx";
                    return false;
                }
                else {//, Recent working URL was: ' + _LastOpenedPageURL );
                    window.open("blank.html", "_self");
                }
            };



            function ShowLoadingDiv() {
                document.getElementById("loadingdiv").style.display = "";
            }

            function HideLoadingDiv() {
                document.getElementById("loadingdiv").style.display = "none";
            }


    </script>
</head>
<body runat="server" id ="bodyy">
    <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
      <!--Loading Div-->
        <div id="loadingdiv" class="row" style="display:none;position:fixed;height:100%;width:100%;z-index:2;">
            <div class="col-lg-12" style="background-color:silver;opacity:0.7">
                <div class="row" style="height:30%">
                </div>
                <div class="row">
                    
                    <div class="col-lg-4"></div>
                    <div class="col-lg-4"><center><img src="Images/loading_apple.gif" style="width:100px;"/></center></div>
                    <div class="col-lg-4"></div>

                </div>
            </div>
        </div>
      <div id="SplashScreen" align="center">
          <img src="..." id="imgSplashScreen" runat="server" class="img-responsive center-block" style="align-content:center;width:75%;background:white;"/>
       
    </div>
    <div class="loginCard" id="LoginScreen" runat="server">
        <form  class="register-form" id="form1" runat="server" style="padding:10px;">
            <audio src="../audio/Event-LoggedIn.mp3" id="loginSound" preload="auto" style="display:none"></audio>
    <section class="sign-in">
            <div class="container">
                <div class="signin-content">
                    <div class="signin-image">
                        <figure><img src="images/abc.jpg" alt="Login Image" id="imgLoginPage" runat="server"/></figure>
                        
    
                        <a href="#"  data-toggle="modal" runat="server" data-target="#myModal" id="forgetAnchor"  style="color:white;" class="signup-image-link">Forgot Password?</a>
                    </div>

                    <div class="signin-form">
                        <h3 class="form-title" style="color:white;">
                            
                            <asp:Label ID="lblAppTitle" runat="server"></asp:Label> version 3</h3>
                        
                            <div class="form-group">
                                <label for="txtLoginName"><i style="padding:10px;" class="fa fa-user"></i></label>
                                <input type="text" name="txtLoginName" id="txtLoginName" runat="server" placeholder="User ID" required="required"/>
                            </div>
                            <div class="form-group">
                                <label for="txtPassword"><i style="padding:10px;" class="fa fa-lock"></i></label>
                                <input type="password" name="txtPassword" id="txtPassword" runat="server" placeholder="Password" required="required"/>
                                <!--<i class="fa fa-eye-slash" id="togglePassword" style="margin-left: -30px; cursor: pointer;"></i>-->
                                <span class="p-viewer">
                                    <label class="check-text">
                                    <input type="checkbox" onclick="myFunction();" /><span style="padding-top:20px;" class="fa fa-eye-slash unchecked"></span>
                                    <span style="padding-top:20px;" class="fa fa-eye checked"></span>
                                    </label>
                                </span>    
                            </div>
                            <div class="form-group" id="divCaptcha" runat="server">
                     <asp:Label ID="lblCaptcha" runat="server" CssClass="CaptchaLabel" Text="" ></asp:Label>                
                    <asp:TextBox ID="outCaptcha" CssClass="input-field" style="display:inline-block;width:70%;" runat="server" MaxLength="6" placeholder="Enter captcha here.." autocomplete="off" ></asp:TextBox>
                </div> 
                        <div>
                            <button type="button" id="btnAudioToggle" 
                                style="position:absolute;top:15px;right:20px;border:none;background:none;font-size:22px;cursor:pointer;">🔊</button>

                        </div>
            <div class="form-group form-button">
                                 <asp:Button ID="btnLogin" runat="server" OnClick="btnLogin_Click" Text="Sign In" class="loginBtn" style="margin-top:20px;width:100%;"/> 
            <asp:Label ID="lblErrors" runat="server" CssClass="ErrorLabel" style="color:red;" Text="" ></asp:Label>
                            </div>
                        <audio id="loginFailed" preload="auto" style="display:none">
                            <source src="../audio/Event-LoginFail.mp3" type="audio/mpeg" />
                        </audio>
                        <div class="social-login"  style="color:white;">
                            <span class="social-label">Developed by ZRG, All rights reserved</span>
                           <asp:Label ID="lblCounter" runat="server" Style="margin-left:24px;" Visible="false"></asp:Label>


                        </div>
                    </div>
                </div>
            </div>
        </section>
             <!-- Forgot Password Modal -->
            <div class="modal fade" id="myModal" role="dialog" data-backdrop="false">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header" style="border-bottom:none;">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h2 class="modal-title" style="font-weight:600;">Forgot Password?</h2>
                        </div>
                        <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
                            <input type="text"  runat="server" id="nameTxt" autocomplete="off"  placeholder="Enter your registered login name" style="width:75%; border-color:#b8b30b; border-radius:5px;resize:none" />
                            <br /><br />
                            <input type="email"  runat="server" id="emailTxt" autocomplete="off"  placeholder="Enter your registered email address" style="width:75%; border-color:#b8b30b; border-radius:5px;resize:none" />                                                         
                        </div>
                        <div class="modal-footer" style="background-color:white;border-top:none">
                            <button onserverclick="btnVerifyEmailForgot_Click" runat="server"  CausesValidation="False" id="btnVerifyEmailForgot"  class="btn-grey"  style="border-radius:5px;padding:10px;">Verify</button>
                        </div>
                            <div class="txtBoxDiv">
                            <asp:Label ID="lblErrors1" runat="server" CssClass="ErrorLabel" Text="" Visible="false"></asp:Label>                
                        </div>
                    </div>      
                </div>
            </div> 
            <asp:HiddenField ID="randomVariable1" runat="server" />
        </form>
        
    </div>

   

   <%--Change Password modal--%>
    <asp:panel id="pnlChangePasswordPopUp" runat="server" visible="false">
            <div class="modal fade" id="changePasswordModal" role="dialog" data-keyboard="false" data-backdrop="static">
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
        </asp:panel>
</body>
</html>
