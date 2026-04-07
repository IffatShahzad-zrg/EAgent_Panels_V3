<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Show.aspx.vb" Inherits="EmailAgentInterface_Panels.Show" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script>
        function ShowAlert(msg)
        {
            alert(msg);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
     <div style="background-color:rgba(99, 146, 214, 0.38);">
            <span style="margin: 0 auto; display: flex; justify-content: center;">
                

                    <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="True" Height="1202px" ToolPanelWidth="200px" Width="1104px" BorderColor="#6699FF" ToolPanelView="None" HasCrystalLogo="False" />
               
            </span>
    </div>
    </form>
</body>
</html>
