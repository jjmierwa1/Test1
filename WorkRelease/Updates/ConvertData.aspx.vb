
Partial Class Updates_ConvertData
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ImportArrearage() 'This gets all the raw data for arrear.  Does not post to accounts.

        Account() 'Find any accounts that have not been set up.


        'DeleteCurrentData() 'Clean all the data tables.
        ' saveReceipts() 'save Checks that have been entered for testing.

        ' Step 1
        LoadTransactionArrearge() 'Load the transactions
        WrkRelFunctions.wrkAudit("LoadTransactions", "0", "Step1", "", Date.Now)

        'Step 2
        updateAcctID()
        WrkRelFunctions.wrkAudit("updateAcctID", "0", "Step2", "", Date.Now)

        'step 3
        CheckHdr()
        WrkRelFunctions.wrkAudit("CheckHdr", "0", "Step3", "", Date.Now)

        'step 4
        fixprocessid()
        WrkRelFunctions.wrkAudit("fixprocessid", "0", "Step4", "", Date.Now)

        'step 5
        CheckDeposits()
        WrkRelFunctions.wrkAudit("CheckDeposits", "0", "Step5", "", Date.Now)

        'step 6
        CleanCkDepositWF2()
        WrkRelFunctions.wrkAudit("CleanCkDepositWF2", "0", "Step6", "", Date.Now)

        Dim LstNbr As String = JNTS.QuerySelectValue("select MAX(ProcessID) + 1 as lstProcessID from wrk_Process_Schedule", "db.dsn")
        JNTS.QueryExec("update sp_xlat set Value_Integer = " & LstNbr & "  where TranslateName = 'SysDefaults' and Description = 'LastProcessID'", "db.dsn")

        Dim LstNbr2 As String = JNTS.QuerySelectValue("select MAX(processid) + 1 as lstProcessID from wrk_CkProcess_Checks_Hdr", "db.dsn")
        JNTS.QueryExec("update sp_xlat set Value_Integer = " & LstNbr2 & "  where TranslateName = 'SysDefaults' and Description = 'CheckProcessID'", "db.dsn")

        Dim LstNbr3 As String = JNTS.QuerySelectValue("select MAX(InmateReceiptID) + 1 as lstProcessID from wrk_Receipts", "db.dsn")
        JNTS.QueryExec("update sp_xlat set Value_Integer = " & LstNbr3 & "  where TranslateName = 'SysDefaults' and Description = 'LastReceiptNbr'", "db.dsn")


        PopRB() 'Add room and board based on Transactions in database
        WrkRelFunctions.wrkAudit("PopRB", "0", "Step7", "", Date.Now)

        PopHD() 'Home Detention Daily Charge
        WrkRelFunctions.wrkAudit("PopHD", "0", "Step8", "", Date.Now)

        PopRP()
        WrkRelFunctions.wrkAudit("PopRP", "0", "Step9", "", Date.Now)

        PopSD() 'Security Deposit
        WrkRelFunctions.wrkAudit("PopSD", "0", "Step10", "", Date.Now)

        PopSK1() 'Start up Kit
        WrkRelFunctions.wrkAudit("PopSK1", "0", "Step11", "", Date.Now)

        PopSK2() 'Start up Kit
        WrkRelFunctions.wrkAudit("PopSK2", "0", "Step12", "", Date.Now)

        ' Memos() 'all Memos for inmates
        WrkRelFunctions.wrkAudit("Memos", "0", "Step13", "Not imported", Date.Now)


        cleanaccounts()
        WrkRelFunctions.wrkAudit("cleanaccounts", "0", "Step14", "Not imported", Date.Now)

        PayschedulePopulate() 'Create schedule for inmates with no schedule.
        WrkRelFunctions.wrkAudit("PayschedulePopulate", "0", "Step15", "PayschedulePopulate", Date.Now)

        ' DeleteAccounts() 'Run this only with the real conversion
        WrkRelFunctions.wrkAudit("DeleteAccounts", "0", "Step16", "Run only conversion", Date.Now)



    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ImportArrearage() 'This gets all the raw data for arrear.  Does not post to accounts.
        DeleteCurrentData() 'Clean all the data tables.

        'Step 1
        LoadTransactionArrearge() 'Load the transactions

    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Step 2
        updateAcctID()
        WrkRelFunctions.wrkAudit("updateAcctID", "0", "Step2", "", Date.Now)

        'step 3
        CheckHdr()
        WrkRelFunctions.wrkAudit("CheckHdr", "0", "Step3", "", Date.Now)

        'step 4
        fixprocessid()
        WrkRelFunctions.wrkAudit("fixprocessid", "0", "Step4", "", Date.Now)

        'step 5
        CheckDeposits()
        WrkRelFunctions.wrkAudit("CheckDeposits", "0", "Step5", "", Date.Now)

        'step 6
        CleanCkDepositWF2()
        WrkRelFunctions.wrkAudit("CleanCkDepositWF2", "0", "Step6", "", Date.Now)

        Dim LstNbr As String = JNTS.QuerySelectValue("select MAX(ProcessID) + 1 as lstProcessID from wrk_Process_Schedule", "db.dsn")
        JNTS.QueryExec("update sp_xlat set Value_Integer = " & LstNbr & "  where TranslateName = 'SysDefaults' and Description = 'LastProcessID'", "db.dsn")
    End Sub

    Sub cleanaccounts()
        'THis cleans up the clearing accounts.
        Dim sql As String
        sql = " update WRK_INMATE_PAYSCHED set acctid = (select acctdbid from wrk_Account where Acct_ID like 'COUNTY') where acctid in (select acctdbid from wrk_Account where acctname like '%treas%')"
        JNTS.QueryExec(sql, "db.dsn")
        sql = " Update wrk_CkProcess_Checks_Trans set Acct_ID = (select acctdbid from wrk_Account where Acct_ID like 'COUNTY') where acct_id in (select acctdbid from wrk_Account where acctname like '%treas%')"
        JNTS.QueryExec(sql, "db.dsn")
        sql = " update WRK_INMATE_PAYSCHED set acctid = (select acctdbid from wrk_Account where acct_id like '%Clearing%') where acctid in (select acctdbid from wrk_Account where AcctName like '%Clear%')"
        JNTS.QueryExec(sql, "db.dsn")
        sql = " Update wrk_CkProcess_Checks_Trans set Acct_ID = (select acctdbid from wrk_Account where acct_id like '%Clearing%') where acct_id in (select acctdbid from wrk_Account where AcctName like '%Clear%')"
        JNTS.QueryExec(sql, "db.dsn")
        sql = " update WRK_INMATE_PAYSCHED set acctid = (select acctdbid from wrk_Account where acct_id like 'Canteen') where acctid in (select acctdbid from wrk_Account where AcctName like '%Canteen%')"
        JNTS.QueryExec(sql, "db.dsn")
        sql = " Update wrk_CkProcess_Checks_Trans set Acct_ID = (select acctdbid from wrk_Account where acct_id like 'Canteen') where acct_id in (select acctdbid from wrk_Account where AcctName like '%Canteen%')"
        JNTS.QueryExec(sql, "db.dsn")
        sql = "update wrk_CkProcess_Checks_Trans set Acct_ID = (select acctdbid from wrk_Account where Acct_ID = 'Clearing')  where Trans_Code = 'SD'"
        JNTS.QueryExec(sql, "db.dsn")
        sql = "update WRK_INMATE_PAYSCHED set acctid = (select acctdbid from wrk_Account where Acct_ID like 'Clearing') where TransCode = 'SD'"
        JNTS.QueryExec(sql, "db.dsn")

        sql = "update wrk_Inmate_PaySched set acctid = (select AcctdbID from wrk_account where Acct_ID='County') where TransCode = 'sk'"
        JNTS.QueryExec(sql, "db.dsn")

        sql = "update wrk_Inmate_WR set wr_end = wr_began where WR_End < WR_Began"
        JNTS.QueryExec(sql, "db.dsn")



    End Sub

    Sub DeleteAccounts()
        Dim sql As String
        Sql = " Delete from wrk_Account where acctname like '%treas%' and Acct_ID <> 'County'"
        JNTS.QueryExec(Sql, "db.dsn")
        Sql = " Delete from wrk_Account where acctname like '%Cleari%' and Acct_ID <> 'CLEARING'"
        JNTS.QueryExec(Sql, "db.dsn")
        Sql = " Delete from wrk_Account where acctname like '%Canteen%' and Acct_ID <> 'Canteen'"
        JNTS.QueryExec(Sql, "db.dsn")
    End Sub

    Sub DeleteCurrentData()
        JNTS.QueryExec("Delete from wrk_ckprocess_checks_trans", "db.dsn")
        JNTS.QueryExec("delete from wrk_CkProcess_Checks_Ln", "db.dsn")
        JNTS.QueryExec("Delete from wrk_CkProcess_Checks_Hdr", "db.dsn")
        JNTS.QueryExec("Delete from wrk_CKProcess_Temp1", "db.dsn")
        JNTS.QueryExec("Delete from wrk_Receipts", "db.dsn")
        JNTS.QueryExec("Delete from wrk_Receipt_wf", "db.dsn")
        JNTS.QueryExec("Delete from WRK_PROCESS_SCHEDULE", "db.dsn")
        JNTS.QueryExec("Delete from ProcessingWF_Ln", "db.dsn")
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "DeleteTrans", "", "")

        Dim sql As String = "update wrk_paycalendar set status = 'C' where ProcessDate < getdate()"
        JNTS.QueryExec(sql, "db.dsn") 'Clean up the processing calendar

    End Sub

    Sub LoadTransactionArrearge()
        Dim Sql As String = "select * from wrk_inmate"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn")

        Dim bookno As String = ""
        Dim Inmateid As String = ""

        For Each x As DataRow In dt.Rows
            bookno = x("book_no")
            Inmateid = x("Inmateid")
            Transactions(bookno, "0", Inmateid)
            InmateArrearage(bookno, "0", Inmateid)
        Next

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "PostTrans", "", dt.Rows.Count)

    End Sub

    Sub ImportArrearage()
        JNTS.QueryExec("delete from xxLegacyArrearage", "db.dsn")

        Dim sql As String = "SELECT     ISNULL(P.TOTAL_DUE, 0) - ISNULL(P.TOTAL_PAID, 0) AS Arrearage, P.BOOK_NO, ISNULL(P.TOTAL_DUE, 0) as TOTAL_DUE, ISNULL(P.TOTAL_PAID, 0) as TOTAL_PAID, P.PAID_TO, P.CASE_NO,P.Trans_Code,  "
        sql += "                      isnull(dbo.tblInmate.FULL_NAME,'NA') as FULL_NAME, isnull(T.TRANS_DESC,'NA') as TRANS_DESC, isnull(dbo.tblAccount.ACCT_DESC,'NA') as ACCT_DESC,isnull(dbo.tblAccount.acct_id,'NA') as acct_id"
        sql += " FROM         dbo.tblPayTo P INNER JOIN"
        sql += "                       dbo.tblTransCode T ON P.TRANS_CODE = T.TRANS_CODE LEFT OUTER JOIN"
        sql += "                       dbo.tblAccount ON P.ACCT_ID = dbo.tblAccount.ACCT_ID LEFT OUTER JOIN"
        sql += "                       dbo.tblInmate ON P.BOOK_NO = dbo.tblInmate.BOOK_NO"
        sql += " WHERE     (T.ARREAR_FLAG = 'Y') AND (P.PAY_STATUS = 'A') and P.PAID_To <= '2016-12-25'"
        'sql += " --and P.BOOK_NO = '038650'"
        sql += " and P.TOTAL_DUE <> 0"
        sql += " order by P.BOOK_NO, P.PAID_TO, T.TRANS_CODE"

        Dim Problems As String = ""
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")

        For Each x As DataRow In dt.Rows
            Dim con As New tbl_xxLegacyArrearage
            con.Acct_ID = x("acct_id")
            con.Arrearage = x("Arrearage")
            con.Book_no = x("BOOK_NO")
            con.EffDate = Date.Now

            If IsDBNull(x("PAID_TO")) Then
                con.Paid_ToDate = Date.Now
            Else
                con.Paid_ToDate = x("PAID_TO")
            End If

            If IsDBNull(x("TOTAL_DUE")) Then
                con.Total_Due = "0"
            Else
                con.Total_Due = x("TOTAL_DUE")
            End If

            If IsDBNull(x("TOTAL_PAID")) Then
                con.Total_Paid = "0"
            Else
                con.Total_Paid = x("TOTAL_PAID")
            End If

            If IsDBNull(x("Trans_Code")) Then
                con.TransCode = ""
            Else
                con.TransCode = x("Trans_Code")
            End If



            Try
                con.SaveChangesInsert()
            Catch ex As Exception
                Problems += x("acct_id") & " " & x("BOOK_NO") & "" & x("Trans_Code")
            End Try

            '@Book_no,@Paid_ToDate,@Arrearage,@Total_Due,@Total_Paid,@Acct_ID,@TransCode,@EffDate

        Next


        ' Label1.Text = Problems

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

    Sub InmateArrearage(ByVal Book_No As String, ByVal chkhdrid As Integer, ByVal InmateID As Integer)
        'Add this field for conversion then delete after scrubing data,  alter table wrk_ckprocess_checks_trans add cknbr varchar(20),Acct_ID_Temp varchar(10)

        'use this posting to create values for wrk_ckprocess_checks_ln

        Dim nvc As New NameValueCollection
        nvc.Add("@Book_No", Book_No)

        Dim sql As String = ""
        sql += " select A.Paid_ToDate,A.Arrearage,A.Total_Due,A.Total_Paid,A.TransCode,B.InmateID,B.FirstName,B.LastName,A.Acct_ID"
        sql += " from xxLegacyArrearage A, wrk_Inmate B"
        sql += "  where A.Book_no = B.Book_No"
        sql += " and A.Book_no = @Book_No"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows
            nvc.Clear()

            nvc.Add("@InmateID", x("InmateID"))
            nvc.Add("@chkhdrid", chkhdrid)

            If x("TransCode") = "CL" Then
                nvc.Add("@Acct_id", "8825") 'Put in the clearing account.
            ElseIf x("TransCode") = "CANTEEN" Then
                nvc.Add("@Acct_id", "7179") 'Put in the clearing account.
            Else
                nvc.Add("@Acct_id", "7182") 'Put in the clearing account.
            End If

            nvc.Add("@Acct_id2", x("acct_ID"))

            nvc.Add("@Bank_ref_no", "")
            nvc.Add("@startcheckno", "0")

            nvc.Add("@Trans_code", x("TransCode"))
            nvc.Add("@Trans_code2", x("TransCode") & "C")
            nvc.Add("@Trans_Date", x("Paid_ToDate"))
            nvc.Add("@TRANS_AMT", x("Arrearage"))
            nvc.Add("@trans_note", "Converted Expense Arrearage for period ending " & JNTS.FormatDate(x("Paid_ToDate"), "mm/dd/yyyy"))

            sql = "insert into wrk_ckprocess_checks_trans(ckprocdbid,processid,inmateid,Trans_Code,acct_id,payamt,trans_note,processorid,processdt,cknbr,Acct_ID_Temp,ckref)"
            sql += " values(0,1,@InmateID,@Trans_code,@Acct_id,@TRANS_AMT,@trans_note,'Convert',@Trans_Date,@startcheckno,@Acct_id2,@Bank_ref_no)"
            JNTS.QueryExec(sql, "db.dsn", nvc)


            sql = "insert into wrk_ckprocess_checks_trans(ckprocdbid,processid,inmateid,Trans_Code,acct_id,payamt,trans_note,processorid,processdt,cknbr,Acct_ID_Temp,ckref)"
            sql += " values(0,1,@InmateID,@Trans_code2,@Acct_id,@TRANS_AMT,@trans_note,'Convert',@Trans_Date,@startcheckno,@Acct_id2,@Bank_ref_no)"
            JNTS.QueryExec(sql, "db.dsn", nvc)
        Next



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
        '      update wrk_ckprocess_checks_trans
        '      set wrk_ckprocess_checks_trans.Acct_ID = wrk_Account.AcctDBID
        '      from wrk_ckprocess_checks_trans
        '      join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID
        '      where wrk_ckprocess_checks_trans.Acct_ID = 0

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

    Sub Account()
        'JNTS.QueryExec("delete from xxLegacyAcctNo", "db.dsn")

        'Dim dt22 As DataTable = JNTS.QueryDataTable("select ACCT_ID from tblAccount", "convert.dsn")
        Dim nvc As New NameValueCollection
        'For Each w As DataRow In dt22.Rows
        '    nvc.Clear()
        '    nvc.Add("@Acct_Id", w("ACCT_ID"))

        '    Dim sql2 As String = "insert into xxLegacyAcctNo(Acct_id) values(@Acct_Id)"
        '    JNTS.QueryExec(sql2, "db.dsn")
        'Next



        Dim dt2 As DataTable = JNTS.QueryDataTable("select * from xxLegacyAcctNo where Acct_Id not in (select Acct_Id from wrk_account)", "db.dsn")


        For Each x As DataRow In dt2.Rows
            nvc.Clear()
            nvc.Add("@Acct_Id", x("Acct_Id"))
            Dim sql As String = "select * from tblAccount where Acct_Id = @Acct_Id"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn", nvc)

            For Each y As DataRow In dt.Rows



                nvc.Add("@Acct_Addr1", JNTS.TitleCase(y("Acct_Addr1")))
                nvc.Add("@Acct_Addr2", JNTS.TitleCase(y("Acct_Addr2")))
                nvc.Add("@Acct_Name", JNTS.TitleCase(y("Acct_Name")))
                nvc.Add("@Zip", y("Zip"))
                If y("UniversalAcct") = "Y" Then
                    nvc.Add("@UniveralAcct", "Y")
                Else
                    nvc.Add("@UniveralAcct", "N")
                End If


                sql = "insert into wrk_Account(Acct_ID,AcctName,Address1,Address2,Zip,UniversalAcct,EffDt,PrintCk)"
                sql += " values(@Acct_Id,@Acct_Name,@Acct_Addr1,@Acct_Addr2,@Zip,@UniveralAcct,Getdate(),'Y')"
                JNTS.QueryExec(sql, "db.dsn", nvc)


            Next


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
                sql += "values(@Mindate,@Maxdate,'C',@ProcessID,@ckdate,'Converted',getdate(),'1','1','1')"
                JNTS.QueryExec(sql, "DB.DSN", nvc)

                JNTS.QueryExec("update wrk_CkProcess_Checks_Ln set Processid = @ProcessID where CKDate = @ckdate", "db.dsn", nvc)
            Next

        Next

        ProcessID = ProcessID + 1
        nvc.Clear()
        nvc.Add("@ProcessID", ProcessID)
        'select * from sp_xlat where TranslateName = 'SysDefaults' and CheckProcessID = '5010'
        JNTS.QueryExec("update sp_xlat set Value_Integer = @ProcessID where TranslateName = 'SysDefaults' and Description = 'CheckProcessID'", "db.dsn", nvc)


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

    Sub CheckDeposits()
        Dim sql As String = "select * from wrk_CkProcess_Checks_trans where Trans_Code = 'C'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim rowid As Integer = 0
        Dim Inmateid As String = ""
        Dim ProcessDt As String = ""
        Dim PayAmt As String = ""
        For Each x As DataRow In dt.Rows
            rowid = rowid + 1
            Inmateid = x("InmateID")
            ProcessDt = JNTS.FormatDate(x("ProcessDt"), "yyyy-mm-dd")
            PayAmt = x("PayAmt")

            sql = "insert into wrk_Receipts(InmateID,InmateReceiptID,CheckDate,CkAmt,CkVendor,CkNbr,Notes,ReferenceInfo,ProcessStatus)"
            sql += " values('" & Inmateid & "','" & rowid & "','" & ProcessDt & "'," & PayAmt & ",'Convert','','','C','')"
            JNTS.QueryExec(sql, "db.dsn")
        Next

        rowid = rowid + 1

        sql = "update sp_Xlat set Value_Integer = '" & rowid & "' where TRANSLATENAME = 'SYSDEFAULTS' AND DESCRIPTION = 'LASTRECEIPTNBR'"
        JNTS.QueryExec(sql, "db.dsn")


        'Put the checks into the workflow table.
        sql += "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select Inmateid,recptid,'R' as ProcessStatus,'0' as ProcessID,checkdate as Effdate,'1'"
        sql += " from wrk_Receipts where RecptID not in (Select distinct RecptID from wrk_Receipt_wf)"
        JNTS.QueryExec(sql, "db.dsn")


        sql = "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select InmateID,RecptID,'D' as ProcessStatus,ProcessID,EffDate,UpdtBy"
        sql += " from wrk_Receipt_wf where ProcessID = '0' and RecptID not in (Select Distinct RecptID from wrk_Receipt_wf where ProcessStatus = 'D')"
        JNTS.QueryExec(sql, "db.dsn")


        ''add a batch Id
        'CleanCkDepositWF()


        'sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        'sql += " select 'SD' as Transcode,'2' as sequence,A.Acct_id,0,B.WRID,'0' as calendarid,sum(A.payamt) as prdamount,sum(A.payamt) as totalamount,'Convert' as updtby,getdate() as effdate,A.InmateID,B.Wr_Began as prdend,'' as comments,B.Wr_Began as prdstart"
        'sql += " from wrk_CkProcess_Checks_Trans A,wrk_Inmate_wr B "
        'sql += " where A.Trans_Code = 'sd'"
        'sql += " and A.InmateID = B.InmateId"
        'sql += " group by B.WRID,B.Wr_Began,A.Acct_id,A.InmateID"
        'sql += " having sum(A.payamt) > 0"
        'JNTS.QueryExec(sql, "db.dsn")


    End Sub

    Sub PayschedulePopulate()

        Dim sql As String = "SELECT * FROM WRK_INMATE where InmateID not in ("
        sql += " select distinct inmateid from wrk_Inmate_WR)"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim inmateid As String = ""
        Dim minDate As String = ""
        Dim MaxDate As String = ""

        For Each x As DataRow In dt.Rows
            inmateid = x("inmateid")

            sql = "select min(ProcessDt) as minDate,max(ProcessDt) as MaxDate from [wrk_CkProcess_Checks_Trans] where inmateid = " & inmateid
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

            For Each y As DataRow In dt2.Rows
                MaxDate = y("MaxDate")
                minDate = y("minDate")
            Next

            Sql = "insert into wrk_Inmate_wr(inmateid,wr_began,wr_end,payfreq,ckrunfirst,ckrunlast,updtby,effdate,ckrundt,hrlyrate,stdhrs)"
            Sql += " values('" & inmateid & "','" & minDate & "','" & MaxDate & "','115','" & minDate & "','" & MaxDate & "','convert2',getdate(),'1','0','0')"
            Dim wrid As String = JNTS.QueryInsertAuto(Sql, "db.dsn")


            'Schedule the transactions
            sql = "insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
            sql += " select trans_code,'0',Acct_ID,'0'," & wrid & " as wrid,'0',sum(PayAmt),sum(PayAmt),1,getdate()," & inmateid & " as inmateid," & MaxDate & " as prdend,''," & minDate & " as prdstart"
            Sql += " from wrk_CkProcess_Checks_Trans where inmateid = '" & inmateid & "' and Trans_Code not in ('C')"
            sql += " group by Trans_Code,Acct_ID"
            Try
                JNTS.QueryExec(sql, "db.dsn")
            Catch ex As Exception
                Label1.Text += sql & "<br><br>"
            End Try




        Next






    End Sub


    Sub CleanCkDepositWF2()
        Dim sql As String = "select Distinct EffDate from wrk_Receipt_wf where ProcessID = '0' and ProcessStatus = 'D' "
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim BatchID As Integer = "0"
        Dim BatchDt As String = ""
        For Each x As DataRow In dt.Rows
            BatchID = BatchID + 1
            BatchDt = JNTS.FormatDate(x("EffDate"), "yyyy-mm-dd")

            sql = "update wrk_Receipt_wf set ProcessID = '" & BatchID & "' where ProcessID = '0' and ProcessStatus = 'D' and Effdate = '" & BatchDt & "'"
            JNTS.QueryExec(sql, "db.dsn")

        Next

        BatchID = BatchID + 1

        sql = "update sp_Xlat set Value_Integer = '" & BatchID & "' where TRANSLATENAME = 'SYSDEFAULTS' AND DESCRIPTION = 'CheckProcessID'"
        JNTS.QueryExec(sql, "db.dsn")


        sql += " insert into WRK_PROCESS_SCHEDULE(ProcessID,ProcessName,ProcessDate,AccrueThruDT,EffDt,UpDtBy,Batchtotal)"
        sql += "  select B.ProcessID,'Deposit' as ProcessName,A.CheckDate,A.CheckDate,A.CheckDate,'Convert' as sUser,Sum(A.CkAMt) as CkTotal"
        sql += " from wrk_receipts A,wrk_receipt_wf B"
        sql += " where a.recptid = b.recptid"
        sql += " and B.ProcessStatus = 'D'"
        sql += " group by A.CheckDate,B.ProcessID"
        JNTS.QueryExec(sql, "db.dsn")


        sql = "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
        sql += " select InmateID,RecptID,'P' as ProcessStatus,ProcessID,EffDate,UpdtBy"
        sql += " from wrk_Receipt_wf where ProcessID <> '0' and ProcessStatus = 'D'"
        'sql += " and RecptID in (Select Distinct RecptID from wrk_Receipts where CkVendor= 'Convert')"
        JNTS.QueryExec(sql, "db.dsn")


    End Sub




    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    '/////////This schedules the transactions that are in the database.




    Sub PopRB()
        Dim sql As String = ""
        sql += " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode, '1','7182' as AcctID,'0',WRID,'0','14' as PrdAmount,'99999' as totalAmt,'Convert',GETDATE() as effdate,InmateId,WR_End,'',wr_began"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select Distinct InmateID "
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('RB') and wrtype = 'W' and InmateID not in ("
        sql += " select distinct InmateID from wrk_Inmate_PaySched where TransCode = 'RB')"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopSD()
        Dim sql As String = ""
        sql += " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'SD' as Transcode, '2','8556' as AcctID,'0',WRID,'0','100' as PrdAmount,'100' as totalAmt,'Convert',GETDATE() as effdate,InmateId,WR_End,'',wr_began"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select Distinct InmateID "
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('SD') and InmateID not in ("
        sql += " select distinct InmateID from wrk_Inmate_PaySched where TransCode = 'SD')"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopHD()
        Dim sql As String = ""
        sql += " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode, '1','7182' as AcctID,'0',WRID,'0','16' as PrdAmount,'99999' as totalAmt,'Convert',GETDATE() as effdate,InmateId,WR_End,'',wr_began"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select Distinct InmateID "
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('RB') and wrtype = 'H' and InmateID not in ("
        sql += " select distinct InmateID from wrk_Inmate_PaySched where TransCode = 'RB')"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopSK1()
        Dim sql As String = ""
        sql += " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'SK' as Transcode, '3','8182' as AcctID,'0',WRID,'0','9.75' as PrdAmount,'9.75' as totalAmt,'Convert',GETDATE() as effdate,InmateId,WR_End,'',wr_began"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select Distinct InmateID "
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('SK') and PayAmt = '9.75' and InmateID not in ("
        sql += " select distinct InmateID from wrk_Inmate_PaySched where TransCode = 'SK')"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopSK2()
        Dim sql As String = ""
        sql += " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'SK' as Transcode, '3','8182' as AcctID,'0',WRID,'0','11.95' as PrdAmount,'11.95' as totalAmt,'Convert',GETDATE() as effdate,InmateId,WR_End,'',wr_began"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select Distinct InmateID "
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('SK') and PayAmt = '11.95' and InmateID not in ("
        sql += " select distinct InmateID from wrk_Inmate_PaySched where TransCode = 'SK')"
        sql += " )"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopRP()
        Dim sql As String = ""
        'sql += "select Book_no from wrk_inmate"
        'sql += " where EffDate > '" & JNTS.FormatDate(Date.Now, "yyyy-mm-dd") & "' and InmateId not in (select inmateid from wrk_inmate_paysched where TransCode in ('RP'))" 'This should eliminate the duplication of scheduled charge.


        sql += "select book_no"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select distinct InmateId"
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('RP') and InmateID not in ("
        sql += " select distinct InmateID from wrk_Inmate_PaySched where TransCode = 'RP')"
        sql += " )"

        Dim dtlist As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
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

        ' Label1.Text = ""

        sql = "select Trans_code,'25' as Sequence,Acct_id,'0' as Courtid,'0' as calendarid,pay_amount as prdamount,total_due as totalamount,getdate() as effdate,Book_no as Book_no"
        sql += " from tblPayTo"
        sql += " where trans_code = 'RP' and total_due <> total_paid and Pay_status = 'A'"
        sql += " and book_no in (" & BookList & ")"
        '   Label1.Text += sql & "<br>"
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



    Sub Memos()
        JNTS.QueryExec("delete from wrk_Inmate_memo", "db.dsn")

        Dim sql As String = "select book_no,note_update,notes "
        sql += " from tblinmate where date_wr_began is not null"
        sql += " and last_pay <> '1900-01-01 00:00:00.000'"
        sql += " and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
        sql += " and pay_frequency in (1,2)"
        sql += " and Notes <> ''"
        sql += " and date_wr_began > '2010-01-01'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn")

        sql = "select InmateID,Book_No from wrk_Inmate"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Dim nvc As New NameValueCollection
        Dim bookno As String = ""

        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@book_no", x("book_no"))
            If IsDBNull(x("note_update")) = True Then
                nvc.Add("@note_update", Date.Now)
            Else
                nvc.Add("@note_update", x("note_update"))
            End If

            nvc.Add("@notes", x("notes"))
            bookno = x("book_no")


            For Each y As DataRow In dt2.Rows
                If Trim(bookno) = Trim(y("Book_No")) Then
                    nvc.Add("@Inmateid", y("InmateID"))
                    sql = "insert into wrk_inmate_memo(inmateid,memodate,MemoAuthor,MemoTxt,MemoExpireDT)"
                    sql += " values(@InmateID,@note_update,'Convert',@NOTES,@note_update)"
                    JNTS.QueryExec(sql, "db.dsn", nvc)

                End If
            Next

        Next


    End Sub


    Sub saveReceipts()
        Dim sql As String = ""

        sql = "Delete from wrk_Receipts_Temp"
        JNTS.QueryExec(sql, "db.dsn")

        sql = "	insert into wrk_Receipts_Temp ([InmateID]"
        sql += "	      ,[InmateReceiptID]"
        sql += "	      ,[CheckDate]"
        sql += "	      ,[CkAmt]"
        sql += "	      ,[CkVendor]"
        sql += "	      ,[CkNbr]"
        sql += "	      ,[Notes]"
        sql += "	      ,[ReferenceInfo]"
        sql += "	      ,[ProcessStatus])"
        sql += "	  Select [InmateID]"
        sql += "	      ,[InmateReceiptID]"
        sql += "	      ,[CheckDate]"
        sql += "	      ,[CkAmt]"
        sql += "	      ,[CkVendor]"
        sql += "	      ,[CkNbr]"
        sql += "	      ,[Notes]"
        sql += "	      ,[ReferenceInfo]"
        sql += "	      ,[ProcessStatus]"
        sql += "		  from  [vwReceipts_WF]"
        sql += "		  where Processstatus in ('C','D')"
        JNTS.QueryExec(sql, "db.dsn")

        sql = "delete from wrk_Receipt_WF_temp"
        JNTS.QueryExec(sql, "db.dsn")



        sql = "		  insert into wrk_Receipt_WF_temp( [InmateID]"
        sql += "	      ,[RecptID]"
        sql += "	      ,[ProcessStatus]"
        sql += "	      ,[ProcessID]"
        sql += "	      ,[EffDate]"
        sql += "	      ,[UpdtBy])"
        sql += "	  select  [InmateID]"
        sql += "	      ,[InmateReceiptID]"
        sql += "	      ,[ProcessStatus]"
        sql += "	      ,[ProcessID]"
        sql += "	      ,[EffDate]"
        sql += "	      ,'5653'"
        sql += "	  FROM vwReceipts_WF where Processstatus in ('C','D')"
        JNTS.QueryExec(sql, "db.dsn")


    End Sub

End Class
