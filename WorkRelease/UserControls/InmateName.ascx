<%@ Control Language="VB" AutoEventWireup="false" CodeFile="InmateName.ascx.vb" Inherits="UserControls_InmateName" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
<asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
    <asp:Label ID="hdnInmateDBID" runat="server"></asp:Label>
    <asp:Label ID="hdnInmateName" runat="server"></asp:Label>
    <asp:Label ID="hdnAddressDBID" runat="server"></asp:Label>
    <asp:Label ID="hdnAddFlag" runat="server"></asp:Label>
    <asp:Label ID="hdnStreet1" runat="server"></asp:Label>
    <asp:Label ID="hdnstreet2" runat="server"></asp:Label>
    <asp:Label ID="hdnCity" runat="server"></asp:Label>
    <asp:Label ID="hdnState" runat="server"></asp:Label>
    <asp:Label ID="hdnZip" runat="server"></asp:Label>
     <asp:Label ID="hdnInmateFound" runat="server"></asp:Label>
<br />
</asp:Panel>

<asp:Panel ID="Panel1" runat="server">
<table>
        <tr>
            <td></td>
            <td colspan="5">
                <asp:Label ID="lblMessage" runat="server"></asp:Label></td>
        </tr>
    <tr>
        <td style="height:30px">Arrest Number:</td>
        <td colspan="2">
            <asp:TextBox ID="txtBook" runat="server"></asp:TextBox>
            <asp:LinkButton ID="lnkButton" runat="server">Search Ileads</asp:LinkButton>
        </td>
        <td colspan="3">
            <asp:DropDownList ID="ddWRType" runat="server" DataTextField="Description" DataValueField="Value_Text">
            </asp:DropDownList>
        </td>
    </tr>
    <tr class="BkgColor">
        <td style="width:200px;height:30px">First</td>
        <td style="width:200px"><asp:TextBox ID="txtFirst" runat="server"></asp:TextBox></td>
        <td style="width:200px">Middle</td>
        <td style="width:200px"><asp:TextBox ID="txtMiddle" runat="server"></asp:TextBox></td>
        <td style="width:200px">Last</td>
        <td style="width:200px"><asp:TextBox ID="txtLast" runat="server"></asp:TextBox></td>
    </tr>

    <tr>
        <td style="height:30px">Add Date</td>
        <td><asp:Label ID="lblAdddt" runat="server"></asp:Label></td>
        <td>DOB</td>
        <td><asp:TextBox Width="75px" ID="txtDOB" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtDOB" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" /></td>
        <td>Gender</td>
        <td>
            <asp:DropDownList ID="txtGender" runat="server">
                <asp:ListItem Text="Male" Value="M"></asp:ListItem>
                <asp:ListItem Text="Female" Value="F"></asp:ListItem>
            </asp:DropDownList></td>
    </tr>
   
    <tr class="BkgColor">
        <td style="height:30px">Home Phone</td>
        <td><asp:TextBox ID="txtHomePh" runat="server"></asp:TextBox></td>
        <td>Cell Phone</td>
        <td><asp:TextBox ID="txtCell" runat="server"></asp:TextBox></td>
        <td>Work Phone</td>
        <td><asp:TextBox ID="txtWkrPhone" runat="server"></asp:TextBox></td>
    </tr>
    
    <tr>
        <td style="height:30px">Street</td>
        <td colspan="3"><asp:TextBox ID="txtStreet" runat="server" Width="400px"></asp:TextBox></td>
        <td>Apt/Other</td>
        <td><asp:TextBox ID="txtApt" runat="server" Width="150px"></asp:TextBox></td>
    </tr>
    
    <tr class="BkgColor">
        <td style="height:30px">City</td>
        <td><asp:TextBox ID="txtCity" runat="server"></asp:TextBox></td>
        <td>State</td>
        <td>
            <asp:DropDownList ID="txtState" runat="server" DataTextField="Description" DataValueField="ShortDescr"></asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender7" runat="server" TargetControlID="txtState" PromptCssClass="ListSearchExtenderPrompt"
                         QueryPattern="Contains"  QueryTimeout="2000" Enabled="True">
                    </ajaxToolkit:ListSearchExtender>
        </td>
         <td>Zip</td>
        <td><asp:TextBox ID="txtZip" runat="server" Width="100px"></asp:TextBox></td>
    </tr>

    <tr>
        <td colspan="6" style="height:30px">
            <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="SubmitButtonBlue" />
            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="SubmitButtonBlue" />
            &nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lnkAddressHist" runat="server">Address History</asp:LinkButton>
            <asp:LinkButton ID="lnkCloseAddress" runat="server">Close Address History</asp:LinkButton>
        </td>
    </tr>
   
</table>


    <asp:Panel ID="Panel3AddressHistory" runat="server">
        <br /><br />  
          <asp:Label ID="lblGrid2Label" runat="server"></asp:Label>      
         <asp:gridview ID="GridView2" runat="server" DataKeyNames="AddressID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="False" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>--%>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Street1" HeaderText="Street" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AptNbr" HeaderText="Apt" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Zip" HeaderText="Zip" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EffDate" HeaderText="Add Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="120px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            No records found.
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>

    </asp:Panel>

</asp:Panel>


<asp:Panel ID="Panel2" runat="server">
      <asp:Panel ID="Panel1Search" runat="server">
        <table>
            <tr>
                <td colspan="2">
                    <asp:LinkButton ID="lnkReturnAddScreen" runat="server">Return Add Screen</asp:LinkButton></td>
            </tr>
            <tr>
                <td><asp:Label ID="Label1" runat="server" Text="Search Last or Arrest #: "></asp:Label></td>
                <td>
                    <asp:TextBox ID="txtBookNbr" runat="server"></asp:TextBox><asp:Button ID="btnSearch" runat="server" Text="Search Ileads" CssClass="SubmitButtonBlue" />
                    
                </td>
            </tr>
            <tr>
                <td colspan="2"><asp:Label ID="lblmessagesrch" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td colspan ="2"><asp:LinkButton ID="LinkButton2" runat="server">Add Inmate Manually</asp:LinkButton><br /><br /></td>
            </tr>
        </table>
    </asp:Panel>

    <asp:Panel ID="Panel2DisplayGrid" runat="server">
        <asp:LinkButton ID="LinkButton1" runat="server">Search Ileads Anyway</asp:LinkButton><br /><br />
                  <asp:gridview ID="GridView1" runat="server" DataKeyNames="ID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                      
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FCARNO" HeaderText="AR #" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="First" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Last" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Middle" HeaderText="Middle" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="myBirthday" HeaderText="DOB" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Sex" HeaderText="Gender" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="50px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="HomePH" HeaderText="HomePH" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Street1" HeaderText="Street" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="90px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="False" SortExpression="Value_LongText" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            No records found.
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
    </asp:Panel>
</asp:Panel>
