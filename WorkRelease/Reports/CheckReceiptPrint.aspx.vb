
Partial Class Reports_CheckReceiptPrint
    Inherits System.Web.UI.Page
    Public Event IWasSaved()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Sub LoadValues()
        Dim ReceiptID As Integer = JNTS.URL("db")
        Dim InmateID As Integer = JNTS.URL("book")


        Dim con As New vw_vwReceipts(ReceiptID, InmateID)
        lblPrintDt.Text = Date.Now

        ProgramName2.Text = con.WRType
        lblProgram.Text = con.WRType
        ' lblCheckDt.Text = JNTS.FormatDate(con.CheckDate, "mm/dd/yyyy")
        lblchkAmt.Text = JNTS.FormatDecimal(con.CkAmt, 2, "Y")
        txtCheckNbr.Text = con.CkNbr
        txtCheckVendor.Text = con.CkVendor

        lblReceiptnbr.Text = JNTS.FormatPadDigits(con.InmateReceiptID, "5")
        lblNote.Text = con.Notes
        ' lblReference.Text = con.ReferenceInfo
        If con.ReferenceInfo = "C" Then
            lblReference.Text = "Cash or Check"
        Else
            lblReference.Text = "Security Deposit"
        End If

        lblArrestnbr.Text = con.Book_No
        lblName.Text = con.FirstName & " " & con.LastName

        lblAmt2.Text = JNTS.FormatDecimal(con.CkAmt, 2, "Y")
        lblArNbr2.Text = con.Book_No
        lbllCkNbr2.Text = con.CkNbr
        lblName2.Text = con.FirstName & " " & con.LastName
        lblNote2.Text = con.Notes
        lblPrintdt2.Text = Date.Now
        lblReceipt2.Text = JNTS.FormatPadDigits(con.InmateReceiptID, "5")
        If con.ReferenceInfo = "C" Then
            lblTrans2.Text = "Cash or Check"
        Else
            lblTrans2.Text = "Security Deposit"
        End If

        lblVendor2.Text = con.CkVendor

        'con.OfficerFirst & " " & con.OfficerLast Change made 8/13/2015 Claudia said it was a security risk.
        lblReceivedBY2.Text = con.OfficerLast
        lblReceivedBY.Text = con.OfficerLast

        lblCheckDt.Text = JNTS.FormatDate(con.CheckDate, "mm/dd/yyyy")
        lblCheckDt2.Text = JNTS.FormatDate(con.CheckDate, "mm/dd/yyyy")

        

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadValues()
    End Sub
End Class
