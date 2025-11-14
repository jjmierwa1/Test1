<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_Batch.aspx.vb" Inherits="Rpt_Batch" %>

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
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Processing Transaction Totals"></asp:Label></h1>
</div>

<div id="box">
    <table>
        <tr>
            <td style="width:20px;"></td>
            <td style="width:900px;">

               <asp:Panel ID="Panel1" runat="server">
                   Select Report Transaction Code: <asp:DropDownList ID="txtTransactionCode" runat="server" DataValueField="Trancode" DataTextField="TransCodeDescr">
                                                   </asp:DropDownList>
                   <br /><br />
                   Inmate Arrest Number(optional): <asp:TextBox Width="75px" ID="TextBox1" runat="server"></asp:TextBox>
                   <br /><br />
                   <table>
                       <tr>
                           <td>Date Range:</td>
                           <td></td>
                       </tr>
                       <tr>
                           <td>From</td>
                           <td> <asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" />&nbsp;&nbsp;
                                     </td>
                       </tr>
                       <tr>
                           <td>To</td>
                           <td> <asp:TextBox Width="75px" ID="txtEndDate" runat="server"></asp:TextBox>
                                 <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtEndDate" CssClass="cal_Theme1" PopupButtonID="Img6" Enabled="True" />
                                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img6" />&nbsp;&nbsp;
                                     </td>
                       </tr>
                       <tr>
                           <td></td>
                           <td><asp:Button ID="Button2" runat="server" Text="Run Detail Report" CssClass="SubmitButtonBlueLarge" /><asp:Button ID="Button1" runat="server" Text="Run Summary Report" CssClass="SubmitButtonBlueLarge" /></td>
                       </tr>
                   </table>
                   <br />
<%--                   <br />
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
                    </asp:GridView>--%>
                     <br /><br />
                </asp:Panel>



                <asp:Panel ID="Panel2" runat="server">
                    <asp:LinkButton ID="LinkButton1" runat="server">Return</asp:LinkButton>
                    
                    <asp:Label ID="Label2" runat="server"></asp:Label><br />

                    <br />
                     <asp:GridView ID="GridView1" runat="server" DataKeyNames="cktransdbid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkDate" HeaderText="Check Date" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Inmate Last" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                            
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="Inmate First" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>            
                                                             
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="PayAmt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctNbr" ItemStyle-HorizontalAlign="center" HeaderText="Acct Nbr" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                        
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Paid To" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="300px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>   
                                   
                        </Columns>
                         
                    </asp:GridView>

                    <br />
                    <br />
                   <strong> <asp:Label ID="Label1" runat="server"></asp:Label></strong>
                    <br />
                    <br />
                </asp:Panel>
                

            </td>
        </tr>
    </table>
</div>


         </td>
    </tr>
</table>
</asp:Content>

