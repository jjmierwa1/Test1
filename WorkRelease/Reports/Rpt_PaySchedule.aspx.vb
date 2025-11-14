
Partial Class Reports_Rpt_PaySchedule
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim inmateid = "0"
            Dim wrid = "0"

            Try
                inmateid = JNTS.URL("inmateid")
                wrid = JNTS.URL("wrid")
            Catch ex As Exception

            End Try

            Dim nvc As New NameValueCollection
            nvc.Add("@InmateID", inmateid)
            nvc.Add("@wrid", wrid)
            Dim sql As String = "Select * from vwPaySchedule_Balances where inmateid = @inmateid and wrid = @wrid"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            GridView1.DataSource = dt
            GridView1.DataBind()


        End If
    End Sub

    'Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Dim l As LinkButton = TryCast(e.Row.Controls(0).Controls(0), LinkButton)
    '        l.Text = DataBinder.Eval(e.Row.DataItem, "Acct_ID").ToString()
    '    End If
    'End Sub
End Class
