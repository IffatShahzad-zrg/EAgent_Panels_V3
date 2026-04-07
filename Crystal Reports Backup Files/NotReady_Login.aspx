<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="NotReady_Login.aspx.vb" Inherits="EmailAgentInterface_Panels.NotReady_Login" MasterPageFile="~/NotReadyMaster.Master"%>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <%--<%= Helpers.AntiForgery.GetHtml() %>--%>
    <input type="hidden" runat="server" id="strlogtkn" />
<link href="css/LoginPage.css" rel="stylesheet" />



    <script type="text/javascript">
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
                
                //              if ()
                $get('<%=Timer1.ClientID %>').control._stopTimer();
                 var url = "ChangePassword.aspx";
                 $("#changePasswordModalDiv").load(url, function () {
                     //$('.aspNetHidden', this).remove();
                 })
             }
        
        function btnToReadyClick(skipCaseId) {
          <%--  var b = $('<%= Timer1.ClientID %>');
            if (b!= null) {
                b._stopTimer(); //stop the timer                
            }--%>
            var timer = $find('<%= Timer1.ClientID %>');
            timer._stopTimer();
            
            var obj = {};
            obj.UserState = 'Ready-Inbound';
            obj.TimeElapsed = document.getElementById('<%= lblNotReadyTimer.ClientID %>').innerHTML;
            

            var str = JSON.stringify(obj);
            $.ajax({
                url: 'NotReady_Login.aspx/ToReadyAgent',
                data: str,
                type: "POST",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    'slogToken': $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",                
                success: function (data) {
                   
                   
                    if (data.d == "2") {
                        
                        window.location.href = 'WaitScreen.aspx'
                    }
                    else if (data.d.substring(0, 2) == "1,") {
                        var s = data.d.replace(data.d.substring(0, 2),"");
                        //alert(s);

                        //var qs = $.param(s);
                        window.location = 'Agent_Panel/Case_Detail.aspx?id=' + s;


                       
                    }
                    
                    //else if (data.d.substring(0, 2) == "0,") {
                    //    alert('There');
                    //    skipCaseId = data.d.replace(data.d.substring(0, 2), "");
                        
                    //        btnToReadyClick(skipCaseId);
                        
                    //}
                    else if (data.d == "3")
                    {
                        window.location.href = 'Agent_Panel/MyCases_All.aspx'
                    }
                    else if (data.d == "-2") {
                        alert("Exception Occurred");
                    }
                    else {
                        alert(data.d);
                        
                            window.location.href = 'Login.aspx?Logout=Yes';
                                                
                    }
                    //else {
                    //    MessageBox("Error occured while proccessing your request", "True");
                    //}
                },

                error: function (data, status, jqXHR) { alert(jqXHR); }
            });
        }

        function btnToReadyOutboundClick() {
          
            <%--var timer = $find('<%= Timer1.ClientID %>');
            timer._stopTimer();
            --%>
            var obj = {};
            obj.UserState = 'Outbound';
            obj.TimeElapsed = document.getElementById('<%= lblNotReadyTimer.ClientID %>').innerHTML;
          
            var str = JSON.stringify(obj);
            $.ajax({
                url: 'NotReady_Login.aspx/ToReadyOutbound',
                data: str,
                type: "POST",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    'slogToken': $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",                
                success: function (data) {                  
                   
                    //else if (data.d.substring(0, 2) == "1,") {
                    //    var s = data.d.replace(data.d.substring(0, 2),"");
                    //    alert(s);

                    //    //var qs = $.param(s);
                    //    window.location = 'Agent_Panel/Case_Detail.aspx?id=' + s;


                       
                    //}
                    
                   
                    //else 
                    if (data.d == "1")
                    {
                        //$("#newCaseAnchor").click();
                        //alert('hua');
                        $("#newCaseModal").modal('show');
                    }
                    else if (data.d == "-2") {
                        alert("Exception Occurred");
                    }
                    else {
                        alert(data.d);
                        
                            window.location.href = 'Login.aspx?Logout=Yes';
                                                
                    }
                    //else {
                    //    MessageBox("Error occured while proccessing your request", "True");
                    //}
                },

                error: function (data, status, jqXHR) { alert(jqXHR); }
            });
        }

        function BreakClick(Name) {
            var obj = {};
            obj.NotReadyName = Name;


            var str = JSON.stringify(obj);
            $.ajax({
                url: 'NotReady_Login.aspx/NotReadyAgent',
                data: str,
                type: "POST",
                headers: {
                    //'X-CSRF-Token': $('input[name=__RequestVerificationToken]').val()
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {

                    if (data.d == "1") {
                        window.location.href = 'NotReady_Login.aspx'
                    }
                    else if (data.d == "0") {
                        alert("Exception Occured!")
                    }
                    else {
                        alert(data.d);

                        window.location.href = 'Login.aspx?Logout=Yes';

                    }
                   
                },

                error: function (data, status, jqXHR) { alert(jqXHR); }
            });
        }

        function canceloutbound()
        {
            location.reload();
        }
    </script>

    <%--New Case Modal--%>

        <div class="modal fade" id="newCaseModal" role="dialog">
    <div class="modal-dialog">
    
      <!-- Modal content-->
      <div class="modal-content">
        <div class="modal-header" style="border-bottom:none;">
          <button type="button" class="close" data-dismiss="modal" onclick="canceloutbound();">&times;</button>
          <h2 class="modal-title" style="font-weight:600">Initiate New Case</h2>
        </div>
        <div class="modal-body" style="padding-top:30px;padding-bottom:30px;padding-left:20px;padding-right:20px">
            <table>
                <tr>
                     <td>
                        <h4><asp:Label ID="Label2" runat="server" Text="From"></asp:Label></h4>
                    </td>
                    <td> &nbsp; &nbsp; &nbsp; &nbsp;  </td>
                    <td>
                        <asp:DropDownList ID="ddpEmailFrom" runat="server" Width="100%"></asp:DropDownList>
                        <%--<asp:TextBox ID="TextBox1" runat="server"   placeholder="Receiver Email Address" style="width:325px; border-color:#b8b30b; border-radius:5px;resize:none"></asp:TextBox>--%>
                    </td>
                    </tr><tr>     
                    <td>
                        <h4><asp:Label ID="Label5" runat="server" Text="To"></asp:Label></h4>
                    </td>
                    <td> &nbsp; &nbsp; &nbsp; &nbsp;  </td>
                    <td>
                        <asp:TextBox ID="txtTo" runat="server"   placeholder="Receiver Email Address" style="width:325px; border-color:#b8b30b; border-radius:5px;resize:none"></asp:TextBox>
                    </td>                            

                </tr>
                <tr>     
                    <td>
                        <h4><asp:Label ID="Label3" runat="server" Text="Name"></asp:Label></h4>
                    </td>
                    <td> &nbsp; &nbsp; &nbsp; &nbsp;  </td>
                    <td>
                        <asp:TextBox ID="txtName" runat="server"   placeholder="Enter Contact Name" style="width:325px; border-color:#b8b30b; border-radius:5px;resize:none"></asp:TextBox>
                    </td>                            

                </tr>
                <tr>
                    <td>
                        <h4><asp:Label ID="Label4" runat="server" Text="Email Subject"></asp:Label></h4>
                    </td>
                    <td>   &nbsp; &nbsp; &nbsp; &nbsp;</td>
                    <td>
                        <asp:TextBox ID="txtSubject" runat="server"   placeholder="Enter a Subject" autocomplete="off" style="width:100%; border-color:#b8b30b; border-radius:5px;resize:none"></asp:TextBox>
                    </td>                            

                </tr>
            </table>
          
           
        </div>
        <div class="modal-footer" style="background-color:white;border-top:none">
            <asp:Button ID="btnGenCase" runat="server" CausesValidation="False" OnClick="btnGenerateCase_Click" Text="Generate Case" style="border-radius:5px"/>

        </div>
      </div>
      
    </div>
  </div>

    <%--<a href="#" style="display:none;" id="newCaseAnchor" data-toggle="modal" data-target="#newCaseModal">New Case</a>--%>
    <div class="loginCard">
        <div align="center" class="list-group">
            <div class="list-group-item">
                <img width="80" height="20" src="#" alt="abc" id="Logo" runat="server"/>
                <h4 style=" color: navy;font-weight: bold">Oneview eAgent Interface</h4>                
                <h3><asp:Label ID="Label1" runat="server" CssClass="lblNotReady_Wait" Text="Not Ready - "></asp:Label></h3>                
            </div>
            <%--  --%>
                <br />
                <div class="txtBoxDiv row">
                    <asp:Button ID="btnReady" runat="server" Text="Ready for Inbound" class="notReadyBtn btn btn-primary col-lg-6 col-sm-12 col-s-12" OnClientClick="btnToReadyClick('');"/>    
                    <a href="#" style="text-decoration:none;float:right;" id="btnReadyOutbound" class="notReadyBtn btn btn-primary col-lg-6 col-sm-12 col-s-12" onclick="btnToReadyOutboundClick();">Go to Outbound</a>    
                    
                </div>
                <div class="txtBoxDiv">
                    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>         
                    <asp:Timer runat="server" id="Timer1" interval="1000" />
        <asp:UpdatePanel runat="server" id="TimedPanel" updatemode="Conditional">

            <Triggers>
                <asp:AsyncPostBackTrigger controlid="Timer1" eventname="Tick" />
            </Triggers>

            <ContentTemplate>
                <asp:Label ID="lblNotReadyTimer" runat="server" CssClass="NotReadyTimerLabel" Text=""></asp:Label>    
            </ContentTemplate>

        </asp:UpdatePanel>              
                    <asp:Label ID="lbl" runat="server" CssClass="NotReadyTimerLabel" Text="" Visible="false"></asp:Label>                
                </div>
            
        </div>
    </div>

    </asp:Content>
