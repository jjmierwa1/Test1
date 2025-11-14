<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ProcessBatch.aspx.vb" Inherits="ProcessBatch" %>
<%@ Register src="~/UserControls/ProcessPayDetail.ascx" tagPrefix="uc1" tagName="PayDetail"  %>
<%@ Register src="~/UserControls/BatchAdjustment.ascx" tagPrefix="uc1" tagName="BatchAdjustment"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <asp:Panel ID="Panel3hiddenvalues" runat="server">
        <asp:Label ID="hdnstatus" runat="server"></asp:Label>
        <asp:Label ID="hdnBatchId" runat="server"></asp:Label>
        <asp:Label ID="hdnInmateId" runat="server"></asp:Label>
        <asp:Label ID="hdnFrequency" runat="server"></asp:Label>
        <asp:Label ID="hdnStart" runat="server"></asp:Label>
        <asp:Label ID="hdnEnd" runat="server"></asp:Label>
    </asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Process Batch"></asp:Label></h1>
</div>

<div id="box">


                <table>
                        <tr>
                            <td style="width:400px"><asp:Label ID="Label1" runat="server"></asp:Label><br /><asp:Label ID="Label2" runat="server"></asp:Label></td>
                            <td style="width:400px;text-align:right"></td>
                        </tr>
                    </table>

<asp:Panel ID="Panel1" runat="server">

    <table>
        <tr>
            <td style="width:80px;"></td>
            <td style="width:930px;">
                   <br /><asp:LinkButton ID="LinkButton6" runat="server">Return To Menu</asp:LinkButton>
                    <asp:LinkButton ID="lnkCloseBatch" runat="server">Close Batch</asp:LinkButton>
                    <br /> <br />
                    <asp:GridView ID="GridView2" runat="server" DataKeyNames="Processid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Processid" HeaderText="Processid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="frequencyidDescr" HeaderText="Frequency" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="startdate" HeaderText="Start Date" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EndDate" HeaderText="End Date" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdtopen" HeaderText="Date Opened" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdtclosed" HeaderText="Date Closed" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="batchstatus" HeaderText="Status" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="60px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="updtby" HeaderText="Opened By" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                   
                        </Columns>

                        <EmptyDataTemplate>
                                No records were selected.
                        
                            </EmptyDataTemplate>
                    </asp:GridView>
                     <br /><br />

                     </td>
                </tr>
            </table>

                   
</asp:Panel>

 
    
              <table>
                  <tr>
            <td style="width:20px;"></td>
            <td style="width:930px;">

                <asp:Panel ID="Panel2" runat="server">

                         <br />
                    
                    <table>
                        <tr>
                            <td></td>
                            <td>
                   


                            </td>
                        </tr>
                        <tr>
                            <td style="width:400px"><asp:LinkButton ID="LinkButton1" runat="server">Return</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                                <asp:LinkButton ID="LinkButton3" runat="server">Add Adjustment</asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;<asp:HyperLink ID="HyperLink1" runat="server">Inmate Info</asp:HyperLink>
                              
                            </td>
                            <td style="width:400px;text-align:right"><asp:Button ID="Button1" runat="server" Text="Save" />&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="Button3" runat="server" Text="OK To Pay All" />
                            </td>
                        </tr>
                    </table>
                    <div align="center"><asp:Label ID="lblProcessMessage" runat="server" Text="Label"></asp:Label></div>
                    <asp:GridView ID="GridView1" runat="server" DataKeyNames="CkProcDBID" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="40" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="TransCodeDescr" HeaderText="Transaction" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="140px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                       
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Account" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="160px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>    
                               <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctNbr" HeaderText="AcctNbr" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="60px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right" DataField="Trans_Amt" HeaderText="Sched Amt" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right" DataField="PayAmt" HeaderText="Pay Amt" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="Trans_Type" HeaderText="Type" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                                <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="Case_No" HeaderText="CaseNbr" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Note" HeaderText="Note" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="180px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                                <asp:TemplateField HeaderText="Process" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ckBox" runat="server"  />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cancel" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="ckCancel" runat="server"  />
                                    </ItemTemplate>
                                </asp:TemplateField>                    
                        </Columns>

                        <EmptyDataTemplate>
                                No records were selected.
                        
                            </EmptyDataTemplate>
                    </asp:GridView>
                    <br /><br />
                
                    <table><tr>
                    <td style="width:500px">
                    <table>
                        <tr>
                            <td></td>
                            <td style="text-align:right">Process Amt</td>
                            <td style="text-align:right"></td>
                        </tr>
                        <tr>
                            <td style="width:100px">Checks</td>
                            <td style="width:100px;text-align:right">
                                $ <asp:Label ID="txttotalCks" runat="server"></asp:Label></td>
                            <td style="width:100px;text-align:right">
                               </td>

                        </tr>
                        <tr>
                            <td>Payments</td>
                            <td style="text-align:right">$ <asp:Label ID="txttotalExp" runat="server"></asp:Label></td>
                            <td style="text-align:right"><%--$ <asp:Label ID="txtokTotalExp" runat="server"></asp:Label>--%></td>
                        </tr>
                        <asp:Panel ID="Panel8" runat="server">
                        <tr>
                            <td>Contra Amount</td>
                            <td style="text-align:right">$ <asp:Label ID="txtContraExp" runat="server"></asp:Label></td>
                            <td style="text-align:right"><%--$ <asp:Label ID="txtOkContraExp" runat="server"></asp:Label>--%></td>
                        </tr>
                        </asp:Panel>
                        <tr>
                            <td>Balance</td>
                            <td style="text-align:right">$ <asp:Label ID="txtBalance" runat="server"></asp:Label></td>
                            <td style="text-align:right"><%--$ <asp:Label ID="txtOkBal" runat="server"></asp:Label>--%></td>
                        </tr>
                    </table>
                        </td>
                    
                   <td style="width:300px">
                             <asp:GridView ID="GridView5" runat="server" DataKeyNames="InmateID" AutoGenerateColumns="False">
                                <AlternatingRowStyle CssClass="AltRowStyle" />
                                    <HeaderStyle CssClass="thead" />
                                    <RowStyle CssClass="RowStyle" />
                                <Columns>
                                            <%--<asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastProcessed" HeaderText="Last Processed" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                                <ItemStyle Width="130px" />
                                                <HeaderStyle CssClass="thead" />
                                            </asp:BoundField> 
                                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Accruals" HeaderText="Arrearage" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                                <ItemStyle Width="100px" />
                                                <HeaderStyle CssClass="thead" />
                                            </asp:BoundField>         
                                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="BalanceHold" HeaderText="BH" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                                <ItemStyle Width="100px" />
                                                <HeaderStyle CssClass="thead" />
                                            </asp:BoundField>                         
                                            <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SecurityDeposit" HeaderText="Security" ReadOnly="True" SortExpression="Value_Integer" >
                                                <ItemStyle Width="100px" />
                                                <HeaderStyle CssClass="thead" />
                                            </asp:BoundField>                         
                                 
                                </Columns>
                                 <EmptyDataTemplate>
                                     <table>
                                         <tr>
                                             <td  style="width:100px" class="thead">Arrearage</td>
                                             <td  style="width:100px" class="thead">BH</td>
                                             <td  style="width:100px" class="thead">Security</td>
                                         </tr>
                                         <tr>
                                             <td>0.00</td>
                                              <td>0.00</td>
                                              <td>0.00</td>
                                         </tr>
                                     </table>
                                 </EmptyDataTemplate>

                       
                            </asp:GridView>

                    </td>
                        <td>
                            <asp:HyperLink ID="HyperLink2" runat="server">View Details</asp:HyperLink>
                        </td>
                       </tr></table>



                </asp:Panel>




                <asp:Panel ID="Panel3" runat="server">
                    <table>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td style="width:400px"><asp:LinkButton ID="LinkButton2" runat="server">Return</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                               <%-- <asp:HyperLink ID="HyperLink3" runat="server">Create Adjustments</asp:HyperLink>--%>&nbsp;&nbsp;&nbsp;
                                 <asp:LinkButton ID="LinkButton7" runat="server">Create/Edit Adjustments</asp:LinkButton>
                                <asp:LinkButton ID="LinkButton4" runat="server">Populate Transactions</asp:LinkButton>
                                  &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="lnkNewBatch" runat="server">Show unprocessed.</asp:LinkButton>
                            </td>
                            <td style="width:400px;text-align:right"><asp:Button ID="Button2" runat="server" Text="Post Selected" /></td>
                        </tr>
                    </table>                   
                    
                     <asp:Label ID="Label3" runat="server"></asp:Label>                  
                    <asp:GridView ID="GridView3" runat="server" DataKeyNames="InmateID" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="40" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="90px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="90px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Totalchecks" ItemStyle-HorizontalAlign="Right" HeaderText="Check Amount" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="TotalSchedExpenses" ItemStyle-HorizontalAlign="Right" HeaderText="Sched Exp" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                           
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="TotalCalcExpenses" ItemStyle-HorizontalAlign="Right" HeaderText="Adjust Exp" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="SchedDiff" ItemStyle-HorizontalAlign="Right" HeaderText="Adjusted Diff" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ExpenseApprove" ItemStyle-HorizontalAlign="Right" HeaderText="Approved Exp" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ApprovedDifferences" ItemStyle-HorizontalAlign="Right" HeaderText="Approved Diff" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                    
                                    <asp:TemplateField HeaderText="OkToProcess" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ckBox" runat="server"  />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                        </Columns>

                       
                    </asp:GridView>
                    <br /><br />


                </asp:Panel>


                <asp:Panel ID="Panel4" runat="server">
                    <uc1:paydetail ID="paydetail2" runat="server" />

                </asp:Panel>


                <asp:Panel ID="Panel5" runat="server">

                    <div style="text-align:center">
                        <asp:Label ID="Label4" runat="server" Text="The Batch cannot be closed because checks have not been assigned to the vendors."></asp:Label>
                    </div>
                </asp:Panel>


                <asp:Panel ID="Panel6" runat="server">
                   <br />
                    <%--<asp:LinkButton ID="LinkButton4" runat="server"></asp:LinkButton>
                    <br /> <br />--%>
                    <asp:GridView ID="GridView4" runat="server" DataKeyNames="Processid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Close Batch" HeaderStyle-CssClass="thead" ItemStyle-Width="90" />
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Processid" HeaderText="Processid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="frequencyidDescr" HeaderText="Frequency" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="startdate" HeaderText="Start Date" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EndDate" HeaderText="End Date" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdtopen" HeaderText="Date Opened" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdtclosed" HeaderText="Date Closed" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="batchstatus" HeaderText="Status" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="60px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="updtby" HeaderText="Opened By" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                   
                        </Columns>

                        <EmptyDataTemplate>
                            
                            </EmptyDataTemplate>
                    </asp:GridView>

                    <asp:Panel ID="Panel7" runat="server">
                            <div style="text-align:center">    
                            There are no open batches. A new batch should be created to process transactions.<br />
                            <asp:LinkButton ID="LinkButton5" runat="server">Create Processing Batch</asp:LinkButton>
                            </div>
                    </asp:Panel>
                     <br /><br />
                </asp:Panel>
            </td>
        </tr>
    </table>







    <asp:Panel ID="Panel9" runat="server">
        <uc1:BatchAdjustment ID="Batchadjustment1" runat="server" />

    </asp:Panel>


</div>


         </td>
    </tr>
</table>

</asp:Content>

