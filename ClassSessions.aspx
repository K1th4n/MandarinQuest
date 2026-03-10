<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ClassSessions.aspx.cs" Inherits="MandarinQuest.ClassSessions" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvSessions" runat="server">
            </asp:GridView>
            <br />
            <asp:Button ID="btnJoinSession" runat="server" OnClick="btnJoinSession_Click" Text="JoinSession" />
        </div>
    </form>
</body>
</html>
