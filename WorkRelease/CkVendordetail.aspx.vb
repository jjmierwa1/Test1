
Partial Class CkVendordetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim myProcessID As String = "0"
        Try
            myProcessID = JNTS.URL("processid")
        Catch ex As Exception

        End Try

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", myProcessID)

        Dim sql As String = "select * from vwCkFinal_InmateDetail where Processid = @ProcessID and Trans_Code not in ('C') Order By Acct_ID"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim VendorTotal As Decimal = 0
        Dim RowCnt As Integer = Dt.Rows.Count
        Dim TotalChecks As Decimal = 0

        ' <link rel="stylesheet" type="text/css" href="css/stylesheet.css" />
        'Response.Write("<html><head id=""head1""><link rel=""stylesheet"" type=""text/css"" href=""css/stylesheet.css"" /></head>")
        Dim formout As String = ""
        ' formout += "<body><form id=""form1"" runat=""server"">"
        Response.Write("<body><form id=""form1"" runat=""server"">")
        Response.Write("<div id=""container""><div align=""center"">")

        Response.Write("<div align=""left"">")
        Response.Write("<strong>Vendor Detail Report</strong><br>")
        Response.Write("Process Batch ID:" & myProcessID & "<br>")
        Response.Write("Report Date:" & Date.Now & "<br>")
        Response.Write("</div>")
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

        Response.Write("<tr class=HeaderStyle_Print>")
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
                    If altRow = 1 Then
                        Response.Write("<tr class=RowStyle_Print>")
                    Else
                        Response.Write("<tr class=AltRowStyle_Print>")
                    End If
                    Response.Write("<td colspan=5></td><td><strong>Vendor Total:</strong></td><td align=right><strong>$ " & JNTS.FormatDecimal(VendorTotal, 2, "Y") & "</strong></td></tr>")
                    Response.Write("<tr><td colspan=7><br></td></tr>")
                    VendorTotal = 0
                End If
                If altRow = 0 Then
                    Response.Write("<tr class=RowStyle>")
                Else
                    Response.Write("<tr class=AltRowStyle>")
                End If


                Response.Write("<td>" & x("AcctNbr") & "</td><td colspan=6>" & x("AcctName") & "</td>")
                Response.Write("</tr>")

                If altRow = 0 Then
                    Response.Write("<tr class=RowStyle>")
                Else
                    Response.Write("<tr class=AltRowStyle>")
                End If

                If Trim(x("TranCodeType")) = "A" Then
                    VendorTotal += x("PayAmt") * -1
                    TotalChecks += x("PayAmt") * -1

                    If x("PayAmt") * -1 > 0 Then
                        Dim Displayamt As Decimal = x("PayAmt") * -1
                        Response.Write("<td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & Displayamt & "</td></tr>")

                    Else
                        Response.Write("<td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ (" & x("PayAmt") & ")</td></tr>")

                    End If
                    
                Else
                    VendorTotal += x("PayAmt")
                    TotalChecks += x("PayAmt")
                    Response.Write("<td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & x("PayAmt") & "</td></tr>")

                End If

            Else
                If rowfirst = 0 Then
                    rowfirst = 1
                Else
                End If

                If altRow = 1 Then
                    Response.Write("<tr class=RowStyle>")
                Else
                    Response.Write("<tr class=AltRowStyle>")
                End If
                If Trim(x("TranCodeType")) = "A" Then
                    VendorTotal += x("PayAmt") * -1
                    TotalChecks += x("PayAmt") * -1

                    If x("PayAmt") * -1 > 0 Then
                        Dim Displayamt As Decimal = x("PayAmt") * -1
                        Response.Write("<td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & Displayamt & "</td></tr>")

                    Else
                        Response.Write("<td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ (" & x("PayAmt") & ")</td></tr>")

                    End If
                Else
                    VendorTotal += x("PayAmt")
                    TotalChecks += x("PayAmt")
                    Response.Write("<td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & x("PayAmt") & "</td></tr>")

                End If
            End If
            myCount += 1

            If myCount = RowCnt Then
                If altRow = 1 Then
                    Response.Write("<tr class=RowStyle>")
                Else
                    Response.Write("<tr class=AltRowStyle>")
                End If
                Response.Write("<td colspan=5></td><td><strong>Vendor Total:</strong></td><td align=right><strong>$" & JNTS.FormatDecimal(VendorTotal, 2, "Y") & "</strong></td></tr>")
            End If
            acctIDLst = acctIdCur
        Next
        Response.Write("<tr><td colspan=5></td><td>Total Checks:</td><td align=right>$ " & JNTS.FormatDecimal(TotalChecks, 2, "Y") & "</td></tr>")

        Response.Write("</Table>")

        Response.Write("</div></div></form></body></html>")

    End Sub
End Class
