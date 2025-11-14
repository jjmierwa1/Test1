<%@ Control Language="VB" AutoEventWireup="false" CodeFile="Inmatesearch.ascx.vb" Inherits="UserControls_Inmatesearch" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnBookNbr" runat="server"></asp:Label>
    <asp:Label ID="hdnRowID" runat="server"></asp:Label>
</asp:Panel>

<asp:Panel ID="Panel1Search" runat="server">
    <table>
        <tr>
            <td colspan="2">
                <asp:LinkButton ID="lnkListChecks" runat="server">View Unprocessed Checks</asp:LinkButton><br /><br /></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:Label ID="Label3" runat="server"></asp:Label></td>
        </tr>
        <tr>
             <td style="width:100px;vertical-align:top;text-align:right;">Search</td>
            <td style="width:600px">
                <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="SubmitButtonBlue" />
                <asp:RadioButtonList ID="rbnsearch" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Account" Value="A" Selected="True"></asp:ListItem>
                     <asp:ListItem Text="Name" Value="D"></asp:ListItem>
                    <asp:ListItem Text="Both" Value="B"></asp:ListItem>
                </asp:RadioButtonList>

    
            </td>
        </tr>
        <tr>
            <td><br /></td>
        </tr>
    </table>
</asp:Panel>

<asp:Panel ID="Panel2DisplayGrid" runat="server">
    <asp:Label ID="Label2" runat="server"></asp:Label>
            <asp:gridview ID="GridView1" runat="server" DataKeyNames="InmateID" AutoGenerateColumns="False">
                <AlternatingRowStyle CssClass="AltRowStyle" />
                <HeaderStyle CssClass="thead" />
                <RowStyle CssClass="RowStyle" />
                       
                       
                <Columns>
                        <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                            <ItemStyle Width="50px" />
                        </asp:CommandField>
                                
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="BookNo" ReadOnly="True" SortExpression="Value_Integer" >
                            <ItemStyle Width="70px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>                         
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                            <ItemStyle Height="20px" Width="100px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                            <ItemStyle Width="100px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WorkPH" HeaderText="WorkPh" ReadOnly="True" SortExpression="Value_Number" >
                            <ItemStyle Width="80px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CellPH" HeaderText="Cell" ReadOnly="True" SortExpression="Value_Number" >
                            <ItemStyle Width="80px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Street1" HeaderText="Street" ReadOnly="True" SortExpression="Value_Text" >
                            <ItemStyle Width="130px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Text" >
                            <ItemStyle Width="100px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="False" SortExpression="Value_LongText" >
                            <ItemStyle Width="60px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                </Columns>                            
                        
                        
        </asp:gridview>

</asp:Panel>




<asp:Panel ID="Panel1" runat="server">


    <asp:Panel ID="Panel2" runat="server">
        Reason for cancellation: <asp:TextBox ID="TextBox1" runat="server" Width="400px"></asp:TextBox><asp:Button ID="Button1" runat="server" Text="Post" />
    </asp:Panel>


    <asp:Label ID="Label1" runat="server"></asp:Label><br />
     <asp:LinkButton ID="LinkButton1" runat="server">Return To Search</asp:LinkButton><br /><br />
    <asp:gridview ID="GridView2" runat="server" DataKeyNames="RecptID" AutoGenerateColumns="False">
                <AlternatingRowStyle CssClass="AltRowStyle" />
                <HeaderStyle CssClass="thead" />
                <RowStyle CssClass="RowStyle" />
                       
                       
                <Columns>
                        <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" SelectText="Delete Check" ShowEditButton="False" >
                            <ItemStyle Width="90px" />
                        </asp:CommandField>
                                
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="BookNo" ReadOnly="True" SortExpression="Value_Integer" >
                            <ItemStyle Width="100px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>                         
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFIrst" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                            <ItemStyle Height="20px" Width="150px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                            <ItemStyle Width="150px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="INMATERECEIPTID" HeaderText="ReceiptID" ReadOnly="True" SortExpression="Value_Number" >
                            <ItemStyle Width="100px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckDate" HeaderText="CK Date" ReadOnly="True" SortExpression="Value_Number" >
                            <ItemStyle Width="100px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right" DataField="CkAmt" HeaderText="Amount" ReadOnly="True" SortExpression="Value_Number" >
                            <ItemStyle Width="80px" />
                            <HeaderStyle CssClass="thead" />
                        </asp:BoundField>
                       
                </Columns>                            
                        
                        
        </asp:gridview>

<br /><br />
</asp:Panel>
