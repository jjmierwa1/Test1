
Partial Class xxPopulateChecks
    Inherits System.Web.UI.Page

    Sub LoadDropDown()
        Dim sql As String = "select * from vwPayFrequency Order By OrderByNbr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        txtPayCalendar.DataSource = dt
        txtPayCalendar.DataBind()



    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadDropDown()
            txtrunDate.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")

            TextBox1.Text = "0"
        End If
    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Create the batch for deposit
       
        Dim con2 As New tbl_sp_xlat("SysDefaults", "LastProcessID")
        Dim runID As Integer = con2.Value_Integer + 1
        con2.Value_Integer = runID
        con2.SaveChangesUpdate()


        Dim con As New tbl_wrk_Process_Schedule
        con.AccrueThruDT = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        con.EffDt = Date.Now
        con.ProcessDate = Date.Now
        con.ProcessName = "Deposit"
        con.ProcessID = runID
        con.Batchtotal = "0"
        con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
        con.SaveChangesInsert()




        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcesssingGrp", txtPayCalendar.Text)
        nvc.Add("@StartDate", txtrunDate.Text)
        nvc.Add("@EndDate", txtrunDate.Text)

        'This gets the group of people to be processed

        sql = "select * from vwInmate_WR_Current where WR_Began <= @StartDate and (Wr_End >= @EndDate"
        sql += " Or (Wr_end > @StartDate and Wr_End <= @EndDate)"
        sql += " or (WR_Began > @StartDate and WR_Began <= @EndDate))"
        'sql += " and Inmateid in (select InmateID from wrk_CKProcess_Temp1 where ProcessID = @ProcessID)" 'Pulls inmates with checks deposited only.


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim TotalRows As Integer = dt.Rows.Count - TextBox1.Text

        Dim myCount As Integer = "0"
        Dim BatchLst As Integer = JNTS.QuerySelectValue("Select max(InmateReceiptID) as Lst from wrk_receipts", "db.dsn")
        Dim ReceiptLineNbr As Integer = 0
        Dim totalbatch As Integer = 0

        For Each x As DataRow In dt.Rows
            myCount = myCount + 1
            BatchLst = BatchLst + 1

            If myCount <= TotalRows Then
                Dim myRandomMax As Integer = JNTS.RandomNbr(300, 600)
                Dim myRandomMin As Integer = JNTS.RandomNbr(25, 250)
                Dim myRandom As Integer = JNTS.RandomNbr(myRandomMin, myRandomMax)
                totalbatch = totalbatch + myRandom

                sql = "insert into wrk_receipts(inmateid,inmateReceiptID,CheckDate,CkAmt,CkVendor,CkNbr,Notes,ReferenceInfo)"
                sql += " Values ('" & x("inmateid") & "'," & BatchLst & ",'" & txtrunDate.Text & "'," & myRandom & ",'','','','C')"

                ReceiptLineNbr = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

                sql = "insert into wrk_receipt_wf (Inmateid,recptid,processstatus,processid,effdate,updtby)"
                sql += " values('" & x("inmateid") & "'," & ReceiptLineNbr & ",'R','0',getdate(),'1')"
                JNTS.QueryExec(sql, "db.dsn")

                sql = "insert into wrk_receipt_wf (Inmateid,recptid,processstatus,processid,effdate,updtby)"
                sql += " values('" & x("inmateid") & "'," & ReceiptLineNbr & ",'D','" & runID & "',getdate(),'1')"
                JNTS.QueryExec(sql, "db.dsn")



            End If

        Next

        sql = "update wrk_Process_Schedule set batchtotal = '" & totalbatch & "' where ProcessID = '" & runID & "'"
        JNTS.QueryExec(sql, "db.dsn")

    End Sub


End Class


''Select max(InmateReceiptID) as Lst from wrk_receipts
''insert into wrk_receipts(inmateid,inmateReceiptID,CheckDate,CkAmt,CkVendor,CkNbr,Notes,ReferenceInfo)
''Values (inmateid,inmateReceiptID,CheckDate,CkAmt,'','','','C')
'',inmateReceiptID + 25 as inmatereceiptid
'','2014-11-15' as ckdate,CkAmt + 40 as ckamt,CkVendor,CkNbr,Notes,ReferenceInfo
''from wrk_receipts
''where recptid >= 9195

''insert into wrk_receipt_wf (Inmateid,recptid,processstatus,processid,effdate,updtby)
''select inmateid,recptid,'R' as processstatus,'0' as processid,getdate() as effdate,'1' as updtny 
''from wrk_receipts
''where recptid >= 9195
''and CheckDate = '2014-11-15'

''Select * from wrk_runctnl
''select * from wrk_Process_Schedule
''select * from sp_xlat where translatename = 'SysDefaults'
''update sp_xlat set value_integer = '6010' where xlatdbid = 372

''insert into wrk_Process_Schedule(Processid,ProcessName,ProcessDate,AccrueThruDt,EffDt,UpdtBy,BatchTotal)
''values('6010','Deposit','2014-12-16',getdate(),getdate(),'pfhawkins','1000')

''insert into wrk_receipt_wf (Inmateid,recptid,processstatus,processid,effdate,updtby)
''select inmateid,recptid,'C' as processstatus,'0' as processid,getdate() as effdate,'1' as updtny 
''from wrk_receipts
''where recptid >= 9195
''and ckdate = '2014-11-15'

''insert into wrk_receipt_wf (Inmateid,recptid,processstatus,processid,effdate,updtby)
''select inmateid,recptid,'D' as processstatus,'6010' as processid,getdate() as effdate,'1' as updtny 
''from wrk_receipts
''where recptid >= 9195
''and CheckDate = '2014-11-15'

''select * from vwReceipts_WF_Deposits

''select * from sp_xlat where translatename = 'Transcodes'

'update sp_xlat set description = '' 


'select * from vwReceipts_WF order by processid

'select * from wrk_Process_Schedule order by processid
