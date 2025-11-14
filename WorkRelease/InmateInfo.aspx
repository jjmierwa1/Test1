<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="InmateInfo.aspx.vb" Inherits="Reports_InmateInfo" %>
<%@ Register src="~/UserControls/InmateName.ascx" tagPrefix="uc1" tagName="InmateName"  %>
<%@ Register src="~/UserControls/WrkRelPrd.ascx" tagPrefix="uc1" tagName="WrkRelPrd"  %>
<%@ Register src="~/UserControls/PaySchedule.ascx" tagPrefix="uc1" tagName="PaySchedule"  %>
<%@ Register src="~/UserControls/Memos.ascx" tagPrefix="uc1" tagName="Memos"  %>
<%@ Register src="~/UserControls/InmateSentence.ascx" tagPrefix="uc1" tagName="Sentence"  %>
<%@ Register src="~/UserControls/InmateCharges.ascx" tagPrefix="uc1" tagName="Charges"  %>
<%@ Register src="~/UserControls/InmateTransactions.ascx" tagPrefix="uc1" tagName="Transactions"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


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

</asp:Content>

