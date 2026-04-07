<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AddCampaign.aspx.vb" Inherits="EmailAgentInterface_Panels.AddCampaign" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
 
  <form id="addForm" enctype="multipart/form-data">
    <input type="hidden" runat="server" id="strlogtkn" />
        <ul class="list-group"  style="column-count: 2; column-rule: 2px solid #ddd; column-width:50px;">
          
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Name/Title</label>
                <div class="list-group-item-text">
                    <input id="txtName" type="text" style="min-width:100%;"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"> Maximum Tries</label>
               
                <div class="list-group-item-text">
                    <input type="text" id="txtMaxTries"  style="min-width:100%;" />
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Description</label>
                <div class="list-group-item-text">
                    <input id="txtDesc" type="text" style="min-width:100%;"/>
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Type</label>
                <div class="list-group-item-text">
                    <select name="ddlType" id="ddlType" style="min-width:100%;">
                        <option value="">Select Type</option>
                        <option value="chat">chat</option>
                        <option value="document">document</option>
                        <option value="image">image</option>
                        <option value="video">video</option>
                    </select>               
                </div>
            </li>
            <li class="list-group-item" id="liUpload" style="display:none;">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Upload Image/Video</label>
                <div class="list-group-item-text">
                    <input type="file" id="myFile" name="filename" />           
                </div>
            </li>
            
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Channel</label>
                <div class="list-group-item-text">
                    <select name="ddlChan" id="ddlChan" style="min-width:100%;">
                        <option value="">Select Channel</option>
                        <option value="Whatsapp">Whatsapp</option>
                    </select>
                </div>
            </li>
            <li class="list-group-item" style="break-before:column;">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Start Date</label>
                <div class="list-group-item-text">
                    <input type="date" id="txtStartDate"  style="min-width:100%;" />
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> End Date</label>
                <div class="list-group-item-text">
                    <input type="date" id="txtEndDate"  style="min-width:100%;" />
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Start Time</label>
                <div class="list-group-item-text">
                    <input type="time" id="txtStartTime"  style="min-width:100%;" />
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> End Time</label>
                <div class="list-group-item-text">
                    <input type="time" id="txtEndTime"  style="min-width:100%;" />
                </div>
            </li>
            <li class="list-group-item">
                <label class="list-group-item-heading"><span class="text-danger"><b>*</b></span> Campaign Expire Date</label>
                <div class="list-group-item-text">
                    <input type="date" id="txtExpireDate"  style="min-width:100%;"  />
                </div>
            </li>
            
         
            <li>
                <hr />                
               <button id="addButton" type="submit" class="btn"><i class="fa fa-pencil"></i> Add </button>
            </li>
        </ul>
           <audio src="../audio/Event-UpdateSuccess.mp3" id="updateCampaingnAudio" style="display:none"></audio>
        <audio src="../audio/Event-UpdateFail.mp3" id="updateCampaingnFailAudio" style="display:none"></audio>
        <audio src="../audio/Click-OK.mp3" id="updateCampaingnOkAudio" style="display:none"></audio>
        <audio src="../audio/Click-Cancel.mp3" id="updateCampaingnCancelAudio" style="display:none"></audio>
    </form>

   <script>       
       document.getElementById("ddlType").onchange = function () {
           var ddlTypeValue = $("#ddlType option:selected").val();
           if (ddlTypeValue == 'image' || ddlTypeValue == 'video' || ddlTypeValue == 'document') {
               document.getElementById('liUpload').style.display = "block";
           }
       };

       $("#addButton").click(function (event) {
           event.preventDefault();
           
           var ddlTypeValue = $("#ddlType option:selected").val();
           var audio = document.getElementById("updateCampaingnFailAudio");
           if ($("#txtName").val() != "" && $("#txtDesc").val() != "" && $("#txtMaxTries").val() != "" &&
               $("#txtStartDate").val() != "" && $("#txtEndDate").val() != "" && $("#txtStartTime").val() != "" &&
               $("#txtEndTime").val() != "" && $("#txtExpireDate").val() != "" &&
               $("#ddlChan option:selected").text() != "Select Channel" && $("#ddlChan option:selected").text() != "Select Type") {
               if (ddlTypeValue == 'image' || ddlTypeValue == 'video' || ddlTypeValue == 'document') {
                   if (document.getElementById("myFile").files.length == 0) {
                       if (audio && localStorage.getItem("audioEnabled") !== "false") {
                           audio.volume = 0.5;
                           audio.play();
                           setTimeout(function () {
                               alert("Please upload data body file");
                               return;
                           }, 500)
                       }
                       else {
                           alert("Please upload data body file");
                           return;
                       }
                       
                   }
                   else
                       addFileFunc();
               }
               else
                   addChatFunc();
           }
           else
               if (audio && localStorage.getItem("audioEnabled") !== "false") {
                   audio.volume = 0.5;
                   audio.play();
                   setTimeout(function () {
                       alert("Please fill all the fields");
                   }, 500)
               }
               else {
                   alert("Please fill all the fields");
               }
       });

       function addChatFunc() {
           var obj = {};

           obj.name = $("#txtName").val();
           obj.desc = $("#txtDesc").val();
           obj.type = $("#ddlType option:selected").text();
           obj.startDate = $("#txtStartDate").val();
           obj.endDate = $("#txtEndDate").val();
           obj.startTime = $("#txtStartTime").val();
           obj.endTime = $("#txtEndTime").val();
           obj.maxTries = $("#txtMaxTries").val();
           obj.channel = $("#ddlChan option:selected").text();
           obj.expireDate = $("#txtExpireDate").val();
           obj.FileBytes = "";
           obj.FileName = "";
           
           $.ajax({

               type: "POST",
               url: "AddCampaign.aspx/Add",
               data: JSON.stringify(obj),
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               async: true,
               success: function (msg) {
                   if (msg.d == "1") {
                       var audio = document.getElementById("updateCampaingnAudio")
                       if (audio && localStorage.getItem("audioEnabled") !== "false") {
                           audio.volume = 0.5;
                           audio.play();
                           setTimeout(function () {
                               alert("Campaign added successfully");
                               location.href = "Campaigns.aspx";
                           }, 500)
                       }
                       else {
                           alert("Campaign added successfully");
                           location.href = "Campaigns.aspx";
                       }
                   }
               },
               error: function (data, status, jqXHR) {
                   var audio = document.getElementById("updateCampaingnFailAudio")

                   if (audio && localStorage.getItem("audioEnabled") !== "false") {
                       audio.volume = 0.5;
                       audio.play();
                       setTimeout(function () {
                           var err = JSON.parse(data.responseText);
                           alert(err.Message);
                       }, 500)
                   }
                   else {
                       var err = JSON.parse(data.responseText);
                       alert(err.Message);
                   }

                  
               }
           });

       };

       function addFileFunc() {
           var reader = new FileReader();

           reader.onload = function () {

               var arrayBuffer = this.result;
               array = new Uint8Array(arrayBuffer);

               var obj = {};

               obj.name = $("#txtName").val();
               obj.desc = $("#txtDesc").val();
               obj.type = $("#ddlType option:selected").text();
               obj.startDate = $("#txtStartDate").val();
               obj.endDate = $("#txtEndDate").val();
               obj.startTime = $("#txtStartTime").val();
               obj.endTime = $("#txtEndTime").val();
               obj.maxTries = $("#txtMaxTries").val();
               obj.channel = $("#ddlChan option:selected").text();
               obj.expireDate = $("#txtExpireDate").val();
               obj.FileBytes = btoa(new Uint8Array(arrayBuffer).reduce((data, byte) => data + String.fromCharCode(byte), ''));
               obj.FileName = document.getElementById("myFile").files[0].name;

               $.ajax({

                   type: "POST",
                   url: "AddCampaign.aspx/Add",
                   data: JSON.stringify(obj),
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   async: true,
                   success: function (msg) {
                       if (msg.d == "1") {
                           var audio = document.getElementById("updateCampaingnAudio");
                           if (audio && localStorage.getItem("audioEnabled") !== "false") {
                               audio.volume = 0.5;
                               audio.play();
                               alert("Campaign added successfully");
                               location.href = "Campaigns.aspx";
                           }
                           else {
                               alert("Campaign added successfully");
                               location.href = "Campaigns.aspx";
                           }
                       }
                   },
                   error: function (data, status, jqXHR) {
                       var audio = document.getElementById("updateCampaingnAudio");
                       if (audio && localStorage.getItem("audioEnabled") !== "false") {
                           audio.volume = 0.5;
                           audio.play();
                           var err = JSON.parse(data.responseText); alert(err.Message);
                       } else {
                           var err = JSON.parse(data.responseText); alert(err.Message);
                       }
                   }
               });
           }

           reader.readAsArrayBuffer(document.getElementById("myFile").files[0]);

       };
   </script>
</body>
</html>
