
Partial Class Rpt_NotProcessed
    Inherits System.Web.UI.Page


    'New query of Inmates not processed.  All inmates should be brought in for processing.
    'This finds the inmates imported with no checks.  There should be an accrual for each of these.

    '    Select * From wrk_Inmate where inmateid in (
    'select Distinct InmateID from wrk_CkProcess_temp1 where processid = '5011' and trans_code not in ('C') and Inmateid not in (
    'select Inmateid from wrk_CkProcess_temp1 where processid = '5011' and trans_code = 'C')
    ')





    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If Not IsPostBack Then
            PayFreq()
            panelsoff()

        End If


    End Sub

    Sub panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False

    End Sub
    Sub PayFreq()
        Dim dt As DataTable = JNTS.QueryDataTable("select * from vwPayFrequency", "db.dsn")
        ddFreqency.DataSource = dt
        ddFreqency.DataBind()



    End Sub

    Protected Sub ddFreqency_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddFreqency.SelectedIndexChanged
        Dim nvc As New NameValueCollection
        nvc.Add("@FreqGrp", ddFreqency.Text)

        Dim Dt As DataTable = JNTS.QueryDataTable("select * from vwRunCtnl_Processing where FrequencyID = @FreqGrp order by StartDate Desc", "db.dsn", nvc)
        GridView2.DataSource = Dt
        GridView2.DataBind()

        If Dt.Rows.Count = 0 Then
            panelsoff()
            Panel2.Visible = True
            Label1.Text = "No processing batches were found."
        Else
            panelsoff()
            Panel1.Visible = True
        End If

        Label3.Text = "Processing batches."
    End Sub


    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Dim ProcessBatchID As Integer = GridView2.SelectedValue
        'Dim db As New DB_Work
        'Dim con As wrk_RunCtnl = db.wrk_RunCtnl.FirstOrDefault(Function(m) m.ProcessID = ProcessBatchID)
        Dim con As New tbl_wrk_RunCtnl("0", ProcessBatchID)
        Dim startdate1 As String = con.StartDate
        Dim EndDate As String = con.AccrueThruDt
        Dim ProcessGrp As String = con.FrequencyID


        Dim nvc As New NameValueCollection
        nvc.Add("@StartDate", startdate1)
        nvc.Add("@EndDate", EndDate)
        nvc.Add("@ProcessID", ProcessBatchID)
        nvc.Add("@ProcesssingGrp", ProcessGrp)

        Dim sql As String = ""
        sql += " Select * from VWINMATE_WR_CURRENT "
        If RadioButtonList1.Text = "Y" Then
            ' sql += " where InmateID in "
            sql += " where InmateID in "
            sql += " ("
            sql += " select Distinct inmateid from wrk_CkProcess_temp1 where processid = @ProcessID)"

            Label2.Text = "The following inmates were processed for the period " & JNTS.FormatDate(startdate1, "mm/dd/yyyy") & " - " & JNTS.FormatDate(EndDate, "mm/dd/yyyy")

          

        Else
            Label2.Text = "The following inmates did not deposit checks for the period " & JNTS.FormatDate(startdate1, "mm/dd/yyyy") & " - " & JNTS.FormatDate(EndDate, "mm/dd/yyyy")

            sql += " where InmateID in "
            sql += " ("
            sql += " select inmateid from wrk_CkProcess_temp1 where Trans_Code = 'RBC' and processid = @ProcessID and inmateid not in ("
            sql += " select Inmateid from wrk_CkProcess_temp1 where Trans_Code = 'C' and processid = @ProcessID))"
        End If


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()


        panelsoff()
        Panel3.Visible = True

    End Sub
End Class
