
Partial Class Updates_Conversion_Final
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        '   moveaccounts() 'Use this to load inmate accounts.
        ' loadtransactions() 'Use this to repopulate transactions.

        ' Account()
        '  MoveAccounts()
        ' AddAccounts2()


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


        Label1.Text = Problems

    End Sub

 

    Sub MoveAccounts()
        WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step1", "Start", Date.Now)
        addaccounts()

        ''convert only people recently added to the system.
        Dim dtlist As DataTable = JNTS.QueryDataTable("select Inmateid,Book_No from wrk_inmate where EffDate > '" & JNTS.FormatDate(Date.Now, "yyyy-mm-dd") & "'", "db.dsn")
        Dim BookList As String = ""
        Dim Book_no As String = ""
        Dim counter As Integer = "0"
        For Each r As DataRow In dtlist.Rows
            counter = counter + 1

            If counter = 1 Then
                BookList += "'" & r("Inmateid") & "'"
                Book_no += "'" & r("Book_no") & "'"
            Else
                BookList += ",'" & r("Inmateid") & "'"
                Book_no += "'" & r("Book_no") & "'"
            End If

        Next
        WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step1", counter, Date.Now)

        SetHomeDet(Book_no) 'create the flag for the home detention people
        WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step2", "SetHomeDet", Date.Now)

        PopRB(BookList) 'Popluate the room and board transaction row. Do after HomeDet file
        WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step3", "PopRB", Date.Now)

        PopRP() 'Populate restitution payment schedule.
        WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step4", "PopRP", Date.Now)

        Memos() 'Repopulate all the memos
        WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step4", "Memos", Date.Now)

        'endjob = Date.Now

        'timediff = JNTS.DateDiff(starttime, endtime, "seconds")

        'WrkRelFunctions.wrkAudit("InmateJobConversion", "0", startjob, endjob, timediff)



        'Load transactions for all inmates.
        'WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step6", "LoadTransaction", Date.Now)
        'loadtransactions()
        'WrkRelFunctions.wrkAudit("InmateAddAcct", "0", "Step6", "EndLoad", Date.Now)


       

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Isitthere()

        ' MoveInmateInfo()

        ' AddAccounts2()
        addaccounts3()
        ' InmateAddressUpdate()


        ' ImportArrearage()
        ' Account()


        'addaccounts()

        ''convert only people recently added to the system.
        'Dim dtlist As DataTable = JNTS.QueryDataTable("select Inmateid,Book_No from wrk_inmate where EffDate > '" & JNTS.FormatDate(Date.Now, "yyyy-mm-dd") & "'", "db.dsn")
        'Dim BookList As String = ""
        'Dim Book_no As String = ""
        'Dim counter As Integer = "0"
        'For Each r As DataRow In dtlist.Rows
        '    counter = counter + 1

        '    If counter = 1 Then
        '        BookList += "'" & r("Inmateid") & "'"
        '        Book_no += "'" & r("Book_no") & "'"
        '    Else
        '        BookList += ",'" & r("Inmateid") & "'"
        '        Book_no += "'" & r("Book_no") & "'"
        '    End If

        'Next


        'SetHomeDet(Book_no) 'create the flag for the home detention people

        'PopRB(BookList) 'Popluate the room and board transaction row. Do after HomeDet file

        'PopRP() 'Populate restitution payment schedule.

        'Memos() 'Repopulate all the memos




    End Sub

    Sub MoveInmateInfo()
        Dim sql As String = ""
        sql += "SELECT distinct BOOK_NO from tblinmate where date_wr_began is not null and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")

        Dim inmateid As String = ""
        For Each x As DataRow In dt.Rows
            inmateid = x("BOOK_NO")

            sql = "insert into xxlegacybookno(book_no) values ('" & inmateid & "')"
            JNTS.QueryExec(sql, "db.dsn")
        Next

    End Sub

    Sub Isitthere()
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
        Dim sql As String = ""
        sql += "select * from tblinmate where date_wr_began is not null"
        sql += " and last_pay > '2013-01-01 00:00:00.000'"
        sql += " and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
        sql += " and pay_frequency in (1,2)"
        sql += " and book_no in (select Distinct Book_no from tbltrans where trans_date >= '2013-01-01')"
        If dtlist.Rows.Count > 0 Then
            sql += " and book_no not in (" & BookList & ")"
        End If

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")
        For Each x As DataRow In dt.Rows
            Label1.Text += x("book_no") & "<br>"

        Next


    End Sub

    Sub addaccounts3()
        Dim InmateID As String = "0"
        Dim Book_No As String = ""
        Dim nvc As New NameValueCollection

        Dim dtlist As DataTable = JNTS.QueryDataTable("select * from xxLegacyBookNo where Book_No not in (select Book_No from wrk_inmate)", "db.dsn")

        For Each z As DataRow In dtlist.Rows
            Book_No = z("Book_No")
            nvc.Clear()
            nvc.Add("@search", Book_No)
            Dim dt34 As DataTable = JNTS.QueryDataTable("select * from tblTrans where BOOK_NO = @search", "convert.dsn", nvc)

            If dt34.Rows.Count > 0 Then
                Dim sql As String = "Select top 1 FCARNO,LAST,FIRST,MIDDLE,DOB,rtrim(StreetNbr) + ' ' + Street as Street1"
                sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
                sql += " FROM NMMAIN"
                sql += " where FCARNO = @search"
                Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)

                If dt.Rows.Count = 1 Then
                    For Each x As DataRow In dt.Rows

                        Dim con As New tbl_wrk_inmate()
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

                Else
                    Dim con As New tbl_wrk_inmate()
                    con.Book_No = Book_No
                    con.DOB = "1/1/1900"

                    con.FirstName = "Not"
                    con.LastName = "Found"
                    con.Middle = dt34.Rows.Count
                    con.Updtby = "convert32"
                    con.WorkPh = ""
                    con.WrkExt = ""
                    con.Gender = "M"
                    con.HomePh = ""
                    con.EffDate = Date.Now
                    con.WRType = "W"

                    'Add Address information
                    InmateID = con.SaveChangesInsert()
                End If


            Else


                Response.Write(Book_No & "<br>")
            End If

            'If dt34.Rows.Count = 0 Then
            '    Dim sql As String = "Select top 1 FCARNO,LAST,FIRST,MIDDLE,DOB,rtrim(StreetNbr) + ' ' + Street as Street1"
            '    sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
            '    sql += " FROM NMMAIN"
            '    sql += " where FCARNO = @search"
            '    Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)


            'End If


        Next
       



    End Sub

    Sub AddAccounts2()
        Dim dtlist As DataTable = JNTS.QueryDataTable("select top 5 * from xxLegacyBookNo where Book_No not in (select Book_No from wrk_inmate)", "db.dsn")
        Dim InmateID As Integer = "0"
        Dim BOOK_NO As String
        Dim Sql As String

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


        For Each y As DataRow In dtlist.Rows
            BOOK_NO = ""
            BOOK_NO = y("BOOK_NO")
            InmateID = "0"
            InmateID = WrkRelFunctions.AddInmate(BOOK_NO)


            If InmateID > "0" Then



                'WrkRelFunctions.ChargesAdd(InmateID)
                'WrkRelFunctions.SentenceAdd(InmateID)

                nvc.Add("@InmateID", InmateID)
                nvc.Add("@BOOK_NO", BOOK_NO)


                Dim tempdt As DataTable = JNTS.QueryDataTable("select * from wrk_Inmate_wr where inmateid = @inmateid", "db.dsn", nvc)

                'Add the work release period.

                If tempdt.Rows.Count = 0 Then

                    Sql = "select * from tblinmate where date_wr_began is not null"
                    Sql += " and book_no = @book_no"

                    Dim dt As DataTable = JNTS.QueryDataTable(Sql, "Convert.dsn", nvc)



                    For Each x As DataRow In dt.Rows
                        'bookreport = x("BOOK_NO")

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


                        ' nvc.Add("@BOOK_NO", BOOK_NO)
                        '  nvc.Add("@FULL_NAME", FULL_NAME)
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


                       Sql = "insert into wrk_Inmate_wr(inmateid,wr_began,wr_end,payfreq,ckrunfirst,ckrunlast,updtby,effdate,ckrundt,hrlyrate,stdhrs)"
                        Sql += " values(@InmateID,@DATE_WR_BEGAN,@FINAL_RELEASE_DATE,@PAY_FREQUENCY,@FIRST_PAY_DATE,@LAST_PAY,'convert32',@SENTENCE_DATE,@DOW_PAID,@PAY_RATE,'0')"
                        JNTS.QueryExec(Sql, "db.dsn", nvc)

                    Next

                    

                End If


            End If




            '  WrkRelFunctions.wrkAudit("InmateConvert", InmateID, "InmateAdd", BOOK_NO, "0")
        Next
           

    End Sub

    Sub addaccounts()

        Dim starttime As DateTime
        Dim endtime As DateTime
        Dim startjob As DateTime = Date.Now
        Dim endjob As DateTime
        Dim timediff As Decimal


        Dim chkhdrid As Integer = 13 ' JNTS.QueryInsertAuto(sql2, "db.dsn")
        Dim bookreport As String = ""

        Dim dtlist As DataTable = JNTS.QueryDataTable("select top 5 * from xxLegacyBookNo where Book_No not in (select Book_No from wrk_inmate)", "db.dsn")
        Dim BookList As String = ""
        Dim counter As Integer = "0"
        Label1.Text = dtlist.Rows.Count

        Dim IleadActive As String = ""
        Dim InmateID As Integer = "0"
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

        For Each y As DataRow In dtlist.Rows
            nvc.Clear()
            nvc.Add("@book_no", y("BOOK_NO"))

                    'modify this query to pull all information by date.  Set transdate to be a little more current.
            Dim sql As String = ""
            sql += "select * from tblinmate where date_wr_began is not null"
            sql += " and last_pay <> '1900-01-01 00:00:00.000'"
            sql += " and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')"
            sql += " and pay_frequency in (1,2)"
            sql += " and book_no = @book_no"

            Dim dt As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn", nvc)


            If dt.Rows.Count > 0 Then


                starttime = Date.Now
                        ' InmateID = 0




                For Each x As DataRow In dt.Rows
                            'bookreport = x("BOOK_NO")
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
                            '  nvc.Add("@FULL_NAME", FULL_NAME)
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

                    Dim con As New tbl_wrk_inmate()
                    con.Book_No = BOOK_NO
                    con.CellPh = ""
                    If IsDBNull(x("dob")) Then
                        con.DOB = "1/1/1900"
                    Else
                        con.DOB = x("dob")
                            End If

                    con.FirstName = x("FIRST")
                    con.LastName = x("LAST")
                    con.Middle = x("MIDDLE")
                    con.Updtby = "convert3"
                    con.WorkPh = ""
                    con.WrkExt = ""
                    con.Gender = x("Sex")
                    con.HomePh = x("HomePH")
                    con.EffDate = Date.Now
                    con.WRType = "W"

                            'Add Address information
                    InmateID = con.SaveChangesInsert()


                    InmateID = WrkRelFunctions.AddInmate(BOOK_NO)
                            'Try

                            'Catch ex As Exception
                            '    InmateID = "0"
                            'End Try


                    If InmateID > "0" Then



                        WrkRelFunctions.ChargesAdd(InmateID)
                        WrkRelFunctions.SentenceAdd(InmateID)

                        nvc.Add("@InmateID", InmateID)

                        Dim tempdt As DataTable = JNTS.QueryDataTable("select * from wrk_Inmate_wr where inmateid = @inmateid", "db.dsn", nvc)

                                'Add the work release period.

                        If tempdt.Rows.Count = 0 Then
                            sql = "insert into wrk_Inmate_wr(inmateid,wr_began,wr_end,payfreq,ckrunfirst,ckrunlast,updtby,effdate,ckrundt,hrlyrate,stdhrs)"
                            sql += " values(@InmateID,@DATE_WR_BEGAN,@FINAL_RELEASE_DATE,@PAY_FREQUENCY,@FIRST_PAY_DATE,@LAST_PAY,'convert2',@SENTENCE_DATE,@DOW_PAID,@PAY_RATE,'0')"
                            JNTS.QueryExec(sql, "db.dsn", nvc)

                                    'Do the notes as one job.
                                    'If NOTES <> "" Then
                                    '    sql = "insert into wrk_inmate_memo(inmateid,memodate,MemoAuthor,MemoTxt)"
                                    '    sql += " values(@InmateID,@LAST_NOTES,'Convert',@NOTES)"
                                    '    JNTS.QueryExec(sql, "db.dsn", nvc)
                                    'End If

                                    'Let's do the transactions as one job.
                                    ' Transactions(BOOK_NO, chkhdrid, InmateID)

                                End If


                            End If



                    endtime = Date.Now
                    timediff = JNTS.DateDiff(starttime, endtime, "seconds")

                    WrkRelFunctions.wrkAudit("InmateConvert", InmateID, "InmateAdd", bookreport, timediff)
                Next
                    End If

        Next


                ' updateAcctID() 'copy the account dbid to the transaction table.

                '  Next
                'CheckHdr() 'Create the transactions in the header for the checks.


                'SetHomeDet() 'create the flag for the home detention people

                'PopRB() 'Popluate the room and board transaction row. Do after HomeDet file


                'PopRP() 'Populate restitution payment schedule.

                '' fixprocessid()
                '' Label1.Text = "ProcessID complete."

                'Memos()

        endjob = Date.Now

        WrkRelFunctions.wrkAudit("InmateConversion", "0", startjob, endjob, timediff)

    End Sub

    Sub PopRP()
        Dim sql As String = "select Book_no from wrk_inmate"
        sql += " where EffDate > '" & JNTS.FormatDate(Date.Now, "yyyy-mm-dd") & "' and InmateId not in (select inmateid from wrk_inmate_paysched where TransCode in ('RP'))" 'This should eliminate the duplication of scheduled charge.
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


    Sub PopRB(ByVal Inmatelist As String)
        Dim sql As String = "insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode,'1' as sequence,'7182' as accid,0,wrid,'0' as calendarid,'14' as prdamount,'99999' as totalamount,'Convert' as updtby,getdate() as effdate,inmateid,wr_end as prdend,'' as comments,wr_began as prdstart"
        sql += " from vwInmate_WR_Current where wrtype = 'W'"
        sql += " and InmateId not in (select inmateid from wrk_inmate_paysched where TransCode in ('RB'))"
        sql += " and inmateid in (" & Inmatelist & ")"
        JNTS.QueryExec(sql, "db.dsn")

        sql = " insert into wrk_inmate_paysched(Transcode,sequence,acctid,courtid,wrid,calendarid,prdamount,totalamount,updtby,effdate,inmateid,prdend,comments,prdstart)"
        sql += " select 'RB' as Transcode,'1' as sequence,'7182' as accid,0,wrid,'0' as calendarid,'16' as prdamount,'99999' as totalamount,'Convert' as updtby,getdate() as effdate,inmateid,wr_end as prdend,'' as comments,wr_began as prdstart"
        sql += " from vwInmate_WR_Current where wrtype = 'H'"
        sql += " and InmateId not in (select inmateid from wrk_inmate_paysched where TransCode in ('RB'))"
        sql += " and inmateid in (" & Inmatelist & ")"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub SetHomeDet(ByVal Inmatelist As String)

       

        Dim sql As String = "Select Distinct Book_No from tblInmate where dow_paid = 'wednesday' and book_no in (" & Inmatelist & ")"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "convert.dsn")
        Dim book_no As String = ""

        For Each x As DataRow In dt.Rows
            book_no = x("book_no")
            sql = "update wrk_inmate set wrtype = 'H' where Book_No = '" & book_no & "'"
            JNTS.QueryExec(sql, "db.dsn")

        Next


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


 







    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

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

                sql = "insert into wrk_CkProcess_Checks_hdr(CheckStartNbr,CheckEndNbr,ProcessStatus,ProcessID,CkDate,ProcessorID,ProcessDt,createtransactions,createvendors,createchecknbrs,PosPayFile)"
                sql += "values(@Mindate,@Maxdate,'C',@ProcessID,@ckdate,'Converted',getdate(),'1','1','1','1')"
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

    'Sub CleanCkDepositWF()
    '    Dim sql As String = "select Sum(CkAmt) as totalamt,CheckDate from wrk_Receipts group by CheckDate"
    '    Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

    '    Dim BatchID As Integer = "0"
    '    Dim BatchDt As String = ""
    '    Dim nvc As New NameValueCollection


    '    For Each x As DataRow In dt.Rows
    '        BatchID = BatchID + 1
    '        BatchDt = x("CheckDate")
    '        nvc.Clear()
    '        nvc.Add("@CkDate", BatchDt)
    '        nvc.Add("@Counter", BatchID)
    '        nvc.Add("@totalamt", x("totalamt"))

    '        sql = "insert into WRK_PROCESS_SCHEDULE(ProcessID,ProcessName,ProcessDate,AccrueThruDT,EffDt,UpDtBy,Batchtotal)"
    '        sql += " values(@Counter,'Deposit',@CkDate,@CkDate,getdate(),'convert',@totalamt)"
    '        JNTS.QueryExec(sql, "db.dsn", nvc)

    '    Next


    '    'For Each x As DataRow In dt.Rows
    '    '    BatchID = BatchID + 1
    '    '    BatchDt = JNTS.FormatDate(x("EffDate"), "yyyy-mm-dd")

    '    '    sql = "update wrk_Receipt_wf set ProcessID = '" & BatchID & "' where ProcessID = '0' and ProcessStatus = 'D' and Effdate = '" & BatchDt & "'"
    '    '    JNTS.QueryExec(sql, "db.dsn")

    '    'Next


    '    'sql = "insert into WRK_PROCESS_SCHEDULE(ProcessID,ProcessName,ProcessDate,AccrueThruDT,EffDt,UpDtBy,Batchtotal)"
    '    'sql += " select ProcessID,'Deposit' as ProcessName,CheckDate as ProcessDt,CheckDate as Acrruedt,CheckDate as effDt,'Convert' as Updtby,Sum(CkAmt) as BatchTotal"
    '    'sql += " from vwReceipts_WF"
    '    'sql += " where ProcessID not in (Select ProcessID from WRK_PROCESS_SCHEDULE where ProcessName = 'Deposit')"
    '    'sql += " group by ProcessID,CheckDate"
    '    'JNTS.QueryExec(sql, "db.dsn")



    '    'sql = "insert into wrk_Receipt_wf(InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy)"
    '    'sql += " select InmateID,RecptID,'P' as ProcessStatus,ProcessID,EffDate,UpdtBy"
    '    'sql += " from wrk_Receipt_wf where ProcessID <> '0' and ProcessStatus = 'D'"
    '    'sql += " and RecptID in (Select Distinct RecptID from wrk_Receipts where CkVendor= 'Convert')"
    '    'JNTS.QueryExec(sql, "db.dsn")


    'End Sub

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

    Sub loadtransactions()
        JNTS.QueryExec("Delete from wrk_ckprocess_checks_trans", "db.dsn")
        JNTS.QueryExec("delete from wrk_CkProcess_Checks_Ln", "db.dsn")
        JNTS.QueryExec("Delete from wrk_CkProcess_Checks_Hdr", "db.dsn")
        JNTS.QueryExec("Delete from wrk_CKProcess_Temp1", "db.dsn")
        JNTS.QueryExec("Delete from wrk_Receipts", "db.dsn")
        JNTS.QueryExec("Delete from wrk_Receipt_wf", "db.dsn")
        JNTS.QueryExec("Delete from WRK_PROCESS_SCHEDULE", "db.dsn")
        JNTS.QueryExec("Delete from ProcessingWF_Ln", "db.dsn")

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "DeleteTrans", "", "")

        ImportArrearage() 'get the arrearage to make them available to post with other transactions.



        Dim sql As String = "update wrk_paycalendar set status = 'C' where ProcessDate < getdate()"
        'JNTS.QueryExec(sql, "db2.dsn")


        sql = "select * from wrk_inmate"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim bookno As String = ""
        Dim Inmateid As String = ""

        For Each x As DataRow In dt.Rows
            bookno = x("book_no")
            Inmateid = x("Inmateid")
            Transactions(bookno, "0", Inmateid)
            InmateArrearage(bookno, "0", Inmateid)
        Next

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "PostTrans", "", dt.Rows.Count)

        'Step 2
        updateAcctID()

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step2", "", Date.Now)

        'step 3
        CheckHdr()

        'Step 4
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step4", "", Date.Now)

        'step 5
        fixprocessid()

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step5", "", Date.Now)
        'step 6
        CheckDeposits()
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step6", "", Date.Now)

        'step 7
        CleanCkDepositWF2()
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step7", "", Date.Now)


        Dim LstNbr As String = JNTS.QuerySelectValue("select MAX(ProcessID) + 1 as lstProcessID from wrk_Process_Schedule", "db.dsn")
        JNTS.QueryExec("update sp_xlat set Value_Integer = " & LstNbr & "  where TranslateName = 'SysDefaults' and Description = 'LastProcessID'", "db.dsn")

    End Sub
    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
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
        'JNTS.QueryExec(sql, "db2.dsn")


        sql = "select * from wrk_inmate"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim bookno As String = ""
        Dim Inmateid As String = ""

        For Each x As DataRow In dt.Rows
            bookno = x("book_no")
            Inmateid = x("Inmateid")
            Transactions(bookno, "0", Inmateid)
            InmateArrearage(bookno, "0", Inmateid)
        Next

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "PostTrans", "", dt.Rows.Count)

        'Step 2
        updateAcctID()

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step2", "", Date.Now)

        'step 3
        CheckHdr()

        'Step 4
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step4", "", Date.Now)

        'step 5
        fixprocessid()

        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step5", "", Date.Now)
        'step 6
        CheckDeposits()
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step6", "", Date.Now)

        'step 7
        CleanCkDepositWF2()
        WrkRelFunctions.wrkAudit("InmateJobTrans", "0", "Step7", "", Date.Now)


        Dim LstNbr As String = JNTS.QuerySelectValue("select MAX(ProcessID) + 1 as lstProcessID from wrk_Process_Schedule", "db.dsn")
        JNTS.QueryExec("update sp_xlat set Value_Integer = " & LstNbr & "  where TranslateName = 'SysDefaults' and Description = 'LastProcessID'", "db.dsn")

    End Sub

    Sub cleanaccounts()
        'THis cleans up the clearing accounts.
        JNTS.QueryExec("Update WRK_INMATE_PAYSCHED set acctid = 8825 where AcctID in (8556,8780,7716,8264,6974,5047,2461)", "db.dsn")
        JNTS.QueryExec("Update wrk_CkProcess_Checks_Trans set acct_id = 8825 where acct_id in (8556,8780,7716,8264,6974,5047,2461)", "db.dsn")
        JNTS.QueryExec("Delete from wrk_Account where acct_id in ('032998-5','CL','50032')", "db.dsn")
        JNTS.QueryExec("Delete from wrk_Account where AcctName like 'canteen%'", "db.dsn")

        Dim sql As String = "update WRK_INMATE_PAYSCHED set AcctID = (select acctdbid from wrk_account where Acct_id like 'canteen%')"
        sql += " where  AcctID in (select acctdbid from wrk_account where Acctname like 'canteen%')"
        JNTS.QueryExec(sql, "db.dsn")

        sql = "update wrk_CkProcess_Checks_Trans set acct_id = (select acctdbid from wrk_account where Acct_id like 'canteen%')"
        sql += " where  AcctID in (select acctdbid from wrk_account where Acctname like 'canteen%')"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub



    Sub Account()
        JNTS.QueryExec("delete from xxLegacyAcctNo", "db.dsn")

        Dim dt22 As DataTable = JNTS.QueryDataTable("select ACCT_ID from tblAccount", "convert.dsn")
        Dim nvc As New NameValueCollection
        For Each w As DataRow In dt22.Rows
            nvc.Clear()
            nvc.Add("@Acct_Id", w("ACCT_ID"))

            Dim sql2 As String = "insert into xxLegacyAcctNo(Acct_id) values(@Acct_Id)"
            JNTS.QueryExec(sql2, "db.dsn")
        Next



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




        CleanZip() 'Updates accounts with no zip code and adds the default to the system.

        Label1.Text = "Accounts were added."

    End Sub


    Sub CleanZip()
        Dim sql As String = "insert into sp_ZipCode(zipcode,city,state,type)"
        sql += " values('00000','Not Defined','NA','None')"
        'JNTS.QueryExec(sql, "db.dsn")

        sql = " update wrk_account set zip = '00000' where zip = ''"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub

    Sub InmateAddressUpdate()
        Dim nvc As New NameValueCollection

        Dim sql2 As String = "select InmateID,Book_No,FirstName,LastName from wrk_Inmate where InmateID not in (select distinct InmateID from wrk_Inmate_Address)"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql2, "db.dsn")

        For Each x As DataRow In dt2.Rows
            nvc.Add("@ArrestID", x("Book_No"))
            nvc.Add("@InmateID", x("InmateID"))
            Dim inmateid As String = x("InmateID")

            Dim con2 As New tbl_wrk_Inmate_Address(0)
            con2.AptNbr = ""
            con2.City = "None"
            con2.EffDate = Date.Now
            con2.InmateID = inmateid
            con2.State = "MD"
            con2.Street1 = "Not Found"
            con2.Updtby = "convert2"
            con2.Zip = "21701"
            con2.SaveChangesInsert()
        Next
      



    End Sub

End Class
