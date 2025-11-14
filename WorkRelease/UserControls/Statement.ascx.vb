
Partial Class UserControls_Statement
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

            If value <> "0" Then
                Dim z As New tbl_wrk_RunCtnl(value)
                StartDate = z.StartDate
                EndDate = z.AccrueThruDt
            End If

            WL("<div align=center><h3>Frederick County Work Release</h3></div>")

            WL("<strong>Report Date: </strong>" & Date.Now, 1)
            WL("<strong>Start Date: </strong>" & JNTS.FormatDate(StartDate, "mm/dd/yyyy"), 1)
            WL("<strong>End Date: </strong>" & JNTS.FormatDate(EndDate, "mm/dd/yyyy"), 1)

            WL("<br>", 1)

            Dim y As New tbl_wrk_inmate(InmateID)

            Dim x As New vw_VWCKFINAL_INMATEBALANCE(InmateID)
            Dim myName As String = Trim(y.FirstName) & " " & Trim(y.LastName)
            PrintInmateHeader(y.Book_No, myName, x.SecurityDeposit, "0")

            ProcessTrans(InmateID, JNTS.FormatDate(StartDate, "mm/dd/yyyy"), JNTS.FormatDate(EndDate, "mm/dd/yyyy"), value)

            PrintInmateFooter(hdnRunningBal.Text, x.Accruals, InmateID, x.BalanceHold)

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

    Sub PrintInmateFooter(ByVal RunningBalance As Decimal, ByVal ArrearageAmt As Decimal, ByVal InmateID As String, ByVal BalanceHOld As Decimal)
        'calc the arrearage

        WL("<tr><td></td><td><strong>Balance: </strong></td><td></td><td></td><td align='right'>" & Format(RunningBalance, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        WL("<tr><td></td><td><strong>Arrearage Amount: </strong></td><td></td><td></td><td align='right'>" & Format(ArrearageAmt, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        WL("<tr><td></td><td><strong>Balance Hold: </strong></td><td></td><td></td><td align='right'>" & Format(BalanceHOld, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        WL("<tr><td></td><td><strong>Ending Balance: </strong></td><td></td><td></td><td align='right'>" & Format(RunningBalance + ArrearageAmt + BalanceHOld, "$#,##0.00;-$#,##0.00") & "</td></tr>")
        'print the arrearage table if amount <> 0
        If ArrearageAmt <> 0 Then
            WL("<tr><td colspan=5></td></tr>")
            WL("<tr><td colspan=5><hr></td></tr>")
            ShowArrearage(InmateID)
            WL("<tr><td colspan=5><hr></td></tr>")
        End If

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

    Sub PrintInmateHeader(ByVal drInmate As String, ByVal Name As String, ByVal SecurityDeposit As Decimal, ByVal StartBalance As Decimal)
        'calc the arrearage amount
        'CalcArrearage()
        'If lvBookNo = "" And lvPrintingStarted Then
        '    WL("<p style='page-break-after:always'> </p>")
        'End If
        WL("<strong>Book No: </strong>" & drInmate & " " & Name, 1)
        WL("<strong>Security Deposit: </strong>" & Format(SecurityDeposit, "$#,##0.00;-$#,##0.00"), 1)
        WL("<strong>Starting Balance: </strong>" & Format(StartBalance, "$#,##0.00;-$#,##0.00"), 1)
        'WL("Arrearage Amount: " & Format(dblArrearage, "C"), 1)
        WL("<table cellpadding='0' cellspacing='0'><tr><td></td><td></td><td><strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Charges</strong></td><td><strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Deposits</strong></td><td><strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Balance</strong></td></tr>")

    End Sub


    Sub ProcessTrans(ByVal drInmate As String, ByVal StartDate As DateTime, ByVal EndDate As DateTime, Optional ByVal ProcessID As Integer = 0)
        Dim StartingBalance As Decimal = 0
        Dim SecurityDeposit As Decimal = 0
        Dim RunningBalance As Decimal = 0
        Dim InmatePrinted As Boolean = False

        'make starting balance subtract arrearage amount
        'CalcArrearage()
        'StartingBalance = StartingBalance - dblArrearage

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", drInmate)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "select *  from vwCkFinal_InmateDetail where inmateid = @InmateID "
        If ProcessID > 0 Then 'when pulling current statements use processid otherwise use dates.
            sql += " and ProcessID = @ProcessID order by ckdate"
        Else
            sql += " and ckdate between @StartDate and @EndDate order by ckdate"
        End If

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each dr As DataRow In dt.Rows

            If dr("TranCodeType") = "D" Then
                RunningBalance += dr("PayAmtCalc")
            ElseIf dr("TranCodeType") = "A" Then
                'Don't do anything.  Deal with it below.
            Else
                RunningBalance -= dr("PayAmtCalc")
            End If


            WL("<tr><td>" & FormatDateTime(dr("CKDATE"), DateFormat.ShortDate) & "&nbsp;&nbsp;&nbsp;</td><td>" & dr("TRANSCodeDescr") & "</td>")
            'WL("<tr><td>" & dr("TRANS_DATE") & "&nbsp;</td><td>" & dr("TRANS_DESC") & "</td>")
            If dr("TranCodeType") = "D" Then
                WL("<td></td><td align='right'>" & Format(dr("PayAmtCalc"), "$#,##0.00;-$#,##0.00") & "</td>")
            ElseIf dr("TranCodeType") = "A" Then
                'Don't do anything.  Deal with it below.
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


        ' PrintInmateFooter(RunningBalance)
    End Sub

End Class
