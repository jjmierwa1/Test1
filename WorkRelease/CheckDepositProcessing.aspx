<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="CheckDepositProcessing.aspx.vb" Inherits="CheckDepositProcessing" %>
<%@ Register src="~/UserControls/CkDeposit.ascx" tagPrefix="uc1" tagName="CkDeposit"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

        <table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Check Deposit/Review"></asp:Label></h1>
</div>

<div id="box">
       <asp:Panel ID="Panel1" runat="server">
         <table>
            <tr>
                <td style="width:50px;"></td>
                <td style="width:800px;text-align:center">  
                    <br />   
                    <table>
                        <tr>
                            <td style="width:800px;text-align:center">
                                <asp:Label ID="lblMessages" runat="server"></asp:Label> </td>
                        </tr>
                        <asp:Panel ID="Panel5" runat="server">
                                 <tr>
                                    <td style="width:800px;text-align:center"><asp:LinkButton ID="LinkButton2" runat="server">Create Review Batch</asp:LinkButton><br /><br /> </td>
                                </tr>
                            </asp:Panel>

                         <asp:Panel ID="Panel6" runat="server">
                                <tr>
                                    <td style="width:800px;text-align:center">
                                        <asp:LinkButton ID="LinkButton1" runat="server">Create Deposit Batch</asp:LinkButton><br /><br /> </td>
                                </tr>
                       </asp:Panel>

                    </table>
                     <br />  
                </td>
             </tr>
        </table>
    </asp:Panel>


      <asp:Panel ID="Panel2" runat="server">
        <br /><br />
          <table>
            <tr>
                <td style="width:300px;"></td>
                <td style="width:550px;text-align:left">  

        <table>
             <tr>
                <td style="height:30px;width:150px"></td>
                <td style="height:30px;width:400px">
                    <asp:LinkButton ID="lnkReturn" runat="server">Return To Menu</asp:LinkButton>
                </td>
            </tr>


            <tr>
                <td style="height:30px;width:150px">Process Name</td>
                <td style="height:30px;width:400px"><asp:Label ID="txtProcessName" runat="server" Text="Deposit"></asp:Label>
                   <%-- <asp:TextBox ID="txtProcessName" runat="server"></asp:TextBox>--%></td>
            </tr>
             <tr>
                <td style="height:30px">Deposit Date</td>
                <td>
                    <asp:TextBox Width="75px" ID="txtrunDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtrunDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" /></td>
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
                <td></td>
                <td style="text-align:left">
                    <asp:Button ID="Button1" runat="server" Text="Create" CssClass="SubmitButtonBlue" /></td>
            </tr>
        </table>

                     <br />  
                </td>
             </tr>
        </table>

        <br /><br />
    </asp:Panel>



     <asp:Panel ID="Panel4" runat="server">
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


</div>
               </td>
          </tr>
        </table>






</asp:Content>

