<%@ Control Language="VB" AutoEventWireup="false" CodeFile="CkReceipt.ascx.vb" Inherits="UserControls_CkReciept" %>

 <asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnBookID" runat="server"></asp:Label>
   <asp:Label ID="hdnReceiptID" runat="server"></asp:Label>
     <asp:Label ID="hdnPrint" runat="server"></asp:Label>
</asp:Panel>

<asp:Panel ID="Panel1" runat="server">
    <table>
        <tr>
            <td></td>
            <td>
                <asp:LinkButton ID="LinkButton1" runat="server">ReturnSearch</asp:LinkButton></td>
        </tr>
       <%-- <tr>
            <td style="width:200px;vertical-align:top;height:30px">Today's Date</td>
            <td style="width:600px">
                <asp:Label ID="lblToday" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>--%>

         <tr>
            <td style="width:200px;vertical-align:top;height:30px">Testing Check Date</td>
            <td style="width:600px">
 
                 <asp:TextBox Width="75px" ID="lblToday2" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="lblToday2" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" />
            </td>
        </tr>

        <tr>
            <td style="vertical-align:top;height:30px">Account</td>
            <td>
                <asp:Label ID="lblAccount" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="2"><br /></td>
        </tr>
        <tr>
            <td style="vertical-align:top;height:30px">Receipt Number:</td>
            <td style="vertical-align:top;height:30px">
                <asp:Label ID="lblReceipt" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td style="vertical-align:top;height:30px">Added by:</td>
           <td style="vertical-align:top;height:30px">
                <asp:Label ID="lblAddby" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <%--<tr>
            <td style="vertical-align:top;height:20px">Check Date</td>
            <td>
                 <asp:TextBox Width="75px" ID="txtCheckDt" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtCheckDt" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" /></td>
        </tr>--%>
          <tr>
            <td style="vertical-align:top;height:30px">Transaction Type</td>
            <td>
                <asp:DropDownList ID="txtReference" runat="server" DataTextField="Trans_Descr" DataValueField="Trans_Code"></asp:DropDownList>
                 
                 </td>
        </tr>

        <tr>
            <td style="vertical-align:top;height:30px">Check Amount</td>
            <td>
                 $ <asp:TextBox Width="75px" ID="txtCheckAmt" runat="server"></asp:TextBox>
                &nbsp;&nbsp;<asp:Label ID="lblckError" runat="server"></asp:Label>
                 </td>
        </tr>

        <tr>
            <td style="vertical-align:top;height:30px">Money Order Number</td>
            <td>
                 <asp:TextBox Width="75px" ID="txtCheckNbr" runat="server"></asp:TextBox>
                &nbsp;&nbsp;<asp:Label ID="lblMOError" runat="server"></asp:Label>
                 </td>
        </tr>
         <tr>
            <td style="vertical-align:top;height:30px">Money Order Vendor</td>
            <td>
                 <asp:TextBox Width="275px" ID="txtCheckVendor" runat="server"></asp:TextBox>
                &nbsp;&nbsp;<asp:Label ID="lblChkVendorError" runat="server"></asp:Label>
                 </td>
        </tr>
        <tr>
            <td style="vertical-align:top;height:30px">Note</td>
            <td>
                 <asp:TextBox Width="275px" ID="txtNote" runat="server"></asp:TextBox>
                 </td>
        </tr>
         <tr>
            <td colspan="2">
                <asp:Button ID="Button1" runat="server" Text="Add" CssClass="SubmitButtonBlue" />
                <asp:Button ID="Button2" runat="server" Text="Cancel" CssClass="SubmitButtonBlue" />
            </td>
            
        </tr>

    </table>
</asp:Panel>

<asp:Panel ID="Panel2" runat="server">
    <br /><br />
    <div style="text-align:center;"><asp:Label ID="Label1" runat="server"></asp:Label><br /><br />
        <asp:HyperLink ID="HyperLink1" runat="server">Print Receipt</asp:HyperLink>&nbsp;&nbsp;&nbsp;&nbsp;
        <%--<asp:LinkButton ID="LinkButton2" runat="server">Print Receipt</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;--%>
        <asp:LinkButton ID="LinkButton3" runat="server">Enter Another Receipt</asp:LinkButton>
    </div>
    <br /><br /><br />
</asp:Panel>
