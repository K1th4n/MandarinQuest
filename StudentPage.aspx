<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentPage.aspx.cs" Inherits="MandarinQuest.StudentPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblWelcomeStudent" runat="server" Text="WelcomeStudentID"></asp:Label>
            <br />
            <asp:Button ID="btnMyClasses" runat="server" Text="MyClasses" />
            <br />
            <asp:Button ID="btnSessions" runat="server" Text="Sessions" />
            <br />
            <asp:Button ID="btnLessons" runat="server" Text="Lessons" />
            <br />
            <asp:Button ID="btnMaterials" runat="server" Text="Materials" />
            <br />
            <asp:Button ID="btnProgress" runat="server" Text="Button" />
            <br />
            <asp:Button ID="btnProfile" runat="server" Text="Profile" />
            <br />
            <asp:Button ID="btnLogout" runat="server" OnClick="btnLogout_Click" Text="Logout" />
            <br />
            <asp:Panel ID="pnlSideBar" runat="server">
            </asp:Panel>
        </div>
    </form>
</body>
</html>
