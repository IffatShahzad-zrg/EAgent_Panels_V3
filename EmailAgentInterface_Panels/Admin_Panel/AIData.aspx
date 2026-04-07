<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AIData.aspx.vb" Inherits="EmailAgentInterface_Panels.AIData" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master"%>





<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <link href="../css/GridviewPagination.css" rel="stylesheet" />

    <div class="row">
        <div class="col-md-4">
            <button id="btnAddToneModal" type="button" data-toggle="modal" data-target="#addToneModal" class="btn btn-default col-lg-12 button button4">
                Add New Tone
            </button>
            <br />
            <hr />
            <table style="float: right;">
                <tr>
                    <td>
                        <asp:TextBox ID="txtToneSearch" Placeholder="Search Tone" runat="server" Style="border-radius: 17px 21px; margin-right: 20px;"></asp:TextBox></td>

                    <td>
                        <asp:Button ID="btnSearchTone" runat="server" Text="Search Tone" OnClick="btnSearchTone_Click" /></td>
                </tr>
            </table>
            <br />
            <hr />
            <asp:GridView ID="gvTone" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="4"
                CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvTone_PageIndexChanging"
                OnRowEditing="gvTone_RowEditing" OnRowUpdating="gvTone_RowUpdating" OnRowCancelingEdit="gvTone_RowCancelingEdit" OnRowDataBound="gv_RowDataBound">
                <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial" />
                <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="3" />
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
                            <asp:Label ID="Id" runat="server" Text='<%#Eval("id") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tone">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Tone" runat="server" Text='<%#Eval("CustomerTone") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txt_Tone" runat="server" Text='<%#Eval("CustomerTone") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

            <div class="modal fade" id="addToneModal" role="dialog" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header" style="border-bottom: none;">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h2 class="modal-title">Add</h2>
                        </div>
                        <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                            <asp:TextBox runat="server" ID="txtAddTone" Style="width: 100%; border-color: #b8b30b; border-radius: 5px; resize: none">
                            </asp:TextBox>
                        </div>
                        <div class="modal-footer" style="border-top: none">
                            <%--<asp:Button OnClick="btnAddTone_Click" UseSubmitBehavior="false" runat="server" Style="border-radius: 5px;" CausesValidation="False" ID="btnAddTone" Text="Add" />--%>
                            <button type="submit" id="btnAddTone" runat="server" style="border-right:5px;">Add Tone</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <button id="btnAddTypeModal" type="button" data-toggle="modal" data-target="#addTypeModal" class="btn btn-default col-lg-12 button button4">
                Add New Type
            </button>
            <br />
            <hr />
            <table style="float: right;">
                <tr>
                    <td>
                        <asp:TextBox ID="txtTypeSearch" Placeholder="Search Type" runat="server" Style="border-radius: 17px 21px; margin-right: 20px;"></asp:TextBox></td>

                    <td>
                        <asp:Button ID="btnSearchType" runat="server" Text="Search Type" OnClick="btnSearchType_Click" /></td>
                </tr>
            </table>
            <br />
            <hr />
            <asp:GridView ID="gvType" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="4"
                CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvType_PageIndexChanging"
                OnRowEditing="gvType_RowEditing" OnRowUpdating="gvType_RowUpdating" OnRowCancelingEdit="gvType_RowCancelingEdit" OnRowDataBound="gv_RowDataBound">
                <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial" />
                <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="3" />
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
                            <asp:Label ID="Id" runat="server" Text='<%#Eval("id") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Type">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("EmailType") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txt_Type" runat="server" Text='<%#Eval("EmailType") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

            <div class="modal fade" id="addTypeModal" role="dialog" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header" style="border-bottom: none;">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h2 class="modal-title">Add</h2>
                        </div>
                        <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                            <asp:TextBox runat="server" ID="txtAddType" Style="width: 100%; border-color: #b8b30b; border-radius: 5px; resize: none">
                            </asp:TextBox>
                        </div>
                        <div class="modal-footer" style="border-top: none">
<%--                            <asp:Button OnClick="btnAddType_Click" UseSubmitBehavior="false" runat="server" Style="border-radius: 5px;" CausesValidation="False" ID="btnAddType" Text="Add" />--%>
                                <button type="button" runat="server" style="border-radius:5px;" id="btnAddType">Add Type</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <button id="btnAddFeelModal" type="button" data-toggle="modal" data-target="#addFeelModal" class="btn btn-default col-lg-12 button button4">
                Add New 
            </button>
            <br />
            <hr />
            <table style="float: right;">
                <tr>
                    <td>
                        <asp:TextBox ID="txtFeelSearch" Placeholder="Search Feel" runat="server" Style="border-radius: 17px 21px; margin-right: 20px;"></asp:TextBox></td>

                    <td>
                        <asp:Button ID="btnSearchFeel" runat="server" Text="Search Feel" OnClick="btnSearchFeel_Click" /></td>
                </tr>
            </table>
            <br />
            <hr />
            <asp:GridView ID="gvFeel" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="4"
                CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvFeel_PageIndexChanging"
                OnRowEditing="gvFeel_RowEditing" OnRowUpdating="gvFeel_RowUpdating" OnRowCancelingEdit="gvFeel_RowCancelingEdit" OnRowDataBound="gv_RowDataBound">
                <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial" />
                <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="3" />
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
                            <asp:Label ID="Id" runat="server" Text='<%#Eval("id") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Feel">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Feel" runat="server" Text='<%#Eval("CustomerEmotion") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txt_Feel" runat="server" Text='<%#Eval("CustomerEmotion") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

            <div class="modal fade" id="addFeelModal" role="dialog" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header" style="border-bottom: none;">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h2 class="modal-title">Add</h2>
                        </div>
                        <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                            <asp:TextBox runat="server" ID="txtAddFeel" Style="width: 100%; border-color: #b8b30b; border-radius: 5px; resize: none">
                            </asp:TextBox>
                        </div>
                        <div class="modal-footer" style="border-top: none">
<%--                            <asp:Button OnClick="btnAddFeel_Click" UseSubmitBehavior="false" runat="server" Style="border-radius: 5px;" CausesValidation="False" ID="btnAddFeel" Text="Add" />--%>
                                <button type="button" id="btnAddFeel" runat="server" style="border-radius:5px;" >Add Feel</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    
    <div class="row">
        <div class="col-md-12">
            <button id="btnAddPromptModal" type="button" data-toggle="modal" data-target="#addPromptModal" class="btn btn-default col-lg-12 button button4">
                Add New Prompt
            </button>
            <br />
            <hr />
            <table style="float: right;">
                <tr>
                    <td>
                        <asp:TextBox ID="txtPromptSearch" Placeholder="Search Prompt" runat="server" Style="border-radius: 17px 21px; margin-right: 20px;"></asp:TextBox></td>

                    <td>
                        <asp:Button ID="btnSearchPrompt" runat="server" Text="Search Prompt" OnClick="btnSearchPrompt_Click" /></td>
                </tr>
            </table>
            <br />
            <hr />
            <asp:GridView ID="gvPrompt" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="4"
                CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gvPrompt_PageIndexChanging"
                OnRowEditing="gvPrompt_RowEditing" OnRowUpdating="gvPrompt_RowUpdating" OnRowCancelingEdit="gvPrompt_RowCancelingEdit">
                <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial" />
                <PagerSettings Mode="Numeric" Position="Bottom" PageButtonCount="3" />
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
                    <asp:TemplateField HeaderText="Prompt Name">
                        <ItemTemplate>
                            <asp:Label ID="lbl_PromptName" runat="server" Text='<%#Eval("PromptName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Prompt Text">
                        <ItemTemplate>
                            <asp:Label ID="lbl_PromptText" runat="server" Text='<%#Eval("PromptText") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txt_PromptText" runat="server" Text='<%#Eval("PromptText") %>' Style="width: 100%;" TextMode="MultiLine" ></asp:TextBox>                          
                        </EditItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

            <div class="modal fade" id="addPromptModal" role="dialog" data-keyboard="false" data-backdrop="static">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header" style="border-bottom: none;">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h2 class="modal-title">Add</h2>
                        </div>
                        <div class="modal-body" style="padding-top: 30px; padding-bottom: 30px; padding-left: 20px; padding-right: 20px">
                            <ul class="list-group">
                        <li class="list-group-item">
                            <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Prompt Name</label>
                            <div class="list-group-item-text">
                                <asp:TextBox ID="txtPromptName" runat="server" placeholder="Enter Prompt Name" Style="width: 100%;"></asp:TextBox>                                
                            </div>
                        </li>

                        <li class="list-group-item">
                            <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Prompt Text</label>
                            <div class="list-group-item-text">
                                <asp:TextBox ID="txtPromptText" runat="server" placeholder="Enter Prompt Text" Style="width: 100%;" TextMode="MultiLine" ></asp:TextBox>
                            </div>
                        </li>
                                </ul>
                        </div>
                        <div class="modal-footer" style="border-top: none">
<%--                            <asp:Button OnClick="btnAddPrompt_Click" UseSubmitBehavior="false" runat="server" Style="border-radius: 5px;" CausesValidation="False" ID="btnAddPrompt" Text="Add" />--%>
                        <button type="button" runat="server" id="btnAddPrompt" style="border-radius: 5px;">Add Prompt</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
       <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
            <script src="../scripts/audio-control.js"></script>


<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.3.1/js/bootstrap.min.js"></script>

    <script>
        var successAudio = document.getElementById("clickSuccess");
        var failAudio = document.getElementById("clickFail");
        var addAudio = document.getElementById("clickOk");

        $("#btnAddTypeModal").click(function () {
            if (addAudio && localStorage.getItem("audioEnabled") !== "false") {
                addAudio.volume = 0.5;
                addAudio.play();
            }
        })

        $("#btnAddToneModal").click(function () {
            if (addAudio && localStorage.getItem("audioEnabled") !== "false") {
                addAudio.volume = 0.5;
                addAudio.play();
            }
        })

        $("#btnAddFeelModal").click(function () {
            if (addAudio && localStorage.getItem("audioEnabled") !== "false") {
                addAudio.volume = 0.5;
                addAudio.play();
            }
        })

        $("#btnAddPromptModal").click(function () {
            if (addAudio && localStorage.getItem("audioEnabled") !== "false") {
                addAudio.volume = 0.5;
                addAudio.play();
            }
        })


        $(document).ready(function () {
            $("#<%= btnAddType.ClientID %>").click(function (event) {
               
                event.preventDefault();
                var emailTypeValue = $("#<%= txtAddType.ClientID %>").val();

                if (emailTypeValue === "") {
                    if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                        failAudio.volume = 0.5;
                        failAudio.play();
                        setTimeout(function () {
                            alert("Please Add Email Type");
                            $("#<%= txtAddType.ClientID%>").val("");
                            return false;
                        }, 500)
                    } else {
                        alert("Please Add Email Type");
                        $("#<%= txtAddType.ClientID%>").val("");
                        return false;
                    }
                    
                }

                $.ajax({
                    url: "AIData.aspx/CheckEmailType",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify({ emailTypeValue: emailTypeValue }),
                    dataType: "json",
                    success: function (response) {
                        if (response.d) {
                            if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                                failAudio.volume = 0.5;
                                failAudio.play();
                                setTimeout(function () {
                                    alert("Email Type Already Exists");
                                    return false;
                                }, 500)
                            }
                            else {
                                alert("Email Type Already Exists");
                                return false;
                            }
                        } else {
                            $.ajax({
                                url: "AIData.aspx/AddEmailType",
                                type: "POST",
                                contentType: "application/json; charset= utf-8",
                                data: JSON.stringify({ emailTypeValue: emailTypeValue }),
                                dataType: "json",
                                success: function (response) {
                                    if (response.d) {
                                        if (successAudio && localStorage.getItem("audioEnabled") !== "false") {
                                            successAudio.volume = 0.5;
                                            successAudio.play();
                                            setTimeout(function () {
                                                alert("Email Type Inserted");
                                                $("#<%= txtAddType.ClientID %>").val("");
                                                $("#addTypeModal").removeClass('show').hide();
                                                $(".modal-backdrop").remove();
                                                location.reload();
                                            })
                                        } else {
                                            alert("Email Type Inserted");
                                            $("#<%= txtAddType.ClientID %>").val("");
                                            $("#addTypeModal").removeClass('show').hide();
                                            $(".modal-backdrop").remove();
                                            location.reload();
                                        }
                                        
                                    }
                                }
                            });
                        }
                    },
                    error: function (xhr, status, error) {
                        var exceptionAudio = document.getElementById("clickException");
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.volume = 0.5;
                            exceptionAudio.play();
                            console.error("Error:", error);
                        } else {
                            console.error("Error:", error);
                        }
                    }
                });
                return false
            });
        });

        $(document).ready(function () {
            $("#<%= btnAddTone.ClientID%>").click(function (event) {
                
                event.preventDefault();
                var emailToneValue = $("#<%= txtAddTone.ClientID%>").val();

                if (emailToneValue === "") {
                    if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                        failAudio.volume = 0.5;
                        failAudio.play();
                        setTimeout(function () {
                            alert("Please Enter the Email Tone");
                            $("#<%= txtAddTone.ClientID%>").val("");
                            return false
                        }, 500)
                    }
                    else {
                        alert("Please Enter the Email Tone");
                        $("#<%= txtAddTone.ClientID%>").val("");
                        return false
                    }
                }
                $.ajax({
                    url: "AIData.aspx/CheckEmailTone",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify({ emailToneValue: emailToneValue }),
                    dataType: "json",
                    success: function (response) {
                        if (response.d) {
                            if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                                failAudio.volume = 0.5;
                                failAudio.play();
                                setTimeout(function () {
                                    alert("Email Tone Already Exist");
                                }, 500)
                            } else {
                                alert("Email Tone Already Exist");
                            }
                        }
                        else {
                            $.ajax({
                                url: "AIData.aspx/AddTone",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                data: JSON.stringify({ emailToneValue: emailToneValue }),
                                dataType: "json",
                                success: function (response) {
                                    if (response.d) {
                                        if (successAudio && localStorage.getItem("audioEnabled") !== "false") {
                                            successAudio.volume = 0.5;
                                            successAudio.play();
                                            setTimeout(function () {
                                                alert("Email Tone Inserted");
                                                $("#<%= txtAddTone.ClientID %>").val("");
                                                $("#addToneModal").removeClass('show').hide();
                                                $(".modal-backdrop").remove();
                                                location.reload();
                                            }, 500)
                                        } else {
                                            alert("Email Tone Inserted");
                                            $("#<%= txtAddTone.ClientID %>").val("");
                                            $("#addToneModal").removeClass('show').hide();
                                            $(".modal-backdrop").remove();
                                            location.reload();
                                        }
                                        
                                    }
                                }
                            })
                        }
                    },
                    error: function (xhr, status, error) {
                        var exceptionAudio = document.getElementById("clickException");
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.volume = 0.5;
                            exceptionAudio.play();
                            console.error("Error:", error);
                        } else {
                            console.error("Error:", error);
                        }
                    }
                });
                return false

            });
        });

        $(document).ready(function () {
            $("#<%= btnAddFeel.ClientID%>").click(function (event) {
                
                event.preventDefault();

                var emailfeelvalue = $("#<%= txtAddFeel.ClientID%>").val();

                if (emailfeelvalue === "") {
                    if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                        failAudio.volume = 0.5;
                        failAudio.play();
                        setTimeout(function () {
                            alert("Please Enter Email Feel");
                            $("#<%= txtAddFeel.ClientID%>").val("");
                            return false
                        },500)
                    } else {
                        alert("Please Enter Email Feel");
                        $("#<%= txtAddFeel.ClientID%>").val("");
                        return false
                    }
                    
                }

                $.ajax({
                    url: "AIData.aspx/CheckEmailFeel",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify({ emailfeelvalue: emailfeelvalue }),
                    dataType: "json",
                    success: function (response) {
                        if (response.d) {
                            if (failAudio && localStorage.getItem("audioEnabled") !== false) {
                                failAudio.volume = 0.5;
                                failAudio.play();
                                alert("Email Feel Already Exist");
                            } else {
                                alert("Email Feel Already Exist");
                            }
                        }
                        else {
                            $.ajax({
                                url: "AIData.aspx/AddFeel",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                data: JSON.stringify({ emailfeelvalue: emailfeelvalue }),
                                dataType: "json",
                                success: function (response) {
                                    if (response.d) {
                                        if (successAudio && localStorage.getItem("audioEnabled") !== false) {
                                            successAudio.volume = 0.5;
                                            successAudio.play();
                                            setTimeout(function () {
                                                alert("Email Feel Inserted");
                                                $("<%= txtAddFeel.ClientID%>").val("");
                                                $("#addFeelModal").removeClass('show').hide();
                                                $(".modal-backdrop").remove();
                                                location.reload();
                                            }, 500)
                                        } else {
                                            alert("Email Feel Inserted");
                                            $("<%= txtAddFeel.ClientID%>").val("");
                                            $("#addFeelModal").removeClass('show').hide();
                                            $(".modal-backdrop").remove();
                                            location.reload();
                                        }
                                        
                                    }
                                }
                            });
                        }
                    },
                    error: function (xhr, status, error) {
                        var exceptionAudio = document.getElementById("clickException");
                        if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                            exceptionAudio.volume = 0.5;
                            exceptionAudio.play();
                            console.error("Error:", error);
                        } else {
                            console.error("Error:", error);
                        }
                    }
                });
                return false
            });
        });


        $(document).ready(function () {
            $("#<%= btnAddPrompt.ClientID%>").click(function (event) {
                
                event.preventDefault();
                var promptName = $("#<%= txtPromptName.ClientID%>").val();
                var promptText = $("#<%= txtPromptText.ClientID%>").val();

                if (promptName == "") {
                    if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                        failAudio.volume = 0.5;
                        failAudio.play();
                        alert("Please Enter Prompt Name");
                    }
                }
                else if (promptText == "") {
                    if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                        failAudio.volume = 0.5;
                        failAudio.play();
                        alert("Please Enter Prompt Text");
                    }
                }
                else {
                    $.ajax({
                        url: "AIData.aspx/CheckPromptName",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        data: JSON.stringify({ promptName: promptName }),
                        dataType: "json",
                        success: function (response) {
                            if (response.d) {
                                if (failAudio && localStorage.getItem("audioEnabled") !== "false") {
                                    failAudio.volume = 0.5;
                                    failAudio.play();
                                    alert("Prompt Name Already Exists");
                                    return false
                                }
                                else {
                                    alert("Prompt Name Already Exists");
                                    return false }
                            }
                            else {
                                $.ajax({
                                    url: "AIData.aspx/AddPrompts",
                                    type: "POST",
                                    contentType: "application/json; charset=utf-8",
                                    data: JSON.stringify({ promptName: promptName, promptText: promptText }),
                                    dataType: "json",
                                    success: function (response) {
                                        if (response.d) {
                                            if (successAudio && localStorage.getItem("audioEnabled") !== "false") {
                                                successAudio.volume = 0.5;
                                                successAudio.play();
                                                setTimeout(function () {
                                                    alert("AI Prompt Inserted");
                                                    $("#<%= txtPromptName.ClientID%>").val("");
                                                    $("#<%= txtPromptText.ClientID%>").val("");
                                                    $("#addPromptModal").removeClass('show').hide();
                                                    $(".modal-backdrop").remove();
                                                    location.reload();
                                                }, 500)
                                            } else {
                                                alert("AI Prompt Inserted");
                                                $("#<%= txtPromptName.ClientID%>").val("");
                                                $("#<%= txtPromptText.ClientID%>").val("");
                                                $("#addPromptModal").removeClass('show').hide();
                                                $(".modal-backdrop").remove();
                                                location.reload();
                                            }
                                            
                                    }
                                }
                            })
                             }
                         },
                        error: function (xhr, status, error) {
                            var exceptionAudio = document.getElementById("clickException");
                            if (exceptionAudio && localStorage.getItem("audioEnabled") !== "false") {
                                exceptionAudio.volume = 0.5;
                                exceptionAudio.play();
                                console.error("Error:", error);
                            } else {
                                console.error("Error:", error);
                            }
                        }
                     });
                
                }
                return false
            });
        })


    </script>

</asp:Content>