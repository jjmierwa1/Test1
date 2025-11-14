<%@ Page Title="" Language="VB"  MasterPageFile="~/MasterPage.master"  AutoEventWireup="false" CodeFile="CreateClass.aspx.vb" Inherits="CreateClass" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">
   <br /> <br />
     <asp:DropDownList ID="ddType" runat="server">
        <asp:ListItem Text="Table" Value="T"></asp:ListItem>
        <asp:ListItem Text="View" Value="V"></asp:ListItem>
    </asp:DropDownList> <br /><br />
    Table/View Name: <asp:TextBox ID="txtTableName" runat="server"></asp:TextBox> <br /><br /><asp:Button ID="Button1" runat="server" Text="Button" />


</asp:Content>

