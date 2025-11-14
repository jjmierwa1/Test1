
Partial Class RPT_InmateStatement
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim myInmateID As String = "0"
        Dim BatchId As String = "1063"


        Try
            myInmateID = JNTS.URL("inmateid")
            BatchId = JNTS.URL("processid")
        Catch ex As Exception

        End Try

        Dim startdate As DateTime = "12/01/2001"
        Dim enddate As DateTime = "12/30/2001"
        If BatchId <> "0" Then
            Dim x As New vw_VWRUNCTNL_PROCESSING(BatchId)
            startdate = x.startdate
            enddate = x.EndDate
        End If

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", BatchId)
        nvc.Add("@myInmateID", myInmateID)
        Dim sql As String = ""

        If BatchId <> "0" Then
            sql = "select Distinct InmateID from VWCKFINAL_INMATEDETAIL where processid = @ProcessID"

            If myInmateID <> "0" Then
                sql += " and Inmateid = (select Inmateid from wrk_inmate where book_no = @myInmateID )"
            End If
        End If


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Db.dsn", nvc)

        For Each y As DataRow In dt.Rows
            myInmateID = y("InmateID")
            Statement1.StartDate = startdate
            Statement1.EndDate = enddate

            Statement1.InmateID = JNTS.FormatPadDigits(myInmateID, "5")
            Statement1.ProcessID = BatchId

        Next
        



        'Dim sql As String = "select top 1 InmateID from vwCkProcess_Checks_Trans where ProcessID = 1063"
        'Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        'For Each y As DataRow In Dt.Rows
        '    Dim myInmateID As String = y("InmateID")
        '    '  Response.Write(myInmateID)

        '    'Dim x As New UserControls_InmateStatement
        '    'x.InmateID = myInmateID
        '    'x.ProcessID = BatchId

        '    Dim DynamicUserControl As UserControls_InmateStatement = _
        '         LoadControl("~/UserControls/InmateStatement.ascx")

        '    DynamicUserControl.ProcessID = BatchId
        '    DynamicUserControl.InmateID = myInmateID

        '    DynamicUserControl.Visible = True



        'Next








    End Sub
End Class
