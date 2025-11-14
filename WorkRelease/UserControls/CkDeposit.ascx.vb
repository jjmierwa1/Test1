
Partial Class UserControls_CkDeposit
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Public Event INothingFound()
    Public Event IReturn()
    Dim DBID As String = "0"
    '  Dim DB As New DB_Work

    Public Property myRunID() As String
        Get
            Return hdnRowID.Text
        End Get
        Set(ByVal value As String)
            hdnRowID.Text = value

        End Set
    End Property

    Public Property myDepositStatus() As String
        Get
            Return hdnDepositStatus.Text
        End Get
        Set(ByVal value As String)
            hdnDepositStatus.Text = value

        End Set
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            PanelsOff()
            Dim ProcessStatus As String = "x"
            If myDepositStatus = "R" Then 'P = Process for Deposit R=Review
                ProcessStatus = "R"
                Button2.Text = "Review Checks"
                Button3.Text = "Cancel Check(s)"
                Button1.Text = "Post Review"
                Label1.Text = "Step 1: Check the box of the check(s) to clear and press Review Checks.<br>To cancel a check, check the box and click Cancel Checks<br><br>"
                Label2.Text = "Click Post Review to finalize the review process."

                Button5.Visible = True
            ElseIf myDepositStatus = "D" Then
                ProcessStatus = "C"
                Button2.Text = "Review Deposit"
                Button3.Text = "Cancel Check(s)"
                Button1.Text = "Post Deposit"
                Label1.Text = "Step 1: Check the box of the check(s) to clear and press Review Deposit.<br>To cancel a check, check the box and click Cancel Check(s)<br><br>"
                Label2.Text = "Click Post Depost to finalize the deposit process."
                Button5.Visible = False
            End If




            Dim Dt As DataTable = JNTS.QueryDataTable("select * from vwReceipts_WF where ProcessStatus = '" & ProcessStatus & "'  order by InmateReceiptID", "db.dsn")
            GridView1.DataSource = Dt
            GridView1.DataBind()

            If Dt.Rows.Count = 0 Then
                RaiseEvent INothingFound()

            End If


        End If



        ' Label2.Text = myDepositStatus

    End Sub

    Sub PanelsOff()
        Panel1hdnValues.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False
        Label1.Text = ""
        Panel3.Visible = False
        hdnCancelFlag.Text = "N"
        Panel4.Visible = False
        Panel4AddChecks.Visible = False
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        lblGrid2Label.Text = ""
        Panel3.Visible = False
        txtCancelReason.Text = ""
        Label1.Text = ""
        Dim totalDeposit As Decimal = "0"

        Dim dx As New DataTable
        Dim rd As DataRow

        dx.Columns.Add("BookID")
        dx.Columns.Add("Name")
        dx.Columns.Add("ReceiptID")
        dx.Columns.Add("Vendor")
        dx.Columns.Add("CheckAmt")
        dx.Columns.Add("RowID")
        dx.Columns.Add("InmateID")
        dx.Columns.Add("WRTYPE")
        dx.Columns.Add("DisplayCheckDate")


        For Each row As GridViewRow In GridView1.Rows
            Dim cb As CheckBox = row.FindControl("ckBoxDeposit")

            If cb.Checked = True Then
                Dim myRow As Integer = Convert.ToUInt32(GridView1.DataKeys(row.RowIndex).Value)

                ' lblGrid2Label.Text += myRow & " " & row.Cells(0).Text & " " & row.Cells(1).Text & " " & row.Cells(2).Text & " " & row.Cells(3).Text & " " & row.Cells(4).Text & " " & row.Cells(5).Text & "<br>"

                rd = dx.NewRow()
                rd.Item("BookID") = row.Cells(3).Text
                rd.Item("Name") = row.Cells(4).Text & " " & row.Cells(5).Text
                rd.Item("ReceiptID") = row.Cells(2).Text
                rd.Item("Vendor") = "0" ' row.Cells(6).Text
                rd.Item("CheckAmt") = row.Cells(7).Text
                rd.Item("RowID") = row.Cells(1).Text
                rd.Item("InmateID") = row.Cells(0).Text
                rd.Item("WRTYPE") = row.Cells(6).Text
                rd.Item("DisplayCheckDate") = row.Cells(8).Text
                dx.Rows.Add(rd)

                totalDeposit = totalDeposit + row.Cells(7).Text
            End If


        Next

        GridView2.DataSource = dx
        GridView2.DataBind()


        lblGrid2Label.Text += "<br><br>"
        lblGrid2Label.Text += "Total Deposit: $ " & JNTS.FormatDecimal(totalDeposit, "2", "Y")

        Panel1.Visible = True
        Panel2.Visible = False
        Button1.Visible = True
        Button4.Visible = False
        Label2.Visible = True


    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

       

        Label1.Text = ""
        Dim inmateid As String = ""
        Dim RectID As String = ""
        Dim ProcessStatus = "D"
        Dim ProcessStatus2 = "C"

        If myDepositStatus = "R" Then 'P = Process for Deposit R=Review
            ProcessStatus = "C"
            ProcessStatus2 = "R"
        End If

        If myDepositStatus = "D" Then 'P = Process for Deposit R=Review
            ProcessStatus = "D"
            ProcessStatus2 = "C"
        End If

        Dim ProcessID As String = hdnRowID.Text
        Dim EffDate As String = ""
        Dim Updtby As String = ""
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        Dim BatchTotal As String = 0

        ' Dim db As New DB_Work
        'Dim con As wrk_Process_Schedule = db.wrk_Process_Schedule.FirstOrDefault(Function(m) m.ProcessID = ProcessID)
        Dim con As New tbl_wrk_Process_Schedule(ProcessID)
        BatchTotal = con.Batchtotal


        'Write the Deposit row to the work flow table to deposit the check.
        For Each row As GridViewRow In GridView2.Rows
            inmateid = row.Cells(0).Text
            RectID = row.Cells(1).Text
            nvc.Clear()
            nvc.Add("@inmateid", inmateid)
            nvc.Add("@recptid", RectID)
            nvc.Add("@ProcessStatus", ProcessStatus)
            nvc.Add("@ProcessID", ProcessID)
            nvc.Add("@effDate", Date.Now)
            nvc.Add("@Updtby", JNTS.CookieGetValue("WrkDBID"))

            sql = "Insert into wrk_Receipt_WF (inmateid, recptid, ProcessStatus, ProcessID, effDate, Updtby) Values("
            sql += "@inmateid, @recptid, @ProcessStatus, @ProcessID, @effDate, @Updtby)"
            JNTS.QueryExec(sql, "db.dsn", nvc)

            BatchTotal = BatchTotal + row.Cells(5).Text

        Next

        'Record the batch Total
        '  Dim postTotal As String = BatchTotal
        nvc.Clear()
        ' nvc.Add("@Amount", postTotal)
        nvc.Add("@ProcessID", ProcessID)

        Dim totalbatch As String = JNTS.QuerySelectValue("select Sum(CkAMt) as TotalPosted from vwReceipts_WF where Processid = @ProcessID", "db.dsn", nvc)
        If totalbatch = "" Then
            totalbatch = "0"
        End If
        nvc.Add("@TotalBatch", totalbatch)
        sql = "update wrk_Process_Schedule set batchtotal = @TotalBatch where ProcessID = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        Dim Dt As DataTable = JNTS.QueryDataTable("select * from vwReceipts_WF where ProcessStatus = '" & ProcessStatus2 & "'  order by InmateReceiptID", "db.dsn")
        GridView1.DataSource = Dt
        GridView1.DataBind()

        Dt = JNTS.QueryDataTable("Select * from sp_user where 1 = 2", "db.dsn")
        GridView2.DataSource = Dt
        GridView2.DataBind()

        Panel1.Visible = False
        Panel2.Visible = True
        Button1.Visible = True
        Button4.Visible = False

        lblDepositConfirm.Text = "Deposit " & ProcessID & " has been posted.<br><br> "
        HyperLink1.NavigateUrl = "javascript:_OpenMemo('Reports/DepositReceipt.aspx?processdb=" & ProcessID & "')"

    End Sub

    'Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView1.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        ' e.Row.Cells(6).Visible = False



    '    End If

    '    GridView1.Columns(8).Visible = False

    'End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Label1.Text = ""
        lblGrid2Label.Text = ""
        Dim totalDeposit As Decimal = "0"

        Dim dx As New DataTable
        Dim rd As DataRow

        dx.Columns.Add("BookID")
        dx.Columns.Add("Name")
        dx.Columns.Add("ReceiptID")
        dx.Columns.Add("Vendor")
        dx.Columns.Add("CheckAmt")
        dx.Columns.Add("RowID")
        dx.Columns.Add("InmateID")
        dx.Columns.Add("WRTYPE")
        dx.Columns.Add("DisplayCheckDate")


        For Each row As GridViewRow In GridView1.Rows
            Dim cb As CheckBox = row.FindControl("ckBoxDeposit")

            If cb.Checked = True Then
                Dim myRow As Integer = Convert.ToUInt32(GridView1.DataKeys(row.RowIndex).Value)

                ' lblGrid2Label.Text += myRow & " " & row.Cells(0).Text & " " & row.Cells(1).Text & " " & row.Cells(2).Text & " " & row.Cells(3).Text & " " & row.Cells(4).Text & " " & row.Cells(5).Text & "<br>"

                rd = dx.NewRow()
                rd.Item("BookID") = row.Cells(3).Text
                rd.Item("Name") = row.Cells(4).Text & " " & row.Cells(5).Text
                rd.Item("ReceiptID") = row.Cells(2).Text
                rd.Item("Vendor") = "0" ' row.Cells(6).Text
                rd.Item("CheckAmt") = row.Cells(7).Text
                rd.Item("RowID") = row.Cells(1).Text
                rd.Item("InmateID") = row.Cells(0).Text
                rd.Item("WRTYPE") = row.Cells(6).Text
                rd.Item("DisplayCheckDate") = row.Cells(8).Text
                dx.Rows.Add(rd)

                totalDeposit = totalDeposit + row.Cells(7).Text


              
            End If


        Next

        GridView2.DataSource = dx
        GridView2.DataBind()


        lblGrid2Label.Text += "<br><br>"
        lblGrid2Label.Text += "Cancel the selected checks?"

        Panel1.Visible = True


        Button1.Visible = False
        Button4.Visible = True
        Panel3.Visible = True
        txtCancelReason.Text = ""
        hdnCancelFlag.Text = "Y"
    End Sub

    Protected Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        If hdnCancelFlag.Text = "Y" And txtCancelReason.Text = "" Then
            Label2.Text = "A note is required when cancelling a check."
            Label2.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        Dim inmateid As String = ""
        Dim RectID As String = ""
        Dim ProcessStatus = "X"
        Dim ProcessID As String = hdnRowID.Text
        Dim EffDate As String = ""
        Dim Updtby As String = ""
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        Dim BatchTotal As Decimal = 0

        'Write the Deposit row to the work flow table to deposit the check.
        For Each row As GridViewRow In GridView2.Rows
            inmateid = row.Cells(0).Text
            RectID = row.Cells(1).Text
            nvc.Clear()
            nvc.Add("@inmateid", inmateid)
            nvc.Add("@recptid", RectID)
            nvc.Add("@ProcessStatus", ProcessStatus)
            nvc.Add("@ProcessID", ProcessID)
            nvc.Add("@effDate", Date.Now)
            nvc.Add("@Updtby", JNTS.CookieGetValue("WrkDBID"))

            sql = "Insert into wrk_Receipt_WF (inmateid, recptid, ProcessStatus, ProcessID, effDate, Updtby) Values("
            sql += "@inmateid, @recptid, @ProcessStatus, @ProcessID, @effDate, @Updtby)"
            JNTS.QueryExec(sql, "db.dsn", nvc)

            If hdnCancelFlag.Text = "Y" Then
                nvc.Add("@CancelReason", txtCancelReason.Text)
                sql = "update wrk_Receipts set Notes = @CancelReason where recptid = @recptid"
                JNTS.QueryExec(sql, "db.dsn", nvc)
            End If
           

            BatchTotal = BatchTotal + row.Cells(6).Text

        Next

        Dim processStatus2 As String = "R"
        If myDepositStatus = "P" Then 'P = Process for Deposit R=Review
            ProcessStatus = "C"
            ProcessStatus2 = "C"
        End If

        Dim Dt As DataTable = JNTS.QueryDataTable("select * from vwReceipts_WF where ProcessStatus = '" & processStatus2 & "' order by InmateReceiptID", "db.dsn")
        GridView1.DataSource = Dt
        GridView1.DataBind()

        Dt = JNTS.QueryDataTable("Select * from sp_user where 1 = 2", "db.dsn")
        GridView2.DataSource = Dt
        GridView2.DataBind()

        Panel1.Visible = False
        Panel2.Visible = False
        Button1.Visible = True
        Button4.Visible = False
        Button5.Visible = True
        Label1.Text = "Checks were successfully cancelled."
        Label1.CssClass = "SaveConfirmBlue"

        hdnCancelFlag.Text = "N"
    End Sub

    'Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
    '    RaiseEvent IReturn()

    'End Sub

    Protected Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        PanelsOff()
        Panel4AddChecks.Visible = True
        Dim nvc As New NameValueCollection
        nvc.Add("@BatchID", hdnRowID.Text)

        Dim sql As String = "SELECT	* FROM	VWRECEIPTS_WF"
        sql += " where ProcessID =  @BatchID"
        sql += " and	PROCESSSTATUS = 'X'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView3.DataSource = dt
        GridView3.DataBind()

        If dt.Rows.Count = 0 Then
            txtAddChecksmsg.Text = "No Checks have been cancelled."
        End If



    End Sub

    Protected Sub GridView3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView3.SelectedIndexChanged
        PanelsOff()
        Panel4.Visible = True

        Dim con As New vw_VWRECEIPTS_WF(GridView3.SelectedValue)
        newNbr.Text = con.Book_No
        newAmount.Text = con.CkAmt
        lblToday2.Text = con.DisplayCheckDate



    End Sub

    Protected Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim inmateid As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@Bookno", JNTS.FormatPadDigits(newNbr.Text, 5))
        inmateid = JNTS.QuerySelectValue("select InmateID from wrk_inmate where Book_No = @Bookno", "db.dsn", nvc)

        If inmateid = "" Then
            Label3.Text = "The inmate book number was not found."
            Exit Sub
        End If

        If IsNumeric(newAmount.Text) Then
            'Do nothing
        Else
            Label3.Text = "The amount is not a valid number."
            Exit Sub
        End If

        If IsDate(lblToday2.Text) Then

        Else

            Label3.Text = "The date is incorrect."
            Exit Sub
        End If

        Dim con2 As New tbl_sp_xlat("SysDefaults", "LastReceiptNbr")
        Dim receiptnbr As Integer = con2.Value_Integer + 1
        con2.Value_Integer = receiptnbr
        con2.SaveChangesUpdate()

        Dim con As New tbl_wrk_Receipts
        con.CkAmt = newAmount.Text
        con.CkNbr = ""
        con.CkVendor = ""
        con.InmateID = inmateid
        con.InmateReceiptID = receiptnbr
        con.Notes = newNotes.Text
        con.ReferenceInfo = "C"
        ' con.CheckDate = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")  Go back to this after testing.
        con.CheckDate = JNTS.FormatDate(lblToday2.Text, "mm/dd/yyyy")


        nvc.Add("@Inmateid", inmateid)
        Dim sql As String = "update wrk_inmate_wr set CkRunLast = GETDATE() "
        sql += " where wr_began = (select MAX(wr_began) from wrk_inmate_wr where InmateID = @Inmateid) and InmateId = @Inmateid"
        JNTS.QueryExec(sql, "db.dsn", nvc)



        Dim receiptid As String = con.SaveChangesInsert()


        Dim con3 As New tbl_wrk_Receipt_WF
        con3.EffDate = Date.Now
        con3.InmateID = inmateid
        con3.ProcessID = "0"
        'Workflow steps R = received from inmate, D=Check Deposited, N = Select and being processed with Check Run Popluate, C=Processed with Check run and Complete, F=Final Posting after processing, X = Check is cancelled. 
        con3.ProcessStatus = "R"
        con3.RecptID = receiptid
        con3.UpdtBy = JNTS.CookieGetValue("WrkDBID")
        con3.SaveChangesInsert()




        Dim Dt As DataTable = JNTS.QueryDataTable("select * from vwReceipts_WF where ProcessStatus = 'R'  order by InmateReceiptID", "db.dsn")
        GridView1.DataSource = Dt
        GridView1.DataBind()

        PanelsOff()


        If Dt.Rows.Count = 0 Then
            RaiseEvent INothingFound()

        End If


    End Sub

    Protected Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        PanelsOff()
    End Sub
End Class
