<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_InmateTransactionProcessing.aspx.vb" Inherits="Rpt_InmateTransactionProcessing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


<asp:Panel ID="Panel1" runat="server">
<table>
     <tr>
        <td>Inmate Arrest No.</td>
        <td>
                <asp:TextBox Width="75px" ID="txtArrestNo" runat="server"></asp:TextBox> (Not needed for All Unprocessed Checks)
        </td>
    </tr>
    
    <tr>
        <td>Start Date</td>
        <td> <asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" /></td>
    </tr>
    <tr>
        <td>End Date</td>
        <td> <asp:TextBox Width="75px" ID="txtEndDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtEndDate" CssClass="cal_Theme1" PopupButtonID="Img2" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img2" /></td>
    </tr>

    <tr>
        <td>Type Of transactions</td>
        <td>
            <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                <asp:ListItem Text="Checks" Value="C" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Processed Transactions" Value="P"></asp:ListItem>
                <asp:ListItem Text="All Unprocessed Checks" Value="A"></asp:ListItem>
               <%-- <asp:ListItem Text="S" Value="Scheduled"></asp:ListItem>--%>
            </asp:RadioButtonList>

        </td>
    </tr>
    <tr>
        <td></td><td>
            <asp:Button ID="Button1" runat="server" Text="Run Report" /></td>
    </tr>

</table>
</asp:Panel>

    <asp:Panel ID="Panel2Return" runat="server">
        <asp:LinkButton ID="LinkButton1" runat="server">Return to Criteria</asp:LinkButton>
    </asp:Panel>

      <asp:Panel ID="Panel2CheckList" runat="server">
<br />
    <asp:Label ID="Label1" runat="server"></asp:Label>
<asp:GridView ID="GridView1" runat="server" DataKeyNames="Inmateid" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <%--<asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFirst" HeaderText="First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="110px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Last" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="110px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                 
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="DisplayCheckDate" HeaderText="Check Date" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
        
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="DisplayEffectiveDate" HeaderText="Receipt Date" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 

         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="CkAmt" HeaderText="CkAmt" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
         
        <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="ProcessStatus" HeaderText="Status" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="50px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                           
    </Columns>

</asp:GridView>
</asp:Panel>


          <asp:Panel ID="Panel2Transactions" runat="server">
<br />
    <asp:Label ID="Label2" runat="server"></asp:Label>
<asp:GridView ID="GridView2" runat="server" DataKeyNames="CkTransDBID" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <%--<asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
       
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Account" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="290px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctNbr" HeaderText="Acct Nbr" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                 
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left" DataField="TransCodeDescr" HeaderText="Transcode" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="200px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
        
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="left" DataField="PayAmt" HeaderText="Pay Amount" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 

         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="CKDate" HeaderText="CkDate" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
         
                       
    </Columns>

</asp:GridView>

              </asp:Panel>



</asp:Content>

