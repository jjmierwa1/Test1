<%@ Page Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="VendorChecks.aspx.vb" Inherits="Reports_VendorChecks" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rpvweb" %>

<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <asp:Panel ID="Panel2" runat="server">
        <asp:Label ID="hdnBatchID" runat="server"></asp:Label>
    </asp:Panel>
    <div>
      <%-- <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
      --%> 
        <asp:Panel ID="Panel1" runat="server">
         <rpvweb:ReportViewer ID="ReportViewer1" runat="server"></rpvweb:ReportViewer>
        </asp:Panel>
        <br /> <br />
        <asp:LinkButton ID="LinkButton1" runat="server">Return</asp:LinkButton>
        <br />
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label><br />
       Click the button to create the PDF file of the current check run:  <asp:Button ID="Button1" runat="server" Text="Print Checks" />
    </div>


</asp:Content>
