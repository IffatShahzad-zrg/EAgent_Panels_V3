<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ShowCampaign.aspx.vb" Inherits="EmailAgentInterface_Panels.ShowCampaign" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
 <input type="hidden" runat="server" id="strlogtkn" />
    <script>

        function makeEditable() {           
            var audio = document.getElementById("updateCampaingnOkAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    $('[id*=txtDesc]').val($('[id*=lblDesc]').text());
                    $('[id*=lblDesc]').hide();
                    $('[id*=txtDesc]').show();

                    $('[id*=fileUploadTd]').show();

                    $('[id*=txtMaxTries]').val($('[id*=lblMaxTries').text());
                    $('[id*=lblMaxTries]').hide();
                    $('[id*=txtMaxTries]').show();

                    $('[id*=chkStatus]').attr("onclick", "return true");

                    $('[id*=btnUpload]').show();
                    $('[id*=btnSave]').show();
                    $('[id*=btnEdit]').hide();
                })
               
            }
            else {
                $('[id*=txtDesc]').val($('[id*=lblDesc]').text());
                $('[id*=lblDesc]').hide();
                $('[id*=txtDesc]').show();

                $('[id*=fileUploadTd]').show();

                $('[id*=txtMaxTries]').val($('[id*=lblMaxTries').text());
                $('[id*=lblMaxTries]').hide();
                $('[id*=txtMaxTries]').show();

                $('[id*=chkStatus]').attr("onclick", "return true");

                $('[id*=btnUpload]').show();
                $('[id*=btnSave]').show();
                $('[id*=btnEdit]').hide();
            }

        };

        function cancelSave() {
            var audio = document.getElementById("updateCampaingnCancelAudio");
            if (audio && localStorage.getItem("audioEnabled") !== "false") {
                audio.volume = 0.5;
                audio.play();
                setTimeout(function () {
                    $('[id*=lblDesc]').show();
                    $('[id*=txtDesc]').hide();

                    $('[id*=fileUploadTd]').hide();

                    $('[id*=chkStatus]').attr("onclick", "return false");

                    $('[id*=lblMaxTries]').show();
                    $('[id*=txtMaxTries]').hide();

                    $('[id*=btnUpload]').hide();
                    $('[id*=btnSave]').hide();
                    $('[id*=btnEdit]').show();
                })
            } else {
                $('[id*=lblDesc]').show();
                $('[id*=txtDesc]').hide();

                $('[id*=fileUploadTd]').hide();

                $('[id*=chkStatus]').attr("onclick", "return false");

                $('[id*=lblMaxTries]').show();
                $('[id*=txtMaxTries]').hide();

                $('[id*=btnUpload]').hide();
                $('[id*=btnSave]').hide();
                $('[id*=btnEdit]').show();
            }
            

        };       

</script>
     
     <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server"></asp:ScriptManager>
         <div class="card" style="background-color:#f0f0f0">
        <ul class="list-group"  style="column-count: 2; column-rule: 2px solid #ddd; column-width:50px; word-wrap:break-word;">
            <li class="list-group-item">
                <label class="list-group-item-heading"> Name/Title</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblCampaignId" runat="server" Text="Label" style="min-width:100%;display:none;"></asp:Label>
                    <asp:Label ID="lblCampaignName" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                  </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Description</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblDesc" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtDesc" runat="server" placeholder="Describe Campaign" style="min-width:100%;display:none;"></asp:TextBox>                    
                    <br />
                    <asp:RequiredFieldValidator ID="RFV2" runat="server" ErrorMessage="Describe Campaign" ControlToValidate="txtDesc"></asp:RequiredFieldValidator>
                </div>
            </li>

            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Type</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblType" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Maximum Tries</label>               
                <div class="list-group-item-text">
                    <asp:Label ID="lblMaxTries" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                    <asp:TextBox ID="txtMaxTries" runat="server" placeholder="Enter Maximum Tries" style="min-width:100%;display:none;"></asp:TextBox>      
                </div>
            </li> 
           
             <li class="list-group-item">
                <label class="list-group-item-heading"> Enabled </label>
                <div class="list-group-item-text">
                    <asp:CheckBox ID="chkStatus" runat="server"  onClick="return false"/>                   
                </div>
            </li>
             <li class="list-group-item">
                <label class="list-group-item-heading"> Channel</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblChannel" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                </div>
            </li>  
            <li class="list-group-item" style="break-before:column;">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Start Date</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblStartDate" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> End Date</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEndDate" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Start Time</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblStartTime"  runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> End Time</label>
                <div class="list-group-item-text">
                    <asp:Label ID="lblEndTime" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Campaign Expire Date</label>
                <div class="list-group-item-text">
                   <asp:Label ID="lblExpireDate" runat="server" Text="Label" style="min-width:100%;"></asp:Label>
                </div>
            </li>
        
            <li class="list-group-item" style="display:none;" id="fileUploadTd">
                <label class="list-group-item-heading"> Upload Campaign Data</label>               
                <div class="list-group-item-text">
                     <input type="file" id="file_upload" class="btn btn-info bgColor"  />
                                
                </div>
            </li> 
            <li class="list-group-item">

                        <div class="col-lg-12 col-md-12">
                    <button id="btnEdit" runat="server" class="btn btn-default col-lg-12 button button4" onclick="makeEditable(); return false;" style="display:block;"><i class="fa fa-edit"></i>  Edit </button>
                   
                   </div>
                <div class="col-lg-12 col-md-12">
                    <button id="btnUpload" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="upload(); return false;"><i class="fa fa-save"></i>   Upload Data</button>
                    <button id="btnSave" class="btn btn-default col-lg-6 button button4" style="display:none;" onclick="save(); return false;"><i class="fa fa-save"></i>   Save </button>
                   
                </div>

            </li>
        </ul>
             </div>
         <audio src="../audio/Event-UpdateSuccess.mp3" id="updateCampaingnAudio" style="display:none"></audio>
        <audio src="../audio/Event-UpdateFail.mp3" id="updateCampaingnFailAudio" style="display:none"></audio>
        <audio src="../audio/Click-OK.mp3" id="updateCampaingnOkAudio" style="display:none"></audio>
        <audio src="../audio/Click-Cancel.mp3" id="updateCampaingnCancelAudio" style="display:none"></audio>
    </form>
    <script type="text/javascript" src="https://unpkg.com/xlsx@0.15.1/dist/xlsx.full.min.js"></script>
     <script>
         function upload() {
             
             let campaignId = $("#<%=lblCampaignId.ClientID%>").text();
             let media = $("#<%=lblChannel.ClientID%>").text();
             var audio = document.getElementById("updateCampaingnFailAudio");
             if ($("#file_upload").val() == '') {
                 if (audio && localStorage.getItem("audioEnabled") !== "false") {
                     audio.volume = 0.5;
                     audio.play();
                     alert("Please select a file.");
                     //EnableDisabledUploadersFields(true)
                     return;
                 }
                 else {
                     alert("Please select a file.");
                     //EnableDisabledUploadersFields(true)
                     return;
                 }
             }
             else {
                 var files = document.getElementById('file_upload').files;
                 var filename = files[0].name;
                 var extension = filename.substring(filename.lastIndexOf(".")).toUpperCase();

                 if (extension.toLowerCase() != '.xlsx') {
                     if (audio && localStorage.getItem("audioEnabled") !== "false") {
                         audio.volume = 0.5;
                         audio.play();
                         alert("Please select a valid excel file.");
                         $("#file_upload").val('')

                         return;
                     }
                     else {
                         alert("Please select a valid excel file.");
                         $("#file_upload").val('')

                         return;
                     }

                 }

                 else if (extension.toLowerCase() == '.xlsx') {
                     excelFileToJSON(files[0], campaignId,media);
                 }
             }
         };

         function excelFileToJSON(file, campaignId,Media) {
            try {
                var reader = new FileReader();
                reader.readAsBinaryString(file);
                reader.onload = function (e) {

                    var data = e.target.result;
                    var workbook = XLSX.read(data, {
                        type: 'binary'
                    });

                    var result = {};
                    workbook.SheetNames.forEach(function (sheetName) {
                        var roa = XLSX.utils.sheet_to_row_object_array(workbook.Sheets[sheetName]);
                        parsed = JSON.stringify(roa);
                      
                    });
                                    
                    
                       PageMethods.UploadSheetDataIntoDB(campaignId,Media, parsed, function (response) {
                            var responses = response.split("^");
                           if (responses[0] == "OK") {
                               var audio = document.getElementById("updateCampaingnAudio");
                               if (audio && localStorage.getItem("audioEnabled") !== "false") {
                                   audio.volume = 0.5;
                                   audio.play();
                                   setTimeout(function () {
                                       var loadedRecords = responses[2]

                                       var rejectedRecords = parseInt(responses[3]) - parseInt(responses[2])

                                       if (parseInt(loadedRecords) > 0 || parseInt(responses[3]) > 0 || parseInt(rejectedRecords) > 0) {

                                       }
                                       alert("Data loaded successfully")
                                       location.href = "Campaigns.aspx";
                                   })
                               } else {
                                   var loadedRecords = responses[2]

                                   var rejectedRecords = parseInt(responses[3]) - parseInt(responses[2])

                                   if (parseInt(loadedRecords) > 0 || parseInt(responses[3]) > 0 || parseInt(rejectedRecords) > 0) {

                                   }
                                   alert("Data loaded successfully")
                                   location.href = "Campaigns.aspx";
                               }
                                
                            }
                            else if (responses[0] == "ERROR") {
                                var audio = document.getElementById("updateCampaingnFailAudio");
                               if (auido && localStorage.getItem("audioEnabled") !== "false") {
                                   audio.volume = 0.5;
                                    audio.play();
                                    setTimeout(function () {
                                        alert(responses[1])
                                        location.href = "Campaigns.aspx";
                                    },500)
                                    
                                }
                                else {
                                    alert(responses[1])
                                    location.href = "Campaigns.aspx";
                                }
                                

                            }
                            else {
                                
                                var audio = document.getElementById("updateCampaingnFailAudio");
                               if (audio && localStorage.getItem("audioEnabled") !== "false") {
                                   audio.volume = 0.5;
                                    auido.play();
                                    setTimeout(function () {
                                        alert("Something is incorrect in uploaded sheet.");
                                        location.href = "Campaigns.aspx";
                                    },500)
                                }
                                else {
                                    alert("Something is incorrect in uploaded sheet.");
                                    location.href = "Campaigns.aspx";
                                }
                            }
                        }, function (xhr, status, error) {
                           var audio = document.getElementById("updateCampaingnFailAudio");
                           if (audio && localStorage.getItem("audioEnabled") !== "false") {
                               audio.volume = 0.5;
                               audio.play();
                               setTimeout(function () {
                                   alert(error);
                                   location.href = "Campaigns.aspx";
                               })
                           } else {
                               alert(error);
                               location.href = "Campaigns.aspx";
                           }
                            
                        }) 
                    }
                
                    }catch (e) {
                 console.error(e);
                    }
           
        }
        function save() {
        event.preventDefault();
        var addFormData = {};
        addFormData.desc = $('#txtDesc').val();
        addFormData.active = document.getElementById('chkStatus').checked;
        addFormData.maxTries = $('#txtMaxTries').val();
        addFormData.CampaignID = $('#lblCampaignId').text();
            $.ajax({
                type: "POST",
                url: "ShowCampaign.aspx/Save",
                data: JSON.stringify(addFormData),
                contentType: "application/json; charset=utf-8",
                headers: {
                    "slogToken": $("#<%= strlogtkn.ClientID %>").val()
                },
                dataType: "json",
                success: function (msg) {
                    var audio = document.getElementById("updateCampaingnAudio");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        setTimeout(function () {
                            alert(msg.d);
                            location.href = "Campaigns.aspx";
                        })
                    } else {
                        alert(msg.d);
                        location.href = "Campaigns.aspx";
                    }
                    
                    
                },
                error: function (data, status, jqXHR) {
                    var audio = document.getElementById("updateCampaingnFailAudio");
                    if (audio && localStorage.getItem("audioEnabled") !== "false") {
                        audio.volume = 0.5;
                        audio.play();
                        setTimeout(function () {
                            var err = JSON.parse(data.responseText); alert(err.Message);
                        })
                    } else {
                        var err = JSON.parse(data.responseText); alert(err.Message);
                    }
                }
            });
            return false;
        
    };
</script>
</body>
</html>
