<%@ Page Title="" Language="VB" MasterPageFile="~/MasterLoginPage.master" AutoEventWireup="false" CodeFile="Rpt_PaySchedule.aspx.vb" Inherits="Reports_Rpt_PaySchedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

              <asp:gridview ID="GridView1" runat="server" DataKeyNames="SchdID" AutoGenerateColumns="False">
                       <AlternatingRowStyle CssClass="AltRowStyle" />
                       <HeaderStyle CssClass="thead" />
                       <RowStyle CssClass="RowStyle" />
                       
                      
                        <Columns>
                               <%-- <asp:CommandField  ItemStyle-VerticalAlign="Top" ShowSelectButton="True" ShowEditButton="False" HeaderText="Account" >
                                    <ItemStyle Width="70px" />
                                </asp:CommandField>--%>
                                
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Acct_ID" HeaderText="Account" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                               
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="AcctName" HeaderText="Description" ReadOnly="True" SortExpression="Value_Integer" >
                                    <ItemStyle Width="200px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>                         
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Trans_Descr" HeaderText="Transaction" ReadOnly="True" SortExpression="Description" >
                                    <ItemStyle Height="20px" Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="StartDate" HeaderText="Start Date" ReadOnly="True" SortExpression="OrderByNbr" >
                                    <ItemStyle Width="90px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="StopDate" HeaderText="Stop Date" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="90px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right" DataField="PrdAmount" HeaderText="Ck Amt" ReadOnly="True" SortExpression="Value_Number" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Right" DataField="TotalAmount" HeaderText="Total  Due" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Right" DataField="AmountPaid" HeaderText="Amt Paid" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Left" DataField="Case_No" HeaderText="CaseNbr" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-VerticalAlign="Top"  ItemStyle-HorizontalAlign="Left" DataField="Comments" HeaderText="Memos" ReadOnly="True" SortExpression="Value_Text" >
                                    <ItemStyle Width="150px" />
                                    <HeaderStyle CssClass="thead" />
                                </asp:BoundField>

                           <%--  <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%# Eval("SchdID", "~/Inmate.aspx?rowid={0}&Payschedule=yes")%>'

                                        Text="Copy"></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                
                        </Columns>                            
                       <%-- 'Inmate.aspx?ScheduleID=yes&rowid= Request.QueryString("schdid")--%>
                        
                       
                        
                </asp:gridview>
</asp:Content>

