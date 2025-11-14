<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="RptProcessing.aspx.vb" Inherits="RptProcessing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


<asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnServerID" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server"></asp:Label></h1>
</div>

<div id="box">
            <table>
                <tr>
                    <td style="width:10px;"></td>
                    <td style="width:960px;">

            <asp:Panel ID="Panel1" runat="server">
                <table>
                    <tr>
                        <td>Check Number</td>
                        <td>
                            <asp:TextBox ID="txtCheckNbr" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Inmate</td>
                        <td><asp:TextBox ID="txtInmate" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Vendor</td>
                        <td><asp:TextBox ID="txtVendor" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" /></td>
                    </tr>
                </table>
            </asp:Panel>


            <asp:Panel ID="Panel4" runat="server">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </asp:Panel>

            <asp:Panel ID="Panel2" runat="server">
                 <br />
                    <asp:GridView ID="GridView2" runat="server" DataKeyNames="CheckNbr" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckNbr" HeaderText="CheckNbr" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="VendorName" HeaderText="VendorName" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="250px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctID" HeaderText="AcctID" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkDate" HeaderText="CkDate" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkAmount" HeaderText="CkAmount" ReadOnly="True" ItemStyle-HorizontalAlign="right"  SortExpression="OrderByNbr" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest #" ReadOnly="True" ItemStyle-HorizontalAlign="right"  SortExpression="OrderByNbr" >
                                        <ItemStyle Width="60px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFirst" HeaderText="Inmate First" ReadOnly="True" ItemStyle-HorizontalAlign="right"  SortExpression="OrderByNbr" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Inmate Last" ReadOnly="True" ItemStyle-HorizontalAlign="right"  SortExpression="OrderByNbr" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmatePayAmt" HeaderText="Inmate Amt" ReadOnly="True" ItemStyle-HorizontalAlign="right"  SortExpression="OrderByNbr" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                        </Columns>
                        
                 </asp:GridView>
                     <br /><br />
            </asp:Panel>
            <asp:Panel ID="Panel3" runat="server">
                
                <br />
                    <asp:GridView ID="GridView1" runat="server" DataKeyNames="Inmateid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="book_no" HeaderText="book_no" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="FirstName" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="LastName" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="HomePh" HeaderText="HomePh" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                   
                        </Columns>

                 </asp:GridView>
                     <br /><br />
            </asp:Panel>


           <asp:Panel ID="Panel5" runat="server">
                
                <br />
                    <asp:GridView ID="GridView3" runat="server" DataKeyNames="AcctDBID" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Select" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Acct_ID" HeaderText="book_no" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="FirstName" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="250px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                                                       
                        </Columns>

                 </asp:GridView>
                     <br /><br />
            </asp:Panel>


           <asp:Panel ID="Panel6" runat="server">
               <br /><br />
               <table>
                   <tr>
                       <td style="width:200px">Check Number</td>
                       <td><asp:Label ID="lblCkNbr" runat="server"></asp:Label></td>
                   </tr>
                   <tr>
                       <td>Vendor</td>
                       <td><asp:Label ID="lblVendor" runat="server"></asp:Label></td>
                   </tr>
                    <tr>
                       <td>Check Amount</td>
                       <td>$ <asp:Label ID="lblCkAmt" runat="server"></asp:Label></td>
                   </tr>
               </table>
                <br />
                    <asp:GridView ID="GridView4" runat="server" DataKeyNames="CkLnDBID" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Select" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Book No" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFirst" HeaderText="Inmate First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Inmate Last" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmatePayAmt" HeaderText="PayAmt" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  
                                   <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Code" HeaderText="Trans Code" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessorID" HeaderText="ProcessorID" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                                                                        
                        </Columns>

                 </asp:GridView>
               <table>
                   <tr>
                       <td style="width:60px"></td>
                       <td style="width:100px"></td>
                       <td style="width:150px"></td>
                       <td style="width:150px;text-align:right">Total:</td>
                       <td style="width:100px;text-align:right">
                           $ <asp:Label ID="Label1" runat="server"></asp:Label>
                       </td>
                       <td style="width:100px"></td>
                   </tr>
               </table>
                     <br /><br />
            </asp:Panel>
                    </td>
                  </tr>
            </table>

</div>

    </td>
  </tr>
</table>

</asp:Content>

