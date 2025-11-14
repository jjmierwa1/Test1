<%@ Control Language="VB" AutoEventWireup="false" CodeFile="InmateCharges.ascx.vb" Inherits="UserControls_InmateCharges" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
    <asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
    <asp:Label ID="hdnInmateDBID" runat="server"></asp:Label>
<br />
</asp:Panel>


          <table>
            <tr>
                <td style="width:550px;"><asp:Label ID="Label1" runat="server"></asp:Label><br />
                        <asp:Label ID="Label2" runat="server"></asp:Label><br /></td>
                <td  style="width:250px;"">
                    <asp:Button ID="Button1" runat="server" Text="Update from Ileads" />
                </td>
            </tr>
        </table>
 <br />

    <asp:Panel ID="Panel1" runat="server">
          <asp:Label ID="lblGrid2Label" runat="server"></asp:Label>      
         <asp:gridview ID="GridView1" runat="server" DataKeyNames="ChargeID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                                                      --%>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FCCIRCNO" HeaderText="FCCIRCNO" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_Num" HeaderText="Book_Num" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_ID" HeaderText="Book_ID" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="arre_id" HeaderText="arre_id" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="charge" HeaderText="charge" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="280px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdt" HeaderText="Add Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="updtby" HeaderText="Add By" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            No records found.
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>

    </asp:Panel>

