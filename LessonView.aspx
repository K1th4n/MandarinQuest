<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LessonView.aspx.cs" Inherits="MandarinQuest.LessonView" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ListBox ID="lstLessons" runat="server"></asp:ListBox>
            <br />
            <asp:TextBox ID="rtbLessonContent" runat="server" TextMode="MultiLine"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnMarkComplete" runat="server" OnClick="btnMarkComplete_Click" Text="MarkDone" />
        </div>
    </form>
</body>
</html>
