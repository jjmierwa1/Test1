
Partial Class Rpt_Memos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            txtRptDate.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        End If
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Response.Redirect("rpt_inmatememos.aspx?effdate=" & txtRptDate.Text)
    End Sub

End Class
