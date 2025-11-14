
Partial Class CheckReceipt
    Inherits System.Web.UI.Page

    Sub panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False

    End Sub
    Protected Sub UCEventHandler2() Handles Search1.IWasClicked
        Dim InmateId = Search1.myInmateBook
        panelsoff()
        Panel2.Visible = True
        CkReceipt1.myInmateBook = InmateId


    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            panelsoff()
            Panel1.Visible = True

        End If
    End Sub
End Class
