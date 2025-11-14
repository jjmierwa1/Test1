<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="ProcessingChecks.aspx.vb" Inherits="Reports_Processing_Checks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



        <div align="center"><h3><asp:Label ID="Label1" runat="server" Text="Checks to be processed"></asp:Label></h3></div>

<asp:Label ID="Label2" runat="server"></asp:Label><br />
<asp:GridView ID="GridView1" runat="server" DataKeyNames="Inmateid" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="AltRowStyle" />
        <HeaderStyle CssClass="thead" />
        <RowStyle CssClass="RowStyle" />
    <Columns>
                <%--<asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_No" HeaderText="Arrest No." ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateFirst" HeaderText="First" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                    <ItemStyle Width="110px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateLast" HeaderText="Last" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="110px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                         
                 
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="DisplayCheckDate" HeaderText="Check Date" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
        
         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="DisplayEffectiveDate" HeaderText="Receipt Date" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="100px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 

         <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="CkAmt" HeaderText="CkAmt" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="80px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField> 
         
        <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" DataField="ProcessStatus" HeaderText="Status" ReadOnly="True" SortExpression="Value_Integer" >
                    <ItemStyle Width="50px" />
                    <HeaderStyle CssClass="thead" />
                </asp:BoundField>                           
    </Columns>

</asp:GridView>

</asp:Content>

