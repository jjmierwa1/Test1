
Partial Class mySystemRates
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dt As DataTable = SystemRates.RateList
            GridView1.DataSource = dt
            GridView1.DataBind()

            Panel2.Visible = False
        End If

        hdnRateID.Visible = False
        hdnTranCode.Visible = False
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        hdnRateID.Text = GridView1.SelectedValue

        Dim sql As String = "select * from sp_xlat where xlatdbid = " & hdnRateID.Text
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        For Each x As DataRow In dt.Rows
            Label1.Text = x("Description")
            Label2.Text = x("Description")
            txtrate.Text = x("value_longtext")
            Label3.Text = x("value_longtext")
            hdnTranCode.Text = x("value_text")
        Next

        Panel2.Visible = True
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim con As New tbl_sp_xlat(hdnRateID.Text)
        con.Value_Longtext = txtrate.Text
        con.SaveChangesUpdate()

        Label3.Text = txtrate.Text

        Label4.Text = "New rate was saved and is effective for all new accounts that are added."
        Dim dt As DataTable = SystemRates.RateList
        GridView1.DataSource = dt
        GridView1.DataBind()

    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Panel2.Visible = False
        Label1.Text = ""
        Label2.Text = ""
        txtrate.Text = ""
        Label3.Text = ""
        hdnTranCode.Text = ""
        hdnRateID.Text = ""
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@PrdAmt", Label3.Text)
        nvc.Add("@TranCode", hdnTranCode.Text)

        Dim sql As String = ""
        sql += " update wrk_Inmate_PaySched set PrdAmount = @PrdAmt where TransCode = @TranCode and schdid in ("
        sql += "  select A.schdid from wrk_Inmate_PaySched A where A.TransCode = @TranCode and inmateid in ("
        sql += " select inmateid from vwInmate_WR_active"
        sql += " )"
        sql += " and A.PrdAmount <> A.TotalAmount"
        sql += " 	and A.prdstart = (select max(B.prdstart) from wrk_Inmate_PaySched B where a.inmateid = b.inmateid)"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        sql = " update wrk_Inmate_PaySched set PrdAmount = @PrdAmt where TransCode = @TranCode and schdid in ("
        sql += " select schdid from wrk_Inmate_PaySched where TransCode = @TranCode and PrdAmount <> @PrdAmt"
        sql += " and inmateid in (select inmateid from vwInmate_WR_active) and inmateid not in (select inmateid from wrk_Inmate_PaySched where TransCode = 'RB' and PrdAmount = @PrdAmt)"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Label4.Text = "Inmate rows were updated!"

    End Sub
End Class
