
Partial Class Rpt_PaymentSchedule
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        If Not IsPostBack Then
            Dim sql As String = "select top 5 CONVERT(VARCHAR(10), ProcessDate, 101)  as ProcessDt,ProcessDate from wrk_paycalendar where calendarid = 115 and Status In ('O','P') order by ProcessDate"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

            'sql = "select XlatDBID,Description from sp_xlat where translatename = 'PayPeriods' and XlatDBID in (116,391)"
            'Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

            DropDownList1.DataSource = dt
            DropDownList1.DataBind()

            'DropDownList2.DataSource = dt2
            'DropDownList2.DataBind()

            Panel1.Visible = True
            Panel2.Visible = False

            Panel3.Visible = False
            Panel4.Visible = False

            CheckBox2.Visible = False 'Not used anymore. 7/10/2015

        End If




    End Sub

    Public Shared Function LoadDay(ByVal ReportDate As String, ByVal TransTable As DataTable, ByVal QueryDay As String, ByVal Frequency As String, Optional ByVal EndDate As String = "01/01/2015") As DataTable

        Dim dt As New DataTable
        Dim dr As DataRow

        dt.Columns.Add("Book_no")
        dt.Columns.Add("Name")
        dt.Columns.Add("HrlyRate")
        dt.Columns.Add("stdhrs")
        dt.Columns.Add("checkamt")
        dt.Columns.Add("Frequency")
        dt.Columns.Add("wrtypeDescr")


        For Each x As DataRow In TransTable.Rows
            If x("CkRunDt") = QueryDay Or QueryDay = "11" Then
                If x("PayFreq") <> "115" Then
                    'If WrkRelFunctions.PayWeekDecision(x("CkRunFirst"), JNTS.FormatDate(EndDate, "mm/dd/yyy")) = True And x("PayFreq") = "116" Then
                    dr = dt.NewRow()
                    dr.Item("Book_no") = Trim(x("Book_no"))
                    dr.Item("Name") = Trim(x("Name"))
                    dr.Item("HrlyRate") = Trim(x("HrlyRate"))
                    dr.Item("stdhrs") = Trim(x("stdhrs"))
                    dr.Item("wrtypeDescr") = Trim(x("wrtypeDescr"))

                    Dim myVal As Integer = WrkRelFunctions.ModEval(JNTS.FormatDate(x("CKRUNFIRST"), "mm/dd/yyyy"), ReportDate)
                    If myVal = 0 Then
                        dr.Item("Frequency") = "Bi-Weekly"
                    Else
                        dr.Item("Frequency") = "Bi-Weekly No Check"
                    End If

                    dr.Item("checkamt") = JNTS.FormatDecimal((x("checkamt")), 2)

                    dt.Rows.Add(dr)
                ElseIf x("PayFreq") = "115" Then
                    dr = dt.NewRow()
                    dr.Item("Book_no") = Trim(x("Book_no"))
                    dr.Item("Name") = Trim(x("Name"))
                    dr.Item("HrlyRate") = Trim(x("HrlyRate"))
                    dr.Item("stdhrs") = Trim(x("stdhrs"))
                    dr.Item("wrtypeDescr") = Trim(x("wrtypeDescr"))
                    dr.Item("checkamt") = JNTS.FormatDecimal((x("checkamt")), 2)
                    dr.Item("Frequency") = Frequency
                    dt.Rows.Add(dr)
                End If

            End If
        Next

        Return dt
    End Function

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Panel1.Visible = False
        Panel2.Visible = True

        If CheckBox2.Checked = True Then
            Panel4.Visible = True
            Panel3.Visible = False
        Else
            Panel4.Visible = False
            Panel3.Visible = True
        End If


        Dim startdateWeek As DateTime = JNTS.DateAdd(DropDownList1.Text, "days", -7)
        Dim startdateBI As DateTime = JNTS.DateAdd(DropDownList1.Text, "days", -14)


        Dim nvc As New NameValueCollection
        nvc.Add("@StartDate", startdateWeek)
        nvc.Add("@StartDateBI", startdateBI)
        nvc.Add("@EndDate", DropDownList1.Text)
        'nvc.Add("@BiWeek", DropDownList2.Text)


        Label1.Text = "Inmate Deposit Report<br>for the week ending " & JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy")

        If CheckBox2.Checked = False Then
            Dim Sql As String = "select Book_no,Rtrim(LastName) + ', ' + Rtrim(FirstName) as Name,CkRunDt,HrlyRate,stdhrs,HrlyRate * stdhrs as checkamt,CkRunFirst,wrtypeDescr,PayFreq "
            Sql += " from vwInmate_WR_Current where 1 = 1 "
            ' Sql += " where PayFreq >= 115 and"
            Sql += " and ((WR_Began <= @StartDate and LstDayWrkRel >= @EndDate)"
            Sql += " Or (Wr_Began > @StartDate and LstDayWrkRel >= @EndDate)"
            Sql += "  or (WR_Began <= @StartDate and LstDayWrkRel > @StartDate and LstDayWrkRel <= @EndDate))"
            Sql += " Order By LastName"

            Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
            lblRowCnt.Text = dt.Rows.Count & " inmates were returned."
            lblRowCnt.CssClass = "rowCount"

            GridView1.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "1", "Weekly")
            GridView1.DataBind()

            GridView2.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "2", "Weekly")
            GridView2.DataBind()

            GridView3.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "3", "Weekly")
            GridView3.DataBind()

            GridView4.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "4", "Weekly")
            GridView4.DataBind()

            GridView5.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "5", "Weekly")
            GridView5.DataBind()

            GridView12.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "6", "Weekly")
            GridView12.DataBind()

            GridView14.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt, "7", "Weekly")
            GridView14.DataBind()


            'put all inmates into one query becuase the type does not matter.  This works when seperating weekly and biweekly
            Sql = "select Book_no,Rtrim(LastName) + ', ' + Rtrim(FirstName) as Name,CkRunDt,HrlyRate,stdhrs,HrlyRate * stdhrs as checkamt,CkRunFirst,wrtypeDescr,PayFreq "
            Sql += " from vwInmate_WR_Current"
            Sql += " where PayFreq <> 115 and"
            Sql += " ((WR_Began <= @StartDate and Wr_End >= @EndDate)"
            Sql += " Or (Wr_Began > @StartDate and Wr_End >= @EndDate)"
            Sql += "  or (WR_Began <= @StartDate and Wr_End > @StartDate and Wr_End <= @EndDate))"
            Sql += " Order By LastName"

            'Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

            'GridView6.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "1", "Bi-Weekly", DropDownList1.Text)
            'GridView6.DataBind()

            'GridView7.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "2", "Bi-Weekly", DropDownList1.Text)
            'GridView7.DataBind()

            'GridView8.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "3", "Bi-Weekly", DropDownList1.Text)
            'GridView8.DataBind()

            'GridView9.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "4", "Bi-Weekly", DropDownList1.Text)
            'GridView9.DataBind()

            'GridView10.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "5", "Bi-Weekly", DropDownList1.Text)
            'GridView10.DataBind()

            'GridView13.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "6", "Bi-Weekly", DropDownList1.Text)
            'GridView13.DataBind()

            'GridView15.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "7", "Bi-Weekly", DropDownList1.Text)
            'GridView15.DataBind()

        Else
            Dim sql As String = ""
            Sql = "select Book_no,Rtrim(LastName) + ', ' + Rtrim(FirstName) as Name,CkRunDt,HrlyRate,stdhrs,HrlyRate * stdhrs as checkamt,CkRunFirst,wrtypeDescr,PayFreq "
            Sql += " from vwInmate_WR_Current"
            Sql += " where PayFreq <> 115 and"
            Sql += " ((WR_Began <= @StartDate and Wr_End >= @EndDate)"
            Sql += " Or (Wr_Began > @StartDate and Wr_End >= @EndDate)"
            sql += "  or (WR_Began <= @StartDate and Wr_End > @StartDate and Wr_End <= @EndDate))"
            sql += " Order By LastName,FirstName"

            Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

            GridView11.DataSource = LoadDay(JNTS.FormatDate(DropDownList1.Text, "mm/dd/yyyy"), dt2, "11", "Bi-Weekly", DropDownList1.Text)
            GridView11.DataBind()
            Panel4.Visible = True
            Panel3.Visible = False

        End If

    End Sub
End Class
