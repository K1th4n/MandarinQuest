<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MandarinQuest.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Full Name"></asp:Label>
            <asp:TextBox ID="txtFullName" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Email"></asp:Label>
            <asp:TextBox ID="txtRegEmail" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="Label3" runat="server" Text="Password"></asp:Label>
            <asp:TextBox ID="txtRegPassword" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnRegisterSubmit"
            runat="server"
            Text="Register"
            OnClick="btnRegisterSubmit_Click" />
            <br />
            <asp:Button ID="btnBackLogin" runat="server" OnClick="btnBackLogin_Click" Text="BackToLogin" />
        </div>
    </form>
</body>
</html>
