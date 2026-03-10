<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LearningMaterials.aspx.cs" Inherits="MandarinQuest.LearningMaterials" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvMaterials" runat="server">
            </asp:GridView>
            <br />
            <asp:Button ID="btnDownloadMaterial" runat="server" Text="DownloadMaterial" />
        </div>
    </form>
</body>
</html>
