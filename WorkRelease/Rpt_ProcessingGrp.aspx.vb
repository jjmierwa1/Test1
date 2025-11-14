
Partial Class Rpt_ProcessingGrp
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Sql As String = "select XlatDBID,Description from sp_xlat where translatename = 'PayPeriods' and XlatDBID not in (117,118)"
            Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn")

            ddFreqency.DataSource = dt2
            ddFreqency.DataBind()

            Dim Enddate As DateTime = JNTS.QuerySelectValue("select MIN(ProcessDate) as ProcessDate4 from wrk_PayCalendar where CalendarID = 115 and ProcessDate > GETDATE()", "db.dsn")
            Dim Startdate As DateTime = JNTS.DateAdd(Enddate, "days", -7)
            paneloff()
            Panel1.Visible = True
            txtStartDate.Text = Startdate
            txtEndDate.Text = Enddate


        End If
    End Sub

    Sub paneloff()
        Panel1.Visible = False
        Panel2.Visible = False

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Nvc As New NameValueCollection
        Nvc.Add("@StartDate", txtStartDate.Text)
        Nvc.Add("@EndDate", txtStartDate.Text)
        Nvc.Add("@ProcesssingGrp", ddFreqency.Text)

        Dim sql As String = "select * from vwInmate_WR_Current "
        sql += " where WR_Began <= @StartDate and (Wr_End >= @EndDate"
        sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate))"
        sql += " Order by LastName,FirstName"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", Nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()
        Label1.Text = dt.Rows.Count & " Rows returned."
        Label1.CssClass = "labelCommentBlue"



    End Sub
End Class
