<%@ Control Language="VB" AutoEventWireup="false" CodeFile="BatchAdjustment.ascx.vb" Inherits="UserControls_BatchAdjustment" %>



<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">


   <asp:Panel ID="Panel1hiddenvalues" runat="server">
        <asp:Label ID="hdnstatus" runat="server"></asp:Label>
        <asp:Label ID="hdnBatchId" runat="server"></asp:Label>
        <asp:Label ID="hdnInmateId" runat="server"></asp:Label>
        <asp:Label ID="hdnFrequency" runat="server"></asp:Label>
        <asp:Label ID="hdnStart" runat="server"></asp:Label>
        <asp:Label ID="hdnEnd" runat="server"></asp:Label>
        <asp:Label ID="hdnRowID" runat="server"></asp:Label>
    </asp:Panel>



            <asp:LinkButton ID="LinkButton1" runat="server">Return To Processing</asp:LinkButton>

        <asp:Panel ID="Panel5AdjustmentList" runat="server">
            <br /><br />
            <strong><asp:Label ID="Label4" runat="server"></asp:Label></strong> 
                  <asp:gridview ID="GridView4" runat="server" DataKeyNames="CkprocDBID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Code" HeaderText="TransCode" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Account" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="250px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Payamt" HeaderText="PayAmount" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="130px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                              
                        </Columns>                            
                        
                        
                      <%--  <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">First</td>
                                    <td style="width:80px" class="thead">Last</td>
                                    <td style="width:70px" class="thead">Book_No</td>
                                    <td style="width:80px" class="thead">TransCode</td>
                                    <td style="width:80px" class="thead">Account</td>
                                    <td style="width:130px" class="thead">PayAmount</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="6">No adjustments were found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>--%>
                        
                       
                        
                </asp:gridview>
            <br /><br />
    </asp:Panel>




    <asp:Panel ID="Panel1" runat="server">
         <table>
            <tr>
                <td>Search <asp:Label ID="Label1" runat="server"></asp:Label></td>
                <td>
                    <asp:TextBox ID="txtBookNbr" runat="server"></asp:TextBox><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="SubmitButtonBlue" />
                </td>
            </tr>
        </table>
    </asp:Panel>

    <asp:Panel ID="Panel2DisplayGrid" runat="server">
                  <asp:gridview ID="GridView1" runat="server" DataKeyNames="InmateId" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WorkPH" HeaderText="WorkPh" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CellPH" HeaderText="Cell" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Street1" HeaderText="Street" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="130px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="False" SortExpression="Value_LongText" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">First</td>
                                    <td style="width:80px" class="thead">Last</td>
                                    <td style="width:70px" class="thead">Book_No</td>
                                    <td style="width:80px" class="thead">WorkPh</td>
                                    <td style="width:80px" class="thead">CellPh</td>
                                    <td style="width:130px" class="thead">Street</td>
                                    <td style="width:100px" class="thead">City</td>
                                    <td style="width:60px" class="thead">State</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="6">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
    </asp:Panel>

     <asp:Panel ID="Panel2" runat="server">

                  <asp:gridview ID="GridView3" runat="server" DataKeyNames="CkProcID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="TransCodeDescr" HeaderText="TransCode" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Account" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="payamt" HeaderText="Amount" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="130px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                               <%-- <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="False" SortExpression="Value_LongText" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>--%>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">First</td>
                                    <td style="width:80px" class="thead">Last</td>
                                    <td style="width:70px" class="thead">Book_No</td>
                                    <td style="width:80px" class="thead">TransCode</td>
                                    <td style="width:80px" class="thead">Account</td>
                                    <td style="width:130px" class="thead">AMount</td>
                                    <%--<td style="width:100px" class="thead">City</td>
                                    <td style="width:60px" class="thead">State</td>--%>
                               </tr>
                               
                               <tr>
                                    <td colspan="6">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>








     </asp:Panel>



     <asp:Panel ID="Panel3" runat="server">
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
       <%-- <tr>
            <td></td>
             <td colspan="2">
                 <asp:LinkButton ID="lnkCancel34" runat="server">Close</asp:LinkButton></td>
        </tr>--%>
        <tr>
            <td colspan="3"> <asp:Label ID="Label3" runat="server"></asp:Label></td>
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
            <td style="height:30px">Pay Amount</td>
            <td style="text-align:right">$</td>
            <td>
                 <asp:TextBox ID="txtNewAmt" runat="server" Width="90px"></asp:TextBox></td>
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
            <td style="vertical-align:top">Memo</td>
            <td></td>
            <td>
                <asp:TextBox CssClass="txtBox" ID="txtMEMO" runat="server" TextMode="MultiLine" Wrap="true" Height="50px" Width="500px"></asp:TextBox>
            </td>
        </tr>

        <tr>
            <td style="height:30px">Case Number</td>
            <td style="text-align:right"></td>
            <td>
                 <asp:TextBox ID="txtCaseNbr" runat="server" Width="90px"></asp:TextBox></td>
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
                <%-- <asp:Button ID="btnUpdateTrans" runat="server" Text="Update" />--%>
                 <asp:Button ID="btnAddTrans" runat="server" Text="Save" />
                  <asp:Button ID="btnCancelTrans" runat="server" Text="Cancel" />
             </td>
        </tr>

    </table>

           </td>
     </tr>
 </table>   

     </asp:Panel>

    <asp:Panel ID="Panel4" runat="server">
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
                <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox><asp:Button ID="Button1" runat="server" Text="Search" />&nbsp;&nbsp;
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
            </td>
  </tr>
</table>
    