<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SecurityMaint.aspx.vb" Inherits="SecurityMaint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

<table>
    <tr>
        <td style="width:1000px" cellpadding="0" border="0" cellspacing="0" class="tborder">
    
           <table>

                <tr>
                    <td colspan="3">
                        <asp:LinkButton ID="LinkButton1" runat="server" CssClass="LinkButton">Add Connection</asp:LinkButton>
                        <br />
                         <asp:gridview ID="GridView1" AlternatingRowStyle-CssClass="RowStyle_Alt" RowStyle-CssClass="RowStyle" HeaderStyle-CssClass="thead" 
                         AllowSorting="False" DataKeyNames="DBID"  runat="server" AutoGenerateColumns="False">
                           
                           <Columns>
                                 <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                     <ItemStyle Width="50px" />
                                 </asp:CommandField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="PWType" HeaderText="Pass Type" ReadOnly="True" SortExpression="PWType" >
                                     <ItemStyle Height="20px" Width="200px" />
                                     <HeaderStyle CssClass="thead" />
                                 </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Description" HeaderText="Description" ReadOnly="True" SortExpression="Description" >
                                     <ItemStyle Height="20px" Width="150px" />
                                     <HeaderStyle CssClass="thead" />
                                 </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="DbName" HeaderText="Database" ReadOnly="True" SortExpression="DbName" >
                                     <ItemStyle Width="180px" />
                                     <HeaderStyle CssClass="thead" />
                                 </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ServerName" HeaderText="Server" ReadOnly="True" SortExpression="ServerName" >
                                     <ItemStyle Width="150px" />
                                     <HeaderStyle CssClass="thead" />
                                 </asp:BoundField>
                                
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="UpdtBy" HeaderText="Added By" ReadOnly="False" SortExpression="UpdtBy" >
                                     <ItemStyle Width="100px" />
                                     <HeaderStyle CssClass="thead" />
                                 </asp:BoundField>
                                 
                                  <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LstUpdt" HeaderText="Last Update" ReadOnly="False" SortExpression="LstUpdt" >
                                     <ItemStyle Width="70px" />
                                     <HeaderStyle CssClass="thead" />
                                 </asp:BoundField>
                                 
                                
                                <%-- <asp:TemplateField ItemStyle-VerticalAlign="Top" ItemStyle-Width="75px" HeaderText="Select" HeaderStyle-CssClass="thead">
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="SelectItem" />
                                    </ItemTemplate>
                                 
                                 </asp:TemplateField>--%>
                                 
                            </Columns>
                            <HeaderStyle CssClass="thead" />
                                                        
                            <EmptyDataTemplate>
                                <table>
                                    <tr class="thead">
                                        <td style="width:50px"></td>
                                        <td width="150px">Description</td>
                                        <td width="150px">Database</td>
                                        <td width="150px">Server</td>
                                        <td width="70px">Added By</td>
                                        <td width="70px">Updated By</td>
                                    </tr>
                                    <tr>
                                        <td class="RowStyle" colspan="6">No connections were found.</td>
                                    </tr>
                                </table>
                            
                            </EmptyDataTemplate>
                          
                          
                           
                        </asp:gridview>
                    </td>
                </tr>

               <asp:Panel ID="Panel2" runat="server">
               
                <tr>
                    <td style="width:50px; height:30px;">
                        <asp:Label ID="Label1" runat="server"></asp:Label></td>
                    <td colspan="2">
                        <br /><br /><asp:Label ID="Label2" runat="server"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td style="width:50px; height:30px;" ></td>
                    <td style="width:200px">Access Role</td>
                    <td style="width:400px">
                        <asp:DropDownList ID="txtAccessRole" runat="server" DataTextField="Description" DataValueField="Description" Width="50%" >
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td style="width:50px; height:30px;" ></td>
                    <td style="width:200px">Data Source Name</td>
                    <td style="width:400px">
                        <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox></td>
                </tr>

                 <tr>
                    <td style="width:50px; height:30px;" ></td>
                    <td style="width:200px">PW Type</td>
                    <td style="width:400px">
                        <asp:DropDownList ID="ListBox1" runat="server" AutoPostBack="true">
                            <asp:ListItem Text="Active Directory" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Application" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Database" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Website" Value="4"></asp:ListItem>
                        </asp:DropDownList>
                        </td>
                </tr>

                <tr>
                    <td style="width:50px; height:30px;" ></td>
                    <td style="width:200px">User Name</td>
                    <td style="width:400px">
                        <asp:TextBox ID="TextBox4" runat="server" Width="300px"></asp:TextBox></td>
                </tr>

                <tr>
                    <td style="width:50px; height:30px;" ></td>
                    <td style="width:200px">Password</td>
                    <td style="width:400px">
                        <asp:TextBox ID="TextBox5" runat="server" Width="300px"></asp:TextBox></td>
                </tr>
               
               <asp:Panel ID="Panel1" runat="server">
               
                    <tr>
                        <td style="width:50px; height:30px;" ></td>
                        <td style="width:250px">Server Name</td>
                        <td style="width:400px">
                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox></td>
                    </tr>

                    <tr>
                        <td style="width:50px; height:30px;" ></td>
                        <td style="width:200px">Database Name</td>
                        <td style="width:400px">
                            <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox></td>
                    </tr>

                    <tr>
                        <td style="width:50px; height:30px;" ></td>
                        <td style="width:200px">Test Table Name</td>
                        <td style="width:400px">
                            <asp:TextBox ID="TextBox9" runat="server"></asp:TextBox></td>
                    </tr>

               </asp:Panel>

               <asp:Panel ID="Panel3website" runat="server">
                        <tr>
                            <td style="width:50px; height:30px;" ></td>
                            <td>Website Address</td>
                            <td>
                                <asp:TextBox ID="txtWebSiteAdd" runat="server" Width="400px"></asp:TextBox><br />
                                <asp:HyperLink ID="HyperLink1" runat="server"><asp:Label ID="hyperlabledescr" runat="server"></asp:Label></asp:HyperLink>
                            </td>
                        </tr>
                   <tr>
                       <td colspan="3"><br /></td>
                   </tr>
                   
                </asp:Panel>

                 <tr>
                    <td style="width:50px; height:30px;" ></td>
                    <td style="width:200px">Comments</td>
                    <td style="width:400px">
                        <asp:TextBox ID="TextBox8" runat="server" Width="400px" Height="80px" TextMode="MultiLine" Wrap="true"></asp:TextBox></td>
                </tr>

                <tr>
                    <td style="width:50px; height:30px;"></td>
                    <td colspan="2" align="center">
                        <asp:Button ID="Button3" runat="server" Text="Save" CssClass="SubmitButtonBlue" />
                        <asp:Button ID="Button4" runat="server" Text="Test Connection" CssClass="SubmitButtonBlue" />
                         <asp:Button ID="Button1" runat="server" Text="Unlock" CssClass="SubmitButtonBlue" />
                        <asp:Button ID="Button5" runat="server" Text="Delete" CssClass="SubmitButtonBlue" />
                        <asp:Button ID="Button6" runat="server" Text="Return" CssClass="SubmitButtonBlue" />
                    </td>
                </tr>

            </asp:Panel>

           </table>
    
            
            
          <asp:Panel ID="Panel3" runat="server">
              <br /> <br />
                  <div align="center">
                                <table>
                                    <tr>
                                        <td class="thead" colspan="2">Password Unlock</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">In order to unlock a password it requires 2 managers or adminsitrators to unlock the password.</td>
                                    </tr>   
                                    <tr>
                                           <td colspan="2">
                                               <asp:Label ID="Label4" runat="server" Text="Select Manager from dropdown and enter both passwords before submitting."></asp:Label>
                                           </td>
                                       </tr>
                                    <tr>
                                        <td style="width:300px">
                                            <asp:DropDownList ID="ddManager1" runat="server" DataTextField="username" DataValueField="loginid"></asp:DropDownList></td>
                                        <td style="width:300px"><asp:DropDownList ID="ddManager2" runat="server" DataTextField="username" DataValueField="loginid"></asp:DropDownList>

                                        </td>
                                    </tr>

                                    <tr>
                                        <td><asp:TextBox ID="TextBox1" runat="server"></asp:TextBox></td>
                                        <td><asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Button ID="Button2" runat="server" Text="Submit Request" CssClass="SubmitButtonBlue" />
                                        </td>
                                    </tr>
                                </table>
                  </div>
 
               </asp:Panel>      
    
        </td>
    </tr>
</table>


</asp:Content>

