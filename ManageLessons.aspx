<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageLessons.aspx.cs" Inherits="MandarinQuest.ManageLessons" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body id="btnAddLesson">
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvInstructorLessons" runat="server">
            </asp:GridView>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Lesson Title"></asp:Label>
            <asp:TextBox ID="txtLessonTitle" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label2" runat="server" Text="Lesson Content File"></asp:Label>
            <asp:FileUpload ID="path" runat="server" />
            <br />
            <br />
            <asp:Button ID="btn1AddLesson" runat="server" OnClick="Button1_Click" Text="AddLesson" />
        </div>
    </form>
</body>
</html>
