
Partial Class UserControls_CKVendorDetail
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property myProcessID() As String
        Get
            Return hdnProcessID.Text
        End Get
        Set(ByVal value As String)
            hdnProcessID.Text = value
        End Set
    End Property



    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", myProcessID)

        Dim sql As String = "select * from vwCkFinal_InmateDetail where Processid = @ProcessID and Trans_Code not in ('C') Order By Acct_ID"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim VendorTotal As Decimal = 0
        Dim RowCnt As Integer = Dt.Rows.Count
        Dim TotalChecks As Decimal = 0

        Response.Write("<Table>")
        Response.Write("<tr>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("<td width=100 align=left>&nbsp;</td>")
        Response.Write("</tr>")

        Response.Write("<tr>")
        Response.Write("<td>Acct Nbr</td>")
        Response.Write("<td>Acct Name</td>")
        Response.Write("<td>Book No</td>")
        Response.Write("<td>Inmate First</td>")
        Response.Write("<td>Inmate Last</td>")
        Response.Write("<td>Trans Code</td>")
        Response.Write("<td align=right>Ck Amount</td>")
        Response.Write("</tr>")

        Dim acctIdCur As String = "0"
        Dim acctIDLst As String = "99"
        Dim rowfirst As Integer = 0
        Dim myCount As Integer = 0
        Dim altRow As Integer = 0

        For Each x As DataRow In Dt.Rows
            acctIdCur = x("Acct_ID")
            If altRow = 0 Then
                altRow = 1
            Else
                altRow = 0
            End If

            If acctIDLst <> acctIdCur Then
                If rowfirst = 0 Then
                    rowfirst = 1
                Else
                    Response.Write("<tr><td colspan=5></td><td>Vendor Total:</td><td align=right>$" & VendorTotal & "</td></tr>")
                    Response.Write("<tr><td colspan=7><br></td></tr>")
                    VendorTotal = 0
                End If
                If altRow = 0 Then
                    Response.Write("<tr class=RowStyle>")
                Else
                    Response.Write("<tr class=AltRowStyle>")
                End If


                Response.Write("<td>" & x("AcctNbr") & "</td><td>" & x("AcctName") & "</td><td colspan=5></td>")
                Response.Write("</tr>")

                If Trim(x("TranCodeType")) = "A" Then
                    VendorTotal += x("PayAmt") * -1
                    TotalChecks += x("PayAmt") * -1
                    Response.Write("<tr><td colspan=2></td><td>" & x("TranCodeType") & x("Book_No") & "-</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ (" & x("PayAmt") & ")</td></tr>")

                Else
                    VendorTotal += x("PayAmt")
                    TotalChecks += x("PayAmt")
                    Response.Write("<tr><td colspan=2></td><td>" & x("TranCodeType") & x("Book_No") & "-</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & x("PayAmt") & "</td></tr>")

                End If
               
            Else
                If Trim(x("TranCodeType")) = "A" Then
                    VendorTotal += (x("PayAmt") * -1)
                    TotalChecks += (x("PayAmt") * -1)
                    Response.Write("<tr><td colspan=2></td><td>" & x("TranCodeType") & x("Book_No") & "-</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ (" & x("PayAmt") & ")</td></tr>")

                Else
                    VendorTotal += x("PayAmt")
                    TotalChecks += x("PayAmt")
                    Response.Write("<tr><td colspan=2></td><td>" & x("TranCodeType") & x("Book_No") & "-</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & x("PayAmt") & "</td></tr>")

                End If

            End If
            myCount += 1

            If myCount = RowCnt Then
                Response.Write("<tr><td colspan=5></td><td>Vendor Total:</td><td align=right>$" & VendorTotal & "</td></tr>")
            End If
            acctIDLst = acctIdCur
        Next
        Response.Write("<tr><td colspan=5></td><td>Total Checks:</td><td align=right>$" & TotalChecks & "</td></tr>")

        Response.Write("</Table>")

    End Sub
End Class
