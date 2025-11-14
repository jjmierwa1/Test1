<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="xxPopulateChecks.aspx.vb" Inherits="xxPopulateChecks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    NOTE: This page is for testing purposes only.<br /><br />

    Pay Calendar: <asp:DropDownList ID="txtPayCalendar" runat="server" DataTextField="Description" DataValueField="XlatDBID" AutoPostBack="true"></asp:DropDownList>
<br />
    Check Date:  <asp:TextBox Width="75px" ID="txtrunDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtrunDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" /><br />

    Nbr of Missing Checks: <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><br />
    <asp:Button ID="Button1" runat="server" Text="Populate" />
</asp:Content>

