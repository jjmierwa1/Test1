
Partial Class Updates_Conversion
    Inherits System.Web.UI.Page

    'Add this field for conversion then delete after scrubing data,  alter table wrk_ckprocess_checks_trans add cknbr varchar(20),Acct_ID_Temp varchar(10)
    'alter table wrk_ckprocess_checks_trans add ckref varchar(20)
    'change checknbr to text fields 20 characters.

    '    drop view vwInmate_WR_Current
    'go
    'Create view [dbo].[vwInmate_WR_Current]
    'as
    'select A.*,B.Book_No,b.FirstName,b.LastName,b.Gender,b.wrtype 
    'from wrk_Inmate_wr A,wrk_Inmate B
    'where A.InmateId = B.InmateID
    'and A.WR_Began = (Select MAX(B.wr_began) from wrk_Inmate_wr B where A.InmateId = B.InmateId)


    'GO
   

    'bring data from transaction table into the check table to get check numbers posted.
    '    select '13' as CkHdrDBID,'1' as processid,acct_id,'0' as checknbr,cknbr as reference,payamt,'' as amtlong,CONVERT(VARCHAR(10), processdt, 101) as processdt,trans_note,'B',getdate(),'Y',getdate()
    'from wrk_ckprocess_checks_trans where processid = 1


    'maybe use this to create a different batch for each check run 
    'select distinct ckdate from wrk_ckprocess_checks_ln put results in hdr record.

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' addaccounts()
        'select * from wrk_RunCtnl  See if I can add values to this table with conversion.
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        JNTS.QueryExec("update sp_Xlat set Value_Text = 'C' where XlatDBID = 115", "db.dsn") 'Close all the batches
        JNTS.QueryExec("update sp_xlat set Value_Integer= '3222'  where TranslateName = 'SysDefaults' And Description = 'LastProcessID'", "db.dsn") 'Set to last processedid


        ' Account()

        ' addaccounts()

        ' CheckHdr() 'Create the transactions in the header for the checks.


        ' SetHomeDet() 'create the flag for the home detention people

        '  PopRB() 'Popluate the room and board transaction row. Do after HomeDet file


        ' PopRP() 'Populate restitution payment schedule.

        'fixprocessid()

        CheckDeposits()


        Label1.Text = "Done"
    End Sub

    Sub CheckDeposits()
        Dim sql As String = "select * from wrk_CkProcess_Checks_trans where Trans_Code = 'C'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim rowid As Integer = 1076
        Dim Inmateid As String = ""
        Dim ProcessDt As String = ""
        Dim PayAmt As String = ""
        For Each x As DataRow In dt.Rows
            rowid = rowid + 1
            Inmateid = x("InmateID")
            ProcessDt = JNTS.FormatDate(x("ProcessDt"), "yyyy-mm-dd")
            PayAmt = x("PayAmt")

            sql = "insert into wrk_Receipts(InmateID,InmateReceiptID,CheckDate,CkAmt,CkVendor,CkNbr,Notes,ReferenceInfo)"
            sql += " values('" & Inmateid & "','" & rowid & "','" & ProcessDt & "'," & PayAmt & ",'Convert','','','C')"
            JNTS.QueryExec(sql, "db.dsn")
        Next

        'Put the checks into the workflow table.
        sql += "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select Inmateid,recptid,'R' as ProcessStatus,'0' as ProcessID,checkdate as Effdate,'1'"
        sql += " from wrk_Receipts where RecptID not in (Select distinct RecptID from wrk_Receipt_wf)"
        JNTS.QueryExec(sql, "db.dsn")


        sql = "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select InmateID,RecptID,'D' as ProcessStatus,ProcessID,EffDate,UpdtBy"
        sql += " from wrk_Receipt_wf where ProcessID = '0' and RecptID not in (Select Distinct RecptID from wrk_Receipt_wf where ProcessStatus = 'D')"
        JNTS.QueryExec(sql, "db.dsn")


        'add a batch Id
        CleanCkDepositWF()


        sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'SD' as Transcode,'2' as sequence,A.Acct_id,0,B.WRID,'0' as calendarid,sum(A.payamt) as prdamount,sum(A.payamt) as totalamount,'Convert' as updtby,getdate() as effdate,A.InmateID,B.Wr_Began as prdend,'' as comments,B.Wr_Began as prdstart"
        sql += " from wrk_CkProcess_Checks_Trans A,wrk_Inmate_wr B "
        sql += " where A.Trans_Code = 'sd'"
        sql += " and A.InmateID = B.InmateId"
        sql += " group by B.WRID,B.Wr_Began,A.Acct_id,A.InmateID"
        sql += " having sum(A.payamt) > 0"
        JNTS.QueryExec(sql, "db.dsn")


    End Sub

    Sub CleanCkDepositWF()
        Dim sql As String = "select Distinct EffDate from wrk_Receipt_wf where ProcessID = '0' and ProcessStatus = 'D' "
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim BatchID As Integer = "1038"
        Dim BatchDt As String = ""
        For Each x As DataRow In dt.Rows
            BatchID = BatchID + 1
            BatchDt = JNTS.FormatDate(x("EffDate"), "yyyy-mm-dd")

            sql = "update wrk_Receipt_wf set ProcessID = '" & BatchID & "' where ProcessID = '0' and ProcessStatus = 'D' and Effdate = '" & BatchDt & "'"
            JNTS.QueryExec(sql, "db.dsn")

        Next


        sql = "insert into WRK_PROCESS_SCHEDULE(ProcessID,ProcessName,ProcessDate,AccrueThruDT,EffDt,UpDtBy,Batchtotal)"
        sql += " select ProcessID,'Deposit' as ProcessName,CheckDate as ProcessDt,CheckDate as Acrruedt,CheckDate as effDt,'Convert' as Updtby,Sum(CkAmt) as BatchTotal"
        sql += " from vwReceipts_WF"
        sql += " where ProcessID not in (Select ProcessID from WRK_PROCESS_SCHEDULE where ProcessName = 'Deposit')"
        sql += " group by ProcessID,CheckDate"
        JNTS.QueryExec(sql, "db.dsn")



        sql = "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select InmateID,RecptID,'P' as ProcessStatus,ProcessID,EffDate,UpdtBy"
        sql += " from wrk_Receipt_wf where ProcessID <> '0' and ProcessStatus = 'D'"
        sql += " and RecptID in (Select Distinct RecptID from wrk_Receipts where CkVendor= 'Convert')"
        JNTS.QueryExec(sql, "db.dsn")


    End Sub

    Public Shared Function GetIleadWR(ByVal InmateList As String) As DataTable
        Dim sql As String = "select A.FCARNO,A.LAST,A.FIRST,A.MIDDLE,A.DOB"
        sql += " ,A.StreetNbr,A.Street,A.APT_FLR,A.CITY,A.STATE,A.ZIP,A.HM_CITY,A.HM_NUM,rtrim(A.HM_CITY) + '-' + A.HM_NUM as HomePH,A.Sex,B.facility "
        sql += " FROM NMMAIN A,JFacilty B"
        sql += " where A.name_id = B.name_id"
        sql += " and b.facility in ('home','work') "
        sql += " and b.name_id <> 0"
        sql += " and A.fcarno not in (" & InmateList & ")"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads")



        Return dt
    End Function

    Sub addaccounts()

        Dim starttime As DateTime
        Dim endtime As DateTime
        Dim startjob As DateTime = Date.Now
        Dim endjob As DateTime
        Dim timediff As Decimal


        Dim chkhdrid As Integer = 13 ' JNTS.QueryInsertAuto(sql2, "db.dsn")
        Dim bookreport As String = ""


        Dim dtlist As DataTable = JNTS.QueryDataTable("select Book_no from wrk_inmate", "db.dsn")
        Dim BookList As String = ""
        Dim counter As Integer = "0"
        For Each r As DataRow In dtlist.Rows
            counter = counter + 1

            If counter = 1 Then
                BookList += "'" & r("Book_no") & "'"
            Else
                BookList += ",'" & r("Book_no") & "'"
            End If

        Next


        Dim IleadActive As String = ""
        Dim InmateID As Integer = "0"

        'Dim ileadsfolks As DataTable = GetIleadWR(BookList) ' This is a listing of active work release staff.
        'counter = 0
        'For Each r As DataRow In ileadsfolks.Rows
        '    counter = counter + 1

        '    If counter = 1 Then
        '        IleadActive += "'" & r("FCarno") & "'"
        '    Else
        '        IleadActive += ",'" & r("FCarno") & "'"
        '    End If
        'Next

        'modify this query to pull all information by date.  Set transdate to be a little more current.
        Dim sql As String = "select * from tblinmate WHERE BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
        sql += " and book_no in (select Distinct Book_no from tbltrans where trans_date > '2013-01-01')"
        sql += " and PAY_FREQUENCY in (1,2)"
        If dtlist.Rows.Count > 0 Then
            sql += " and book_no not in (" & BookList & ")"
        End If

        ' sql += " and book_no in (" & IleadActive & ")"

        'sql += " and book_no in ('046141','030211'"
        'sql += " ,'048634'"
        'sql += " ,'031577'"
        'sql += " ,'049892'"
        'sql += " ,'047116'"
        'sql += " ,'016335'"
        'sql += " ,'049325'"
        'sql += " ,'050282'"
        'sql += " ,'038650')"

        ' sql += " and book_no = '" & bookreport & "'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")

        Dim BOOK_NO As String
        Dim FULL_NAME As String
        Dim CASE_NO As String
        Dim COURT As String
        Dim DATE_WR_BEGAN As String
        Dim DAYS_PER_PAY As String
        Dim DOW_PAID As String
        Dim FIRST_PAY_DATE As String
        Dim LAST_NOTES As String
        Dim LAST_PAY As String
        Dim PAY_FREQUENCY As String
        Dim PAY_RATE As String
        Dim SEC_DEPOSIT As String
        Dim SENTENCE_DATE As String
        Dim LAST_ST_BAL As String
        Dim HOME_DET_DATE As String
        Dim NOTES As String
        Dim NOTE_UPDATE As String
        Dim FINAL_RELEASE_DATE As String

        Dim nvc As New NameValueCollection

        For Each x As DataRow In dt.Rows
            starttime = Date.Now
            InmateID = 0

            nvc.Clear()
            bookreport = x("BOOK_NO")

            BOOK_NO = x("BOOK_NO")
            FULL_NAME = x("FULL_NAME")
            CASE_NO = x("CASE_NO")
            COURT = x("COURT")


            If x("PAY_FREQUENCY") = "1" Then
                PAY_FREQUENCY = 115
                DAYS_PER_PAY = 115
            Else
                DAYS_PER_PAY = 116
                PAY_FREQUENCY = 116
            End If

            Dim temp As String = Mid(x("DOW_PAID"), 1, 3)

            If temp = "SUN" Then
                DOW_PAID = 0
            ElseIf temp = "MON" Then
                DOW_PAID = 1
            ElseIf temp = "TUE" Then
                DOW_PAID = 2
            ElseIf temp = "WED" Then
                DOW_PAID = 3
            ElseIf temp = "THU" Then
                DOW_PAID = 4
            ElseIf temp = "AHU" Then
                DOW_PAID = 4
            ElseIf temp = "FRI" Then
                DOW_PAID = 5
            ElseIf temp = "SAT" Then
                DOW_PAID = 6
            Else
                DOW_PAID = 5
            End If

            FIRST_PAY_DATE = x("FIRST_PAY_DATE")

            If IsDBNull(x("note_update")) Then
                LAST_NOTES = x("LAST_PAY")
            Else
                LAST_NOTES = x("note_update")
            End If

            LAST_PAY = x("LAST_PAY")
            PAY_RATE = x("PAY_RATE")
            SEC_DEPOSIT = x("SEC_DEPOSIT")
            SENTENCE_DATE = x("SENTENCE_DATE")
            LAST_ST_BAL = x("LAST_ST_BAL")
            HOME_DET_DATE = x("HOME_DET_DATE")
            NOTES = x("NOTES")

            If IsDBNull(x("NOTE_UPDATE")) Then
                NOTE_UPDATE = ""
            Else
                NOTE_UPDATE = x("NOTE_UPDATE")
            End If


            If IsDBNull(x("FINAL_RELEASE_DATE")) Then
                Dim temp2 As DateTime = x("FIRST_PAY_DATE")
                Dim temp3 As DateTime = JNTS.DateAdd(temp2, "years", 3)
                FINAL_RELEASE_DATE = temp3
            Else
                FINAL_RELEASE_DATE = x("FINAL_RELEASE_DATE")
            End If


            nvc.Add("@BOOK_NO", BOOK_NO)
            nvc.Add("@FULL_NAME", FULL_NAME)
            nvc.Add("@CASE_NO", CASE_NO)
            nvc.Add("@COURT", COURT)

            If IsDBNull(x("DATE_WR_BEGAN")) Then
                DATE_WR_BEGAN = x("SENTENCE_DATE")
            Else
                DATE_WR_BEGAN = x("DATE_WR_BEGAN")
            End If

            nvc.Add("@DATE_WR_BEGAN", DATE_WR_BEGAN)
            nvc.Add("@DAYS_PER_PAY", DAYS_PER_PAY)


            nvc.Add("@DOW_PAID", DOW_PAID)
            nvc.Add("@FIRST_PAY_DATE", FIRST_PAY_DATE)
            nvc.Add("@LAST_NOTES", LAST_NOTES)
            nvc.Add("@LAST_PAY", LAST_PAY)
            nvc.Add("@PAY_FREQUENCY", PAY_FREQUENCY)
            nvc.Add("@PAY_RATE", PAY_RATE)
            nvc.Add("@SEC_DEPOSIT", SEC_DEPOSIT)
            nvc.Add("@SENTENCE_DATE", SENTENCE_DATE)
            nvc.Add("@LAST_ST_BAL", LAST_ST_BAL)
            nvc.Add("@HOME_DET_DATE", HOME_DET_DATE)
            nvc.Add("@NOTES", NOTES)
            nvc.Add("@NOTE_UPDATE", NOTE_UPDATE)
            nvc.Add("@FINAL_RELEASE_DATE", FINAL_RELEASE_DATE)





            InmateID = WrkRelFunctions.AddInmate(BOOK_NO)

            If InmateID > "0" Then



                WrkRelFunctions.ChargesAdd(InmateID)
                WrkRelFunctions.SentenceAdd(InmateID)

                nvc.Add("@InmateID", InmateID)

                Dim tempdt As DataTable = JNTS.QueryDataTable("select * from wrk_Inmate_wr where inmateid = @inmateid", "db.dsn", nvc)

                'Add the work release period.

                If tempdt.Rows.Count = 0 Then
                    sql = "insert into wrk_Inmate_wr(inmateid,wr_began,wr_end,payfreq,ckrunfirst,ckrunlast,updtby,effdate,ckrundt,hrlyrate,stdhrs)"
                    sql += " values(@InmateID,@DATE_WR_BEGAN,@FINAL_RELEASE_DATE,@PAY_FREQUENCY,@FIRST_PAY_DATE,@LAST_PAY,'convert',@SENTENCE_DATE,@DOW_PAID,@PAY_RATE,'0')"
                    JNTS.QueryExec(sql, "db.dsn", nvc)

                    If NOTES <> "" Then
                        sql = "insert into wrk_inmate_memo(inmateid,memodate,MemoAuthor,MemoTxt)"
                        sql += " values(@InmateID,@LAST_NOTES,'Convert',@NOTES)"
                        JNTS.QueryExec(sql, "db.dsn", nvc)
                    End If


                    Transactions(BOOK_NO, chkhdrid, InmateID)

                End If


            End If



            endtime = Date.Now
            timediff = JNTS.DateDiff(starttime, endtime, "seconds")

            WrkRelFunctions.wrkAudit("InmateConvert", InmateID, "Conversion", bookreport, timediff)
        Next


        updateAcctID() 'copy the account dbid to the transaction table.

        '  Next
        CheckHdr() 'Create the transactions in the header for the checks.


        SetHomeDet() 'create the flag for the home detention people

        PopRB() 'Popluate the room and board transaction row. Do after HomeDet file


        PopRP() 'Populate restitution payment schedule.

        fixprocessid()
        ' Label1.Text = "ProcessID complete."


        endjob = Date.Now

        WrkRelFunctions.wrkAudit("Conversion", "0", startjob, endjob, timediff)

    End Sub

    Sub CleanZip()
        Dim sql As String = "insert into sp_ZipCode(zipcode,city,state,type)"
        sql += " values('00000','Not Defined','NA','None')"
        JNTS.QueryExec(sql, "db.dsn")

        sql = " update wrk_account set zip = '00000' where zip = ''"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub


    Sub Account()
        ' JNTS.QueryExec("delete from wrk_account where AcctDBID >= 7198", "db.dsn")
        Dim sql As String = "select * from tblAccount"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")
        Dim nvc As New NameValueCollection
        Dim isitthere As String = "N"
        Dim dt2 As DataTable = JNTS.QueryDataTable("Select * from wrk_account", "db.dsn")
        For Each x As DataRow In dt.Rows
            nvc.Clear()
            isitthere = "N"
            nvc.Add("@Acct_Id", x("Acct_Id"))
            nvc.Add("@Acct_Addr1", JNTS.TitleCase(x("Acct_Addr1")))
            nvc.Add("@Acct_Addr2", JNTS.TitleCase(x("Acct_Addr2")))
            nvc.Add("@Acct_Name", JNTS.TitleCase(x("Acct_Name")))
            nvc.Add("@Zip", x("Zip"))
            If x("UniversalAcct") = "Y" Then
                nvc.Add("@UniveralAcct", "Y")
            Else
                nvc.Add("@UniveralAcct", "N")
            End If

            For Each y As DataRow In dt2.Rows
                If Trim(UCase(y("Acct_Id"))) = Trim(UCase(x("Acct_Id"))) Then
                    isitthere = "Y"
                End If
            Next

            If isitthere = "N" Then
                sql = "insert into wrk_Account(Acct_ID,AcctName,Address1,Address2,Zip,UniversalAcct,EffDt,PrintCk)"
                sql += " values(@Acct_Id,@Acct_Name,@Acct_Addr1,@Acct_Addr2,@Zip,@UniveralAcct,Getdate(),'Y')"
                JNTS.QueryExec(sql, "db.dsn", nvc)
            End If





        Next




        CleanZip() 'Updates accounts with no zip code and adds the default to the system.



    End Sub

    Sub TransCode()
        'not needed. transactions are in xlat table.
        JNTS.QueryExec("Delete from wrk_TransCode", "db.dsn")
        Dim sql As String = "select * from tblTransCode"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")
        Dim nvc As New NameValueCollection

        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@Trans_Code", x("Trans_Code"))
            nvc.Add("@Trans_Descr", JNTS.TitleCase(x("Trans_Desc")))
            nvc.Add("@Default_Acct_ID", x("Default_Acct_ID"))
            nvc.Add("@Trans_Type", x("Trans_Type"))
            nvc.Add("@Write_Checks", x("Write_Checks"))
            nvc.Add("@Arrear_Flag", x("Arrear_Flag"))
            nvc.Add("@Default_Amount", x("Default_Amount"))


            sql = "insert into wrk_TransCode(Trans_Code,Trans_Descr,Default_Acct_ID,Trans_Type,Write_Checks,Arrear_Flag,Default_Amount,Updtby,EffDt)"
            sql += " values(@Trans_Code,@Trans_Descr,@Default_Acct_ID,@Trans_Type,@Write_Checks,@Arrear_Flag,@Default_Amount,'Convert',getdate())"
            JNTS.QueryExec(sql, "db.dsn", nvc)

        Next


    End Sub

    Sub Transactions(ByVal Book_No As String, ByVal chkhdrid As Integer, ByVal InmateID As Integer)
        'Add this field for conversion then delete after scrubing data,  alter table wrk_ckprocess_checks_trans add cknbr varchar(20),Acct_ID_Temp varchar(10)

        'use this posting to create values for wrk_ckprocess_checks_ln

        Dim nvc As New NameValueCollection
        nvc.Add("@Book_No", Book_No)

        Dim sql As String = "select Acct_id,Bank_ref_no,Book_No,Trans_code,Trans_Date,Sys_Date,Oper_id,TRANS_AMT,trans_note,Trans_type,startcheckno "
        sql += " from tbltrans where Book_No = @Book_No"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn", nvc)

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



            sql = "insert into wrk_ckprocess_checks_trans(ckprocdbid,processid,inmateid,Trans_Code,acct_id,payamt,trans_note,processorid,processdt,cknbr,Acct_ID_Temp,ckref)"
            sql += " values(0,1,@InmateID,@Trans_code,0,@TRANS_AMT,@trans_note,'Convert',@Trans_Date,@startcheckno,@Acct_id,@Bank_ref_no)"
            JNTS.QueryExec(sql, "db.dsn", nvc)

        Next



    End Sub

   

    Sub updateAcctID()
        Dim sql As String = " update wrk_ckprocess_checks_trans"
        sql += " set wrk_CkProcess_Checks_Trans.Acct_ID = wrk_Account.AcctDBID"
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID"
        sql += " where wrk_ckprocess_checks_trans.Acct_ID = 0"
        JNTS.QueryExec(sql, "db.dsn")


        'Use this query to set the account dbid from the account table.
        'update wrk_ckprocess_checks_trans
        'set wrk_ckprocess_checks_trans.Acct_ID = wrk_Account.AcctDBID
        'from wrk_ckprocess_checks_trans 
        'join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID
        'where wrk_ckprocess_checks_trans.Acct_ID = 0


        sql = "insert into wrk_CkProcess_Checks_Ln (Ckhdrdbid,processid,vendoracctid,checknbr,reference,ckamount,ckamtlong,ckdate,ckmemo,ckstatus,effdate,pospay,posdate)"
        sql += " select '13' as CkHdrDBID,'1' as processid,acct_id,cknbr as checknbr,ckref as reference,payamt,'' as amtlong,CONVERT(VARCHAR(10), processdt, 101) as processdt,trans_note,'B',getdate(),'Y',getdate()"
        sql += " from wrk_ckprocess_checks_trans where processid = 1"
        JNTS.QueryExec(sql, "db.dsn")


        sql = "update wrk_ckprocess_checks_trans set processid = 2 where processid = 1"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub fixprocessid()
        Dim sql As String = "select distinct processid,ckdate from wrk_CkProcess_Checks_Ln "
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


    Sub CheckHdr()
        Dim sql As String = "select distinct ckdate from wrk_CkProcess_Checks_Ln"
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
            sql = "select min(CheckNbr) as mindate,max(CheckNbr) as maxdate from wrk_ckprocess_checks_ln where ckdate = @ckdate"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            For Each r As DataRow In dt2.Rows
                Mindate = r("mindate")
                Maxdate = r("maxdate")
                nvc.Add("@Mindate", Mindate)
                nvc.Add("@Maxdate", Maxdate)

                sql = "insert into wrk_CkProcess_Checks_hdr(CheckStartNbr,CheckEndNbr,ProcessStatus,ProcessID,CkDate,ProcessorID,ProcessDt,createtransactions,createvendors,createchecknbrs)"
                sql += "values(@Mindate,@Maxdate,'A',@ProcessID,@ckdate,'Converted',getdate(),'1','1','1')"
                JNTS.QueryExec(sql, "DB.DSN", nvc)

                JNTS.QueryExec("update wrk_CkProcess_Checks_Ln set Processid = @ProcessID where CKDate = @ckdate", "db.dsn", nvc)
            Next

        Next


    End Sub



    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Account()

        Label1.Text = "Accounts have been updated."
    End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'CheckHdr()

        'Label1.Text = "The check batches have been created.."
    End Sub


    Sub SetHomeDet()
        Dim sql As String = "Select Distinct Book_No from tblInmate where dow_paid = 'wednesday'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn")
        Dim book_no As String = ""

        For Each x As DataRow In dt.Rows
            book_no = x("book_no")
            sql = "update wrk_inmate set wrtype = 'H' where Book_No = '" & book_no & "'"
            JNTS.QueryExec(sql, "db.dsn")

        Next


    End Sub

    Sub PopRB()
        Dim sql As String = "insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode,'1' as sequence,'7182' as accid,0,wrid,'0' as calendarid,'14' as prdamount,'99999' as totalamount,'Convert' as updtby,getdate() as effdate,inmateid,wr_end as prdend,'' as comments,wr_began as prdstart"
        sql += " from vwInmate_WR_Current where wrtype = 'W'"
        JNTS.QueryExec(sql, "db.dsn")

        sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode,'1' as sequence,'7182' as accid,0,wrid,'0' as calendarid,'16' as prdamount,'99999' as totalamount,'Convert' as updtby,getdate() as effdate,inmateid,wr_end as prdend,'' as comments,wr_began as prdstart"
        sql += " from vwInmate_WR_Current where wrtype = 'H'"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopRP()
        Dim dtlist As DataTable = JNTS.QueryDataTable("select Book_no from wrk_inmate", "db.dsn")
        Dim BookList As String = ""
        Dim counter As Integer = "0"
        For Each r As DataRow In dtlist.Rows
            counter = counter + 1

            If counter = 1 Then
                BookList += "'" & Trim(r("Book_no")) & "'"
            Else
                BookList += ",'" & Trim(r("Book_no")) & "'"
            End If

        Next

        Label1.Text = ""

        Dim sql As String = "select Trans_code,'25' as Sequence,Acct_id,'0' as Courtid,'0' as calendarid,pay_amount as prdamount,total_due as totalamount,getdate() as effdate,Book_no as Book_no"
        sql += " from tblPayTo"
        sql += " where trans_code = 'RP' and total_due <> total_paid and Pay_status = 'A'"
        sql += " and book_no in (" & BookList & ")"
        Label1.Text += sql & "<br>"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn")

        Dim nvc As New NameValueCollection
        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@Trans_code", x("Trans_code"))
            nvc.Add("@Sequence", x("Sequence"))
            nvc.Add("@Acct_id", x("Acct_id"))
            nvc.Add("@Courtid", x("Courtid"))
            nvc.Add("@prdamount", x("prdamount"))
            nvc.Add("@totalamount", x("totalamount"))
            nvc.Add("@effdate", x("effdate"))
            nvc.Add("@Book_no", x("Book_no"))


            sql = "select * from vwInmate_WR_Current where book_no = @Book_no"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            For Each r As DataRow In dt2.Rows
                nvc.Add("@inmateid", r("inmateid"))
                nvc.Add("@prdend", r("wr_end"))
                nvc.Add("@prdstart", r("wr_began"))
                nvc.Add("@wrid", r("wrid"))
            Next


            sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
            sql += " values(@Trans_code,'999','0','0',@wrid,'0',@prdamount,@totalamount,'Convert',@effdate,@inmateid,@prdend,@Acct_id,@prdstart)"
            JNTS.QueryExec(sql, "db.dsn", nvc)


        Next


        'set the account numbers based on putting the actual account in the comments field.
        sql = "update wrk_inmate_paysched"
        sql += " set wrk_Inmate_PaySched.AcctID = wrk_Account.AcctDBID"
        sql += " from wrk_Inmate_PaySched"
        sql += " join wrk_Account on wrk_inmate_paysched.comments = wrk_Account.Acct_ID"
        sql += " where wrk_Inmate_PaySched.AcctID = 0"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update wrk_inmate_paysched set comments = '' where comments <> ''"
        JNTS.QueryExec(sql, "db.dsn", nvc)

    End Sub

    Protected Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SetHomeDet() 'create the flag for the home detention people

        PopRB() 'Popluate the room and board transaction row. Do after HomeDet file


        PopRP() 'Populate restitution payment schedule.

    End Sub

    Protected Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        fixprocessid()
        Label1.Text = "ProcessID complete."
    End Sub

    
End Class





'Sub AddInmates(ByVal InmateID As String)

'    Dim nvc As New NameValueCollection
'    nvc.Add("@search", InmateID)
'    ' Dim Dt As DataTable = JNTS.QueryDataTable("Select * from wrk_Inmate where Book_No = @BookNo", "db.dsn", nvc)


'    Dim dt34 As DataTable = JNTS.QueryDataTable("select * from wrk_Inmate where Book_No = @search", "db.dsn", nvc)

'    If dt34.Rows.Count = 0 Then
'        Dim sql As String = "Select FCARNO,LAST,FIRST,MIDDLE,DOB,rtrim(StreetNbr) + ' ' + Street as Street1"
'        sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
'        sql += " FROM NMMAIN"
'        sql += " where FCARNO = @search"
'        Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)

'        If dt.Rows.Count = 1 Then
'            For Each x As DataRow In dt.Rows

'                Dim db As New DB_Work
'                Dim con As New wrk_Inmate
'                con.Book_No = x("FCARNO")
'                con.CellPh = ""
'                con.DOB = x("dob")
'                con.FirstName = x("FIRST")
'                con.LastName = x("LAST")
'                con.Middle = x("MIDDLE")
'                con.Updtby = "dcree"
'                con.WorkPh = ""
'                con.WrkExt = ""
'                con.Gender = x("Sex")
'                con.HomePh = x("HomePH")
'                con.EffDate = Date.Now
'                con.WRType = "W"

'                db.wrk_Inmate.AddObject(con)
'                db.SaveChanges()

'                'Add Address information
'                Dim InmateID As Integer = con.InmateID

'                Dim con2 As New wrk_Inmate_Address
'                con2.AptNbr = x("APT_FLR")
'                con2.City = x("CITY")
'                con2.EffDate = Date.Now
'                con2.InmateID = InmateID
'                con2.State = x("STATE")
'                con2.Street1 = Trim(x("StreetNbr")) & " " & x("Street")
'                con2.Updtby = "dcree"
'                con2.Zip = x("ZIP")
'                con2.EffDate = Date.Now

'                db.wrk_Inmate_Address.AddObject(con2)
'                db.SaveChanges()

'                Dim dt2 As DataTable = JNTS.QueryDataTable("select * from wrk_account where acct_id = @search", "db.dsn", nvc)
'                If dt2.Rows.Count = 0 Then
'                    'Set up the Inmate account.  Payments to inmate are set up at beginning.
'                    Dim con3 As New wrk_Account
'                    con3.Acct_ID = x("FCARNO")
'                    con3.AcctName = JNTS.TitleCase(x("FIRST")) & " " & Mid(x("MIDDLE"), 1, 1) & " " & JNTS.TitleCase(x("LAST"))
'                    con3.Address1 = x("StreetNbr") & " " & x("Street")
'                    con3.Address2 = x("APT_FLR")
'                    con3.Zip = x("ZIP")
'                    con3.EffDt = Date.Now
'                    con3.UniversalAcct = "N"
'                    con3.PrintCk = "Y"
'                    db.wrk_Account.AddObject(con3)
'                    db.SaveChanges()
'                End If

'            Next
'        End If
'    End If

'End Sub

'select * from Jmmain
'select top 1000 *
'--select name_id,book_id,JSection,Facility 
'from JFacilty where JSection = 'work'

'select * from tblpayto where pay_status = 'A'
'select * from tblinmate WHERE BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')
'and final_release_date is null
'and book_no not in ( select Distinct Book_no from tbltrans)


'select distinct acct_name 
'--select *
'from dbo.tblAccount
'where acct_name not in (select acctName from dc_workrelease.dbo.wrk_account)

'select * from tbltrans
'select * from tblReceiptbook

'SELECT 'Select * from ' + name from sys.tables

'SELECT
'    sysobjects.Name
'    , sysindexes.Rows
'FROM
'    sysobjects
'    INNER JOIN sysindexes
'    ON sysobjects.id = sysindexes.id
'WHERE
'    type = 'U'
'    AND sysindexes.IndId < 2

'    select Acct_id,Bank_ref_no,Book_no,Trans_code,Trans_date,Sys_date,Oper_id,Trans_amt,Trans_note 
'    from tbltrans where book_no = '016411' and trans_date >= '2014-05-01 00:00:00.000'

'    select Sum(Trans_amt) 
'    from tbltrans where book_no = '016411' --and trans_date >= '2014-05-01 00:00:00.000'
'    and trans_code in ('C')

'     select Sum(Trans_amt) 
'    from tbltrans where book_no = '016411' --and trans_date >= '2014-05-01 00:00:00.000'
'    and trans_code not in ('C')




'    Select * from tblBankRef
'Select * from tblCheckRegister
'Select * from tblTransOLD
'Select * from tblPayToOLD
'Select * from tblInmateOLD
'Select * from tblInmateOLD2
'Select * from tblInmate
'Select * from ASDB_CASE_MGR
'Select * from ASDB_CHARGES
'Select * from ASDB_DOCKETS
'Select * from ASDB_HOURS_WORKED
'Select * from ASDB_ORGANIZATION
'Select * from tblTransCode
'Select * from tblAccount
'Select * from ASDB_SERVICE
'Select * from WRDB_AS_INMATE
'Select * from tblPayTo
'Select * from tblTrans
'Select * from tblZIP
'Select * from tblAcctChngTracking
'Select * from tblAltDeposits
'Select * from tblReceiptBook
'Select * from tblDeletedReceipts
'Select * from tblDeletedTracking
'Select * from tblCheckRegisterOLD
'Select * from tblBankRefTemp
'Select * from tblBankRef_OLD
'Select * from WRDB_NOTES
'Select * from tblBankRef_8_15_08
'Select * from tblBankRef_8_22_08
'Select * from tblUsers
'Select * from dtproperties
'Select * from tblTable