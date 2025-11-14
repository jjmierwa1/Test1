<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="HTTPErrorPage.aspx.vb" Inherits="HTTPErrorPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <h3>
      System Error Encountered.</h3>
    <br />
    <asp:Label ID="Label1" runat="server"></asp:Label><br /><br />
    <a href="mailto:dcree@frederickcountymd.gov">Send Screen Shot</a>

    <asp:LinkButton ID="LinkButton1" runat="server">Return to Menu</asp:LinkButton>


</asp:Content>

