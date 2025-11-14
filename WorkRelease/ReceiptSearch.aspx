<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ReceiptSearch.aspx.vb" Inherits="ReceiptSearch" %>
<%@ Register src="~/UserControls/CkBatchList.ascx" tagPrefix="uc1" tagName="CkBatchList"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

 
    <table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Deposit Search"></asp:Label></h1>
</div>

<div id="box">
          <table>
                <tr>
                    <td style="width:10px;"></td>
                    <td style="width:960px;">

            <asp:Panel ID="Panel1" runat="server">
                <table>
                    <tr>
                        <td>Inmate Receipt ID or Arrest Number</td>
                        <td>
                            <asp:TextBox ID="txtReceiptID" runat="server"></asp:TextBox> <asp:Button ID="btnSearch" runat="server" Text="Search" />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton1" runat="server">Print Batch</asp:LinkButton>

                        </td>
                    </tr>
                   <tr>
                       <td></td>
                       <td>
                           <asp:Label ID="lblMessage" runat="server"></asp:Label></td>
                   </tr>

                </table>
            </asp:Panel>


            <asp:Panel ID="Panel2" runat="server">
                <asp:Label ID="Label1" runat="server" ></asp:Label>
                          <asp:GridView ID="GridView2" runat="server" DataKeyNames="ReceiptID" AutoGenerateColumns="False">
                                        <AlternatingRowStyle CssClass="AltRowStyle" />
                                            <HeaderStyle CssClass="thead" />
                                            <RowStyle CssClass="RowStyle" />
                            <Columns>
                  
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" Visible="True" DataField="RowID" HeaderText="" ReadOnly="True" SortExpression="Value_Integer" >
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField> 
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateID" HeaderText="Inmate" ReadOnly="True" SortExpression="Value_Integer" >
                                            <ItemStyle Width="60px" />
                                            <ItemStyle CssClass="hiddencol" />
                                            <HeaderStyle CssClass="hiddencol" />
                                        </asp:BoundField> 
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True" SortExpression="Value_Integer" >
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>                         
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True" SortExpression="Description" >
                                            <ItemStyle Height="20px" Width="200px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ReceiptID" HeaderText="Receipt ID" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="80px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Vendor" HeaderText="Vendor" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="150px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckDateDisplay" HeaderText="Check Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="100px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkNbr" HeaderText="Money CkNbr" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="80px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                
                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckAmt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="Right" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="100px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>

                                        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="StatusDescr" HeaderText="CheckStatus" ReadOnly="True" SortExpression="OrderByNbr" >
                                            <ItemStyle Width="80px" />
                                            <HeaderStyle CssClass="thead" />
                                        </asp:BoundField>
                    
                             <%-- <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>  --%>  



                           </Columns>

                            <EmptyDataTemplate>
                                    No receipt was found
                        
                                </EmptyDataTemplate>
                        </asp:GridView>

            </asp:Panel>



          <asp:Panel ID="Panel3" runat="server">
            <br /><br />
            <table>
                <tr>
                    <td style="width:50px;"></td>
                    <td style="width:850px;">       
                        <uc1:CkBatchList ID="CkBatchList1" runat="server" />
                    </td>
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


