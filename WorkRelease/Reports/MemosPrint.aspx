<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="MemosPrint.aspx.vb" Inherits="Reports_MemosPrint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <asp:Label ID="hdnInmateID" runat="server"></asp:Label>
    <table class="TableDefault">
        <tr>
            <td style="height:20px;vertical-align:top;width:150px">Inmate:</td>
            <td style="height:20px;vertical-align:top;width:350px">
                <asp:Label ID="txtInmate" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px;vertical-align:top;width:150px">Arrest Number:</td>
            <td style="height:20px;vertical-align:top;width:350px">
                <asp:Label ID="Label1" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px;vertical-align:top;width:150px">Print Date:</td>
            <td style="height:20px;vertical-align:top;width:350px">
                <asp:Label ID="Label2" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px;vertical-align:bottom;width:150px">Filter Date:</td>
            <td style="height:20px;vertical-align:bottom;width:350px">
               <asp:TextBox Width="75px" ID="txtFIlter" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtFIlter" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="../images/Calendar_scheduleHS.png" id="Img1" />
                &nbsp;&nbsp;&nbsp;<asp:Button ID="btnFilter" runat="server" Text="Filter" />
            </td>
        </tr>
    </table>
    <br />
    <br />
    <asp:Label ID="lblFilterMessage" runat="server"></asp:Label>        
    <asp:Panel ID="Panel1" runat="server">
                   <asp:Repeater id="RepeaterControl" runat="server">
                      <HeaderTemplate>
                        <table class="thead">
                            <tr>
                                <td style="width:810px">Comments</td>
                            </tr>
                      </HeaderTemplate>


                      <ItemTemplate>
                        <tr class="RowStyle">
                            <td style="height:20px;vertical-align:top;"><strong>*** Memo Time:&nbsp;&nbsp;<%#DataBinder.Eval(Container.DataItem, "MemoDate")%>&nbsp;&nbsp;&nbsp;  
                            Author: <%#DataBinder.Eval(Container.DataItem, "MemoAuthor")%> ***</strong></td>
                        </tr>
                        <tr style="vertical-align:top;" class="RowStyle">
                            <td style="vertical-align:top;"><%#DataBinder.Eval(Container.DataItem, "MemoTxt")%></td>
                        </tr>
                          <tr>
                              <td><br /></td>
                          </tr>
             
                      </ItemTemplate>

                     <AlternatingItemTemplate>
                        <tr class="AltRowStyle">
                            <td style="height:20px;vertical-align:top;"><strong>*** Memo Time:&nbsp;&nbsp;<%#DataBinder.Eval(Container.DataItem, "MemoDate")%>&nbsp;&nbsp;&nbsp;  
                            Author: <%#DataBinder.Eval(Container.DataItem, "MemoAuthor")%> ***</strong></td>
                        </tr>
                        <tr class="AltRowStyle">
                            <td style="vertical-align:top;"><%#DataBinder.Eval(Container.DataItem, "MemoTxt")%></td>
                        </tr>
                        <tr>
                            <td><br /></td>
                         </tr>
                     </AlternatingItemTemplate>

          
          
                      <FooterTemplate>
                        </table>
                      </FooterTemplate>
                </asp:Repeater>
                

            </asp:Panel>

</asp:Content>

