<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_AccrualDeposit.aspx.vb" Inherits="Rpt_AccrualDeposit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <table>
        <tr>
            <td>
                <asp:CheckBox ID="CheckBox1" runat="server" /> View only Active Inmates (Uncheck to view all)</td>
        </tr>
        <tr>
            <td> <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                    <asp:ListItem Text="Arrearages" Value="A" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Security Deposit" Value="S"></asp:ListItem>
                    <asp:ListItem Text="Balance Hold" Value="H"></asp:ListItem>
                </asp:RadioButtonList></td>
            <td> <asp:Button ID="Button1" runat="server" Text="Run Report" CssClass="SubmitButtonBlue" /></td>
        </tr>
    </table>
   

   

    <asp:Panel ID="Panel1" runat="server">
    <br /> <br />

         <div style="text-align:left">
            <asp:Label ID="Label3" runat="server" CssClass="SaveConfirmBlue"></asp:Label> <br />
             <asp:Label ID="Label1" runat="server" CssClass="SaveConfirmBlue"></asp:Label> <br />
             <asp:Label ID="Label2" runat="server" CssClass="SaveConfirmBlue"></asp:Label>
             <br />
        </div>

<asp:GridView ID="GridView2" runat="server" DataKeyNames="Inmateid" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
               <%-- <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Book_No" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="180px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>   
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="TypeDescr" HeaderText="Type" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                        
                <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right" DataField="Balance" HeaderText="Balance" ReadOnly="True" SortExpression="Description" >
                    <ItemStyle Height="20px" Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
              

                                   
    </Columns>

</asp:GridView>
    <br /><br />
    </asp:Panel>
</asp:Content>

