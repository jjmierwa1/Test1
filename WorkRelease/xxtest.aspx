<%@ Page Language="VB" AutoEventWireup="false" CodeFile="xxtest.aspx.vb" Inherits="xxtest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        <asp:Button ID="Button1" runat="server" Text="DB1" />
        <asp:Button ID="Button2" runat="server" Text="DB2" />
        <asp:Button ID="Button3" runat="server" Text="DB3" />
        <asp:Button ID="Button4" runat="server" Text="Run Query" />

        <asp:Button ID="Button5" runat="server" Text="CHeck String" />
    </div>
    </form>
</body>
</html>
