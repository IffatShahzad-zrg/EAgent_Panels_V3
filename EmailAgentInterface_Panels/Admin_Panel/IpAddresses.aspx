<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="IpAddresses.aspx.vb" MasterPageFile="~/Admin_Panel/AdminMasterPage.Master" Inherits="EmailAgentInterface_Panels.IpAddresses" %>


<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" runat="server">
          <link href="../css/GridviewPagination.css" rel="stylesheet" />
         <audio src="../audio/Click-OK.mp3" id="clickOk" style="display:none"></audio>
    <audio src="../audio/Event-UpdateSuccess.mp3" id="clickSuccess" style="display:none"></audio>
    <audio src="../audio/Event-UpdateFail.mp3" id="clickFail" style="display:none"></audio>
    <audio src="../audio/Event-ExceptionDisplay.mp3" id="clickException" style="display:none"></audio>
    <audio src="../audio/Click-Cancel.mp3" id="clickCancel" style="display:none"></audio>
    <audio src="../audio/Click-Tab.mp3" id="clickTab" style="display:none"></audio>
    <button id="btnAdd" type="button" data-toggle="modal" data-target="#addModal" class="btn btn-default button button4">Add New Ip Address</button>
    <br />
    <hr /> 
     <table  style="float:right;"><tr><td><asp:TextBox ID="txtIpAddress" Placeholder="Search" runat="server" style=" border-radius:17px 21px; margin-right:20px;"></asp:TextBox></td>
         
    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/></td>
         </tr>
         </table>
    <br />
          <hr/>
         <asp:GridView ID="gv" AutoGenerateColumns="false" AllowPaging="true" runat="server" PageSize="20"
        CssClass="table  table-bordered table-hover table-responsive" OnPageIndexChanging="gv_PageIndexChanging"
        OnRowEditing="gv_RowEditing" OnRowUpdating="gv_RowUpdating" OnRowCancelingEdit="gv_RowCancelingEdit" OnRowDataBound="gv_RowDataBound">
        <HeaderStyle CssClass="table table-bordered table-hover" Font-Names="Arial" />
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
            <asp:TemplateField HeaderText="IpId" Visible="false">
                <ItemTemplate>
                    <asp:Label ID="ipId" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Ip Address">
            <ItemTemplate>
                <asp:Label ID="ipAdress" runat="server" Text='<%#Eval("IpAddress") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtipAddress" runat="server" Text='<%# Eval("IpAddress") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        </Columns>
    </asp:GridView>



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
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span>IP Address</label>
                <div class="list-group-item-text">
                    <asp:TextBox ID="IpAddress" runat="server" placeholder="Enter IP Addess" style="width:100%;"></asp:TextBox>
                </div>
            </li>
        </ul>
                </div>
                 <div class="modal-footer" style="border-top: none">
                     <button type="button" runat="server" id="btnAddIp"  class="AddBtn">Add IP Address</button>
                </div>
            </div>
        </div>
    </div>

      <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.3.1/js/bootstrap.min.js"></script>
          <script src="../scripts/audio-control.js"></script>

      <script>
          $("#btnAdd").click(function () {
              var audio = document.getElementById("clickOk");
              if (audio && localStorage.getItem("audioEnabled") !== "false") {
                    audio.volume = 0.5;
                  audio.play();
              }
          })


        $(document).ready(function () {
            $("#<%= btnAddIp.ClientID%>").click(function () {
                var ipAddress = $("#<%= IpAddress.ClientID%>").val();

                if (ipAddress == "") {
                    var audio = document.getElementById("clickFail");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        alert("Please Enter the IpAddress");
                        return
                    } else {
                        alert("Please Enter the IpAddress");
                        return
                    }
                    
                }
                $.ajax({
                    url: "IpAddresses.aspx/CheckExistIp",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify({ ipAddress: ipAddress }),
                    dataType: "json",
                    success: function (response) {
                        if (response.d) {
                            var audio = document.getElementById("clickFail");
                            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                                audio.volume = 0.5;
                                audio.play();
                                alert("Ip Already Registered");

                            } else {
                                alert("Ip Already Registered");

                            }
                        }
                        else {
                            $.ajax({
                                url: "IpAddresses.aspx/AddIpAddresses",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                data: JSON.stringify({ ipAddress: ipAddress }),
                                dataType: "json",
                                success: function (response) {
                                    if (response.d) {
                                        var audio = document.getElementById("clickSuccess");
                                        if (audio && localStorage.getItem("audioEnabled") !== "false") {
                                            audio.volume = 0.5;
                                            audio.play();
                                            setTimeout(function () {
                                                alert("Ip Address Inserted");
                                                $("#<%= IpAddress.ClientID%>").val("");
                                                $("#addModal").removeClass('show').hide();
                                                $(".modal-backdrop").remove();
                                                location.reload();
                                            },500)
                                        } else {
                                            alert("Ip Address Inserted");
                                            $("#<%= IpAddress.ClientID%>").val("");
                                            $("#addModal").removeClass('show').hide();
                                            $(".modal-backdrop").remove();
                                            location.reload();
                                        }
                                        
                                    }
                                }
                            });
                        }
                    },
                 
                });
                return false
            });
        })
      </script>

</asp:Content>

