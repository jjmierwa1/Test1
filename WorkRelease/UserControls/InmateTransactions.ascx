<%@ Control Language="VB" AutoEventWireup="false" CodeFile="InmateTransactions.ascx.vb" Inherits="UserControls_InmateTransactions" %>

<asp:Panel ID="Panel3" runat="server">
    <asp:Label ID="hdnBatchId" runat="server"></asp:Label>
     <asp:Label ID="hdnInmateID" runat="server"></asp:Label>
</asp:Panel>

   <asp:Panel ID="Panel1" runat="server">

       <table>
           <tr>
               <td style="width:400px">
                    <asp:Label ID="Label3" runat="server"></asp:Label><br />
                    <asp:Label ID="Label4" runat="server"></asp:Label><br /><br />
                    Transactions Greater Than: <asp:TextBox Width="75px" ID="txtRptDate5" runat="server"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender34" runat="server" TargetControlID="txtRptDate5" CssClass="cal_Theme1" PopupButtonID="Img22" Enabled="True" />
                             <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img22" />
                    <asp:Button ID="Button1" runat="server" Text="Find Transactions" />
                </td>
               <td style="width:400px">
                   <asp:HyperLink ID="HyperLink1" runat="server">Statement</asp:HyperLink>
               </td>
           </tr>
       </table>


    </asp:Panel>


<asp:Panel ID="panel4" runat="server">
   
    <br /><br />
    <asp:Label ID="Label2" runat="server" Text="Inmate Balances:"></asp:Label><br />






             <asp:gridview ID="GridView2" runat="server" DataKeyNames="inmateID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                   
                                                                      --%>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Deposits" HeaderText="Deposits" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Expenses" HeaderText="Expenses" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Accruals" HeaderText="Arrearages" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SecurityDeposit" HeaderText="Security Deposit" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="BalanceHold" HeaderText="Balance Hold" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            No balances were found.
                        
                        </EmptyDataTemplate>
                       
                </asp:gridview>
    <br /><br />
</asp:Panel>

    <asp:Panel ID="Panel2" runat="server">
         <asp:Label ID="Label1" runat="server"></asp:Label>
        <br /><br />  
      <asp:ObjectDataSource ID="myTransactions" runat="server" SelectMethod="InmateTransactions"  TypeName="WrkRelFunctions">
                <SelectParameters>
                <asp:ControlParameter ControlID="txtRptDate5" DefaultValue="" Name="myDate" 
                                   Type="DateTime" />
                <asp:Parameter DefaultValue="0" Type="string" Name="InmateID">
                  </asp:Parameter>
                </SelectParameters>
      </asp:ObjectDataSource>
        
          
          <asp:Label ID="lblGrid2Label" runat="server"></asp:Label>      
         <asp:gridview ID="GridView1" runat="server" DataKeyNames="ckTransDBID" AutoGenerateColumns="False" DataSourceID="myTransactions" AllowSorting="true">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                   
                                                                      --%>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" Visible="false" DataField="SortDate" HeaderText="SortDate" ReadOnly="True" SortExpression="SortDate" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField> 
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessID" HeaderText="ProcessID" ReadOnly="True" SortExpression="ProcessID" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Ckdate" HeaderText="Ck Date" ReadOnly="True" SortExpression="SortDate" >
                                    <ItemStyle Height="20px" Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Code" HeaderText="Transcode" ReadOnly="True" SortExpression="Trans_Code" >
                                    <ItemStyle Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="TransCodeDescr" HeaderText="Description" ReadOnly="True" SortExpression="TransCodeDescr" >
                                    <ItemStyle Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctNbr" HeaderText="Acct Nbr" ReadOnly="True" SortExpression="AcctNbr" >
                                    <ItemStyle Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Paid To" ReadOnly="True" SortExpression="AcctName" >
                                    <ItemStyle Width="160px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Note" HeaderText="Notes" ReadOnly="True" SortExpression="Trans_Note" >
                                    <ItemStyle Width="160px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="PayAmt" HeaderText="Amount" ReadOnly="True" SortExpression="PayAmt" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            No transactions were found.
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>

    </asp:Panel>