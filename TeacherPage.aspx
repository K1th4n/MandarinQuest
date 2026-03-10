<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TeacherPage.aspx.cs" Inherits="MandarinQuest.TeacherPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Label ID="lblWelcomeInstructor" runat="server" Text="Welcome TeacherID"></asp:Label>
        <br />
        <asp:Button ID="btnManageClasses" runat="server" Text="ManageClasses" />
        <br />
        <asp:Button ID="btnManageLessons" runat="server" Text="ManageLessons" />
        <br />
        <asp:Button ID="btnUploadMaterials" runat="server" Text="UploadMaterial" />
        <br />
        <asp:Button ID="btnScheduleSession" runat="server" Text="ScheduleSessions" />
        <br />
        <asp:Button ID="btnViewParticipation" runat="server" Text="ViewParticipation" />
        <br />
        <asp:Button ID="btnLogoutInstructor" runat="server" OnClick="btnLogoutInstructor_Click" Text="Logout" />
        <br />
        <asp:Panel ID="pnlInstructorMenu" runat="server">
        </asp:Panel>
    </form>
</body>
</html>
