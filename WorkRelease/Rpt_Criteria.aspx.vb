
Partial Class Rpt_Criteria
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim reportdate As DateTime = JNTS.DateAdd(Date.Now, "months", -2)
            ' txtRptDate.Text = JNTS.FormatDate(reportdate, "mm/dd/yyyy")

            LoadGrid()

        End If
    End Sub

    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    ' Response.Redirect("rpt_inmatememos.aspx?effdate=" & txtRptDate.Text)

    'End Sub

    Sub LoadGrid()
        Dim sql As String = "select * from vwRunCtnl_Processing order by Processid desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()


    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Dim processid As String = GridView2.SelectedValue
        Dim Inmateid As String = "0"
        If TextBox1.Text = "" Then

        Else
            Inmateid = TextBox1.Text
        End If

        Response.Redirect("rpt_InmateStatement.aspx?processid=" & processid & "&inmateid=" & Inmateid)
    End Sub
End Class


