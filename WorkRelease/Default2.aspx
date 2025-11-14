<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Default2.aspx.vb" Inherits="Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


<table>
    <tr>
        <td style="width:50px"></td>
        <td style="width:970px">

<div id="subheader">
    <h1 class="subheaderText">
        <asp:Label ID="lblHeader" runat="server" Text="System Inventory Main Menu"></asp:Label></h1>
</div>

<div id="box">
    <asp:Panel ID="Panel1" runat="server">
<asp:Repeater id="myRepeaterAltSep" runat="server">
  <HeaderTemplate>
    <table class="mainMenu">
                <tr>
                    <td style="width:30px"></td>
                    <td style="width:250px"></td>
                    <td style="width:755px"></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                
  </HeaderTemplate>
  
   
  
  <ItemTemplate>
     
    <tr>
       <td></td>
         <td style="height:40px;vertical-align:top;">
            <img alt="Bullet" src="Images/blwwhi.gif" />&nbsp;&nbsp;<a href="<%#DataBinder.Eval(Container.DataItem, "URL")%>"><%#DataBinder.Eval(Container.DataItem, "Description")%></a></td>
        <td style="height:40px;vertical-align:top;"><%#DataBinder.Eval(Container.DataItem, "Documentation")%></td>
        
      </tr>  
       
       
  </ItemTemplate>

  
  <FooterTemplate>
    </table>
  </FooterTemplate>
</asp:Repeater>
    </asp:Panel>


    <asp:Panel ID="Panel2" runat="server">
        <br /><br /><br />
        <div style="text-align:center">        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            </div>

    </asp:Panel>


 <br /><br />
    </div>
            </td>
        </tr>
    <tr>
        <td><br /></td>
    </tr>
    </table>

    <br /><br />
</asp:Content>


