
Partial Class Reports_DepositReceipt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim ProcessID As String = ""
        Try
            ProcessID = JNTS.URL("processdb")
            Label2.Text = ProcessID
        Catch ex As Exception

        End Try

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "SELECT	Processstatus,Notes,INMATEID,RECPTID AS ROWID,BOOK_NO AS BOOKID,RTRIM(INMATEFIRST) + ' ' + RTRIM(INMATELAST) AS NAME,INMATERECEIPTID AS RECEIPTID,CKVENDOR AS VENDOR,CKNBR,CKAMT AS CHECKAMT,WRTYPE,CONVERT(VARCHAR(10), EFFDATE, 101) AS RECEIPTDATE,CONVERT(VARCHAR(10), CHECKDATE, 101) AS CHECKDATE"
        sql += " ,case when processstatus = 'X' then 'Cancelled' else '' end as status"
        sql += " from vwReceipts_WF_Deposits_All where processid = @ProcessID Order by InmateReceiptID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView2.DataSource = dt
        GridView2.DataBind()

        lblPrintDt.Text = Date.Now
        ' Dim BatchDt As String = JNTS.QuerySelectValue("select ProcessDate from wrk_Process_Schedule where ProcessID = @ProcessID", "db.dsn", nvc)
        ' Label3.Text = JNTS.FormatDate(BatchDt, "mm/dd/yyyy")
        ' Dim db As New DB_Work
        '  Dim con As wrk_Process_Schedule = db.wrk_Process_Schedule.FirstOrDefault(Function(m) m.ProcessID = ProcessID)
        Dim con As New tbl_wrk_Process_Schedule("0", ProcessID)
        Dim myDate As DateTime = con.ProcessDate
        Label3.Text = JNTS.FormatDate(myDate, "mm/dd/yyyy")
        Label4.Text = con.UpDtBy
        Label5.Text = con.ProcessName

        Dim CkAmt As Decimal = "0"
        For Each x As DataRow In dt.Rows
            If x("Processstatus") <> "X" Then
                CkAmt = CkAmt + x("CheckAmt")
            End If

        Next


        Label1.Text = "Deposit Total: $" & JNTS.FormatDecimal(CkAmt, 2, "Y")
        Label1.CssClass = "SaveConfirmBlue"

    End Sub
End Class
