
Partial Class ReceiptSearch
    Inherits System.Web.UI.Page

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        If txtReceiptID.Text = "" Then
            lblMessage.Text = "Criteria is required."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            Exit Sub
        End If

        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtReceiptID.Text & "%")

        Dim sql As String = ""
        ' sql += " select top 300 Inmateid,recptID as RowID,Book_No as BookID,Rtrim(INMATEFIRST) + ' ' + Rtrim(INMATELAST) AS NAME,InmateReceiptID as ReceiptID,CkVendor as Vendor,CkNbr,CkAmt as CheckAmt"
        ' sql += " from vwReceipts_WF_Deposits where Book_No like @Search or InmateReceiptID like @Search or InmateLast like @Search and ProcessStatus = 'D'"

        sql += "select * from vwPrint_DepositReceipts where Book_No like @Search or RECEIPTID like @Search or InmateLast like @Search order by CheckDate desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView2.DataSource = dt
        GridView2.DataBind()
        Panel2.Visible = True
        Panel3.Visible = False

        Label1.Text = "Rows Returned: " & dt.Rows.Count
        Label1.CssClass = "SaveConfirmBlue"

    End Sub

    Protected Sub GridView2_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView2.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim link = New HyperLink()
            link.Text = "Print"

            link.NavigateUrl = "javascript:_OpenMemo('Reports/CheckReceiptPrint.aspx?db=" & e.Row.Cells(0).Text & "&book=" & e.Row.Cells(1).Text & "')"
            e.Row.Cells(0).Controls.Add(link)


            'Dim TempFileName As String = JNTS.EncryptDES(myCaseID, "nipdal")
            'Dim Temp64File As String = JNTS.EncodeBase64(TempFileName)

            ''When File is encrypted and ends with == the table breaks into 2 fields.  Don't put encryption in last postion if in a grid or table format.
            'e.Row.Cells(0).Text = "<a href=javascript:openpopup('Processes/ViewDownload.aspx?Module=" & myModule & "&CaseNbr=" & Temp64File & "&FileName=" & e.Row.Cells(0).Text & "')>View</a>"


        End If
    End Sub


    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panel2.Visible = False
        Panel3.Visible = True
    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Panel2.Visible = False
            Panel3.Visible = False


            LinkButton1.Visible = False

        End If
    End Sub
End Class
