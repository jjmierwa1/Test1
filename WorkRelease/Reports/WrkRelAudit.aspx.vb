
Partial Class Reports_WrkRelAudit
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim Inmateid As String = "0"
        Inmateid = JNTS.URL("inmateid")

        Dim sql As String = "select * from vwInmate_WR_Audit where Inmateid = " & Inmateid
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView1.DataSource = dt
        GridView1.DataBind()

        ' Dim db As New DB_Work
        ' Dim con As wrk_Inmate = db.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = Inmateid)
        Dim con As New tbl_wrk_inmate(Inmateid)
        txtInmate.Text = con.FirstName & " " & con.LastName
        Label1.Text = con.Book_No

    End Sub
End Class
