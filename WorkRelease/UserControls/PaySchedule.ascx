<%@ Control Language="VB" AutoEventWireup="false" CodeFile="PaySchedule.ascx.vb" Inherits="UserControls_PaySchedule" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
<asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
<asp:Label ID="hdnRowID" runat="server"></asp:Label>
    <asp:Label ID="startwrid" runat="server"></asp:Label>
<asp:Label ID="hdnWrkRelPrd" runat="server"></asp:Label>
    <asp:Label ID="hdnFlag" runat="server"></asp:Label>
</asp:Panel>

 <asp:Label ID="Label1" runat="server"></asp:Label><br />
        <asp:Label ID="Label6" runat="server"></asp:Label><br /><br />
<asp:Panel ID="Panel1" runat="server">
       
        <asp:LinkButton ID="LinkButton1" runat="server">Add Charges</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="HyperLink1" runat="server">View Comments</asp:HyperLink><br /><br />
    <br />
    <table>
        <tr>
            <td style="width:150px;vertical-align:top;text-align:left;">Work Release Periods</td>
            <td style="width:150px;vertical-align:top;text-align:left;"><asp:DropDownList ID="DropDownList1" runat="server" DataTextField="WRPeriod" DataValueField="WRID" AutoPostBack="true"></asp:DropDownList></td>
            <td style="width:450px;vertical-align:top;text-align:right;">
                <asp:Button ID="Button1" runat="server" Text="Show/Hide All" /></td>
        </tr>
    </table>
   
    <br />
        <asp:Label ID="Label5" runat="server"></asp:Label><br />
          <asp:gridview ID="GridView1" runat="server" DataKeyNames="SchdID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                      
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" HeaderText="Account" >
                                    <ItemStyle Width="70px" />
                                </asp:CommandField>
                                
                               <%-- <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Acct_ID" HeaderText="Account" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>--%>                               
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Description" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Descr" HeaderText="Transaction" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="StartDate" HeaderText="Start Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="StopDate" HeaderText="Stop Date" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right" DataField="PrdAmount" HeaderText="Ck Amt" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Right" DataField="TotalAmount" HeaderText="Total  Due" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Right" DataField="AmountPaid" HeaderText="Amt Paid" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Right" DataField="Sequence" HeaderText="Pay Seq" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="40px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Right" DataField="Case_No" HeaderText="CaseNbr" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                           <%--  <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%# Eval("SchdID", "~/Inmate.aspx?rowid={0}&Payschedule=yes")%>'

                                        Text="Copy"></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                
                        </Columns>                            
                       <%-- 'Inmate.aspx?ScheduleID=yes&rowid= Request.QueryString("schdid")--%>
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">Account</td>
                                    <td style="width:150px" class="thead">Description</td>
                                    <td style="width:150px" class="thead">Transaction</td>
                                    <td style="width:90px" class="thead">Start Date</td>
                                    <td style="width:90px" class="thead">Stop Date</td>
                                    <td style="width:90px" class="thead">Ck Amount</td>
                                    <td style="width:90px" class="thead">Total Due</td>
                                    <td style="width:40px" class="thead">Pay Seq</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="8">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
</asp:Panel>

<asp:Panel ID="Panel2" runat="server">
    <table>
       <tr>
           <td colspan="2">
               <asp:LinkButton ID="lnkreturnacct" runat="server">Return</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;
               <asp:LinkButton ID="lnkAddAccount" runat="server">Add New Account</asp:LinkButton>
           </td>
       </tr>
         <tr>
            <td style="width:100px;vertical-align:top;text-align:right;"></td>
            <td style="width:600px">
               <%-- &nbsp;&nbsp;
                <asp:RadioButtonList ID="rbnsearch" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Account" Value="A" Selected="True"></asp:ListItem>
                     <asp:ListItem Text="Name" Value="D"></asp:ListItem>
                    <asp:ListItem Text="Both" Value="B"></asp:ListItem>
                </asp:RadioButtonList>--%>
                 
            </td>
        </tr>

         <tr>
            <td>Account</td>
             <td><asp:TextBox ID="txtSearch" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Last</td>
             <td><asp:TextBox ID="txtSearch1" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>First</td>
             <td><asp:TextBox ID="txtSearch2" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:Button ID="btnSearch" runat="server" Text="Search" /></td>
        </tr>



        <tr>
            <td colspan="2">
                <asp:Label ID="Label2" runat="server"></asp:Label>
                    <asp:gridview ID="GridView2" runat="server" DataKeyNames="AcctDBID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                      
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Acct_ID" HeaderText="Account" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                               
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Description" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Address1" HeaderText="Address" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="120px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Zip" HeaderText="Zip" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                            
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctDBID" HeaderText="Edit Address" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="60px" HorizontalAlign="Center" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                               <asp:TemplateField ItemStyle-Width="60px" ItemStyle-CssClass="hiddencol">
                                   <HeaderStyle CssClass="hiddencol" />
                                    <ItemTemplate>
                                         <asp:HyperLink ID="HyperLink2" runat="server"></asp:HyperLink>
                                    </ItemTemplate>
                            </asp:TemplateField>   
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">Account</td>
                                    <td style="width:150px" class="thead">Description</td>
                                    <td style="width:150px" class="thead">Address</td>
                                    <td style="width:90px" class="thead">City</td>
                                    <td style="width:90px" class="thead">State</td>
                                    <td style="width:60px" class="thead">Zip</td>
                                    
                               </tr>
                               
                               <tr>
                                    <td colspan="6">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>

            </td>
        </tr>
    </table>
</asp:Panel>

<asp:Panel ID="Panel3" runat="server">
    
    <table>
        <tr>
            <td></td>
             <td colspan="2">
                 <asp:LinkButton ID="lnkCancelReturn" runat="server">Return Schedule Charges</asp:LinkButton></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:Label ID="lblMessageAcct" runat="server"></asp:Label></td>
        </tr>
         <tr class="BkgColor">
            <td>Combine Checks</td>
            <td>
                <asp:RadioButtonList ID="UniversalAccount" runat="server">
                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                </asp:RadioButtonList></td>
        </tr>

        <tr>
            <td style="width:200px">Account Number</td>
            <td style="width:600px">
                <asp:TextBox ID="txtAcctNbr" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
       <tr class="BkgColor">
            <td>Account Name</td>
            <td>
                <asp:TextBox ID="txtAcctName" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
       <tr>
            <td>Address 1</td>
            <td>
                <asp:TextBox ID="txtAddress1" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
        <tr class="BkgColor">
            <td>Address 2</td>
            <td>
                <asp:TextBox ID="txtAddress2" runat="server" Width="260px"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Zip</td>
            <td>
                <asp:TextBox ID="txtZip" runat="server" AutoPostBack="true"  Width="60px"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton2" runat="server">Search</asp:LinkButton>
            </td>
        </tr>

<asp:Panel ID="Panel5" runat="server">
        <tr>
            <td style="text-align:right"><asp:Label ID="Label4" runat="server" Text="Search City/Zip"></asp:Label>  </td>
            <td>
                <asp:TextBox ID="txtSrchCity" runat="server"  Width="200px"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;<asp:Button ID="btnSearchCity" runat="server" Text="search" />
            </td>
        </tr>

        <tr>
            <td></td>
            <td>
                <asp:Label ID="Label3" runat="server"></asp:Label>    
                <asp:gridview ID="GridView3" runat="server" DataKeyNames="ZipID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                      
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ZipCode" HeaderText="Zip" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                               
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                         </asp:gridview>
                        

            </td>
        </tr>
</asp:Panel>

        <tr class="BkgColor">
            <td>City</td>
            <td>
                <asp:Label ID="lblCity" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td>State</td>
            <td>
                <asp:Label ID="lblState" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td></td>
             <td>
                 <asp:Button ID="btnAddAcct" runat="server" Text="Add Accounts" />
                 <asp:Button ID="btnUpdateAcct" runat="server" Text="Update Account" />
                 <asp:Button ID="btnCancelAcct" runat="server" Text="Cancel" /></td>
        </tr>

    </table>
</asp:Panel>




<asp:Panel ID="Panel4" runat="server">
    
    <table>
        <tr>
            <td></td>
             <td colspan="2">
                 <asp:LinkButton ID="lnkCancel34" runat="server">Cancel Return</asp:LinkButton></td>
            </tr>
         <tr>
            <td></td>
             <td colspan="2">
                 <asp:Label ID="lblMessage" runat="server"></asp:Label></td>
            </tr>
        <tr>
            <td style="width:200px;height:30px">Transaction Code</td>
            <td style="width:10px"></td>
            <td style="width:600px">
                <asp:DropDownList ID="txtTransCode" runat="server" DataTextField="Description" DataValueField="Trans_code" AutoPostBack="true"></asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender7" runat="server" TargetControlID="txtTransCode" PromptCssClass="ListSearchExtenderPrompt"
                         QueryPattern="Contains"  QueryTimeout="2000" Enabled="True">
                    </ajaxToolkit:ListSearchExtender></td>
        </tr>
       
        <tr class="BkgColor">
            <td style="height:30px">Pay Sequence Number</td>
            <td></td>
            <td>
                <asp:TextBox ID="txtPaySeq" runat="server" Width="40px"></asp:TextBox></td>
        </tr>

        <tr>
            <td style="height:30px">Pay Period Amount</td>
            <td style="text-align:right">$</td>
            <td>
                 <asp:TextBox ID="txtPayAmt" runat="server" Width="90px"></asp:TextBox></td>
        </tr>

        <tr class="BkgColor">
            <td style="height:30px">Total Pay Amount</td>
            <td style="text-align:right">$</td>
            <td>
                 <asp:TextBox ID="txtTotalAmt" runat="server" Width="90px"></asp:TextBox></td>
        </tr>
        
        <tr>
            <td style="height:30px">Work Release Period</td>
            <td></td>
            <td>
                <asp:DropDownList ID="txtWorkReleasePrd" runat="server" DataTextField="WRPeriod" DataValueField="WRID"></asp:DropDownList></td>
        </tr>

        <tr class="BkgColor">
            <td style="height:25px;width:200px;">Start Date</td>
            <td></td>
            <td style="height:25px;width:600px;">
                <asp:TextBox Width="75px" ID="txtPRDstart" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtPRDstart" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" />
            </td>
        </tr>

        <tr>
            <td style="height:25px;width:200px;">End Date</td>
            <td></td>
            <td style="height:25px;width:600px;">
                <asp:TextBox Width="75px" ID="txtPRDEnd" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtPRDEnd" CssClass="cal_Theme1" PopupButtonID="Img11" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img11" />
            </td>
        </tr>
        
        <tr class="BkgColor">
            <td style="height:30px">Account</td>
            <td></td>
            <td><asp:Label ID="hdnAcctID" runat="server"></asp:Label>
                <asp:Label ID="lblAcctDescr" runat="server"></asp:Label>&nbsp;&nbsp;<asp:LinkButton ID="lnkFindAcct" runat="server">Find Acct</asp:LinkButton>
                &nbsp;&nbsp;<asp:LinkButton ID="lnkAddNew" runat="server">Add New Account</asp:LinkButton>
                &nbsp;&nbsp;<asp:LinkButton ID="lnkEditPayAccount" runat="server">Edit Account</asp:LinkButton>
               <%-- &nbsp;&nbsp;<asp:HyperLink ID="HyperLink1" runat="server"></asp:HyperLink>--%>
            </td>
        </tr>

       <tr>
            <td style="height:30px">Case Number (Display on Check)</td>
            <td style="text-align:right"></td>
            <td>
                 <asp:TextBox ID="txtCaseNbr" runat="server" Width="90px"></asp:TextBox></td>
        </tr>

        <tr class="BkgColor">
            <td style="vertical-align:top">Memo (Display on Check)</td>
            <td></td>
            <td>
                <asp:TextBox CssClass="txtBox" ID="txtMEMO" runat="server" TextMode="MultiLine" Wrap="true" Height="50px" Width="500px"></asp:TextBox>
            </td>
        </tr>


        <tr>
            <td style="height:30px"></td>
            <td></td>
             <td>
                 <asp:Button ID="btnAddTrans" runat="server" Text="Add Transaction" />
                 <asp:Button ID="btnUpdateTrans" runat="server" Text="Update" />
                 <asp:Button ID="btnDelete" runat="server" Text="Delete" />
             </td>
        </tr>

    </table>
</asp:Panel>

