<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="RPT_CheckMemo.aspx.vb" Inherits="RPT_CheckMemo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">
    Input the check number and the accounts included on the check will print out.<br />
    Check Number: <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><br />
     Batch Number: <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox><br />
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <br /><br />
     <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label><br />
    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label><br />
    <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>

</asp:Content>

