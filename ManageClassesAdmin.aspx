<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageClassesAdmin.aspx.cs" Inherits="MandarinQuest.ManageClassesAdmin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvAllClasses" runat="server">
            </asp:GridView>
            <br />
            <asp:Button ID="btnDeleteClassAdmin" runat="server" Text="DeleteClass" />
        </div>
    </form>
</body>
</html>
