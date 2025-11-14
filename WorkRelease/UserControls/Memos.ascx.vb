
Partial Class UserControls_Memos
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property myInmateBook() As String
        Get
            Return hdnBookNbr.Text
        End Get
        Set(ByVal value As String)
            hdnBookNbr.Text = value

            loadgrid(value)

            txtMEMO.Text = ""
            txtMemoExpire.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")

            Panel1.Visible = True
            Panel2.Visible = False
            Panel3.Visible = False

            Panel1hdnValues.Visible = False

            HyperLink1.NavigateUrl = "javascript:_OpenMemo('Reports/MemosPrint.aspx?inmateid=" & value & "')"
        End Set
    End Property

    Public Property InmateName() As String
        Get
            Return Label2.Text
        End Get
        Set(ByVal value As String)
            Label2.Text = "Name: " & value
        End Set
    End Property

    Public Property InmateArNo() As String
        Get
            Return Label1.Text
        End Get
        Set(ByVal value As String)
            Label1.Text = value
        End Set
    End Property

    Sub loadgrid(ByVal InmateID As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)

        Dim sql As String = "select Memodbid,inmateid,memodate,memoauthor,memotxt, CONVERT(VARCHAR(10), MemoExpireDt, 101) as MemoExpire from wrk_Inmate_Memo where InmateID = @InmateID Order By MemoDate Desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        RepeaterControl.DataSource = dt
        RepeaterControl.DataBind()


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panel2.Visible = True
        txtMEMO.Text = ""
        txtMemoExpire.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim con As New tbl_wrk_inmate_memo
        con.MemoAuthor = JNTS.CookieGetValue("WrkUserName")
        con.MemoDate = Date.Now

        If JNTS.ValidateIsDate(txtMemoExpire.Text) = True Then
            If JNTS.FormatDate(Date.Now, "yyyymmdd") < JNTS.FormatDate(txtMemoExpire.Text, "yyyymmdd") Then
                con.MemoExpireDt = txtMemoExpire.Text
            Else
                con.MemoExpireDt = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
            End If

        Else
            con.MemoExpireDt = Date.Now
        End If

        con.InmateID = myInmateBook
        con.MemoTxt = Replace(txtMEMO.Text, vbCrLf, "<br />")
        con.SaveChangesInsert()


        loadgrid(myInmateBook)
        Panel2.Visible = False
        txtMEMO.Text = ""

    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Panel2.Visible = False
        txtMEMO.Text = ""
        txtMemoExpire.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
    End Sub


    Protected Sub SelectCaseID(ByVal sender As Object, ByVal e As CommandEventArgs)
        'This function is used to pass a variable if the link is just clicked on in a repeater control.
        hdnRowID.Text = e.CommandArgument


        Dim con As New tbl_wrk_inmate_memo(e.CommandArgument)
        txtMemoExpire2.Text = JNTS.FormatDate(con.MemoExpireDt, "mm/dd/yyyy")

        Panel3.Visible = True


    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim con As New tbl_wrk_inmate_memo(hdnRowID.Text)
        con.MemoExpireDt = txtMemoExpire2.Text
        con.SaveChangesUpdate()
        Panel3.Visible = False
        txtMemoExpire2.Text = ""

        loadgrid(hdnBookNbr.Text)
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Panel3.Visible = False
        txtMemoExpire2.Text = ""
    End Sub
End Class
