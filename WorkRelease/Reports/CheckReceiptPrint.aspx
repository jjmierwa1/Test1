<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/MasterLoginPage.master" CodeFile="CheckReceiptPrint.aspx.vb" Inherits="Reports_CheckReceiptPrint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <div id="content">
        <table>
            <tr><td class="tableBackground" style="width:980px">
         
                
       <table>
             <tr>
                <td colspan="2">
                          <div style="text-align:center"><strong>Work Release Check Receipt</strong></div>
 
                </td>
            </tr>

        <tr>
            <td colspan="2"><br /><br /></td>
        </tr>
         <tr>
            <td style="height:20px;width:200px;"><strong>Print Date</strong></td>
            <td style="width:700px">
                <asp:Label ID="lblPrintDt" runat="server" Text="Label"></asp:Label></td>
        </tr>
       <tr>
            <td style="height:20px"><strong>Check Date</strong></td>
            <td>
                <asp:Label ID="lblCheckDt" runat="server"></asp:Label></td>
        </tr>
         <tr>
            <td style="height:20px"><strong>Receipt</strong></td>
            <td>
                <asp:Label ID="lblReceiptnbr" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Received By</strong></td>
            <td>
                <asp:Label ID="lblReceivedBY" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Arrest Number</strong></td>
            <td>
                <asp:Label ID="lblArrestnbr" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Name</strong></td>
            <td>
                <asp:Label ID="lblName" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td style="height:20px"><strong>Program Name</strong></td>
            <td>
                <asp:Label ID="lblProgram" runat="server"></asp:Label></td>
        </tr>

<%--        <tr>
            <td style="height:20px"><strong>Check Date</strong></td>
            <td>
                <asp:Label ID="lblCheckDt" runat="server"></asp:Label></td>
        </tr>--%>
        <tr>
            <td style="height:20px"><strong>Check Amount</strong></td>
            <td>
                 $ <asp:Label ID="lblchkAmt" runat="server"></asp:Label>
                 </td>
        </tr>
         <tr>
            <td style="height:20px"><strong>Transaction Code</strong></td>
            <td>
                 <asp:Label ID="lblReference" runat="server"></asp:Label>
                 </td>
        </tr>

         <tr>
            <td style="height:20px"><strong>Check Number</strong></td>
            <td>
                 <asp:Label ID="txtCheckNbr" runat="server"></asp:Label>
                 </td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Check Vendor</strong></td>
            <td>
                 <asp:Label ID="txtCheckVendor" runat="server"></asp:Label>
                 </td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Note</strong></td>
            <td>
                 <asp:Label ID="lblNote" runat="server"></asp:Label>
                 </td>
        </tr>


    </table>
    <br /><br /><br /><br /><br /><br /><br /><br />
                Cut Here////////////////////////////////////////////////////////////////////////////////////////////////////
  <br /><br /><br /><br /><br /><br /><br /><br />
                
                
                
                
        <table>
             <tr>
                <td colspan="2">
                          <div style="text-align:center"><strong>Work Release Check Receipt<br />Office Copy</strong></div>
 
                </td>
            </tr>

        <tr>
            <td colspan="2"><br /><br /></td>
        </tr>
         <tr>
            <td style="height:20px;width:200px;"><strong>Print Date</strong></td>
            <td style="width:700px">
                <asp:Label ID="lblPrintdt2" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Check Date</strong></td>
            <td>
                <asp:Label ID="lblCheckDt2" runat="server"></asp:Label></td>
        </tr>
         <tr>
            <td style="height:20px"><strong>Receipt</strong></td>
            <td>
                <asp:Label ID="lblReceipt2" runat="server"></asp:Label></td>
        </tr>
         <tr>
            <td style="height:20px"><strong>Received By</strong></td>
            <td>
                <asp:Label ID="lblReceivedBY2" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Arrest Number</strong></td>
            <td>
                <asp:Label ID="lblArNbr2" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Name</strong></td>
            <td>
                <asp:Label ID="lblName2" runat="server"></asp:Label></td>
        </tr>

              <tr>
            <td style="height:20px"><strong>Program Name</strong></td>
            <td>
                <asp:Label ID="ProgramName2" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td style="height:20px"><strong>Check Amount</strong></td>
            <td>
                 $ <asp:Label ID="lblAmt2" runat="server"></asp:Label>
                 </td>
        </tr>
         <tr>
            <td style="height:20px"><strong>Transaction Code</strong></td>
            <td>
                 <asp:Label ID="lblTrans2" runat="server"></asp:Label>
                 </td>
        </tr>

         <tr>
            <td style="height:20px"><strong>Check Number</strong></td>
            <td>
                 <asp:Label ID="lbllCkNbr2" runat="server"></asp:Label>
                 </td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Check Vendor</strong></td>
            <td>
                 <asp:Label ID="lblVendor2" runat="server"></asp:Label>
                 </td>
        </tr>
        <tr>
            <td style="height:20px"><strong>Note</strong></td>
            <td>
                 <asp:Label ID="lblNote2" runat="server"></asp:Label>
                 </td>
        </tr>


    </table>
    <br /><br /><br /><br />
                
                </td></tr>
        </table>
       
    </div>
</asp:Content>

