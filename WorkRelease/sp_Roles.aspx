<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="sp_Roles.aspx.vb" Inherits="Admin_sp_Roles" %>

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

                                       
                <asp:ObjectDataSource ID="RoleValues" runat="server" 
                    SelectMethod="DefineRoles" TypeName="SysFunctions" 
                    UpdateMethod="UpdateRoleValues"
                    DeleteMethod="DeleteRoleValues">
                    <DeleteParameters>
                        <asp:Parameter Name="xlatDBID" Type="Int32" />
                    </DeleteParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="RoleDescr" Type="String" />
                        <asp:Parameter Name="Description" Type="String" />
                        <asp:Parameter Name="xlatDBID" Type="Int32" />
                    </UpdateParameters>
                    <SelectParameters>
                    <%--<asp:ControlParameter ControlID="DropDownList1" DefaultValue="Xlatnames" Name="mysp_Xlat" 
                            PropertyName="SelectedValue" Type="string" />--%>
                    </SelectParameters>
                </asp:ObjectDataSource>
    

         
            <asp:LinkButton ID="LinkButton1" runat="server" class="RowStyle">Add Role</asp:LinkButton>     
         <br /><br />
            
                 <asp:gridview ID="GridView1" AlternatingRowStyle-CssClass="AltRowStyle" RowStyle-CssClass="RowStyle" HeaderStyle-CssClass="thead" AllowSorting="True" DataKeyNames="xlatDBID"  runat="server" DataSourceID="RoleValues" AutoGenerateColumns="False">
                       <Columns>
                             <asp:CommandField ItemStyle-HorizontalAlign="left" HeaderText="Action" ShowDeleteButton="True" ShowSelectButton="true" ShowEditButton="true" >
                                 <ItemStyle Width="140px" />
                             </asp:CommandField>
                             <asp:BoundField DataField="Description" ItemStyle-HorizontalAlign="left" HeaderText="Role Name" ReadOnly="False" SortExpression="Description" >
                                 <ItemStyle Width="200px" />
                                 <HeaderStyle CssClass="thead" />
                             </asp:BoundField>
                             <asp:BoundField DataField="RoleDescr" ItemStyle-HorizontalAlign="left" ControlStyle-Width="500px" HeaderText="Description" ReadOnly="False" SortExpression="ID" >
                                 <ItemStyle Width="500px" />
                                 <HeaderStyle CssClass="thead" />
                             </asp:BoundField>
                        </Columns>
                </asp:gridview>

    </asp:Panel>
    
    <asp:Panel ID="Panel2" runat="server">

            <table>
                <tr>
                    <td style="width: 140px"><asp:Button ID="btnCancel" runat="server" Text="Cancel" /><asp:Button ID="btnAdd" runat="server" Text="Save" /></td>
                    <td style="width: 200px"><asp:TextBox ID="txtDescription" runat="server" Width="185px"></asp:TextBox></td>
                    <td style="width: 500px"><asp:TextBox ID="txtRoleDescr" runat="server" Width="470px"></asp:TextBox></td>
                </tr>
                
            </table>

    
    </asp:Panel>
    
    <asp:Panel ID="Panel3" runat="server">
    
            <table>
                    <tr>
                        <td style="width:300px"></td>
                         <td style="width:400px"></td>
                    </tr>
                    
                    <tr>
                        <td colspan="2"><asp:Label ID="lblTitleRole" runat="server" Text="Role:" /> <asp:Label ID="lblRole" runat="server" /></td>
                    </tr>
                    <tr>
                        <td><asp:Label ID="Label2" runat="server" Text="Select Menu Items for this role." /></td>
                        <td></td>
                    </tr>
                    
                    <tr>
                        <td align="left">
                           
                            <asp:CheckBoxList ID="MenuItems" runat="server" 
                                DataSourceID="MenuListing" DataTextField="Description" DataValueField="MenuID">
                            </asp:CheckBoxList>
                            
                            <asp:ObjectDataSource ID="MenuListing" runat="server" 
                                SelectMethod="MenuLst" TypeName="SysFunctions">
                                <SelectParameters>
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        
                        </td>
            

                        <td valign="top" >
               
                           <asp:Label ID="Label1" runat="server" Text="Role Members" />
                           <br />
                            <asp:gridview ID="GridView2" AlternatingRowStyle-CssClass="AltRowStyle" RowStyle-CssClass="RowStyle" HeaderStyle-CssClass="thead" AllowSorting="True" DataKeyNames="UserDBID"  runat="server" AutoGenerateColumns="False">
                                   <Columns>
                                         <asp:CommandField ItemStyle-HorizontalAlign="left" HeaderText="Action" ShowDeleteButton="False" SelectText="Delete" ShowSelectButton="true" ShowEditButton="False" >
                                             <ItemStyle Width="70px" />
                                         </asp:CommandField>
                                         <asp:BoundField DataField="FirstName" ItemStyle-HorizontalAlign="left" HeaderText="First" ReadOnly="False" SortExpression="Description" >
                                             <ItemStyle Width="100px" />
                                             <HeaderStyle CssClass="thead" />
                                         </asp:BoundField>
                                         <asp:BoundField DataField="LastName" ItemStyle-HorizontalAlign="left" HeaderText="Last" ReadOnly="False" SortExpression="ID" >
                                             <ItemStyle Width="100px" />
                                             <HeaderStyle CssClass="thead" />
                                         </asp:BoundField>
                                    </Columns>

                                    <EmptyDataTemplate>
                                        <tr>
                                            <td class="thead">Name</td>
                                        </tr>

                                        <tr>
                                            <td>No Role members have been added.</td>
                                        </tr>
                                    
                                    </EmptyDataTemplate>
                            </asp:gridview>
            
                        </td>
                    </tr>
                    
                    <tr>
                        <td><asp:Button ID="btnSaveMenu" runat="server" Text="Save" Width="150px" /><asp:Button ID="btnRoleList" runat="server" Text="Return To Role List" Width="150px" /></td>
                    </tr>
            </table>
    
   
    </asp:Panel>


 </td>
    </tr>

</table>

<br /><br />
</div>


</asp:Content>

