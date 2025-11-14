
Partial Class HTTPErrorPage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim errormsgstring As String = "None"
        Try
            errormsgstring = JNTS.URL("error")
        Catch ex As Exception

        End Try
        Label1.Text = ""
        Label1.Text += "Houston we have a problem.  You have just encountered an undocumented feature of the program. (An error)<br>"
        Label1.Text += "Using the menu please reload the page and try again.<br>"
        Label1.Text += "The error was written to a log file and the system administrator was notified of the problem.<br>"
        Label1.Text += "If the problem continues use the back arrow to get a screen shot of the data and email it to:<br><br>"

        Label1.Text += "dcree@frederickcountmd.gov - " & errormsgstring



        'Label1.Text = "You just encountered an undocumented feature.  Please reload the page you were working on and try again.<br><br>"
        'Label1.Text += "An email has been generated to the system admin to help debug the problem.<br>"
        'Label1.Text += "Hit the back arrow button and do a screen shot of the data you were inputting and send to "

    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Response.Redirect("Default2.aspx")

    End Sub
End Class
