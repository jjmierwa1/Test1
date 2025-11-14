<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="DepositReceipt.aspx.vb" Inherits="Reports_DepositReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

        <div id="content">
        <table>
            <tr><td class="tableBackground">


   <table>
             <tr>
                <td colspan="2" style="width:600px">
                          <div style="text-align:center"><strong>Work Release Check Deposit Batch</strong></div>
 
                </td>
            </tr>
             <tr>
                 <td><br /><br /></td>
             </tr>

         <tr>
            <td style="height:20px;width:130px;"><strong>Print Date</strong></td>
            <td style="width:900px">
                <asp:Label ID="lblPrintDt" runat="server" Text="Label"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px;width:130px;"><strong>Batch Number</strong></td>
            <td style="width:900px">
                <asp:Label ID="Label2" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td style="height:20px;width:130px;"><strong>Batch Type</strong></td>
            <td style="width:900px">
                <asp:Label ID="Label5" runat="server"></asp:Label></td>
        </tr>

       <tr>
            <td style="height:20px;width:130px;"><strong>Processed By</strong></td>
            <td style="width:900px">
                <asp:Label ID="Label4" runat="server"></asp:Label></td>
        </tr>

       <tr>
            <td style="height:20px;width:130px;"><strong>Deposit Date</strong></td>
            <td style="width:900px">
                <asp:Label ID="Label3" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td style="height:20px" colspan="2">
                          <asp:GridView ID="GridView2" runat="server" DataKeyNames="RowID" AutoGenerateColumns="False">
                                        <AlternatingRowStyle CssClass="AltRowStyle" />
                                            <HeaderStyle CssClass="thead" />
                                            <RowStyle CssClass="RowStyle" />
                            <Columns>
                                       <%-- <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateID" HeaderText="Inmate" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                                    <ItemStyle Width="30px" />
                                                    <HeaderStyle CssClass="thead" />
                                                </asp:BoundField>         
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="RowID" HeaderText="RecptID" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                                    <ItemStyle Width="30px" />
                                                    <HeaderStyle CssClass="thead" />
                                                </asp:BoundField>   --%>                      
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ReceiptID" HeaderText="Receipt ID" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="80px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>        
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="BookID" HeaderText="Arrest No." ReadOnly="True" SortExpression="Value_Integer" >
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>                         
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True" SortExpression="Description" >
                                            <ItemStyle Height="20px" Width="170px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WRType" HeaderText="Type" ReadOnly="True" SortExpression="Description" >
                                            <ItemStyle Height="20px" Width="100px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ReceiptDate" HeaderText="Receipt Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="100px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckDate" HeaderText="Check Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="100px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                       
                
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckAmt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="Right" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="100px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="status" HeaderText="Status" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="30px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Notes" HeaderText="Notes" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="200px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                    
                            </Columns>

                            <EmptyDataTemplate>
                                    No records were selected.
                        
                                </EmptyDataTemplate>
                        </asp:GridView>

                <br /><br />
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                <br /><br />
 
             </td>
        </tr>
     </table>


             </td></tr>
        </table>

    </div>


</asp:Content>

