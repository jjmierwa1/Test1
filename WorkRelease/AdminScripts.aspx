<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="AdminScripts.aspx.vb" Inherits="AdminScripts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainPlaceHolder" Runat="Server">
    
    <h3>Reset Processing Tables.</h3>
    <table>
        <tr>
            <td colspan="2">This process will delete all the transactions in the batch and reset the checks in a processing status.<br /> Closing the batch will only close the batch. No transactions are effected. </td>
        </tr>
        <tr>
            <td>ProcessID</td>
            <td> <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
            <asp:Button ID="Button2" runat="server" Text="Find" /> <asp:Button ID="Button3" runat="server" Text="Delete Batch" /><asp:Button ID="Button1" runat="server" Text="Close Batch" /></td>
        </tr>
        <tr>
            <td colspan="2"> <asp:Label ID="Label1" runat="server"></asp:Label></td>
        </tr>


         <tr>
            <td colspan="2">
                <hr style="width:100%" />
            </td>
        </tr>
        <tr>
            <td colspan="2">This finds a listing of checkes processed.  Input a book or Arrest number.</td>
        </tr>
         <tr>
            <td>Book Number</td>
            <td> <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
            <asp:Button ID="Button4" runat="server" Text="Find Checks" /></td>
        </tr>

        
        <tr>
            <td colspan="2">
                <hr style="width:100%" />
            </td>
        </tr>
        <tr>
            <td colspan="2">Reset the batch to open step 3.  Will reset Step 4 completely. If checkes are printed they will need to be printed again if using this step.  </td>
        </tr>
        <tr>
            <td>ProcessID</td>
            <td> <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
            <asp:Button ID="Button5" runat="server" Text="Current Batches" /> <asp:Button ID="Button6" runat="server" Text="Reset Most Current Batch" /><asp:Label ID="Label3" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="Label2" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <br /><br />
     <asp:GridView ID="GridView2" runat="server"></asp:GridView>
    
   <asp:GridView ID="GridView3" runat="server" DataKeyNames="RecptID"  AutoGenerateColumns="False">
      <Columns>
         <asp:CommandField ShowSelectButton="True" SelectText="View" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
       <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="recptid" HeaderText="recptid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="inmateid" HeaderText="inmateid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="InmateReceiptid" HeaderText="InmateReceiptid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="checkdate" HeaderText="checkdate" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ckamt" HeaderText="ckamt" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
    </Columns>
   </asp:GridView>


     <asp:GridView ID="GridView4" runat="server"  DataKeyNames="RecWfDBID"  AutoGenerateColumns="False">
       <Columns>
         <asp:CommandField ShowSelectButton="True" SelectText="Delete" HeaderStyle-CssClass="thead" ItemStyle-Width="60" />
       <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="RecWfDBID" HeaderText="RecWfDBID" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="inmateid" HeaderText="inmateid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="recptid" HeaderText="recptid" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
        <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessStatus" HeaderText="ProcessStatus" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
                <asp:BoundField ItemStyle-VerticalAlign="Top" DataField="ProcessID" HeaderText="ProcessID" ReadOnly="True"  ItemStyle-HorizontalAlign="Left" SortExpression="OrderByNbr" >
            <ItemStyle Width="50px" />
            <HeaderStyle CssClass="thead" />
        </asp:BoundField> 
    </Columns>
     </asp:GridView>
    
    
    <%-- <asp:Label ID="Label3" runat="server"></asp:Label>
    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    <asp:Button ID="Button1" runat="server" Text="Button" />--%>
    
    <asp:GridView ID="GridView1" runat="server"></asp:GridView>
</asp:Content>

