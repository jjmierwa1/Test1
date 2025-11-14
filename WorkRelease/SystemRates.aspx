<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SystemRates.aspx.vb" Inherits="mySystemRates" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

<div id="subheader">
    <h1 class="subheaderText">Maintain Roles</h1>
</div>

<div id="box">    
<table style="width: 950px">
    <tr>
        <td style="width: 100px" valign="top"></td>
        <td style="width: 800px" valign="top">
        
        <asp:Label ID="lblMessage" runat="server" ></asp:Label><br />
  
    <asp:Panel ID="Panel1" runat="server">

                                       
            <asp:LinkButton ID="LinkButton1" runat="server" class="RowStyle">Add Role</asp:LinkButton>     
         <br /><br />
            
                 <asp:gridview ID="GridView1" AlternatingRowStyle-CssClass="AltRowStyle" RowStyle-CssClass="RowStyle" HeaderStyle-CssClass="thead" AllowSorting="True" DataKeyNames="xlatDBID"  runat="server" AutoGenerateColumns="False">
                       <Columns>
                             <asp:CommandField ItemStyle-HorizontalAlign="left" HeaderText="Action" ShowDeleteButton="false" ShowSelectButton="true" ShowEditButton="false" >
                                 <ItemStyle Width="80px" />
                             </asp:CommandField>
                             <asp:BoundField DataField="Description" ItemStyle-HorizontalAlign="left" HeaderText="Description" ReadOnly="False" SortExpression="Description" >
                                 <ItemStyle Width="300px" />
                                 <HeaderStyle CssClass="thead" />
                             </asp:BoundField>
                             <asp:BoundField DataField="Value_Text" ItemStyle-HorizontalAlign="left" HeaderText="Tran Code" ReadOnly="False" SortExpression="ID" >
                                 <ItemStyle Width="200px" />
                                 <HeaderStyle CssClass="thead" />
                             </asp:BoundField>
                           <asp:BoundField DataField="Value_LongText" ItemStyle-HorizontalAlign="right"  HeaderText="Amount" ReadOnly="False" SortExpression="ID" >
                                 <ItemStyle Width="100px" />
                                 <HeaderStyle CssClass="thead" />
                             </asp:BoundField>
                        </Columns>
                </asp:gridview>

    </asp:Panel>
    
    <asp:Panel ID="Panel2" runat="server">
        <br /><br />
        <asp:Label ID="hdnRateID" runat="server" Text="Label"></asp:Label>
         <asp:Label ID="hdnTranCode" runat="server" Text="Label"></asp:Label>
            <table>
                <tr>
                    <td style="text-align:center" colspan="3"><asp:Label ID="Label4" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 140px"><asp:Button ID="btnCancel" runat="server" Text="Cancel" /><asp:Button ID="btnAdd" runat="server" Text="Save" /></td>
                    <td style="width: 200px"><asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></td>
                    <td style="width: 500px">$ <asp:TextBox ID="txtrate" runat="server" Width="50px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="text-align:center" colspan="3">By clicking the button below all active inmate rates for<strong> <asp:Label ID="Label2" runat="server"></asp:Label> </strong>will be updated.<br />The new rate will be <strong>$<asp:Label ID="Label3" runat="server"></asp:Label></strong></td>
                </tr>
                <tr>
                    <td style="text-align:center" colspan="3"><asp:Button ID="Button1" runat="server" Text="Update Rates for Active Inmates" /></td>
                </tr>
                
            </table>

    
    </asp:Panel>


            
 </td>
    </tr>

</table>

<br /><br />
</div>
</asp:Content>

