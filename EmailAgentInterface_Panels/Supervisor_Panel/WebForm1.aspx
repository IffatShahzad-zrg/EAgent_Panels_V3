<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WebForm1.aspx.vb" Inherits="EmailAgentInterface_Panels.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../css/CasesList.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
  
    <asp:Repeater ID="rptCases" runat="server">
    <ItemTemplate>
        <div class="case-item">
            <div class="case-avatar">
                <span class="avatar-initial" style="background-color:<%# GetAvatarColor(Eval("Name").ToString()) %>">
                    <%# Eval("Name").ToString().Substring(0,1) %>
                </span>
            </div>
            <div class="case-content">
                <div class="case-header">
                    <span class="case-name"><%# Eval("Name") %></span>
                    <span class="case-time"><%# Eval("Timestamp") %></span>
                </div>
                <div class="case-message"><%# Eval("Message") %></div>
                <div class="case-source">
                    <%# GetMessageIcon(Eval("Source").ToString()) %>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
    </form>
</body>
</html>
