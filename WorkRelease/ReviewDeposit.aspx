<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ReviewDeposit.aspx.vb" Inherits="ReviewDeposit" %>
<%@ Register src="~/UserControls/CkDeposit.ascx" tagPrefix="uc1" tagName="CkDeposit"  %>
<%@ Register src="~/UserControls/CkBatchList.ascx" tagPrefix="uc1" tagName="CkBatchList"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">
<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Check Deposit Review"></asp:Label></h1>
</div>

<div id="box">
    <asp:Panel ID="Panel4" runat="server">
           
        <div style="text-align:center">
               <br /><br />  
                <asp:Label ID="Label1" runat="server"></asp:Label>
                <br />
                        <asp:LinkButton ID="LinkButton1" runat="server">View Batches</asp:LinkButton>
               <br /><br />
           </div> 
    </asp:Panel>

    <table>
        <tr>
            <td style="width:300px;"></td>
            <td style="width:650px;">

                 

                 <asp:Panel ID="Panel1" runat="server">
                    <br /><br />
                    <table>
                        <tr>
                            <td style="height:30px;width:200px"></td>
                            <td style="height:30px;width:500px">
                                <asp:LinkButton ID="Button2" runat="server">Find Batch</asp:LinkButton>
                               <%-- <asp:TextBox ID="txtProcessName" runat="server"></asp:TextBox>--%></td>
                        </tr>
                        <tr>
                            <td style="height:30px;width:200px">Process Name</td>
                            <td style="height:30px;width:500px"><asp:Label ID="txtProcessName" runat="server" Text="Review"></asp:Label>
                               <%-- <asp:TextBox ID="txtProcessName" runat="server"></asp:TextBox>--%></td>
                        </tr>
                         <tr>
                            <td style="height:30px">Review Date</td>
                            <td><asp:Label ID="txtrunDate" runat="server" Text="Label"></asp:Label>
                               <%-- <asp:TextBox Width="75px" ID="txtrunDate" runat="server"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtrunDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                             <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" />--%></td>
                        </tr>
                         <tr>
                            <td style="height:30px">Effective Date</td>
                            <td>
                                <asp:Label ID="txtAccrueThruDt" runat="server" Text="Label"></asp:Label>
                                <%--<asp:TextBox Width="75px" ID="txtAccrueThruDt" runat="server"></asp:TextBox>
                                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtAccrueThruDt" CssClass="cal_Theme1" PopupButtonID="Img2" Enabled="True" />
                                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img2" />--%></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align:center">
                                <asp:Button ID="Button1" runat="server" Text="Create" CssClass="SubmitButtonBlue" /></td>
                        </tr>
                    </table>
                    <br /><br />
                </asp:Panel>
             </td>
        </tr>
    </table>


            <asp:Panel ID="Panel2" runat="server">
                <br /><br />
            <table>
                <tr>
                    <td style="width:50px;"></td>
                    <td style="width:850px;">       
                        <uc1:CkDeposit ID="CkDepost1" runat="server" />
                    </td>
                 </tr>
            </table>
                <br /><br />
             </asp:Panel> 
                
        <asp:Panel ID="Panel3" runat="server">
            <br /><br />
            <table>
                <tr>
                    <td style="width:50px;"></td>
                    <td style="width:850px;">       
                        <uc1:CkBatchList ID="CkBatchList1" runat="server" />
                    </td>
                 </tr>
            </table>
            <br /><br />
        </asp:Panel>        
           
    
          <asp:Panel ID="Panel5" runat="server">
            <br /><br />
            <table>
                <tr>
                    <td style="width:50px;"></td>
                    <td style="width:850px;">       
                        <table>
                            <tr>
                                <td>Create Review Batch</td>
                            </tr>
                            <tr>
                                <td>Create Deposit Batch</td>
                            </tr>
                            
                        </table>

                    </td>
                 </tr>
            </table>
            <br /><br />
        </asp:Panel>        
           
 </div>
        
             </td>
        </tr>
    </table>
</asp:Content>

