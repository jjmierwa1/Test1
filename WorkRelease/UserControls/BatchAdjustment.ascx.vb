
Partial Class UserControls_BatchAdjustment
    Inherits System.Web.UI.UserControl

    Public Event IWasSaved()
    Public Event IReturned()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property myBatchID() As String
        Get
            Return hdnBatchId.Text
        End Get
        Set(ByVal value As String)
            hdnBatchId.Text = value

            Panelsoff()
            Panel1.Visible = True
            Panel2.Visible = True

            txtTransCode.DataSource = SysFunctions.TransCodeDD
            txtTransCode.DataBind()

            LoadAdjustments(hdnBatchId.Text)
            Resetvalues()

        End Set
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        'If Not IsPostBack Then
        '    hdnBatchId.Text = "7767"
        '    Panelsoff()
        '    Panel1.Visible = True
        '    Panel2.Visible = True

        '    txtTransCode.DataSource = SysFunctions.TransCodeDD
        '    txtTransCode.DataBind()

        '    Try
        '        hdnBatchId.Text = JNTS.URL("ProcessID")
        '    Catch ex As Exception

        '    End Try


        '    LoadAdjustments(hdnBatchId.Text)
        '    Resetvalues()

        'End If
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtBookNbr.Text & "%")
        Dim dt As DataTable = JNTS.QueryDataTable("select * from vwInmate_Hdr where Book_no like @Search or LastName like @Search or FirstName like @Search", "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        PanelsOff()
        Panel1.Visible = True
        Panel2DisplayGrid.Visible = True




    End Sub

    Sub LoadAdjustments(ByVal ProcessID As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim sql As String = "select A.CkprocDBID,A.ProcessID,A.Trans_Code,A.Payamt,A.Acct_ID,B.Book_No,B.FirstName,B.lastname,C.AcctName"
        sql += " from wrk_CKProcess_Temp1 A,wrk_Inmate B,wrk_Account C"
        sql += " where A.Trans_Type = 'E' and ProcessStatus = 'Z'"
        sql += " and A.InmateID = B.InmateID"
        sql += " and A.Acct_id = c.AcctDBID"
        sql += " and A.ProcessID = @ProcessID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView4.DataSource = dt
        GridView4.DataBind()


        If dt.Rows.Count > 0 Then
            Label4.Text = "Current batch adjustments."
        Else
            Label4.Text = "No adjustments were found."
        End If
    End Sub

    Sub Panelsoff()
        Panel1.Visible = False
        Panel2DisplayGrid.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel1hiddenvalues.Visible = False
        Panel2.Visible = False
        Panel5AdjustmentList.Visible = True

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtSearch.Text & "%")

        Dim sql As String = "select top 500 * from vwAccount where acctname not in ('') and  "

        If rbnsearch.Text = "A" Then
            sql += " ACCT_ID like @SEARCH"
        ElseIf rbnsearch.Text = "D" Then
            sql += " ACCTNAME like @SEARCH"
        Else
            sql += "(ACCT_ID like @SEARCH OR ACCTNAME like @SEARCH)"
        End If

        sql += " order by Acct_ID"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView2.DataSource = dt
        GridView2.DataBind()

        If dt.Rows.Count = 0 Then
            Label2.Text = "No records were found."
            GridView2.Visible = False
            Label2.Visible = True
        Else
            GridView2.Visible = True
            Label2.Visible = False
        End If

    End Sub

    Protected Sub lnkFindAcct_Click(sender As Object, e As EventArgs) Handles lnkFindAcct.Click
        Panelsoff()
        Panel4.Visible = True
        txtSearch.Text = ""
        Dim dt As DataTable = JNTS.QueryDataTable("select * from wrk_inmate where 1 = 2", "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()
    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        hdnAcctID.Text = GridView2.SelectedValue
        Dim rowid As Integer = Integer.Parse(hdnAcctID.Text)
        ' Dim con As wrk_Account = DB.wrk_Account.First(Function(m) m.AcctDBID = rowid)
        Dim con As New tbl_wrk_Account(rowid)
        lblAcctDescr.Text = con.Acct_ID & " - " & con.AcctName
        PanelsOff()
        Panel3.Visible = True

    End Sub



    Protected Sub btnAddTrans_Click(sender As Object, e As EventArgs) Handles btnAddTrans.Click
        lblmessage.Text = ""

        If txtTransCode.Text = "BH" And hdnAcctID.Text <> "8825" Then
            lblmessage.Text = "The account needs to be Clearing for BH and SD"
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        If txtTransCode.Text = "" Then
            lblmessage.Text = "A Transcode is required"
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        If txtTransCode.Text = "C" Then
            lblmessage.Text = "Cash cannot be changed thru this process."
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        If hdnAcctID.Text = "0" Then

            ' lblmessage.Text = "An Accout is required"
            lblmessage.Text += "ddd" & txtTransCode.Text
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        If JNTS.ValidateIsNumeric(txtNewAmt.Text) = "0" Then
            lblmessage.Text = "A valid pay amout is required."
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        'http://stackoverflow.com/questions/5189593/disable-asp-net-button-after-click-to-prevent-double-clicking
        btnAddTrans.Enabled = False 'Turn the button off so there is not double posting.

        Dim tempID As String = hdnInmateId.Text
        ' Dim db As New DB_Work
        If hdnRowID.Text = "0" Then

            Dim con As New tbl_wrk_CKProcess_Temp1
            con.Trans_Code = txtTransCode.Text
            con.payamt = txtNewAmt.Text
            con.Acct_id = hdnAcctID.Text
            con.Trans_Note = txtMEMO.Text

            con.SeqNbr = "0"
            con.ProcessID = hdnBatchId.Text
            con.Schdid = "0" 'This cannot be tied to any prescheduled transaction.
            con.InmateID = tempID
            con.Trans_Amt = "0" 'This is an unscheduled transaction.
            con.ProcessStatus = "Z" 'This would be an adjustment
            con.Trans_Type = "E" 'Cannot add cash or check thru this process.
            con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
            con.ProcessDT = Date.Now
            con.Case_No = txtCaseNbr.Text
            hdnRowID.Text = con.SaveChangesInsert()
            Dim myLineId As String = con.CKProcDBID


            Dim con2 As New tbl_ProcessingWF_Ln
            con2.CkProcDBID = hdnRowID.Text
            con2.EffDate = Date.Now
            con2.InmateID = tempID
            con2.ProcessID = hdnBatchId.Text
            If ckPayStatus.Text = "O" Then
                con2.Status = "O"
            Else
                con2.Status = "Z"
            End If

            con2.SaveChangesInsert()





        Else
            Dim con As New tbl_wrk_CKProcess_Temp1(hdnRowID.Text)
            con.Trans_Code = txtTransCode.Text
            con.payamt = txtNewAmt.Text
            con.Acct_id = hdnAcctID.Text
            con.Trans_Note = txtMEMO.Text
            con.Case_No = txtCaseNbr.Text
            con.SaveChangesUpdate()


            Dim con2 As New tbl_ProcessingWF_Ln
            con2.CkProcDBID = hdnRowID.Text
            con2.EffDate = Date.Now
            con2.InmateID = tempID
            con2.ProcessID = hdnBatchId.Text
            If ckPayStatus.Text = "O" Then
                con2.Status = "O"
            Else
                con2.Status = "Z"
            End If

            con2.SaveChangesInsert()

        End If

        RegisterTransaction(tempID, txtTransCode.Text, hdnAcctID.Text, txtNewAmt.Text) 'Put a transaction unders scheduled charges so the balances can be kept.

        RaiseEvent IWasSaved()


        ' wrkAudit("wrk_CKProcess_Temp1", myLineId, "AddTrans", "0", txtNewAmt.Text)

        lblmessage.Text = "Saved!"
        lblmessage.CssClass = "SaveConfirmBlue"
        btnAddTrans.Visible = True

        'Update the transaction Type for contra accounts to A.  By default they go in as an expense. This fixes that problem.
        Dim Sql As String = "update wrk_CKProcess_Temp1 set Trans_Type = 'A' where Trans_Code in (select trancode from vwTransCodes where TYPE = 'A') "
        Sql += " and Trans_Type not in ('A')"
        JNTS.QueryExec(Sql, "db.dsn")

        LoadAdjustments(hdnBatchId.Text)

        Panel3.Visible = False
        Resetvalues()


        btnAddTrans.Enabled = True 'Reactivate the button.  
        ' RaiseEvent IWasSaved()

    End Sub


    Sub RegisterTransaction(ByVal Inmateid As String, ByVal TransCode As String, ByVal AcctID As String, ByVal PayAmt As String)
        Dim con As New tbl_wrk_Inmate_WR(Inmateid, "Y")
        Dim wrid As String = con.WRID 'Get the last row for the period the inmate was visiting.

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", Inmateid)
        nvc.Add("@wrid", wrid)
        nvc.Add("@TransCode", TransCode)
        nvc.Add("@AcctID", AcctID)
        Dim sql As String = "select * from wrk_Inmate_PaySched where inmateid = @InmateID and wrid = @wrid and TransCode = @TransCode and acctid = @AcctID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        If dt.Rows.Count = 0 Then
            Dim con2 As New tbl_wrk_Inmate_PaySched
            con2.AcctID = AcctID
            con2.CalendarID = "0"
            con2.Comments = "Added to track adjustments."
            con2.CourtID = ""
            con2.EffDate = Date.Now
            con2.InmateID = Inmateid
            con2.PrdEnd = JNTS.FormatDate(con.WR_End, "mm/dd/yyyy")
            con2.PrdStart = JNTS.FormatDate(con.WR_Began, "mm/dd/yyyy")
            ' con.SchdID = 999
            con2.Sequence = "99"
            con2.TotalAmount = PayAmt
            con2.PrdAmount = PayAmt
            con2.TransCode = TransCode

            con2.Updtby = JNTS.CookieGetValue("WrkLogID")
            con2.WRID = wrid
            con2.SaveChangesInsert()
        End If

    End Sub



    Sub Resetvalues()
        txtNewAmt.Text = "0"
        hdnAcctID.Text = ""
        lblAcctDescr.Text = ""
        btnAddTrans.Visible = True
        hdnRowID.Text = "0"

    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        hdnInmateId.Text = GridView1.SelectedValue
        Panelsoff()
        Panel3.Visible = True

        Dim con As New tbl_wrk_inmate(hdnInmateId.Text)


        Label3.Text = "Name: " & con.FirstName & " " & con.LastName & "<br>"
        Label3.Text += "Book No: " & con.Book_No & "<br>"


    End Sub



    Public Shared Function AdjustList(ByVal ProcessID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "Select A.InmateID,A.Book_No,A.FirstName,A.LastName"
        sql += " ,B.CkProcDBID,B.ProcessID,B.Trans_Code,B.Trans_Note,B.ProcessStatus,B.payamt"
        sql += " ,C.AcctName,D.TransCodeDescr"
        sql += " from wrk_inmate A,wrk_CKProcess_Temp1 B,wrk_Account C,vwTransCodes D"
        sql += "  where a.InmateID = B.InmateID"
        sql += " and B.Acct_id = C.AcctDBID"
        sql += " and b.Trans_Code = D.Trancode"
        'sql += " and B.CkProcDBID = 2012"
        sql += " and B.ProcessID = @ProcessID"
        sql += " and b.ProcessStatus = 'Z'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Return dt
    End Function

    Protected Sub GridView4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView4.SelectedIndexChanged
        Resetvalues()
        Panel3.visible = True
        hdnRowID.Text = GridView4.SelectedValue
        lblmessage.text = ""

        Dim con As New vw_vwCkProcessing_Ln_WFStatus(GridView4.SelectedValue)
        txtMEMO.Text = con.Trans_Note
        txtNewAmt.Text = con.payamt
        txtTransCode.Text = con.Trans_Code
        hdnAcctID.Text = con.Acct_id
        lblAcctDescr.Text = con.acctnbr & " - " & con.AcctName
        If con.WFStatus = "O" Then
            ckPayStatus.Text = "O"
        ElseIf con.WFStatus = "X" Then
            ckPayStatus.Text = "X"
        End If
        hdnInmateId.Text = con.InmateID

        Dim con2 As New tbl_wrk_inmate(con.InmateID)


        Label3.Text = "Name: " & con2.FirstName & " " & con2.LastName & "<br>"
        Label3.Text += "Book No: " & con2.Book_No & "<br>"

    End Sub

    Protected Sub lnkreturnacct_Click(sender As Object, e As EventArgs) Handles lnkreturnacct.Click
        Panel3.Visible = True
        Panel4.Visible = False
    End Sub

    Protected Sub btnCancelTrans_Click(sender As Object, e As EventArgs) Handles btnCancelTrans.Click
        Resetvalues()
        Panel3.Visible = False
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click

        RaiseEvent IReturned()

    End Sub
End Class
