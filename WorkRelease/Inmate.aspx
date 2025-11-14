<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Inmate.aspx.vb" Inherits="Inmate" %>
<%@ Register src="~/UserControls/InmateName.ascx" tagPrefix="uc1" tagName="InmateName"  %>
<%@ Register src="~/UserControls/WrkRelPrd.ascx" tagPrefix="uc1" tagName="WrkRelPrd"  %>
<%@ Register src="~/UserControls/PaySchedule.ascx" tagPrefix="uc1" tagName="PaySchedule"  %>
<%@ Register src="~/UserControls/Memos.ascx" tagPrefix="uc1" tagName="Memos"  %>
<%@ Register src="~/UserControls/InmateSentence.ascx" tagPrefix="uc1" tagName="Sentence"  %>
<%@ Register src="~/UserControls/InmateCharges.ascx" tagPrefix="uc1" tagName="Charges"  %>
<%@ Register src="~/UserControls/InmateTransactions.ascx" tagPrefix="uc1" tagName="Transactions"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

<asp:Panel ID="Panel1hdnValues" runat="server">
   <asp:Label ID="hdnServerID" runat="server"></asp:Label>
    <asp:Label ID="hdnInmateID" runat="server"></asp:Label>
     <asp:Label ID="hdnInmateName" runat="server"></asp:Label>
</asp:Panel>

<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText"><asp:Label ID="lblHdrInfo" runat="server" Text="Inmate Information"></asp:Label></h1>
</div>

<div id="box">



<table>
        <tr>
            <td style="width:10px;"></td>
            <td style="width:950px;">


    <asp:Panel ID="Panel1Search" runat="server">
        <table>
            <tr>
                <td>Search <asp:Label ID="Label1" runat="server"></asp:Label></td>
                <td>
                    <asp:TextBox ID="txtBookNbr" runat="server"></asp:TextBox><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="SubmitButtonBlue" />
                    <asp:Button ID="btnAdd" runat="server" Text="Add Inmate" CssClass="SubmitButtonBlue" />
                </td>
            </tr>
        </table>
    </asp:Panel>

    <asp:Panel ID="Panel2DisplayGrid" runat="server">
                  <asp:gridview ID="GridView1" runat="server" DataKeyNames="InmateId" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WorkPH" HeaderText="WorkPh" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CellPH" HeaderText="Cell" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Street1" HeaderText="Street" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="130px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="False" SortExpression="Value_LongText" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">First</td>
                                    <td style="width:80px" class="thead">Last</td>
                                    <td style="width:70px" class="thead">Book_No</td>
                                    <td style="width:80px" class="thead">WorkPh</td>
                                    <td style="width:80px" class="thead">CellPh</td>
                                    <td style="width:130px" class="thead">Street</td>
                                    <td style="width:100px" class="thead">City</td>
                                    <td style="width:60px" class="thead">State</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="6">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
    </asp:Panel>

    <asp:Panel ID="Panel3EditRecord" runat="server">
        <asp:LinkButton ID="lnkReturnsearch" runat="server">Return Search</asp:LinkButton>
        <br /><br />
<ajaxToolkit:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Width="940px">
        
     <ajaxToolkit:TabPanel ID="TabPanel0" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Address Info
         </HeaderTemplate>
            
            <ContentTemplate>
               <uc1:InmateName ID="InmateName1" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>

        <ajaxToolkit:TabPanel ID="TabPanel1" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Work Release Schedule
         </HeaderTemplate>
            
            <ContentTemplate>
               <uc1:WrkRelPrd ID="WrkRelPrd1" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>

        <ajaxToolkit:TabPanel ID="TabPanel2" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Schedule Charges
         </HeaderTemplate>
            
            <ContentTemplate>
               <uc1:PaySchedule ID="PaySchedule1" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>

      <ajaxToolkit:TabPanel ID="TabPanel4" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Inmate Offenses
         </HeaderTemplate>
            
            <ContentTemplate>
               <uc1:Charges ID="Charges2" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>

       <ajaxToolkit:TabPanel ID="TabPanel5" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Sentencing
         </HeaderTemplate>
            
            <ContentTemplate>
               <uc1:sentence ID="Sentence3" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>
    
       <ajaxToolkit:TabPanel ID="TabPanel3" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Memos
         </HeaderTemplate>
            
            <ContentTemplate>
              <uc1:Memos ID="Memos2" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>

       <ajaxToolkit:TabPanel ID="TabPanel6" runat="server" HeaderText="Tab1">
         <HeaderTemplate>Transactions
         </HeaderTemplate>
            
            <ContentTemplate>
              <uc1:Transactions ID="Transactions1" runat="server" />
             </ContentTemplate>
    
       </ajaxToolkit:TabPanel>

</ajaxToolkit:TabContainer>


    </asp:Panel>



<br /> <br />
<%--<asp:Panel ID="Panel1SearchIleads" runat="server">
     <asp:Panel ID="Panel1IleadSearch" runat="server">
        <table>
            <tr>
                <td>Search <asp:Label ID="Label2" runat="server"></asp:Label></td>
                <td>
                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><asp:Button ID="Button1" runat="server" Text="Search" CssClass="SubmitButtonBlue" />
                    <asp:Button ID="Button2" runat="server" Text="Add Inmate" CssClass="SubmitButtonBlue" />
                </td>
            </tr>
        </table>
    </asp:Panel>

    <asp:Panel ID="Panel1IleadsResult" runat="server">
                  <asp:gridview ID="GridView2" runat="server" DataKeyNames="InmateId" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                       
                        <Columns>
                                <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" >
                                    <ItemStyle Width="50px" />
                                </asp:CommandField>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="BookNo" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="70px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="WorkPH" HeaderText="WorkPh" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="CellPH" HeaderText="Cell" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Street1" HeaderText="Street" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="130px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="City" HeaderText="City" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="State" HeaderText="State" ReadOnly="False" SortExpression="Value_LongText" >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                        </Columns>                            
                        
                        
                        <EmptyDataTemplate>
                            <table>
                                <tr>
                                    <td style="width:80px" class="thead">First</td>
                                    <td style="width:80px" class="thead">Last</td>
                                    <td style="width:70px" class="thead">Book_No</td>
                                    <td style="width:80px" class="thead">WorkPh</td>
                                    <td style="width:80px" class="thead">CellPh</td>
                                    <td style="width:130px" class="thead">Street</td>
                                    <td style="width:100px" class="thead">City</td>
                                    <td style="width:60px" class="thead">State</td>
                               </tr>
                               
                               <tr>
                                    <td colspan="6">No records found.</td>
                               </tr>
                            </table>
                        
                        </EmptyDataTemplate>
                        
                       
                        
                </asp:gridview>
    </asp:Panel>

                </asp:Panel>             
                <br /> <br />--%>
    </td>
  </tr>
</table>

</div>

    </td>
  </tr>
</table>


</asp:Content>

