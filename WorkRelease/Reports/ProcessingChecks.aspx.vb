
Partial Class Reports_Processing_Checks
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Label2.Text = "Report run time: " & Date.Now

            Dim sql As String = "select * from vwReceipts_WF where processstatus = 'D' order by InmateLast,InmateFirst"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

            GridView1.DataSource = dt
            GridView1.DataBind()

            Dim x As Decimal = 0

            For Each y As DataRow In dt.Rows
                x += y("CkAmt")
            Next

            Label2.Text += "<br>" & dt.Rows.Count & " checks will be imported."
            Label2.Text += "<br>Checks total $" & JNTS.FormatDecimal(x, 2, "Y")
        End If
    End Sub
End Class
