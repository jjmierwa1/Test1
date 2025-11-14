
Partial Class UserControls_InmateTransactions
    Inherits System.Web.UI.UserControl

    Public Event IWasSaved()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property InmateID() As String
        Get
            Return hdnInmateID.Text
        End Get
        Set(ByVal value As String)
            hdnInmateID.Text = value

            'Dim db As New DB_Work
            'Dim con As wrk_Inmate = db.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = value)
            Dim con As New tbl_wrk_inmate(value)
            If con Is Nothing Then

            Else
                Label3.Text = "Arrest No: " & con.Book_No
            End If


            Dim nvc As New NameValueCollection
            nvc.Add("@InmateID", hdnInmateID.Text)
            Dim sql As String = "select WR_Began from vwInmate_WR_Current where InmateID = @InmateID"
            Dim temp As String = "01/01/2013"
            temp = JNTS.QuerySelectValue(sql, "db.dsn", nvc)

            txtRptDate5.Text = temp

            'Reset the grid

            sql = "select * from vwCkFinal_InmateBalance where InmateID = @InmateID"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            GridView2.DataSource = dt2
            GridView2.DataBind()

            myTransactions.SelectParameters.Clear()
            myTransactions.SelectParameters.Add("myDate", txtRptDate5.Text)
            myTransactions.SelectParameters.Add("InmateID", hdnInmateID.Text)

           


            HyperLink1.NavigateUrl = "javascript:_OpenMemo('Reports/statement.aspx?processid=0&inmateid=" & hdnInmateID.Text & "')"

        End Set
    End Property

    Public Property InmateName() As String
        Get
            Return Label4.Text
        End Get
        Set(ByVal value As String)
            Label4.Text = "Name: " & value
        End Set
    End Property

    'Public Property InmateArNo() As String
    '    Get
    '        Return Label3.Text
    '    End Get
    '    Set(ByVal value As String)
    '        Label3.Text = value
    '    End Set
    'End Property


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Panelsoff()
           


        End If
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", hdnInmateID.Text)
        'Dim sql As String = "Select ckTransDBID,InmateID,ProcessID,Trans_Code,PayAmt,Trans_Note,AcctNbr,AcctName,AcctAddress1,TransCodeDescr,,CKDATE as SortDate,CONVERT(VARCHAR(10), Ckdate, 101) as CkDate"
        'sql += " from vwCkFinal_InmateDetail"
        'sql += " where InmateID = @InmateID and trans_code = 'RB'"
        '' sql += " and CkDate >= @RptDate"
        'sql += " order by SortDate desc"

        'Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        'GridView1.DataSource = dt
        'GridView1.DataBind()

        myTransactions.SelectParameters.Clear()
        myTransactions.SelectParameters.Add("myDate", txtRptDate5.Text)
        myTransactions.SelectParameters.Add("InmateID", hdnInmateID.Text)


        Panel2.Visible = True

        Dim sql As String = ""
        sql = "select * from vwCkFinal_InmateBalance where Inmateid = @InmateID"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView2.DataSource = dt2
        GridView2.DataBind()
        panel4.Visible = True


    End Sub

    Sub Panelsoff()
        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = False
        panel4.Visible = False
    End Sub
End Class
