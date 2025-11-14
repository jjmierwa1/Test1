<%@ Control Language="VB" AutoEventWireup="false" CodeFile="Memos.ascx.vb" Inherits="UserControls_Memos" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
<asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
<asp:Label ID="hdnRowID" runat="server"></asp:Label>
<asp:Label ID="hdnWrkRelPrd" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td></td>
        <td>

        <asp:Label ID="Label1" runat="server"></asp:Label><br />
        <asp:Label ID="Label2" runat="server"></asp:Label><br /><br />
        <asp:LinkButton ID="LinkButton1" runat="server">Add Memo</asp:LinkButton>&nbsp;&nbsp;&nbsp;
            <asp:HyperLink ID="HyperLink1" runat="server">Print</asp:HyperLink>
            <br /><br />

            <asp:Panel ID="Panel2" runat="server">
                <table>
                    <tr>
                        <td>Memo Expire Date</td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width:250px"> <asp:TextBox Width="75px" ID="txtMemoExpire" runat="server"></asp:TextBox>
                                         <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtMemoExpire" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                                         <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" /></td>
                                    <td style="width:450px;text-align:right">
                                        <asp:Button ID="btnSubmit" runat="server" CssClass="SubmitButtonBlue" Text="Save Memo" />
                                            <asp:Button ID="btnCancel" runat="server" CssClass="SubmitButtonBlue" Text="Cancel" />
                                    </td>
                                </tr>
                            </table>
                            


                        </td>
                    </tr>
                   <tr>
                        <td style="vertical-align:top">Memo</td>
                        <td>
                            <asp:TextBox CssClass="txtBox" ID="txtMEMO" runat="server" TextMode="MultiLine" Wrap="true" Height="200px" Width="700px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td><br /><br /></td>
                        <td>
                            
                        </td>
                    </tr>
                </table>
            </asp:Panel>



            <asp:Panel ID="Panel3" runat="server">
                <table>
                    <tr>
                        <td><strong>New Date:</strong> </td>
                        <td style="width:200px"> <asp:TextBox Width="75px" ID="txtMemoExpire2" runat="server"></asp:TextBox>
                                         <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtMemoExpire2" CssClass="cal_Theme1" PopupButtonID="Img55" Enabled="True" />
                                         <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img55" /></td>
                                    <td style="width:450px;text-align:right">
                                        <asp:Button ID="Button1" runat="server" CssClass="SubmitButtonBlue" Text="Save Date" />
                                            <asp:Button ID="Button2" runat="server" CssClass="SubmitButtonBlue" Text="Cancel" />
                                    </td>
                    </tr>
                </table>
            </asp:Panel>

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
                            Author: <%#DataBinder.Eval(Container.DataItem, "MemoAuthor")%> &nbsp;&nbsp;&nbsp; Memo Expire: 
                            <asp:LinkButton ID="myCaseID" runat="server" OnCommand="SelectCaseID" CommandName="editInsurance" CommandArgument='<%#Eval("MemoDBID")%>' Text='<%#Eval(" MemoExpire")%>'></asp:LinkButton>

                                                                        ***</strong></td>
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
                            Author: <%#DataBinder.Eval(Container.DataItem, "MemoAuthor")%> &nbsp;&nbsp;&nbsp; Memo Expire: 
                            <asp:LinkButton ID="myCaseID" runat="server" OnCommand="SelectCaseID" CommandName="editInsurance" CommandArgument='<%#Eval("MemoDBID")%>' Text='<%#Eval(" MemoExpire")%>'></asp:LinkButton>

                                                                        ***</strong></td>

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






        </td>
    </tr>
</table>