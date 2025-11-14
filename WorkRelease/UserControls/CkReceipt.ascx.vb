
Partial Class UserControls_CkReciept
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Dim DBID As String = "0"
    '  Dim DB As New DB_Work

    Public Property myInmateBook() As String
        Get
            Return hdnBookID.Text
        End Get
        Set(ByVal value As String)
            hdnBookID.Text = value

            ' Dim con As vwInmate_Hdr = DB.vwInmate_Hdr.First(Function(m) m.InmateID = value)
            Dim con As New vw_vwInmate_Hdr(value)
            lblAccount.Text = ""
            lblAccount.Text += "Arrest No: " & con.Book_No & "<br>"
            lblAccount.Text += "Name: " & con.FirstName & " " & con.LastName & "<br>"
            ' txtCheckDt.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
            lblReceipt.Text = "New"
            ' lblToday.Text = Date.Now
            lblToday2.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")

            If JNTS.ADNetworkID = "" Then
                lblAddby.Text = JNTS.CookieGetValue("WrkLogID")
            Else
                lblAddby.Text = JNTS.ADNetworkID
            End If

            txtReference.DataSource = WrkRelFunctions.CheckDepositTransCode
            txtReference.DataBind()

        End Set
    End Property

    Public Property myPrintReceipt() As String
        Get
            Return hdnReceiptID.Text
        End Get
        Set(ByVal value As String)
            hdnReceiptID.Text = value

        End Set
    End Property

    Public Property myPrintID() As String
        Get
            Return hdnPrint.Text
        End Get
        Set(ByVal value As String)
            hdnPrint.Text = value
        End Set
    End Property

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblckError.Text = ""
        lblMOError.Text = ""
        lblChkVendorError.Text = ""

        If JNTS.ValidateIsNumeric(txtCheckAmt.Text) = False Then
            lblckError.Text = "The amount is not a valid number."
            lblckError.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        'If txtCheckNbr.Text = "" Then
        '    lblMOError.Text = "The number on the check is required."
        '    lblMOError.CssClass = "ErrorConfirmMaroon"
        '    Exit Sub
        'End If

        'If txtCheckVendor.Text = "" Then
        '    lblChkVendorError.Text = "The vendor that issued the check is required."
        '    lblChkVendorError.CssClass = "ErrorConfirmMaroon"
        '    Exit Sub
        'End If

        ' Dim con2 As sp_Xlat = DB.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "LastReceiptNbr")
        Dim con2 As New tbl_sp_xlat("SysDefaults", "LastReceiptNbr")
        Dim receiptnbr As Integer = con2.Value_Integer + 1
        con2.Value_Integer = receiptnbr
        con2.SaveChangesUpdate()

        '  Dim con As New wrk_Receipts
        ' con.CheckDate = txtCheckDt.Text
        Dim con As New tbl_wrk_Receipts
        con.CkAmt = txtCheckAmt.Text
        con.CkNbr = txtCheckNbr.Text
        con.CkVendor = txtCheckVendor.Text
        con.InmateID = hdnBookID.Text
        con.InmateReceiptID = receiptnbr
        con.Notes = txtNote.Text
        con.ReferenceInfo = txtReference.Text
        ' con.CheckDate = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")  Go back to this after testing.
        con.CheckDate = JNTS.FormatDate(lblToday2.Text, "mm/dd/yyyy")


        Dim nvc As New NameValueCollection
        nvc.Add("@Inmateid", hdnBookID.Text)
        Dim sql As String = "update wrk_inmate_wr set CkRunLast = GETDATE() "
        sql += " where wr_began = (select MAX(wr_began) from wrk_inmate_wr where InmateID = @Inmateid) and InmateId = @Inmateid"
        JNTS.QueryExec(sql, "db.dsn", nvc)



        Dim receiptid As String = con.SaveChangesInsert()
        hdnReceiptID.Text = receiptid

        Dim con3 As New tbl_wrk_Receipt_WF
        con3.EffDate = Date.Now
        con3.InmateID = hdnBookID.Text
        con3.ProcessID = "0"
        'Workflow steps R = received from inmate, D=Check Deposited, N = Select and being processed with Check Run Popluate, C=Processed with Check run and Complete, F=Final Posting after processing, X = Check is cancelled. 
        con3.ProcessStatus = "R"
        con3.RecptID = receiptid
        con3.UpdtBy = JNTS.CookieGetValue("WrkDBID")
        con3.SaveChangesInsert()

        Dim con4 As New tbl_wrk_inmate(hdnBookID.Text)
        Dim myName As String = con4.Book_No & " - " & Trim(con4.FirstName) & " " & Trim(con4.LastName) & " $" & txtCheckAmt.Text

        Panel1.Visible = False
        Panel2.Visible = True
        Label1.Text = myName & "<br>Receipt number " & JNTS.FormatPadDigits(receiptnbr, "5") & " was saved."
        Label1.CssClass = "SaveConfirmBlue"
        HyperLink1.NavigateUrl = "javascript:_OpenMemo('Reports/CheckReceiptPrint.aspx?db=" & hdnReceiptID.Text & "&book=" & hdnBookID.Text & "')"

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Panel1hdnValues.Visible = False
            Panel1.Visible = True
            Panel2.Visible = False
        End If
    End Sub

   
    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Response.Redirect("CheckReceipt.aspx")
    End Sub

    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        Response.Redirect("CheckReceipt.aspx")
    End Sub

    
    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Response.Redirect("CheckReceipt.aspx")
    End Sub
End Class
