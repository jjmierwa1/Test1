<%@ Page Language="VB" AutoEventWireup="false" CodeFile="xxTest2.aspx.vb" Inherits="xxTest2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label><br />
        
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label><br />
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><br />
            <asp:Button ID="Button1" runat="server" Text="Button" /><br />
        <asp:Button ID="Button2" runat="server" Text="Mod Test" /><br />

    </div>
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>

        <div  style="font-size:14px;font-family:tahoma">
            test
        </div>
    </form>
</body>
</html>
