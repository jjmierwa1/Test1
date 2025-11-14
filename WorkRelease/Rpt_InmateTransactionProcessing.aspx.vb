
Partial Class Rpt_InmateTransactionProcessing
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Enddate As DateTime = JNTS.QuerySelectValue("select MIN(ProcessDate) as ProcessDate4 from wrk_PayCalendar where CalendarID = 115 and ProcessDate > GETDATE()", "db.dsn")
            Dim Startdate As DateTime = JNTS.DateAdd(Enddate, "days", -7)
            paneloff()
            Panel1.Visible = True
            txtStartDate.Text = Startdate
            txtEndDate.Text = Enddate

        End If
    End Sub

    Sub paneloff()
        Panel2CheckList.Visible = False
        Panel2Transactions.Visible = False
        Panel2Return.Visible = False
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Nvc As New NameValueCollection
        Nvc.Add("@StartDate", txtStartDate.Text)
        Nvc.Add("@EndDate", txtEndDate.Text)
        Nvc.Add("@InmateID", JNTS.FormatPadDigits(txtArrestNo.Text, "5"))


        If RadioButtonList1.Text = "C" Then
            Dim sql As String = "select  * from vwReceipts_WF where InmateID = (Select InmateID from wrk_Inmate where Book_No = @INMATEID)  and EffDate > @StartDate and EffDate <= @EndDate"
            sql += " Order by CheckDate"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", Nvc)

            GridView1.DataSource = dt
            GridView1.DataBind()
            Label1.Text = dt.Rows.Count & " Rows returned."
            Label1.CssClass = "labelCommentBlue"
            paneloff()
            Panel2CheckList.Visible = True
            Panel2Return.Visible = True
        ElseIf RadioButtonList1.Text = "A" Then
            Dim sql As String = "select * from vwReceipts_WF where Processstatus not in ('P') order by InmateReceiptID"

            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", Nvc)

            GridView1.DataSource = dt
            GridView1.DataBind()
            Label1.Text = dt.Rows.Count & " Rows returned. - Checks in a status of ""D"" will imported on next check run.<br><br>"
            Label1.CssClass = "labelCommentBlue"
            paneloff()
            Panel2CheckList.Visible = True
            Panel2Return.Visible = True
        Else
            Dim sql As String = "SELECT	CKTRANSDBID,INMATEID,PROCESSID,TRANS_CODE,PAYAMT,TRANS_NOTE,ACCTNBR,ACCTNAME,ACCTADDRESS1,TRANSCODEDESCR,CONVERT(VARCHAR(10), CKDATE, 101) AS CKDATE"
            sql += " FROM VWCKFINAL_INMATEDETAIL"
            sql += " WHERE	INMATEID = (Select InmateID from wrk_Inmate where Book_No = @INMATEID) "
            sql += " AND	CKDATE >= @StartDate and ckdate <= @EndDate"
            sql += " ORDER BY	CKDATE,DISPLAYSORT"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", Nvc)

            GridView2.DataSource = dt
            GridView2.DataBind()
            Label2.Text = dt.Rows.Count & " Rows returned."
            Label2.CssClass = "labelCommentBlue"
            paneloff()
            Panel2Transactions.Visible = True
            Panel2Return.Visible = True
        End If
       



    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        paneloff()
        Panel1.Visible = True

    End Sub
End Class
