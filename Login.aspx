<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MandarinQuest.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblEmail" runat="server" Text="email"></asp:Label>
            <br />
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="lblPassword" runat="server" Text="password"></asp:Label>
            <br />
            <asp:TextBox ID="txtPassword" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnLoginSubmit"
            runat="server"
            Text="Login"
            OnClick="btnLoginSubmit_Click" />
            <br />
            <asp:Button ID="btnGoRegister" runat="server" OnClick="btnGoRegister_Click" Text="GoToRegister" />
        </div>
    </form>
</body>
</html>
