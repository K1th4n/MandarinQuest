<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ScheduleSessions.aspx.cs" Inherits="MandarinQuest.ScheduleSessions" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form2" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Session Date"></asp:Label>
            <asp:TextBox ID="txtSessionDate" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Start Time"></asp:Label>
            <asp:TextBox ID="txtStartTime" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="Label3" runat="server" Text="End Time"></asp:Label>
            <asp:TextBox ID="txtEndTime" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnSaveSession" runat="server" OnClick="btnSaveSession_Click" Text="SaveSession" />
        </div>
    </form>
    <form id="form1" runat="server">
        <div>
        </div>
    </form>
</body>
</html>
