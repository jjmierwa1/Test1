
Partial Class ReviewDeposit
    Inherits System.Web.UI.Page
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CkDepost1.myDepositStatus = "R"
            PanelsOff()
            Panel1.Visible = True
            txtAccrueThruDt.Text = Date.Now
            txtrunDate.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")

        End If
    End Sub

    Sub PanelsOff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Label1.Visible = False
    End Sub

    Protected Sub UCEventHandler0() Handles CkDepost1.INothingFound
        panelsoff()
        Label1.Text = "No Checks are available for review."
        Label1.Visible = True
        Label1.CssClass = "SaveConfirmGreen"
        Panel4.Visible = True
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim con2 As sp_Xlat = DB.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "LastProcessID")
        Dim con2 As New tbl_sp_xlat("SyDefaults", "LastProcessID")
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
        Panel2.Visible = True
        CkDepost1.myRunID = runID

    End Sub
    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        panelsoff()
        Panel3.Visible = True
        CkBatchList1.myRunID = "0"

    End Sub
    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        panelsoff()
        Panel3.Visible = True
        CkBatchList1.myRunID = "0"
    End Sub
End Class
