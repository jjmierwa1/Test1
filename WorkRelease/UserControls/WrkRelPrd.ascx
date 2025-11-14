<%@ Control Language="VB" AutoEventWireup="false" CodeFile="WrkRelPrd.ascx.vb" Inherits="UserControls_WrkRelPrd" %>

<asp:Panel ID="Panel1hdnValues" runat="server">
<asp:Label ID="hdnBookNbr" runat="server"></asp:Label><br />
    <asp:Label ID="hdnRowID" runat="server"></asp:Label><br />
    <asp:Label ID="hdnWrType" runat="server"></asp:Label><br />
    <asp:Label ID="hdnWrkBegan" runat="server"></asp:Label><br />
    <asp:Label ID="hdnWrEnd" runat="server"></asp:Label><br />
    <asp:Label ID="hdnPayFreq" runat="server"></asp:Label><br />
    <asp:Label ID="hdnCkRun" runat="server"></asp:Label><br />
    <asp:Label ID="hdnFirstCk" runat="server"></asp:Label><br />
    <asp:Label ID="hdnLastCk" runat="server"></asp:Label><br />
<br />
</asp:Panel>


        <asp:Label ID="Label1" runat="server"></asp:Label><br />
        <asp:Label ID="Label2" runat="server"></asp:Label><br /><br />

<asp:Panel ID="Panel1" runat="server">
        
    <asp:LinkButton ID="LinkButton1" runat="server">Add Work Release Period</asp:LinkButton>&nbsp;&nbsp;&nbsp;
            <asp:HyperLink ID="HyperLink1" runat="server">View Audit</asp:HyperLink><br /><br />
             <asp:gridview ID="GridView1" runat="server" DataKeyNames="WRID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WR_Began" HeaderText="WR Began" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LstDayWrkRel" HeaderText="WR End" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WR_End" HeaderText="End Processing" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="PayFreqDescr" HeaderText="Pay Freq" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkRunFirst" HeaderText="1st Ck Run" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CkRunLast" HeaderText="Ck Run Last" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="UpdtBy" HeaderText="Updtby" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EffDate" HeaderText="EffDate" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">WR Began</td>
                                    <td style="width:80px" class="thead">WF End</td>
                                    <td style="width:70px" class="thead">Pay Freq</td>
                                    <td style="width:80px" class="thead">1st Chk Run</td>
                                    <td style="width:80px" class="thead">Last Ck Run</td>
                                    <td style="width:100px" class="thead">UpdtBy</td>
                                    <td style="width:90px" class="thead">EffDt</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="8">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
</asp:Panel>

<asp:Panel ID="Panel2" runat="server">

    <table>
        <tr>
            <td></td>
            <td> <asp:Label ID="lblMessage" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:25px">Processing Day</td>
            <td>
                
                <asp:DropDownList ID="txtProcessingDay" runat="server" DataTextField="Description" DataValueField="DayNbr"></asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="txtProcessingDay" PromptCssClass="ListSearchExtenderPrompt"
                             QueryPattern="Contains"  QueryTimeout="2000" Enabled="True">
                        </ajaxToolkit:ListSearchExtender>
            </td>
        </tr> 
        
        <tr class="BkgColor">
            <td style="height:25px">Pay Frequecy</td>
            <td>
                <asp:DropDownList ID="txtFrequecy" runat="server" DataTextField="Description" DataValueField="xlatDBID"></asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender7" runat="server" TargetControlID="txtFrequecy" PromptCssClass="ListSearchExtenderPrompt"
                             QueryPattern="Contains"  QueryTimeout="2000" Enabled="True">
                        </ajaxToolkit:ListSearchExtender>
            </td>
        </tr>
        <tr>
            <td style="height:25px">Hourly Pay Rate</td>
            <td>
                <asp:TextBox Width="75px" ID="txtHrlRate" runat="server"></asp:TextBox>
                 
            </td>
        </tr>
         <tr class="BkgColor">
            <td style="height:25px">Weekly Nbr Hours</td>
            <td>
                <asp:TextBox Width="75px" ID="txtNbrHours" runat="server"></asp:TextBox>
                 
            </td>
        </tr>
         <tr>
            <td style="height:25px;width:200px;">Work Release Begin</td>
            <td style="height:25px;width:600px;">
                <asp:TextBox Width="75px" ID="TextBox1" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TextBox1" CssClass="cal_Theme1" PopupButtonID="Img5" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img5" />
            </td>
        </tr>
         <tr class="BkgColor">
            <td style="height:25px">Work Release End Date</td>
            <td>
                <asp:TextBox Width="75px" ID="txtLstDay" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtLstDay" CssClass="cal_Theme1" PopupButtonID="Img55" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img55" />
            </td>
        </tr>


        <tr>
            <td style="height:25px">Last Processing Date</td>
            <td>
                <asp:TextBox Width="75px" ID="txtWrEnd" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtWrEnd" CssClass="cal_Theme1" PopupButtonID="Img2" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img2" />
            </td>
        </tr>
       




         <tr class="BkgColor">
            <td style="height:25px">First Check Date</td>
            <td>
                <asp:TextBox Width="75px" ID="txtCkDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtCkDate" CssClass="cal_Theme1" PopupButtonID="Img3" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img3" /> (input Friday of first processing week)
            </td>
        </tr>
         <tr>
            <td style="height:25px">Date Last Check Received</td>
            <td>
                <asp:Label ID="txtLstChkDt" runat="server"></asp:Label>
               <%-- <asp:TextBox Width="75px" ID="txtLstChkDt" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtLstChkDt" CssClass="cal_Theme1" PopupButtonID="Img4" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img4" />--%>
            </td>
        </tr>


        <tr>
            <td></td>
            <td>
                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="SubmitButtonBlue" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="SubmitButtonBlue" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="SubmitButtonBlue" />
                 <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="SubmitButtonBlue" />
            </td>
        </tr>
    </table>

</asp:Panel>
