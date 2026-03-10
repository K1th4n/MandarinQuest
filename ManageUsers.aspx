<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="MandarinQuest.ManageUsers" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvUsers" runat="server">
            </asp:GridView>
            <br />
            <asp:Button ID="btnDeleteUser" runat="server" Text="DeleteUser" />
            <br />
            <br />
            <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
            <asp:Label ID="Label2" runat="server" Text="name to edit"></asp:Label>
            <br />
            <asp:TextBox ID="txtUserEmail" runat="server"></asp:TextBox>
            <asp:Label ID="Label1" runat="server" Text="email to edit"></asp:Label>
            <br />
            <asp:Button ID="btnEditUser" runat="server" OnClick="btnEditUser_Click" Text="EditUser" />
        </div>
    </form>
</body>
</html>
