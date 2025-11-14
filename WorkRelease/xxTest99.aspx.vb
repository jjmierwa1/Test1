
Partial Class xxTest99
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Label1.Text = ""

        ' auditstuff()

        'JNTS.QueryExec("insert into wrk_ckprocess_checks_trans(ckprocdbid,processid,inmateid,Trans_Code,acct_id,payamt,trans_note,processorid,processdt,cknbr,Acct_ID_Temp,ckref) values(0,1,'3418','BA','9981',80,'Conversion Thru 08/14/2015','Convert34','08/14/2015',0,'','')", "db.dsn")
        'JNTS.QueryExec("insert into wrk_ckprocess_checks_trans(ckprocdbid,processid,inmateid,Trans_Code,acct_id,payamt,trans_note,processorid,processdt,cknbr,Acct_ID_Temp,ckref) values(0,1,'1136','BA','9390',112,'Conversion Thru 08/14/2015','Convert34','08/14/2015',0,'','')", "db.dsn")

        'FixMissingTrans()

        'updateAcctID()

        'CheckHdr()

        'fixprocessid()
       

        Dim startDate As DateTime = "02/01/2020"
        Dim EndDate As DateTime = "02/01/2020"
        Dim ProcesssingGrp As String = "0"
        Dim InmateID As String = "749"
        Dim WRID As String = "7053"
        Dim batchid As String = "9998"

        Dim nvc As New NameValueCollection
        nvc.Clear()
        nvc.Add("@WRID", WRID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@ProcesssingGrp", ProcesssingGrp)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@EndDate", EndDate)

        Dim sql As String = "select convert(decimal(9,2),prdamount) as prdamount1,convert(decimal(9,2),TotalAMount) as TotalAMount1,*"
        sql += "  from wrk_Inmate_PaySched where WRID = @WRID and InmateID = @InmateID"
        Sql += " and (PrdStart <= @StartDate and PrdEnd >= @EndDate"
        Sql += " Or (PrdStart >= @StartDate and PrdStart <= @EndDate)"
        Sql += " or (PrdEnd >= @StartDate and PrdEnd <= @EndDate))"

        Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        'TransCode,Sequence,AcctID,CourtID,PrdAmount,TotalAmount,PrdEnd,PrdStart

        For Each y As DataRow In dt2.Rows
            InsertProcessingTable(batchid, startDate, EndDate, y("TransCode"), y("Sequence"), y("AcctID"), y("CourtID"), y("PrdAmount1"), y("TotalAmount1"), y("InmateID"), y("PrdStart"), y("PrdEnd"), y("Comments"), y("WRID"), y("schdid"))
        Next



    End Sub

    Public Shared Function InsertProcessingTable(ByVal ProcessID As String, ByVal ProcessStartDt As DateTime, ByVal ProcessEndDt As DateTime, _
                                                 ByVal TransCode As String, ByVal Sequence As String, ByVal AcctID As String, _
                                                 ByVal CourtID As String, ByVal PrdAmount As String, ByVal TotalAmount As String, ByVal InmateID As String, _
                                                 ByVal PrdEnd As DateTime, ByVal PrdStart As DateTime, ByVal Comments As String, ByVal WRID As String, ByVal SchdID As String, Optional Case_No As String = "") As String

        Dim Postamt As Decimal = PrdAmount
        Dim ProcessDays As Integer = JNTS.DateDiff(ProcessStartDt, ProcessEndDt, "days")
        'Special Processing Code Logic
        If TransCode = "RB" Then
            Postamt = Postamt * ProcessDays
        End If


        'Dim db As New DB_Work
        'Dim con As New wrk_CKProcess_Temp1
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
        con.ReturnCk = "N"
        con.Case_No = Case_No
        con.Trans_Type = "E" 'Expense = E and Increase Bal/Check = I
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.payamt = TotalAmount
        Dim TempID As Integer = 0
        'Try
        TempID = con.SaveChangesInsert()
        ' TempID = con.CKProcDBID
        'Catch ex As Exception
        '    TempID = SchdID
        'End Try




        Dim con2 As New tbl_ProcessingWF_Ln()
        con2.ProcessID = ProcessID
        con2.InmateID = InmateID
        con2.Status = "P"
        con2.EffDate = Date.Now
        con2.CkProcDBID = TempID
        con2.SaveChangesInsert()


        'CourtID,TotalAmount,PrdEnd,PrdStart,WRID

        Return "Insert"
    End Function


    Sub auditstuff()
        Dim sql As String = "insert into xxAuditCount(inmateid,convertedcnt,sourcecnt)"
        sql += " select B.Book_No,count(A.inmateid) as myc,'0' as ac"
        sql += " from wrk_CkProcess_Checks_Trans A,wrk_Inmate B"
        sql += " where A.InmateID = B.InmateID"
        sql += " group by B.Book_No"
        JNTS.QueryExec(sql, "db.dsn")

        sql = "select book_no,'0' as ac,count(book_no) as bc from tbltrans where BOOK_NO not like 'A%' group by BOOK_NO"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn")

        For Each x As DataRow In dt.Rows
            sql = "insert into xxAuditCount(inmateid,convertedcnt,sourcecnt) values('" & x("book_no") & "','" & x("ac") & "','" & x("bc") & "')"
            JNTS.QueryExec(sql, "db.dsn")
        Next

        Label1.Text = "Done"

    End Sub


    Sub FixMissingTrans()
        '1136,
        Dim Sql As String = "select * from wrk_inmate where inmateid in (248,1840,3418,3423,3424,3426,3973,3990)"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "Db.dsn")

        Dim bookno As String = ""
        Dim Inmateid As String = ""

        For Each x As DataRow In dt.Rows
            bookno = x("book_no")
            Inmateid = x("Inmateid")
            missingTransactions(bookno, "0", Inmateid)
        Next


    End Sub


    Sub missingTransactions(ByVal Book_No As String, ByVal chkhdrid As Integer, ByVal InmateID As Integer)
        'Add this field for conversion then delete after scrubing data,  alter table wrk_ckprocess_checks_trans add cknbr varchar(20),Acct_ID_Temp varchar(10)

        'use this posting to create values for wrk_ckprocess_checks_ln

        Dim nvc As New NameValueCollection
        nvc.Add("@Book_No", Book_No)

        Dim sql As String = "select Acct_id,Bank_ref_no,Book_No,Trans_code,Trans_Date,Sys_Date,Oper_id,TRANS_AMT,trans_note,Trans_type,startcheckno "
        sql += " from tbltrans where Book_No = @Book_No"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn", nvc)

        Dim addcount As Integer = "0"
        For Each x As DataRow In dt.Rows
            nvc.Clear()

            nvc.Add("@InmateID", InmateID)
            nvc.Add("@chkhdrid", chkhdrid)
            nvc.Add("@Acct_id", x("Acct_id"))
            If IsDBNull(x("Bank_ref_no")) Then
                nvc.Add("@Bank_ref_no", "")
            Else
                nvc.Add("@Bank_ref_no", x("Bank_ref_no"))
            End If

            If IsDBNull(x("startcheckno")) Then
                nvc.Add("@startcheckno", "0")
            Else
                nvc.Add("@startcheckno", x("startcheckno"))
            End If

            nvc.Add("@Trans_code", x("Trans_code"))
            nvc.Add("@Trans_Date", x("Trans_Date"))
            nvc.Add("@TRANS_AMT", x("TRANS_AMT"))
            nvc.Add("@trans_note", x("trans_note"))



            sql = "select * from wrk_ckprocess_checks_trans  where inmateid = @InmateID"
            sql += " and Trans_Code = @Trans_code"
            sql += " and ProcessDt = @Trans_Date"
            sql += " and PayAmt = @TRANS_AMT"
            Dim dt34 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            If dt34.Rows.Count = 0 Then
                sql = "insert into wrk_ckprocess_checks_trans(ckprocdbid,processid,inmateid,Trans_Code,acct_id,payamt,trans_note,processorid,processdt,cknbr,Acct_ID_Temp,ckref)"
                sql += " values(0,1,@InmateID,@Trans_code,0,@TRANS_AMT,@trans_note,'Convert88',@Trans_Date,@startcheckno,@Acct_id,@Bank_ref_no)"
                JNTS.QueryExec(sql, "db.dsn", nvc)
                addcount = addcount + 1
            End If


        Next

        Label1.Text += "" & Book_No & " - " & addcount & "<br>"


    End Sub



    Sub updateAcctID()
        Dim sql As String = ""
        sql = " update wrk_ckprocess_checks_trans"
        sql += " set wrk_CkProcess_Checks_Trans.Acct_ID = wrk_Account.AcctDBID"
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID"
        sql += " where wrk_ckprocess_checks_trans.Acct_ID = 0"
        JNTS.QueryExec(sql, "db.dsn")


        'Use this query to set the account dbid from the account table.
        'update wrk_ckprocess_checks_trans
        'wrk_ckprocess_checks_trans.Acct_ID = wrk_Account.AcctDBID
        'from wrk_ckprocess_checks_trans
        '      join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID
        'where wrk_ckprocess_checks_trans.Acct_ID = 0

        'insert into wrk_CkProcess_Checks_Ln (Ckhdrdbid,processid,vendoracctid,checknbr,reference,ckamount,ckamtlong,ckdate,ckmemo,ckstatus,effdate,pospay,posdate)
        '      select '13' as CkHdrDBID,'1' as processid,acct_id,cknbr as checknbr,ckref as reference,payamt,'' as amtlong,CONVERT(VARCHAR(10), processdt, 101) as processdt,trans_note,'B',getdate(),'Y',getdate()
        '      from wrk_ckprocess_checks_trans where processid = 1

        'update wrk_ckprocess_checks_trans set processid = 2 where processid = 1


        sql = "insert into wrk_CkProcess_Checks_Ln (Ckhdrdbid,processid,vendoracctid,checknbr,reference,ckamount,ckamtlong,ckdate,ckmemo,ckstatus,effdate,pospay,posdate)"
        sql += " select '13' as CkHdrDBID,'1' as processid,acct_id,cknbr as checknbr,ckref as reference,payamt,'' as amtlong,CONVERT(VARCHAR(10), processdt, 101) as processdt,trans_note,'B',getdate(),'Y',getdate()"
        sql += " from wrk_ckprocess_checks_trans where processid = 1"
        JNTS.QueryExec(sql, "db.dsn")


        sql = "update wrk_ckprocess_checks_trans set processid = 2 where processid = 1"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub


    Sub CheckHdr()
        Dim sql As String = "select distinct ckdate from wrk_CkProcess_Checks_Ln where processid = 1"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Dim ckdate As String = ""
        Dim Mindate As String = ""
        Dim Maxdate As String = ""
        Dim nvc As New NameValueCollection

        Dim ProcessID As Integer = 0

        Try
            ProcessID = JNTS.QuerySelectValue("select max(processid) as lstnbr from wrk_CkProcess_Checks_Hdr", "db.dsn")
        Catch ex As Exception

        End Try

        If IsDBNull(ProcessID) Then
            ProcessID = 0
        Else
            'don't do anything
        End If

        For Each x As DataRow In dt.Rows
            nvc.Clear()
            ckdate = x("ckdate")
            nvc.Add("@ckdate", ckdate)
            ProcessID = ProcessID + 1
            nvc.Add("@ProcessID", ProcessID)

            'look at check number later
            sql = "select min(CheckNbr) as mindate,max(CheckNbr) as maxdate from wrk_ckprocess_checks_ln where ckdate = @ckdate and processid = 1"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            For Each r As DataRow In dt2.Rows
                Mindate = r("mindate")
                Maxdate = r("maxdate")
                nvc.Add("@Mindate", Mindate)
                nvc.Add("@Maxdate", Maxdate)

                sql = "insert into wrk_CkProcess_Checks_hdr(PosPayFile,CheckStartNbr,CheckEndNbr,ProcessStatus,ProcessID,CkDate,ProcessorID,ProcessDt,createtransactions,createvendors,createchecknbrs)"
                sql += "values('1',@Mindate,@Maxdate,'C',@ProcessID,@ckdate,'Converted',getdate(),'1','1','1')"
                JNTS.QueryExec(sql, "db.dsn", nvc)

                JNTS.QueryExec("update wrk_CkProcess_Checks_Ln set Processid = @ProcessID where CKDate = @ckdate and processid = 1", "db.dsn", nvc)
            Next

        Next

        ProcessID = ProcessID + 1
        nvc.Clear()
        nvc.Add("@ProcessID", ProcessID)
        'select * from sp_xlat where TranslateName = 'SysDefaults' and CheckProcessID = '5010'
        JNTS.QueryExec("update sp_xlat set Value_Integer = @ProcessID where TranslateName = 'SysDefaults' and Description = 'CheckProcessID'", "db.dsn", nvc)


    End Sub

    Sub fixprocessid()
        Dim sql As String = "select distinct processid,ckdate from wrk_CkProcess_Checks_Ln where effdate > '2015-08-18' "
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Dim processid As String = ""
        Dim processstart As DateTime
        Dim processend As DateTime

        Dim nvc As New NameValueCollection
        For Each x As DataRow In dt.Rows
            nvc.Clear()

            processid = x("processid")
            processstart = JNTS.FormatDate(x("ckdate"), "yyyy-mm-dd")
            processend = JNTS.FormatDate(x("ckdate"), "yyyy-mm-dd") & " 23:59:00.000"

            nvc.Add("@processid", processid)
            nvc.Add("@processstart", processstart)
            nvc.Add("@processend", processend)



            sql = "update wrk_CkProcess_Checks_Trans set processid = @processid where processdt between @processstart and @processend and ProcessID = 2"
            JNTS.QueryExec(sql, "db.dsn", nvc)

        Next
    End Sub

End Class
