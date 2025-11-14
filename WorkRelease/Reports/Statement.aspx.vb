
Partial Class Reports_Statement
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Panel1Hidden.Visible = False

        If Not IsPostBack Then

            hdnInmateID.Text = ""


            Try
                hdnInmateID.Text = JNTS.URL("inmateid")
                hdnProcessID.Text = JNTS.URL("processid")
            Catch ex As Exception

            End Try


            Dim x As New tbl_wrk_inmate(hdnInmateID.Text)
            Label2.Text = Trim(x.FirstName) & " " & x.LastName
            Label3.Text = x.Book_No



            Dim nvc As New NameValueCollection
            nvc.Add("@Inmateid", hdnInmateID.Text)


            Dim sql As String = "SELECT	min(ckdate) as minDate,max(ckdate) as maxDate"
            sql += " FROM VWCKFINAL_INMATEDETAIL"
            sql += " WHERE	INMATEID = @INMATEID"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            Dim startDate As String = ""
            Dim EndDate As String = ""

            For Each y As DataRow In dt.Rows
                startDate = y("minDate")
                EndDate = y("maxDate")
            Next

            LoadGrid(hdnInmateID.Text, startDate, EndDate)

            Panel2.Visible = False
            Panel1.Visible = True

        End If
    End Sub

    Sub LoadGrid(ByVal Inmateid As String, ByVal Startdate As String, ByVal EndDate As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@Inmateid", Inmateid)
        nvc.Add("@Startdate", Startdate)
        nvc.Add("@EndDate", EndDate)

        Dim sql As String = "SELECT	*"
        sql += " FROM VWRUNCTNL_PROCESSING"
        sql += " where ProcessID in"
        sql += " (select distinct ProcessID"
        sql += " FROM VWCKFINAL_INMATEDETAIL"
        sql += " WHERE	INMATEID = @INMATEID"
        sql += " AND	CKDATE BETWEEN @STARTDATE"
        sql += " AND	@ENDDATE)"
        sql += " ORDER BY	PROCESSID DESC"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Panelsoff()

        If dt.Rows.Count > 0 Then
            Panel3.Visible = True

        Else
            Panel1.Visible = True
            txtStartDate.Text = JNTS.FormatDate(Startdate, "mm/dd/yyyy")
            txtEndDate.Text = JNTS.FormatDate(EndDate, "mm/dd/yyyy")
        End If


        GridView2.DataSource = dt
        GridView2.DataBind()


    End Sub

    Sub Panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel1Hidden.Visible = False
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Panel1.Visible = False
        Panel3.Visible = False
        Panel2.Visible = True
        Panel1Hidden.Visible = False

        lblMessage.Text = ""

        If IsDate(txtStartDate.Text) = False Then
            lblMessage.Text = "The start date is not valid."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Panel1.Visible = True
            Exit Sub
        End If

        If IsDate(txtEndDate.Text) = False Then
            lblMessage.Text = "The end date is not valid."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Panel1.Visible = True
            Exit Sub
        End If


        If JNTS.FormatDate(txtEndDate.Text, "yyyymmdd") <= JNTS.FormatDate(txtStartDate.Text, "yyyymmdd") Then
            lblMessage.Text = "The end date is before the start date."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Panel1.Visible = True
            Exit Sub
        End If

        Dim myInmateID As String = "0"
        Dim BatchId As String = "0"


        Try
            myInmateID = hdnInmateID.Text
            BatchId = "0"
        Catch ex As Exception

        End Try

        Dim startdate As DateTime = "12/01/2001"
        Dim enddate As DateTime = "12/30/2001"
        startdate = txtStartDate.Text
        enddate = txtEndDate.Text

        myInmateID = hdnInmateID.Text
        Statement1.StartDate = startdate
        Statement1.EndDate = enddate

        Statement1.InmateID = JNTS.FormatPadDigits(myInmateID, "5")
        Statement1.ProcessID = "0"

        'Dim nvc As New NameValueCollection
        'nvc.Add("@ProcessID", BatchId)
        'Dim sql As String = ""

        'If BatchId <> "0" Then
        '    sql = "select Distinct InmateID from VWCKFINAL_INMATEDETAIL where processid = @ProcessID"
        'End If


        ' Dim dt As DataTable = JNTS.QueryDataTable(sql, "Db.dsn", nvc)

        'For Each y As DataRow In dt.Rows


        'Next


    End Sub




    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Dim myInmateID As String = "0"
        Dim BatchId As String = "0"


        Try
            myInmateID = hdnInmateID.Text
            BatchId = GridView2.SelectedValue
        Catch ex As Exception

        End Try

        Dim startdate As DateTime = "12/01/2001"
        Dim enddate As DateTime = "12/30/2001"
        If BatchId <> "0" Then
            Dim x As New vw_VWRUNCTNL_PROCESSING(BatchId)
            startdate = x.startdate
            enddate = x.EndDate
        End If

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", BatchId)
        nvc.Add("@InmateID", hdnInmateID.Text)
        Dim sql As String = ""

        If BatchId <> "0" Then
            sql = "select Distinct InmateID from VWCKFINAL_INMATEDETAIL where processid = @ProcessID and inmateid = @InmateID"
        End If


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Db.dsn", nvc)

        For Each y As DataRow In dt.Rows
            myInmateID = hdnInmateID.Text
            Statement1.StartDate = startdate
            Statement1.EndDate = enddate

            Statement1.InmateID = JNTS.FormatPadDigits(myInmateID, "5")
            Statement1.ProcessID = BatchId

        Next


        Panel3.Visible = False
        Panel1.Visible = False
        Panel2.Visible = True
        Panel1Hidden.Visible = False

    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panel3.Visible = True
        Panel1.Visible = True
        Panel2.Visible = False
        Panel1Hidden.Visible = False


    End Sub
End Class
