<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="sp_MaintainMenu.aspx.vb" Inherits="Admin_sp_MaintainMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">



<div id="subheader">
    <h1 class="subheaderText">Maintain Menu</h1>
</div>

<div id="box">  
<table>
    <tr>
        <td style="width: 25px"></td>
        <td style="width: 875px">


              <asp:Panel ID="pnlGrid" runat="server">
                
                    
                        <table style="width: 900px">
                           
                            <tr>
                                <td style="width: 875px" valign="top" align="left">
                                    <asp:Label ID="lblMenuMessage" runat="server"></asp:Label>
                                        <br />
                                        <strong>Menu: </strong>
                                    <asp:DropDownList ID="txtMenuName" runat="server" AutoPostBack="True" CssClass="DropDown">
                                        <asp:ListItem Value="Main" Text="Main"></asp:ListItem>
                                        <asp:ListItem Value="Admin" Text="Admin"></asp:ListItem>
                                        <asp:ListItem Value="Cust" Text="Customer"></asp:ListItem>
                                    </asp:DropDownList>
                                    
                                    &nbsp; &nbsp;
                                        <strong>Category:</strong> &nbsp;<asp:DropDownList ID="DropDownList1" CssClass="DropDown" AutoPostBack="True" runat="server" DataSourceID="myCategoriesQry" DataTextField="Description" DataValueField="MenuID"></asp:DropDownList>
                                            &nbsp; &nbsp; &nbsp;
                                            <asp:LinkButton ID="Add" runat="server" Width="153px">Add Navigation Page</asp:LinkButton>&nbsp; 
                                            <asp:LinkButton ID="Cancel" runat="server" Width="153px">Cancel</asp:LinkButton>
                                                                                        
                                            <asp:ObjectDataSource ID="myCategoriesQry" runat="server" SelectMethod="myMenuCategories" TypeName="SysFunctions">
                                                <SelectParameters>
                                                <asp:ControlParameter ControlID="txtMenuName" DefaultValue="Main" Name="MenuName" 
                                                                    PropertyName="SelectedValue" Type="String" />
                                                </SelectParameters>
                                            </asp:ObjectDataSource>
                                            
                                        <br />
                                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        <br />
                                        
                                                     <asp:ObjectDataSource ID="MenuValues" runat="server" 
                                                        SelectMethod="MenuList" TypeName="SysFunctions"
                                                        UpdateMethod="UpdateMenu">
                                                        <UpdateParameters>
                                                            <asp:Parameter Name="MenuID" Type="Int32" />
                                                            <asp:Parameter Name="Value_OrderBy" Type="Int32" />
                                                        </UpdateParameters>
                                                        <SelectParameters>
                                                            <asp:ControlParameter ControlID="DropDownList1" DefaultValue="3" Name="ParentID" 
                                                                    PropertyName="SelectedValue" Type="Int32" />
                                                             <asp:ControlParameter ControlID="txtMenuName" DefaultValue="Main" Name="MenuName" 
                                                                    PropertyName="SelectedValue" Type="String" />
                                                                    
                                                        </SelectParameters>
                                                    </asp:ObjectDataSource>
                                                    
                                                                                                         
                                        
                                                <asp:gridview ID="GridView1" AlternatingRowStyle-CssClass="AltRowStyle" RowStyle-CssClass="RowStyle" HeaderStyle-CssClass="thead"
                                                        AllowSorting="True" DataKeyNames="MenuID"  runat="server" DataSourceID="MenuValues" AutoGenerateColumns="False">
                                                    
                                                    <Columns>
                                                        <asp:CommandField ShowEditButton="False" ShowSelectButton="True">
                                                            <ItemStyle Height="23px" Width="50px" />
                                                        </asp:CommandField>
                                                        <asp:BoundField DataField="MenuID" HeaderText="ID" ReadOnly="True" 
                                                            SortExpression="MenuID" ItemStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="50px" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="Description" HeaderText="Link Title" ReadOnly="True" 
                                                            SortExpression="Description">
                                                            <ItemStyle Width="300px" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="URL" HeaderText="URL" ReadOnly="True" 
                                                            SortExpression="URL">
                                                            <ItemStyle Width="300px" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="OrderByNbr" HeaderText="Sort Order" ReadOnly="False" ItemStyle-HorizontalAlign="Center" 
                                                            SortExpression="OrderByNbr">
                                                            <ItemStyle Width="75px" />
                                                            </asp:BoundField>
                                                       <asp:BoundField DataField="CategorySort" HeaderText="Category Sort" ReadOnly="False" ItemStyle-HorizontalAlign="Center"   
                                                            SortExpression="CategorySort">
                                                            <ItemStyle Width="125px" />
                                                        </asp:BoundField>
                                                    </Columns>
                                                    <EmptyDataTemplate>
                                                        <table>
                                                            <tr class="thead">
                                                                <td style="width:100px">
                                                                </td>
                                                                <td style="width:50px">
                                                                    ID</td>
                                                                <td style="width:250px">
                                                                    Description</td>
                                                                <td style="width:300px">
                                                                    URL</td>
                                                                <td style="width:75px">
                                                                    Order By</td>
                                                                <td style="width:125px">
                                                                    Category Sort</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="RowStyle" colspan="6">
                                                                    No Rows Found.</td>
                                                            </tr>
                                                        </table>
                                                    </EmptyDataTemplate>
                                                                                                       
                                                </asp:gridview>
                                
                                </td>
                            </tr>
                            
                            <asp:Panel ID="AddEditRow" runat="server">
                            
                                            
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="MenuTypes" TypeName="SysFunctions">
                                                <SelectParameters>
                                                </SelectParameters>
                                            </asp:ObjectDataSource>
                             <tr>
                                <td>
                                    <table>
                                                        <tr>
                                                                <td style="width:250px">
                                                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" Width="75px" />
                                                                    <asp:Button ID="btnAdd" runat="server" Text="Add" Width="75px" />
                                                                    
                                                                    
                                                                </td>
                                                                <td style="width:225px">
                                                                    <asp:TextBox ID="Description" MaxLength="100" runat="server" Width="225px"></asp:TextBox></td>
                                                                <td style="width:275px">
                                                                    <asp:TextBox ID="Url" MaxLength="100" runat="server" Width="275px"></asp:TextBox></td>
                                                                <td style="width:50px">
                                                                    <asp:TextBox ID="OrderBy" MaxLength="100" runat="server" Width="50px"></asp:TextBox></td>
                                                                <td style="width:50px">
                                                                    <asp:TextBox ID="CatSort" MaxLength="100" runat="server" Width="50px"></asp:TextBox></td>

                                                            </tr>
                                        <tr>
                                                  <td><asp:Button ID="btnDelete" runat="server" Text="Delete" Width="75px" /></td>
                                                  <td valign="top">
                                                                    <asp:DropDownList ID="DropDownList2" CssClass="DropDown" AutoPostBack="False" runat="server" DataSourceID="ObjectDataSource1" DataTextField="Description" DataValueField="Value_Text"></asp:DropDownList>
                                                                        </td>

                                                    <td align="right">Status</td>
                                                     <td><asp:TextBox ID="txtStatus" MaxLength="100" runat="server" Width="50px"></asp:TextBox></td>
                                                      <td></td>
                                        </tr>
                                        
                                         <tr>
                                            <td></td>
                                            <td valign="Top" align="right">Comments</td>
                                            <td colspan="3">
                                                <asp:TextBox ID="txtComments" runat="server" TextMode="MultiLine" Width="500PX" Height="30px"></asp:TextBox></td>
                                        </tr>
                                        
                                        <tr>
                                            <td></td>
                                            <td valign="Top" align="right">Meta Key Words</td>
                                            <td colspan="3">
                                                <asp:TextBox ID="metaKeyWords" runat="server" TextMode="MultiLine" Width="500PX" Height="100px"></asp:TextBox></td>
                                        </tr>
                                        
                                        <tr>
                                            <td></td>
                                            <td valign="Top" align="right">Meta Description</td>
                                            <td colspan="3">
                                                <asp:TextBox ID="metaDescription" runat="server" TextMode="MultiLine" Width="500PX" Height="100px"></asp:TextBox></td>
                                        </tr>
                                    </table>
                                </td>
                             </tr>
                            </asp:Panel>
                            
                            <tr>
                                <td>
                                    <asp:Label ID="lblMenuID" runat="server"></asp:Label></td>
                            </tr>
                        </table>
             </asp:Panel>
             
        </td>
    </tr>
</table>


<br /><br />
</div> 

</asp:Content>

