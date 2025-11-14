<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="UserMaint.aspx.vb" Inherits="UserMaint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

   <div>
                
                            
         <table class="TableBorder">
            <tr>
                <td class="thead" style="width:980px"> Maintain Security &nbsp; &nbsp;&nbsp;<asp:LinkButton ID="btnAddUser" runat="server">Add User</asp:LinkButton></td>
            </tr>
            <tr>
                <td><br /></td>
            </tr>
            <tr>
                <td>  
                
                
                <asp:Panel ID="Panel1Search" runat="server">
                    <table><tr><td class="tborder">  
                        <table>
                            <tr><td><br /></td></tr>
                            <tr>
                                <td style="width:150px">Search</td>
                                <td style="width:800px">
                                    <asp:TextBox ID="txtsearchUser" runat="server" Width="400px"></asp:TextBox>                                                           
                                    <asp:Button ID="btnSearchUser" runat="server" Text="Find" />
                                </td>
                            </tr>
                            
                            <tr>
                                <td>Status</td>
                                <td>
                                    <asp:RadioButtonList ID="srcStatus" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="A" Text="Active" Selected="True"></asp:ListItem>
                                        <asp:ListItem Value="I" Text="In Active"></asp:ListItem>
                                        <asp:ListItem Value="L" Text="All"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>

                            <tr>
                                <td>Role Filter</td>
                                <td>
                                    <asp:RadioButtonList ID="srcRole" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="A" Text="Add Checks"></asp:ListItem>
                                        <asp:ListItem Value="S" Text="System Admin"></asp:ListItem>
                                        <asp:ListItem Value="R" Text="Security"></asp:ListItem>
                                        <asp:ListItem Value="L" Text="All" Selected="True"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr><td><br /></td></tr>
                            
                        </table>
                 </td></tr></table>
                </asp:Panel>
                
                
                
                      
                 <asp:Panel ID="Panel1SearchResults" runat="server">
                  <table><tr><td class="tborder">   
                                <%--<asp:ObjectDataSource ID="SecurityList" runat="server" SelectMethod="SecuritySrch" TypeName="SysFunctions">
                                        <SelectParameters>
                                            <asp:ControlParameter ControlID="txtsearchUser" DefaultValue="xxx" 
                                                Name="searchterm" Type="String" />
                                            <asp:ControlParameter ControlID="srcStatus" DefaultValue="A" 
                                                Name="Status" Type="String" />    
                                        </SelectParameters>
                                </asp:ObjectDataSource>--%>
            
                            <asp:GridView ID="GridView1" runat="server" DataKeyNames="UserDBId" AllowSorting="False"
                                AutoGenerateColumns="False">
                                    <AlternatingRowStyle CssClass="AltRowStyle" />
                                   <HeaderStyle CssClass="thead" />
                                   <RowStyle CssClass="RowStyle" />

                                <Columns>
                                    <asp:CommandField ShowSelectButton="True" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                                    <asp:BoundField DataField="UserDBId"  HeaderText="ID" ItemStyle-Width="50" HeaderStyle-CssClass="thead"
                                        SortExpression="UserDBId" />
                                    <asp:BoundField DataField="LoginID" HeaderText="LoginID" ItemStyle-Width="125" HeaderStyle-CssClass="thead"
                                        SortExpression="LoginID" />
                                    <asp:BoundField DataField="FirstName" HeaderText="FirstName"  ItemStyle-Width="200" HeaderStyle-CssClass="thead" 
                                        SortExpression="FirstName" />
                                    <asp:BoundField DataField="LastName" HeaderText="LastName"  ItemStyle-Width="200" HeaderStyle-CssClass="thead" 
                                        SortExpression="LastName" />
                                    <asp:BoundField DataField="Status" ItemStyle-HorizontalAlign="Center" HeaderText="Status" ItemStyle-Width="50" HeaderStyle-CssClass="thead"  
                                        SortExpression="Status" />
                                    <asp:BoundField DataField="EffDate" HeaderText="EffDate" htmlEncode="false"  DataFormatString="{0:MM/dd/yyyy}"  HeaderStyle-CssClass="thead" 
                                        SortExpression="EffDate"  ItemStyle-Width="100" />
                                    <asp:BoundField DataField="LoginDTTM" HeaderText="LoginDTTM"  HeaderStyle-CssClass="thead" 
                                        SortExpression="LoginDTTM"  ItemStyle-Width="150" />
                                </Columns>
                            </asp:GridView>
                  
                  </td></tr></table>
                  </asp:Panel>
                  
                   
                  
                  <asp:Panel ID="PanelEditEmployee" runat="server"> 
                  
          <ajaxToolkit:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Width="1000px">
            
            <ajaxToolkit:TabPanel ID="TabPanell" runat="server" HeaderText="Tab1">
                        <HeaderTemplate>
                        User Info
                        </HeaderTemplate>
                        <ContentTemplate> 
              
              <table><tr><td class="tborder">         
                    <table style="width: 950px" class="RowStyle">
                        <tr>
                             <td style="width: 200px"></td>
                             <td style="width: 750px"></td>
                        </tr>
                        <tr>
                              <td><asp:label ID="lblMessage1" runat="server"></asp:label></td>
                              <td><asp:label ID="lblMessage" runat="server"></asp:label></td>
                              <td></td>
                              <td></td>
                        </tr>
                        
                        <asp:Panel ID="Panel1Detail" runat="server">
                       
                                    <tr>
                                        <td>ID</td>
                                        <td><asp:label ID="txtID" runat="server"></asp:label></td>
                                    </tr>
                                    <tr class="BkgColor">
                                        <td style="height:25px">Login</td>
                                        <td><asp:TextBox ID="txtLogin" runat="server" Width="95px"></asp:TextBox>
                                            <asp:LinkButton ID="lnkFindEmp" runat="server">Find Employee</asp:LinkButton>
                                           <%-- <asp:HyperLink ID="lnkButton2" runat="server">Find Employee</asp:HyperLink>--%>
                                            <%--<asp:LinkButton ID="lnkButton" runat="server">Find Employee</asp:LinkButton>--%></td>
                                    </tr>
                                    <tr>
                                        <td style="height:25px">First Name</td>
                                        <td><asp:TextBox ID="txtFirstName" runat="server"></asp:TextBox></td>
                                    </tr>
                                    <tr class="BkgColor">
                                        <td style="height:25px">Last Name</td>
                                        <td><asp:TextBox ID="txtlastName" runat="server"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td style="height:25px">Empid</td>
                                        <td><asp:TextBox ID="txtEmpid" runat="server" Width="105px"></asp:TextBox></td>
                                    </tr>
                                    <tr class="BkgColor">
                                        <td style="height:25px">Email</td>
                                        <td><asp:TextBox ID="txtEmail" runat="server" Width="282px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td style="height:25px">Work Phone</td>
                                        <td><asp:TextBox ID="txtWrkPhone" runat="server" Width="282px"></asp:TextBox></td>
                                    </tr>
                                    <tr class="BkgColor">
                                        <td style="height:25px" valign="top">Status</td>
                                        <td valign="top">
                                            <asp:RadioButtonList ID="txtStatus" runat="server">
                                                <asp:ListItem Value="A" Text="Active"></asp:ListItem>
                                                <asp:ListItem Value="I" Text="In Active"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height:25px" valign="top">Use AD</td>
                                        <td valign="top">
                                            <asp:RadioButtonList ID="txtUseAD" runat="server" AutoPostBack="true">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    
                                    <asp:Panel ID="Panel1Password" runat="server">
                                    <tr style="height:25px" class="BkgColor">
                                        <td>Password</td>
                                        <td><asp:TextBox ID="txtPassword" runat="server" Width="105px"></asp:TextBox></td>
                                    </tr>
                                    </asp:Panel>
                                    
                                    <tr class="BkgColor">
                                        <td style="height:25px" valign="top">Department<br />
                                            
                                           </td>
                                                      <td valign="top">
                                                                                       
                                                            <asp:DropDownList ID="ddDepartment" runat="server" DataTextField="DisplayValue" DataValueField="DeptID">
                                                               </asp:DropDownList>
                                                               
                                                            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddDepartment" PromptCssClass="ListSearchExtenderPrompt"
                                                                 QueryPattern="Contains"  QueryTimeout="2000" Enabled="True">
                                                            </ajaxToolkit:ListSearchExtender> 
                                                          <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>  
                                                            </td>
                                     </tr>
                                    
                                    <tr>
                                        <td style="height:25px">EffDate</td>
                                        <td><asp:label ID="txtEffdate" runat="server" Width="282px"></asp:label></td>
                                    </tr>
                                    <tr class="BkgColor">
                                        <td style="height:25px">Last Login</td>
                                        <td><asp:label ID="txtLastLogin" runat="server" Width="200px"></asp:label></td>
                                    </tr>
                                    <tr>
                                         <td colspan="2"><asp:Button ID="btnAddingUser" runat="server" Width="150px" Text="Save" /><asp:Button ID="btnUpdate" runat="server" Width="150px" Text="Update" /><asp:Button ID="btnReturn" runat="server" Width="150px" Text="Return to List" /></td>
                                    </tr>
                       </asp:Panel> 
                       
                       
                       
                        <asp:Panel ID="Panel2SearchingEmp" runat="server">
                        
                        <tr>
                            <td colspan="2">
                            <asp:Label ID="lblResults" style=" font-style:italic;" runat="server"></asp:Label><br />
                            <asp:TextBox ID="txtSearch" runat="server" Width="286px"></asp:TextBox>
                            <asp:Button ID="btnFind" runat="server" Text="Search" /> 
                            <asp:Button ID="btnClear" runat="server" Text="Clear Filter" />
                            <br />
                                            <asp:GridView ID="GridView3" runat="server" AllowPaging="True" AllowSorting="False" 
                                                AutoGenerateColumns="False" BackColor="White" BorderColor="#999999" 
                                                BorderStyle="None" BorderWidth="1px" CellPadding="1" GridLines="Vertical" 
                                                Width="800px" DataKeyNames="UserID"
                                                EmptyDataText="No results were found that match your criteria." 
                                                EnableTheming="True" PageSize="20" RowHeaderColumn="UserID">
                                                <PagerSettings PageButtonCount="25" />
                                                <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                                <Columns>
                                                    <asp:CommandField ShowSelectButton="True" />
                                                    <asp:BoundField DataField="UserID" HeaderText="User ID" ItemStyle-HorizontalAlign="Left" />
                                                    <asp:BoundField DataField="First" HeaderText="First Name" ItemStyle-HorizontalAlign="Left" />
                                                    <asp:BoundField DataField="Last" HeaderText="Last Name" ItemStyle-HorizontalAlign="Left" />
                                                    
                                                    <asp:BoundField DataField="EMPID" HeaderText="Employee Id" ItemStyle-HorizontalAlign="Left" />
                                                    <asp:BoundField DataField="EMAIL" HeaderText="Email" ItemStyle-HorizontalAlign="Left" />
                                                    
                                                </Columns>
                                                <FooterStyle BackColor="#CCCCCC" ForeColor="Black"  />
                                                <PagerStyle BackColor="#CC0000" ForeColor="White" Font-Bold="True" HorizontalAlign="Left" />
                                                <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
                                                <AlternatingRowStyle BackColor="#DCDCDC" />
                                            </asp:GridView>
                            
                            </td>
                        </tr>
                        </asp:Panel> 
                                        
                    </table>
               </td></tr></table>
                    
                    </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    
                     <ajaxToolkit:TabPanel ID="TabPanel2" runat="server"  HeaderText="Tab1"  Height="550px">  
                        <HeaderTemplate>
                        Roles
                        </HeaderTemplate>
                        <ContentTemplate> 
                        <table><tr><td class="tborder" style="width:950px;"> 

                            <asp:Label ID="hdnUserID" runat="server" Text="Label"></asp:Label>
                            
                                                                              
                                        
                                        <asp:ObjectDataSource ID="UserRole" runat="server" SelectMethod="UserRoles2" TypeName="SysFunctions">
                                            <SelectParameters>
                                            <asp:ControlParameter ControlID="hdnUserID" DefaultValue="1" Name="myUserID" 
                                                    PropertyName="Text" Type="String" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
          
                        
                                  <table>
                                    <tr>
                                         <td style="width:500px"><asp:DropDownList ID="ddRoleList" Width="40%" CssClass="DropDown" AutoPostBack="False" runat="server" DataTextField="Description" DataValueField="Description"></asp:DropDownList>&nbsp;&nbsp;
                                             <asp:Button ID="btnAddRole" runat="server" Text="Add Role" Height="20px" Width="100px" />&nbsp;<asp:Button ID="btnRtnLst" runat="server" Text="Return Lst" Height="20px" Width="100px" />
                                         </td>

                                    </tr>
                                    <tr>
                                        <td><br />Click to Delete Role  <asp:Label ID="Label1" runat="server"></asp:Label>
                                        <asp:GridView ID="GridView2" runat="server" DataKeyNames="RoleDBID" AllowSorting="False" AlternatingRowStyle-CssClass="AltRowStyle" RowStyle-CssClass="RowStyle" AutoGenerateColumns="False" DataSourceID="UserRole">
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" SelectText="Delete it" HeaderStyle-CssClass="thead" ItemStyle-Width="75" />
                                                <asp:BoundField DataField="RoleName" HeaderText="Role" ItemStyle-Width="300" HeaderStyle-CssClass="thead"
                                                    SortExpression="RoleName" />
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <table>
                                                    <tr>
                                                        <td style="width:375px">No Roles Defined.</td>
                                                    </tr>
                                                </table>
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                            </td>
                                    </tr>
                                    <tr>
                                        <td><br /><br /><br /><br /><br /><br /><br /></td>
                                    </tr>
                                  
                                  </table>

                                   </td></tr></table>
                       </ContentTemplate>
                    </ajaxToolkit:TabPanel> 
                    
             </ajaxToolkit:TabContainer>
                             
                             
                  </asp:Panel>


          
                 
                </td>
            </tr>
         </table> 
         

          
    </div>

</asp:Content>

