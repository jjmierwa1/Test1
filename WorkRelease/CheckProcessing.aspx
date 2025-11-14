<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="CheckProcessing.aspx.vb" Inherits="CheckProcessing" %>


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
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Check Processing"></asp:Label></h1>
</div>

<div id="box">
    <table>
        <tr>
            <td style="width:20px;"></td>
            <td style="width:900px;">

               <asp:Panel ID="Panel1" runat="server">
                   <br />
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
                </asp:Panel>

                <asp:Panel ID="Panel2" runat="server">
                    <table>
                         <tr>
                            <td><strong>Description</strong></td>
                             <td><strong>Action</strong></td>
                             <td><strong>Message</strong></td>
                        </tr>

                        <tr>
                            <td style="width:300px;height:30px">Processing Batch:</td>
                            <td style="width:180px">
                                <asp:Label ID="lblBatchID" runat="server"></asp:Label></td>
                             <td style="width:350px"><asp:Label ID="Label11" runat="server"></asp:Label></td>
                        </tr>
                        
                       
                       <asp:Panel ID="Panel63" runat="server">
                            <tr>
                                <td style="height:30px">
                                    <asp:Label ID="Label10" runat="server" Text="Step 1: Get approved transactions to process"></asp:Label>
                                </td>
                                <td>
                                    <asp:Button ID="btnGetTransactions" runat="server" Text="Select Transactions" /></td>
                                <td>
                                    <asp:Label ID="Label4" runat="server"></asp:Label></td>
                            </tr>
                        </asp:Panel>


                        <asp:Panel ID="Panel6" runat="server">
                            <tr>
                                <td style="height:30px">Step 2: Listing of Vendors to be paid w/detail</td>
                                <td><asp:HyperLink ID="HyperLink2" runat="server">View Vendor Detail Report</asp:HyperLink>
                                    <%--<asp:Button ID="btnViewRept" runat="server" Text="View Report(2)" />--%></td>
                                <td>
                                    <asp:Label ID="Label5" runat="server"></asp:Label></td>
                            </tr>
                        </asp:Panel>
                        <asp:Panel ID="Panel7" runat="server">
                            <tr>
                                <td style="height:30px">Step 3: Create Vendor Checks</td>
                                <td>
                                    <asp:Button ID="btnCreateVendor" runat="server" Text="Create Vendors" /></td>
                                <td>
                                    <asp:Label ID="Label6" runat="server"></asp:Label></td>
                            </tr>
                        </asp:Panel>
                       

                         </table>
                     </asp:Panel>
                


                <asp:Panel ID="Panel3" runat="server">
                    <table>
                        <tr><td style="width:680px"">
                           
                               <table>
                                    <tr>
                                        <td style="height:30px">Starting Check Number:</td>
                                        <td>
                                            <asp:TextBox Width="75px" ID="txtChkNbr" runat="server"></asp:TextBox></td>
                                    </tr>

                                    <tr>
                                        <td style="height:30px">Check Date</td>
                                        <td>
                                            <asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                                             <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                                             <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" />
                                                <asp:Label ID="Label2" runat="server"></asp:Label>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="height:30px">Create Check Run</td>
                                        <td>
                                            <asp:Button ID="btnCheckNbrs" runat="server" Text="Add Check Numbers" />
                                            <asp:Button ID="btnRecreateCkNbr" runat="server" Text="Recreate Check Numbers" />
                                        </td>
                                    </tr>
                        
                                </table>
                            </td>
                            <td style="width:350px;vertical-align:top;">
                                <asp:Label ID="lblCheckMessage" runat="server"></asp:Label>
                            </td>
                        </tr>

                    </table>
                </asp:Panel>

                <asp:Panel ID="Panel5" runat="server">
                    <table>
                       <tr>
                            <td style="width:300px;height:30px">Step 4: Checks have been created</td>
                            <td style="width:180px">
                                <asp:HyperLink ID="HyperLink1" runat="server">View Check Register</asp:HyperLink>
                               <%-- <asp:Button ID="btnCheckRpt" runat="server" Text="Check Report(5)" />--%></td>
                            <td style="width:350px">
                                <asp:Label ID="Label7" runat="server"></asp:Label></td>
                        </tr>

                        <asp:Panel ID="Panel8" runat="server">
                             <tr>
                                <td style="height:30px">Step 5: Print Checks</td>
                                <td>
                                    <asp:Button ID="btnPrintChecks" runat="server" Text="Print Checks" /></td>
                                 <td>
                                    <asp:Label ID="Label8" runat="server"></asp:Label></td>
                            </tr>

                            <tr>
                                <td style="height:30px">Print Check Vendor List</td>
                                <td>
                                    <asp:HyperLink ID="HyperLink3" runat="server">Print Vendor Detail</asp:HyperLink></td>
                                 <td>
                                    <asp:Label ID="Label12" runat="server"></asp:Label></td>
                            </tr>
                        </asp:Panel>

                         <asp:Panel ID="Panel9" runat="server">
                              <tr>
                                <td style="height:30px">Step 6: Close Batch / Create Positive Pay File</td>
                                <td>
                                    <asp:Button ID="btnCLoseBatch" runat="server" Text="Close Batch" /></td>
                                  <td>
                                    <asp:Label ID="Label9" runat="server"></asp:Label></td>
                            </tr>
                        </asp:Panel>
                    </table>
                </asp:Panel>

                <asp:Panel ID="Panel4" runat="server">
                   <br />
                    <strong><asp:Label ID="Label3" runat="server"></asp:Label></strong>
                    <br /><br />
                    <asp:GridView ID="GridView1" runat="server" DataKeyNames="Processid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                   <%-- <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CheckNbr" HeaderText="Check" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="50px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkAmount" HeaderText="Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="90px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkDate" HeaderText="Date" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Accout" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="200px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Address1" HeaderText="Address" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="180px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="60px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Zip" HeaderText="Zip" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                   
                        </Columns>

                        <EmptyDataTemplate>
                                No records were selected.
                        
                            </EmptyDataTemplate>
                    </asp:GridView>
                     <br /><br />

                    <strong><asp:Label ID="Label1" runat="server"></asp:Label></strong>
                    <br /><br />
                </asp:Panel>


            </td>
        </tr>
    </table>
</div>


         </td>
    </tr>
</table>
</asp:Content>

