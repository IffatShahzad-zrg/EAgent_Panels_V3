<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" CodeBehind="Groups.aspx.vb" Inherits="EmailAgentInterface_Panels.Groups" %>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="server">
     <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
          <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <button id="btnAdd" type="button" data-toggle="modal" data-target="#addModal" class="btn">Add Group</button>
    <br />
    <hr /> 

       <asp:GridView ID="gv" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="20"
    CssClass="table table-bordered table-hover table-responsive" 
    OnPageIndexChanging="gv_PageIndexChanging"
    OnRowEditing="gv_RowEditing" 
    OnRowUpdating="gv_RowUpdating" 
    OnRowCancelingEdit="gv_RowCancelingEdit" 
    OnRowDataBound="gv_RowDataBound">

    <HeaderStyle CssClass="table" Font-Names="Arial" />
    <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="4" />
    <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100" />

    <Columns>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit"><i class="fa fa-pencil"></i></asp:LinkButton>
            </ItemTemplate>
                        <EditItemTemplate>
                    <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update"><i class="fa fa-save"></i></asp:LinkButton>
                    <asp:LinkButton ID="btnCancel" runat="server" CommandName="Cancel">&nbsp;&nbsp;&nbsp;<i class="fa fa-remove"></i></asp:LinkButton>
                </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField>
            <ItemTemplate>
                <asp:Label ID="GroupId" runat="server" Text='<%# Eval("GroupId") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Group">
            <ItemTemplate>
                <asp:Label ID="GroupName" runat="server" Text='<%# Eval("GroupName") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Description">
            <ItemTemplate>
                <asp:Label ID="lbl_Description" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                <asp:Textbox ID="txt_Description" style="width:100%;" runat="server" Text='<%# Eval("Description") %>'></asp:Textbox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="DefaultGroup">
            <ItemTemplate>
                <asp:Label ID="lblDefaultGroup" runat="server" Text='<%# Eval("DefaultGroupname") %>'></asp:Label>
            </ItemTemplate>
            
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Active">
            <ItemTemplate>
                <asp:CheckBox ID="chkActive" runat="server" Enabled="false" Checked='<%# Eval("Status") %>' /> 
            </ItemTemplate>
            <EditItemTemplate>
                <asp:CheckBox ID="chk_Active" runat="server" Checked='<%# Eval("Status") %>' /> 
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>




    <%--Add Group Modal--%>
        <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">× </button>
                    <h4 class="modal-title">Add</h4>
                </div>
                <div class="modal-body" id="addModalDiv">
                    <ul class="list-group">
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Group</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtGroupName" runat="server" placeholder="Enter Group Name" style="width:100%;"></asp:TextBox>
                   
                </div>
            </li>

             <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Description</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="REVDescription" runat="server" placeholder="Description" style="width:100%;"></asp:TextBox>
                   
                </div>
            </li>
  
                 <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Default Group</label>
                <div class="list-group-item-text">
                    <asp:DropDownList ID="ddlDefaultGroup" AutoPostBack="false" runat="server">                        
                       
                    </asp:DropDownList>
                </div>
            </li>   
         </ul>
                </div>
                 <div class="modal-footer" style="border-top: none">
<%--                <asp:Button OnClick="btnAddGroup_Click" UseSubmitBehavior="false" runat="server" Style="border-radius: 5px;" CausesValidation="False" ID="btnAddGroup" Text="Add" />--%>
                    <button type="button" runat="server" id="AddBtn" class="AddBtn">Add Groups</button>
                </div>
            </div>
        </div>
    </div>
    <audio id="loginSuccessAudio" preload="auto" style="display:none">
                                <source src="../audio/Event-LoggedIn.mp3" type="audio/mpeg" />
                            </audio>
     <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.3.1/js/bootstrap.min.js"></script>
    <script src="../scripts/audio-control.js"></script>

    <script>

        $(document).ready(function () {
            <%--window.addEventListener("load", function () {

                var shouldPlay = '<%= Session("PlayLoginSound") %>';

                if (shouldPlay === "True") {
                    var audio = document.getElementById("loginSuccessAudio");
                    if (audio) {
                        audio.play().catch(function (e) {
                            console.log("Audio blocked:", e);
                        });
                    }

                    <% Session("PlayLoginSound") = Nothing %>
                }
            });--%>
            var shouldPlay = '<%= If(Session("PlayLoginSuccess") IsNot Nothing AndAlso Session("PlayLoginSuccess") = True, "true", "false") %>';

            if (shouldPlay === "true") {
                if (typeof playAudio === "function") {
                    playAudio("loginSuccessAudio");
                } else {
                    console.error("playAudio not loaded");
                }

                <% Session("PlayLoginSuccess") = Nothing %>
            }

            $("#btnAdd").click(function () {
                var audio = document.getElementById("clickOk");
                if (audio && localStorage.getItem("audioEnabled") !== "false") {
                    audio.volume = 0.5;
                    audio.play();
                }
            })

            $("#<%= AddBtn.ClientID%>").click(function () {
                var validationAudio = document.getElementById("clickFail");
                var groupName = $("#<%= txtGroupName.ClientID%>").val();
                var groupDescription = $("#<%= REVDescription.ClientID%>").val();
                var defaultGroup = $("#<%= ddlDefaultGroup.ClientID%>").val();

                if (groupName == "") {
                    if (validationAudio && localStorage.getItem("audioEnabled") !== "false") {
                        validationAudio.volume = 0.5;
                        validationAudio.play();
                        setTimeout(function () {
                            alert("Please Enter Group Name");
                        }, 500)
                    } else {
                        alert("Please Enter Group Name");
                    }
                    
                }
                else if (groupDescription == "") {
                    if (validationAudio && localStorage.getItem("audioEnabled") !== "false") {
                        validationAudio.volume = 0.5;
                        validationAudio.play();
                        setTimeout(function () {
                            alert("Please Enter Group Description");
                        }, 500)
                    } else {
                        alert("Please Enter Group Description");
                    }
                }
                else if (defaultGroup == "0") {
                    if (validationAudio && localStorage.getItem("audioEnabled") !== "false") {
                        validationAudio.volume = 0.5;
                        validationAudio.play();
                        setTimeout(function () {
                            alert("Please Select Default Group");
                        }, 500)
                    } else {
                        alert("Please Select Default Group");
                    }
                }
                else {
                    $.ajax({
                        url: "Groups.aspx/CheckExistGroup",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        data: JSON.stringify({ groupName: groupName }),
                        dataType: "json",
                        success: function (response) {
                            if (response.d) {
                                alert("Group Name Already Exist");
                            }
                            else {
                                $.ajax({
                                    url: "Groups.aspx/AddGroups",
                                    type: "POST",
                                    contentType: "application/json; charset=utf-8",
                                    data: JSON.stringify({ groupName: groupName, groupDescription: groupDescription, defaultGroup: defaultGroup }),
                                    dataType: "json",
                                    success: function (response) {
                                        var successAudio = document.getElementById("clickSuccess");
                                        if (response.d) {
                                            if (successAudio && localStorage.getItem("audioEnabled") !== "false") {
                                                successAudio.volume = 0.5;
                                                successAudio.play();
                                                setTimeout(function () {
                                                    alert("Group Inserted");
                                                    $("#<%= txtGroupName.ClientID%>").val("");
                                                    $("#<%= REVDescription.ClientID%>").val("");
                                                    $("#<%= ddlDefaultGroup.ClientID%>").val("0");
                                                    $("#addModal").removeClass('show').hide();
                                                    $(".modal-backdrop").remove();
                                                    location.reload();
                                                }, 500)
                                            } else {
                                                alert("Group Inserted");
                                                $("#<%= txtGroupName.ClientID%>").val("");
                                                $("#<%= REVDescription.ClientID%>").val("");
                                                $("#<%= ddlDefaultGroup.ClientID%>").val("0");
                                                $("#addModal").removeClass('show').hide();
                                                $(".modal-backdrop").remove();
                                                location.reload();
                                            }
                                            
                                        }
                                    }
                                });
                            }
                        }
                    });
                }


            });
        })
    </script>

</asp:Content>
