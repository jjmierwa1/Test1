
Partial Class PayCalendar
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadDropDown()

            Dim DefaultCalendar As String = "115"
            txtPayCalendar.Text = DefaultCalendar
            LoadGrid(DefaultCalendar)

            Panelsoff()
            Panel2.Visible = True
        End If
    End Sub

    Sub LoadDropDown()
        Dim sql As String = "select * from vwPayFrequency Order By OrderByNbr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        txtPayCalendar.DataSource = dt
        txtPayCalendar.DataBind()



    End Sub

    Sub LoadGrid(ByVal CalendarID As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@Calendarid", CalendarID)

        Dim SelectDate As DateTime = JNTS.DateAdd(Date.Now, "days", -30)
        nvc.Add("@SelectDate", SelectDate)

        Dim sql As String = "select * from vwPayCalendar where Calendarid = @Calendarid and ProcessDate > @SelectDate Order By ProcessDate"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()




    End Sub

    Sub Panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False

    End Sub

    Protected Sub txtPayCalendar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtPayCalendar.SelectedIndexChanged
        LoadGrid(txtPayCalendar.Text)

    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panelsoff()
        Panel1.Visible = True

        Dim enddate As DateTime = JNTS.DateAdd(Date.Now, "days", 365)
        txtEndDate.Text = JNTS.FormatDate(enddate, "mm/dd/yyyy")

       




    End Sub

    Public Shared Function NextFriday() As String
        Dim CheckDayofWeek As Integer = JNTS.DateEval(Date.Now, "dayofweek")
        Dim CkNbrDays As Integer = 0

        If CheckDayofWeek <= 5 Then
            CkNbrDays = 5 - CheckDayofWeek
        ElseIf CheckDayofWeek = 6 Then
            CkNbrDays = 7
        Else
            CkNbrDays = 6
        End If

        Dim CheckFriday As DateTime = JNTS.DateAdd(Date.Now, "days", CkNbrDays) 'returns the friday of first check.
        Dim thenextFriday As String = JNTS.FormatDate(CheckFriday, "mm/dd/yyyy")

        Return thenextFriday
    End Function


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim enddate As DateTime = txtEndDate.Text

        Dim nvc As New NameValueCollection
        nvc.Add("@Calendarid", txtPayCalendar.Text)
        Dim sql As String = "select * from vwPayCalendar where Calendarid = @Calendarid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim NbrDays As Integer = 0
        For Each x As DataRow In dt.Rows
            NbrDays = x("NbrDays")
        Next


        sql = "select * from wrk_paycalendar where payid = (select max(Payid) from wrk_PayCalendar where CalendarID = @Calendarid)"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim StartDate As DateTime = Date.Now

        If dt2.Rows.Count = "0" Then
            StartDate = NextFriday()
        Else
            For Each x As DataRow In dt2.Rows
                StartDate = x("ProcessDate")
            Next
        End If


        enddate = txtEndDate.Text
        Dim currentdate As DateTime = Date.Now

        Dim runnbrdays As Integer = JNTS.DateDiff(currentdate, enddate, "days")

        ' Label1.Text = "Start" & StartDate

       
        For value As Integer = 0 To runnbrdays
            ' Exit condition if the value is three.
            StartDate = JNTS.DateAdd(StartDate, "days", NbrDays)

            nvc.Clear()
            nvc.Add("@ProcessDt", StartDate)
            nvc.Add("@Calendarid", txtPayCalendar.Text)

            If StartDate < enddate Then
                ' Label1.Text += StartDate & "<br>"

                sql = "Insert into wrk_PayCalendar(CalendarID,ProcessDate,Status)"
                sql += " values(@Calendarid,@ProcessDt,'P')"
                JNTS.QueryExec(sql, "db.dsn", nvc)
            Else
                Exit For
            End If

          
        Next


        LoadGrid(txtPayCalendar.Text)

        Panelsoff()
        Panel2.Visible = True


    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim nvc As New NameValueCollection
        nvc.Add("@Calendarid", GridView1.SelectedValue)
        Dim sql As String = ""
        sql = "Update wrk_paycalendar set status = 'C' where payid = @Calendarid"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        LoadGrid(txtPayCalendar.Text)

        Panelsoff()
        Panel2.Visible = True

    End Sub
End Class
