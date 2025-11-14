Imports Microsoft.VisualBasic

Public Class WrkRelFunctions
    Dim mNos(99) As String
    Dim strAmount As String

    Public Shared Function ModEval(ByVal CheckDate As DateTime, ByVal ReportDate As DateTime) As String
        'Logic to get the date of Friday.  Evaluate check date to Friday to Friday.
        Dim TodayNbr As Integer = ReportDate.DayOfWeek
        Dim nbrdays As Integer = 0

        If TodayNbr <= 5 Then
            nbrdays = 5 - TodayNbr
        ElseIf TodayNbr = 6 Then
            nbrdays = 7
        Else
            nbrdays = 6
        End If

        Dim Friday As DateTime = JNTS.DateAdd(Today, "days", nbrdays) 'Returns the date for Friday based on date of report.

        Dim CheckDayofWeek As Integer = CheckDate.DayOfWeek
        Dim CkNbrDays As Integer = 0

        If CheckDayofWeek <= 5 Then
            CkNbrDays = 5 - CheckDayofWeek
        ElseIf TodayNbr = 6 Then
            CkNbrDays = 7
        Else
            CkNbrDays = 6
        End If

        Dim CheckFriday As DateTime = JNTS.DateAdd(CheckDate, "days", CkNbrDays) 'returns the friday of first check.



        Dim Modays As Integer = JNTS.DateDiff(CheckFriday, ReportDate, "days") 'Get the number of days from Friday of first check to processing date.

        Dim x As Integer = Modays Mod 2


        Return x
    End Function

    Public Shared Function ClearingConfirm(ByVal TranCode As String) As Boolean
        Dim nvc As New NameValueCollection
        nvc.Add("@TranCode", TranCode)
        Dim sql As String = "select * from sp_xlat where TranslateName = 'ClearingException' and Value_text = @TranCode"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim isitThere As Boolean = False

        If Dt.Rows.Count > 0 Then
            isitThere = True
        End If

        Return isitThere
    End Function

    Public Shared Function N4CreateFile(ByVal ProcessID As String, Optional NewLoc As String = "0") As String

        Dim q As New SysDefaults
        Dim CurTime As String = JNTS.FormatDate(Date.Now, "yyyymmdd")
        Dim FileName As String = "N4WR_PositivePay"
        Dim FileExt As String = ".csv"
        Dim DestinationLoc As String = "" '"\\wh-inforproc01\PosPay_Incoming\" & FileName & FileExt
        'Dim DestinationLoc As String = q.POSFileLoc & FileName & FileExt
        Dim DestinationBackupName As String = "" ' "D:\ApplicationDataStorage\WorkRelease\ProgramHist\" & FileName & "_" & CurTime & FileExt
        Dim AcctNbr As String = q.POSAcctNbr

        If NewLoc = "0" Then
            DestinationLoc = q.POSFileLoc & FileName & FileExt
        Else
            DestinationLoc = NewLoc & FileName & FileExt
        End If

        If NewLoc = "0" Then
            DestinationBackupName = q.POSFileLoc & "N4ProgramHist\" & FileName & "_" & CurTime & FileExt
        Else
            DestinationBackupName = NewLoc & "N4ProgramHist\" & FileName & "_" & CurTime & FileExt
        End If

        ' Label1.Text = "dd" & q.POSFileLoc
        Dim Filefolder As String = ""
        If NewLoc = "0" Then
            Filefolder = q.POSFileLoc & "N4ProgramHist\"
        Else
            Filefolder = NewLoc & "N4ProgramHist\"
        End If
        'Dim filefolder As String = "D:\ApplicationDataStorage\WorkRelease\ProgramHist"
        JNTS.DirectoryAction(filefolder, "create")

        ''  JNTS.FileAction(filefolder, "create")
        Try
            JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)

        Catch ex As Exception

        End Try


        Dim StringToPad As String = " "
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim Sql As String = "SELECT	* FROM	VWCKFINAL_ACCTDETAIL WHERE	PROCESSID = @ProcessID"
        Dim Dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        Dim RecdCnt As Integer = Dt.Rows.Count
        Dim CheckAmt As Decimal = "0"
        Dim CurString As String = ""

        If RecdCnt > 0 Then 'This process only needs to run if checks are available.

            Try
                JNTS.FileAction(DestinationLoc, "delete")
            Catch ex As Exception

            End Try

            Dim ReportTotal As Integer = "0"

            Dim myDate As String = JNTS.FormatDate(Date.Now, "mm") & JNTS.FormatDate(Date.Now, "dd") & JNTS.FormatDate(Date.Now, "yyyy")
            Dim myHeader As String = AcctNbr & "H" & myDate & StringToPad.PadLeft(159, " ")



            JNTS.FileAction(DestinationLoc, "create")

            Dim HeaderRow As String = "f3-Run_Group,f4-Cash_Code,f7-Bank_Trans_Code,F8-Trans_#,f10-Company,f13-Issue_Date,f15-Post_Date,f17-Issue_Trans_Amt,f19-Issue_Base_Amt,f27-Source_Code,f30-Status,f32-Description,User_Field_1,User_Field_2,User_Field_3,User_Field_4,f59-F/C,f60-Sequence,f61-Company,f62-Acct_Unit,f63-Account,f66-Amount"

            JNTS.FileAction(DestinationLoc, "append", "a", HeaderRow) 'no header required
            Dim cnt As Integer = 0
            For Each x As DataRow In Dt.Rows
                cnt += 1
                CheckAmt = x("CkAmount") ' * 100 removed moving the decimal place.  Add in if needed.
                ReportTotal += CheckAmt
                '  CurString = AcctNbr & "O" & JNTS.FormatPadDigits(x("CheckNbr"), "10") & JNTS.FormatPadDigits(CheckAmt, "12") & JNTS.FormatDate(x("CkDate"), "MM") & JNTS.FormatDate(x("CkDate"), "DD") & JNTS.FormatDate(x("CkDate"), "YYYY") & " " & UCase(Mid(x("ACCTNAME"), 1, 50))
                Dim myAcct As String = JNTS.ReplaceString(x("ACCTNAME"), ",", " ")

                CurString = "WR(" & JNTS.FormatDate(Date.Now, "yyyymmdd") & "),1011,WRC," & x("CheckNbr") & ",1000," & JNTS.FormatDate(x("CkDate"), "yyyymmdd") & "," & JNTS.FormatDate(x("CkDate"), "yyyymmdd") & "," & CheckAmt & ",,CL,1,Work Release Check," & x("CheckNbr") & "," & CheckAmt & "," & UCase(myAcct) & "," & x("Acct_ID") & ",A," & x("CheckNbr") & ",1000,77.05.998.999,10080," & CheckAmt & ""
                If cnt <= RecdCnt Then
                    JNTS.FileAction(DestinationLoc, "append", "a", CurString)
                End If


            Next

            ' Dim myFooter As String = AcctNbr & "T" & JNTS.FormatPadDigits(cnt, 10) & JNTS.FormatPadDigits(ReportTotal, 12) & StringToPad.PadLeft(145, " ")
            ' JNTS.FileAction(DestinationLoc, "append", "a", myFooter) not needed.


            ' JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)

            ' Label1.Text = cnt
        End If


        Return "Done"
    End Function


    Public Shared Function CreatePositivePayFile(ByVal ProcessID As String, Optional ByVal NewLoc As String = "0") As String

        Dim q As New SysDefaults
        Dim CurTime As String = JNTS.FormatDate(Date.Now, "yyyymmdd")
        Dim FileName As String = "WR_PositivePay"
        Dim FileExt As String = ".txt"
        'Dim LocalFileLoc As String = "C:\Inetpub\wwwroot\DotNet\Workrelease\Database\" & FileName & FileExt
        Dim DestinationLoc As String = ""
        If NewLoc = "0" Then
            DestinationLoc = q.POSFileLoc & FileName & FileExt
        Else
            DestinationLoc = NewLoc & FileName & FileExt
        End If

        Dim DestinationBackupName As String = ""
        If NewLoc = "0" Then
            DestinationBackupName = q.POSFileLoc & "ProgramHist\" & FileName & "_" & CurTime & FileExt
        Else
            DestinationBackupName = NewLoc & "ProgramHist\" & FileName & "_" & CurTime & FileExt
        End If

        Dim AcctNbr As String = q.POSAcctNbr


        Dim Filefolder As String = ""
        If NewLoc = "0" Then
            Filefolder = q.POSFileLoc & "ProgramHist\"
        Else
            Filefolder = NewLoc & "ProgramHist\"
        End If

        Try

            JNTS.DirectoryAction(filefolder, "create")
            '  JNTS.FileAction(filefolder, "create")
            JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)

        Catch ex As Exception

        End Try


        Dim StringToPad As String = " "
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim Sql As String = "SELECT	* FROM	VWCKFINAL_ACCTDETAIL WHERE	PROCESSID = @ProcessID"
        Dim Dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        Dim RecdCnt As Integer = Dt.Rows.Count
        Dim CheckAmt As Integer = "0"
        Dim CurString As String = ""

        If RecdCnt > 0 Then 'This process only needs to run if checks are available.

            Try
                JNTS.FileAction(DestinationLoc, "delete")
            Catch ex As Exception

            End Try

            Dim ReportTotal As Integer = "0"

            Dim myDate As String = JNTS.FormatDate(Date.Now, "mm") & JNTS.FormatDate(Date.Now, "dd") & JNTS.FormatDate(Date.Now, "yyyy")
            Dim myHeader As String = AcctNbr & "H" & myDate & StringToPad.PadLeft(159, " ")



            JNTS.FileAction(DestinationLoc, "create")
            JNTS.FileAction(DestinationLoc, "append", "a", myHeader)
            Dim cnt As Integer = 0
            For Each x As DataRow In Dt.Rows
                cnt += 1
                CheckAmt = x("CkAmount") * 100
                ReportTotal += CheckAmt
                CurString = AcctNbr & "O" & JNTS.FormatPadDigits(x("CheckNbr"), "10") & JNTS.FormatPadDigits(CheckAmt, "12") & JNTS.FormatDate(x("CkDate"), "MM") & JNTS.FormatDate(x("CkDate"), "DD") & JNTS.FormatDate(x("CkDate"), "YYYY") & " " & UCase(Mid(x("ACCTNAME"), 1, 50))

                If cnt <= RecdCnt Then
                    JNTS.FileAction(DestinationLoc, "append", "a", CurString)
                End If


            Next

            Dim myFooter As String = AcctNbr & "T" & JNTS.FormatPadDigits(cnt, 10) & JNTS.FormatPadDigits(ReportTotal, 12) & StringToPad.PadLeft(145, " ")
            JNTS.FileAction(DestinationLoc, "append", "a", myFooter)


            ' JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)


        End If

        JNTS.QueryExec("update wrk_CkProcess_Checks_hdr set PosPayFile = '1' where processid = '" & ProcessID & "'", "db.dsn")

        Try
            JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)
        Catch ex As Exception

        End Try

        Return "Done"
    End Function



    Public Shared Function PayWeekDecision(ByVal StartDate As DateTime, ByVal EndDate As DateTime) As Boolean
        'If the number of days is in the zero week that means they deposited a check or that a check is due.
        Dim mydate As DateTime = StartDate
        Dim mycalc As DateTime = EndDate
        Dim nbrdays As Integer = JNTS.DateDiff(mydate, mycalc, "days")
        Dim myresult As Decimal = nbrdays Mod 2

        Dim Decision As Boolean = False

        If myresult = 0 Then
            Decision = True
        End If

        Return Decision
    End Function


    Public Shared Function wrkAudit(ByVal tablename As String, ByVal lineid As String, ByVal fieldname As String, ByVal oldvalue As String, ByVal newvalue As String) As String

        Dim con As New tbl_wrk_Audit()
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

    Public Shared Function BalanceTransPayCode(ByVal InmateID As String, ByVal WRID As String) As String
        'THis populates the scheduler table with accounts that are in the transaction table.
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@inmateid", InmateID)
        nvc.Add("@Wrid", wrid)

        sql = "select distinct TransCode as Trans_Code,AcctID as Acct_ID,WRID from  wrk_Inmate_PaySched where inmateid = @inmateid and wrid = @Wrid"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)


        If dt2.Rows.Count = "0" Then

            sql = "select WR_Began,wr_end,Wrid,InmateId from wrk_inmate_wr  where inmateid = @inmateid and wrid = @Wrid"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            Dim startdt As String = ""
            Dim enddt As String = ""

            For Each x As DataRow In dt.Rows
                startdt = x("WR_Began")
                enddt = x("wr_end")
            Next


            sql = "select Trans_Code,Acct_ID,Sum(PayAmt) as AcctTotal  from wrk_CkProcess_Checks_Trans where inmateid = @inmateid and Trans_Code in (select TranCode from vwTransCodes where type = 'E') group by Trans_Code,Acct_ID"
            Dim dt3 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            Dim trans_Trans_Code As String = ""
            Dim trans_AcctID As String = ""
            Dim trans_wrid As String = ""
            Dim TranTotal As String = ""
            Dim setflag As String = "N"
            Dim temp As String = ""
            For Each y As DataRow In dt3.Rows
                Dim con As New tbl_wrk_Inmate_PaySched
                con.AcctID = y("Acct_ID")
                con.CalendarID = "0"
                con.Comments = ""
                con.CourtID = ""
                con.EffDate = Date.Now
                con.InmateID = InmateID
                con.PrdAmount = y("AcctTotal")
                con.PrdEnd = enddt
                con.PrdStart = startdt
                ' con.SchdID = 999
                If y("Trans_Code") = "SD" Then
                    con.Sequence = "1"
                ElseIf ("Trans_Code") = "SK" Then
                    con.Sequence = "2"
                ElseIf ("Trans_Code") = "RB" Or ("Trans_Code") = "HD" Then
                    con.Sequence = "3"
                ElseIf ("Trans_Code") = "BA" Then
                    con.Sequence = "99"
                Else
                    con.Sequence = "90"
                End If

                con.TotalAmount = y("AcctTotal")
                con.TransCode = y("Trans_Code")
                con.Updtby = "System"
                con.WRID = WRID
                con.SaveChangesInsert()

            Next
        End If



        Return "Done"
    End Function

    Public Shared Function ProcessingBalances(ByVal Inmateid As String, ByVal ProcessID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@Inmateid", Inmateid)
        nvc.Add("@ProcessID", ProcessID)
        Dim sql As String = "select InmateID,Accruals,SecurityDeposit,BalanceHold from vwCkFinal_InmateBalance_Temp_ProcessID_Processing where  ProcessID = @ProcessID and InmateID = @Inmateid"
        sql += " union all"
        sql += " select InmateID,Accruals,SecurityDeposit,BalanceHold  from vwCkFinal_InmateBalance_Processing where InmateID = @Inmateid"

        Dim dt1 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim Accruals As Decimal = "0"
        Dim balancehold As Decimal = "0"
        Dim SecurityDeposit As Decimal = "0"
        Dim DateLastProcessed As String = ""

        sql = "select max(CKDate) as LastProcessed from vwCkFinal_InmateDetail where InmateID = @Inmateid and trans_code in ('RB','HD')"
        DateLastProcessed = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

        For Each x As DataRow In dt1.Rows
            Accruals += x("Accruals")
            balancehold += x("balancehold")
            SecurityDeposit += x("SecurityDeposit")
        Next

        Dim Dt As New DataTable
        Dim dr As DataRow
        Dt.Columns.Add("InmateID")
        Dt.Columns.Add("Accruals")
        Dt.Columns.Add("balancehold")
        Dt.Columns.Add("SecurityDeposit")
        Dt.Columns.Add("LastProcessed")

        dr = Dt.NewRow()
        dr.Item("Inmateid") = Inmateid
        dr.Item("Accruals") = Accruals
        dr.Item("balancehold") = balancehold
        dr.Item("SecurityDeposit") = SecurityDeposit

        If DateLastProcessed = "" Then
            dr.Item("LastProcessed") = "Not Found"
        Else
            dr.Item("LastProcessed") = JNTS.FormatDate(DateLastProcessed, "mm/dd/yyyy")
        End If


        Dt.Rows.Add(dr)


        Return Dt
    End Function

    Public Shared Sub PopulateAccruals(ByVal BatchID As String, ByVal ProcesssingGrp As String, ByVal StartDate As String, ByVal EndDate As String)
        Dim myDBID As String = JNTS.CookieGetValue("WrkDBID")
        Dim myName As String = JNTS.CookieGetValue("WrkLogID")
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcesssingGrp", ProcesssingGrp)
        nvc.Add("@BatchID", BatchID)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)

        Dim sql As String = ""
        sql = " insert into wrk_CKProcess_Temp1(ProcessID,Schdid,acct_id,trans_code,inmateid,trans_amt,trans_note,processstatus,trans_type,updtby,processdt,SeqNbr,PayAmt,ReturnCK,Case_No)"
        sql += " select '" & BatchID & "' as RunCtnlDB,'0' as Schdid,Acct_ID,Trans_Code,InmateID,Sum(PayAmt) * -1 as CkAMt,'Liqudation of Arrearage as of " & EndDate & "' as Notes,'P' as processstatus,'A' as TransType,'" & myName & "' as Updtby,getdate(),'1' as SeqNbr,Sum(PayAmt) * -1 as PayAmt,'N' as ReturnCK,'' as Case_No"
        sql += " from vwCkFinal_InmateDetail where TranCodeType = 'A'"
        sql += " and InmateID in (select Distinct InmateID from wrk_CKProcess_Temp1 where processid = @BatchID)"
        'sql += " (select InmateID from vwInmate_WR_Current where PayFreq = @ProcesssingGrp and WR_Began <= @StartDate and Wr_End >= @EndDate"
        'sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        'sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate))"
        'sql += " and InmateID in (select InmateID from wrk_Ck_InmateBalance_Temp  where Accruals > 0)"
        sql += " Group By InmateID,trans_code,Acct_ID"
        sql += " having Sum(PayAmt) <> 0"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        'Set the flag to approved to pay for all accruals input into the system.
        sql = " insert into ProcessingWF_Ln(CKProcDBID,ProcessID,InmateID,Status,EffDate)"
        sql += " Select CKProcDBID,ProcessID,InmateID,'O' as ProcessStatus,getdate() as EffDate"
        sql += " from wrk_CKProcess_Temp1"
        sql += " where ProcessID = @BatchID"
        sql += " and Trans_Type = 'A'"
        JNTS.QueryExec(sql, "db.dsn", nvc)


    End Sub

    Public Shared Function ContinueProcess(ByVal ProcessID As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)

        Dim sql As String = "select Distinct InmateID from wrk_CKProcess_Temp1 where ProcessID = @ProcessID and InmateID not in ("
        sql += " select inmateid from PROCESSINGWF_LN where ProcessID = @ProcessID and CkProcDBID = -1"
        sql += " )"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)


        Dim RunProcess As String = "No"
        If dt.Rows.Count = 0 Then
            RunProcess = "Yes"
        Else
            RunProcess = "No"
        End If


        Return RunProcess
    End Function

    Public Shared Function StartingBalances(ByVal ProcessID As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim sql As String = ""
        sql += "select * from vwCkFinal_InmateBalance where "
        sql += " inmateid in (select distinct Inmateid from wrk_CKProcess_Temp1 where ProcessID = @ProcessID)"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            Dim con As New tbl_wrk_CkProcess_Start_InmateBalances
            con.Accruals = x("Accruals")
            con.BalanceHold = x("BalanceHold")
            con.Deposits = x("Deposits")
            con.Effdate = Date.Now
            con.Expenses = x("Expenses")
            con.Inmateid = x("InmateID")
            con.ProcessID = ProcessID
            con.SecurityHold = x("SecurityDeposit")
            con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
            con.TranType = "B" 'B for beginning and E for Ending
            con.SaveChangesInsert()

        Next


        Return "Done"
    End Function

    Public Shared Function EndingBalances(ByVal ProcessID As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim sql As String = ""
        sql += "select * from vwCkFinal_InmateBalance where "
        sql += " inmateid in (select distinct Inmateid from wrk_CKProcess_Temp1 where ProcessID = @ProcessID)"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            Dim con As New tbl_wrk_CkProcess_Start_InmateBalances
            con.Accruals = x("Accruals")
            con.BalanceHold = x("BalanceHold")
            con.Deposits = x("Deposits")
            con.Effdate = Date.Now
            con.Expenses = x("Expenses")
            con.Inmateid = x("InmateID")
            con.ProcessID = ProcessID
            con.SecurityHold = x("SecurityDeposit")
            con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
            con.TranType = "E" 'B for beginning and E for Ending
            con.SaveChangesInsert()

        Next


        Return "Done"
    End Function

    Public Shared Function DepostExpenses(ByVal Processid As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", Processid)
        Dim sql As String = ""
        sql = "select * from wrk_CkProcess_Start_InmateBalances where Processid = @ProcessID"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim Inmateid As String = ""
        Dim RowID As String = "0"
        Dim Startdate As String = ""
        Dim EndDate As String = ""
        Dim DepositAmt As Decimal = "0"
        Dim ExpenseAmt As Decimal = "0"

        For Each x As DataRow In dt.Rows
            Inmateid = x("Inmateid")
            RowID = x("ID")

            nvc.Clear()
            nvc.Add("@ProcessID", Processid)
            nvc.Add("@Rowid", RowID)
            nvc.Add("@Inmateid", Inmateid)


            sql = "select Wr_Began,Wr_End from vwinmate_wr where inmateid = @Inmateid and"
            sql += "  wrkrelbegan = (select max(wrkrelbegan) from vwInmate_WR where inmateid = @Inmateid)"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            For Each y As DataRow In dt2.Rows
                nvc.Add("@Wr_Began", y("Wr_Began"))
                nvc.Add("@Wr_End", y("Wr_End"))
            Next


            sql = "Select InmateID,TrancodeType,SUM(PayAmt) as Deposits,'0' as Expenses"
            sql += " from vwCkFinal_InmateDetail"
            sql += " where Trancodetype = 'D' and inmateid = @Inmateid"
            sql += " and ckdate between @Wr_Began and @Wr_End"
            sql += " group by InmateID,TrancodeType"
            sql += " union all"
            sql += " Select InmateID,TrancodeType,'0' as Deposits,SUM(PayAmt) as expenses"
            sql += " from vwCkFinal_InmateDetail where Trancodetype = 'E' and inmateid = @Inmateid"
            sql += " and ckdate between @Wr_Began and @Wr_End"
            sql += " group by InmateID,TrancodeType"

            Dim dt3 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            For Each w As DataRow In dt3.Rows

                If w("TrancodeType") = "D" Then
                    DepositAmt = w("Deposits")
                End If

                If w("TrancodeType") = "E" Then
                    ExpenseAmt = w("expenses")
                End If


            Next


            Dim con As New tbl_wrk_CkProcess_Start_InmateBalances(RowID)
            con.Expenses = ExpenseAmt
            con.Deposits = DepositAmt
            con.SaveChangesUpdate()


            DepositAmt = 0
            ExpenseAmt = 0



        Next


        Return "DOne"
    End Function

    Public Shared Sub PopulateChecks(ByVal BatchID As String, ByVal ProcesssingGrp As String, ByVal StartDate As String, ByVal EndDate As String)
        Dim myDBID As String = JNTS.CookieGetValue("WrkDBID")
        Dim myName As String = JNTS.CookieGetValue("WrkLogID")
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcesssingGrp", ProcesssingGrp)
        nvc.Add("@BatchID", BatchID)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)

        'In the old system a check that has been deposited is the trigger to process.  If a check exists but the inmate period has expired
        'then the check won't process.  On 5/20/2015 this query was changed to pull all checks available for processing into the system.
        Dim sql As String = ""
        '--populate step 1 Put the checks received into the Processing temp tables.  This pulls all checks that have been deposited.
        sql = " insert into wrk_CKProcess_Temp1(ProcessID,Schdid,acct_id,trans_code,inmateid,trans_amt,trans_note,processstatus,trans_type,updtby,processdt,SeqNbr,PayAmt,ReturnCk,Case_No)"
        sql += " select '" & BatchID & "' as RunCtnlDB,RecptID as Schdid,AcctDBID as acct_id,ReferenceInfo as TransCode,InmateID,CkAMt,Notes,'P' as processstatus,'I' as TransType,'" & myName & "' as Updtby,getdate(),'0' as SeqNbr,CkAMt,'N' as ReturnCk,'' as CaseNo"
        sql += " from vwReceipts_WF where processstatus = 'D'"
        '///////////////////////////////////
        'sql += " and InmateID in "
        'sql += " (select Distinct InmateID from wrk_CKProcess_Temp1 where ProcessID = @BatchID)"
        '///////////////////////////////////

        'sql += " (select InmateID from vwInmate_WR_Current where PayFreq = @ProcesssingGrp and WR_Began <= @StartDate and Wr_End >= @EndDate"
        'sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        'sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate))"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        '--Step 2 populate the check workflow into a processing status. Pulls the Deposit row and copies it into a processing row.
        sql = " Insert into wrk_Receipt_WF(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select InmateID,Schdid,'P' as Status,ProcessID,getdate() as effdate,'" & myDBID & "' as UpdtBY"
        sql += " from wrk_CKProcess_Temp1"
        sql += " where ProcessID = @BatchID"
        sql += " and Trans_code = 'C' and Trans_Type = 'I'"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        'Set the flag to approved to pay for all checks input into the system.
        sql = " insert into ProcessingWF_Ln(CKProcDBID,ProcessID,InmateID,Status,EffDate)"
        sql += " Select CKProcDBID,ProcessID,InmateID,'O' as ProcessStatus,getdate() as EffDate"
        sql += " from wrk_CKProcess_Temp1"
        sql += " where ProcessID = @BatchID"
        sql += " and Trans_code = 'C' and Trans_Type = 'I'"
        JNTS.QueryExec(sql, "db.dsn", nvc)


    End Sub

    Public Shared Sub PopTempTable()
        JNTS.QueryExec("delete from wrk_Ck_InmateBalance_Temp", "db.dsn")

        Dim sql As String = "insert into wrk_Ck_InmateBalance_Temp(Inmateid,Deposits,Expenses,Accruals,SecurityDeposit,LstUpdt)"
        sql += " select Inmateid,Deposits,Expenses,Accruals,SecurityDeposit,getdate() as LstUpdt"
        sql += " from vwCkFinal_InmateBalance"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Public Shared Sub PopulateSchedule(ByVal BatchID As String, ByVal ProcesssingGrp As String, ByVal StartDate As String, ByVal EndDate As String)
        Dim myDBID As String = JNTS.CookieGetValue("WrkDBID")
        Dim myName As String = JNTS.CookieGetValue("WrkLogID")
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcesssingGrp", ProcesssingGrp)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)
        nvc.Add("@ProcessID", BatchID)
        'This gets the group of people to be processed
        'PayFreq = @ProcesssingGrp and  Not Used any more changed on 2/24/2015

        sql = "select * from vwInmate_WR_Current where WR_Began <= @StartDate and (Wr_End >= @EndDate"
        sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate))"
        'sql += " and Inmateid in (select InmateID from wrk_CKProcess_Temp1 where ProcessID = @ProcessID)" 'Pulls inmates with checks deposited only.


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

            sql = "select * from vwPaySchedule_Balances where WRID = @WRID and InmateID = @InmateID"
            sql += " and (PrdStart <= @StartDate and PrdEnd >= @EndDate"
            sql += " Or (PrdStart >= @StartDate and PrdStart <= @EndDate)"
            sql += " or (PrdEnd >= @StartDate and PrdEnd <= @EndDate))"

            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            'TransCode,Sequence,AcctID,CourtID,PrdAmount,TotalAmount,PrdEnd,PrdStart

            For Each y As DataRow In dt2.Rows
                Dim postamt As Decimal = 0 'Automatically stop payments when amount has been met.
                If y("PrdAmount") < y("Balance") Then
                    postamt = y("PrdAmount")
                Else
                    postamt = y("Balance")
                End If


                If y("TransCode") = "CT" Then
                    InsertProcessingTable(BatchID, StartDate, EndDate, y("TransCode"), y("Sequence"), y("AcctID"), "0", postamt, y("TotalAmount"), y("InmateID"), y("PrdStart"), y("PrdEnd"), y("Comments"), y("WRID"), y("schdid"), y("Case_No"))

                ElseIf postamt <> 0 And y("TransCode") <> "BA" Then 'This prevents inserting rows where no money is due.

                    InsertProcessingTable(BatchID, StartDate, EndDate, y("TransCode"), y("Sequence"), y("AcctID"), "0", postamt, y("TotalAmount"), y("InmateID"), y("PrdStart"), y("PrdEnd"), y("Comments"), y("WRID"), y("schdid"), y("Case_No"))

                ElseIf y("TransCode") = "BA" Then
                    InsertProcessingTable(BatchID, StartDate, EndDate, y("TransCode"), y("Sequence"), y("AcctID"), "0", postamt, y("TotalAmount"), y("InmateID"), y("PrdStart"), y("PrdEnd"), y("Comments"), y("WRID"), y("schdid"), y("Case_No"))

                End If

            Next


            '/////////////////////////////Calculate the balance of account////////////////////////////////
            '6/21/2016 Conversation with Tammy and Patty to record only the scheduled pay amount for Canteen and Balance of account.  They will adjust as necessary.
            'When calculating the amount to schedule it looks at the balance and the amount to pay.  If balance is less than scheduled amount it will put the balance otherwise
            'it will put the scheduled amount.  It should still put -851 for the John Smith transaction because it was less than zero and was less than scheduled amount.
            ' BalanceofAcct(InmateID, BatchID)
        Next




       


    End Sub

    Public Shared Function InmateTransactions(ByVal Inmateid As String, ByVal myDate As DateTime) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@RptDate", myDate)
        nvc.Add("@InmateID", Inmateid)

        Dim sql As String = "Select ckTransDBID,InmateID,ProcessID,Trans_Code,PayAmt,Trans_Note,AcctNbr,AcctName,AcctAddress1,TransCodeDescr,CKDATE as SortDate,CONVERT(VARCHAR(10), Ckdate, 101) as CkDate"
        sql += " from vwCkFinal_InmateDetail"
        sql += " where InmateID = @InmateID"
        sql += " and CkDate >= @RptDate"
        sql += " order by SortDate desc"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Return dt
    End Function

    Public Shared Sub AddRBAccrual(ByVal ProcessPrd As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessPrd", ProcessPrd)

        Dim sql As String = ""

        Try

        'Create the accrual for any inmate without a check.
            sql = " insert into wrk_CkProcess_temp1(Processid,schdid,Trans_Code,inmateid,Trans_Amt,Trans_Note,ProcessStatus,Trans_Type,updtby,ProcessDT,seqnbr,payamt,Acct_id,ReturnCK,Case_No)"
            sql += " select Processid,'0' as schdid,'RBC' as Trans_Code,inmateid,'0' as Trans_Amt,'' as Trans_Note,'Z' as ProcessStatus,'A' as Trans_Type,updtby,getdate() as ProcessDT,'0' as seqnbr,payamt,Acct_id,'N' as ReturnCk,'' as CaseNo"
        sql += " from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'RB' and inmateid not in"
        sql += " (select InmateID from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'C')"
            sql += " and inmateid not in (select InmateID from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'RBC')"
            sql += " and inmateid not in (select Inmateid from vwCkFinal_InmateBalance where balancehold > 0)" 'Don't add a Arrearage if there is a balance Hold amount available.
        JNTS.QueryExec(sql, "db.dsn", nvc)

        '---Add the accrual values to workflow
        sql = " insert into ProcessingWF_ln(CkProcDBID,ProcessID,InmateID,Status,EffDate)"
        sql += " select CkProcDBID,Processid,Inmateid,'O' as Status,getdate() as EffDate from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'RBC' and CKProcDBID not in ("
        sql += " select CkProcDBID from ProcessingWF_ln "
        sql += " where Processid = @ProcessPrd and CkProcDBID in (select CkProcDBID from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'RBC')"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        'Mark the Room and Board Ok to pay the with the accrual.
        sql = "insert into ProcessingWF_ln(CkProcDBID,ProcessID,InmateID,Status,EffDate)"
        sql += " select CkProcDBID,Processid,Inmateid,'O' as Status,getdate() as EffDate from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'RB' and inmateid in ("
        sql += " select inmateid from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'rbc'"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Catch ex As Exception

        End Try

    End Sub

    Public Shared Sub AddHDAccrual(ByVal ProcessPrd As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessPrd", ProcessPrd)

        Dim sql As String = ""

        Try

            'Create the accrual for any inmate without a check.
            sql = " insert into wrk_CkProcess_temp1(Processid,schdid,Trans_Code,inmateid,Trans_Amt,Trans_Note,ProcessStatus,Trans_Type,updtby,ProcessDT,seqnbr,payamt,Acct_id,ReturnCK,Case_No)"
            sql += " select Processid,'0' as schdid,'HDC' as Trans_Code,inmateid,'0' as Trans_Amt,'' as Trans_Note,'Z' as ProcessStatus,'A' as Trans_Type,updtby,getdate() as ProcessDT,'0' as seqnbr,payamt,Acct_id,'N' as ReturnCk,'' as CaseNo"
            sql += " from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'HD' and inmateid not in"
            sql += " (select InmateID from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'C')"
            sql += " and inmateid not in (select InmateID from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'HDC')"
            JNTS.QueryExec(sql, "db.dsn", nvc)

            '---Add the accrual values to workflow
            sql = " insert into ProcessingWF_ln(CkProcDBID,ProcessID,InmateID,Status,EffDate)"
            sql += " select CkProcDBID,Processid,Inmateid,'O' as Status,getdate() as EffDate from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'HDC' and CKProcDBID not in ("
            sql += " select CkProcDBID from ProcessingWF_ln "
            sql += " where Processid = @ProcessPrd and CkProcDBID in (select CkProcDBID from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'HDC')"
            sql += " )"
            JNTS.QueryExec(sql, "db.dsn", nvc)


            'Mark the Room and Board Ok to pay the with the accrual.
            sql = "insert into ProcessingWF_ln(CkProcDBID,ProcessID,InmateID,Status,EffDate)"
            sql += " select CkProcDBID,Processid,Inmateid,'O' as Status,getdate() as EffDate from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'HD' and inmateid in ("
            sql += " select inmateid from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code = 'HDC'"
            sql += " )"
            JNTS.QueryExec(sql, "db.dsn", nvc)

        Catch ex As Exception

        End Try

    End Sub

    Public Shared Sub ClearRB(ByVal ProcessPrd As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessPrd", ProcessPrd)

        Dim sql As String = ""
        sql += " insert into ProcessingWF_ln(CkProcDBID,ProcessID,InmateID,Status,EffDate)"
        sql += " select CkProcDBID,ProcessID,InmateID,'O' as status,getdate() as effdate "
        sql += " from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code in ('RB','HD') and ckprocdbid not in "
        sql += " (select ckprocdbid from ProcessingWF_ln where Processid = @ProcessPrd and status = 'O' and  ckprocdbid in ("
        sql += " select ckprocdbid from wrk_CkProcess_temp1 where Processid = @ProcessPrd and Trans_Code in ('RB','HD')))"
        JNTS.QueryExec(sql, "db.dsn", nvc)

    End Sub

    Public Shared Function BalanceofAcct(ByVal InmateID As String, ByVal ProcessPrd As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@ProcessPrd", ProcessPrd)

        Dim sql As String = "select * from wrk_CKProcess_Temp1 where ProcessID = @ProcessPrd and InmateID = @InmateID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim IsBA As Integer = 0
        Dim TransCode As String = ""
        Dim rowid As Integer = "0"
        For Each x As DataRow In dt.Rows
            TransCode = x("Trans_Code")
            If UCase(TransCode) = "BA" Then
                IsBA = "1"
                rowid = x("ckprocdbid")
            End If
        Next

        Dim TotalCash As Decimal = 0
        Dim totalExpenses As Decimal = 0
        Dim returnamt As String = "None"
        If IsBA = "1" Then 'A balance of account was set up.

            For Each y As DataRow In dt.Rows
                If y("Trans_Type") = "I" Then
                    TotalCash += y("payamt")
                Else
                    totalExpenses += y("payamt")
                End If
            Next

            Dim BA_Balance As Decimal = TotalCash - totalExpenses

            If BA_Balance > 0 Then

                ' Dim nvc As New NameValueCollection
                nvc.Clear()
                nvc.Add("@RowID", rowid)
                nvc.Add("@payamt", BA_Balance)
                sql = JNTS.QueryExec("Update wrk_CKProcess_Temp1 set payamt = @payamt where CKProcDBID = @RowID", "db.dsn", nvc)

                returnamt = BA_Balance
            End If
        End If

        Return returnamt
    End Function

    Public Shared Function InsertProcessingTable(ByVal ProcessID As String, ByVal ProcessStartDt As DateTime, ByVal ProcessEndDt As DateTime, _
                                             ByVal TransCode As String, ByVal Sequence As String, ByVal AcctID As String, _
                                             ByVal CourtID As String, ByVal PrdAmount As Decimal, ByVal TotalAmount As Decimal, ByVal InmateID As String, _
                                             ByVal PrdEnd As DateTime, ByVal PrdStart As DateTime, ByVal Comments As String, ByVal WRID As String, ByVal SchdID As String, Optional Case_No As String = "") As String

        Dim Postamt As Decimal = PrdAmount
        Dim ProcessDays As Integer = JNTS.DateDiff(ProcessStartDt, ProcessEndDt, "days") + 1
        'Special Processing Code Logic
        If TransCode = "RB" Then
            Postamt = Postamt * ProcessDays
            Comments = "R/B for period ending " & JNTS.FormatDate(ProcessEndDt, "mm/dd/yyyy")
        ElseIf TransCode = "HD" Then
            Postamt = Postamt * ProcessDays
            Comments = "HD for period ending " & JNTS.FormatDate(ProcessEndDt, "mm/dd/yyyy")
        End If


        Dim con As New tbl_wrk_CKProcess_Temp1()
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
        con.payamt = Postamt
        con.ReturnCk = "N"
        con.Case_No = Case_No
        con.Trans_Type = "E" 'Expense = E and Increase Bal/Check = I
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")

        Dim TempID As Integer = con.SaveChangesInsert

        Dim con2 As New tbl_ProcessingWF_Ln(0)
        con2.ProcessID = ProcessID
        con2.InmateID = InmateID
        con2.Status = "P"
        con2.EffDate = Date.Now
        con2.CkProcDBID = TempID
        con2.SaveChangesInsert()

        'CourtID,TotalAmount,PrdEnd,PrdStart,WRID

        Return "Insert"
    End Function

    Public Shared Function GetAccrueDateRB(ByVal InmateID As String, ByVal aProcessID As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@batchID", aProcessID)

        Dim sql As String = ""

        sql = " select A.*,B.CkDate from wrk_CkProcess_Checks_trans A, wrk_CkProcess_Checks_Hdr B "
        sql += " where A.Inmateid = @InmateID and A.trans_code in ('RB')"
        sql += " and A.processid = (select max(B.processid) from wrk_CkProcess_Checks_trans B where B.Inmateid = A.Inmateid)"
        sql += " and A.Processid = B.processid and A.Processid < @batchID"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim AccrueThruDate As String = ""

        If dt.Rows.Count = 0 Then
            AccrueThruDate = "None Found"
        Else
            Dim CkDate As String = ""
            Dim ProcessID As String = ""

            For Each x As DataRow In dt.Rows
                CkDate = x("CkDate")
                ProcessID = x("Processid")
            Next

            nvc.Add("@ProcessID", ProcessID)
            sql = "select AccrueThruDt from wrk_RunCtnl where Processid = @ProcessID"



            AccrueThruDate = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

            If AccrueThruDate = "" Then
                AccrueThruDate = JNTS.FormatDate(CkDate, "mm/dd/yyyy")
            End If
        End If


        Return AccrueThruDate
    End Function


    Public Shared Function GetAccrueDateHD(ByVal InmateID As String, ByVal aProcessID As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@batchID", aProcessID)

        Dim sql As String = ""

        sql = " select A.*,B.CkDate from wrk_CkProcess_Checks_trans A, wrk_CkProcess_Checks_Hdr B "
        sql += " where A.Inmateid = @InmateID and A.trans_code in ('HD')"
        sql += " and A.processid = (select max(B.processid) from wrk_CkProcess_Checks_trans B where B.Inmateid = A.Inmateid)"
        sql += " and A.Processid = B.processid and A.Processid < @batchID"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim CkDate As String = ""
        Dim ProcessID As String = ""

        For Each x As DataRow In dt.Rows
            CkDate = x("CkDate")
            ProcessID = x("Processid")
        Next

        nvc.Add("@ProcessID", ProcessID)
        sql = "select AccrueThruDt from wrk_RunCtnl where Processid = @ProcessID"

        Dim AccrueThruDate As String = ""

        AccrueThruDate = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

        'If AccrueThruDate = "" Then
        '    AccrueThruDate = JNTS.FormatDate(CkDate, "mm/dd/yyyy")
        'End If

        Return AccrueThruDate
    End Function








    Public Shared Function AddInmate(ByVal ArrestNo As String) As Integer
        Dim InmateID As String = "0"
        Dim nvc As New NameValueCollection
        nvc.Add("@search", ArrestNo)
        ' Dim Dt As DataTable = JNTS.QueryDataTable("Select * from wrk_Inmate where Book_No = @BookNo", "db.dsn", nvc)


        Dim dt34 As DataTable = JNTS.QueryDataTable("select * from wrk_Inmate where Book_No = @search", "db.dsn", nvc)

        If dt34.Rows.Count = 0 Then
            Dim sql As String = "Select top 1 FCARNO,LAST,FIRST,MIDDLE,DOB,rtrim(StreetNbr) + ' ' + Street as Street1"
            sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
            sql += " FROM NMMAIN"
            sql += " where FCARNO = @search"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)

            If dt.Rows.Count = 1 Then
                For Each x As DataRow In dt.Rows

                    Dim con As New tbl_wrk_Inmate()
                    con.Book_No = x("FCARNO")
                    con.CellPh = ""
                    If IsDBNull(x("dob")) Then
                        con.DOB = "1/1/1900"
                    Else
                        con.DOB = x("dob")
                    End If

                    con.FirstName = x("FIRST")
                    con.LastName = x("LAST")
                    con.Middle = x("MIDDLE")
                    con.Updtby = "convert32"
                    con.WorkPh = ""
                    con.WrkExt = ""
                    con.Gender = x("Sex")
                    con.HomePh = x("HomePH")
                    con.EffDate = Date.Now
                    con.WRType = "W"

                    'Add Address information
                    InmateID = con.SaveChangesInsert()

                    Dim con2 As New tbl_wrk_Inmate_Address(0)
                    con2.AptNbr = x("APT_FLR")
                    con2.City = x("CITY")
                    con2.EffDate = Date.Now
                    con2.InmateID = InmateID
                    con2.State = x("STATE")
                    con2.Street1 = Trim(x("StreetNbr")) & " " & x("Street")
                    con2.Updtby = "convert32"
                    con2.Zip = x("ZIP")
                    '   con2.Updtby = "Convert"
                    con2.SaveChangesInsert()


                    Dim dt2 As DataTable = JNTS.QueryDataTable("select * from wrk_account where acct_id = @search", "db.dsn", nvc)
                    If dt2.Rows.Count = 0 Then
                        'Set up the Inmate account.  Payments to inmate are set up at beginning.
                        Dim con3 As New tbl_wrk_Account(0)
                        con3.Acct_ID = x("FCARNO")
                        con3.AcctName = JNTS.TitleCase(x("FIRST")) & " " & Mid(x("MIDDLE"), 1, 1) & " " & JNTS.TitleCase(x("LAST"))
                        con3.Address1 = x("StreetNbr") & " " & x("Street")
                        con3.Address2 = x("APT_FLR")
                        con3.Zip = x("ZIP")
                        con3.EffDt = Date.Now
                        con3.UniversalAcct = "N"
                        con3.PrintCk = "Y"
                        con3.SaveChangesInsert()

                    End If

                Next
            End If

        Else
            For Each x As DataRow In dt34.Rows
                InmateID = x("InmateID")
            Next
        End If

        Return InmateID
    End Function


    Public Shared Function ChargesAdd(ByVal InmateID As Integer) As String
        Dim mx As New tbl_wrk_Inmate(InmateID)
        Dim Book_No As String = mx.Book_No ' JNTS.QuerySelectValue("Select Book_no from wrk_inmate where inmateid = " & InmateID, "db.dsn")

        Dim nvc As New NameValueCollection
        nvc.Add("@ArrestID", Book_No)
        nvc.Add("@InmateID", InmateID)

        Dim sql As String = ""
        sql += " SELECT A.FCARNO,A.LAST,A.FIRST,B.FCTRACKNO,B.FCDISTNO,B.FCCIRCNO,B.Book_Num,B.armainid,B.arre_id,b.case_id,b.agency,b.charge,b.book_id"
        sql += " FROM NMMAIN A ,ARMAIN B"
        sql += " where A.FCARNO = @ArrestID"
        sql += " and A.NAME_ID = B.NAME_ID"
        sql += " and (B.FCCIRCNO is not null and B.FCCIRCNO <> '')"
        Dim dt As DataTable
        Dim queryfail As String = "N"
        Try
            dt = JNTS.QueryDataTable(sql, "ileads", nvc)
        Catch ex As Exception
            queryfail = "Y"
        End Try

        If queryfail = "Y" Then
            dt = JNTS.QueryDataTable("select * from sp_xlat where 1 = 2", "db.dsn")
        End If


        Dim dt2 As DataTable = JNTS.QueryDataTable("Select * from wrk_Inmate_Charges where InmateID = @InmateID", "db.dsn", nvc)
        Dim myRowsReturn As String = dt2.Rows.Count


        Dim IleadID As Integer = "0"
        Dim CharesID As Integer = "0"
        Dim IsItthere As String = "N"
        For Each x As DataRow In dt.Rows
            IleadID = x("armainid")
            IsItthere = "N"
            For Each y As DataRow In dt2.Rows
                'See if the row has been posted yet.
                If IleadID = y("armainid") Then
                    IsItthere = "Y"
                End If
            Next

            If IsItthere = "N" Then
                ''Dim nvc As New NameValueCollection
                'nvc.Clear()
                'nvc.Add("@armainid", x("armainid"))
                'nvc.Add("@Arre_ID", x("arre_id"))
                'nvc.Add("@Book_ID", x("Book_Id"))
                'nvc.Add("@Book_Num", x("Book_Num"))
                'nvc.Add("@Charge", x("charge"))
                'nvc.Add("@FCCIRCNO", x("FCCIRCNO"))
                'nvc.Add("@InmateID", InmateID)
                'nvc.Add("@EffDt", Date.Now)


                'If JNTS.CookieGetValue("WrkLogID") = "" Then
                '    nvc.Add("@UpDtBy", "Conversion")
                'Else
                '    nvc.Add("@UpDtBy", JNTS.CookieGetValue("WrkLogID"))
                'End If


                'sql = "UPDATE [wrk_Inmate_Charges]"
                'sql += " SET [InmateID] = @InmateID"
                'sql += " ,[FCCIRCNO] = @FCCIRCNO"
                'sql += " ,[Book_Num] = @Book_Num"
                'sql += " ,[Book_ID] = @Book_ID"
                'sql += "  ,[armainid] = @armainid"
                'sql += "  ,[Arre_ID] = @Arre_ID"
                'sql += " ,[Charge] = @Charge"
                'sql += "  ,[EffDt] = @EffDt"
                'sql += "  ,[UpDtBy] = @UpDtBy"
                'sql += " WHERE <Search Conditions,,>"

                Dim con2 As New tbl_wrk_Inmate_Charges(0)
                con2.armainid = x("armainid")
                con2.Arre_ID = x("arre_id")
                con2.Book_ID = x("Book_Id")
                con2.Book_Num = x("Book_Num")
                con2.Charge = x("charge")
                con2.FCCIRCNO = x("FCCIRCNO")
                con2.InmateID = InmateID

                If JNTS.CookieGetValue("WrkLogID") = "" Then
                    con2.UpDtBy = "Conversion"
                Else
                    con2.UpDtBy = JNTS.CookieGetValue("WrkLogID")
                End If

                con2.EffDt = Date.Now
                con2.SaveChangesInsert()

            End If


        Next

        Return myRowsReturn
    End Function

    Public Shared Function AddWrkRelPrd(ByVal InmateID As Integer) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)

        Dim sql As String = "select max(maxreldate) from wrk_Inmate_Sentence where inmateid = @InmateID"
        Dim RelDate As String = ""
        RelDate = JNTS.QuerySelectValue(sql, "db.dsn", nvc)
        Dim PostRelDate As String = ""

        If RelDate Is Nothing Then
            PostRelDate = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        ElseIf RelDate = "" Then
            PostRelDate = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        Else
            PostRelDate = JNTS.FormatDate(RelDate, "mm/dd/yyyy")
        End If



        Dim con As New tbl_wrk_Inmate_WR(0)
        con.CkRunfirst = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        con.CkRunLast = PostRelDate
        con.EffDate = Date.Now
        con.PayFreq = "115"
        con.WR_Began = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        con.WR_End = PostRelDate
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.InmateId = InmateID

        con.CkRunDt = "1"
        con.HrlyRate = "0"
        con.StdHrs = "0"



        Dim PrdNbr As String = "0"
        PrdNbr = con.SaveChangesInsert()


        'Add the default Room and Board row.  Rem this out to turn it off if decide it is not needed.

        Try
            AddDefaultPaySched(InmateID, PrdNbr, JNTS.FormatDate(Date.Now, "mm/dd/yyyy"), PostRelDate)
        Catch ex As Exception
            'Don't worry if not posted.  The screen has to be reviewed.  This is just a place holder.
        End Try


        Try
            AddSDTrans(InmateID, PrdNbr, JNTS.FormatDate(Date.Now, "mm/dd/yyyy"), PostRelDate)
        Catch ex As Exception

        End Try


        Return PrdNbr
    End Function

    Public Shared Function AddSDTrans(ByVal InmateID As String, ByVal Wrid As String, ByVal StartDate As DateTime, ByVal EndDate As DateTime) As String
        Dim x As New SystemRates
        Dim con As New tbl_wrk_Inmate_PaySched
        con.AcctID = "8825"
        con.CalendarID = "0"
        con.CourtID = "0"
        con.PrdAmount = x.SecurityDeposit
        con.TotalAmount = x.SecurityDeposit
        con.WRID = Wrid
        con.Sequence = "1"
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.EffDate = Date.Now
        con.TransCode = "SD"
        con.InmateID = InmateID

        If IsDate(StartDate) = True Then
            ' Dim startdate As DateTime = txtPRDstart.Text
            con.PrdStart = StartDate
        End If

        If IsDate(EndDate) = True Then
            con.PrdEnd = EndDate
        End If

        con.Comments = ""
        con.Case_No = ""
        con.SaveChangesInsert()

        Return "Done"
    End Function

    Public Shared Function AddDefaultPaySched(ByVal Inmateid As String, ByVal Wrid As String, ByVal PrdStart As String, ByVal PrdEnd As String) As String
        Dim x As New SystemRates
        Dim con As New tbl_wrk_Inmate_PaySched(0)
        con.AcctID = "7182"
        con.CalendarID = "0"
        con.CourtID = "0"
        con.PrdAmount = x.RoomBoard
        con.TotalAmount = "99999"
        con.WRID = Wrid
        con.Sequence = "5"
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.EffDate = Date.Now
        con.TransCode = "RB"
        con.InmateID = Inmateid
        con.PrdStart = PrdStart
        con.PrdEnd = PrdEnd
        con.Comments = ""
        con.Case_No = ""
        con.SaveChangesInsert()


        Return "Done"
    End Function

    Public Shared Function SentenceAdd(ByVal InmateID As Integer) As String
        Dim mx As New tbl_wrk_Inmate(InmateID)
        Dim Book_No As String = mx.Book_No


        Dim nvc As New NameValueCollection
        nvc.Add("@ArrestID", Book_No)
        nvc.Add("@InmateID", InmateID)

        Dim sql As String = ""
        sql += " SELECT A.FCARNO,A.LAST,A.FIRST,A.MIDDLE,B.archrgid,B.book_id,B.sentdate,B.sentyear,B.sentmonth,B.sentday,B.rptdate,B.maxreldate,B.sentnote,B.jsentencid,B.minreldate"
        sql += " FROM NMMAIN A ,Jsentenc B"
        sql += " where A.FCARNO = @ArrestID"
        sql += " and sentdate is not null"
        sql += " and A.NAME_ID = B.NAME_ID"

        Dim dt As DataTable
        Dim aRowCnt As String = "1"
        Try
            dt = JNTS.QueryDataTable(sql, "ileads", nvc)
        Catch ex As Exception
            aRowCnt = "0"
        End Try

        Dim InmateSentenceCount As String = "0"
        If aRowCnt = "1" Then
            InmateSentenceCount = dt.Rows.Count
        End If

        dt = JNTS.QueryDataTable("select * from sp_xlat where 1=2", "db.dsn")
        Dim dt2 As DataTable = JNTS.QueryDataTable("Select * from wrk_Inmate_Sentence where InmateID = @InmateID", "db.dsn", nvc)

        Dim IleadID As Integer = "0"
        Dim CharesID As Integer = "0"
        Dim IsItthere As String = "N"
        For Each x As DataRow In dt.Rows
            IleadID = x("jsentencid")
            IsItthere = "N"
            For Each y As DataRow In dt2.Rows
                'See if the row has been posted yet.
                If IleadID = y("IleadSentID") Then
                    IsItthere = "Y"
                End If
            Next

            If IsItthere = "N" Then
                If IsDBNull(x("maxreldate")) Then
                    'Don't add rows with incomplete information.
                ElseIf IsDBNull(x("minreldate")) Then
                    'Don't add rows with incomplete information.

                Else


                    Dim con2 As New tbl_wrk_Inmate_Sentence(0)
                    con2.Book_ID = x("book_id")
                    con2.EffDt = Date.Now
                    con2.IleadSentID = x("jsentencid")
                    con2.InmateID = InmateID
                    con2.MaxRelDate = x("maxreldate")
                     con2.MinRelDate = x("minreldate")
                    con2.SentDate = x("sentdate")
                    Dim daysent As Integer = x("sentday")
                    con2.SentDay = daysent
                    'con2.SentenceID = x("minreldate")
                    Dim Monthsent As Integer = x("sentmonth")
                    con2.SentMonth = Monthsent
                    If IsDBNull(x("sentnote")) Then
                        con2.Sentnote = ""
                    Else
                        con2.Sentnote = Mid(x("sentnote"), 1, 249)
                    End If

                    Dim Yearsent As Integer = x("sentyear")
                    con2.SentYear = Yearsent

                    If JNTS.CookieGetValue("WrkLogID") = "" Then
                        con2.UpDtBy = "Conversion"
                    Else
                        con2.UpDtBy = JNTS.CookieGetValue("WrkLogID")
                    End If

                    con2.SaveChangesInsert()


                End If

            End If


        Next

        Return InmateSentenceCount
    End Function

    Public Shared Function CheckDepositTransCode() As DataTable
        Dim sql As String = "select xlatDBID as transdbid,Trancode as Trans_Code,TransCodeDescr as Trans_Descr from vwTransCodes where Trancode in ('C')" 'Removed SD per tammy.  Causes problems down the road.
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function



End Class

Public Class clsConversion

    Dim mOnesArray(8) As String
    Dim mOneTensArray(9) As String
    Dim mTensArray(7) As String
    Dim mPlaceValues(4) As String


    Public Sub New()

        mOnesArray(0) = "one"
        mOnesArray(1) = "two"
        mOnesArray(2) = "three"
        mOnesArray(3) = "four"
        mOnesArray(4) = "five"
        mOnesArray(5) = "six"
        mOnesArray(6) = "seven"
        mOnesArray(7) = "eight"
        mOnesArray(8) = "nine"

        mOneTensArray(0) = "ten"
        mOneTensArray(1) = "eleven"
        mOneTensArray(2) = "twelve"
        mOneTensArray(3) = "thirteen"
        mOneTensArray(4) = "fourteen"
        mOneTensArray(5) = "fifteen"
        mOneTensArray(6) = "sixteen"
        mOneTensArray(7) = "seventeen"
        mOneTensArray(8) = "eightteen"
        mOneTensArray(9) = "nineteen"

        mTensArray(0) = "twenty"
        mTensArray(1) = "thirty"
        mTensArray(2) = "forty"
        mTensArray(3) = "fifty"
        mTensArray(4) = "sixty"
        mTensArray(5) = "seventy"
        mTensArray(6) = "eighty"
        mTensArray(7) = "ninety"

        mPlaceValues(0) = "hundred"
        mPlaceValues(1) = "thousand"
        mPlaceValues(2) = "million"
        mPlaceValues(3) = "billion"
        mPlaceValues(4) = "trillion"

    End Sub


    Protected Function GetOnes(ByVal OneDigit As Integer) As String

        GetOnes = ""

        If OneDigit = 0 Then
            Exit Function
        End If

        GetOnes = mOnesArray(OneDigit - 1)

    End Function


    Protected Function GetTens(ByVal TensDigit As Integer) As String

        GetTens = ""

        If TensDigit = 0 Or TensDigit = 1 Then
            Exit Function
        End If

        GetTens = mTensArray(TensDigit - 2)

    End Function


    Public Function ConvertNumberToWords(ByVal NumberValue As String) As String

        Dim Delimiter As String = " "
        Dim TensDelimiter As String = "-"
        Dim mNumberValue As String = ""
        Dim mNumbers As String = ""
        Dim mNumWord As String = ""
        Dim mFraction As String = ""
        Dim mNumberStack() As String
        Dim j As Integer = 0
        Dim i As Integer = 0
        Dim mOneTens As Boolean = False

        ConvertNumberToWords = ""

        ' validate input
        Try
            j = CDbl(NumberValue)
        Catch ex As Exception
            ConvertNumberToWords = "Invalid input."
            Exit Function
        End Try

        ' get fractional part {if any}
        If InStr(NumberValue, ".") = 0 Then
            ' no fraction
            mNumberValue = NumberValue
        Else
            mNumberValue = Microsoft.VisualBasic.Left(NumberValue, InStr(NumberValue, ".") - 1)
            mFraction = Mid(NumberValue, InStr(NumberValue, ".")) ' + 1)
            mFraction = Math.Round(CSng(mFraction), 2) * 100

            If CInt(mFraction) = 0 Then
                mFraction = "and No/100" '7/8/2014 Change this back to "" if no cents don't come out correctly.
            Else
                mFraction = "and " & mFraction & "/100"
            End If
        End If
        mNumbers = mNumberValue.ToCharArray

        ' move numbers to stack/array backwards
        For j = mNumbers.Length - 1 To 0 Step -1
            ReDim Preserve mNumberStack(i)

            mNumberStack(i) = mNumbers(j)
            i += 1
        Next

        For j = mNumbers.Length - 1 To 0 Step -1
            Select Case j
                Case 0, 3, 6, 9, 12
                    ' ones  value
                    If Not mOneTens Then
                        mNumWord &= GetOnes(Val(mNumberStack(j))) & Delimiter
                    End If

                    Select Case j
                        Case 3
                            ' thousands
                            mNumWord &= mPlaceValues(1) & Delimiter

                        Case 6
                            ' millions
                            mNumWord &= mPlaceValues(2) & Delimiter

                        Case 9
                            ' billions
                            mNumWord &= mPlaceValues(3) & Delimiter

                        Case 12
                            ' trillions
                            mNumWord &= mPlaceValues(4) & Delimiter
                    End Select


                Case Is = 1, 4, 7, 10, 13
                    ' tens value
                    If Val(mNumberStack(j)) = 0 Then
                        mNumWord &= GetOnes(Val(mNumberStack(j - 1))) & Delimiter
                        mOneTens = True
                        Exit Select
                    End If

                    If Val(mNumberStack(j)) = 1 Then
                        mNumWord &= mOneTensArray(Val(mNumberStack(j - 1))) & Delimiter
                        mOneTens = True
                        Exit Select
                    End If

                    mNumWord &= GetTens(Val(mNumberStack(j)))

                    ' this places the tensdelimiter; check for succeeding 0
                    If Val(mNumberStack(j - 1)) <> 0 Then
                        mNumWord &= TensDelimiter
                    End If
                    mOneTens = False

                Case Else
                    ' hundreds value 
                    mNumWord &= GetOnes(Val(mNumberStack(j))) & Delimiter

                    If Val(mNumberStack(j)) <> 0 Then
                        mNumWord &= mPlaceValues(0) & Delimiter
                    End If
            End Select
        Next

        Return mNumWord & mFraction

    End Function



End Class


Public Class NbrToWords

    Private _small() As String = New String() {"", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", _
                                                 "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", _
                                                 "Sixteen", "Seventeen", "Eighteen", "Nineteen"}

    Private _tens() As String = New String() {"", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"}

    Private _powers() As String = New String() {"", "Thousand", "Million", "Billion", "Trillion", "Quadrillion", "Quintillion"} ''9 quintillion is the highest for a long


    Public Function ToNumericPhrase(ByVal value As Long) As String

        Select Case value
            Case Is < 0
                Return "Negative " & ToNumericPhrase(Math.Abs(value))

            Case 0
                Return "Zero"

            Case 1 To 19
                Return _small(value)

            Case 20 To 99
                Dim iten As Integer = Math.Floor(value / 10)
                Dim ione As Integer = value Mod 10

                Return If(iten > 0, _tens(iten) & If(ione > 0, "-", ""), "") & If(ione > 0, _small(ione), "")

            Case 100 To 999
                Dim ihund As Integer = Math.Floor(value / 100)
                Dim ilow As Integer = value Mod 100
                Dim str As String = If(ihund > 0, _small(ihund) & " Hundred" & If(ilow > 0, " And ", ""), "") & ToNumericPhrase(ilow)
                Return str

            Case Is >= 1000
                Dim i As Integer = 0
                Dim isect As Long = 0
                Dim str As String = ""
                While (value > 0)
                    isect = value Mod 1000
                    If isect > 0 Then
                        str = If((Math.Floor(value / 1000) > 0), " ", "") & ToNumericPhrase(isect) & " " & _powers(i) & If(str.Length > 0, ",", "") & str
                    End If

                    i += 1
                    value /= 1000
                End While

                Return str
        End Select

        Return ""
    End Function


   

End Class

