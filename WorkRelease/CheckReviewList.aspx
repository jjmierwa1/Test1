<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="CheckReviewList.aspx.vb" Inherits="CheckReviewList" %>
<%@ Register src="~/UserControls/CkBatchList.ascx" tagPrefix="uc1" tagName="CkBatchList"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <asp:Label ID="Label1" runat="server"></asp:Label>

   <asp:Panel ID="Panel3hiddenvalues" runat="server">
        <asp:Label ID="hdnstatus" runat="server"></asp:Label>
    </asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Check Deposit/Review"></asp:Label></h1>
</div>

<div id="box">
        <br /><br />
        <table>
            <tr>
                <td style="width:150px;"></td>
                <td style="width:750px;">       
                    <uc1:CkBatchList ID="CkBatchList1" runat="server" />
                </td>
             </tr>
        </table>
        <br /><br />
</div>


         </td>
    </tr>
</table>

</asp:Content>

