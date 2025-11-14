<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Statement.aspx.vb" Inherits="Reports_Statement" %>
<%@ Register src="~/UserControls/Statement2.ascx" tagPrefix="uc1" tagName="Statement"  %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" type="text/css" href="../css/stylesheet.css" />
    <link rel="stylesheet" type="text/css" href="css/niftyCorners.css"/>
    <link rel="stylesheet" type="text/css" href="css/niftyPrint.css" media="print" />
    <script type="text/javascript" src="css/nifty.js" ></script>
    <script type="text/javascript" src="css/layout.js" ></script>

     <meta http-equiv="X-UA-Compatible" content="IE=8" />
      
    <title>Frederick County Work Release System</title>
</head>
<body>
    <form id="form1" runat="server">
         <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
    <div>

        
         <asp:Panel ID="Panel1Hidden" runat="server">
            <asp:Label ID="hdnInmateID" runat="server"></asp:Label>
              <asp:Label ID="hdnProcessID" runat="server"></asp:Label>
              <asp:Label ID="hdnRunningBal" runat="server"></asp:Label>
        </asp:Panel>

       

        <asp:Panel ID="Panel1" runat="server">
        <div align="center"><h3>Frederick County Work Release</h3></div>
        <div style="text-align:center"><h1><asp:Label ID="lblMessage" runat="server"></asp:Label></h1></div>

         <br />
            <table>
                <tr>
                    <td>Inmate Name:</td>
                    <td><asp:Label ID="Label2" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Arrest Number:</td>
                    <td><asp:Label ID="Label3" runat="server"></asp:Label></td>
                </tr>
           </table>

            <br />
            <table>
                <tr>
                    <td>Start Date</td>
                    <td>
                        <asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                         <ajaxToolkit:CalendarExtender ID="CalendarExtender34" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img12" Enabled="True" />
                         <img alt="Click" src="../images/Calendar_scheduleHS.png" id="Img12" />
                           </td>
                </tr>
                <tr>
                    <td>End Date</td>
                    <td> <asp:TextBox Width="75px" ID="txtEndDate" runat="server"></asp:TextBox>
                         <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtEndDate" CssClass="cal_Theme1" PopupButtonID="Img22" Enabled="True" />
                         <img alt="Click" src="../images/Calendar_scheduleHS.png" id="Img22" /></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="Button1" runat="server" Text="Run Report" /></td>
                </tr>
            </table>
        </asp:Panel>



             <asp:Panel ID="Panel3" runat="server">
                       

                    <br /> <br />
         <strong>"OR" - Select batch to print.</strong>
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


        <asp:Panel ID="Panel2" runat="server">
            <asp:LinkButton ID="LinkButton1" runat="server">Return To Criteria</asp:LinkButton>
             <uc1:Statement ID="Statement1" runat="server" />
        </asp:Panel>

    </div>
    </form>
</body>
</html>
