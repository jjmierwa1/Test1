<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_NotProcessed.aspx.vb" Inherits="Rpt_NotProcessed" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">


    <asp:DropDownList ID="ddFreqency" runat="server" AutoPostBack="true" DataTextField="Description" DataValueField="XlatDBID" AppendDataBoundItems="true">
        <asp:ListItem Value="" Text="**Select**"></asp:ListItem>
    </asp:DropDownList>
    <br />
    <asp:RadioButtonList ID="RadioButtonList1" runat="server">
        <asp:ListItem Value="Y" Text="Inmates Processed"></asp:ListItem>
        <asp:ListItem Value="N" Text="Inmates Not Processed" Selected="True"></asp:ListItem>
    </asp:RadioButtonList>
    <br />

    <asp:Panel ID="Panel1" runat="server">
    <br /> <br />

         <div style="text-align:center">
            <asp:Label ID="Label3" runat="server"></asp:Label>
        </div>

<asp:GridView ID="GridView2" runat="server" DataKeyNames="Processid" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Processid" HeaderText="Processid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="50px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="frequencyidDescr" HeaderText="Frequency" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="50px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="startdate" HeaderText="Start Date" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EndDate" HeaderText="End Date" ReadOnly="True" SortExpression="Description" >
                    <ItemStyle Height="20px" Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdtopen" HeaderText="Date Opened" ReadOnly="True" SortExpression="OrderByNbr" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>

                    
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="effdtclosed" HeaderText="Date Closed" ReadOnly="True" SortExpression="OrderByNbr" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="batchstatus" HeaderText="Status" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="60px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="updtby" HeaderText="Opened By" ReadOnly="True" ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="70px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>
                                   
    </Columns>

</asp:GridView>
    <br /><br />
    </asp:Panel>


    <asp:Panel ID="Panel2" runat="server">
        <div style="text-align:center">
            <asp:Label ID="Label1" runat="server"></asp:Label>
        </div>
    </asp:Panel>


    <asp:Panel ID="Panel3" runat="server">
        <div style="text-align:left">
            <asp:Label ID="Label2" runat="server"></asp:Label>
        </div>

            <br /> <br />
<asp:GridView ID="GridView1" runat="server" DataKeyNames="Inmateid" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <%--<asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FirstName" HeaderText="First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="150px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="LastName" HeaderText="Last" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="180px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                 
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="WRStart" HeaderText="WR Began" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="180px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
        
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="WREnd" HeaderText="WR End" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="180px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
                          
    </Columns>

</asp:GridView>
    <br /><br />

    </asp:Panel>

    </asp:Content>