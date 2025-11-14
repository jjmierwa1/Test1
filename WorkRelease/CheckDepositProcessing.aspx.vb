
Partial Class CheckDepositProcessing
    Inherits System.Web.UI.Page
    Dim DBID As String = "0"

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            panelsoff()
            Panel1.Visible = True
            
            Dim processtype As String = "R"
            Try
                processtype = JNTS.URL("review")
            Catch ex As Exception

            End Try

            If UCase(processtype) = "R" Then
                CkDepost1.myDepositStatus = "R"
                Panel5.Visible = True
                Panel6.Visible = False
                lblMessages.Text = "Clicking the link will create a batch for checks that have not been reviewed."
            Else
                CkDepost1.myDepositStatus = "D"
                Panel5.Visible = False
                Panel6.Visible = True
                lblMessages.Text = "Clicking the link will create a batch for checks that have not been deposited."
            End If

        End If
    End Sub

    Sub panelsoff()
        Panel2.Visible = False
        Panel1.Visible = False
        ' Panel3.Visible = False
        Panel4.Visible = False
        'Label1.Visible = False
        '  Panel7.Visible = False
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        panelsoff()
        Panel2.Visible = True

        CkDepost1.myDepositStatus = "D"
        txtAccrueThruDt.Text = Date.Now
        txtrunDate.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")

    End Sub

    Protected Sub lnkReturn_Click(sender As Object, e As EventArgs) Handles lnkReturn.Click
        panelsoff()
        Panel1.Visible = True
    End Sub

    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        'panelsoff()
        'Panel3.Visible = True
        'CkDepost1.myDepositStatus = "R"

        Dim con2 As New tbl_sp_xlat("SysDefaults", "LastProcessID")
        Dim runID As Integer = con2.Value_Integer + 1
        con2.Value_Integer = runID
        con2.SaveChangesUpdate()


        Dim con As New tbl_wrk_Process_Schedule

        con.AccrueThruDT = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        con.EffDt = Date.Now
        con.ProcessDate = Date.Now
        con.ProcessName = "Review"
        con.ProcessID = runID
        con.Batchtotal = "0"
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.SaveChangesInsert()

        'Find receipts that have been canceled outside a batch and add them to the next processing batch. 4/23/2015 Claudia
        Dim dt As DataTable = JNTS.QueryDataTable("select * FROM	VWRECEIPTS_WF WHERE	PROCESSSTATUS in ('X') and ProcessID = 0", "db.dsn")

        If dt.Rows.Count > 0 Then
            Dim rowid As Integer = 0
            Dim nvc As New NameValueCollection
            
            For Each x As DataRow In dt.Rows
                rowid = x("recwfdbid")
                nvc.Clear()
                nvc.Add("@RowID", rowid)
                nvc.Add("@ProcessID", runID)

                Dim Sql As String = "update wrk_Receipt_wf set ProcessID = @ProcessID where recwfdbid = @RowID"
                JNTS.QueryExec(Sql, "db.dsn", nvc)

            Next
        End If


        panelsoff()
        Panel4.Visible = True
        CkDepost1.myRunID = runID
        CkDepost1.myDepositStatus = "R"
    End Sub

    'Protected Sub LinkButton5_Click(sender As Object, e As EventArgs) Handles LinkButton5.Click
    '    panelsoff()
    '    Panel1.Visible = True
    'End Sub

    'Protected Sub LinkButton4_Click(sender As Object, e As EventArgs) Handles LinkButton4.Click
    '    ' Dim con2 As sp_Xlat = DB.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "LastProcessID")
    '    Dim con2 As New tbl_sp_xlat("SysDefaults", "LastProcessID")
    '    Dim runID As Integer = con2.Value_Integer + 1
    '    con2.Value_Integer = runID
    '    con2.SaveChangesUpdate()


    '    Dim con As New tbl_wrk_Process_Schedule

    '    con.AccrueThruDT = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
    '    con.EffDt = Date.Now
    '    con.ProcessDate = Date.Now
    '    con.ProcessName = "Review"
    '    con.ProcessID = runID
    '    con.Batchtotal = "0"
    '    con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
    '    con.SaveChangesInsert()

    '    panelsoff()
    '    Panel4.Visible = True
    '    CkDepost1.myRunID = runID
    '    CkDepost1.myDepositStatus = "R"

    'End Sub

    Protected Sub UCEventHandler0() Handles CkDepost1.INothingFound
        panelsoff()

        Dim processtype As String = "R"
        Try
            processtype = JNTS.URL("review")
        Catch ex As Exception

        End Try

        If UCase(processtype) = "R" Then
            lblMessages.Text = "No checks are available for review.<br><br>"
        Else
            lblMessages.Text = "No checks are available for deposit.<br><br>"
        End If


        lblMessages.CssClass = "SaveConfirmGreen"
        Panel1.Visible = True

        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Protected Sub UCEventHandler1() Handles CkDepost1.IReturn
        panelsoff()
        Panel1.Visible = True
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Dim con2 As sp_Xlat = DB.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "LastProcessID")
        Dim con2 As New tbl_sp_xlat("SysDefaults", "LastProcessID")
        Dim runID As Integer = con2.Value_Integer + 1
        con2.Value_Integer = runID
        con2.SaveChangesUpdate()

        Dim con As New tbl_wrk_Process_Schedule
        con.AccrueThruDT = txtAccrueThruDt.Text
        con.EffDt = Date.Now
        con.ProcessDate = txtrunDate.Text
        con.ProcessName = txtProcessName.Text
        con.ProcessID = runID
        con.Batchtotal = "0"
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.SaveChangesInsert()

        panelsoff()
        Panel4.Visible = True
        CkDepost1.myRunID = runID
        CkDepost1.myDepositStatus = "D"

    End Sub

    'Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
    '    panelsoff()
    '    Panel7.Visible = True
    'End Sub

    'Protected Sub UCEventHandler4() Handles CkBatchList1.IReturned
    '    panelsoff()
    '    Panel1.Visible = True
    'End Sub
End Class
