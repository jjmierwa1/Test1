<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_Memos.aspx.vb" Inherits="Rpt_Memos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


    <table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Memo Report"></asp:Label></h1>
</div>

<div id="box">
    <br />
     <br />
    <div style="text-align:center"> Select a date and all memos create after or on the date will be displayed:</div><br /><br />
     <div style="text-align:center">  
    <asp:TextBox Width="75px" ID="txtRptDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtRptDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" />
        <asp:Button ID="Button1" runat="server" Text="Run Memo Report" />
    </div>
         <br />
     <br />
     <br />
     <br />
    </div>
               </td>
          </tr>
        </table>
</asp:Content>

