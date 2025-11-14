<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="PayCalendar.aspx.vb" Inherits="PayCalendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


<asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnServerID" runat="server"></asp:Label>
   <asp:Label ID="hdnReceiptID" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Pay Calendar Definition"></asp:Label></h1>
</div>

<div id="box">
    <table>
        <tr>
            <td style="width:300px;"></td>
            <td style="width:450px;">
                <br /><br />
                Pay Calendar: <asp:DropDownList ID="txtPayCalendar" runat="server" DataTextField="Description" DataValueField="XlatDBID" AutoPostBack="true"></asp:DropDownList>

                <asp:Panel ID="Panel1" runat="server">
                    <br /><br />
                    <table>
                        <tr>
                            <td colspan="2">Create Processing Periods</td>
                        </tr>
                     
                        <tr>
                            
                                <td>End Date</td>
                                <td>
                                    <asp:TextBox Width="75px" ID="txtEndDate" runat="server"></asp:TextBox>
                                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtEndDate" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" />&nbsp;&nbsp;
                                     <asp:Button ID="Button1" runat="server" Text="Create Calendar" CssClass="SubmitButtonBlue" />
                                </td>
                            
                        </tr>
                        <tr>
                            <td colspan="2">
                               
                            </td>
                        </tr>
                    </table>

                    <br /><br />
                   <%-- <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>--%>
                </asp:Panel>



                <asp:Panel ID="Panel2" runat="server">
                    <br />
                    <asp:LinkButton ID="LinkButton1" runat="server">Create Addition Periods</asp:LinkButton>
                    <br /><br />
                   <asp:gridview ID="GridView1" runat="server" DataKeyNames="PayID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                               <%--  --%><asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" SelectText="Close Period" ShowEditButton="False" >
                                    <ItemStyle Width="100px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="AccrueThruDate" HeaderText="Accrue Thru Date" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="180px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="StatusDescr" HeaderText="Status" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="180px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                               
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            No records found.
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
                </asp:Panel>













            </td>
          </tr>
     </table>
</div>
        </td>
    </tr>
</table>

</asp:Content>

