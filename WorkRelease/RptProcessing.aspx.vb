
Partial Class RptProcessing
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            panelsoff()
            Panel1.Visible = True
            lblHdrInfo.Text = "Check Search"
        End If
    End Sub

    Sub panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
        lblMessage.Text = ""

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@ChNbr", "%" & txtCheckNbr.Text & "%")
        nvc.Add("@Inmate", "%" & txtInmate.Text & "%")
        nvc.Add("@Vendor", "%" & txtVendor.Text & "%")

        Dim sql As String = ""
        Dim Dt As DataTable
        If txtCheckNbr.Text <> "" Then
            panelsoff()
            Panel1.Visible = True
            Panel2.Visible = True
            sql = "select top 100 * from vwCkFinal_CheckDetail where checknbr like @ChNbr"
            Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            GridView2.DataSource = Dt
            GridView2.DataBind()
        ElseIf txtInmate.Text <> "" Then
            panelsoff()
            Panel1.Visible = True
            Panel3.Visible = True

            sql = "select * from wrk_Inmate where Book_No like @Inmate or FirstName like @Inmate or LastName like @Inmate"
            Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            GridView1.DataSource = Dt
            GridView1.DataBind()

            'From here select a list of checks issued to the inmate.

        ElseIf txtVendor.Text <> "" Then
            panelsoff()
            Panel1.Visible = True
            Panel5.Visible = True

            sql = "Select * from wrk_Account where AcctName like @Vendor or AcctName like @Vendor"
            Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            GridView3.DataSource = Dt
            GridView3.DataBind()
        Else
            panelsoff()
            Panel1.Visible = True
            Panel2.Visible = True
            sql = "select top 100 * from vwCkFinal_CheckDetail order by checknbr Desc"
            Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            GridView2.DataSource = Dt
            GridView2.DataBind()

        End If
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim myVar As String = GridView1.SelectedValue
        Dim nvc As New NameValueCollection
        nvc.Add("@myVar", myVar)

        Dim sql As String = ""
        Dim Dt As DataTable
        sql = "select * from vwCkFinal_CheckDetail where InmateID = @myVar order by checknbr"
        Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView2.DataSource = Dt
        GridView2.DataBind()
        panelsoff()
        Panel1.Visible = True
        Panel2.Visible = True
    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        'Get check details
        Dim myVar As Integer = GridView2.SelectedValue
        Dim nvc As New NameValueCollection
        nvc.Add("@myVar", myVar)

        Dim sql As String = ""
        Dim Dt As DataTable
        sql = "select * from vwCkFinal_CheckDetail where checknbr = @myVar"
        Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView4.DataSource = Dt
        GridView4.DataBind()
        panelsoff()
        Panel1.Visible = True
        Panel6.Visible = True

        Dim grandtotal As Decimal = 0
        For Each x As DataRow In Dt.Rows
            grandtotal += x("InmatePayAmt")
        Next
        Label1.Text = JNTS.FormatDecimal(grandtotal, 2, "Y")

        ' Dim db As New DB_Work
        ' Dim con As vwCkFinal_CheckDetail = db.vwCkFinal_CheckDetail.FirstOrDefault(Function(m) m.CheckNbr = myVar)
        Dim con As New vw_vwCkFinal_CheckDetail(myVar)
        lblCkAmt.Text = con.CkAmount
        lblCkNbr.Text = con.CheckNbr
        lblVendor.Text = con.VendorName

    End Sub

    Protected Sub GridView3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView3.SelectedIndexChanged
        Dim myVar As String = GridView3.SelectedValue
        Dim nvc As New NameValueCollection
        nvc.Add("@myVar", myVar)

        Dim sql As String = ""
        Dim Dt As DataTable
        sql = "select Distinct CheckNbr,VendorName,AcctID,CkDate,CkAmount from vwCkFinal_CheckDetail where VendorAcctID = @myVar order by checknbr desc"
        Dt = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView2.DataSource = Dt
        GridView2.DataBind()

        panelsoff()
        Panel1.Visible = True
        Panel2.Visible = True
    End Sub

    Protected Sub GridView4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView4.SelectedIndexChanged

    End Sub
End Class
