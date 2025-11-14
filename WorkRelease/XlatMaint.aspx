<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="XlatMaint.aspx.vb" Inherits="XlatMaint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<%--<div id="subheader">
	<h1 class="subheaderText">Maintain Translate Values</h1>
</div>--%>

<div id="subheader">
    <h1 class="subheaderText">Maintain Translate Values</h1>
</div>

<div id="box">  

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:870px">
        <%--/************************************Put Page Info Here*********************************************/--%>

<asp:Panel ID="Panel3" runat="server">
            
    <table>
        <tr>
            <td></td>
            <td>
                <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" DataTextField="Description" DataValueField="Value_Text">
                    </asp:DropDownList>
            </td>
            <td valign="top"></td>
        </tr>
    </table>

</asp:Panel>

<table>
    
    <tr>
        <td>
            
            <asp:Panel ID="Panel1" runat="server">
                      
                    <table>
                        <tr>
                            <td style="width:500px"><asp:Label ID="Label1" runat="server"></asp:Label></td>
                            <td style="width:200px" align="right">
                            <asp:LinkButton ID="lnkAddRecord" runat="server">Add Record</asp:LinkButton>
                            &nbsp; &nbsp;&nbsp;
                            <asp:LinkButton ID="lnkExportExcel" runat="server">Export Excel</asp:LinkButton></td>
                        </tr>
                    </table>
            
                      <br />   
                   <asp:gridview ID="GridView1" runat="server" DataKeyNames="XlatDBID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="70px" />
                                </asp:CommandField>
                                                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Description" HeaderText="Description" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="OrderByNbr" HeaderText="Order By" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Value_Integer" HeaderText="Integer" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Value_Number" HeaderText="Decimal" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Value_Text" HeaderText="Shrt Text" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Value_LongText" HeaderText="Long Text" ReadOnly="False" SortExpression="Value_LongText" >
                                    <ItemStyle Width="300px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:120px" class="thead">Employee</td>
                                    <td style="width:80px" class="thead">Start</td>
                                    <td style="width:80px" class="thead">End</td>
                                    <td style="width:90px" class="thead">Leave</td>
                                    <td style="width:300px" class="thead">Comments</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="3">No leave found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>

            </asp:Panel>

            <asp:Panel ID="Panel2" runat="server">

            <table>
                <tr>
                    <td style="width: 150px;"></td>
                    <td style="width: 600px;" >
                <table class="TableDefault" style="width: 550px; height: 239px;">
                   <%-- <tr>
                        <td></td>
                        <td>
                            <asp:LinkButton ID="lnkInsert" runat="server">Add Another</asp:LinkButton>
                            &nbsp; &nbsp;&nbsp;
                            <asp:LinkButton ID="lnkSearch" runat="server">Return</asp:LinkButton></td>
                    </tr>--%>
                    <tr>
                        <td valign="top" style="height: 25px;">
                            </td>
                        <td valign="top">
                            <asp:Label ID="lblMessage" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            </td>
                        <td valign="top">
                            <asp:Label ID="lblSystemID" runat="server" Width="163px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 200px;height: 25px;" valign="top">
                        Translate Name:
                            </td>
                        <td style="width: 400px;" valign="top">
                            <asp:Label ID="lblTranslateName" runat="server"></asp:Label></td>
                    </tr>
                                        
                    <tr>
                        <td valign="top">
                            Description:</td>
                        <td valign="top">
                            <asp:TextBox ID="Description" MaxLength="100" runat="server" Width="200px"></asp:TextBox></td>
                    </tr>
                                        
                    <tr>
                        <td valign="top">
                            Sort Order Nbr:</td>
                        <td valign="top">
                            <asp:TextBox ID="OrderByNbr" runat="server" Width="75px"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            Value Text:</td>
                        <td valign="top">
                            <asp:TextBox ID="Value_Text" MaxLength="75" Width="200px" runat="server"></asp:TextBox></td>
                    </tr>
                        <tr>
                        <td valign="top">
                            Value Integer:</td>
                        <td valign="top">
                            <asp:TextBox ID="Value_Integer" MaxLength="10" Width="50px" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            Value Number:</td>
                        <td valign="top">
                            <asp:TextBox ID="Value_Number" MaxLength="10" Width="50px" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            Long Value:</td>
                        <td valign="top">
                            <asp:TextBox ID="Value_LongText" Height="50px" TextMode="MultiLine" runat="server" style="width:300px" ></asp:TextBox></td>
                    </tr>
                                        
                                        
                                       
                    <tr>
                        <td colspan="2" valign="top">
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" Width="160px" />
                            <asp:Button ID="btnSave" runat="server" Text="Save" Width="162px" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" Width="162px" />
                            <asp:Button ID="btncancel" runat="server" Text="Cancel" Width="162px" />
                                            
                        </td>
                    </tr>
                                        
                                       
                </table>
                        
                        </td>
                    </tr>
            </table>
 
            </asp:Panel>
        </td>
    </tr>
</table>



<br /><br />



















        <%--/************************************Put Page Info Here*********************************************/--%>
        </td>
    </tr>
</table>

</div>

 </td>
    </tr>
</table>

</asp:Content>

