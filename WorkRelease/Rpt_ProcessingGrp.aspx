<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_ProcessingGrp.aspx.vb" Inherits="Rpt_ProcessingGrp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <asp:Panel ID="Panel1" runat="server">
<table>
    <tr>
        <td>Start Date</td>
        <td> <asp:TextBox Width="75px" ID="txtStartDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtStartDate" CssClass="cal_Theme1" PopupButtonID="Img1" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img1" /></td>
    </tr>
    <tr>
        <td>End Date</td>
        <td> <asp:TextBox Width="75px" ID="txtEndDate" runat="server"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtEndDate" CssClass="cal_Theme1" PopupButtonID="Img2" Enabled="True" />
                 <img alt="Click" src="images/Calendar_scheduleHS.png" id="Img2" /></td>
    </tr>

    <tr>
        <td>Processing Group</td>
        <td>
               <asp:DropDownList ID="ddFreqency" runat="server" DataTextField="Description" DataValueField="XlatDBID" >
                        <asp:ListItem Value="" Text="**Select**"></asp:ListItem>
                    </asp:DropDownList>

        </td>
    </tr>
    <tr>
        <td></td><td>
            <asp:Button ID="Button1" runat="server" Text="Run Report" /></td>
    </tr>

</table>
    </asp:Panel>
    
    
       <asp:Panel ID="Panel2" runat="server">  </asp:Panel>
<br />
    <asp:Label ID="Label1" runat="server"></asp:Label>
<asp:GridView ID="GridView1" runat="server" DataKeyNames="Inmateid" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <%--<asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="120px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="120px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="120px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                 
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="WRStart" HeaderText="WR Began" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="120px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
        
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="WREnd" HeaderText="WR End" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="120px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left" DataField="FrequencyDescr" HeaderText="Pay Group" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 

        
                          
    </Columns>

</asp:GridView>


   
</asp:Content>

