
Partial Class UserControls_ProcessPayDetail
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property ProcessID() As String
        Get
            Return hdnBatchId.Text
        End Get
        Set(ByVal value As String)
            hdnBatchId.Text = value
        End Set
    End Property

    Public Property InmateID() As String
        Get
            Return hdnInmateId.Text
        End Get
        Set(ByVal value As String)
            hdnInmateId.Text = value
        End Set
    End Property


    Public Property myLineID() As String
        Get
            Return hdnLineID.Text
        End Get
        Set(ByVal value As String)
            hdnLineID.Text = value

            txtTransCode.DataSource = SysFunctions.TransCodeDD
            txtTransCode.DataBind()

            'Dim db As New DB_Work
            'Dim con As wrk_CKProcess_Temp1 = db.wrk_CKProcess_Temp1.FirstOrDefault(Function(m) m.CKProcDBID = myLineID)

            Dim con As New tbl_wrk_CKProcess_Temp1(myLineID)
            If con.CKProcDBID = "" Or con.CKProcDBID = "0" Then
                'txtTransCode.Text = con.Trans_Code
                txtSchedAmt.Text = "0.00"
                txtCalcAmt.Text = "0.00"
                txtNewAmt.Text = ""
                hdnAcctID.Text = "0"
                txtMEMO.Text = ""
                lblAcctDescr.Text = ""
                lblmessage.Text = ""
                txtCaseNbr.Text = ""

                PanelsOff()
                Panel1.Visible = True
                btnAddTrans.Visible = True
                btnUpdateTrans.Visible = False
            Else


                txtTransCode.Text = con.Trans_Code
                txtSchedAmt.Text = con.Trans_Amt
                txtCalcAmt.Text = con.payamt
                hdnAcctID.Text = con.Acct_id
                txtMEMO.Text = con.Trans_Note
                txtCaseNbr.Text = con.Case_No
                txtNewAmt.Text = ""

                If con.ReturnCk = "R" Then
                    ckReturnCk.Checked = True
                Else
                    ckReturnCk.Checked = False
                End If

                hdnTransCode.Text = con.Trans_Code
                hdnAccount.Text = con.Acct_id
                hdnCalcAmt.Text = con.payamt

                Dim processid As String = con.ProcessID
                Dim inmateid As String = con.InmateID

                'Dim con2 As wrk_Account = db.wrk_Account.FirstOrDefault(Function(m) m.AcctDBID = con.Acct_id)

                Dim con2 As New tbl_wrk_Account(hdnAcctID.Text)
                lblAcctDescr.Text = con2.AcctName

                Dim nvc As New NameValueCollection
                nvc.Add("@ProcessID", processid)
                nvc.Add("@inmateid", inmateid)
                nvc.Add("@Lineid", value)
                Dim sql As String = "select Status from vwProcessingWF_Status where ProcessID = @ProcessID and InmateID = @inmateid and CkProcDBID = @Lineid"
                Dim myStatus As String = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

                If myStatus = "O" Then
                    ckPayStatus.Text = myStatus
                ElseIf myStatus = "X" Then
                    ckPayStatus.Text = myStatus
                End If

                PanelsOff()
                Panel1.Visible = True
                btnAddTrans.Visible = False

                If con.Trans_Code = "C" Then
                    'Added per tammy may on 10/20/2020
                    btnUpdateTrans.Visible = False
                Else
                    btnUpdateTrans.Visible = True
                End If

            End If

        End Set
    End Property

    Sub PanelsOff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel3hiddenvalues.Visible = False
        hdnAcctID.Visible = False

    End Sub

    Protected Sub lnkAddNew_Click(sender As Object, e As EventArgs) Handles lnkAddNew.Click
        'Find New Account Number
        RaiseEvent IWasSaved()

    End Sub

    Protected Sub btnUpdateTrans_Click(sender As Object, e As EventArgs) Handles btnUpdateTrans.Click
        If JNTS.ValidateIsNumeric(txtNewAmt.Text) = False Then
            txtNewAmt.Text = hdnCalcAmt.Text
        End If

        If WrkRelFunctions.ClearingConfirm(txtTransCode.Text) = True And hdnAcctID.Text <> "8825" Then
            lblmessage.Text = SysFunctions.ConfirmMessage(6)
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        'If the account is 8825 then the only allowed types are SD and BH.  This logic seems to work.
        'Post after 12/1/2015
        'Dim theType As String = "no"
        'If (txtTransCode.Text = "SD" Or txtTransCode.Text = "BH") Then
        '    theType = "YES"
        'End If
        'hdnAcctID.Text = "8825" And Not (txtTransCode.Text = "SD" Or txtTransCode.Text = "BH") 

        '////////////////Test database solution to this.////////////////////
        If Not WrkRelFunctions.ClearingConfirm(txtTransCode.Text) = True And hdnAcctID.Text = "8825" Then
            lblmessage.Text = SysFunctions.ConfirmMessage(5)
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        'If hdnAcctID.Text = "8825" And Not (txtTransCode.Text = "SD" Or txtTransCode.Text = "BH" Or txtTransCode.Text = "P103D") Then
        '    lblmessage.Text = "The clearing account is for BH and SD transactions only"
        '    lblmessage.CssClass = "ErrorConfirmMaroon"
        '    Exit Sub

        'End If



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
            lblmessage.Text = "An Accout is required"
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If


        ' Dim db As New DB_Work
        Dim myLineId As Integer = hdnLineID.Text
        ' Dim con As wrk_CKProcess_Temp1 = db.wrk_CKProcess_Temp1.FirstOrDefault(Function(m) m.CKProcDBID = myLineID)

        Dim con As New tbl_wrk_CKProcess_Temp1(myLineId)
        If txtTransCode.Text <> hdnTransCode.Text Then
            con.Trans_Code = txtTransCode.Text
            wrkAudit("wrk_CKProcess_Temp1", hdnLineID.Text, "Transcode", hdnTransCode.Text, txtTransCode.Text)
        End If

        If txtNewAmt.Text <> hdnCalcAmt.Text Then
            con.payamt = txtNewAmt.Text
            wrkAudit("wrk_CKProcess_Temp1", hdnLineID.Text, "PayAmt", hdnCalcAmt.Text, txtNewAmt.Text)
        End If

        If hdnAccount.Text <> hdnAcctID.Text Then
            con.Acct_id = hdnAcctID.Text
            wrkAudit("wrk_CKProcess_Temp1", hdnLineID.Text, "AcctID", hdnAccount.Text, hdnAcctID.Text)
        End If

        con.Trans_Note = txtMEMO.Text
        con.Case_No = txtCaseNbr.Text

        If ckReturnCk.Checked Then
            con.ReturnCk = "R"
        Else
            con.ReturnCk = "N"
        End If

        con.SaveChangesUpdate()


        
        If ckPayStatus.Text = "O" Or ckPayStatus.Text = "X" Or ckPayStatus.Text = "C" Then
            Dim con2 As New tbl_ProcessingWF_Ln
            con2.CkProcDBID = myLineId
            con2.EffDate = Date.Now
            con2.InmateID = InmateID
            con2.ProcessID = ProcessID
            con2.Status = ckPayStatus.Text
            con2.SaveChangesInsert()
        End If


        lblmessage.Text = "Saved!"
        lblmessage.CssClass = "SaveConfirmBlue"

        RaiseEvent IWasSaved()

    End Sub

    Public Shared Function wrkAudit(ByVal tablename As String, ByVal lineid As String, ByVal fieldname As String, ByVal oldvalue As String, ByVal newvalue As String) As String
        ' Dim db As New DB_Work
        Dim con As New tbl_wrk_Audit
        con.EffDate = Date.Now
        con.FieldName = fieldname
        con.LineID = lineid
        con.NewValue = newvalue
        con.OldValue = oldvalue
        con.TableName = tablename
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.SaveChangesInsert()

        Return "Done"
    End Function

    Protected Sub lnkCancel34_Click(sender As Object, e As EventArgs) Handles lnkCancel34.Click
        RaiseEvent IWasSaved()
    End Sub

    Protected Sub lnkFindAcct_Click(sender As Object, e As EventArgs) Handles lnkFindAcct.Click
        PanelsOff()
        Panel2.Visible = True
        txtSearch.Text = ""
        Dim dt As DataTable = JNTS.QueryDataTable("select * from wrk_inmate where 1 = 2", "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()

        'Search Account
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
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

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        hdnAcctID.Text = GridView2.SelectedValue
        Dim rowid As Integer = Integer.Parse(hdnAcctID.Text)
        ' Dim con As wrk_Account = DB.wrk_Account.First(Function(m) m.AcctDBID = rowid)
        Dim con As New tbl_wrk_Account(rowid)
        lblAcctDescr.Text = con.AcctName
        PanelsOff()
        Panel1.Visible = True

    End Sub

    Protected Sub btnAddTrans_Click(sender As Object, e As EventArgs) Handles btnAddTrans.Click
        lblmessage.Text = ""

        If WrkRelFunctions.ClearingConfirm(txtTransCode.Text) = True And hdnAcctID.Text <> "8825" Then
            lblmessage.Text = SysFunctions.ConfirmMessage(6)
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        'If the account is 8825 then the only allowed types are SD and BH.  This logic seems to work.
        'Post after 12/1/2015
        'Dim theType As String = "no"
        'If (txtTransCode.Text = "SD" Or txtTransCode.Text = "BH") Then
        '    theType = "YES"
        'End If
        'If hdnAcctID.Text = "8825" And theType = "no" Then
        '    lblmessage.Text = "The clearing account is for BH and SD transactions only"
        '    lblmessage.CssClass = "ErrorConfirmMaroon"
        '    Exit Sub
        'Else
        '    'This is OK to process.
        'End If


        If hdnAcctID.Text = "8825" And Not WrkRelFunctions.ClearingConfirm(txtTransCode.Text) = True Then
            lblmessage.Text = SysFunctions.ConfirmMessage(6)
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
            lblmessage.Text = "An Accout is required"
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If

        If JNTS.ValidateIsNumeric(txtNewAmt.Text) = "0" Then
            lblmessage.Text = "A valid pay amout is required."
            lblmessage.CssClass = "ErrorConfirmMaroon"
            Exit Sub
        End If



        ' Dim db As New DB_Work

        Dim con As New tbl_wrk_CKProcess_Temp1
        con.Trans_Code = txtTransCode.Text
        con.payamt = txtNewAmt.Text
        con.Acct_id = hdnAcctID.Text
        con.Trans_Note = txtMEMO.Text
        con.Case_No = txtCaseNbr.Text

        If ckReturnCk.Checked Then
            con.ReturnCk = "R"
        Else
            con.ReturnCk = "N"
        End If

        con.SeqNbr = "0"
        con.ProcessID = ProcessID
        con.Schdid = "0" 'This cannot be tied to any prescheduled transaciton.
        con.InmateID = InmateID
        con.Trans_Amt = "0" 'This is an unscheduled transaction.
        con.ProcessStatus = "Z"
        con.Trans_Type = "E" 'Cannot add cash or check thru this process.
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.ProcessDT = Date.Now
        Dim myLineId As String = con.SaveChangesInsert()


        '  Dim myLineId As String = con.CKProcDBID
        Dim con2 As New tbl_ProcessingWF_Ln
        con2.CkProcDBID = myLineId
        con2.EffDate = Date.Now
        con2.InmateID = InmateID
        con2.ProcessID = ProcessID
        If ckPayStatus.Text = "O" Then
            con2.Status = "O"
        Else
            con2.Status = "Z"
        End If

        con2.SaveChangesInsert()


        wrkAudit("wrk_CKProcess_Temp1", myLineId, "AddTrans", "0", txtNewAmt.Text)

        lblmessage.Text = "Saved!"
        lblmessage.CssClass = "SaveConfirmBlue"
        btnUpdateTrans.Visible = True
        btnAddTrans.Visible = False

        'Update the transaction Type for contra accounts to A.  By default they go in as an expense. This fixes that problem.
        Dim Sql As String = "update wrk_CKProcess_Temp1 set Trans_Type = 'A' where Trans_Code in (select trancode from vwTransCodes where TYPE = 'A') "
        Sql += " and Trans_Type not in ('A')"
        JNTS.QueryExec(Sql, "db.dsn")

        RaiseEvent IWasSaved()

    End Sub
End Class
