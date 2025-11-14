
Partial Class Reports_MemosPrint
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            lblFilterMessage.Text = "Set filter to hide messages prior to the filter date."
            lblFilterMessage.Visible = True
            Panel1.Visible = False
            hdnInmateID.Visible = False


            Dim arrestnbr As String = "0"
            arrestnbr = JNTS.URL("inmateid")
            hdnInmateID.Text = arrestnbr

            'Dim db As New DB_Work
            ' Dim con As wrk_Inmate = db.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = arrestnbr)
            Dim con As New tbl_wrk_inmate(arrestnbr)
            txtInmate.Text = con.FirstName & " " & con.LastName
            Label1.Text = con.Book_No


            Dim sql As String = "select wr_began from vwInmate_WR_Current where InmateId = " & arrestnbr
            Dim startdt As String = JNTS.QuerySelectValue(sql, "db.dsn")
            Dim startFormat As String = JNTS.FormatDate(startdt, "mm/dd/yyyy")
            txtFIlter.Text = startdt
            Label2.Text = Date.Now
        End If


    End Sub

    Protected Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", hdnInmateID.Text)
        nvc.Add("@reportdate", txtFIlter.Text)

        Dim sql As String = "select * from wrk_Inmate_Memo where InmateID = @InmateID and MemoDate >= @reportdate Order By MemoDBID Desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        RepeaterControl.DataSource = dt
        RepeaterControl.DataBind()

        lblFilterMessage.Visible = False
        Panel1.Visible = True


    End Sub
End Class
