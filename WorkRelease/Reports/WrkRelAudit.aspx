<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="WrkRelAudit.aspx.vb" Inherits="Reports_WrkRelAudit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <table class="TableDefault">
        <tr>
            <td style="height:20px;vertical-align:top;width:150px">Inmate:</td>
            <td style="height:20px;vertical-align:top;width:350px">
                <asp:Label ID="txtInmate" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="height:20px;vertical-align:top;width:150px">Arrest Number:</td>
            <td style="height:20px;vertical-align:top;width:350px">
                <asp:Label ID="Label1" runat="server"></asp:Label></td>
        </tr>
         <tr>
            <td style="height:20px;vertical-align:top;width:150px">Audit:</td>
            <td style="height:20px;vertical-align:top;width:350px">
                <asp:Label ID="Label2" runat="server" Text="Work Release Audit Changes"></asp:Label></td>
        </tr>
    </table>
    <br />
    <br />
                  <asp:GridView ID="GridView1" runat="server" DataKeyNames="Auditid" AutoGenerateColumns="False">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                   <%-- <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="FieldName" HeaderText="Field" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="oldValue" HeaderText="OldValue" ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="120px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="NewValue" HeaderText="NewValue" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="120px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="EffDate" HeaderText="EffDate" ReadOnly="True" SortExpression="Description" >
                                        <ItemStyle Height="20px" Width="200px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="UpDtBy" HeaderText="UpDtBy" ReadOnly="True" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="150px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>

                    
                                  
                        </Columns>

                        <EmptyDataTemplate>
                                No audit changes were found.
                        
                            </EmptyDataTemplate>
                    </asp:GridView>

</asp:Content>

