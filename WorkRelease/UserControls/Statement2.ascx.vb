
Partial Class UserControls_Statement2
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

    Public Property StartDate() As String
        Get
            Return hdnStartDate.Text
        End Get
        Set(ByVal value As String)
            hdnStartDate.Text = value
        End Set
    End Property

    Public Property EndDate() As String
        Get
            Return hdnEndDate.Text
        End Get
        Set(ByVal value As String)
            hdnEndDate.Text = value
        End Set
    End Property



    Public Property ProcessID() As String
        Get
            Return hdnBatchId.Text
        End Get
        Set(ByVal value As String)
            hdnBatchId.Text = value
            Panel3.Visible = False
            'If value <> "0" Then
            '    Dim z As New tbl_wrk_RunCtnl(value)
            '    StartDate = z.StartDate
            '    EndDate = z.AccrueThruDt
            'End If

            WL("<p style='page-break-after:always'> </p>")
            WL("<table><tr><td style=""width:730px;text-align:center""><h3>Frederick County Work Release</h3></td></tr></table>")
            ' WL("<div align=center><h3>Frederick County Work Release</h3></div>")

            Dim y As New tbl_wrk_inmate(InmateID)
            Dim myName As String = Trim(y.FirstName) & " " & Trim(y.LastName)

            WL("<strong>Book No: </strong>" & y.Book_No & " " & myName, 1)
            WL("<strong>Report Date: </strong>" & Date.Now, 1)
            WL("<strong>Criteria Start Date: </strong>" & StartDate, 1)
            WL("<strong>Criteria End Date: </strong>" & EndDate, 1)

            WL("<br>", 0)

           
            PrintInmateHeader(InmateID, y.Book_No, myName)
            ProcessSpacing()

            ProcessTrans(InmateID, StartDate, EndDate, value)



            ' Dim z As New vw_VWCKFINAL_INMATEBALANCE(hdnInmateID.Text)
            If ProcessID = "0" Then
                Dim q As New vw_VWCKFINAL_INMATEBALANCE(hdnInmateID.Text)
                PrintInmateFooter(hdnRunningBal.Text, q.Accruals, InmateID)
                PrintStatementBalances(q.Accruals, q.SecurityDeposit, q.BalanceHold)
            Else
                'If the error occurs on this line it is because it cannot find both a beginning and ending row.
                Dim z As New tbl_wrk_CkProcess_Start_InmateBalances(hdnInmateID.Text, ProcessID, "E")
                PrintInmateFooter(hdnRunningBal.Text, z.Accruals, InmateID)
                PrintStatementBalances(z.Accruals, z.SecurityHold, z.BalanceHold)
            End If
           

            WL("</table>")


        End Set
    End Property

    Sub WL(ByVal wl As String, Optional ByVal NumBR As Integer = 0)
        Dim x As Integer
        For x = 1 To NumBR
            Response.Write("<BR>")
        Next
        Response.Write(wl)
    End Sub

    Sub ProcessSpacing()
        WL("<tr>")
        WL("<td style=""width:120px""></td>")
        WL("<td style=""width:250px""></td>")
        WL("<td style=""width:120px""></td>")
        WL("<td style=""width:120px""></td>")
        WL("<td style=""width:120px""></td>")
        WL("</tr>")
    End Sub

    Sub PrintInmateHeader(ByVal drInmate As String, ByVal BookNo As String, ByVal Name As String)
        'calc the arrearage amount
        'CalcArrearage()
        'If lvBookNo = "" And lvPrintingStarted Then
        '    WL("<p style='page-break-after:always'> </p>")
        'End If
        Dim con As New tbl_wrk_CkProcess_Start_InmateBalances(drInmate, ProcessID, "B")
        Dim securityDeposit As Decimal = "0"
        Dim ArrearageAmt As Decimal = "0"
        Dim BalanceHold As Decimal = "0"

        If con.SecurityHold > "0" Then
            securityDeposit = con.SecurityHold
        End If


        If con.Accruals > "0" Then
            ArrearageAmt = con.Accruals
        End If

        If con.BalanceHold > "0" Then
            BalanceHold = con.BalanceHold
        End If


        '  WL("<strong>Book No: </strong>" & BookNo & " " & Name, 1)
        WL("<strong>Starting Balances:</strong>", 1)
        WL("<strong>Security Deposit: </strong>" & Format(securityDeposit, "$#,##0.00;-$#,##0.00"), 1)
        WL("<strong>Arrearage Amount: </strong>" & JNTS.FormatDecimal(ArrearageAmt, 2, "Y"), 1)
        WL("<strong>Balance Hold: </strong>" & Format(BalanceHold, "$#,##0.00;-$#,##0.00"), 1)

        WL("<br><br><strong>Statement Transactions:</strong>", 0)
        WL("<table cellpadding='0' cellspacing='0'><tr><td></td><td></td><td style=""text-align:right""><strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Charges</strong></td><td style=""text-align:right""><strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Deposits</strong></td><td style=""text-align:right""><strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Balance</strong></td></tr>")

    End Sub



    Sub ProcessTrans(ByVal drInmate As String, ByVal StartDate As DateTime, ByVal EndDate As DateTime, Optional ByVal ProcessID As Integer = 0)
        Dim StartingBalance As Decimal = 0
        Dim SecurityDeposit As Decimal = 0
        Dim RunningBalance As Decimal = 0
        Dim InmatePrinted As Boolean = False


        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", drInmate)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "select *  from vwCkFinal_InmateDetail where inmateid = @InmateID "
        If ProcessID > 0 Then 'when pulling current statements use processid otherwise use dates.
            sql += " and ProcessID = @ProcessID"
        Else
            sql += " and ckdate between @StartDate and @EndDate"
        End If
        sql += " order by CkDate,SortOrder,cktransdbid"


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each dr As DataRow In dt.Rows

            If dr("TranCodeType") = "D" Then
                RunningBalance += dr("PayAmtCalc")
            ElseIf dr("TranCodeType") = "A" Then
                'Don't do anything.  Deal with it below.
                RunningBalance -= dr("PayAmtCalc")
            Else
                RunningBalance -= dr("PayAmtCalc")
            End If


            WL("<tr><td>" & FormatDateTime(dr("CKDATE"), DateFormat.ShortDate) & "&nbsp;&nbsp;&nbsp;</td><td>" & dr("TRANSCodeDescr") & "</td>")

            If dr("TranCodeType") = "D" Then
                WL("<td></td><td align='right'>" & Format(dr("PayAmtCalc"), "$#,##0.00;-$#,##0.00") & "</td>")
            ElseIf dr("TranCodeType") = "A" Then
                'Don't do anything.  Deal with it below.
                WL("<td align='right'>" & Format(dr("PayAmtCalc"), "$#,##0.00;-$#,##0.00") & "</td><td></td>")
            Else
                WL("<td align='right'>" & Format(dr("PayAmtCalc"), "$#,##0.00;-$#,##0.00") & "</td><td></td>")
            End If
            WL("<td align='right'>" & Format(RunningBalance, "$#,##0.00;-$#,##0.00") & "</td></tr>")

            WL("<tr><td>From:</td><td>" & dr("ACCTName") & "</td></tr>")

            If dr("TRANS_NOTE") > "" Then WL("<tr><td>Note:</td><td>" & dr("TRANS_NOTE") & "</td></tr>")
            'try to split account items so it is easier to read
            WL("<tr><td colspan=5><hr></td></tr>")


        Next

        hdnRunningBal.Text = RunningBalance



    End Sub


    Sub PrintInmateFooter(ByVal RunningBalance As Decimal, ByVal ArrearageAmt As Decimal, ByVal InmateID As String)
        'calc the arrearage

        'Take out the balance row.  This should leave a double line at the bottom of each statement.
        'The balance on every statement should be zero anyway.
        '  WL("<tr><td></td><td><strong>Balance: </strong></td><td></td><td></td><td align='right'>" & Format(RunningBalance, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        ' WL("<tr><td></td><td><strong>Statement Arrearage: </strong></td><td></td><td></td><td align='right'>" & Format(ArrearageAmt, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        ' WL("<tr><td></td><td><strong>Ending Balance: </strong></td><td></td><td></td><td align='right'>" & Format(RunningBalance + ArrearageAmt, "$#,##0.00;-$#,##0.00") & "</td></tr>")
       

    End Sub


    Sub PrintStatementBalances(ByVal ArrearageAmt As Decimal, ByVal SecurityDeposit As Decimal, ByVal BalanceHold As Decimal)
        WL("<tr><td colspan=5></td></tr>")
        WL("<tr><td colspan=5><hr></td></tr>")
        WL("<tr><td colspan=5><strong>Ending Balances:</strong></td></tr>")
        WL("<tr><td colspan=5><strong>Security Deposit: </strong>" & Format(SecurityDeposit, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        WL("<tr><td colspan=5><strong>Arrearage Amount: </strong>" & Format(ArrearageAmt, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        WL("<tr><td colspan=5><strong>Balance Hold: </strong>" & Format(BalanceHold, "$#,##0.00;-$#,##0.00") & "</td></tr>")


    End Sub


    Sub ShowArrearage(ByVal drInmate As String)
        'find and print the arrearage amount subtract it from the starting balance

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", drInmate)

        Dim sql As String = "select * from vwCkFinal_InmateDetail where inmateid = @InmateID and trancodetype = 'A' order by ckdate"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        WL("<tr><td colspan=5><table width='100%'><tr align='center'><td colspan='4' align='center'><font size=3><strong><u>Arreage Detail</u></strong></font></td></tr><tr><td align='center'><strong><u>Account</u></strong></td><td align='center'><strong><u>Total Due</u></strong></td><td align='left'><strong><u>Description</u></strong></td></tr>")
        For Each sqlRdr As DataRow In dt.Rows
            WL("<tr><td align='center'>" & sqlRdr("AcctName") & "</td><td align='center'>" & Format((sqlRdr("PayAmtCalc") * -1), "$#,##0.00;-$#,##0.00") & "</td><td align='left'>" & sqlRdr("TransCodeDescr") & "</td></tr>")
        Next
        WL("</table></td></tr>")


    End Sub



End Class
