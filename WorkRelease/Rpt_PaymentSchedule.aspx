<%@ Page Language="VB"  MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Rpt_PaymentSchedule.aspx.vb" Inherits="Rpt_PaymentSchedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">

    <div style="text-align:center">
        <strong>
        <asp:Label ID="Label1" runat="server"></asp:Label>
            </strong>
    </div>
 
    
    
    <asp:Panel ID="Panel1" runat="server">
        <table>
            <tr>
                <td>Select Process End Date:</td>
                <td>
                    <asp:DropDownList ID="DropDownList1" runat="server" DataTextField="ProcessDt" DataValueField="ProcessDt">

                    </asp:DropDownList>
                </td>
                <td>
                    <asp:CheckBox ID="CheckBox2" runat="server" /> <%--Display Bi-weekly Only--%>
                </td>
            </tr>

          <%--  <tr>
                <td>Bi-Weekly Process Group:</td>
                <td>
                    <asp:DropDownList ID="DropDownList2" runat="server" DataTextField="Description" DataValueField="XlatDBID">

                    </asp:DropDownList>
                </td>
            </tr>--%>

            <tr>
                <td></td>
                <td>
                    <asp:Button ID="Button1" runat="server" Text="Run Report" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    
    
    
      
      <asp:Panel ID="Panel2" runat="server">
    
                       <table>
                        <tr>
                            <td style="width:200px"></td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
     
 
                        
     <tr>
         <td colspan="4">
             <asp:Label ID="lblRowCnt" runat="server"></asp:Label></td>
     </tr>                   
                                               
    <tr>
        <td></td>
        <td colspan="3">
            <table>
                <tr>
                    <td style="width:210px"><strong>Name</strong></td>
                    <td style="width:70px"><strong>Arrest No.</strong></td>
                    <td style="width:80px;text-align:right"><strong>Estimated Check</strong></td>
                    <td style="width:80px"><strong>Frequency</strong></td>
                    <td style="width:80px"><strong>Group</strong></td>
                </tr>
            </table>
        </td>
    </tr>    
                           
                           
<asp:Panel ID="Panel3" runat="server">                                                       
    <tr>
        <td valign="top"><strong>Monday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView1" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView6" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>

<tr>
    <td colspan="4"><br /><br /></td>
</tr>
    <tr>
        <td valign="top"><strong>Tuesday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView2" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView7" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>
<tr>
    <td colspan="4"><br /><br /></td>
</tr>
      <tr>
        <td valign="top"><strong>Wednesday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView3" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView8" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>
<tr>
    <td colspan="4"><br /><br /></td>
</tr>
     <tr>
        <td valign="top"><strong>Thursday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView4" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                           
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView9" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                     <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                            <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>
<tr>
    <td colspan="4"><br /><br /></td>
</tr>
    <tr>
        <td valign="top"><strong>Friday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView5" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                             
                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>  
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView10" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  

                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                                   
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>
<tr>
    <td colspan="4"><br /><br /></td>
</tr>
    <tr>
        <td valign="top"><strong>Saturday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView12" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                             
                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>  
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView13" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  

                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                                   
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>

    <tr>
    <td colspan="4"><br /><br /></td>
</tr>
    <tr>
        <td valign="top"><strong>Sunday</strong></td>
        <td colspan="3">
                        
                    <asp:GridView ID="GridView14" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                             
                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>  
                        </Columns>

                    </asp:GridView>
                    <asp:GridView ID="GridView15" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  

                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                                   
                        </Columns>

                    </asp:GridView>

        </td>
    </tr>


</asp:Panel>   

<asp:Panel ID="Panel4" runat="server">
<tr>
    <td></td>
    <td>
                            <asp:GridView ID="GridView11" runat="server" DataKeyNames="Book_no" AutoGenerateColumns="False" ShowHeader="false">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                            <HeaderStyle CssClass="thead" />
                            <RowStyle CssClass="RowStyle" />
                        <Columns>
                                    <%--<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />--%>
                
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Name" HeaderText="Name" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="210px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Book_no" HeaderText="Arrest No." ReadOnly="True" ItemStyle-HorizontalAlign="left" SortExpression="OrderByNbr" >
                                        <ItemStyle Width="70px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkamt" HeaderText="Check Amount" ReadOnly="True" ItemStyle-HorizontalAlign="right" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>                         
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="Frequency" HeaderText="Frequency" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="80px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField> 
                                    <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="wrtypeDescr" HeaderText="Group" ReadOnly="True" SortExpression="Value_Integer" >
                                        <ItemStyle Width="100px" />
                                        <HeaderStyle CssClass="thead" />
                                    </asp:BoundField>  

                             <asp:TemplateField ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                                   
                        </Columns>

                    </asp:GridView>

    </td>
</tr>


</asp:Panel>

    </table>
</asp:Panel>  

</asp:Content>