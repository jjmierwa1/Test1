<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="ckReport_Acct.aspx.vb" Inherits="Reports_ckReport_Acct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <h3>Check Detail Report</h3>

    <asp:Panel ID="Panel3" runat="server">
        <asp:Label ID="Label2" runat="server"></asp:Label>
    </asp:Panel>


    <asp:Panel ID="Panel1" runat="server">
        <table>
                <tr>
                    <td></td>
                    <td>
                        <asp:LinkButton ID="LinkButton3" runat="server">Return Menu</asp:LinkButton></td>
                </tr>
            <tr>
                <td>Start Date:</td>
                <td><asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="../images/Calendar_scheduleHS.png" id="Img1" /></td>
            </tr>
             <tr>
                <td>End Date:</td>
                <td><asp:TextBox Width="75px" ID="txtEndDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtEndDate" CssClass="cal_Theme1" PopupButtonID="Img2" Enabled="True" />
                 <img alt="Click" src="../images/Calendar_scheduleHS.png" id="Img2" /></td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:Button ID="Button1" runat="server" Text="Run Report" /></td>
            </tr>
        </table>
    </asp:Panel>


    <asp:Panel ID="Panel2" runat="server">

                               <br />
                    <strong><asp:Label ID="Label3" runat="server"></asp:Label></strong>
                    <br /><br />
                    <asp:LinkButton ID="LinkButton1" runat="server">Export Report</asp:LinkButton>&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton2" runat="server">Criteria</asp:LinkButton>
                    <asp:GridView ID="GridView1" runat="server" DataKeyNames="Processid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                   <%-- <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckNbr" HeaderText="Check" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkAmount" HeaderText="Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="90px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkDate" HeaderText="CK Date" ItemStyle-HorizontalAlign="center" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Paid To" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="250px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Address1" HeaderText="Address" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="200px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="60px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Zip" HeaderText="Zip" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                   
                        </Columns>

                        <EmptyDataTemplate>
                                No records were selected.
                        
                            </EmptyDataTemplate>
                    </asp:GridView>
                     <br /><br />

                    <strong><asp:Label ID="Label1" runat="server"></asp:Label></strong>
                    <br /><br />
    </asp:Panel>

</asp:Content>

