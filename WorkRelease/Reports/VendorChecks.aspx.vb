
Partial Class Reports_VendorChecks
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Panel1.Visible = False
            Panel2.Visible = False

            Dim BatchID As String = "01"
            Try
                BatchID = JNTS.URL("batchid")
            Catch ex As Exception

            End Try

            hdnBatchID.Text = BatchID


            Dim sql As String = "update wrk_CkProcess_Checks_hdr set createchecknbrs = 2 where processid = " & BatchID
            JNTS.QueryExec(sql, "db.dsn")

            Dim dt As DataTable = JNTS.QueryDataTable("select * from [wrk_CkProcess_Checks_ln] where processid = " & BatchID, "db.dsn")


            Label1.Text = "Number of checks to print: " & dt.Rows.Count
        End If
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
      
        Dim BatchID As String = hdnBatchID.Text

        Dim x As New SysDefaults
        Dim FilePath As String = x.FileLocation
        Dim FileName As String = x.FileLocation & "\CheckPrint.pdf"

        Dim nvc As New NameValueCollection
        nvc.Add("@Batchid", BatchID)

        Dim sql As String = "SELECT	* FROM vwCkFinal_AcctDetail where ProcessID = @Batchid and POSPAY = 'Y'"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        ReportViewer1.Visible = True
        ReportViewer1.LocalReport.DataSources.Clear()
        ReportViewer1.LocalReport.ReportPath = "reports\CheckRegister.rdlc"
        ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("CheckData", Dt))
        ReportViewer1.DataBind()

        '  JNTS.PDFCreate(ReportViewer1.LocalReport, FilePath)

        'CreateZippy.PDFCreate(ReportViewer1.LocalReport, FilePath)
        'ReportViewer1.LocalReport.Refresh()

        Dim reportout As LocalReport
        reportout = ReportViewer1.LocalReport

        Dim warnings As Warning() = Nothing
        Dim streamids As String() = Nothing
        Dim mimeType As String = Nothing
        Dim encoding As String = Nothing
        Dim extension As String = Nothing
        Dim bytes As Byte()

        bytes = reportout.Render("PDF", Nothing, mimeType, encoding, extension, streamids, warnings)
        Dim fs As New FileStream(FileName, FileMode.Create)
        fs.Write(bytes, 0, bytes.Length)
        fs.Close()

        JNTS.DownloadViewFile(FilePath, "CheckPrint.pdf")

        Panel1.Visible = True
    End Sub

    'Public Shared Function PDFCreate(ByRef ReportOut As LocalReport, ByRef Filename As String) As String

    '    Dim warnings As Warning() = Nothing
    '    Dim streamids As String() = Nothing
    '    Dim mimeType As String = Nothing
    '    Dim encoding As String = Nothing
    '    Dim extension As String = Nothing
    '    Dim bytes As Byte()

    '    bytes = ReportOut.Render("PDF", Nothing, mimeType, encoding, extension, streamids, warnings)
    '    Dim fs As New FileStream(Filename, FileMode.Create)
    '    fs.Write(bytes, 0, bytes.Length)
    '    fs.Close()

    '    Return Created
    'End Function


    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Response.Redirect("~/CheckProcessing.aspx?returnid=34&batchid=" & hdnBatchID.Text)
    End Sub
End Class
