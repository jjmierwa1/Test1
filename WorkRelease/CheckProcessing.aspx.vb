
Partial Class CheckProcessing
    Inherits System.Web.UI.Page


    ' P = Pending check processing
    ' D = The Ck amount description is put on the table.
    ' B = Check Number and Check Date has been assigned.


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim continueprocess As String = "no"
            Dim Batchid As String = "0"
            Try
                continueprocess = JNTS.URL("returnid")
                Batchid = JNTS.URL("batchid")
            Catch ex As Exception

            End Try

            'Dim sql2 As String = "select * from wrk_CkProcess_Checks_Hdr where Processid = @ProcessiD"
            'Dim dt2 As DataTable = JNTS.QueryDataTable(sql2, "db.dsn", nvc)


            If continueprocess = "34" Then

                If WrkRelFunctions.ContinueProcess(Batchid) = "No" Then
                    'Don't process transactions.
                    Panel63.Visible = False
                    Label11.Text = "All Inmates are not processed.<br>  Go Process Batch, select the batch and Click the OKTOProcess button for all inmates."


                Else

                   

                    hdnBatchId.Text = Batchid
                    PanelsOff()
                    Panel2.Visible = True
                    lblBatchID.Text = hdnBatchId.Text

                    Dim nvc As New NameValueCollection
                    nvc.Add("@ProcessiD", lblBatchID.Text)


                    Dim sql As String = "select * from wrk_CkProcess_Checks_Ln where ProcessID = @ProcessiD and CheckNbr = 0"
                    Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
                    If dt.Rows.Count > 0 Then
                        Panel3.Visible = True
                    End If

                    sql = "select * from wrk_CkProcess_Checks_Hdr where Processid = @ProcessiD"
                    Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
                    Dim transactions As String = "N"
                    Dim checknbrs As String = "N"
                    Dim CreateChecks As String = "N"
                    Dim BatchStatus As String = "P"
                    If dt2.Rows.Count = 1 Then
                        ' Panel5.Visible = True

                        For Each x As DataRow In dt2.Rows
                            BatchStatus = x("ProcessStatus")

                            If x("createtransactions") = 1 Then
                                Label4.Text = "Inmate transactions are currently being processed."
                                Label4.CssClass = "labelCommentBlue"
                            ElseIf x("createtransactions") = 2 Then
                                Label4.Text = "Transaction are available for check processing."
                                Label4.CssClass = "labelCommentBlue"
                            ElseIf x("createtransactions") = 3 Then
                                Label4.Text = "Vendor transaction have been created."
                                Label4.CssClass = "labelCommentBlue"
                                Label5.Text = "Vendor details are available for viewing."
                                Label5.CssClass = "labelCommentBlue"

                                Panel6.Visible = True
                                Label6.Text = "Click to Create Vendor Checks."
                                Label6.CssClass = "labelCommentBlue"

                                Panel7.Visible = True
                            End If

                            If x("createvendors") = 1 Then
                                Label6.Text = "Vendor check transactions have been created."
                                Label6.CssClass = "labelCommentBlue"
                                Label7.Text = "View vendor check information."
                                Panel5.Visible = True
                                Panel8.Visible = True

                                If x("createchecknbrs") = 0 Then
                                    lblCheckMessage.Text = "Checks have been created.  Input starting check number and check date."
                                    lblCheckMessage.CssClass = "labelCommentBlue"
                                End If

                            End If


                            If x("createchecknbrs") = 1 Then
                                Label2.Text = "Check numbers have been assigned."
                                txtChkNbr.Text = x("CheckStartNbr")
                                txtStartDate.Text = JNTS.FormatDate(x("ckdate"), "mm/dd/yyyy")
                                Panel3.Visible = True
                                btnRecreateCkNbr.Visible = True
                                btnCheckNbrs.Visible = False

                            ElseIf x("createchecknbrs") = 2 Then
                                Label2.Text = "Check numbers have been assigned."
                                txtChkNbr.Text = x("CheckStartNbr")
                                txtStartDate.Text = JNTS.FormatDate(x("ckdate"), "mm/dd/yyyy")
                                Panel3.Visible = True
                                btnRecreateCkNbr.Visible = True
                                btnCheckNbrs.Visible = False

                                Panel9.Visible = True

                            Else
                                btnCheckNbrs.Visible = True
                                btnRecreateCkNbr.Visible = False
                            End If
                        Next


                      

                    End If

                    HyperLink2.NavigateUrl = "javascript:_OpenMemo('Ckvendordetail.aspx?processid=" & lblBatchID.Text & "')"
                    HyperLink1.NavigateUrl = "javascript:_OpenMemo2('reports/Checkreport.aspx?batchid=" & lblBatchID.Text & "')"

                    HyperLink3.NavigateUrl = "javascript:_OpenMemo2('RPT_CHECKMEMO.ASPX?batchid=" & lblBatchID.Text & "')"

                    'Logic added to determine if batch is closed.  If closed hide processing buttons.
                   
                End If

            Else
                PanelsOff()
                Panel1.Visible = True
                LoadGrid()

                Dim nextnbr As String = "0"
                nextnbr = JNTS.QuerySelectValue("select MAX(checkendnbr) + 1 as NextckNbr from wrk_CkProcess_Checks_Hdr", "db.dsn")
                txtChkNbr.Text = nextnbr
            End If

           


        End If
    End Sub

    Sub PanelsOff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
        Panel7.Visible = False
        Panel8.Visible = False
        Panel9.Visible = False
        Panel3hiddenvalues.Visible = False

    End Sub

    Sub LoadGrid()
        Dim sql As String = "select * from vwRunCtnl_Processing order by Processid desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()


    End Sub

  

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        hdnBatchId.Text = GridView2.SelectedValue
        PanelsOff()
        Panel2.Visible = True
        lblBatchID.Text = hdnBatchId.Text




        If WrkRelFunctions.ContinueProcess(hdnBatchId.Text) = "No" Then
            'Don't process transactions.
            Panel63.Visible = False
            Label11.Text = "All Inmates are not processed.<br>  Go Process Batch, select the batch and Click the OKTOProcess button for all inmates."
        Else


            Dim nvc As New NameValueCollection
            nvc.Add("@ProcessiD", lblBatchID.Text)


            Dim sql2 As String = "select * from wrk_CkProcess_Checks_ln where processid = @ProcessiD and checknbr = 0"
            Dim dt34 As DataTable = JNTS.QueryDataTable(sql2, "db.dsn", nvc)
            If dt34.Rows.Count > 0 Then
                JNTS.QueryExec("update wrk_CkProcess_Checks_Hdr set createchecknbrs = 0 where processid = @Processid", "db.dsn", nvc)
                JNTS.QueryExec("update wrk_CkProcess_Checks_ln set checknbr = 0,ckstatus = 'D' where processid = @Processid", "db.dsn", nvc)
                Panel5.Visible = False
                Panel3.Visible = True
            End If


            Dim sql As String = "select * from wrk_CkProcess_Checks_Ln where ProcessID = @ProcessiD and CheckNbr = 0"
            ' Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            'If dt.Rows.Count > 0 Then
            '    Panel3.Visible = True
            'End If

            sql = "select * from wrk_CkProcess_Checks_Hdr where Processid = @ProcessiD"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            Dim transactions As String = "N"
            Dim checknbrs As String = "N"
            Dim CreateChecks As String = "N"
            If dt2.Rows.Count = 1 Then
                ' Panel5.Visible = True

                Dim BatchStatus As String = "N"
                For Each x As DataRow In dt2.Rows
                    BatchStatus = x("ProcessStatus")
                   

                    If x("createtransactions") = 1 Then
                        Label4.Text = "Inmate transactions are currently being processed."
                        Label4.CssClass = "labelCommentBlue"
                    ElseIf x("createtransactions") = 2 Then
                        Label4.Text = "Transaction are available for check processing."
                        Label4.CssClass = "labelCommentBlue"
                    ElseIf x("createtransactions") = 3 Then
                        Label4.Text = "Vendor transaction have been created."
                        Label4.CssClass = "labelCommentBlue"
                        Label5.Text = "Vendor details are available for viewing."
                        Label5.CssClass = "labelCommentBlue"

                        Panel6.Visible = True
                        Label6.Text = "Click to Create Vendor Checks."
                        Label6.CssClass = "labelCommentBlue"

                        Panel7.Visible = True
                    End If

                    If x("createvendors") = 1 Then
                        Label6.Text = "Vendor check transactions have been created."
                        Label6.CssClass = "labelCommentBlue"
                        Label7.Text = "View vendor check information."
                        Panel5.Visible = False
                        Panel8.Visible = True

                        If x("createchecknbrs") = 0 Then
                            lblCheckMessage.Text = "Checks have been created.  Input starting check number and check date."
                            lblCheckMessage.CssClass = "labelCommentBlue"
                        End If

                    End If

                    If x("createchecknbrs") = 1 Then
                        Label2.Text = "Check numbers have been assigned."
                        txtChkNbr.Text = x("CheckStartNbr")
                        txtStartDate.Text = JNTS.FormatDate(x("ckdate"), "mm/dd/yyyy")
                        Panel3.Visible = True
                        Panel5.Visible = True
                        btnRecreateCkNbr.Visible = True
                        btnCheckNbrs.Visible = False

                    ElseIf x("createchecknbrs") = 2 Then
                        Label2.Text = "Check numbers have been assigned."
                        Label8.Text = "Checks have been printed."
                        Label8.CssClass = "labelCommentBlue"

                        txtChkNbr.Text = x("CheckStartNbr")
                        txtStartDate.Text = JNTS.FormatDate(x("ckdate"), "mm/dd/yyyy")
                        Panel3.Visible = True
                        Panel5.Visible = True
                        btnRecreateCkNbr.Visible = True
                        btnCheckNbrs.Visible = False

                        Panel9.Visible = True

                    Else
                        btnCheckNbrs.Visible = True
                        btnRecreateCkNbr.Visible = False
                    End If
                Next


                If BatchStatus = "C" Then
                    btnRecreateCkNbr.Visible = False
                    btnCheckNbrs.Visible = False
                    btnPrintChecks.Visible = False
                    btnCLoseBatch.Visible = False
                    btnCreateVendor.Visible = False
                    btnGetTransactions.Visible = False
                    Label9.Text = "Batch is closed."
                    Label9.CssClass = "labelCommentBlue"
                End If

            End If

            HyperLink2.NavigateUrl = "javascript:_OpenMemo('Ckvendordetail.aspx?processid=" & lblBatchID.Text & "')"
            HyperLink1.NavigateUrl = "javascript:_OpenMemo2('reports/Checkreport.aspx?batchid=" & lblBatchID.Text & "')"
            HyperLink3.NavigateUrl = "javascript:_OpenMemo2('RPT_CHECKMEMO.ASPX?batchid=" & lblBatchID.Text & "')"
        End If


    End Sub

    Protected Sub btnGetTransactions_Click(sender As Object, e As EventArgs) Handles btnGetTransactions.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)
        Dim Processor As String = JNTS.CookieGetValue("WrkLogID")

        Dim sql As String = ""
        sql += " insert into wrk_CkProcess_Checks_Trans(CkProcDBID,ProcessID,InmateID,Trans_Code,Acct_ID,PayAmt,Trans_Note,ProcessorID,ProcessDT,Returnck,Case_No)"
        sql += " Select CkProcDBID,ProcessID,InmateID,Trans_Code,Acct_ID,PayAmt,Trans_Note,'" & Processor & "' as ProcessorID,GETDATE() as ProcessDT,Returnck,Case_No"
        sql += " from vwCkProcessing_Ln_WFStatus"
        sql += " where ProcessID = @ProcessID  and WFStatus = 'O' and InmateID in ("
        sql += " select InmateID from ProcessingWF_ln where ProcessID = @ProcessID and CkProcDBID = -1"
        '--Select InmateID from vwCkProcessing_ProcessingBal Where ProcessDiff = 0 and ProcessID = '1035'
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        'sql = "--Flag Workflow as processed so they don't get picked up again. Do this step last"
        sql = " insert into ProcessingWF_Ln (CkProcDBID,ProcessID,InmateID,Status,EffDate)"
        sql += " select CkprocDBID,ProcessID,InmateID,'C' as Status,GETDATE() "
        sql += " from vwCkProcessing_Ln_WFStatus where ProcessID = @ProcessID  and WFStatus = 'O' and InmateID in ("
        sql += " select InmateID from ProcessingWF_ln where ProcessID = @ProcessID and CkProcDBID = -1"
        'Only select inmated selected for final processing.
        '--Select InmateID from vwCkProcessing_ProcessingBal Where ProcessDiff = 0 and ProcessID = '1035'
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Label4.Text = "Vendor transaction have been created."
        Label4.CssClass = "labelCommentBlue"

        sql = "Update wrk_CkProcess_Checks_Hdr set createtransactions = 3 where Processid = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc) 'Set flag that transactions have been created.


        Panel6.Visible = True
        Panel7.Visible = True

    End Sub

    'Protected Sub btnViewRept_Click(sender As Object, e As EventArgs) Handles btnViewRept.Click

    '    Response.Redirect("Ckvendordetail.aspx?processid=" & lblBatchID.Text)

    'End Sub

    Protected Sub btnCreateVendor_Click(sender As Object, e As EventArgs) Handles btnCreateVendor.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)


        '--This is the starting point in the process.
        'Issue once check per inmate account and vendor
        Dim Sql As String = ""
        Sql = "select * from wrk_CkProcess_Checks_Hdr where createvendors = 1 and Processid = @ProcessID"
        Dim dt34 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        If dt34.Rows.Count = 0 Then
            Sql += " insert into wrk_CkProcess_Checks_Ln(CkHdrDBID,ProcessID,VendorAcctID,CheckNbr,Reference,CkAmount,CkAmtLong,CkDate,CKMemo,CKStatus,EffDate,POSPAY,Case_No)"
            Sql += " select '0' as CkHdrDBID,ProcessID,Acct_ID,'0' as CheckNbr,'' as Reference,PayAmtCalc as CkAmount,'' as CkAmtLong,'01/03/1999' as CkDate,'' as CkMemo,'P' as CKStatus,GETDATE(),'N' as POS,Case_No"
            Sql += " from vwCkProcess_Checks_Trans"
            Sql += " where ProcessID = @ProcessID and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            Sql += " and UniversalAcct = 'N' and PrintCk = 'Y'"
            Sql += " and Returnck not in ('R')"
            'eliminate people that have an accrual record.
            Sql += " and PayAmtCalc <> 0" 'Don't post zero records
            Sql += " and Inmateid not in ("
            Sql += " select InmateID"
            Sql += " from vwCkProcess_Checks_Trans"
            Sql += " where ProcessID = @ProcessID and Trans_code in (select Trancode from vwTransCodes where Type in ('A'))"
            Sql += " and UniversalAcct = 'N')"
            ' Sql += " group by ProcessID,acct_id"
            JNTS.QueryExec(Sql, "db.dsn", nvc)


            'Get totals for people with accruals
            Sql = " insert into wrk_CkProcess_Checks_Ln(CkHdrDBID,ProcessID,VendorAcctID,CheckNbr,Reference,CkAmount,CkAmtLong,CkDate,CKMemo,CKStatus,EffDate,POSPAY,Case_No)"
            Sql += "select '0' as CkHdrDBID,ProcessID,Acct_ID,'0' as CheckNbr,'' as Reference,Sum(PayAmtCalc) as CkAmount,'' as CkAmtLong,'01/03/1999' as CkDate,'' as CkMemo,'P' as CKStatus,GETDATE(),'N' as POS,'' as Case_No"
            Sql += " from vwCkProcess_Checks_Trans"
            Sql += " where ProcessID = @ProcessID and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            Sql += " and UniversalAcct = 'N' and PrintCk = 'Y'"
            Sql += " and Returnck not in ('R')"
            'eliminate people that have an accrual record.
            Sql += " and PayAmtCalc <> 0" 'Don't post zero records
            Sql += " and Inmateid in ("
            Sql += " select InmateID"
            Sql += " from vwCkProcess_Checks_Trans"
            Sql += " where ProcessID = @ProcessID and Trans_code in (select Trancode from vwTransCodes where Type in ('A'))"
            Sql += " and UniversalAcct = 'N')"
            Sql += " group by ProcessID,acct_id"
            Sql += " having Sum(PayAmtCalc) <> 0"
            JNTS.QueryExec(Sql, "db.dsn", nvc)



            'Combine transactions at the vendor level.
            Sql = " insert into wrk_CkProcess_Checks_Ln(CkHdrDBID,ProcessID,VendorAcctID,CheckNbr,Reference,CkAmount,CkAmtLong,CkDate,CKMemo,CKStatus,EffDate,POSPAY,Case_No)"
            Sql += " select '0' as CkHdrDBID,ProcessID,Acct_ID,'0' as CheckNbr,'' as Reference,Sum(PayAmtCalc) as CkAmount,'' as CkAmtLong,'01/03/1999' as CkDate,'' as CkMemo,'P' as CKStatus,GETDATE(),'N' as POS,'' as Case_No"
            Sql += " from vwCkProcess_Checks_Trans"
            Sql += " where ProcessID = @ProcessID and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            Sql += " and UniversalAcct = 'Y' and PrintCk = 'Y'"
            Sql += " and Returnck not in ('R')"
            Sql += " group by ProcessID,acct_id"
            JNTS.QueryExec(Sql, "db.dsn", nvc)

            CreateAmtDescr()
            SetPrintFlag()


            Dim nextnbr As String = "0"
            ' nextnbr = JNTS.QuerySelectValue("select MAX(checkendnbr) + 1 as NextckNbr from wrk_CkProcess_Checks_Hdr", "db.dsn")
            'This should work after the first round of processing.
            nextnbr = JNTS.QuerySelectValue("select CHECKENDNBR  FROM	WRK_CKPROCESS_CHECKS_HDR where processid = (select max(processid) from WRK_CKPROCESS_CHECKS_HDR where processid < @ProcessID)", "db.dsn", nvc)
            txtChkNbr.Text = nextnbr

            Sql = "Update wrk_CkProcess_Checks_Hdr set createvendors = 1 where Processid = @ProcessID"
            JNTS.QueryExec(Sql, "db.dsn", nvc) 'Set flag that vendors and amount have been created.

            Label6.Text = "Vendor Checks have been created."
            Label7.Text = "Click Check Report to view vendor checks."

            lblCheckMessage.Text = "Checks have been created.  Input starting check number and check date."
            lblCheckMessage.CssClass = "labelCommentBlue"

            Panel3.Visible = True
            Panel5.Visible = True
            Panel8.Visible = False
            Panel9.Visible = False

        Else
            Label6.Text = "Vendor Checks have been created."
            Label7.Text = "Click Check Report to view vendor checks."
            Label6.CssClass = "SaveConfirmMaroon"
        End If




    End Sub

    Sub SetPrintFlag()

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)
        Dim sql As String = "update wrk_CkProcess_Checks_Ln set POSPAY = 'Y' where ProcessID = @ProcessID and VendorAcctID in "
        sql += " (select AcctDBID from wrk_Account where PrintCk = 'Y')"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Dim sql2 As String = "update wrk_CkProcess_Checks_Ln set POSPAY = 'N' where ProcessID = @ProcessID and VendorAcctID in "
        sql2 += " (select AcctDBID from wrk_Account where PrintCk = 'N')"
        JNTS.QueryExec(sql2, "db.dsn", nvc)

    End Sub

    Sub CreateAmtDescr()
        'Put the Amount Description for check
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)

        Dim Sql As String = "select CkLnDBID,CkAmount from wrk_CkProcess_Checks_Ln where CKStatus = 'P' and ProcessID = @ProcessID"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        Dim rowID As Integer = 0
        Dim rowamt As Decimal = 0
        Dim AmtDescr As String = ""
        Dim y As New clsConversion

        For Each x As DataRow In dt.Rows
            rowID = x("CkLnDBID")
            rowamt = x("CkAmount")
            AmtDescr = y.ConvertNumberToWords(rowamt)

            nvc.Clear()
            nvc.Add("@AmtDescr", JNTS.TitleCase(AmtDescr))
            nvc.Add("@rowID", rowID)
            nvc.Add("@rowamt", rowamt)
            nvc.Add("@ProcessID", hdnBatchId.Text)

            Sql = "Update wrk_CkProcess_Checks_Ln set CkAmtLong = @AmtDescr, CKStatus = 'D' where CKStatus = 'P' and ProcessID = @ProcessID and CkLnDBID = @rowID"
            JNTS.QueryExec(Sql, "db.dsn", nvc)
        Next

    End Sub

    Sub InmateVendorDescr(ByVal batchID As String)
        Dim nvc As New NameValueCollection
        ' Dim batchID As String = "5010"
        nvc.Add("@batchid", batchID)
        Dim sql As String = " SELECT * FROM vwCkFinal_AcctDetail where ProcessID = @batchid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Label1.Text = ""
        Dim myvar As String = ""
        Dim AcctID As String = ""
        Dim rowid As String = ""
        Dim myPayAmt As String = ""
        Dim checkNbr As String = ""
        Dim Case_No As String = ""

        For Each x As DataRow In dt.Rows
            AcctID = x("VendorAcctID")
            rowid = x("cklndbid")
            checkNbr = x("checkNbr")
            Case_No = x("Case_No")

            nvc.Clear()
            nvc.Add("@processid", batchID)
            nvc.Add("@VendorAcctID", AcctID)
            nvc.Add("@Case_No", Case_No)

            sql = " SELECT	Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name,FirstName,LastName,ProcessID,Acct_ID,Sum(PayAmtCalc) as PayAmtCalc,Trans_Note,Trans_Code,Case_No "
            sql += " from vwCkProcess_Checks_Trans"
            sql += " where ProcessID = @processid"
            sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            ' sql += " and UniversalAcct = 'Y'"
            sql += " AND Acct_ID = @VendorAcctID"
            sql += " and payamtcalc <> 0"
            sql += " and case_no = @Case_No"
            sql += " group by Book_No,FirstName,LastName,ProcessID,Acct_ID,Trans_Note,Trans_Code,Case_No"
            sql += " Having Sum(PayAmtCalc) <> 0"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            myvar = ""
            myvar += "Check Number: " & checkNbr & "" & vbCrLf
            Dim rowcount As Integer = 0
            For Each y As DataRow In dt2.Rows
                rowcount = rowcount + 1

                 If y("Trans_Note") = "" And y("Case_No") = "" Then
                    myvar += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                Else
                    If y("Trans_Code") = "RB" Or y("Trans_Code") = "HD" Or y("Trans_Code") = "SK" Then
                        myvar += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                    ElseIf y("Case_No") <> "" Then

                        If y("Trans_Note") <> "" Then
                            myvar += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - Case #" & Mid(y("Case_No"), 1, 20) & " " & y("Trans_Note") & vbCrLf
                        Else
                            myvar += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - Case #" & Mid(y("Case_No"), 1, 20) & vbCrLf
                        End If

                    Else
                        myvar += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - " & Mid(y("Trans_Note"), 1, 20) & vbCrLf
                    End If

                End If

            Next

            If dt2.Rows.Count < 5 Then
                'If more than 4 people are on the check then don't print information in memo.
                nvc.Clear()
                nvc.Add("@AcctID", AcctID)
                nvc.Add("@rowid", rowid)
                nvc.Add("@myvar", Mid(myvar, 1, 799))

                sql = "Update wrk_CkProcess_Checks_Ln set ckmemo = @myvar where cklndbid = @rowid"
                JNTS.QueryExec(sql, "db.dsn", nvc)
                ' Label1.Text += myvar & "<br>"
            End If

        Next
    End Sub
    Sub CreateMemoUniversalAcctY(ByVal Processid As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@processid", Processid)

        Dim sql As String = "select * from wrk_CkProcess_Checks_Ln where ProcessID = @processid and VendorAcctID in ("
        sql += " select Acct_ID from vwCkProcess_Checks_Trans where ProcessID = @processid and UniversalAcct = 'Y'"
        sql += " )"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim ckLnNbr As Integer = 0
        Dim VendorID As Integer = 0
        Dim CheckNumber As String = "0"

        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@processid", Processid)

            CheckNumber = x("CheckNbr")
            ckLnNbr = x("CkLnDBID")
            VendorID = x("VendorAcctID")
            nvc.Add("@ckLnNbr", ckLnNbr)
            nvc.Add("@VendorAcctID", VendorID)

            ' sql = "select Distinct Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name,PayAmt from vwCkProcess_Checks_Trans where ProcessID = @processid and UniversalAcct = 'Y' and Acct_ID = @VendorAcctID"


            sql = " SELECT	Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name,ProcessID,Acct_ID,Sum(PayAmtCalc) as PayAmtCalc,Trans_Note,Trans_Code,Case_No "
            sql += " from vwCkProcess_Checks_Trans"
            sql += " where ProcessID = @processid"
            sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            sql += " and UniversalAcct = 'Y'"
            sql += " AND Acct_ID = @VendorAcctID"
            sql += " and payamtcalc <> 0"
            sql += " group by Book_No,FirstName,LastName,ProcessID,Acct_ID,Trans_Note,Trans_Code,Case_No"
            sql += " Having Sum(PayAmtCalc) <> 0"


            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            Dim UpdateString As String = ""
            Dim myRowCnt As Integer = 0
            UpdateString += "Check Number: " & CheckNumber & vbCrLf

            If dt2.Rows.Count <= 5 Then

                For Each y As DataRow In dt2.Rows
                    myRowCnt = myRowCnt + 1

                    If y("Trans_Note") = "" And y("Case_No") = "" Then
                        UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                    Else
                        If y("Trans_Code") = "RB" Or y("Trans_Code") = "HD" Or y("Trans_Code") = "SK" Then
                            UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                        ElseIf y("Case_No") <> "" Then

                            If y("Trans_Note") <> "" Then
                                UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - Case #" & Mid(y("Case_No"), 1, 20) & " - " & Mid(y("Trans_Note"), 1, 25) & vbCrLf
                            Else
                                UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - Case #" & Mid(y("Case_No"), 1, 20) & vbCrLf
                            End If
                        ElseIf y("Trans_Note") <> "" Then

                            UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - " & Mid(y("Trans_Note"), 1, 50) & vbCrLf


                        Else
                            UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                        End If

                    End If

                Next
            Else
                UpdateString += "" 'Take out per tammy an Patti
            End If


            nvc.Add("@UpdateString", UpdateString)
            sql = "update wrk_CkProcess_Checks_Ln set ckmemo = @UpdateString where CkLnDBID = @ckLnNbr"
            JNTS.QueryExec(sql, "db.dsn", nvc)



        Next


    End Sub

    Sub CreateMemoUniversalAcctN(ByVal Processid As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@processid", Processid)

        Dim sql As String = "select * from wrk_CkProcess_Checks_Ln where ProcessID = @processid and VendorAcctID in ("
        sql += " select Acct_ID from vwCkProcess_Checks_Trans where ProcessID = @processid and UniversalAcct = 'N'"
        sql += " )"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim ckLnNbr As Integer = 0
        Dim VendorID As Integer = 0
        Dim CheckNumber As String = "0"

        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@processid", Processid)

            ckLnNbr = x("CkLnDBID")
            VendorID = x("VendorAcctID")
            CheckNumber = x("CheckNbr")
            nvc.Add("@ckLnNbr", ckLnNbr)
            nvc.Add("@VendorAcctID", VendorID)

            ' sql = "select Distinct Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name,PayAmt  from vwCkProcess_Checks_Trans where ProcessID = @processid and UniversalAcct = 'N' and Acct_ID = @VendorAcctID"

            sql = " SELECT	Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name,ProcessID,Acct_ID,Sum(PayAmtCalc) as PayAmtCalc,Trans_Note,Trans_Code,Case_No "
            sql += " from vwCkProcess_Checks_Trans"
            sql += " where ProcessID = @processid"
            sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            sql += " and UniversalAcct = 'N'"
            sql += " AND Acct_ID = @VendorAcctID"
            sql += " and payamtcalc <> 0"
            ' sql += " and InmateID = "
            sql += " group by Book_No,FirstName,LastName,ProcessID,Acct_ID,Trans_Note,Trans_Code,Case_No "
            sql += " Having Sum(PayAmtCalc) <> 0"


            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            Dim UpdateString As String = ""
            Dim myRowCnt As Integer = 0

            UpdateString += "Check Number: " & CheckNumber & vbCrLf
            If dt2.Rows.Count <= 5 Then

                For Each y As DataRow In dt2.Rows

                    If y("Trans_Note") = "" And y("Case_No") = "" Then
                        UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                    Else
                        If y("Trans_Code") = "RB" Or y("Trans_Code") = "HD" Or y("Trans_Code") = "SK" Then
                            UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                        ElseIf y("Case_No") <> "" Then

                            If y("Trans_Note") <> "" Then
                                UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - Case #" & Mid(y("Case_No"), 1, 20) & " - " & Mid(y("Trans_Note"), 1, 25) & vbCrLf
                            Else
                                UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - Case #" & Mid(y("Case_No"), 1, 20) & vbCrLf
                            End If
                        ElseIf y("Trans_Note") <> "" Then

                            UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & " - " & Mid(y("Trans_Note"), 1, 50) & vbCrLf


                        Else
                            UpdateString += y("Book_No") & "  " & y("Name") & " - $ " & JNTS.FormatDecimal(y("PayAmtCalc"), 2, "Y") & vbCrLf
                        End If

                    End If


                Next
            Else
                UpdateString += "" 'Take out per tammy an Patti
            End If

            nvc.Add("@UpdateString", UpdateString)
            sql = "update wrk_CkProcess_Checks_Ln set ckmemo = @UpdateString where CkLnDBID = @ckLnNbr"
            JNTS.QueryExec(sql, "db.dsn", nvc)



        Next


    End Sub

    Protected Sub btnCheckNbrs_Click(sender As Object, e As EventArgs) Handles btnCheckNbrs.Click
        'This creates the run control starting and ending check numbers
        Dim minDate As String = JNTS.QuerySelectValue("select max(processdate)  from wrk_PayCalendar where status = 'C'", "db.dsn")

        If JNTS.ValidateIsDate(txtStartDate.Text) = False Then
            lblCheckMessage.Text = "A valid date is required"
            lblCheckMessage.CssClass = "SaveConfirmMaroon"

        ElseIf JNTS.FormatDate(txtStartDate.Text, "yyyy-mm-dd") < JNTS.FormatDate(minDate, "yyyy-mm-dd") Then
            lblCheckMessage.Text = "The check date cannot be before the processing period."
            lblCheckMessage.CssClass = "SaveConfirmMaroon"
        Else

            Dim nvc As New NameValueCollection
            nvc.Add("@ProcessID", hdnBatchId.Text)
            nvc.Add("@CheckStartNbr", txtChkNbr.Text)
            nvc.Add("@CkDate", txtStartDate.Text)
            nvc.Add("@CheckEndNbr", "0") 'Starting default value.
            nvc.Add("@ProcessStatus", "P")
            nvc.Add("@ProcessorID", JNTS.CookieGetValue("WrkLogID"))

            'Dim sql As String = "insert into wrk_CkProcess_Checks_Hdr(CheckStartNbr,CheckEndNbr,ProcessStatus,Processid,ProcessorID,ProcessDt,CkDate,createtransactions, createvendors, createchecknbrs)"
            'sql += " values(@CheckStartNbr, @CheckEndNbr, @ProcessStatus, @Processid, @ProcessorID, getdate(),@CkDate,@CheckEndNbr,@CheckEndNbr,@CheckEndNbr)"

            Dim sql As String = ""
            sql += " update wrk_CkProcess_Checks_Hdr set CheckStartNbr = @CheckStartNbr,CheckEndNbr = @CheckEndNbr,ProcessorID = @ProcessorID,ProcessDt = getdate(),CkDate = @CkDate"
            sql += " where Processid = @ProcessID"
            JNTS.QueryExec(sql, "db.dsn", nvc)


            sql = "insert into wrk_Audit(TableName,LineID,FieldName,OldValue,NewValue,EffDate,UpDtBy)"
            sql += "values('Checks_Hdr','1','StartCheck',@ProcessID,@CheckStartNbr,getdate(),@ProcessorID)"
            JNTS.QueryExec(sql, "db.dsn", nvc)


            Dim HdrID As Integer = JNTS.QuerySelectValue("Select ckhdrdbid from wrk_CkProcess_Checks_Hdr where ProcessID = @ProcessID", "db.dsn", nvc)

            sql = "select * from wrk_CkProcess_Checks_Ln where CKStatus = 'D' and ProcessID = @ProcessID"
            Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            Dim rowID As Integer = 0
            Dim CurCkNbr As Integer = txtChkNbr.Text
            For Each x As DataRow In Dt.Rows
                rowID = x("CkLnDBID")
                nvc.Clear()
                nvc.Add("@rowID", rowID)
                nvc.Add("@HdrID", HdrID)
                nvc.Add("@CurCkNbr", CurCkNbr)
                nvc.Add("@CkDate", JNTS.FormatDate(txtStartDate.Text, "mm/dd/yyyy"))
                nvc.Add("@ProcessID", hdnBatchId.Text)

                sql = "Update wrk_CkProcess_Checks_Ln Set CkHdrDBID = @HdrID, CheckNbr = @CurCkNbr, CkDate = @CkDate, CKStatus = 'B' where CKStatus = 'D' and ProcessID = @ProcessID and CkLnDBID = @rowID"
                JNTS.QueryExec(sql, "db.dsn", nvc)

                CurCkNbr += 1
            Next

            CurCkNbr = CurCkNbr - 1
            nvc.Clear()
            nvc.Add("@LastCkNbr", CurCkNbr)
            nvc.Add("@ProcessorID", JNTS.CookieGetValue("WrkLogID"))
            nvc.Add("@HdrID", HdrID)
            nvc.Add("@ProcessID", hdnBatchId.Text)

            Panel5.Visible = True
            Panel8.Visible = True
            Panel9.Visible = True


            CreateMemoUniversalAcctY(hdnBatchId.Text)
            CreateMemoUniversalAcctN(hdnBatchId.Text)
            InmateVendorDescr(hdnBatchId.Text) 'Inmates that support the payment added to the check.
            WrkRelFunctions.EndingBalances(hdnBatchId.Text)

            sql = "update wrk_CkProcess_Checks_Hdr set CheckEndNbr = @LastCkNbr,ProcessStatus = 'A',createchecknbrs=1 where CkHdrDBID = @HdrID"
            JNTS.QueryExec(sql, "db.dsn", nvc) 'set final values for check batch.

            sql = "insert into wrk_Audit(TableName,LineID,FieldName,OldValue,NewValue,EffDate,UpDtBy)"
            sql += "values('Checks_Hdr','1','CheckEndNbr',@ProcessID,@LastCkNbr,getdate(),@ProcessorID)"
            JNTS.QueryExec(sql, "db.dsn", nvc)


        End If



    End Sub

    Sub VendorCkReport()
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)
        Dim sql As String = "select * from vwCkFinal_AcctDetail where ProcessID = @ProcessID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        Dim cktotal As Decimal = 0
        For Each x As DataRow In dt.Rows
            cktotal += x("CkAmount")
        Next

        Panel4.Visible = True
        Label1.Text = "Total Checks: $ " & JNTS.FormatDecimal(cktotal, 2, "Y")
        Label3.Text = "Check Report<br>Processing Batch: " & hdnBatchId.Text & "<br>Report Date: " & Date.Now

    End Sub

    'Protected Sub btnCheckRpt_Click(sender As Object, e As EventArgs) Handles btnCheckRpt.Click
    '    VendorCkReport()
    'End Sub

    Protected Sub btnPrintChecks_Click(sender As Object, e As EventArgs) Handles btnPrintChecks.Click
        Response.Redirect("Reports/VendorChecks.aspx?batchid=" & hdnBatchId.Text)
        Panel9.Visible = True

    End Sub

    Protected Sub btnCLoseBatch_Click(sender As Object, e As EventArgs) Handles btnCLoseBatch.Click
        ' Response.Redirect("processbatch.aspx")
        Dim nvc As New NameValueCollection
        nvc.Add("@BatchID", hdnBatchId.Text)

        Dim sql As String = "update sp_xlat set value_text = 'C', lstupdt=getdate() where TranslateName = 'PayPeriods'"
        JNTS.QueryExec(sql, "db.dsn", nvc)

       
        sql = "Update wrk_CkProcess_Checks_hdr set ProcessStatus = 'C', ProcessDt = getdate() where processid = @BatchID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update wrk_RunCtnl set batchstatus = 'C', effdtclosed = getdate() where ProcessID = @BatchID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update WRK_PAYCALENDAR set status = 'C' where Status = 'O'"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        ' WrkRelFunctions.CreatePositivePayFile(hdnBatchId.Text)

        Dim fileloca As String = "\\wh-inforproc01\PosPay_Incoming\"

        ' Dim BATCHID As String = "8157"
        WrkRelFunctions.N4CreateFile(hdnBatchId.Text, fileloca)
        WrkRelFunctions.CreatePositivePayFile(hdnBatchId.Text, fileloca)

        sql = "SELECT convert(varchar(10),EffDtclosed,101) FROM VWRUNCTNL_PROCESSING where processid = " & hdnBatchId.Text
        Dim batchdt As String = JNTS.QuerySelectValue(sql, "db.dsn")

        Dim EmailTo As String = ""
        Dim EmailFrom As String = "dcree@frederickcountymd.gov"
        Dim EmailSubject As String = ""
        Dim EmailBody As String = ""
        Dim EmailServer As String = ""

        Dim con As New SysDefaults
        EmailServer = con.EmailServer
        EmailFrom = con.EmailFrom
        EmailSubject = "Work Release completion of CB50 upload file"
        EmailBody = ""

        'get group members from identity system.  These are imported nightly from AD.
        sql = "select * from vwRoleAll where rolename = 'CashManagement' and Status = 'A'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim rownbr As Integer = "0"
        For Each x As DataRow In dt.Rows
            If rownbr = "0" Then
                EmailTo += x("email")
                rownbr = "1"
            Else
                EmailTo += " ," & x("email")
            End If
        Next


        EmailBody = EmailTo & "<br><br>"
        EmailBody += "The work release postive pay file has been created for the process completed on " & batchdt & ".<BR><BR>"
        EmailBody += "The file can be accessed at <a href=""\\wh-inforproc01\PosPay_Incoming\N4WR_PositivePay.csv"">PositivePay</a>"

        EmailBody += "<br><br>This email has been sent to people in the cashmanagement role in the Work Release system.  Users needing access"
        EmailBody += " should be added or deleted by the security screen in the Work Release application."
        EmailBody += "<br><br>The file name created by this process is called N4WR_PositivePay.csv and is available in the \\wh-inforproc01\PosPay_Incoming folder.  This folder location can be mapped for ease of access.<br><br>"
        EmailBody += "<br><br>The logic for the generation of this file can be found in the CheckProcessing.aspx page."
        ' EmailBody += "<br><br>NOTE: This email was manually generated this week.  Going forward it should be sent when the work release staff finish processing."

        ' EmailTo = "dcree@frederickcountymd.gov"
        'Email members that file is ready to be viewed.
        JNTS.Email(EmailTo, EmailFrom, EmailSubject, EmailBody, EmailServer)

        'delete this code.  It is just reminder code.
        EmailBody += "<br><br>This file is generated in the Work Release system.  Page is CheckProcessing.aspx and can be deleted around line 926."
        EmailTo = "dcree@frederickcountymd.gov"
        JNTS.Email(EmailTo, EmailFrom, EmailSubject, EmailBody, EmailServer)


        Label9.Text = "The batch was successfully closed."
        Label6.CssClass = "labelCommentBlue"

    End Sub

    Protected Sub btnRecreateCkNbr_Click(sender As Object, e As EventArgs) Handles btnRecreateCkNbr.Click

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)
        nvc.Add("@CheckStartNbr", txtChkNbr.Text)
        nvc.Add("@CkDate", txtStartDate.Text)
        nvc.Add("@CheckEndNbr", "0") 'Starting default value.
        nvc.Add("@ProcessStatus", "P")
        nvc.Add("@ProcessorID", JNTS.CookieGetValue("WrkLogID"))

        Dim sql As String = ""
        sql = "select * from wrk_CkProcess_Checks_Hdr where ProcessID = @ProcessID"
        Dim dt3 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        'Write old values to the audit log.
        For Each y As DataRow In dt3.Rows
            nvc.Add("@OldStart", y("CheckStartNbr"))
            nvc.Add("@OldEnd", y("CheckEndNbr"))
        Next
        sql = "insert into wrk_Audit(TableName,LineID,FieldName,OldValue,NewValue,EffDate,UpDtBy)"
        sql += "values('DeletedChks','1',@ProcessID,@OldStart,@CheckStartNbr,getdate(),@ProcessorID)"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Dim HdrID As Integer = "0"  'JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        sql = "select * from wrk_CkProcess_Checks_Ln where ProcessID = @ProcessID" 'CKStatus = 'D' and 
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim rowID As Integer = 0
        Dim CurCkNbr As Integer = txtChkNbr.Text

        sql = "Update wrk_CkProcess_Checks_Hdr set CheckStartNbr = @CheckStartNbr where ProcessID = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "insert into wrk_Audit(TableName,LineID,FieldName,OldValue,NewValue,EffDate,UpDtBy)"
        sql += "values('DelChksNew','2','StartCk',@ProcessID,@CheckStartNbr,getdate(),@ProcessorID)"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        For Each x As DataRow In Dt.Rows
            rowID = x("CkLnDBID")
            nvc.Clear()
            nvc.Add("@rowID", rowID)
            nvc.Add("@HdrID", HdrID)
            nvc.Add("@CurCkNbr", CurCkNbr)
            nvc.Add("@CkDate", JNTS.FormatDate(txtStartDate.Text, "mm/dd/yyyy"))
            nvc.Add("@ProcessID", hdnBatchId.Text)

            sql = "Update wrk_CkProcess_Checks_Ln Set CkHdrDBID = @HdrID, CheckNbr = @CurCkNbr, CkDate = @CkDate, CKStatus = 'B' where ProcessID = @ProcessID and CkLnDBID = @rowID"
            JNTS.QueryExec(sql, "db.dsn", nvc)

            CurCkNbr += 1
        Next

        nvc.Clear()
        CurCkNbr = CurCkNbr - 1
        nvc.Add("@myLastCkNbr", CurCkNbr)
        nvc.Add("@HdrID", HdrID)
        nvc.Add("@ProcessorID", JNTS.CookieGetValue("WrkLogID"))
        nvc.Add("@ProcessID", hdnBatchId.Text)

        sql = "insert into wrk_Audit(TableName,LineID,FieldName,OldValue,NewValue,EffDate,UpDtBy)"
        sql += "values('DelChksNew','3','EndCheck',@ProcessID,@myLastCkNbr,getdate(),@ProcessorID)"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update wrk_CkProcess_Checks_Hdr set CheckEndNbr = @myLastCkNbr,ProcessStatus = 'A',createchecknbrs=1 where ProcessID = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc) 'set final values for check batch.

        Label2.Text = "Check numbers were recreated."

        CreateMemoUniversalAcctY(hdnBatchId.Text)
        CreateMemoUniversalAcctN(hdnBatchId.Text)

        ' InmateVendorDescr(hdnBatchId.Text)


    End Sub


    Protected Sub HyperLink3_Load(sender As Object, e As EventArgs) Handles HyperLink3.Load

    End Sub
End Class
