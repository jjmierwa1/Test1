
Partial Class Rpt_Batch
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dropdown()
            Panelsoff()
            Panel1.Visible = True
        End If

    End Sub

    Sub Dropdown()
        Dim sql As String = "select Trancode,TransCodeDescr from vwTransCodes where Type = 'E' order by TransCodeDescr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        txtTransactionCode.DataSource = dt
        txtTransactionCode.DataBind()

        txtTransactionCode.Text = "RP"

        'Dim sql2 As String = "select * from vwRunCtnl_Processing order by Processid desc"
        'Dim dt2 As DataTable = JNTS.QueryDataTable(sql2, "db.dsn")
        'GridView2.DataSource = dt2
        'GridView2.DataBind()


    End Sub

    Sub Panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
    End Sub




    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        RunReport()

        GridView1.Visible = True


    End Sub

    Sub RunReport()
        Dim nvc As New NameValueCollection
        nvc.Add("@StartDate", txtStartDate.Text)
        nvc.Add("@ENdDate", txtEndDate.Text)
        nvc.Add("@ArrestNbr", "%" & TextBox1.Text)
        nvc.Add("@TransCode", txtTransactionCode.Text)

        Dim sql As String = "select CONVERT(VARCHAR(10), CkDate, 101) as CkDate,Book_no,LastName,FirstName,PayAMt,AcctNbr,AcctName,cktransdbid from vwCkFinal_InmateDetail where Ckdate >= @StartDate and Ckdate <=@EndDate and Trans_Code = @TransCode "
        If TextBox1.Text <> "" Then
            sql += " and Book_no like @ArrestNbr"

        End If
        sql += " order by AcctName,LastName,FirstName"

        Dim TotalAmt As Decimal = "0"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()


        For Each x As DataRow In dt.Rows
            TotalAmt = TotalAmt + x("PayAmt")
        Next

        Label1.Text = "Report Amount: $ " & JNTS.FormatDecimal(TotalAmt, 2, "Y")

        Panel1.Visible = False
        Panel2.Visible = True
        Label2.Text = "<br>Processing Period: " & txtStartDate.Text & " - " & txtEndDate.Text & "<br>"

        Dim Batch As String = JNTS.QuerySelectValue("select TransCodeDescr from vwTransCodes where Trancode = @TransCode", "db.dsn", nvc)

        Label2.Text += "Transcode: " & Batch & "<br>"
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panelsoff()
        Panel1.Visible = True

    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        RunReport()
        GridView1.Visible = False

    End Sub
End Class
