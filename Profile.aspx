<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="MandarinQuest.Profile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Profile Name"></asp:Label>
            <asp:TextBox ID="txtProfileName" runat="server" style="margin-top: 16px"></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Profile Email"></asp:Label>
            <asp:TextBox ID="txtProfileEmail" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnUpdateProfile" runat="server" OnClick="btnUpdateProfile_Click" Text="UpdateNewProfile" />
        </div>
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
