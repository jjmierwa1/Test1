<%@ Control Language="VB" AutoEventWireup="false" CodeFile="CkBatchlist.ascx.vb" Inherits="UserControls_CkBatchlist" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
    <asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
    <asp:Label ID="hdnRowID" runat="server"></asp:Label>
</asp:Panel>

<div style="text-align:center">
<asp:LinkButton ID="LinkButton1" runat="server">Return To Menu</asp:LinkButton><br /><br />
</div>


<asp:GridView ID="GridView2" runat="server" DataKeyNames="ProcessID" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <%--<asp:CommandField ShowSelectButton="True" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessID" HeaderText="ProcessID" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="30px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessDate" HeaderText="Deposit Date" HtmlEncode="false" dataformatstring="{0:MM/dd/yyyy}"  ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EffDt" HeaderText="EffDt" ReadOnly="True" SortExpression="OrderByNbr" >
                    <ItemStyle Width="200px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                   
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Updtby" HeaderText="Updated By" ReadOnly="True" SortExpression="OrderByNbr" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                 
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessName" HeaderText="Batch Type" ReadOnly="True" SortExpression="OrderByNbr" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="batchtotal" HeaderText="Deposit Amount" ReadOnly="True" ItemStyle-HorizontalAlign="Right" SortExpression="OrderByNbr" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>

                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                     <asp:HyperLink ID="HyperLink2" runat="server"></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>                    
    </Columns>

    <EmptyDataTemplate>
            No records were selected.
                        
        </EmptyDataTemplate>
</asp:GridView>