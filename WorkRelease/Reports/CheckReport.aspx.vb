
Partial Class Reports_CheckReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim batchid As String = "0"
        Try
            batchid = JNTS.URL("batchid")
        Catch ex As Exception

        End Try

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", batchid)
        Dim sql As String = "select * from vwCkFinal_AcctDetail where ProcessID = @ProcessID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        Dim cktotal As Decimal = 0
        For Each x As DataRow In dt.Rows
            cktotal += x("CkAmount")
        Next

        Label1.Text = "Total Checks: $ " & JNTS.FormatDecimal(cktotal, 2, "Y")
        Label3.Text = "Check Report<br>Processing Batch: " & batchid & "<br>Report Date: " & Date.Now & "<br>Number of checks: " & dt.Rows.Count
    End Sub
End Class
