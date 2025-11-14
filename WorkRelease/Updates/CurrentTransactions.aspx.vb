
Partial Class Updates_CurrentTransactions
    Inherits System.Web.UI.Page

    Dim newaccts As String = ""
    Dim auditdt As String = "2014-10-01"

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        updateChecks_Ln() 'clean check line

        'Label1.Text = ""
        addaccounts()

        'Label1.Text += "Accounts have been added<br>"

        Dim sql As String = "Select inmateid,book_no from wrk_inmate"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        For Each x As DataRow In dt.Rows
            ' update existing inmate transaction informatino.

            UpdateTransactions(x("Book_No"), 13, x("inmateid"))

            updateAcctID_Balance(x("inmateid"))
        Next

        'This does not look like it is needed.
        updateAcctID()
        'Label1.Text += "Transactions have been added for new accounts<br>"


        PopRB() 'This is an everyone and should be run at completion.


        fixprocessid()
        'Label1.Text += "Set the processid in the transaction table..<br>"

        CheckDeposits()
        'Label1.Text += "Check Deposits added."

        '////////////////////////////////////////////////////////////////////////////////////////////
        '////////////////////////////////////////////////////////////////////////////////////////////
        





        'audit all things.
        CheckHdr() 'This resets all the counts.

        PopRP_All()


    End Sub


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

        'modify this query to pull all information by date.  Set transdate to be a little more current.
        Dim sql As String = "select * from tblinmate WHERE BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
        sql += " and book_no in (select Distinct Book_no from tbltrans where trans_date > '2013-01-01')"
        sql += " and PAY_FREQUENCY in (1,2)"
        'If dtlist.Rows.Count > 0 Then
        '    sql += " and book_no not in (" & BookList & ")"
        'End If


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
            Dim mycount As Integer = 0

            If InmateID > "0" Then
                Label1.Text += InmateID & "<br>"
                If mycount = "0" Then
                    newaccts += "'" & InmateID & "'"
                Else
                    mycount = 1
                    newaccts += ",'" & InmateID & "'"
                End If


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




        'SetHomeDet() 'create the flag for the home detention people

        'PopRB() 'Popluate the room and board transaction row. Do after HomeDet file


        'PopRP() 'Populate restitution payment schedule.

        'fixprocessid()
        ' Label1.Text = "ProcessID complete."


        endjob = Date.Now

        WrkRelFunctions.wrkAudit("Conversion", "0", startjob, endjob, timediff)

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



    Sub CheckHdr() 'This resets all the counts.
        Dim sql As String = "select distinct ckdate from wrk_CkProcess_Checks_Ln"
        JNTS.QueryExec("delete from wrk_CkProcess_Checks_hdr", "db.dsn") 'Clear table so process can reset with new information.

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
        sql += " from vwInmate_WR_Current where wrtype = 'W' and InmateId not in (select inmateid from wrk_inmate_paysched where TransCode = 'RB')"
        JNTS.QueryExec(sql, "db.dsn")

        sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode,'1' as sequence,'7182' as accid,0,wrid,'0' as calendarid,'16' as prdamount,'99999' as totalamount,'Convert' as updtby,getdate() as effdate,inmateid,wr_end as prdend,'' as comments,wr_began as prdstart"
        sql += " from vwInmate_WR_Current where wrtype = 'H' and InmateId not in (select inmateid from wrk_inmate_paysched where TransCode = 'RB')"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub PopRP_All()
        Dim dtlist As DataTable = JNTS.QueryDataTable("select book_no from wrk_inmate", "db.dsn")
        Dim BookList As String = ""
        Dim counter As Integer = "0"
        For Each r As DataRow In dtlist.Rows
            counter = counter + 1

            If counter = 1 Then
                BookList += "'" & Trim(r("book_no")) & "'"
            Else
                BookList += ",'" & Trim(r("book_no")) & "'"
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

            Dim var1 As String = ""
            Dim var2 As Decimal = x("prdamount")
            Dim var3 As Decimal = x("totalamount")
            Dim var4 As String = ""

            sql = "select * from vwInmate_WR_Current where book_no = @Book_no"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            For Each r As DataRow In dt2.Rows
                nvc.Add("@inmateid", r("inmateid"))
                var1 = r("inmateid")
                nvc.Add("@prdend", r("wr_end"))
                nvc.Add("@prdstart", r("wr_began"))
                nvc.Add("@wrid", r("wrid"))
            Next



            'get the local account number.
            sql = "select acctdbid from wrk_account where acct_id = @Acct_id"
            Dim acctid As Integer = JNTS.QuerySelectValue(sql, "db.dsn", nvc)
            nvc.Add("@acctid", acctid)
            var4 = acctid

            Dim sql33 As String = "select * from wrk_inmate_paysched where transcode = 'RP' and acctid = '" & var4 & "' and prdamount = '" & var2 & "' and totalamount = '" & var3 & "' and inmateid = '" & var1 & "'"
            Dim dt34 As DataTable = JNTS.QueryDataTable(sql33, "db.dsn")



            If dt34.Rows.Count = 0 Then
                Label1.Text += sql33 & "<br>"
                sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
                sql += " values(@Trans_code,'999',@acctid,'0',@wrid,'0',@prdamount,@totalamount,'Convert',@effdate,@inmateid,@prdend,@Acct_id,@prdstart)"
                JNTS.QueryExec(sql, "db.dsn", nvc)
            End If
           


        Next


        'set the account numbers based on putting the actual account in the comments field.
        'sql = "update wrk_inmate_paysched"
        'sql += " set wrk_Inmate_PaySched.AcctID = wrk_Account.AcctDBID"
        'sql += " from wrk_Inmate_PaySched"
        'sql += " join wrk_Account on wrk_inmate_paysched.comments = wrk_Account.Acct_ID"
        'sql += " where wrk_Inmate_PaySched.AcctID = 0"
        'JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update wrk_inmate_paysched set comments = '' where comments <> ''"
        JNTS.QueryExec(sql, "db.dsn", nvc)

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



            sql = "update wrk_CkProcess_Checks_Trans set processid = @processid where processdt between @processstart and @processend" ' and ProcessID = 2
            JNTS.QueryExec(sql, "db.dsn", nvc)

        Next

    End Sub

    Sub updateChecks_Ln()
        Dim sql As String = ""
        sql += " update wrk_CkProcess_Checks_Ln"
        sql += " set wrk_CkProcess_Checks_Ln.CkHdrDBID = wrk_CkProcess_Checks_hdr.CkHdrDBID"
        sql += " from wrk_CkProcess_Checks_Ln"
        sql += " join wrk_CkProcess_Checks_hdr on wrk_CkProcess_Checks_hdr.Processid = wrk_CkProcess_Checks_Ln.ProcessID"
        sql += " where wrk_CkProcess_Checks_Ln.CkHdrDBID = 13"
        JNTS.QueryExec(sql, "db.dsn")

        JNTS.QueryExec("update wrk_CkProcess_Checks_trans set CkProcDBID = 1 where CkProcDBID = 0", "db.dsn")
        JNTS.QueryExec("update wrk_CkProcess_Checks_trans set CkProcDBID = 2 where Trans_Code = 'C' and CkProcDBID = 1", "db.dsn")
        '


    End Sub

    Sub CheckDeposits()
        Dim sql As String = "select * from wrk_CkProcess_Checks_trans where Trans_Code = 'C'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim rowid As Integer = 0 ' JNTS.QuerySelectValue("select MAX(inmatereceiptid) as lstid from wrk_Receipts", "db.dsn")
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


        'sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        'sql += " select 'SD' as Transcode,'2' as sequence,A.Acct_id,0,B.WRID,'0' as calendarid,sum(A.payamt) as prdamount,sum(A.payamt) as totalamount,'Convert' as updtby,getdate() as effdate,A.InmateID,B.Wr_Began as prdend,'' as comments,B.Wr_Began as prdstart"
        'sql += " from wrk_CkProcess_Checks_Trans A,wrk_Inmate_wr B "
        'sql += " where A.Trans_Code = 'sd'"
        'sql += " and A.InmateID = B.InmateId"
        'sql += " group by B.WRID,B.Wr_Began,A.Acct_id,A.InmateID"
        'sql += " having sum(A.payamt) > 0"
        'JNTS.QueryExec(sql, "db.dsn")


    End Sub

  
    Sub CleanCkDepositWF()
        Dim sql As String = "select Distinct EffDate from wrk_Receipt_wf where ProcessID = '0' and ProcessStatus = 'D' "
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim BatchID As Integer = JNTS.QuerySelectValue("select MAX(Processid) as lstid from wrk_Receipt_wf", "db.dsn") ' "1038"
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





    Sub UpdateTransactions(ByVal Book_No As String, ByVal chkhdrid As Integer, ByVal InmateID As Integer)
        'Add this field for conversion then delete after scrubing data,  alter table wrk_ckprocess_checks_trans add cknbr varchar(20),Acct_ID_Temp varchar(10)

        'use this posting to create values for wrk_ckprocess_checks_ln

        Dim nvc As New NameValueCollection
        nvc.Add("@Book_No", Book_No)
        nvc.Add("@Inmateid", InmateID)

        Dim sql As String = "select Acct_id,Bank_ref_no,Book_No,Trans_code,Trans_Date,Sys_Date,Oper_id,TRANS_AMT,trans_note,Trans_type,startcheckno "
        sql += " from tbltrans where Book_No = @Book_No"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn", nvc)



        sql = "select * from wrk_CkProcess_Checks_Trans where inmateid = @Inmateid"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Dim Transcode As String = ""
        Dim Acct As String = ""
        Dim ProcessDt As String = ""
        Dim PayAmt As Decimal = "0"

        Dim xTranscode As String = ""
        Dim xAcct As String = ""
        Dim xProcessDt As String = ""
        Dim xPayAmt As Decimal = "0"
        Dim myFlag As String = "N"

        For Each x As DataRow In dt.Rows
            xTranscode = x("Trans_code")
            xAcct = x("Acct_id")
            xProcessDt = JNTS.FormatDate(x("Trans_Date"), "yyyy-mm-dd")
            xPayAmt = x("TRANS_AMT")
            myFlag = "N"

            For Each z As DataRow In dt2.Rows
                Transcode = z("Trans_Code")
                Acct = z("Acct_ID_Temp")
                ProcessDt = JNTS.FormatDate(z("ProcessDt"), "yyyy-mm-dd")
                PayAmt = z("PayAmt")


                If Transcode = xTranscode And Acct = xAcct And ProcessDt = xProcessDt And PayAmt = xPayAmt Then
                    myFlag = "Y"
                End If
            Next


            If myFlag = "N" Then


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


            End If


        Next



    End Sub


    Sub updateAcctID_Balance(ByVal InmateID As Integer)
        Dim sql As String = " update wrk_ckprocess_checks_trans"
        sql += " set wrk_CkProcess_Checks_Trans.Acct_ID = wrk_Account.AcctDBID"
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID"
        sql += " where wrk_ckprocess_checks_trans.Acct_ID = 0 and inmateid = " & InmateID
        JNTS.QueryExec(sql, "db.dsn")


        'Use this query to set the account dbid from the account table.
        'update wrk_ckprocess_checks_trans
        'set wrk_ckprocess_checks_trans.Acct_ID = wrk_Account.AcctDBID
        'from wrk_ckprocess_checks_trans 
        'join wrk_Account on wrk_ckprocess_checks_trans.Acct_id_temp = wrk_Account.Acct_ID
        'where wrk_ckprocess_checks_trans.Acct_ID = 0


        sql = "insert into wrk_CkProcess_Checks_Ln (Ckhdrdbid,processid,vendoracctid,checknbr,reference,ckamount,ckamtlong,ckdate,ckmemo,ckstatus,effdate,pospay,posdate)"
        sql += " select '13' as CkHdrDBID,'1' as processid,acct_id,cknbr as checknbr,ckref as reference,payamt,'' as amtlong,CONVERT(VARCHAR(10), processdt, 101) as processdt,trans_note,'B',getdate(),'Y',getdate()"
        sql += " from wrk_ckprocess_checks_trans where processid = 1 and inmateid = " & InmateID
        JNTS.QueryExec(sql, "db.dsn")


        sql = "update wrk_ckprocess_checks_trans set processid = 2 where processid = 1 and inmateid = " & InmateID
        JNTS.QueryExec(sql, "db.dsn")

    End Sub


End Class
