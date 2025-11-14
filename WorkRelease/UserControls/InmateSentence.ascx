<%@ Control Language="VB" AutoEventWireup="false" CodeFile="InmateSentence.ascx.vb" Inherits="UserControls_InmateSentence" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
    <asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
    <asp:Label ID="hdnInmateDBID" runat="server"></asp:Label>
<br />
</asp:Panel>


    <asp:Panel ID="Panel1" runat="server">

        <table>
            <tr>
                <td style="width:550px;"> <asp:Label ID="Label1" runat="server"></asp:Label><br />
                        <asp:Label ID="Label2" runat="server"></asp:Label><br /></td>
                <td  style="width:250px;"">
                    <asp:Button ID="Button1" runat="server" Text="Update from Ileads" />
                </td>
            </tr>
        </table>
         <br />
            
          <asp:Label ID="lblGrid2Label" runat="server"></asp:Label>      
         <asp:gridview ID="GridView1" runat="server" DataKeyNames="sentenceID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                   
                                                                      --%>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_ID" HeaderText="Book_ID" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SentDate" HeaderText="SentDate" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SentYear" HeaderText="Years" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SentMonth" HeaderText="Months" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SentDay" HeaderText="Days" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="MinRelDate" HeaderText="MinRelDate" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="MaxRelDate" HeaderText="MaxRelDate" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SentNote" HeaderText="SentNote" ReadOnly="True" SortExpression="OrderByNbr" >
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
