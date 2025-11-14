<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ProcessPayDetail.ascx.vb" Inherits="UserControls_ProcessPayDetail" %>

<asp:Panel ID="Panel3hiddenvalues" runat="server">
    <asp:Label ID="hdnLineID" runat="server"></asp:Label>
    <asp:Label ID="hdnProcessId" runat="server"></asp:Label>
    <asp:Label ID="hdnBatchId" runat="server"></asp:Label>
        <asp:Label ID="hdnInmateId" runat="server"></asp:Label>
     <asp:Label ID="hdnTransCode" runat="server"></asp:Label>
    <asp:Label ID="hdnCalcAmt" runat="server"></asp:Label>
    <asp:Label ID="hdnAccount" runat="server"></asp:Label>
</asp:Panel>


<asp:Panel ID="Panel1" runat="server">
    <br /><br />
 <table>
     <tr>
         <td class="tborder">
    <table>
        
        <tr>
            <td></td>
            <td colspan="2">
                <asp:Label ID="lblmessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td></td>
             <td colspan="2">
                 <asp:LinkButton ID="lnkCancel34" runat="server">Close</asp:LinkButton></td>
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
       
          <tr>
            <td style="height:30px">Scheduled Amount</td>
            <td style="text-align:right">$</td>
            <td><asp:Label ID="txtSchedAmt" runat="server"></asp:Label>
                 </td>
        </tr>

        <tr>
            <td style="height:30px">Calculated Amount</td>
            <td style="text-align:right">$</td>
            <td><asp:Label ID="txtCalcAmt" runat="server"></asp:Label>
                 </td>
        </tr>

        <tr>
            <td style="height:30px">New Pay Amount</td>
            <td style="text-align:right">$</td>
            <td>
                 <asp:TextBox ID="txtNewAmt" runat="server" Width="90px"></asp:TextBox></td>
        </tr>

        <tr>
            <td style="height:30px">Returned Check</td>
            <td style="text-align:right"></td>
            <td>
                <asp:CheckBox ID="ckReturnCk" runat="server" Text="Check if returned." /></td>
        </tr>
        
        <tr>
            <td style="height:30px">Account</td>
            <td></td>
            <td><asp:Label ID="hdnAcctID" runat="server"></asp:Label>
                <asp:Label ID="lblAcctDescr" runat="server"></asp:Label>&nbsp;&nbsp;<asp:LinkButton ID="lnkFindAcct" runat="server">Find Acct</asp:LinkButton>
                &nbsp;&nbsp;<asp:LinkButton ID="lnkAddNew" runat="server">Add New Account</asp:LinkButton>
            </td>
        </tr>

        <tr>
            <td style="height:30px">Case Number</td>
            <td style="text-align:right"></td>
            <td>
                 <asp:TextBox ID="txtCaseNbr" runat="server" Width="90px"></asp:TextBox></td>
        </tr>

        <tr>
            <td style="vertical-align:top">Memo</td>
            <td></td>
            <td>
                <asp:TextBox CssClass="txtBox" ID="txtMEMO" runat="server" TextMode="MultiLine" Wrap="true" Height="50px" Width="500px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Status</td>
            <td></td>
            <td>
                <asp:CheckBoxList ID="ckPayStatus" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Ok to Pay" Value="O"></asp:ListItem>
                    <asp:ListItem Text="Cancel Transaction" Value="X"></asp:ListItem>
                    <asp:ListItem Text="Clear Status" Value="C"></asp:ListItem>
                </asp:CheckBoxList>
                </td>
        </tr>


        <tr>
            <td style="height:30px"></td>
            <td></td>
             <td>
                 <asp:Button ID="btnUpdateTrans" runat="server" Text="Update" />
                 <asp:Button ID="btnAddTrans" runat="server" Text="Add" />
             </td>
        </tr>

    </table>

           </td>
     </tr>
 </table>   
</asp:Panel>



<asp:Panel ID="Panel2" runat="server">
 <br /><br />
 <table>
     <tr>
         <td class="tborder">


    <table>
       <tr>
           <td colspan="2">
               <asp:LinkButton ID="lnkreturnacct" runat="server">Return</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;
               <asp:LinkButton ID="lnkAddAccount" runat="server">Add New Account</asp:LinkButton>
           </td>
       </tr>
         <tr>
            <td style="width:100px;vertical-align:top;text-align:right;">Search</td>
            <td style="width:600px">
                <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox><asp:Button ID="btnSearch" runat="server" Text="Search" />&nbsp;&nbsp;
                <asp:RadioButtonList ID="rbnsearch" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Account" Value="A" Selected="True"></asp:ListItem>
                     <asp:ListItem Text="Name" Value="D"></asp:ListItem>
                    <asp:ListItem Text="Both" Value="B"></asp:ListItem>
                </asp:RadioButtonList>
                 
            </td>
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

         </td>
     </tr>
 </table>  
</asp:Panel>

<asp:Panel ID="Panel3" runat="server">

</asp:Panel>
