<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="MandarinQuest.AdminPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblWelcomeAdmin" runat="server" Text="Welcome AdminID"></asp:Label>
            <br />
            <asp:Button ID="btnManageUsers" runat="server" Text="ManageUsers" />
            <br />
            <asp:Button ID="btnManageRoles" runat="server" Text="ManageRoles" />
            <br />
            <asp:Button ID="btnManageClassesAdmin" runat="server" Text="ManageClasses" />
            <br />
            <asp:Button ID="btnLogoutAdmin" runat="server" OnClick="btnLogoutAdmin_Click" Text="Logout" />
            <br />
            <asp:Panel ID="Panel1" runat="server">
            </asp:Panel>
        </div>
    </form>
</body>
</html>
