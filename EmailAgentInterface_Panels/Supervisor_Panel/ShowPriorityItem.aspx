<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowPriorityItem.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowPriorityItem" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <input type="hidden" runat="server" id="strlogtkn" />
    <script>

        function makeEditable() {

            var audio = document.getElementById("updatePriorityOkTextAudio")

            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                $("#txtKeyText").val($("#lblKeyText").text());
                $("#lblKeyText").hide();
                $("#txtKeyText").show();

                $('[id*=chkActive]').attr("onclick", "return true");

                $("#ddlPriorityLevel option:selected").text($("#lblPriorityLevel").text());
                $('[id*=lblPriorityLevel]').hide();
                $('[id*=ddlPriorityLevel]').show();


                $("#btnSave").show();
                $("#btnCancelSave").show();
                $("#btnEdit").hide();
            }
            else {
                $("#txtKeyText").val($("#lblKeyText").text());
                $("#lblKeyText").hide();
                $("#txtKeyText").show();

                $('[id*=chkActive]').attr("onclick", "return true");

                $("#ddlPriorityLevel option:selected").text($("#lblPriorityLevel").text());
                $('[id*=lblPriorityLevel]').hide();
                $('[id*=ddlPriorityLevel]').show();


                $("#btnSave").show();
                $("#btnCancelSave").show();
                $("#btnEdit").hide();
            }

        };

        function cancelSave() {

            var audio = document.getElementById("updatePriorityCancelTextAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    $("#txtKeyText").hide();
                    $("#lblKeyText").show();

                    $('[id*=chkActive]').attr("onclick", "return false");

                    $('[id*=lblPriorityLevel]').show();
                    $('[id*=ddlPriorityLevel]').hide();

                    $("#btnSave").hide();
                    $("#btnCancelSave").hide();
                    $("#btnEdit").show();
                },500)
            }
            else {
                $("#txtKeyText").hide();
                $("#lblKeyText").show();

                $('[id*=chkActive]').attr("onclick", "return false");

                $('[id*=lblPriorityLevel]').show();
                $('[id*=ddlPriorityLevel]').hide();

                $("#btnSave").hide();
                $("#btnCancelSave").hide();
                $("#btnEdit").show();
            }
            

        }



    </script>
    
    <form id="form1" runat="server">
    <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group">


            <li class="list-group-item">
                <label class="list-group-item-heading">Key Text</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPriorityTextId" runat="server" style="display:none;" ></asp:Label>   
                    <asp:Label ID="lblKeyText" runat="server" Text="KeyText" style="min-width:75%;"></asp:Label>
                    <asp:TextBox ID="txtKeyText" runat="server" placeholder="Enter Key Text" style="min-width:75%;display:none;"  onkeyup="isTextExists()"></asp:TextBox>
                    <br />
                    <asp:label runat="server" ID="Label1" Text="" ForeColor="Red"></asp:label>
                    
                  </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Priority Level</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblPriorityLevel" runat="server" Text="Label" style="min-width:75%;"></asp:Label>  
                    <asp:DropDownList ID="ddlPriorityLevel" AutoPostBack="false" runat="server" style="min-width:75%;display:none;"> 
                        <asp:ListItem Text="--- Please Select Level ---" Value="-1" />                    
                        <asp:ListItem Text="0" Value="0" />
                        <asp:ListItem Text="1" Value="1" />
                        <asp:ListItem Text="2" Value="2" />
                        <asp:ListItem Text="3" Value="3" />
                        <asp:ListItem Text="4" Value="4" />
                        <asp:ListItem Text="5" Value="5" />
                        <asp:ListItem Text="6" Value="6" />
                        <asp:ListItem Text="7" Value="7" />
                        <asp:ListItem Text="8" Value="8" />
                        <asp:ListItem Text="9" Value="9" />
                    </asp:DropDownList>
                </div>
            </li>
             
             <li class="list-group-item">
                <label class="list-group-item-heading"> Active </label>
                <div class="list-group-item-text">                    
                    <asp:CheckBox ID="chkActive" runat="server"  onClick="return false"/>                    
                </div>
            </li>      
            
            <li class="list-group-item">

                <div class="col-lg-12 col-md-12">
                      <button id="btnEdit" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit Key Text </button>
                    </div>
                <div class="col-lg-12 col-md-12">
                    <button id="btnSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="save(); return false;"><i class="fa fa-save"></i>   Save Changes</button>
                    <button id="btnCancelSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="cancelSave(); return false;"><i class="fa fa-times"></i>   Cancel</button>
                </div>

            </li>
        </ul>
        <audio src="../audio/Event-UpdateSuccess.mp3" id="updatePriorityTextAudio" style="display:none"></audio>
        <audio src="../audio/Event-UpdateFail.mp3" id="updatePriorityFailTextAudio" style="display:none"></audio>
        <audio src="../audio/Click-OK.mp3" id="updatePriorityOkTextAudio" style="display:none"></audio>
        <audio src="../audio/Click-Cancel.mp3" id="updatePriorityCancelTextAudio" style="display:none"></audio>
        <audio src="../audio/Event-ExceptionDisplay.mp3" id="priorityExceptionAudio" style="display:none"></audio>
    </div>
    </form>

    
    <script>
        function save() {
            event.preventDefault();
            var addFormData = {};
            addFormData.PriorityTextId = $('#lblPriorityTextId').text();
            addFormData.KeyText = $("#txtKeyText").val();
            addFormData.PriorityLevel = $("[id*=ddlPriorityLevel]").val();
            addFormData.Active = document.getElementById('chkActive').checked;

            $.ajax({
                type: "POST",
                url: "ShowPriorityItem.aspx/ShowPriorityItem",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    var audio = document.getElementById("updatePriorityTextAudio");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        setTimeout(function () {
                            alert(msg.d);
                            location.reload();
                        },500)
                    }
                    else {
                        alert(msg.d);
                        location.reload();
                    }

                },
                error: function (data, status, jqXHR) {
                    var audio = document.getElementById("updatePriorityFailTextAudio");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        setTimeout(function () {
                            var err = JSON.parse(data.responseText);
                            alert(err.Message);
                        }, 500)
                    } else {
                        var err = JSON.parse(data.responseText);
                        alert(err.Message);
                    }
                    
                }
            });
            return false;

        };

        function isTextExists() {
            var addFormData = {};
            var audio = document.getElementById("priorityExceptionAudio");

            addFormData.KeyText = $("#txtKeyText").val();

            $.ajax({
                type: "POST",
                url: "AddPriorityItem.aspx/IsTextAlreadyRegistered",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "1") {
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "Text already registered!!";
                            document.getElementById("addButton").style.display = "none";
                            $("#txtKeyText").focus();
                        }
                        else {
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "Text already registered!!";
                            document.getElementById("addButton").style.display = "none";
                            $("#txtKeyText").focus();
                        }

                    }
                    else if (msg.d == "0") {
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "";
                            document.getElementById("addButton").style.display = "block";
                        } else {
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "";
                            document.getElementById("addButton").style.display = "block";
                        }
                       
                    }
                    else {
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            alert(msg.d);
                        }
                        else {
                            alert(msg.d);
                        }
                    }
                },
                error: function (data, status, jqXHR) {
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        var err = JSON.parse(data.responseText); alert(err.Message);
                    }
                    else {
                        var err = JSON.parse(data.responseText); alert(err.Message);
                    }
                }
            });
            return false;

        };
    </script>
</body>
</html>