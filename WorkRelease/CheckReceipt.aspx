<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="CheckReceipt.aspx.vb" Inherits="CheckReceipt" %>
<%@ Register src="~/UserControls/InmateSearch.ascx" tagPrefix="uc1" tagName="Search"  %>
<%@ Register src="~/UserControls/CkReceipt.ascx" tagPrefix="uc1" tagName="CkReceipt"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

 <asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnServerID" runat="server"></asp:Label>
   <asp:Label ID="hdnReceiptID" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Check Receipt"></asp:Label></h1>
</div>

<div id="box">
    <table>
        <tr>
            <td style="width:10px;"></td>
            <td style="width:950px;">


    <asp:Panel ID="Panel1" runat="server">
        <uc1:Search ID="Search1" runat="server" />
    </asp:Panel>

    <asp:Panel ID="Panel2" runat="server">
        <uc1:CkReceipt ID="CkReceipt1" runat="server" />
    </asp:Panel>

    <asp:Panel ID="Panel3" runat="server"></asp:Panel>
            </td>
          </tr>
    </table>

</div>

    </td>
  </tr>
</table>

</asp:Content>

