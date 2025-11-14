
Partial Class UserControls_Inmatesearch
    Inherits System.Web.UI.UserControl
    Public Event IWasClicked()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property myInmateBook() As String
        Get
            Return hdnBookNbr.Text
        End Get
        Set(ByVal value As String)
            hdnBookNbr.Text = value
        End Set
    End Property



    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Paneldefaults()
        End If

        txtSearch.Focus()


    End Sub

    Sub Paneldefaults()
        Panel1hdnValues.Visible = False
        Panel1Search.Visible = True
        Panel2DisplayGrid.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False


    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        hdnBookNbr.Text = GridView1.SelectedValue
        RaiseEvent IWasClicked()

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtSearch.Text & "%")

        Dim sql As String = "select top 500 * from vwInmate_Hdr where 1 = 1 "

        If rbnsearch.Text = "A" Then
            sql += " and Book_No like @SEARCH"
        ElseIf rbnsearch.Text = "D" Then
            sql += " and (lastName like @SEARCH or firstname like @SEARCH)"
        Else
            sql += " and (lastName like @SEARCH or firstname like @SEARCH or Book_No like @SEARCH)"
        End If

        sql += " order by LastName"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        If dt.Rows.Count = 0 Then
            Label2.Text = "No records were found."
            Label2.CssClass = "SaveConfirmMaroon"
            GridView1.Visible = False
            Label2.Visible = True
        Else
            GridView1.Visible = True
            Label2.Visible = False
        End If

        Panel1Search.Visible = True
        Panel2DisplayGrid.Visible = True
    End Sub


    Protected Sub lnkListChecks_Click(sender As Object, e As EventArgs) Handles lnkListChecks.Click
        Dim sql As String = "Select Book_No,InmateFIrst,InmateLast,CkAmt,RecptID,InmateReceiptID,CONVERT(VARCHAR(10), CheckDate, 101) as CheckDate"
        sql += " from vwReceipts_WF where Processstatus = 'R' order by EffDate"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = Dt
        GridView2.DataBind()

        Label1.Text = "Unprocessed Checks"
        Label1.CssClass = "SaveConfirmBlue"

        Panel1.Visible = True
        Panel2.Visible = False
        TextBox1.Text = ""


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panel1.Visible = False

    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Panel2.Visible = True
        hdnRowID.Text = GridView2.SelectedValue

       

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Rowid As String = hdnRowID.Text
        Dim nvc As New NameValueCollection
        nvc.Add("@rowid", Rowid)
        Dim Userid As String = JNTS.CookieGetValue("WrkDBID")

        Dim sql As String = "Insert into wrk_Receipt_WF (inmateid, recptid, ProcessStatus, ProcessID, effDate, Updtby) "
        sql += " select inmateid, recptid, 'X' as ProcessStatus, ProcessID, effDate, '" & Userid & "' as Updtby"
        sql += " from wrk_Receipt_WF where recptid = @rowid"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        nvc.Add("@CancelReason", TextBox1.Text)
        sql = "update wrk_Receipts set Notes = @CancelReason where recptid = @rowid"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        sql = "select * from vwReceipts_WF where 1=2"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = Dt
        GridView2.DataBind()

        Panel1.Visible = False

        Label3.Text = "Check was deleted."
        Label3.CssClass = "SaveConfirmMaroon"
    End Sub
End Class
