
Partial Class UserControls_InmateStatement
    Inherits System.Web.UI.UserControl

    Public Event IWasSaved()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property InmateID() As String
        Get
            Return hdnInmateID.Text
        End Get
        Set(ByVal value As String)
            hdnInmateID.Text = value
        End Set
    End Property

    Public Property ProcessID() As String
        Get
            Return hdnBatchId.Text
        End Get
        Set(ByVal value As String)
            hdnBatchId.Text = value
        End Set
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Panel1.Visible = False


        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", JNTS.FormatPadDigits(InmateID, 5))
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "Select distinct InmateID "
        sql += " from vwCkFinal_InmateDetail"
        sql += " where 1 = 1"
        sql += " and ProcessID = @ProcessID"
        If InmateID <> "00000" Then
            sql += " and Book_No = @InmateID"
        End If

        Dim Dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim AccrualDate As String = JNTS.QuerySelectValue("select AccrueThruDt from wrk_RunCtnl where ProcessID = @ProcessID", "db.dsn", nvc)


        Response.Write("<!DOCTYPE html PUBLIC ""-//W3C//DTD XHTML 1.0 Transitional//EN"" ""http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"">")
        Response.Write("<html xmlns=""http://www.w3.org/1999/xhtml"" >")
        Response.Write("<head id=Head1>")
        Response.Write("<link rel=""stylesheet"" type=""text/css"" href=""css/StyleSheet.css"" />")
        Response.Write("<title>Frederick County Work Release System</title>")

        Response.Write("</head>")

        Response.Write("<body><form id=""form1"" runat=""server"">")
        Response.Write("<a href=""rpt_criteria.aspx"">Return To Criteria</a></br>")
        Response.Write("<div id=""container""><div id=""content""><div align=""center"">")

        For Each r As DataRow In Dt2.Rows
            nvc.Clear()
            nvc.Add("@InmateID", r("InmateID"))
            nvc.Add("@ProcessID", ProcessID)

            sql = "Select * "
            sql += " from vwCkFinal_InmateDetail"
            sql += " where 1 = 1"
            sql += " and ProcessID = @ProcessID"
            sql += " and InmateID = @InmateID"
            sql += " Order by DisplaySort"

            Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)


            Dim AccrualAmount As String = "0"
            Dim temp As String = JNTS.QuerySelectValue("select SUM(PayAmt) as Accruals from vwCkFinal_InmateDetail where Trancodetype = 'A' and ProcessID < @ProcessID and InmateID = @InmateID", "db.dsn", nvc)

            If IsDBNull(temp) Then

            Else
                AccrualAmount = temp
            End If

            Dim VendorTotal As Decimal = 0
            Dim RowCnt As Integer = Dt.Rows.Count
            Dim RowNbr As Decimal = 0

            Dim TotalDeposits_Temp As Decimal = 0
            Dim Totalexpense_Temp As Decimal = 0

            Dim con As New tbl_wrk_CkProcess_Start_InmateBalances(r("InmateID"), ProcessID)
            Dim securityDeposit As Integer = "0"
            Dim ArrearageAmt As Integer = "0"
            Dim BalanceHold As Integer = "0"

            If con.SecurityHold <> "" Then
                securityDeposit = con.SecurityHold
            End If


            If con.Accruals <> "" Then
                ArrearageAmt = con.Accruals
            End If

            If con.BalanceHold <> "" Then
                BalanceHold = con.BalanceHold
            End If




            Response.Write("<p style='page-break-after:always'> </p>")
            Response.Write("<div align=""left"" style=""font-size:18px;font-family:tahoma"">")
            Response.Write("<strong>Inmate Statement</strong><br>")
            Response.Write("Process Batch ID:&nbsp;&nbsp;" & ProcessID & "<br>")
            Response.Write("Report Date:&nbsp;&nbsp;" & Date.Now & "<br>")
            Response.Write("</div>")

            Response.Write("</br></br>")

            Response.Write("<div align=""left"" style=""font-size:16px;font-family:tahoma"">")
            For Each x As DataRow In Dt.Rows
                RowNbr += 1
                If RowNbr = 1 Then
                    Response.Write("Inmate Name:&nbsp;&nbsp;" & x("FirstName") & " " & x("LastName") & "<br>")
                    Response.Write("Arrest Number:&nbsp;&nbsp;" & x("Book_No") & "<br>")
                    Response.Write("Accrued Thru Date:&nbsp;&nbsp;" & JNTS.FormatDate(AccrualDate, "mm/dd/yyyy") & "<br>")
                End If

            Next
            Response.Write("</div>")

            Response.Write("</br></br>")

            Response.Write("<table style='font-size:16px;font-family:tahoma'>")

            Response.Write("<tr>")
            Response.Write("<td colspan=4>Amounts Brought Forward:</td>")
            Response.Write("</tr>")

            If securityDeposit > "0" Then
                If securityDeposit > "0" Then
                    Response.Write("<tr>")
                    Response.Write("<td colspan=4><table><tr><td width=200>Security Deposit</td><td align=right  width=200>" & JNTS.FormatDecimal(securityDeposit, 2, "Y") & "</td></tr></table></td>")
                    'Response.Write("<td align=left>Security Deposit</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right>" & JNTS.FormatDecimal(securityDeposit, 2, "Y") & "</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right></td>")
                    Response.Write("</tr>")
                End If


            End If

            If BalanceHold > "0" Then
                If BalanceHold > "0" Then
                    Response.Write("<tr>")
                    Response.Write("<td colspan=4><table><tr><td width=200>Balance Hold</td><td align=right  width=200>" & JNTS.FormatDecimal(BalanceHold, 2, "Y") & "</td></tr></table></td>")

                    'Response.Write("<td align=left>Balance Hold</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right>" & JNTS.FormatDecimal(BalanceHold, 2, "Y") & "</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right></td>")
                    Response.Write("</tr>")
                End If


            End If

            If ArrearageAmt > "0" Then
                If ArrearageAmt > "0" Then
                    Response.Write("<tr>")
                    Response.Write("<td colspan=4><table><tr><td width=200>Arrearage Amount</td><td align=right  width=200>- " & JNTS.FormatDecimal(ArrearageAmt, 2, "Y") & "</td></tr></table></td>")

                    'Response.Write("<td align=left>Arrearage Amount</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right>(" & JNTS.FormatDecimal(ArrearageAmt, 2, "Y") & ")</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right></td>")
                    Response.Write("</tr>")
                End If


            End If
            Response.Write("<tr><td colspan=4><HR></td></tr>")


            Response.Write("<tr>")
            Response.Write("<td width=400 align=left><strong>Transaction Description</strong></td>")
            Response.Write("<td width=400 align=left><strong>Notes</strong></td>")
            Response.Write("<td width=100 align=right><strong>Expenses</strong></td>")
            Response.Write("<td width=100 align=right><strong>Deposits</strong></td>")
            Response.Write("</tr>")

          

            Response.Write("<tr><td colspan=4><br><br></td></tr>")


            For Each x As DataRow In Dt.Rows
                If x("TranCodeType") = "D" Then
                    Response.Write("<tr>")
                    Response.Write("<td align=left>" & x("TransCodeDescr") & "</td>")
                    Response.Write("<td align=left>" & x("Trans_Note") & "</td>")
                    Response.Write("<td align=right></td>")
                    Response.Write("<td align=right>" & JNTS.FormatDecimal(x("PayAmtCalc"), 2, "Y") & "</td>")
                    Response.Write("</tr>")
                    Response.Write("<tr><td align=left colspan=4>" & x("AcctName") & "</td></tr>")

                    Response.Write("<tr><td colspan=4><HR></td></tr>")
                    TotalDeposits_Temp = TotalDeposits_Temp + x("PayAmtCalc")
                End If

            Next

            For Each x As DataRow In Dt.Rows
                If x("TranCodeType") = "E" Then
                    Response.Write("<tr>")
                    Response.Write("<td align=left>" & x("TransCodeDescr") & "</td>")
                    Response.Write("<td align=left>" & x("Trans_Note") & "</td>")
                    Response.Write("<td align=right>" & JNTS.FormatDecimal(x("PayAmtCalc"), 2, "Y") & "</td>")
                    Response.Write("<td align=right>xx</td>")
                    Response.Write("</tr>")
                    Response.Write("<tr><td align=left colspan=4>" & x("AcctName") & "</td></tr>")
                    Response.Write("<tr><td colspan=4><HR></td></tr>")
                    Totalexpense_Temp = Totalexpense_Temp + x("PayAmtCalc")
                End If

            Next

            For Each x As DataRow In Dt.Rows
                If x("TranCodeType") = "A" Then
                    If x("PayAmtCalc") > 0 Then
                        Response.Write("<tr>")
                        Response.Write("<td align=left>" & x("TransCodeDescr") & "</td>")
                        Response.Write("<td align=left>" & x("Trans_Note") & "</td>")
                        Response.Write("<td align=right>" & JNTS.FormatDecimal(x("PayAmtCalc"), 2, "Y") & "</td>")
                        Response.Write("<td align=right></td>")
                        Response.Write("</tr>")
                        Response.Write("<tr><td align=left colspan=4>" & x("AcctName") & "</td></tr>")
                        Response.Write("<tr><td colspan=4><HR></td></tr>")
                        If x("PayAmtCalc") > 0 Then
                            Totalexpense_Temp = Totalexpense_Temp + x("PayAmtCalc")
                        End If

                    End If

                End If

            Next



            'sql = "Select SUM(PayAmt) as Deposits from vwCkFinal_InmateDetail where Trancodetype = 'D' and ProcessID <= @ProcessID and inmateid = @InmateID"
            'Dim TotalDeposits As String = 0
            'TotalDeposits = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

            'If JNTS.ValidateIsNumeric(TotalDeposits) = False Then
            '    TotalDeposits = "0"
            'End If

            'Dim TotalExpenses As String = 0
            'sql = "Select SUM(PayAmt) as Deposits from vwCkFinal_InmateDetail where Trancodetype = 'E' and ProcessID <= @ProcessID and inmateid = @InmateID"
            'TotalExpenses = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

            'If JNTS.ValidateIsNumeric(TotalExpenses) = False Then
            '    TotalExpenses = "0"
            'End If

            'Dim TotalAccruals As String = 0
            'sql = "Select SUM(PayAmt) as Deposits from vwCkFinal_InmateDetail where Trancodetype = 'A' and ProcessID <= @ProcessID and inmateid = @InmateID"
            'TotalAccruals = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

            'If JNTS.ValidateIsNumeric(TotalAccruals) = False Then
            '    TotalAccruals = "0"
            'End If

            'Dim TotalSecurityDeposit As String = 0
            'sql = "Select SUM(PayAmt) as Deposits from vwCkFinal_InmateDetail where Trans_Code = 'SD' and ProcessID <= @ProcessID and inmateid = @InmateID"
            'TotalSecurityDeposit = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

            'If JNTS.ValidateIsNumeric(TotalSecurityDeposit) = False Then
            '    TotalSecurityDeposit = "0"
            'End If

            Dim TotDiff As Decimal = "0"
            ' TotDiff = System.Convert.ToDecimal(TotalDeposits) - System.Convert.ToDecimal(TotalExpenses)
            ' TotDiff = TotalDeposits - TotalExpenses
            TotDiff = TotalDeposits_Temp - Totalexpense_Temp

            Response.Write("<tr>")
            Response.Write("<td align=left>Totals: </td>")
            Response.Write("<td align=left></td>")
            Response.Write("<td align=right>" & JNTS.FormatDecimal(Totalexpense_Temp, 2, "Y") & "</td>")
            Response.Write("<td align=right>" & JNTS.FormatDecimal(TotalDeposits_Temp, 2, "Y") & "</td>")
            Response.Write("</tr>")


            Dim con2 As New vw_VWCKFINAL_INMATEBALANCE(r("inmateid"))
            Dim securityFinal As Integer = "0"
            Dim BalanceHoldFinal As Integer = "0"
            Dim ArrearageFinal As Integer = "0"

            securityFinal = con2.SecurityDeposit
            BalanceHoldFinal = con2.BalanceHold
            ArrearageFinal = con2.Accruals

            If TotDiff < 0 Then
                Response.Write("<tr>")
                Response.Write("<td align=left>This statement Arrearage Balance</td>")
                Response.Write("<td align=left></td>")
                Response.Write("<td align=right>" & JNTS.FormatDecimal(TotDiff, 2, "Y") & "</td>")
                Response.Write("<td align=right></td>")
                Response.Write("</tr>")
            Else
                Response.Write("<tr>")
                Response.Write("<td align=left>Statement Balance</td>")
                Response.Write("<td align=left></td>")
                Response.Write("<td align=right></td>")
                Response.Write("<td align=right>" & JNTS.FormatDecimal(TotDiff, 2, "Y") & "</td>")
                Response.Write("</tr>")
            End If





            Response.Write("<tr>")
            Response.Write("<td colspan=4><br><br><strong>Ending Balances:</strong></td>")
            Response.Write("</tr>")

            If securityFinal > "0" Then
                If securityFinal > "0" Then
                    Response.Write("<tr>")
                    Response.Write("<td colspan=4><table><tr><td width=200>Security Deposit</td><td align=right  width=200>" & JNTS.FormatDecimal(securityFinal, 2, "Y") & "</td></tr></table></td>")
                    'Response.Write("<td align=left>Security Deposit</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right>" & JNTS.FormatDecimal(securityDeposit, 2, "Y") & "</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right></td>")
                    Response.Write("</tr>")
                End If


            End If

            If BalanceHoldFinal > "0" Then
                If BalanceHoldFinal > "0" Then
                    Response.Write("<tr>")
                    Response.Write("<td colspan=4><table><tr><td width=200>Balance Hold</td><td align=right  width=200>" & JNTS.FormatDecimal(BalanceHoldFinal, 2, "Y") & "</td></tr></table></td>")

                    'Response.Write("<td align=left>Balance Hold</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right>" & JNTS.FormatDecimal(BalanceHold, 2, "Y") & "</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right></td>")
                    Response.Write("</tr>")
                End If


            End If

            If ArrearageFinal > "0" Then
                If ArrearageFinal > "0" Then
                    Response.Write("<tr>")
                    Response.Write("<td colspan=4><table><tr><td width=200>Arrearage Amount</td><td align=right  width=200>- " & JNTS.FormatDecimal(ArrearageFinal, 2, "Y") & "</td></tr></table></td>")

                    'Response.Write("<td align=left>Arrearage Amount</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right>(" & JNTS.FormatDecimal(ArrearageAmt, 2, "Y") & ")</td>")
                    'Response.Write("<td align=left></td>")
                    'Response.Write("<td align=right></td>")
                    Response.Write("</tr>")
                End If


            End If
            

            Response.Write("<tr><td colspan=4><hr style=""height:25px;background-color:deepskyblue;width:100%"" /></td></tr>")
            Response.Write("</table>")

            Response.Write("</br></br></br>")

        Next

        Response.Write("</div></div></div></form></body></html>")

    End Sub

End Class
