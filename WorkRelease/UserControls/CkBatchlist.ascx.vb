
Partial Class UserControls_CkBatchlist
    Inherits System.Web.UI.UserControl

    Public Event IWasSaved()
    Public Event IReturned()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property myRunID() As String
        Get
            Return hdnRowID.Text
        End Get
        Set(ByVal value As String)
            hdnRowID.Text = value

        End Set
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim selectdate As DateTime = JNTS.DateAdd(Date.Now, "days", -60)
        Dim nvc As New NameValueCollection
        nvc.Add("@selectdate", JNTS.FormatDate(selectdate, "mm/dd/yyyy"))

        'Make sure report amounts matcht the detail amounts.
        Dim AUditdate As DateTime = JNTS.DateAdd(Date.Now, "days", -30)
        nvc.Add("@Auditdate", JNTS.FormatDate(AUditdate, "mm/dd/yyyy"))

        Dim AuditSql As String = " select processid,sum(CKAMT) as ProcessAmt from vwReceipts_WF_Deposits_All where processstatus = 'C'"
        AuditSql += " and processid in ("
        AuditSql += " Select processid"
        AuditSql += " from wrk_Process_Schedule  where processdate > '" & JNTS.FormatDate(AUditdate, "mm/dd/yyyy") & "' and batchtotal <> 0)"
        AuditSql += " group by processid"
        Dim dt2 As DataTable = JNTS.QueryDataTable(AuditSql, "db.dsn", nvc)

        AuditSql = " select *"
        AuditSql += " from wrk_Process_Schedule"
        AuditSql += " where processdate > '" & JNTS.FormatDate(AUditdate, "mm/dd/yyyy") & "' and batchtotal <> 0"
        Dim dt3 As DataTable = JNTS.QueryDataTable(AuditSql, "db.dsn", nvc)

        Dim ProcessID As String = ""
        Dim ProcessAmt As String = ""
        For Each x As DataRow In dt2.Rows
            ProcessID = x("ProcessID")
            ProcessAmt = x("ProcessAmt")

            For Each y As DataRow In dt3.Rows
                If ProcessID = y("ProcessID") Then
                    If ProcessAmt <> y("batchtotal") Then
                        nvc.Clear()
                        nvc.Add("@ProcessAmt", ProcessAmt)
                        nvc.Add("@ProcessID", ProcessID)
                        Dim sql3 As String = "Update wrk_Process_Schedule set batchtotal = @ProcessAmt where ProcessID = @ProcessID"
                        JNTS.QueryExec(sql3, "db.dsn", nvc)
                        WrkRelFunctions.wrkAudit("wrk_process_Schedule", ProcessID, "BatchTotal", y("batchtotal"), ProcessAmt)
                    End If
                End If
            Next
        Next

        


        nvc.Clear()
        nvc.Add("@selectdate", JNTS.FormatDate(selectdate, "mm/dd/yyyy"))

        Dim sql As String = "select * from wrk_Process_Schedule  where processdate > @selectdate and batchtotal <> 0  order by EffDt desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView2.DataSource = dt
        GridView2.DataBind()

        If Not IsPostBack Then
            panelsoff()

        End If
    End Sub

    Sub panelsoff()
        Panel1hdnValues.Visible = False

    End Sub

    Protected Sub GridView2_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView2.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim link = New HyperLink()
            link.Text = "View"

            link.NavigateUrl = "javascript:_OpenMemo('Reports/DepositReceipt.aspx?processdb=" & e.Row.Cells(0).Text & "')"
            e.Row.Cells(6).Controls.Add(link)


            'Dim TempFileName As String = JNTS.EncryptDES(myCaseID, "nipdal")
            'Dim Temp64File As String = JNTS.EncodeBase64(TempFileName)

            ''When File is encrypted and ends with == the table breaks into 2 fields.  Don't put encryption in last postion if in a grid or table format.
            'e.Row.Cells(0).Text = "<a href=javascript:openpopup('Processes/ViewDownload.aspx?Module=" & myModule & "&CaseNbr=" & Temp64File & "&FileName=" & e.Row.Cells(0).Text & "')>View</a>"


        End If
    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Dim processid As String = GridView2.SelectedValue

       

        Response.Redirect("javascript:_OpenMemo('Reports/DepositReceipt.aspx?processdb=" & processid & "')")
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Response.Redirect("Default2.aspx?menuid=14")

    End Sub
End Class
