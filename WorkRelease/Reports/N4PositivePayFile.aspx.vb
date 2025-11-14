
Partial Class Reports_N4PositivePayFile
    Inherits System.Web.UI.Page

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim fileloca As String = "\\wh-inforproc01\PosPay_Incoming\"
        WrkRelFunctions.N4CreateFile("8155", fileloca)
        WrkRelFunctions.CreatePositivePayFile("8155", fileloca)

    End Sub

   

End Class
