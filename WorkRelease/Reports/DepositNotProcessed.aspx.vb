
Partial Class Reports_DepositNotProcessed
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Label3.Text = "The following checks have been deposited but have not been processed."
            Dim sql As String = "select * from [vwReceipts_WF] where Processstatus in ('D')"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
            GridView1.DataSource = dt
            GridView1.DataBind()


        End If
    End Sub
End Class
