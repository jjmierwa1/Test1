<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_Criteria.aspx.vb" Inherits="Rpt_Criteria" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <asp:Panel ID="Panel1" runat="server">

        <table>
           <%-- <tr>
                <td>Memo Date Greater Than:</td>
                <td> <asp:TextBox Width="75px" ID="txtRptDate" runat="server"></asp:TextBox>
                     <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtRptDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                     <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" /></td>
            </tr>--%>
            <tr>
                <td>Inmate ID Optional:</td>
                <td> <asp:TextBox Width="75px" ID="TextBox1" runat="server"></asp:TextBox></td>
            </tr>
            <%--<tr>
                <td></td>
                <td> <asp:Button ID="Button1" runat="server" Text="Run Statements" /></td>
            </tr>--%>
        </table>
        
       

    </asp:Panel>

     <asp:Panel ID="Panel2" runat="server">
                       

                    <br /> <br />
         Select batch to print.  All statements in the batch will be selected.
                    <asp:GridView ID="GridView2" runat="server" DataKeyNames="Processid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Print" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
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

     <asp:Panel ID="Panel3" runat="server"></asp:Panel>
</asp:Content>

