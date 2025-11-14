
Partial Class ChkRunCtnl
    Inherits System.Web.UI.Page
    ' Dim db As New DB_Work

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Pagedefaults()
            Panelsoff()
            HyperLink1.NavigateUrl = "javascript:_OpenMemo2('reports/ProcessingChecks.aspx?batchid=1284ft22')"

            Dim dt As DataTable = JNTS.QueryDataTable("select * from wrk_PayCalendar where Status = 'O'", "db.dsn")
            'Dim dt2 As DataTable = JNTS.QueryDataTable("select * from vwReceipts_WF where processstatus = 'd'", "db.dsn")


            If dt.Rows.Count > 0 Then
                Label4.Text = "A processing batch is open.<br /> Click batch listing and close open batches in order to open a new batch."
                Label4.CssClass = "SaveConfirmGreen"
                Panel3.Visible = True
                'ElseIf dt2.Rows.Count = 0 Then
                '    Label4.Text = "There are no check deposits to be processed."
                '    Label4.CssClass = "SaveConfirmGreen"
                '    Panel3.Visible = True
            Else
                Panel1.Visible = True


                Dim nvc As New NameValueCollection
                nvc.Add("@CalendarID", "115")
                Dim sql As String = "select * from vwPayCalendar where CalendarID = @CalendarID and Status = 'P' and PayID = (select min(PayID) from wrk_PayCalendar where CalendarID = @CalendarID and Status = 'P')"
                ' Dim myTempDate As DateTime = JNTS.QuerySelectValue(sql, "db.dsn", nvc) 'Create the next start date.

                Dim dt34 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
                Dim startDate As DateTime = Date.Now
                Dim EndDate As DateTime = Date.Now
                Dim temp As Integer = "0"

                For Each x As DataRow In dt34.Rows
                    temp = (x("NbrDays") - 1) * -1
                    startDate = JNTS.DateAdd(x("ProcessDate"), "days", temp)
                    EndDate = x("ProcessDate")
                    hdnPayID.Text = x("PayID")
                Next


                txtStartDate.Text = JNTS.FormatDate(startDate, "mm/dd/yyyy")
                txtAccrueThruDt.Text = JNTS.FormatDate(EndDate, "mm/dd/yyyy")



                'Check to see if there are any checks available for processing.
                Dim ckdt As DataTable = JNTS.QueryDataTable("select * from vwReceipts_WF where processstatus = 'D'", "db.dsn")
                Dim ckCount As Integer = ckdt.Rows.Count
                Dim ckTotal As Decimal = "0"

                For Each x As DataRow In ckdt.Rows
                    ckTotal += x("CkAmt")
                Next

                If ckCount = 0 Then
                    lblCntChecks.Text = "ZERO Checks are available for processing<br>Complete the deposit before processing this step."
                    lblCntChecks.CssClass = "SaveConfirmMaroon"
                    Button1.Visible = False
                Else
                    lblCntChecks.Text = ckCount & " Checks will be imported for processing totaling $" & JNTS.FormatDecimal(ckTotal, 2, "Y")
                    lblCntChecks.CssClass = "SaveConfirmMaroon"
                    Button1.Visible = True
                End If
                
            End If

        End If
    End Sub

    Sub Pagedefaults()
        Dim sql As String = "select * from vwPayFrequency Order By OrderByNbr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        ddProcessPrd.DataSource = dt
        ddProcessPrd.DataBind()

        ddProcessPrd.Text = "0"
    End Sub

    Sub Panelsoff()
        Panel2.Visible = False
        Panel3.Visible = False
        Panel1.Visible = False
        Panel3hiddenvalues.Visible = False
        LinkButton3.Visible = False

    End Sub

    Protected Sub ddProcessPrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddProcessPrd.SelectedIndexChanged
        'Dim con As vwPayFrequency = db.vwPayFrequencies.FirstOrDefault(Function(m) m.XlatDBID = ddProcessPrd.Text)



        Dim nvc As New NameValueCollection
        nvc.Add("@CalendarID", ddProcessPrd.Text)
        Dim sql As String = "select * from vwPayCalendar where CalendarID = @CalendarID and Status = 'P' and PayID = (select min(PayID) from wrk_PayCalendar where CalendarID = @CalendarID and Status = 'P')"
        ' Dim myTempDate As DateTime = JNTS.QuerySelectValue(sql, "db.dsn", nvc) 'Create the next start date.

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim startDate As DateTime = Date.Now
        Dim EndDate As DateTime = Date.Now
        Dim temp As Integer = "0"

        For Each x As DataRow In dt.Rows
            temp = (x("NbrDays") - 1) * -1
            startDate = JNTS.DateAdd(x("ProcessDate"), "days", temp)
            EndDate = x("ProcessDate")
            hdnPayID.Text = x("PayID")
        Next


        txtStartDate.Text = JNTS.FormatDate(startDate, "mm/dd/yyyy")
        txtAccrueThruDt.Text = JNTS.FormatDate(EndDate, "mm/dd/yyyy")


        'Dim ProcessStatus As String = "Closed"
        'If con.Status = "C" Then
        '    ProcessStatus = "Current status is Closed/Completed"
        'Else
        '    ProcessStatus = "Period is currently being processed."
        'End If
        'lblProcessPrd.Text = ProcessStatus
        'lblProcessPrd.CssClass = "labelCommentBlue"
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblPostMsg.Text = ""
        'Label2.Text = ""
        'Label1.Text = ""

        Dim tempStart As DateTime = Date.Now


        'If hdnstatus.Text = "O" Then
        '    lblPostMsg.Text = "The Period is already open for processing.<br>  If process is complete close the period and repopen a new period."
        '    lblPostMsg.CssClass = "SaveConfirmMaroon"
        'ElseIf JNTS.ValidateIsDate(txtAccrueThruDt.Text) = False Then
        '    Label2.Text = "The accrue thru date is not valid."
        '    Label2.CssClass = "labelCommentBlue"
        'ElseIf JNTS.ValidateIsDate(txtStartDate.Text) = False Then
        '    Label1.Text = "The start date is not valid."
        '    Label1.CssClass = "labelCommentBlue"
        'Else


        'Get the last processing period.
        ' Dim con2 As sp_Xlat = db.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "CheckProcessID")
        Dim con2 As New tbl_sp_xlat("SysDefaults", "CheckProcessID")
        Dim runID As Integer = con2.Value_Integer + 1
        con2.Value_Integer = runID
        con2.SaveChangesUpdate()

        hdnBatchId.Text = runID 'set the hidden value of the batch for processing.
        hdnFrequency.Text = ddProcessPrd.Text 'Set the processing group.
        hdnStart.Text = txtStartDate.Text
        hdnEnd.Text = txtAccrueThruDt.Text


        'create the run control
        ' Dim con As New wrk_RunCtnl
        Dim con As New tbl_wrk_RunCtnl
        con.AccrueThruDt = txtAccrueThruDt.Text
        con.BatchStatus = "O" 'Open or Closed/Completed
        con.EffDTOpen = Date.Now
        con.FrequencyID = "115" ' ddProcessPrd.Text
        con.ProcessID = runID ' runID 'Run query to get this number
        con.StartDate = txtStartDate.Text
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.SaveChangesInsert()

        'Flag the processing period as open.
        'WOrk to make this updated not needed. Use Paycalendar as the control.
        ' Dim con3 As sp_Xlat = db.sp_Xlat.First(Function(m) m.TranslateName = "Payperiods" And m.XlatDBID = ddProcessPrd.Text)
        Dim con3 As New tbl_sp_xlat("115")
        con3.Value_Text = "O"
        con3.Lstupdt = txtAccrueThruDt.Text
        con3.SaveChangesUpdate()

        JNTS.QueryExec("update wrk_PayCalendar set Status = 'O' where Payid = " & hdnPayID.Text, "db.dsn")


        'Create the processing hdr record to track posting process.
        'Dim con34 As New wrk_CkProcess_Checks_Hdr
        'con34.CheckEndNbr = "0"
        'con34.CheckEndNbr = "0"
        'con34.ProcessStatus = "A"
        'con34.Processid = runID
        'con34.CkDate = txtAccrueThruDt.Text
        'con34.ProcessorID = JNTS.CookieGetValue("WrkLogID")
        'con34.ProcessDt = Date.Now
        'con34.createtransactions = "0"
        'con34.createvendors = "0"
        'con34.createchecknbrs = "0"
        'db.wrk_CkProcess_Checks_Hdr.AddObject(con34)
        'db.SaveChanges()

        Dim nvc As New NameValueCollection
        nvc.Add("@BatchID", runID)
        nvc.Add("@CheckDate", txtAccrueThruDt.Text)
        nvc.Add("@ProcessorID", JNTS.CookieGetValue("WrkLogID"))

        Dim Sql As String = " insert into wrk_CkProcess_Checks_hdr(CheckStartNbr,CheckEndNbr,ProcessStatus,ProcessID,CkDate,ProcessorID,ProcessDt,createtransactions,createvendors,createchecknbrs,PosPayFile)"
        Sql += " values('0','0','A',@BatchID,@CheckDate,@ProcessorID,getdate(),'0','0','0','0')"
        JNTS.QueryExec(Sql, "db.dsn", nvc)

        Panelsoff()
        Panel2.Visible = True

        WrkRelFunctions.PopulateSchedule(runID, ddProcessPrd.Text, txtStartDate.Text, txtAccrueThruDt.Text)
        WrkRelFunctions.PopulateChecks(runID, ddProcessPrd.Text, txtStartDate.Text, txtAccrueThruDt.Text)
        '  WrkRelFunctions.PopulateAccruals(runID, ddProcessPrd.Text, txtStartDate.Text, txtAccrueThruDt.Text)

        '///////////////////////////////////////////////////////////////////////////////////////////////////
        'Update Balance of account with Remaining amounts.  Loops the inmates with checks being processed.
        Dim InmateID As String = ""
        nvc.Add("@Runid", runID)
        Sql = "select Distinct InmateID,Processid from wrk_CkProcess_temp1 where Processid = @Runid and Trans_Code = 'C'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim ReturnString As String = ""

        For Each q As DataRow In dt.Rows
            InmateID = q("InmateID")
            ReturnString = WrkRelFunctions.BalanceofAcct(InmateID, runid)
        Next
        'End balance of account updates.
        '///////////////////////////////////////////////////////////////////////////////////////////////////


        '///////////////////////////////////////////////////////////////////////////////////////////////////
        'Auto post the Accrual for Room and Board and mark room and board ok to pay.
        WrkRelFunctions.AddRBAccrual(runID)  'THis applies only to inmates without a check deposit.
        WrkRelFunctions.AddHDAccrual(runID)  'THis applies only to inmates without a check deposit. Home Detention accrual
        WrkRelFunctions.StartingBalances(runID) 'Get the Starting balances for Security Deposit, Balance Hold and Arrearages
        WrkRelFunctions.DepostExpenses(runID) 'Set starting balance for Expenses and Deposits for the current work release period.
        '///////////////////////////////////////////////////////////////////////////////////////////////////
        WrkRelFunctions.ClearRB(runID) 'Clear all room and board as process.

        JNTS.QueryExec("update wrk_CkProcess_Checks_hdr set createtransactions = '1' where processid = '" & runID & "'", "db.dsn")



        Dim tempEnd As DateTime = Date.Now
        Dim tempDiff As Decimal = JNTS.DateDiff(tempStart, tempEnd, "minutes")

        lblConfirm.Text = "Batch " & runID & " has been created."
        lblConfirm.Text += "<br><br>Run Time: " & tempDiff
        lblConfirm.CssClass = "SaveConfirmGreen"

        Label3.Visible = False
        LinkButton1.Visible = True
        txtAccrueThruDt.Text = ""
        ddProcessPrd.Text = "0"
        txtStartDate.Text = ""

        'End If

    End Sub


    Sub PopulateChecks(ByVal BatchID As String, ByVal ProcesssingGrp As String, ByVal StartDate As String, ByVal EndDate As String)
        Dim myDBID As String = JNTS.CookieGetValue("WrkDBID")
        Dim myName As String = JNTS.CookieGetValue("WrkLogID")

        Dim sql As String = ""
        '--populate step 1 Put the checks received into the Processing temp tables.
        sql = " insert into wrk_CKProcess_Temp1(ProcessID,Schdid,acct_id,trans_code,inmateid,trans_amt,trans_note,processstatus,trans_type,updtby,processdt,SeqNbr,Case_No)"
        sql += " select '" & BatchID & "' as RunCtnlDB,RecptID as Schdid,Book_No as acct_id,ReferenceInfo as TransCode,InmateID,CkAMt,Notes,'P' as processstatus,'I' as TransType,'" & myName & "' as Updtby,getdate(),'0' as SeqNbr,'' as Case_No"
        sql += " from vwReceipts_WF where processstatus = 'D'"
        sql += " and InmateID in (select InmateID from vwInmate_WR_Current where PayFreq = '" & ProcesssingGrp & "' and WR_Began <= '" & StartDate & "' and Wr_End >= '" & EndDate & "')"
        JNTS.QueryExec(sql, "db.dsn")

        '--Step 2 populate the check workflow into a processing status. Pulls the Deposit row and copies it into a processing row.
        sql = " Insert into wrk_Receipt_WF(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " Select InmateID,RecptID,'P' as ProcessStatus,'" & BatchID & "' as ProcessID,getdate() as EffDate,'" & myDBID & "' as UpdtBy"
        sql += " from wrk_Receipt_WF where ProcessStatus = 'D'"
        sql += " and RecptID in (Select RecptID from vwReceipts_WF where Processstatus = 'D')"
        sql += " and InmateID in (select InmateID from vwInmate_WR_Current where PayFreq = '" & ProcesssingGrp & "' and WR_Began <= '" & StartDate & "' and Wr_End >= '" & EndDate & "')"
        JNTS.QueryExec(sql, "db.dsn")


    End Sub

    Sub PopulateSchedule(ByVal BatchID As String, ByVal ProcesssingGrp As String, ByVal StartDate As String, ByVal EndDate As String)
        Dim myDBID As String = JNTS.CookieGetValue("WrkDBID")
        Dim myName As String = JNTS.CookieGetValue("WrkLogID")
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcesssingGrp", ProcesssingGrp)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)
        'This gets the group of people to be processed

        sql = "select * from vwInmate_WR_Current where PayFreq = @ProcesssingGrp and WR_Began <= @StartDate and Wr_End >= @EndDate"
        sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate)"


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim WRBegin As String = ""
        Dim WREnd As String = ""
        Dim CKrunFirst As String = ""
        Dim CKRunLast As String = ""
        Dim WRID As String = ""
        Dim InmateID As String = ""

        For Each x As DataRow In dt.Rows
            'Do the calculations and insert into wrk_CKProcess_Temp1 to start processing.
            'inmateID,wr_began,wr_end,ckrunfirst,ckrunlast
            WRBegin = x("wr_began")
            WREnd = x("wr_end")
            CKrunFirst = x("ckrunfirst")
            CKRunLast = x("ckrunlast")
            WRID = x("WRID")
            InmateID = x("InmateID")

            nvc.Clear()
            nvc.Add("@WRID", WRID)
            nvc.Add("@InmateID", InmateID)
            nvc.Add("@ProcesssingGrp", ProcesssingGrp)
            nvc.Add("@StartDate", StartDate)
            nvc.Add("@EndDate", EndDate)

            sql = "select * from wrk_Inmate_PaySched where WRID = @WRID and InmateID = @InmateID"
            sql += " and (PrdStart <= @StartDate and PrdEnd >= @EndDate"
            sql += " Or (PrdStart >= @StartDate and PrdStart <= @EndDate)"
            sql += " or (PrdEnd >= @StartDate and PrdEnd <= @EndDate))"

            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            'TransCode,Sequence,AcctID,CourtID,PrdAmount,TotalAmount,PrdEnd,PrdStart

            For Each y As DataRow In dt2.Rows
                InsertProcessingTable(hdnBatchId.Text, StartDate, EndDate, y("TransCode"), y("Sequence"), y("AcctID"), y("CourtID"), y("PrdAmount"), y("TotalAmount"), y("InmateID"), y("PrdStart"), y("PrdEnd"), y("Comments"), y("WRID"), y("schdid"))
            Next

        Next


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click

        'This is being used for testing purposes.  Delete or Rem out when complete.
        Dim tempStart As DateTime = Date.Now

        Dim processid As Integer = hdnBatchId.Text
        'Dim db As New DB_Work
        'Dim con As wrk_RunCtnl = db.wrk_RunCtnl.FirstOrDefault(Function(m) m.ProcessID = processid)
        Dim con As New tbl_wrk_RunCtnl(processid)

        WrkRelFunctions.PopulateChecks(hdnBatchId.Text, con.FrequencyID, con.StartDate, con.AccrueThruDt)
        WrkRelFunctions.PopulateAccruals(hdnBatchId.Text, con.FrequencyID, con.StartDate, con.AccrueThruDt)
        WrkRelFunctions.PopulateSchedule(hdnBatchId.Text, con.FrequencyID, con.StartDate, con.AccrueThruDt)


        Dim tempEnd As DateTime = Date.Now
        Dim tempDiff As Decimal = JNTS.DateDiff(tempStart, tempEnd, "minutes")

        lblConfirm.Text = "Transactions have been populated for processing."
        lblConfirm.Text += "<br><br>Total page load time: " & tempDiff

        LinkButton3.Visible = True
        LinkButton1.Visible = False


    End Sub

    Public Shared Function InsertProcessingTable(ByVal ProcessID As String, ByVal ProcessStartDt As DateTime, ByVal ProcessEndDt As DateTime, _
                                                 ByVal TransCode As String, ByVal Sequence As String, ByVal AcctID As String, _
                                                 ByVal CourtID As String, ByVal PrdAmount As Decimal, ByVal TotalAmount As Decimal, ByVal InmateID As String, _
                                                 ByVal PrdEnd As DateTime, ByVal PrdStart As DateTime, ByVal Comments As String, ByVal WRID As String, ByVal SchdID As String, Optional Case_No As String = "") As String

        Dim Postamt As Decimal = PrdAmount
        Dim ProcessDays As Integer = JNTS.DateDiff(ProcessStartDt, ProcessEndDt, "days")
        'Special Processing Code Logic
        If TransCode = "RB" Then
            Postamt = Postamt * ProcessDays
        End If


        'Dim db As New DB_Work
        'Dim con As New wrk_CKProcess_Temp1
        Dim con As New tbl_wrk_CKProcess_Temp1(0)
        con.Acct_id = AcctID
        con.InmateID = InmateID
        con.ProcessDT = Date.Now
        con.ProcessID = ProcessID
        con.ProcessStatus = "P" 'Status is Pending to start the process.
        con.Schdid = SchdID
        con.Trans_Amt = Postamt
        con.Trans_Code = TransCode
        con.Trans_Note = Comments
        con.SeqNbr = Sequence
        con.ReturnCk = "N"
        con.Case_No = Case_No
        con.Trans_Type = "E" 'Expense = E and Increase Bal/Check = I
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.SaveChangesInsert()

        Dim TempID As Integer = con.CKProcDBID

        Dim con2 As New tbl_ProcessingWF_Ln()
        con2.ProcessID = ProcessID
        con2.InmateID = InmateID
        con2.Status = "P"
        con2.EffDate = Date.Now
        con2.CkProcDBID = TempID
        con.SaveChangesInsert()


        'CourtID,TotalAmount,PrdEnd,PrdStart,WRID

        Return "Insert"
    End Function

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Response.Redirect("ProcessBatch.aspx")
    End Sub

    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        Response.Redirect("ProcessBatch.aspx")
    End Sub

    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        Response.Redirect("ProcessBatch.aspx?myprocessid=" & hdnBatchId.Text)
        'Process the batch after populating the transactions.
    End Sub

    Protected Sub LinkButton4_Click(sender As Object, e As EventArgs) Handles LinkButton4.Click
        Response.Redirect("Default2.aspx?menuid=14")
    End Sub

    Protected Sub LinkButton5_Click(sender As Object, e As EventArgs) Handles LinkButton5.Click
        Response.Redirect("Default2.aspx?menuid=14")
    End Sub

    Protected Sub HyperLink1_Load(sender As Object, e As EventArgs) Handles HyperLink1.Load
        HyperLink1.NavigateUrl = "javascript:_OpenMemo2('reports/ProcessingChecks.aspx?batchid=1284ft22')"
    End Sub
End Class
