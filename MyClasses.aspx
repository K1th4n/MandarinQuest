<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyClasses.aspx.cs" Inherits="MandarinQuest.MyClasses" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:GridView ID="dgvMyClasses" runat="server">
        </asp:GridView>
        <br />
        <asp:Button ID="btnOpenClass" runat="server" OnClick="btnOpenClass_Click" Text="OpenClasses" />
    </form>
</body>
</html>
