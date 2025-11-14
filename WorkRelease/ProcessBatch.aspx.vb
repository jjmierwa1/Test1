
Partial Class ProcessBatch
    Inherits System.Web.UI.Page

    'Flag settings on Processing table.
    'P = Pending
    'Z = Calculated Pay Amount
    'U = Unavaliable check amt to pay but reviewed
    'X = Cancelled
    'O = Ok To Pay
    'C = Check or Completed

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim ProcessID As String = ""
            Try
                'Set values from populate page transactions page.
                ProcessID = JNTS.URL("myprocessid")
            Catch ex As Exception

            End Try

            If ProcessID <> "" Then
                'If the process batch was just created this should load to be processed.
                hdnBatchId.Text = ProcessID
                InmateStatus(ProcessID)
                Label1.Text = "Batch ID: " & ProcessID

            Else
                'Come into the page from the menu.
                LoadGrid()
                PanelsOff()
                Panel1.Visible = True
            End If
           

            lnkCloseBatch.Visible = False
            lnkNewBatch.Visible = False

           

        End If

        'Link not needed but don't get rid of it yet.
        LinkButton4.Visible = False


    End Sub

    Sub PanelsOff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3hiddenvalues.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
        Panel7.Visible = False
        Panel8.Visible = False
        Panel9.Visible = False

    End Sub

    Sub LoadGrid()
        Dim sql As String = "select * from vwRunCtnl_Processing where processid in (select Processid from wrk_CkProcess_Checks_Hdr) order by Processid desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()


    End Sub

    Sub OpenGrid()
        Dim sql As String = "select * from vwRunCtnl_Processing where effdtclosed is null order by Processid desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        If dt.Rows.Count = 0 Then
            PanelsOff()
            Panel6.Visible = True
            Panel7.Visible = True

            GridView4.Visible = False

        Else
            GridView4.DataSource = dt
            GridView4.DataBind()

            PanelsOff()
            Panel6.Visible = True
        End If

       
    End Sub

    Public Shared Function UnProcessedChks(ByVal ProcessID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)

        Dim Sql As String = "SELECT	*"
        Sql += " FROM VWRUNCTNL_PROCESSING"
        Sql += " where ProcessID = @ProcessID"
        Dim dt1 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        Dim startDate As String = ""
        Dim EndDate As String = ""
        Dim PayFreq As String = ""
        For Each x As DataRow In dt1.Rows
            startDate = JNTS.FormatDate(x("StartDate"), "yyyy-mm-dd")
            EndDate = JNTS.FormatDate(x("EndDate"), "yyyy-mm-dd")
            PayFreq = x("FrequencyID")

        Next

        Sql = " select * from vwReceipts_WF where processstatus = 'D'"
        Sql += " and InmateID in (select InmateID from vwInmate_WR_Current where PayFreq = '" & PayFreq & "' and WR_Began <= '" & startDate & "' and Wr_End >= '" & EndDate & "')"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        Return dt
    End Function

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Dim ProcessID As String = GridView2.SelectedValue
        hdnBatchId.Text = ProcessID
        InmateStatus(ProcessID)

        ' HyperLink3.NavigateUrl = "javascript:_OpenMemo('batchadjustments.aspx?ProcessID=" & ProcessID & "')"

        '  Dim db As New DB_Work
        ' Dim con As wrk_CkProcess_Checks_Hdr = db.wrk_CkProcess_Checks_Hdr.FirstOrDefault(Function(m) m.Processid = hdnBatchId.Text)
        Dim con As New tbl_wrk_CkProcess_Checks_Hdr("", hdnBatchId.Text)
        Dim Processed As String = con.createtransactions
        Dim CksPosted As String = con.createvendors

        'If Processed >= "1" Then
        '    LinkButton4.Visible = False
        'Else
        '    LinkButton4.Visible = True
        'End If

        If CksPosted = "1" Then
            Button2.Visible = False
            Button1.Visible = False
            Button3.Visible = False
            LinkButton3.Visible = False
        Else
            Button2.Visible = True
            Button1.Visible = True
            Button3.Visible = True
            LinkButton3.Visible = True
        End If

        Label1.Text = "Batch ID: " & ProcessID

      
    End Sub

    Protected Sub GridView3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView3.SelectedIndexChanged
        Dim InmateId As String = GridView3.SelectedValue
        hdnInmateId.Text = InmateId
        ProcessingDetail(InmateId)

        HyperLink2.NavigateUrl = "javascript:_OpenMemo('reports/Transactions.aspx?inmateid=" & InmateId & "')"
        'Dim db As New DB_Work
        'Dim con As wrk_Inmate = db.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = InmateId)
        Dim con As New tbl_wrk_inmate(InmateId)
        Label2.Text = "Inmate: " & con.Book_No & " - " & con.FirstName & " " & con.LastName

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)
        nvc.Add("@InmateID", hdnInmateId.Text)
        Dim Sql As String = "select * from  vwCkProcessing_Ln_WFStatus where ProcessID =  @ProcessID and InmateID = @InmateID and Trans_Code in ('HD','RB') and WFSTATUS in ('C','O')"
        Dim dt34 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        If dt34.Rows.Count = 0 Then
            lblProcessMessage.Text = "A Room and Board Or Home Detention row was not found!"
            lblProcessMessage.CssClass = "SaveConfirmMaroon"
        Else
            lblProcessMessage.Text = ""
        End If

    End Sub


    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim TableID As Integer = GridView1.SelectedValue
        paydetail2.myLineID = TableID
        paydetail2.InmateID = hdnInmateId.Text
        paydetail2.ProcessID = hdnBatchId.Text
        PanelsOff()
        Panel4.Visible = True
        Panel2.Visible = True


    End Sub

    Sub InmateStatus(ByVal ProcessID As Integer, Optional ByVal FilterRecs As String = "N")
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)

        Dim Sql As String = "select A.*,B.FirstName,B.LastName,B.Book_No"
        Sql += " from vw_CKProcess_Temp1_Calculated A,wrk_Inmate B "
        Sql += " where A.ProcessID = @ProcessID"
        Sql += " and A.InmateID = B.InmateID"
        If FilterRecs = "Y" Then
            Sql += " and A.InmateID not in (select Distinct InmateID from ProcessingWF_ln where ProcessID = @ProcessID and Status = 'C')"
        End If

        Sql += " Order By B.LastName,B.FirstName"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        If dt.Rows.Count = 0 Then
            Label3.Visible = True
            Label3.Text = "No records were found. The transactions have already been processed."
            GridView3.Visible = False

        Else
            Label3.Text = dt.Rows.Count & " Rows Returned"
            Label3.CssClass = "labelCommentBlue"
            GridView3.DataSource = dt
            GridView3.DataBind()
            GridView3.Visible = True
        End If

        PanelsOff()
        Panel3.Visible = True


        Sql = "select * from ProcessingWF_ln where ProcessID = @ProcessID and CkProcDBID = -1"
        Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        Dim myCounter As Integer = 0
        For Each row As GridViewRow In GridView3.Rows
            Dim cb As CheckBox = row.FindControl("ckBox")

            Dim RowID As Integer = _
                Convert.ToInt32(GridView3.DataKeys(row.RowIndex).Value)


            For Each w As DataRow In dt2.Rows
                If RowID = w("InmateID") Then
                    cb.Checked = True

                End If
            Next

        Next

    End Sub

    Sub ProcessingDetail(ByVal InmateID As Integer)
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)
        nvc.Add("@InmateID", InmateID)

        Dim Sql As String = "select * from vwCkProcessing_Ln_WFStatus" ' vwCkProcessing_Ln_WFStatus vwProcessingWF_Status_NoClear"
        Sql += " where ProcessID = @ProcessID"
        Sql += " and InmateID = @InmateID"
        Sql += " Order By SeqNbr"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        HyperLink1.NavigateUrl = "javascript:_OpenMemo('inmateinfo.aspx?inmateid=" & InmateID & "')"

        Dim TotalCks As Decimal = 0
        Dim TotalExp As Decimal = 0
        Dim myBal As Decimal = 0

        Dim ContraExp As Decimal = 0
        Dim OkContraExp As Decimal = 0

        Dim okTotalCks As Decimal = 0
        Dim okTotalExp As Decimal = 0
        Dim okmyBal As Decimal = 0
        'For Each x As DataRow In dt.Rows
        '    If x("Trans_Type") = "I" Then
        '        TotalCks += x("PayAmt")

        '        If x("WFStatus") = "O" Then
        '            okTotalCks += x("PayAmt")
        '        End If
        '    ElseIf x("Trans_Type") = "E" Then
        '        TotalExp += x("PayAmt")

        '        If x("WFStatus") = "O" Then
        '            okTotalExp += x("PayAmt")
        '        End If
        '    ElseIf x("Trans_Type") = "A" Then
        '        ContraExp += x("PayAmt")

        '        If x("WFStatus") = "O" Then
        '            OkContraExp += x("PayAmt")
        '        End If
        '    End If


        'Next

        ''normal processing
        'txttotalCks.Text = JNTS.FormatDecimal(TotalCks, 2, "Y")
        ''  txttotalExp.Text = JNTS.FormatDecimal(TotalExp, 2, "Y")
        'myBal = TotalCks - TotalExp + ContraExp
        'okmyBal = okTotalCks - okTotalExp + OkContraExp
        ' txtBalance.Text = JNTS.FormatDecimal(myBal, 2, "Y")

        'txtOkBal.Text = JNTS.FormatDecimal(okmyBal, 2, "Y")
        'txtokTotalCks.Text = JNTS.FormatDecimal(okTotalCks, 2, "Y")
        'txtokTotalExp.Text = JNTS.FormatDecimal(okTotalExp, 2, "Y")

        PanelsOff()
        Panel2.Visible = True

        'If ContraExp <> 0 Then
        '    ' txtContraExp.Text = ContraExp
        '    ' txtOkContraExp.Text = OkContraExp
        '    Panel8.Visible = True
        'End If

        'If myBal < 0 Then
        '    txtBalance.CssClass = "negativebal"
        'Else
        '    txtBalance.CssClass = "posbal"
        'End If

        'If okmyBal < 0 Then
        '    ' txtOkBal.CssClass = "negativebal"
        'Else
        '    ' txtOkBal.CssClass = "posbal"
        'End If

        '///////////////////////////////////////////////////////////////////////////////////////////////////////////////'
        '//////////////////////////////////////////////////////////////////////////////////////////////////////////////

        ' Sql = "select * from vwCkFinal_InmateBalance where InmateID = @InmateID"
        'Sql = "select * from vwCkFinal_InmateBalance_Processing where InmateID = @InmateID"
        'Dim dt22 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        Dim dt34 As DataTable = WrkRelFunctions.ProcessingBalances(InmateID, hdnBatchId.Text)
        GridView5.DataSource = dt34
        GridView5.DataBind()




        '///////////////////////////////////////////////////////////////////////////////////////////////////////////////'
        '//////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ' 2/13/2015 Changed to not reflect a check being processed.
        'Determine if Checkbox should be checked.
        Sql = "select * from vwProcessingWF_Status_NoClear where ProcessID =  @ProcessID and InmateID = @InmateID and Status = 'O'"
        Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)


        'This will process if processing is closed.
        Sql = "select * from vwCkProcessing_Ln_WFStatus_Cleared where InmateID = @InmateID and Status = 'O' and ProcessID =  @ProcessID"
        Dim dt33 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        TotalCks = "0"
        okTotalCks = "0"
        TotalExp = "0"
        okTotalExp = "0"
        ContraExp = "0"
        OkContraExp = "0"
        For Each x As DataRow In dt33.Rows
            If x("Trans_Type") = "I" Then
                TotalCks += x("PayAmt")

                If x("WFStatus") = "C" Then
                    okTotalCks += x("PayAmt")
                End If
            ElseIf x("Trans_Type") = "E" Then
                TotalExp += x("PayAmt")

                If x("WFStatus") = "C" Then
                    okTotalExp += x("PayAmt")
                End If
            ElseIf x("Trans_Type") = "A" Then
                ContraExp += x("PayAmt")

                If x("WFStatus") = "C" Then
                    OkContraExp += x("PayAmt")
                End If
            End If
        Next

        txttotalCks.Text = JNTS.FormatDecimal(TotalCks, 2, "Y")
        txttotalExp.Text = JNTS.FormatDecimal(TotalExp, 2, "Y")
        myBal = TotalCks - TotalExp + ContraExp
        okmyBal = okTotalCks - okTotalExp + OkContraExp
        txtBalance.Text = JNTS.FormatDecimal(myBal, 2, "Y")

        'txtOkBal.Text = JNTS.FormatDecimal(okmyBal, 2, "Y")
        'txtokTotalCks.Text = JNTS.FormatDecimal(okTotalCks, 2, "Y")
        'txtokTotalExp.Text = JNTS.FormatDecimal(okTotalExp, 2, "Y")

        If ContraExp <> 0 Then
            txtContraExp.Text = ContraExp
            ' txtOkContraExp.Text = OkContraExp
            Panel8.Visible = True
        End If

        If myBal < 0 Then
            txtBalance.CssClass = "negativebal"
        Else
            txtBalance.CssClass = "posbal"
        End If

        If okmyBal < 0 Then
            ' txtOkBal.CssClass = "negativebal"
        Else
            ' txtOkBal.CssClass = "posbal"
        End If


        Sql = "select * from vwProcessingWF_Status_NoClear where ProcessID =  @ProcessID and InmateID = @InmateID and Status = 'X'"
        Dim dt3 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        For Each row As GridViewRow In GridView1.Rows
            Dim cb As CheckBox = row.FindControl("ckBox")
            Dim cb3 As CheckBox = row.FindControl("ckCancel")

            Dim RowID As Integer = _
                Convert.ToInt32(GridView1.DataKeys(row.RowIndex).Value)

            For Each w As DataRow In dt2.Rows
                If RowID = w("CkProcDBID") Then
                    cb.Checked = True
                End If


            Next

            For Each w As DataRow In dt3.Rows
                If RowID = w("CkProcDBID") Then
                    cb3.Checked = True
                End If
            Next

        Next


    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'CalculateBatch()
        ' GetBatch(hdnBatchId.Text, "Z")
        PanelsOff()
        Panel2.Visible = True

        Dim nvc As New NameValueCollection
        Dim sql As String = ""
        nvc.Add("@ProcessID", hdnBatchId.Text)
        nvc.Add("@InmateID", hdnInmateId.Text)

        sql = "select * from vwProcessingWF_Status where ProcessID =  @ProcessID and InmateID = @InmateID and Status = 'O'"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        sql = "select * from vwProcessingWF_Status where ProcessID =  @ProcessID and InmateID = @InmateID and Status = 'X'"
        Dim dt3 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim counter As Integer = 0
        For Each row As GridViewRow In GridView1.Rows
            ' Access the CheckBox
            Dim cb2 As CheckBox = row.FindControl("ckBox")
            If cb2.Checked = True Then
                Dim productID As Integer = _
                Convert.ToInt32(GridView1.DataKeys(row.RowIndex).Value)

                nvc.Clear()
                nvc.Add("@CkProcDBID", productID)
                nvc.Add("@ProcessID", hdnBatchId.Text)
                nvc.Add("@InmateID", hdnInmateId.Text)
                nvc.Add("@Status", "O")
                nvc.Add("@Effdate", Date.Now)

                sql = "Insert into ProcessingWF_Ln(CkProcDBID,ProcessID,InmateID,Status,EffDate) "
                sql += " Values (@CkProcDBID,@ProcessID,@InmateID,@Status,@Effdate)"

                'See if the row is already posted.
                counter = 0
                For Each w As DataRow In dt2.Rows
                    If w("ckprocdbid") = productID Then
                        counter = 1
                    End If
                Next

                If counter = 0 Then
                    JNTS.QueryExec(sql, "db.dsn", nvc)
                End If


            End If


            Dim cb3 As CheckBox = row.FindControl("ckCancel")
            If cb3.Checked = True Then
                Dim productID As Integer = _
                Convert.ToInt32(GridView1.DataKeys(row.RowIndex).Value)

                nvc.Clear()
                nvc.Add("@CkProcDBID", productID)
                nvc.Add("@ProcessID", hdnBatchId.Text)
                nvc.Add("@InmateID", hdnInmateId.Text)
                nvc.Add("@Status", "X")
                nvc.Add("@Effdate", Date.Now)

                sql = "Insert into ProcessingWF_Ln(CkProcDBID,ProcessID,InmateID,Status,EffDate) "
                sql += " Values (@CkProcDBID,@ProcessID,@InmateID,@Status,@Effdate)"


                'See if the row is already posted.
                counter = 0
                For Each w As DataRow In dt3.Rows
                    If w("ckprocdbid") = productID Then
                        counter = 1
                    End If
                Next

                Dim rowtype As String = row.Cells(6).Text
                If rowtype <> "I" Then
                    'Don't allow the cancelling of Income. 9/22/2015
                    If counter = 0 Then
                        JNTS.QueryExec(sql, "db.dsn", nvc)
                    End If
                End If


            End If


        Next

        ProcessingDetail(hdnInmateId.Text)


        nvc.Clear()
        nvc.Add("@ProcessID", hdnBatchId.Text)
        nvc.Add("@InmateID", hdnInmateId.Text)
        sql = "select * from  vwCkProcessing_Ln_WFStatus where ProcessID =  @ProcessID and InmateID = @InmateID and Trans_Code in ('HD','RB') and WFSTATUS in ('C','O')"
        Dim dt34 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        If dt34.Rows.Count = 0 Then
            lblProcessMessage.Text = "A Room and Board Or Home Detention row was not found!"
            lblProcessMessage.CssClass = "SaveConfirmMaroon"
        Else
            lblProcessMessage.Text = ""
        End If


    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", hdnBatchId.Text)

        Dim Sql As String = ""
        Sql = "select * from ProcessingWF_ln where ProcessID = @ProcessID and CkProcDBID = -1"
        Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        Dim counter As Integer = 0
        For Each row As GridViewRow In GridView3.Rows
            Dim cb3 As CheckBox = row.FindControl("ckBox")
            If cb3.Checked = True Then
                Dim InmateID As Integer = _
                Convert.ToInt32(GridView3.DataKeys(row.RowIndex).Value)

                nvc.Clear()
                nvc.Add("@CkProcDBID", "-1")
                nvc.Add("@ProcessID", hdnBatchId.Text)
                nvc.Add("@InmateID", InmateID)
                nvc.Add("@Status", "O")
                nvc.Add("@Effdate", Date.Now)

                Sql = "Insert into ProcessingWF_Ln(CkProcDBID,ProcessID,InmateID,Status,EffDate) "
                Sql += " Values (@CkProcDBID,@ProcessID,@InmateID,@Status,@Effdate)"


                'See if the row is already posted.
                counter = 0
                For Each w As DataRow In dt2.Rows
                    If w("InmateID") = InmateID Then
                        counter = 1
                    End If
                Next

                If counter = 0 Then
                    JNTS.QueryExec(Sql, "db.dsn", nvc)
                End If


            Else
                'Checkbox is not checked. Find out if row needs to be deleted.
                Dim InmateID As Integer = _
               Convert.ToInt32(GridView3.DataKeys(row.RowIndex).Value)

                Dim acounter As Integer = 0
                For Each w As DataRow In dt2.Rows
                    nvc.Clear()
                    nvc.Add("@InmateID", InmateID)
                    nvc.Add("@ProcessID", hdnBatchId.Text)

                    acounter = 0
                    If w("InmateID") = InmateID Then
                        acounter = 1
                    End If

                    If acounter = 1 Then
                        Sql = "Delete from ProcessingWF_ln where ProcessID = @ProcessID and CkProcDBID = -1 and InmateID = @InmateID"
                        JNTS.QueryExec(Sql, "db.dsn", nvc)
                    End If

                Next


            End If
        Next


        JNTS.QueryExec("update wrk_CkProcess_Checks_hdr set createtransactions = '2' where processid = '" & hdnBatchId.Text & "'", "db.dsn")

    End Sub

   

 
    Protected Sub UCEventHandler2() Handles paydetail2.IWasSaved
        PanelsOff()
        Panel2.Visible = True
        ProcessingDetail(hdnInmateId.Text)

    End Sub
   
    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        LoadGrid()
        PanelsOff()
        Panel1.Visible = True
        Label1.Text = ""


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        InmateStatus(hdnBatchId.Text)
        Label2.Text = ""

    End Sub

    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        Dim TableID As Integer = "0"
        paydetail2.myLineID = TableID
        paydetail2.InmateID = hdnInmateId.Text
        paydetail2.ProcessID = hdnBatchId.Text
        PanelsOff()
        Panel4.Visible = True
        Panel2.Visible = True

    End Sub

    Protected Sub lnkCloseBatch_Click(sender As Object, e As EventArgs) Handles lnkCloseBatch.Click
        OpenGrid()

    End Sub

    Protected Sub GridView4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView4.SelectedIndexChanged
        Dim nvc As New NameValueCollection
        nvc.Add("@Runctnl", GridView4.SelectedValue)

        'Check to see if check numbers have been assigned.  If yes the batch is completed.
        Dim iscompleted As String = "select * from wrk_CkProcess_Checks_Hdr where Processid = @Runctnl"
        Dim dt As DataTable = JNTS.QueryDataTable(iscompleted, "db.dsn", nvc)


        If dt.Rows.Count = 1 Then

            For Each x As DataRow In dt.Rows
                If x("createtransactions") > 1 And x("createvendors") = 1 And x("createchecknbrs") = 1 Then
                    iscompleted = "Y"
                End If
            Next

            If iscompleted = "Y" Then
                Dim sql As String = "Update wrk_runctnl set EffDTClosed = GETDATE(), BatchStatus = 'C' where ProcessID = @Runctnl"
                JNTS.QueryExec(sql, "db.dsn", nvc)

                sql = "update sp_Xlat set Value_Text = 'C' where XlatDBID = (Select FrequencyID from wrk_runctnl where ProcessID = @Runctnl )"
                JNTS.QueryExec(sql, "db.dsn", nvc)

                OpenGrid()
            Else
                Panel6.Visible = False
                Panel5.Visible = True
            End If
           
        Else
            'The batch cannot be closed because processing has not been completed.
            Panel6.Visible = False
            Panel5.Visible = True

        End If

    End Sub

    Protected Sub LinkButton5_Click(sender As Object, e As EventArgs) Handles LinkButton5.Click
        Response.Redirect("chkrunctnl.aspx")
    End Sub

    Protected Sub lnkNewBatch_Click(sender As Object, e As EventArgs) Handles lnkNewBatch.Click
        ' Response.Redirect("chkrunctnl.aspx")

        InmateStatus(hdnBatchId.Text, "Y")

    End Sub

    Protected Sub LinkButton4_Click(sender As Object, e As EventArgs) Handles LinkButton4.Click
        Dim processid As Integer = hdnBatchId.Text
        'Dim db As New DB_Work
        'Dim con As wrk_RunCtnl = db.wrk_RunCtnl.FirstOrDefault(Function(m) m.ProcessID = processid)
        Dim con As New tbl_wrk_RunCtnl(processid)

        WrkRelFunctions.PopulateChecks(hdnBatchId.Text, con.FrequencyID, con.StartDate, con.AccrueThruDt)
        WrkRelFunctions.PopulateAccruals(hdnBatchId.Text, con.FrequencyID, con.StartDate, con.AccrueThruDt)
        WrkRelFunctions.PopulateSchedule(hdnBatchId.Text, con.FrequencyID, con.StartDate, con.AccrueThruDt)
        '  WrkRelFunctions.CleanTransactions(processid)

        InmateStatus(hdnBatchId.Text)

        Panel3.Visible = True

        Label1.Text = "Batch ID: " & processid



        '/////////////////////
        'Update flag on check header
        'Dim con2 As wrk_CkProcess_Checks_Hdr = db.wrk_CkProcess_Checks_Hdr.First(Function(m) m.Processid = processid)
        'con2.createtransactions = "1"
        'db.SaveChanges()
        '

        JNTS.QueryExec("update wrk_CkProcess_Checks_hdr set createtransactions = '1' where processid = '" & processid & "'", "db.dsn")
        'Transactions are in a processing status.


    End Sub

    Protected Sub LinkButton6_Click(sender As Object, e As EventArgs) Handles LinkButton6.Click
        Response.Redirect("Default2.aspx?menuid=14")
    End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        PanelsOff()
        Panel2.Visible = True

        Dim nvc As New NameValueCollection
        Dim sql As String = ""
        nvc.Add("@ProcessID", hdnBatchId.Text)
        nvc.Add("@InmateID", hdnInmateId.Text)

        sql = "Insert into ProcessingWF_Ln(CkProcDBID,ProcessID,InmateID,Status,EffDate) "
        sql += "select CkprocDBID,ProcessID,InmateID,'O' as Status,GetDate() as EffDate from wrk_CKProcess_Temp1 where ProcessID = @ProcessID and inmateid = @InmateID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        ProcessingDetail(hdnInmateId.Text)
    End Sub

    Protected Sub LinkButton7_Click(sender As Object, e As EventArgs) Handles LinkButton7.Click
        PanelsOff()
        Panel9.Visible = True
        Batchadjustment1.myBatchID = hdnBatchId.Text



    End Sub

    Protected Sub UCEventHandler22() Handles Batchadjustment1.IWasSaved
        InmateStatus(hdnBatchId.Text)
        Label2.Text = ""

        PanelsOff()
        Panel9.Visible = True

    End Sub

    Protected Sub UCEventHandler23() Handles Batchadjustment1.IReturned
        PanelsOff()
        Panel3.Visible = True

    End Sub

End Class
