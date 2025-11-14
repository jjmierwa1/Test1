
Partial Class Updates_ConvertInmate
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim dtlist As DataTable = JNTS.QueryDataTable("select * from xxLegacyBookNo where Book_No not in (select Book_No from wrk_inmate)", "db.dsn")
        Dim bookno As String = ""
        For Each x As DataRow In dtlist.Rows
            bookno = x("Book_no")
            InmateInfo(bookno)
        Next
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim dtlist As DataTable = JNTS.QueryDataTable("select * from xxLegacyBookNo where Book_No not in (select Book_No from wrk_inmate)", "db.dsn")
        'Dim bookno As String = ""
        'For Each x As DataRow In dtlist.Rows
        '    bookno = x("Book_no")
        '    InmateInfo(bookno)
        'Next



        '///////////////////////////////////////////////////////////////////////////////////////////////////
        '///////THese have to be run after the transactions are posted.
        ' ---Use this query to figure out posting the sheduling of transactions for balance information
        'select distinct InmateId,Trans_Code
        'from wrk_CkProcess_Checks_Trans 
        'where Trans_Code in (
        'select distinct A.Trans_Code
        'from wrk_CkProcess_Checks_Trans A,vwTransCodes B
        'where A.Trans_Code = B.Trancode
        'and B.Type = 'E' )
        'and Trans_Code not in ('HD','RP','RB','SD','SK')


        'PopRB() 'Add room and board based on Transactions in database

        'PopHD() 'Home Detention Daily Charge

        'PopRP()

        'PopSD() 'Security Deposit

        'PopSK1() 'Start up Kit

        'PopSK2() 'Start up Kit


        'CreateTempTable()

    End Sub

    Sub CreateTempTable()
        Try
            JNTS.QueryExec("Drop table xxInmateID", "Convert.dsn")
        Catch ex As Exception

        End Try

        Try
            JNTS.QueryExec("Create Table xxInmateID (Book_No varchar(20))", "Convert.dsn")
        Catch ex As Exception

        End Try
    End Sub

    Sub InmateInfo(ByVal BookNo As String)
        Dim nvc As New NameValueCollection
        nvc.Clear()
        nvc.Add("@book_no", BookNo)

        Dim sql As String = ""
        sql += "select * from tblinmate where date_wr_began is not null"
        sql += " and last_pay <> '1900-01-01 00:00:00.000'"
        sql += " and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
        sql += " and pay_frequency in (1,2)"
        sql += " and book_no = @book_no"
       

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn", nvc)
        Dim Inmateid As String = "0"


        For Each x As DataRow In dt.Rows
            Dim con As New tbl_wrk_inmate()
            con.Book_No = x("book_no")
            con.CellPh = ""
           con.DOB = "1/1/1900"

            con.FirstName = myFirst(x("Full_Name"))
            con.LastName = myLast(x("Full_Name"))
            con.Middle = ""
            con.Updtby = "convert2"
            con.WorkPh = ""
            con.WrkExt = ""
            con.Gender = "U"
            con.HomePh = ""
            con.EffDate = Date.Now
            con.WRType = "W"

            'Add Address information
            Inmateid = con.SaveChangesInsert()


            addressinfo(x("book_no"), Inmateid)




            Dim con2 As New tbl_wrk_Inmate_WR(0)
            con2.CkRunfirst = JNTS.FormatDate(x("First_Pay_Date"), "mm/dd/yyyy")
            con2.CkRunLast = JNTS.FormatDate(x("Last_Pay"), "mm/dd/yyyy")
            con2.EffDate = Date.Now
            con2.PayFreq = "115"
            con2.WR_Began = JNTS.FormatDate(x("Date_Wr_Began"), "mm/dd/yyyy")
            con2.WR_End = JNTS.FormatDate(x("Last_Pay"), "mm/dd/yyyy")
            con2.Updtby = "Convert"
            con2.InmateId = Inmateid

            con2.CkRunDt = "1"
            con2.HrlyRate = x("Pay_Rate")
            con2.StdHrs = "0"



            Dim PrdNbr As String = "0"
            PrdNbr = con2.SaveChangesInsert()

        Next


    End Sub


    Sub addressinfo(ByVal Book_No As String, ByVal Inmateid As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", Book_No)

        Dim sql As String = "Select top 1 FCARNO,LAST,FIRST,MIDDLE,DOB,rtrim(StreetNbr) + ' ' + Street as Street1"
        sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
        sql += " FROM NMMAIN"
        sql += " where FCARNO = @search"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)

        If dt.Rows.Count = 1 Then
            For Each x As DataRow In dt.Rows

                Dim con As New tbl_wrk_inmate(Inmateid)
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
                con.Updtby = "convert2"
                con.WorkPh = ""
                con.WrkExt = ""
                con.Gender = x("Sex")
                con.HomePh = x("HomePH")
                con.EffDate = Date.Now
                con.WRType = "W"

                'Add Address information
                con.SaveChangesUpdate()


                Dim con2 As New tbl_wrk_Inmate_Address(0)
                con2.AptNbr = x("APT_FLR")
                con2.City = x("CITY")
                con2.EffDate = Date.Now
                con2.InmateID = InmateID
                con2.State = x("STATE")
                con2.Street1 = Trim(x("StreetNbr")) & " " & x("Street")
                con2.Zip = x("ZIP")
                con2.Updtby = "Convert"

                If Trim(x("ZIP")) = "" Then

                Else
                    con2.SaveChangesInsert()
                End If

            Next

        Else

            sql = "select A.*,B.CITY,b.STATE "
            sql += "  from tblAccount a,tblZIP b"
            sql += "  where A.ACCT_ID = @Search"
            sql += "  and A.ZIP = B.ZIP"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "convert.dsn", nvc)

            For Each x As DataRow In dt2.Rows
                Dim con2 As New tbl_wrk_Inmate_Address(0)
                con2.AptNbr = x("Acct_Addr2")
                con2.City = x("CITY")
                con2.EffDate = Date.Now
                con2.InmateID = Inmateid
                con2.State = x("STATE")
                con2.Street1 = x("Acct_Addr1")
                con2.Updtby = "convert2"
                con2.Zip = x("ZIP")

                con2.SaveChangesInsert()
            Next


        End If


    End Sub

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
            ' AddDefaultPaySched(InmateID, PrdNbr, JNTS.FormatDate(Date.Now, "mm/dd/yyyy"), PostRelDate)
        Catch ex As Exception
            'Don't worry if not posted.  The screen has to be reviewed.  This is just a place holder.
        End Try


        Try
            ' AddSDTrans(InmateID, PrdNbr, JNTS.FormatDate(Date.Now, "mm/dd/yyyy"), PostRelDate)
        Catch ex As Exception

        End Try


        Return PrdNbr
    End Function

    Public Shared Function myFirst(ByVal myString As String) As String
        Dim temp1 As Integer = 0
        Dim temp2 As Integer = 0
        Dim temp3 As Integer = 0

        temp1 = JNTS.FindInString(myString, ",")
        temp2 = Len(myString)
        temp3 = temp2 - temp1

        Dim myFirstName As String = Mid(myString, temp1 + 1, temp3)

        Return Trim(myFirstName)
    End Function

    Public Shared Function myLast(ByVal myString As String) As String
        Dim temp1 As Integer = 0
        Dim temp2 As Integer = 0
        Dim temp3 As Integer = 0

        temp1 = JNTS.FindInString(myString, ",")
        temp2 = Len(myString)
        temp3 = temp2 - temp1

        Dim myLastName As String = Mid(myString, 1, temp1 - 1)

        Return Trim(myLastName)
    End Function




    Sub PopRB()
        Dim sql As String = ""
        sql += " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode, '1','7182' as AcctID,'0',WRID,'0','14' as PrdAmount,'99999' as totalAmt,'Convert',GETDATE() as effdate,InmateId,WR_End,'',wr_began"
        sql += " from vwInmate_WR_Current where InmateId in ("
        sql += " select Distinct InmateID "
        sql += " from wrk_CkProcess_Checks_Trans"
        sql += " where trans_code in ('RB') and and wrtype = 'W' and InmateID not in ("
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
        sql += " where trans_code in ('RB') and and wrtype = 'H' and InmateID not in ("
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

        Label1.Text = ""

        sql = "select Trans_code,'25' as Sequence,Acct_id,'0' as Courtid,'0' as calendarid,pay_amount as prdamount,total_due as totalamount,getdate() as effdate,Book_no as Book_no"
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

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim mystring As String = "BLUMENAUER, DEBORAH S           "
        Label1.Text = myFirst(mystring) & "xx"
        Label2.Text = myLast(mystring) & "xx"



    End Sub
End Class
