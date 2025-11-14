<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="Transactions.aspx.vb" Inherits="Reports_Transactions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <br /><br />

    <div align="center"><strong>Transaction Detail Listing</strong></div>


    <asp:Panel ID="Panel1" runat="server">
        <asp:Label ID="hdnInmateid" runat="server"></asp:Label>
        </asp:Panel>

    Transactions Filter: <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true">
        <asp:ListItem Text="Arearages" Value="All"></asp:ListItem>
        <asp:ListItem Text="Balance Hold" Value="BH"></asp:ListItem>
        <asp:ListItem Text="Security Deposit" Value="SD"></asp:ListItem>
    </asp:DropDownList>
    <br /><br />
    <asp:Label ID="Label1" runat="server"></asp:Label>
    <br />
         <asp:gridview ID="GridView1" runat="server" DataKeyNames="ckTransDBID" AutoGenerateColumns="False" >
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                   
                                                                      --%>
                                                    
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
</asp:Content>

