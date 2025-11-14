
Partial Class xxTest2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Label2.Text = 0
            Label1.Text = 0
        End If
    End Sub


    Sub FixInmatePeriods()
        Dim nvc As New NameValueCollection
        ' Dim batchID As String = "5010"



        Dim sql As String = "SELECT	distinct inmateid,prdstart"
        Sql += " FROM VWPAYSCHEDULE_BALANCES"
        Sql += " where TotalAmount = PrdAmount"
        sql += " and transcode not in ('sd','sk')"
        ' sql += " and inmateid = 322"
        Sql += " order by inmateid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim startdate As String = ""
        Dim Enddate As String = ""
        Dim inmateid As String = ""
        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@inmateid", x("inmateid"))
            nvc.Add("@prdstart", x("prdstart"))
            inmateid = x("inmateid")

            sql = "select min(processdt) as StartPrd,max(processdt) as EndPrd from wrk_CkProcess_Checks_Trans where inmateid = @inmateid and processdt < @prdstart"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            Try
                For Each y As DataRow In dt2.Rows
                  startdate = y("StartPrd")
                    Enddate = y("EndPrd")

                Next

                Dim con As New tbl_wrk_Inmate_WR
                con.CkRunDt = "0"
                con.CkRunfirst = startdate
                con.CkRunLast = Enddate
                con.EffDate = Date.Now
                con.HrlyRate = "0"
                con.InmateId = x("inmateid")
                con.PayFreq = "115"
                con.StdHrs = "0"
                con.Updtby = "ConvertProc"
                con.WR_Began = startdate
                con.WR_End = Enddate
                Dim wrid As String = con.SaveChangesInsert


                nvc.Add("@wrid", wrid)
                sql = " Update wrk_Inmate_PaySched set wrid = @wrid where inmateid = @inmateid"
                sql += " and TotalAmount = PrdAmount"
                sql += " and transcode not in ('sd','sk')"
                JNTS.QueryExec(sql, "db.dsn", nvc)


            Catch ex As Exception
                Label1.Text += x("inmateid") & "<br>"
            End Try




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

        For Each x As DataRow In dt.Rows
            AcctID = x("VendorAcctID")
            rowid = x("cklndbid")
            checkNbr = x("checkNbr")

            nvc.Clear()
            nvc.Add("@processid", batchID)
            nvc.Add("@VendorAcctID", AcctID)

            'sql = " select * "
            'sql += " from vwCkProcess_Checks_Trans"
            'sql += " where ProcessID = @batchid2"
            'sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            'sql += " and Acct_ID = @AcctID2"
            'sql += " and payamtcalc <> 0"

            sql = " SELECT	Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name,FirstName,LastName,ProcessID,Acct_ID,Sum(PayAmtCalc) as PayAmtCalc "
            sql += " from vwCkProcess_Checks_Trans"
            sql += " where ProcessID = @processid"
            sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            ' sql += " and UniversalAcct = 'Y'"
            sql += " AND Acct_ID = @VendorAcctID"
            sql += " and payamtcalc <> 0"
            sql += " group by Book_No,FirstName,LastName,ProcessID,Acct_ID"
            sql += " Having Sum(PayAmtCalc) <> 0"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            myvar = ""
            myvar += "Check Number: " & checkNbr & "" & vbCrLf
            Dim rowcount As Integer = 0
            For Each w As DataRow In dt2.Rows
                rowcount = rowcount + 1

                myvar += Trim(w("FirstName")) & " " & Trim(w("LastName")) & " (" & Trim(w("Book_No")) & ")  $" & JNTS.FormatDecimal((w("payAmtCalc")), "2", "Y") & "" & vbCrLf
            Next

            If dt2.Rows.Count < 5 Then
                'If more than 4 people are on the check then don't print information in memo.
                nvc.Clear()
                nvc.Add("@AcctID", AcctID)
                nvc.Add("@rowid", rowid)
                nvc.Add("@myvar", Mid(myvar, 1, 799))

                sql = "Update wrk_CkProcess_Checks_Ln set ckmemo = @myvar where cklndbid = @rowid"
                JNTS.QueryExec(sql, "db.dsn", nvc)
                Label1.Text += myvar & "<br>"
            End If

        Next
    End Sub


    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim BATCHID As String = "8157"
        Dim fileloca As String = "\\wh-inforproc01\PosPay_Incoming\"
        'WrkRelFunctions.N4CreateFile(BATCHID, fileloca)
        'WrkRelFunctions.CreatePositivePayFile(BATCHID, fileloca)

        Dim sql As String = "SELECT	convert(varchar(10),EffDtclosed,101) FROM VWRUNCTNL_PROCESSING where processid = " & BATCHID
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

       


        sql = "select email from id_ADGrpMembers where grpname like 'CASH MGMT'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "identity.dsn")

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
        EmailBody += "The work release postive pay file has been created for the process completed on " & batchdt & ".<BR>"
        EmailBody += "The file can be accessed at <a href=""\\wh-inforproc01\PosPay_Incoming""></a>"

        EmailTo = "dcree@frederickcountymd.gov"
        JNTS.Email(Emailto, Emailfrom, EmailSubject, EmailBody, emailserver)

        ' FixInmatePeriods()

        'InmateVendorDescr("7736")

        '   WrkRelFunctions.AddRBAccrual("3368")


        'Dim con2 As New tbl_sp_xlat("SysDefaults", "LastReceiptNbr")
        'Dim receiptnbr As Integer = con2.Value_Integer + 1
        'con2.Value_Integer = receiptnbr
        'con2.SaveChangesUpdate()


        'Dim runid As Integer = "5011"
        'WrkRelFunctions.AddRBAccrual(runid)


        'Dim InmateID As String = ""
        'Dim nvc As New NameValueCollection
        'nvc.Add("@Runid", runid)
        'Dim sql As String = "select Distinct InmateID,Processid from wrk_CkProcess_temp1 where Processid = @Runid and Trans_Code = 'C'"
        'Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        'Dim ReturnString As String = ""

        'For Each q As DataRow In dt.rows
        '    InmateID = q("InmateID")
        '    ReturnString = WrkRelFunctions.BalanceofAcct(InmateID, runid)

        '    ReturnString = InmateID & " - " & ReturnString
        'Next

        'Label1.Text = ReturnString


        'Dim runid As String = "9001"
        'Dim ProcessPrd As String = "115"
        'Dim start As String = "12/06/2014"
        'Dim enddt As String = "12/12/2014"

        ''WrkRelFunctions.PopulateSchedule(runid, ProcessPrd, start, enddt)
        '' WrkRelFunctions.PopulateChecks(runid, ProcessPrd, start, enddt)
        'WrkRelFunctions.PopulateAccruals(runid, ProcessPrd, start, enddt)


        'Dim myVal As Integer = ModTest(TextBox1.Text)
        'Dim x As Integer = Label2.Text
        'Dim y As Integer = Label1.Text

        'Label2.Text = x + y

        'If myVal = 0 Then
        '    Label1.Text = "Even"
        'Else
        '    Label1.Text = "Odd"
        'End If


        'Dim StartNbr As Integer = JNTS.DateEval("12/12/2014", "dayofweek")
        'Label1.Text = StartNbr


        'Dim CheckDayofWeek As Integer = JNTS.DateEval(Date.Now, "dayofweek")
        'Dim CkNbrDays As Integer = 0

        'If CheckDayofWeek <= 5 Then
        '    CkNbrDays = 5 - CheckDayofWeek
        'ElseIf CheckDayofWeek = 6 Then
        '    CkNbrDays = 7
        'Else
        '    CkNbrDays = 6
        'End If

        'Dim CheckFriday As DateTime = JNTS.DateAdd(Date.Now, "days", CkNbrDays) 'returns the friday of first check.
        'Label1.Text = CheckFriday

        ' PopulateSchedule(172, "03/13/2015", "03/20/2015")

    End Sub


    Sub PopulateSchedule(ByVal InmateID As String, ByVal StartDate As String, ByVal EndDate As String)
        Dim myDBID As String = JNTS.CookieGetValue("WrkDBID")
        Dim myName As String = JNTS.CookieGetValue("WrkLogID")
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        '  nvc.Add("@ProcesssingGrp", ProcesssingGrp)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)
        nvc.Add("@InmateID", InmateID)
        ' nvc.Add("@ProcessID", BatchID)
        'This gets the group of people to be processed
        'PayFreq = @ProcesssingGrp and  Not Used any more changed on 2/24/2015

        sql = "select * from vwInmate_WR_Current where inmateid = @InmateID and WR_Began <= @StartDate and (Wr_End >= @EndDate"
        sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate))"
        'sql += " and Inmateid in (select InmateID from wrk_CKProcess_Temp1 where ProcessID = @ProcessID)" 'Pulls inmates with checks deposited only.


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim WRBegin As String = ""
        Dim WREnd As String = ""
        Dim CKrunFirst As String = ""
        Dim CKRunLast As String = ""
        Dim WRID As String = ""
        '  Dim InmateID As String = ""
        Label1.Text = ""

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
            ' nvc.Add("@ProcesssingGrp", ProcesssingGrp)
            nvc.Add("@StartDate", StartDate)
            nvc.Add("@EndDate", EndDate)

            sql = "select * from vwPaySchedule_Balances where WRID = @WRID and InmateID = @InmateID"
            sql += " and (PrdStart <= @StartDate and PrdEnd >= @EndDate"
            sql += " Or (PrdStart >= @StartDate and PrdStart <= @EndDate)"
            sql += " or (PrdEnd >= @StartDate and PrdEnd <= @EndDate))"

            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
            'TransCode,Sequence,AcctID,CourtID,PrdAmount,TotalAmount,PrdEnd,PrdStart

            GridView1.DataSource = dt2
            GridView1.DataBind()


            For Each y As DataRow In dt2.Rows
                Dim postamt As Decimal = 0 'Automatically stop payments when amount has been met.
                If y("PrdAmount") < y("Balance") Then
                    postamt = y("PrdAmount")
                Else
                    postamt = y("Balance")
                End If
                Label1.Text += postamt & " " & y("TransCode") & "<br>"

                If postamt <> 0 And y("TransCode") <> "BA" Then 'This prevents inserting rows where no money is due.

                    Label2.Text += postamt & " " & y("TransCode") & "<br>"
                    ' InsertProcessingTable(BatchID, StartDate, EndDate, y("TransCode"), y("Sequence"), y("AcctID"), "0", postamt, y("TotalAmount"), y("InmateID"), y("PrdStart"), y("PrdEnd"), y("Comments"), y("WRID"), y("schdid"))

                End If

            Next


            '/////////////////////////////Calculate the balance of account////////////////////////////////
            ' BalanceofAcct(InmateID, BatchID)
        Next







    End Sub

    Public Shared Function NextFriday() As String
        Dim CheckDayofWeek As Integer = JNTS.DateEval(Date.Now, "dayofweek")
        Dim CkNbrDays As Integer = 0

        If CheckDayofWeek <= 5 Then
            CkNbrDays = 5 - CheckDayofWeek
        ElseIf CheckDayofWeek = 6 Then
            CkNbrDays = 7
        Else
            CkNbrDays = 6
        End If

        Dim CheckFriday As DateTime = JNTS.DateAdd(Date.Now, "days", CkNbrDays) 'returns the friday of first check.
        Dim thenextFriday As String = JNTS.FormatDate(CheckFriday, "mm/dd/yyyy")

        Return thenextFriday
    End Function

    Public Shared Function ModTest(ByVal CheckNumber As Integer) As String
        Dim answer As String = "False"
        Dim x As Integer = CheckNumber Mod 2

        answer = x
        Return answer
    End Function


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim SearchString = "Rita Smith"
        'Dim myLable As String = WrkRelFunctions.AddWrkRelPrd(Inmateid)
        'Label1.Text = myLable


        Dim SqlSearch3 As String = "select acctdbid from wrk_account where freetext((acct_id,acctname,address1),'" & SearchString & "')"
        Dim SqlSearch1 As String = "select acctdbid from wrk_account where acctname,address1),'" & SearchString & "')"
        Dim dt As DataTable = JNTS.QueryDataTable(SqlSearch1, "db.dsn")


        GridView1.DataSource = dt
        GridView1.DataBind()

        'Dim nvc As New NameValueCollection
        'nvc.Add("@InmateID", Inmateid)

        'Dim sql As String = "select max(maxreldate) from wrk_Inmate_Sentence where inmateid = @InmateID"
        'Dim RelDate As String = ""
        'RelDate = JNTS.QuerySelectValue(sql, "db.dsn", nvc)
        'Dim PostRelDate As String = ""

        'If RelDate Is Nothing Then
        '    PostRelDate = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        'ElseIf RelDate = "" Then
        '    PostRelDate = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        'Else
        '    PostRelDate = JNTS.FormatDate(RelDate, "mm/dd/yyyy")
        'End If



        'Dim processid As String = "1067"
        'Dim nvc As New NameValueCollection
        'nvc.Add("@processid", processid)

        'Dim sql As String = "select * from wrk_CkProcess_Checks_Ln where ProcessID = @processid and VendorAcctID in ("
        'sql += " select Acct_ID from vwCkProcess_Checks_Trans where ProcessID = @processid and UniversalAcct = 'Y'"
        'sql += " )"
        'Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        'Dim ckLnNbr As Integer = 0
        'Dim VendorID As Integer = 0
        'Label1.Text = ""

        'For Each x As DataRow In dt.Rows
        '    nvc.Clear()
        '    nvc.Add("@processid", processid)

        '    ckLnNbr = x("CkLnDBID")
        '    VendorID = x("VendorAcctID")
        '    nvc.Add("@ckLnNbr", ckLnNbr)
        '    nvc.Add("@VendorAcctID", VendorID)

        '    sql = "select Distinct Book_No,RTRIM(FirstName) + ' ' + RTRIM(lastname) as Name from vwCkProcess_Checks_Trans where ProcessID = @processid and UniversalAcct = 'Y' and Acct_ID = @VendorAcctID"
        '    Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        '    Dim UpdateString As String = ""
        '    Dim myRowCnt As Integer = 0

        '    For Each y As DataRow In dt2.Rows
        '        If myRowCnt = dt2.Rows.Count - 1 Then
        '            UpdateString += y("Book_No") & "  " & y("Name") & ""
        '        Else
        '            UpdateString += y("Book_No") & "  " & y("Name") & " & vbcrlf & "
        '        End If


        '        myRowCnt = myRowCnt + 1
        '    Next

        '    nvc.Add("@UpdateString", UpdateString)
        '    sql = "update wrk_CkProcess_Checks_Ln set ckmemo = @UpdateString where CkLnDBID = @ckLnNbr"
        '    JNTS.QueryExec(sql, "db.dsn", nvc)

        '    Label1.Text += UpdateString

        'Next



        'Dim today As DateTime = "7/7/2014"
        ''Dim Week1 As DateTime = "8/1/2014"
        ''Dim Week2 As DateTime = "8/8/2014"

        ''Dim Weekday As String = JNTS.FormatDayOfWeek(today)
        ''Label1.Text = today.DayOfWeek

        ' ''Logic to get the date of Friday.  Evaluate check date to Friday to Friday.
        ''Dim TodayNbr As Integer = today.DayOfWeek
        ''Dim nbrdays As Integer = 0

        ''If TodayNbr <= 5 Then
        ''    nbrdays = 5 - TodayNbr
        ''ElseIf TodayNbr = 6 Then
        ''    nbrdays = 6
        ''Else
        ''    nbrdays = 5
        ''End If

        ''Dim Friday As DateTime = JNTS.DateAdd(today, "days", nbrdays)

        ' ''0 is Sunday

        ''Dim Modays As Integer = JNTS.DateDiff(Week2, today, "days")
        ''Dim x As Integer = 13 Mod 2
        'Label1.Text = ModEval(today)


    End Sub

    Public Shared Function ModEval(ByVal CheckDate As DateTime) As String
        'Logic to get the date of Friday.  Evaluate check date to Friday to Friday.
        Dim TodayNbr As Integer = Today.DayOfWeek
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



        Dim Modays As Integer = JNTS.DateDiff(CheckFriday, Friday, "days") 'Get the number of days from Friday of first check to processing date.

        Dim x As Integer = Modays Mod 2


        Return x
    End Function

   
End Class
