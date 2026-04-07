<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ManagePriorities.aspx.vb" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master" Inherits="EmailAgentInterface_Panels.ManagePriorities" %>

<asp:Content ID="contentLocal" ContentPlaceHolderID="cphLocalScripts" Runat="Server">
    </asp:Content>



<asp:Content ID="contentBreadCrumbs" ContentPlaceHolderID="cphBreadCrumbs" Runat="Server">
        <div class="breadcrumbs ace-save-state">
            <ul class="breadcrumb">
                <li>
                    <i class="menu-icon fa fa-tag"></i>
                    <asp:Label ID="lblAppTitle" runat="server"></asp:Label>
                </li>
                 <li>
                    Manage Mailboxes ( Mailbox: <label runat="server" id="lblMailbox" /> , Channel: <label runat="server" id="lblChannel" />)
                </li>
                <li>
                    Manage Priorities
                </li>
            </ul>
            <small style="float:right;vertical-align:middle;">Last Refresh:&nbsp;<span class="text-success" style="font-weight: 500; " id="Refreshtime" runat="server">00/00/0000 00:00:00</span></small>
        </div>
</asp:Content>

<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />
    <script>

        function btnViewClick(priorityTextId) {

            var audio = document.getElementById('clickOk');

            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    var url = "ShowPriorityItem.aspx?priorityTextId=" + priorityTextId;
                    $("#viewModalDiv").load(url, function () {

                    })
                }, 500)
            }
            else {
                var url = "ShowPriorityItem.aspx?priorityTextId=" + priorityTextId;
                $("#viewModalDiv").load(url, function () {

                })
            }

                   
        }

        function addButtonClick() {
             
            event.preventDefault();
            if ($("#<%= txtKeyText.ClientID %>").val() != "" && $("#ddlPriorityLevel option:selected").text() != "--- Please Select Level ---") {
                
                var addFormData = {};
                addFormData.KeyText = $("#<%= txtKeyText.ClientID %>").val();
                addFormData.PriorityLevel = $("[id*=ddlPriorityLevel] option:selected").val();
                addFormData.Active = document.getElementById('<%= chkActive.ClientID %>').checked;
                addFormData.Mailboxid = document.getElementById('<%= hdnMailboxId.ClientID%>').value;
                var audio = document.getElementById('clickPostingSuccessful');

                $.ajax({
                    type: "POST",
                    url: "ManagePriorities.aspx/AddPriorityItem",
                    data: JSON.stringify(addFormData),
                    contentType: "application/json; charset=utf-8",
                    
                    dataType: "json",
                    success: function (msg) {
                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                            audio.volume = 0.5;
                            audio.play();
                            setTimeout(function () {
                                alert(msg.d);
                                location.href = "ManagePriorities.aspx?mailboxId=" + document.getElementById('<%= hdnMailboxId.ClientID%>').value;
                            }, 500)
                        }
                        else {
                            alert(msg.d);
                            location.href = "ManagePriorities.aspx?mailboxId=" + document.getElementById('<%= hdnMailboxId.ClientID%>').value;
                        }

                        
                    },
                    error: function (data, status, jqXHR) {
                        var exceptionAudio = document.getElementById("clickException");
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.play();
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
            }
            else {
                var exceptionAudio = document.getElementById("clickException");

                if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                    exceptionAudio.volume = 0.5;
                    exceptionAudio.play();
                    setTimeout(function () {
                        alert("Please enter all required fields (*) to add priority text.");
                    }, 500)
                } else {
                    alert("Please enter all required fields (*) to add priority text.");
                }
                
            }
        };

        function isTextExists() {
            var addFormData = {};
            var exceptionAudio = document.getElementById("clickException");
            addFormData.KeyText = $("#<%= txtKeyText.ClientID %>").val();

            $.ajax({
                type: "POST",
                url: "ManagePriorities.aspx/IsAlreadyRegistered",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "1") {
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.volume = 0.5;
                            exceptionAudio.play();
                            document.getElementById('<%=Label1.ClientID %>').innerHTML = "Text already registered!!";
                            document.getElementById("addButton").style.display = "none";
                            $("#<%= txtKeyText.ClientID %>").focus();
                        }
                        else {
                            document.getElementById('<%=Label1.ClientID %>').innerHTML = "Text already registered!!";
                            document.getElementById("addButton").style.display = "none";                        
                            $("#<%= txtKeyText.ClientID %>").focus();
                        }
                        
                    }
                    else if (msg.d == "0") {
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.volume = 0.5;
                            exceptionAudio.play();
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "";
                            document.getElementById("addButton").style.display = "block";
                        }
                        else {
                            document.getElementById('<%= label1.ClientID %>').innerHTML = "";
                            document.getElementById("addButton").style.display = "block";
                        }
                       
                    }
                    else {
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.volume = 0.5;
                            exceptionAudio.play();
                            alert(msg.d);
                        } else {
                            alert(msg.d);
                        }
                        
                    }
                },
                error: function (data, status, jqXHR) {
                    if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                        exceptionAudio.volume = 0.5;
                        exceptionAudio.play();
                        var err = JSON.parse(data.responseText);
                        alert(err.Message);
                    } else {
                        var err = JSON.parse(data.responseText);
                        alert(err.Message);
                    }
                   
                }
            });
            return false;

        };

        function editData() {
            event.preventDefault();

            document.getElementById('<%= txtSend.ClientID %>').removeAttribute('readonly');
            document.getElementById('<%= txtIgnore.ClientID %>').removeAttribute('readonly');
            document.getElementById('saveButton').style.display = "block";
            document.getElementById('editButton').style.display = "none";
        }

        function saveData(event) {
            if (event) event.preventDefault();

            $.ajax({
                type: "POST",
                url: "ManagePriorities.aspx/SaveMailboxData",
                data: JSON.stringify({
                    SendPriorityEmailsTo: $("#<%= txtSend.ClientID %>").val(),
                    IgnoreAddressesForPriority: $("#<%= txtIgnore.ClientID %>").val(),
                    MailboxId: $("#<%= hdnMailboxId.ClientID %>").val()
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var audio = document.getElementById('clickPostingSuccessful');
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        setTimeout(function () {
                            alert(msg.d);
                            location.reload();
                        }, 500)
                    }
                    else {
                        alert(msg.d);
                        location.reload();
                    }
                    
                },
                error: function (xhr) {
                    var exceptionAudio = document.getElementById("clickException");
                    if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                        exceptionAudio.volume = 0.5;
                        exceptionAudio.play();
                        setTimeout(function () {
                            console.log(xhr.responseText);
                            alert("Error while saving data");
                        }, 500)
                    } else {
                        console.log(xhr.responseText);
                        alert("Error while saving data");
                    }
                    
                }
            });

            return false;
        }


           <%-- function saveData() {
                 event.preventDefault();
           
                    var addFormData = {};
                    addFormData.SendPriorityEmailsTo = $("#<%= txtSend.ClientID %>").val();
                    addFormData.IgnoreAddressesForPriority = $("#<%= txtIgnore.ClientID %>").val();
                    addFormData.MailboxId = document.getElementById('<%= hdnMailboxId.ClientID%>').value;
               
                    $.ajax({
                        type: "POST",
                        url: "ManagePriorities.aspx/SaveMailboxData",
                        data: JSON.stringify(addFormData),
                        contentType: "application/json; charset=utf-8",
                   
                        dataType: "json",
                        success: function (msg) {                        
                        
                                alert(msg.d);                         
                                location.reload();
                        
                        },
                        error: function (data, status, jqXHR) { var err = JSON.parse(data.responseText); alert(err.Message); }
                    });
                    return false;
            }--%>
    </script>
    <input type="hidden" id="hdnMailboxId" runat="server" />
    <button id="btnAdd" type="button" data-toggle="modal" data-target="#addModal" style="border:thin solid white; width:49%;"  class="btn btn-default col-lg-6 button button4">Add New Key Text</button>
    <button id="btnManageAddresses" type="button" data-toggle="modal" data-target="#manageModal" style="border:thin solid white; width:50%;"  class="btn btn-default col-lg-6 button button4">Manage Priority Related Addresses</button>
        <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
        <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
        <audio src="../audio/Event-UpdateSuccess.mp3" id="clickPostingSuccessful" style="display:none"></audio>

    <br />
          <%--<button id="btnAddPriorityText" type="button" style="border:thin solid white; width:49%;" data-toggle="modal" data-target="#addModal" onclick="btnAddClick()"
                  class="btn btn-default col-lg-6 button button4">
                Add New Key Text
            </button>
                                                                     
    
            <button id="btnManagePriorityEmails" type="button"  style="border:thin solid white;width:50%;" data-toggle="modal" data-target="#manageModal" onclick="btnManageClick()"
                    class="btn btn-default col-lg-6 button button4">
                Manage Priority Related Addresses
            </button>--%>
              <hr />
    
    <asp:GridView ID="gvPriorityText" AutoGenerateColumns="false" AllowPaging="true"  runat="server" PageSize="20" AllowSorting="true" OnSorting="gvPriorityText_Sorting"
         CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvPriorityText_PageIndexChanging">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial"  />
         <pagersettings mode="Numeric" position="Bottom" pagebuttoncount="4" />
        <PagerStyle HorizontalAlign="Center" CssClass="cssPager" Width="100"/>

        <Columns>
           <asp:TemplateField>
               <HeaderTemplate>View</HeaderTemplate>
                <ItemTemplate>                    
                    <a id="btnViewModal" data-toggle="modal" data-target="#viewModal" onclick='btnViewClick(<%#Eval("PriorityTextId")%>);'
                                       href="#" title="View Priority Text Details">
                                        <i class="fa fa-eye text-primary"></i>
                                    </a>
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="KeyText" HeaderText="Key Text" SortExpression="KeyText"/>
            <asp:BoundField DataField="PriorityLevel" HeaderText="Priority Level" SortExpression="PriorityLevel" />
            <asp:BoundField DataField="Status" HeaderText="Status" /> 
        </Columns>
    </asp:GridView>

    <%--PriorityText detail view modal starts--%>             
            <div class="modal fade" tabindex="-1" id="viewModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Priority Text Details</h4>
                        </div>
                        <div class="modal-body" id="viewModalDiv">                      

                        </div>
                       
                    </div>
                </div>
            </div>
            <%--PriorityText detail view modal closes--%> 

    <%--add PriorityText modal starts --%>
            <div class="modal fade" tabindex="-1" id="addModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Add Priority Text</h4>
                        </div>
                        <div class="modal-body" id="addModalDiv">
                            <ul class="list-group">
           
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Key Text</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtKeyText" runat="server" placeholder="Enter Key Text" style="min-width:75%;"  onkeyup="isTextExists()"></asp:TextBox>
                    <br />
                    <asp:label runat="server" ID="Label1" Text="" ForeColor="Red"></asp:label>
                  
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Priority Level</label>
                <div class="list-group-item-text">
                    <asp:DropDownList ID="ddlPriorityLevel" AutoPostBack="false" runat="server"> 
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
                    <asp:CheckBox ID="chkActive" runat="server"/>                                        
                </div>
            </li>            
           
            <li>
                <hr />
                <button id="addButton" type="submit"   class="btn" onclick="addButtonClick();"><i class="fa fa-pencil"></i> Add Priority Text</button>
            </li>
        </ul>
                        </div>
                      
                    </div>
                </div>
            </div>
            

                   <div class="modal fade" tabindex="-1" id="manageModal" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal"> × </button>
                            <h4 class="modal-title">Manage Addresses</h4>
                        </div>
                        <div class="modal-body" id="ManageModalDiv">
                            <ul class="list-group">
           
            <li class="list-group-item">
                <label class="list-group-item-heading"> Send Priority Email To Addresses</label>
                <div class="list-group-item-text">
                    
                    <asp:TextBox ID="txtSend" runat="server" placeholder="Enter Address" style="min-width:75%;" ReadOnly="true" ></asp:TextBox>
                  
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Ignore Addresses For Priority</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="txtIgnore" runat="server" placeholder="Enter Address" style="min-width:75%;" ReadOnly="true" ></asp:TextBox>
                  
                </div>
            </li>
          
            <li>
                <hr />
                <button id="editButton" class="btn" onclick="editData();"><i class="fa fa-pencil"></i> Edit Data</button>
                <button id="saveButton" type="submit" style="display:none;" class="btn" onclick="saveData();"><i class="fa fa-save"></i> Save Data</button>
            </li>
        </ul>
                        </div>
                       
                    </div>
                </div>
            </div>   
</asp:Content>
