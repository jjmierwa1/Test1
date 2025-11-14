
Partial Class RPT_RBHDSK
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadGrid()
            Panelsoff()
            Panel2.Visible = True
            lblHdrInfo.Text = "Transaction Totals Select"
        End If
    End Sub

    Sub LoadGrid()
        Dim sql As String = "select * from vwRunCtnl_Processing order by Processid desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()


    End Sub

    Sub Panelsoff()
        Panel2.Visible = False
        Panel1.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
    End Sub


    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Panelsoff()
        Panel4.Visible = True

        Dim processid As String = GridView2.SelectedValue
        GetTransactions(processid, "", "")
        Label4.Text = "Report Date: " & Date.Now & "<br>"
        Label4.Text += "Batch ID: " & processid & "<br>"

        If RadioButtonList1.Text = "D" Then
            Panel1.Visible = True

        Else
            Panel3.Visible = True

        End If
    End Sub

    Sub GetTransactions(ByVal ProcessID As String, ByVal StartDate As String, ByVal enddate As String)
        Panel5.Visible = False

        Dim nvc As New NameValueCollection
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@ENdDate", enddate)
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "SELECT	cktransdbid,CONVERT(VARCHAR(10), Ckdate, 101) as Ckdate,AcctNbr,Book_No,LastName,FirstName,PayAmtCalc as PayAmt,AcctName,TranCodeType,TRANS_CODE FROM	VWCKFINAL_INMATEDETAIL "

        If ProcessID <> "0" Then
            sql += " WHERE PROCESSID = @PROCESSID"
        Else
            sql += " WHERE Ckdate >= @StartDate and Ckdate <=@EndDate"
        End If

        If txtTransactionCode.Text = "RBB" Then
            sql += " AND	TRANS_CODE IN ('rb')"
            lblHdrInfo.Text = "Room and Board Net Totals"
            Label3.Text = "Room and Board Net Total: "
            Label7.Text = "Room and Board Net Total: "
        ElseIf txtTransactionCode.Text = "HDB" Then
            sql += " AND	TRANS_CODE IN ('hd')"
            lblHdrInfo.Text = "Home Detention Net Totals"
            Label3.Text = "Home Detention Net Total: "
            Label7.Text = "Home Detention Net Total: "
        ElseIf txtTransactionCode.Text = "CT" Then
            sql += " AND	TRANS_CODE IN ('CT')"
            lblHdrInfo.Text = "Canteen Net Totals"
            Label3.Text = "Canteen Net Total: "
            Label7.Text = "Cantten Net Total: "
        ElseIf txtTransactionCode.Text = "CD" Then
            sql += " AND	TRANS_CODE IN ('CD')"
            lblHdrInfo.Text = "Canteen Debt Net Totals"
            Label3.Text = "Canteen Debt Net Total: "
            Label7.Text = "Cantten Debt Net Total: "
        Else
            sql += " AND	TRANS_CODE IN ('sk')"
            lblHdrInfo.Text = "Startup Kit Net Total: "
            Label3.Text = "Startup Kit Net Totals"
            Label7.Text = "Startup Kit Net Totals"
        End If

        sql += " ORDER BY	Ckdate,LastName,FirstName"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()

        Dim TransTotals As Decimal = "0"

        For Each x As DataRow In dt.Rows
            TransTotals += x("PayAmt")
        Next

        Label1.Text = "Total Transactions: $" & JNTS.FormatDecimal(TransTotals, 2, "Y")
        Label5.Text = "Total Transactions: $" & JNTS.FormatDecimal(TransTotals, 2, "Y")

        sql = "SELECT	cktransdbid,CONVERT(VARCHAR(10), Ckdate, 101) as Ckdate,AcctNbr,Book_No,LastName,FirstName,PayAmtCalc as PayAmt,AcctName,TranCodeType,TRANS_CODE FROM	VWCKFINAL_INMATEDETAIL "

        If ProcessID <> "0" Then
            sql += " WHERE PROCESSID = @PROCESSID"
        Else
            sql += " WHERE Ckdate >= @StartDate and Ckdate <=@EndDate"
        End If

        If txtTransactionCode.Text = "RBB" Then
            sql += " AND	TRANS_CODE IN ('rbc')"
        ElseIf txtTransactionCode.Text = "HDB" Then
            sql += " AND	TRANS_CODE IN ('hdc')"
        ElseIf txtTransactionCode.Text = "SKB" Then
            sql += " AND	TRANS_CODE IN ('skc')"
        Else
            sql += " AND	1 = 2" 'Fix added on 3/28/2016.  Start up kit arrearages were showing up on the canteen account transactions.
        End If

        sql += " ORDER BY	Ckdate,LastName,FirstName"

        Dim dt3 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim TransTotals3 As Decimal = "0"

        For Each x As DataRow In dt3.Rows
            TransTotals3 += x("PayAmt")
        Next

        Label2.Text = "Total Arrearages: $" & JNTS.FormatDecimal(TransTotals3, 2, "Y")
        Label6.Text = "Total Arrearages: $" & JNTS.FormatDecimal(TransTotals3, 2, "Y")

        GridView3.DataSource = dt3
        GridView3.DataBind()

        If dt3.Rows.Count = 0 Then
            Panel5.Visible = True
            GridView3.Visible = False
            Label9.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;No arrearage transactions were found."
            Label9.CssClass = "SaveConfirmMaroon"
        End If



        Dim grandtotal As Decimal = TransTotals + TransTotals3
        Label3.Text += " $ " & JNTS.FormatDecimal(grandtotal, 2, "Y")
        Label7.Text += " $ " & JNTS.FormatDecimal(grandtotal, 2, "Y")


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        ' LoadGrid()
        Panelsoff()
        Panel2.Visible = True
        lblHdrInfo.Text = "Transaction Totals Select"
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Label8.Text = ""

        If JNTS.ValidateIsDate(txtStartDate.Text) = False Then
            Label8.Text = "The start date is not valid."
            Label8.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If JNTS.ValidateIsDate(txtEndDate.Text) = False Then
            Label8.Text = "The end date is not valid."
            Label8.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If


        Panelsoff()
        Panel4.Visible = True

        Dim processid As String = GridView2.SelectedValue
        GetTransactions("0", txtStartDate.Text, txtEndDate.Text)
        Label4.Text = "Report Date: " & Date.Now & "<br>"
        Label4.Text += "Start Date: " & txtStartDate.Text & "<br>"
        Label4.Text += "End Date: " & txtEndDate.Text & "<br>"

        If RadioButtonList1.Text = "D" Then
            Panel1.Visible = True

        Else
            Panel3.Visible = True

        End If

    End Sub
End Class
