
Partial Class MasterLoginPage
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("PageName") = "" Then
            Session("PageName") = "Work Release"
        End If
        'lblCurYear.Text = JNTS.FormatDate(Date.Now, "yyyy")
        Image1.ImageUrl = "~\usercontrols\appheader.aspx"

    End Sub
End Class

