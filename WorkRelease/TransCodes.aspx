<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="TransCodes.aspx.vb" Inherits="TransCodes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

<asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnRowID" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="System Trans Code Information"></asp:Label></h1>
</div>

<div id="box">
    <table>
            <tr>
                <td style="width:10px;"></td>
                <td style="width:950px;">

                    <asp:Panel ID="Panel1" runat="server">
                                            <br /> <br />

                        <asp:LinkButton ID="LinkButton1" runat="server">Add Account</asp:LinkButton>
                        <br /> <br />
                    <asp:GridView ID="GridView2" runat="server" DataKeyNames="xlatdbid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Transcodedescr" HeaderText="Processid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="250px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="trancode" HeaderText="Frequency" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="typedescr" HeaderText="Start Date" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                    
                                   
                        </Columns>

                    </asp:GridView>
                     <br /><br />


                    </asp:Panel>

                    <asp:Panel ID="Panel2" runat="server">
                        <br /><br />
                        <table>
                            <tr>
                                <td style="width:150px">Description</td>
                                <td style="height:25px;width:250px">
                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox></td>
                            </tr>
                             <tr>
                                <td>Trans Code</td>
                                <td style="height:25px">
                                    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>Type</td>
                                <td style="height:25px">
                                    <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                                        <asp:ListItem Text="Expenses" Value="E"></asp:ListItem>
                                        <asp:ListItem Text="Deposits" Value="D"></asp:ListItem>
                                        <asp:ListItem Text="Arrearage" Value="A"></asp:ListItem>
                                    </asp:RadioButtonList></td>
                            </tr>
                            <tr>
                                <td></td>
                                <td style="height:25px">
                                    <asp:Button ID="Button1" runat="server" Text="Save" />
                                    <asp:Button ID="Button2" runat="server" Text="Update" />
                                    <asp:Button ID="Button3" runat="server" Text="Delete" />
                                    <asp:Button ID="Button4" runat="server" Text="Cancel" />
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

