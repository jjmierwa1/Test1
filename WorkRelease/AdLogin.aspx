<%@ Page Language="VB" MasterPageFile="MasterLoginPage.master" AutoEventWireup="false" CodeFile="Adlogin.aspx.vb" Inherits="Adlogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div style="text-align:center; width:100%">
	<table width="100%" border="0">
	    <tr><td colspan="2">&nbsp;<br /></td></tr>
	    <tr><td colspan="2">&nbsp;<br />
            <strong><span style="font-family: Verdana"><%--Frederick County Government--%></span></strong></td></tr>
	    <tr>
			<td align="center" valign="top">
				
				<table height="140" cellspacing="0" cellpadding="2" width="320" background="Images/LoginBox.png">
					<tr>
						<td colSpan="2" height="5"></td>
					</tr>
					<tr>
						<td style="height: 28px"><b>&nbsp;&nbsp;&nbsp;<span style="font-size: 10pt">Network ID:</span></b></td>
						<td style="height: 28px">										
						    <asp:TextBox ID="txtUserName" runat="server" TabIndex="1" Width="150px"></asp:TextBox></td>
					</tr>
					<tr>
						<td><b>&nbsp;&nbsp;&nbsp;<span style="font-size: 10pt">Password:</span></b></td>
						<td>
                            <asp:TextBox ID="txtPassword" runat="server" TabIndex="2" TextMode="Password" Width="150px"></asp:TextBox>
					
						</td>
					</tr>
					
					<tr>
						<td align="center" colspan="2">
                            <asp:Button ID="cmdLogin" runat="server" Font-Names="Verdana"
                                TabIndex="4" Text="Log In" Width="101px" /><br>
                            &nbsp;<br />
						</td>
                        
    				</tr>
				</table>
				
				
			</td>
		</tr>
		<tr><td colspan="2" style="text-align:center">
            <asp:Label ID="lblMessage" runat="server" Width="356px" Font-Bold="True" ForeColor="Red"></asp:Label>
            </td></tr>
        <tr><td colspan="2"><asp:TextBox ID="txtUserDomain" runat="server" Width="110px" Visible="False">NT1</asp:TextBox></td></tr>
    
    
    </table>
</div>


</asp:Content>