<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Accounts.aspx.vb" Inherits="Accounts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


<asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnServerID" runat="server"></asp:Label>
   <asp:Label ID="hdnReceiptID" runat="server"></asp:Label>
    <asp:Label ID="hdnAcctID" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Accounts"></asp:Label></h1>
</div>

<div id="box">
    <table>
        <tr>
            <td style="width:10px;"></td>
            <td style="width:950px;">


    <asp:Panel ID="Panel1" runat="server">
        <table>
            <tr>
                <td>Search <asp:Label ID="Label1" runat="server"></asp:Label></td>
                <td>
                  
                </td>
            </tr>
        <tr>
            <td>Account</td>
             <td><asp:TextBox ID="txtSearch" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Name</td>
             <td><asp:TextBox ID="txtSearch1" runat="server"></asp:TextBox></td>
        </tr>
       <%-- <tr>
            <td>First</td>
             <td><asp:TextBox ID="txtSearch2" runat="server"></asp:TextBox></td>
        </tr>--%>
            <tr>
                <td></td>
                <td>
                     <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="SubmitButtonBlue" />
                    <asp:Button ID="btnAdd" runat="server" Text="Add Account" CssClass="SubmitButtonBlue" />
                </td>
            </tr>


        </table>
        <br /><br />
    </asp:Panel>

    <asp:Panel ID="Panel2" runat="server">
                <asp:Label ID="Label3" runat="server"></asp:Label>    
                <asp:gridview ID="GridView3" runat="server" DataKeyNames="acctdbid" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Acct_id" HeaderText="Acct" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                               
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Name" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Address1" HeaderText="Address" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                            
                            
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                             <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Zip" HeaderText="Zip" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="UniversalAcct" HeaderText="Combine" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="40px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                </asp:gridview>
    </asp:Panel>

<asp:Panel ID="Panel3" runat="server"> 
     <table>
        <tr>
            <td></td>
             <td colspan="2">
                 <asp:LinkButton ID="lnkCancelReturn" runat="server">Return Schedule Charges</asp:LinkButton></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:Label ID="lblMessageAcct" runat="server"></asp:Label></td>
        </tr>
         <tr>
            <td style="height:25px">Combine Checks</td>
            <td>
                <asp:RadioButtonList ID="UniversalAccount" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                </asp:RadioButtonList></td>
        </tr>

        <tr>
            <td style="height:25px">Print Account</td>
            <td>
                <asp:RadioButtonList ID="printacct" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                </asp:RadioButtonList> <asp:Label ID="Label5" runat="server" Text="(set to no for contra accounts)"></asp:Label> </td>
        </tr>

        <tr>
            <td style="width:200px">Account Number</td>
            <td style="width:600px">
                <asp:TextBox ID="txtAcctNbr" runat="server" Width="260px"></asp:TextBox></td>
        </tr>


       <tr>
            <td style="height:25px">Account Name</td>
            <td>
                <asp:TextBox ID="txtAcctName" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
       <tr>
            <td style="height:25px">Address 1</td>
            <td>
                <asp:TextBox ID="txtAddress1" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
        <tr>
            <td style="height:25px">Address 2</td>
            <td>
                <asp:TextBox ID="txtAddress2" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
        <tr>
            <td style="height:25px">Zip</td>
            <td>
                <asp:TextBox ID="txtZip" runat="server" Width="60px"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton2" runat="server">Search</asp:LinkButton>
            </td>
        </tr>

<asp:Panel ID="Panel5" runat="server">
        <tr>
            <td style="text-align:right"><asp:Label ID="Label4" runat="server" Text="Search City/Zip"></asp:Label>  </td>
            <td>
                <asp:TextBox ID="txtSrchCity" runat="server"  Width="200px"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;<asp:Button ID="btnSearchCity" runat="server" Text="search" CssClass="SubmitButtonBlue" />
            </td>
        </tr>

        <tr>
            <td></td>
            <td>
                <asp:Label ID="Label2" runat="server"></asp:Label>    
                <asp:gridview ID="GridView1" runat="server" DataKeyNames="ZipID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                      
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ZipCode" HeaderText="Zip" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                               
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                         </asp:gridview>
                        

            </td>
        </tr>
</asp:Panel>

        <tr>
            <td style="height:25px">City</td>
            <td>
                <asp:Label ID="lblCity" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:25px">State</td>
            <td>
                <asp:Label ID="lblState" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td></td>
             <td>
                 <asp:Button ID="btnAddAcct" runat="server" Text="Add Account" CssClass="SubmitButtonBlue" />
                 <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="SubmitButtonBlue" />
                 <asp:Button ID="btnCancelAcct" runat="server" Text="Cancel" CssClass="SubmitButtonBlue" /></td>
        </tr>

    </table>
</asp:Panel>
            </td>
          </tr>
    </table>

</div>

    </td>
  </tr>
</table>

</asp:Content>

