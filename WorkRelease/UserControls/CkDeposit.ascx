<%@ Control Language="VB" AutoEventWireup="false" CodeFile="CkDeposit.ascx.vb" Inherits="UserControls_CkDeposit" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
    <asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
    <asp:Label ID="hdnRowID" runat="server"></asp:Label>
     <asp:Label ID="hdnDepositStatus" runat="server"></asp:Label>
     <asp:Label ID="hdnCancelFlag" runat="server"></asp:Label>
</asp:Panel>


<%--<div align="center">
   
    <asp:LinkButton ID="LinkButton1" runat="server">Return To Menu</asp:LinkButton>
</div>--%>
<asp:Button ID="Button5" runat="server" Text="Add Checks" CssClass="SubmitButtonBlue" /><asp:Label ID="txtAddChecksmsg" runat="server"></asp:Label>

<asp:Panel ID="Panel2" runat="server">
    <div style="text-align:center">
        <br />
        <asp:Label ID="lblDepositConfirm" runat="server"></asp:Label> <asp:HyperLink ID="HyperLink1" runat="server">Click to print receipt list.</asp:HyperLink>
        <br /><br />
    </div>
</asp:Panel>

<asp:Panel ID="Panel1" runat="server">

    <div style="text-align:center">
    <asp:Label ID="Label2" runat="server"></asp:Label></div>
    <asp:GridView ID="GridView2" runat="server" DataKeyNames="RowID" AutoGenerateColumns="False">
        <AlternatingRowStyle CssClass="AltRowStyle" />
            <HeaderStyle CssClass="thead" />
            <RowStyle CssClass="RowStyle" />
        <Columns>
            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateID" HeaderText="Inmate" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="30px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField>         
            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="RowID" HeaderText="RecptID" ReadOnly="True" ItemStyle-HorizontalAlign="left" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="50px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField> <%--  --%>       
            
                   <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ReceiptID" HeaderText="Receipt ID" ReadOnly="True" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField>
 
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="BookID" HeaderText="Ar Number" ReadOnly="True" SortExpression="Value_Integer" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>                         
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True" SortExpression="Description" >
                        <ItemStyle Height="20px" Width="300px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WRType" HeaderText="Type" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField><%-- --%>
                   
                    
                  <%--  <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Vendor" HeaderText="Vendor" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>--%>
                
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckAmt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="Right" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>

                    <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="DisplayCheckDate" HeaderText="CkDate" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>
                    
        </Columns>

        <EmptyDataTemplate>
                No checks were selected to clear.
                        
            </EmptyDataTemplate>
    </asp:GridView>
    <asp:Label ID="lblGrid2Label" runat="server"></asp:Label>  
    
    
    <asp:Panel ID="Panel3" runat="server">
        Check Cancel Reason: <asp:TextBox ID="txtCancelReason" runat="server"></asp:TextBox>
    </asp:Panel>
     
    <br /> 
    <asp:Button ID="Button1" runat="server" Text="Confirm" CssClass="SubmitButtonBlue" />
    <asp:Button ID="Button4" runat="server" Text="Continue" CssClass="SubmitButtonBlue" />
    
</asp:Panel>
        <br /><br />    
<div style="text-align:center">
<asp:Label ID="Label1" runat="server"></asp:Label></div>
<asp:gridview ID="GridView1" runat="server" DataKeyNames="RecptID" AutoGenerateColumns="False">
            <AlternatingRowStyle CssClass="AltRowStyle" />
            <HeaderStyle CssClass="thead" />
            <RowStyle CssClass="RowStyle" />
                       
                       
            <Columns>
                    <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                        <ItemStyle Width="50px" />
                    </asp:CommandField>
                                   
                                                         ItemStyle-CssClass="hiddencol"   --%>
                  <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateID" HeaderText="Inmate"  ReadOnly="True" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="30px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField>
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="RecptID" HeaderText="RecptID" ReadOnly="True" ItemStyle-HorizontalAlign="left" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="30px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField>
                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateReceiptID" HeaderText="Receipt ID" ReadOnly="True" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField>
                                    
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="AR Number" ReadOnly="True" SortExpression="Value_Integer" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>   
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>
                                      
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFirst" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                        <ItemStyle Height="20px" Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>
                   
                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WRType" HeaderText="My Type" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>  <%--  --%>

                 
                   

                    
                   <%-- <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkVendor" HeaderText="Money Order Vendor" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>--%>
                
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkAmt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="Right" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>

                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="DisplayCheckDate" HeaderText="CkDate" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>

                <asp:TemplateField HeaderText="Clear" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                    <ItemTemplate>
                        <asp:CheckBox ID="ckBoxDeposit" runat="server"  />
                    </ItemTemplate>
                </asp:TemplateField>

                

            </Columns>                            
                        
                        
            <EmptyDataTemplate>
                No checks were found to process.
                        
            </EmptyDataTemplate>
                        
                       
                        
    </asp:gridview>
<br /><br />
<asp:Button ID="Button2" runat="server" Text="Posted Deposit" CssClass="SubmitButtonBlue" />
<asp:Button ID="Button3" runat="server" Text="Cancel Deposit" CssClass="SubmitButtonBlue" />


<asp:Panel ID="Panel4" runat="server">
    <br /><br />
    <table>
        <tr>
            <td colspan="4">
                <asp:Label ID="Label3" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="width:70px">Arrest Number</td>
            <td style="width:80px">Amount</td>
            <td style="width:100px">Check Date</td>
            <td style="width:150px">Notes</td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="newNbr" runat="server" Width="50px"></asp:TextBox></td>
            <td>$ <asp:TextBox ID="newAmount" runat="server"  Width="50px"></asp:TextBox></td>
            <td>
                 <asp:TextBox Width="75px" ID="lblToday2" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="lblToday2" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" />
            </td>
            <td><asp:TextBox ID="newNotes" runat="server"   Width="300px"></asp:TextBox></td>
            <td><asp:Button ID="Button6" runat="server" Text="Add Check" CssClass="SubmitButtonBlue" /><asp:Button ID="Button7" runat="server" Text="Cancel" CssClass="SubmitButtonBlue" /></td>
        </tr>
    </table>

</asp:Panel>



<asp:Panel ID="Panel4AddChecks" runat="server">


<br /><br />
<asp:gridview ID="GridView3" runat="server" DataKeyNames="RecptID" AutoGenerateColumns="False">
            <AlternatingRowStyle CssClass="AltRowStyle" />
            <HeaderStyle CssClass="thead" />
            <RowStyle CssClass="RowStyle" />
                       
                       
            <Columns>
                   <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                        <ItemStyle Width="50px" />
                    </asp:CommandField>
                  <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateID" HeaderText="Inmate"  ReadOnly="True" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="hiddencol" SortExpression="OrderByNbr" >
                        <ItemStyle Width="30px" />
                        <HeaderStyle CssClass="hiddencol" />
                    </asp:BoundField>
                                    
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="AR Number" ReadOnly="True" SortExpression="Value_Integer" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>   
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>
                                      
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFirst" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                        <ItemStyle Height="20px" Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>
                   
                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WRType" HeaderText="My Type" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>  <%--  --%>

                 
                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkAmt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="Right" SortExpression="OrderByNbr" >
                        <ItemStyle Width="100px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>

                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="DisplayCheckDate" HeaderText="CkDate" ReadOnly="True" SortExpression="OrderByNbr" >
                        <ItemStyle Width="150px" />
                        <HeaderStyle CssClass="thead" />
                    </asp:BoundField>

            </Columns>                            
                        

    </asp:gridview>
</asp:Panel>
