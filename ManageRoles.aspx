<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageRoles.aspx.cs" Inherits="MandarinQuest.ManageRoles" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvRoles" runat="server">
            </asp:GridView>
            <br />
            <asp:DropDownList ID="ddlRoles" runat="server">
            </asp:DropDownList>
            <br />
            <asp:Button ID="btnAssignRole" runat="server" OnClick="btnAssignRole_Click" Text="AssignRole" />
        </div>
    </form>
</body>
</html>
