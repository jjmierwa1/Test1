
Partial Class AdminScripts
    Inherits System.Web.UI.Page

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim sql As String = ""
        sql += " SELECT	top 5 *"
        sql += " FROM VWRUNCTNL_PROCESSING"
        sql += " WHERE	PROCESSID IN ("
        sql += " Select PROCESSID"
        sql += " FROM	WRK_CKPROCESS_CHECKS_HDR)"
        sql += " ORDER BY	PROCESSID DESC"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        GridView2.DataSource = dt
        GridView2.DataBind()


    End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Label1.Text = ""
        Dim RowsDeleted As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", TextBox2.Text)
        Dim sql As String = ""
        sql = " Delete from wrk_CkProcess_Checks_Hdr where Processid = @ProcessID"
        RowsDeleted += "<br>wrk_CkProcess_Checks_Hdr rows deleted: " & JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = " Delete from wrk_CkProcess_Checks_ln where Processid = @ProcessID"
        RowsDeleted += "<br>wrk_CkProcess_Checks_ln rows deleted: " & JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = " Delete from wrk_CkProcess_Checks_Trans where Processid = @ProcessID"
        RowsDeleted += "<br>wrk_CkProcess_Checks_Trans rows deleted: " & JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = " Delete from wrk_CkProcess_temp1 where Processid = @ProcessID"
        RowsDeleted += "<br>wrk_CkProcess_temp1 rows deleted: " & JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = " Delete from wrk_Receipt_wf where Processid = @ProcessID"
        RowsDeleted += "<br>wrk_Receipt_wf rows deleted: " & JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = " delete from wrk_RunCtnl where processid = @ProcessID"
        RowsDeleted += "<br>wrk_RunCtnl rows deleted: " & JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update wrk_PayCalendar set Status = 'P' where Status = 'O'"
        RowsDeleted += "<br>wrk_PayCalendar was closed and set to pending: " & JNTS.QueryExec(sql, "db.dsn", nvc)
        Label1.Text = RowsDeleted


    End Sub


    Sub CloseBatch(ByVal BatchID As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@BatchID", BatchID)

        Dim sql As String = "update sp_xlat set value_text = 'C' where TranslateName = 'PayPeriods'"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        sql = "Update wrk_CkProcess_Checks_hdr set ProcessStatus = 'C' where processid = @BatchID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update wrk_RunCtnl set batchstatus = 'C' where ProcessID = @BatchID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "update WRK_PAYCALENDAR set status = 'C' where Status = 'O'"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Label1.Text = "The batch was successfully closed."
        Label1.CssClass = "labelCommentBlue"

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        CloseBatch(TextBox2.Text)

    End Sub

    Protected Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@BookNo", TextBox1.Text)

        Dim sql As String = "select * from wrk_Receipts where inmateid = (select inmateid from wrk_inmate where Book_No = @BookNo) order by recptid desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView3.DataSource = dt
        GridView3.DataBind()



    End Sub

    Protected Sub GridView3_SelectedIndexChanging(sender As Object, e As GridViewSelectEventArgs) Handles GridView3.SelectedIndexChanging
        Dim myCheck As String = GridView3.SelectedValue
        'Dim nvc As New NameValueCollection
        'nvc.Add("@CheckNbr", myCheck)
        'nvc.Add("@BookNo", TextBox1.Text)

        Dim sql As String = "select * from wrk_Receipt_WF where inmateid = (select inmateid from wrk_inmate where Book_No = '" & TextBox1.Text & "') and RecptID = '" & myCheck & "'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        GridView4.DataSource = dt
        GridView4.DataBind()

    End Sub

    Protected Sub GridView4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView4.SelectedIndexChanged
        Dim myCheck As String = GridView4.SelectedValue
        'Dim nvc As New NameValueCollection
        'nvc.Add("@RowNbr", myCheck)
        'nvc.Add("@BookNo", TextBox1.Text)

        Dim sql As String = "Delete from wrk_Receipt_WF where inmateid = (select inmateid from wrk_inmate where Book_No = '" & TextBox1.Text & "') and and RecWfDBID = '" & myCheck & "'"
        JNTS.QueryExec(sql, "db.dsn")



    End Sub

    Protected Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim sql As String = ""
        sql += " SELECT	top 5 *"
        sql += " FROM VWRUNCTNL_PROCESSING"
        sql += " WHERE	PROCESSID IN ("
        sql += " Select PROCESSID"
        sql += " FROM	WRK_CKPROCESS_CHECKS_HDR)"
        sql += " ORDER BY	PROCESSID DESC"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        GridView2.DataSource = dt
        GridView2.DataBind()


        Label2.Text = "If the most current batch is closed this will reopen it and allow editing on step 3.<br> If batch is still open transaction processed on step 4 will reset.<br>Input process ID in text box."
    End Sub

    Protected Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If IsNumeric(TextBox3.Text) = False Then
            Label3.Text = "A valid process id needs to be input."
            Exit Sub
        End If

        Dim nvc As New NameValueCollection
        nvc.add("@ProcessID", TextBox3.Text)

        Dim sql As String = ""

        sql += " update WRK_PAYCALENDAR set status = 'O' where ProcessDate = (select enddate from VWRUNCTNL_PROCESSING where ProcessID = @ProcessID)"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql += " update wrk_RunCtnl set batchstatus = 'O', effdtclosed = getdate() where ProcessID = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc)
        sql += " Update wrk_CkProcess_Checks_hdr set ProcessStatus = 'A',createtransactions = 1,createchecknbrs = 0,createvendors = 0,CheckStartNbr = 0,CheckEndNbr = 0, ProcessDt = getdate() where processid = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql += " delete from wrk_CkProcess_Checks_Ln where processid = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql += " delete from wrk_CkProcess_Checks_Trans where processid = @ProcessID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql += " delete from ProcessingWF_Ln where processid = @ProcessID and status = 'C'"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        Label3.Text = "The bathc has been reset to step 3.  Step 4 needs to be redone."

    End Sub
End Class
