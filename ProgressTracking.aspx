<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProgressTracking.aspx.cs" Inherits="MandarinQuest.ProgressTracking" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="dgvProgress" runat="server" OnSelectedIndexChanged="dgvProgress_SelectedIndexChanged">
            </asp:GridView>
            <br />
            <asp:UpdateProgress ID="progressBarLessons" runat="server">
            </asp:UpdateProgress>
        </div>
    </form>
</body>
</html>
