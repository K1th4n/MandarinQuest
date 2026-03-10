<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GuestPage.aspx.cs" Inherits="MandarinQuest.GuestPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MandarinQuest</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="text-align:center; margin-top:50px;">

            <!-- Title -->
            <asp:Label ID="lblTitle" runat="server" Text="MandarinQuest Learning Portal" Font-Size="XX-Large" Font-Bold="True"></asp:Label>
            <br /><br />

            <!-- Subtitle -->
            <asp:Label ID="lblSubtitle" runat="server" Text="Learn Mandarin through structured online classes and interactive lessons."></asp:Label>
            <br /><br /><br />

            <!-- Navigation Buttons -->
            <asp:Button ID="btnLogin" runat="server" Text="Login" Width="180px" OnClick="btnLogin_Click" />
            <br /><br />

            <asp:Button ID="btnRegister" runat="server" Text="Register" Width="180px" OnClick="btnRegister_Click" />
            <br /><br />

            <asp:Button ID="btnBrowseClasses" runat="server" Text="Browse Classes" Width="180px" OnClick="btnBrowseClasses_Click" />
            <br /><br />

            <asp:Button ID="btnPreviewLessons" runat="server" Text="Preview Lessons" Width="180px" OnClick="btnPreviewLessons_Click" />

            <br /><br />

            <!-- Navbar Panel (for future use) -->
            <asp:Panel ID="pnlNavbar" runat="server"></asp:Panel>

        </div>
    </form>
</body>
</html>
