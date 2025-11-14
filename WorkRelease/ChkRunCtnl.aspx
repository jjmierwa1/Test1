<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ChkRunCtnl.aspx.vb" Inherits="ChkRunCtnl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <asp:Panel ID="Panel3hiddenvalues" runat="server">
        <asp:Label ID="hdnstatus" runat="server"></asp:Label>
        <asp:Label ID="hdnBatchId" runat="server"></asp:Label>
        <asp:Label ID="hdnFrequency" runat="server"></asp:Label>
        <asp:Label ID="hdnStart" runat="server"></asp:Label>
        <asp:Label ID="hdnEnd" runat="server"></asp:Label>
        <asp:Label ID="hdnPayID" runat="server"></asp:Label>
    </asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Create Processing Batch"></asp:Label></h1>
</div>

<div id="box">
    <table>
        <tr>
            <td style="width:200px;"></td>
            <td style="width:650px;">
      
    <asp:Panel ID="Panel3" runat="server">
        <br /><br />
        <div style="text-align:center">
            <asp:Label ID="Label4" runat="server"></asp:Label><br /><br />
            <asp:LinkButton ID="Button2" runat="server"><asp:Label ID="Label5" runat="server" Text="Batch Listing"></asp:Label></asp:LinkButton>
            &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton5" runat="server">Return To Menu</asp:LinkButton>
             
        </div>
        <br /><br />
    </asp:Panel> 

                
    <asp:Panel ID="Panel2" runat="server">
        <br /><br />
        <div style="text-align:center">
            <asp:Label ID="lblConfirm" runat="server"></asp:Label><br />
            <asp:LinkButton ID="LinkButton1" runat="server"><asp:Label ID="Label3" runat="server" Text="Populate Batch Transactions"></asp:Label></asp:LinkButton>
            <asp:LinkButton ID="LinkButton3" runat="server"><asp:Label ID="Label7" runat="server" Text="Process Batch"></asp:Label></asp:LinkButton>
           
        </div>
        <br /><br />
    </asp:Panel>           
                   
    <asp:Panel ID="Panel1" runat="server">
        <br /><br />
        
        <table>
             <tr>
                    <td></td>
                    <td> <asp:LinkButton ID="LinkButton2" runat="server"><asp:Label ID="Label6" runat="server" Text="Batch Listing"></asp:Label></asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton4" runat="server">Return To Menu</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;<asp:HyperLink ID="HyperLink1" runat="server">View Checks To be Imported</asp:HyperLink>
                        <br /><br />
                    </td>
                </tr>
               
             <tr>
                    <td></td>
                    <td><asp:Label ID="lblPostMsg" runat="server"></asp:Label></td>
                </tr>
            <tr>
                <td style="height:30px;width:200px">Process Period</td>
                <td style="height:30px;width:500px">
                     <asp:DropDownList ID="ddProcessPrd" runat="server" DataTextField="Description" DataValueField="xlatDBID" AutoPostBack="true" AppendDataBoundItems="true">
                         <asp:ListItem Value="0" Text="All"></asp:ListItem>
                          </asp:DropDownList>
                    <asp:Label ID="lblProcessPrd" runat="server"></asp:Label>
                   </td>
            </tr>

             <tr>
                <td style="height:30px;width:200px">Start Date</td>
                <td style="height:30px;width:500px">
                    
                    <asp:Label ID="txtStartDate" runat="server"></asp:Label>
                   </td>
            </tr>

            <tr>
                <td style="height:30px;width:200px">Accrue Thru Date</td>
                <td style="height:30px;width:500px">
                    
                    <asp:Label ID="txtAccrueThruDt" runat="server"></asp:Label>
                   </td>
            </tr>

           <%--  <tr>
                <td style="height:30px">Start Date</td>
                <td>
                    <asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" />
                    <asp:Label ID="Label1" runat="server"></asp:Label>
                </td>
            </tr>--%>
              <%--<tr>
                <td style="height:30px">Accrue Thru Date</td>
                <td>
                    <asp:TextBox Width="75px" ID="txtAccrueThruDt" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtAccrueThruDt" CssClass="cal_Theme1" PopupButtonID="Img2" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img2" />
                    <asp:Label ID="Label2" runat="server"></asp:Label>
                </td>
            </tr>--%>
            <tr>
                <td></td>
                <td style="text-align:left">
                    <asp:Button ID="Button1" runat="server" Text="Create Batch" CssClass="SubmitButtonBlue" /></td>
            </tr>

            <tr>
                <td></td>
                <td> <asp:Label ID="lblCntChecks" runat="server"></asp:Label></td>
            </tr>
        </table>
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

