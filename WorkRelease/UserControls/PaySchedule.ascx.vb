
Partial Class UserControls_PaySchedule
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
            hdnFlag.Text = "H"
            Button1.Text = "Show All"
            txtTransCode.DataSource = SysFunctions.TransCodeDD
            txtTransCode.DataBind()

            Dim dt As DataTable = SysFunctions.InmateprdDD(value)
            Dim startPrd As String = "0"
            Dim myX As Integer = 0
            For Each x As DataRow In dt.Rows
                myX = myX + 1

                If myX = 1 Then
                    startPrd = x("Wrid")
                End If
            Next

            '  WrkRelFunctions.BalanceTransPayCode(value, startPrd)
            startwrid.Text = startPrd
            DropDownList1.DataSource = dt
            DropDownList1.DataBind()

            txtWorkReleasePrd.DataSource = dt
            txtWorkReleasePrd.DataBind()

            loadgrid(value, startPrd)

            defaultvalues()
            PanelsOff()
            Panel1.Visible = True

            Dim sql As String = "select SecurityDeposit from vwCkFinal_InmateBalance_wNames where InmateID = " & hdnBookNbr.Text
            Dim SecurityDeposit As Decimal = "0"
            SecurityDeposit = JNTS.QuerySelectValue(sql, "db.dsn")
            If IsDBNull(SecurityDeposit) Then
                SecurityDeposit = 9
            End If
            Label5.Text = "Security Deposit Balance: $" & JNTS.FormatDecimal(SecurityDeposit, 2)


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

    Public Property InmateName() As String
        Get
            Return Label6.Text
        End Get
        Set(ByVal value As String)
            Label6.Text = "Name: " & value
        End Set
    End Property

    Public Property mypayschedID() As String
        Get
            Return hdnRowID.Text
        End Get
        Set(ByVal value As String)
            hdnRowID.Text = value

            Dim nvc As New NameValueCollection
            nvc.Add("@schid", value)
            Dim sql As String = ""
            sql += " Insert into wrk_Inmate_PaySched(TransCode,Sequence,AcctID,CourtID,WRID,PrdAmount,TotalAmount,InmateID,PrdEnd,Comments,PrdStart,Updtby,EffDate,CalendarID)"
            sql += " select TransCode,Sequence,AcctID,CourtID,WRID,PrdAmount,TotalAmount,InmateID,PrdEnd,Comments,PrdStart,Updtby,getdate() as EffDate,CalendarID"
            sql += " from wrk_Inmate_PaySched where SchdID = @schid"
            JNTS.QueryExec(sql, "db.dsn", nvc)


        End Set
    End Property

    Sub loadgrid(ByVal BookNbr As String, ByVal WRID As String, Optional ShowAllFlag As String = "N")
        HyperLink1.NavigateUrl = "javascript:_OpenLink('reports/Rpt_PaySchedule.aspx?wrid=" & WRID & "&inmateid=" & BookNbr & "')"

        Dim cutoffdate As DateTime = Date.Now
        Dim nvc As New NameValueCollection
        nvc.Add("@BookNbr", BookNbr)
        nvc.Add("@WRID", WRID)
        nvc.Add("@cutoffdate", cutoffdate)
        Dim sql As String = "Select * from vwPaySchedule_Balances where wrid = @Wrid and InmateID =  @BookNbr"

        If ShowAllFlag = "N" Then
            sql += " and  Prdend >= @cutoffdate"
        Else

        End If
        sql += " order by WRID desc, Sequence"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        'For Each x As DataRow In dt.Rows
        '    Label1.Text = "Book No: " & x("Book_No")
        'Next
    End Sub

    Sub PanelsOff()
        Panel1hdnValues.Visible = False
        hdnAcctID.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Label4.CssClass = "labelCommentBlue"


    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'txtTransCode.DataSource = SysFunctions.TransCodeDD
            'txtTransCode.DataBind()

            'Dim dt As DataTable = SysFunctions.InmateprdDD(myInmateBook)
            'Dim startPrd As String = "0"
            'Dim myX As Integer = 0
            'For Each x As DataRow In dt.Rows
            '    myX = myX + 1

            '    If myX = 1 Then
            '        startPrd = x("Wrid")
            '    End If
            'Next

            'DropDownList1.DataSource = dt
            'DropDownList1.DataBind()

            'txtWorkReleasePrd.DataSource = dt
            'txtWorkReleasePrd.DataBind()

            loadgrid(myInmateBook, startwrid.Text)

            defaultvalues()
            PanelsOff()
            Panel1.Visible = True


        End If
    End Sub
    Sub defaultvalues()
        txtAcctName.Text = ""
        txtAcctNbr.Text = ""
        txtAddress1.Text = ""
        txtAddress2.Text = ""
        txtPayAmt.Text = "0"
        txtPaySeq.Text = "0"
        txtSearch.Text = ""
        txtTotalAmt.Text = "99999.00"
        txtTransCode.Text = ""
        txtCaseNbr.Text = ""
        ' txtWorkReleasePrd.Text = ""
        txtZip.Text = ""
        hdnAcctID.Text = ""
        'lblCity.Text = ""
        'lblState.Text = ""
        UniversalAccount.Text = "N"
        btnUpdateAcct.Visible = False


    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtSearch.Text & "%")
        nvc.Add("@Search1", "%" & txtSearch1.Text & "%")
        nvc.Add("@Search2", "%" & txtSearch2.Text & "%")


        Dim sql As String = "select top 500 * from vwAccount where acctname not in ('') "

        If txtSearch.Text <> "" Then
            sql += " and ACCT_ID like @SEARCH"
        End If

        If txtSearch1.Text <> "" Then
            sql += " and ACCTNAME like @SEARCH1"
        End If

        If txtSearch2.Text <> "" Then
            sql += " and ACCTNAME like @SEARCH2"
        End If

        sql += " order by Acct_ID"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView2.DataSource = dt
        GridView2.DataBind()

        If dt.Rows.Count = 0 Then
            Label2.Text = "No records were found."
            GridView2.Visible = False
            Label2.Visible = True
        Else
            GridView2.Visible = True
            Label2.Visible = False
        End If

    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        PanelsOff()
        Panel4.Visible = True

        DefaultTransaction()

        btnUpdateTrans.Visible = False
        btnAddTrans.Visible = True

    End Sub

    Protected Sub txtZip_TextChanged(sender As Object, e As EventArgs) Handles txtZip.TextChanged
        'Dim nvc As New NameValueCollection
        'nvc.Add("@zip", txtZip.Text)

        'Dim dt As DataTable = JNTS.QueryDataTable("select * from sp_ZipCode where ZipCode = @zip", "db.dsn", nvc)
        'For Each x As DataRow In dt.Rows
        '    lblState.Text = x("State")
        '    lblCity.Text = x("City")
        'Next

        ' Dim con As sp_ZipCode = DB.sp_ZipCode.FirstOrDefault(Function(m) m.ZipCode = txtZip.Text)
        Dim con As New tbl_sp_zipcode("0", txtZip.Text)

        If con Is Nothing Then
            lblCity.Text = "Enter Zip Code"
        Else
            lblState.Text = con.State
            lblCity.Text = con.City
        End If

    End Sub

    Protected Sub txtZip_Unload(sender As Object, e As EventArgs) Handles txtZip.Unload
        'Dim nvc As New NameValueCollection
        'nvc.Add("@zip", txtZip.Text)

        'Dim dt As DataTable = JNTS.QueryDataTable("select * from sp_ZipCode where ZipCode = @zip", "db.dsn", nvc)
        'For Each x As DataRow In dt.Rows
        '    lblState.Text = x("State")
        '    lblCity.Text = x("City")
        'Next

        'Dim con As sp_ZipCode = DB.sp_ZipCode.FirstOrDefault(Function(m) m.ZipCode = txtZip.Text)

        'If con Is Nothing Then
        '    lblCity.Text = "Enter Zip Code"
        'Else
        '    lblState.Text = con.State
        '    lblCity.Text = con.City
        'End If


    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        hdnAcctID.Text = GridView2.SelectedValue
        Dim rowid As Integer = Integer.Parse(hdnAcctID.Text)
        ' Dim con As wrk_Account = DB.wrk_Account.First(Function(m) m.AcctDBID = rowid)
        Dim con As New tbl_wrk_Account(rowid)
        lblAcctDescr.Text = con.AcctName
        PanelsOff()
        Panel4.Visible = True

        lblMessage.Text = ""


        'HyperLink1.NavigateUrl = "javascript:_OpenMemo('Accounts.aspx?accountid=" & hdnAcctID.Text & "')"
        'HyperLink1.Text = "Edit Address"


    End Sub

    Protected Sub lnkFindAcct_Click(sender As Object, e As EventArgs) Handles lnkFindAcct.Click
        PanelsOff()
        Panel2.Visible = True
    End Sub

    Protected Sub lnkAddNew_Click(sender As Object, e As EventArgs) Handles lnkAddNew.Click
        PanelsOff()
        Panel3.Visible = True

      

        txtAcctName.Text = ""
        txtAcctNbr.Text = ""
        txtAddress1.Text = ""
        txtAddress2.Text = ""
        txtZip.Text = ""
        lblCity.Text = ""
        lblState.Text = ""
        txtMEMO.Text = ""

        txtAcctNbr.Text = SysFunctions.LstAcctNbr 'Stored in translate and is auto incremented until other plan is found.

    End Sub

    Protected Sub btnAddAcct_Click(sender As Object, e As EventArgs) Handles btnAddAcct.Click
        lblMessageAcct.Text = ""

        If txtAcctName.Text = "" Then
            lblMessageAcct.Text = "A account name is required."
            lblMessageAcct.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If txtAddress1.Text = "" Then
            lblMessageAcct.Text = "A address is required."
            lblMessageAcct.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If txtZip.Text = "" Then
            lblMessageAcct.Text = "A zip code is required."
            lblMessageAcct.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        ' Dim con As New wrk_Account
        Dim con As New tbl_wrk_Account
        con.AcctName = txtAcctName.Text
        con.Address1 = txtAddress1.Text
        con.Address2 = txtAddress2.Text
        con.EffDt = Date.Now
        con.UniversalAcct = UniversalAccount.Text
        con.Zip = txtZip.Text
        con.Acct_ID = txtAcctNbr.Text
        con.PrintCk = "Y"

        hdnAcctID.Text = con.SaveChangesInsert
        lblAcctDescr.Text = txtAcctName.Text

        PanelsOff()
        Panel4.Visible = True

        'HyperLink1.NavigateUrl = "javascript:_OpenMemo('Accounts.aspx?accountid=" & hdnAcctID.Text & "')"
        'HyperLink1.Text = "Edit Address"

    End Sub

    Protected Sub btnAddTrans_Click(sender As Object, e As EventArgs) Handles btnAddTrans.Click
        lblMessage.Text = ""

        If hdnAcctID.Text = "0" Then
            lblMessage.Text = "A account is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If txtTransCode.Text = "" Then
            lblMessage.Text = "A transaction code is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If JNTS.ValidateIsDate(txtPRDstart.Text) = False Then
            txtPRDstart.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        End If

        If JNTS.ValidateIsDate(txtPRDEnd.Text) = False Then
            lblMessage.Text = "The ending date is not valid. Enter a valid date."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Exit Sub
        Else
            If JNTS.FormatDate(txtPRDEnd.Text, "yyyy-mm-dd") < JNTS.FormatDate(txtPRDstart.Text, "yyyy-mm-dd") Then
                lblMessage.Text = "The ending date is before the start date."
                lblMessage.CssClass = "SaveConfirmMaroon"
                Exit Sub
            End If
        End If

        If JNTS.ValidateIsNumeric(txtPaySeq.Text) = False Then
            txtPaySeq.Text = "100"
        End If

        If JNTS.ValidateIsNumeric(txtPayAmt.Text) = False Then
            txtPayAmt.Text = "0"
        End If

        If JNTS.ValidateIsNumeric(txtTotalAmt.Text) = False Then
            txtTotalAmt.Text = "0"
        End If

        ' Dim con As New wrk_Inmate_PaySched
        Dim con As New tbl_wrk_Inmate_PaySched
        con.AcctID = hdnAcctID.Text
        con.CalendarID = "0"
        con.CourtID = "0"
        con.PrdAmount = txtPayAmt.Text
        con.TotalAmount = txtTotalAmt.Text
        con.WRID = txtWorkReleasePrd.Text
        con.Sequence = txtPaySeq.Text
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.EffDate = Date.Now
        con.TransCode = txtTransCode.Text
        con.InmateID = hdnBookNbr.Text
        con.Case_No = txtCaseNbr.Text

        If JNTS.ValidateIsDate(txtPRDstart.Text) = True Then
            Dim startdate As DateTime = txtPRDstart.Text
            con.PrdStart = startdate
        End If

        If JNTS.ValidateIsDate(txtPRDEnd.Text) = True Then
            con.PrdEnd = txtPRDEnd.Text
        End If

        con.Comments = txtMEMO.Text
        con.SaveChangesInsert()

        'DB.wrk_Inmate_PaySched.AddObject(con)
        'DB.SaveChanges()

        loadgrid(myInmateBook, DropDownList1.Text)
        PanelsOff()
        Panel1.Visible = True

        RaiseEvent IWasSaved()


        Dim sql As String = "select top 1 * from vwAccount where 1 = 2"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()
        defaultvalues()

    End Sub

    Protected Sub lnkCancelReturn_Click(sender As Object, e As EventArgs) Handles lnkCancelReturn.Click
        loadgrid(myInmateBook, DropDownList1.Text)
        PanelsOff()
        Panel1.Visible = True

        RaiseEvent IWasSaved()
    End Sub

    Protected Sub btnCancelAcct_Click(sender As Object, e As EventArgs) Handles btnCancelAcct.Click
        loadgrid(myInmateBook, DropDownList1.Text)
        PanelsOff()
        Panel1.Visible = True
    End Sub

    Protected Sub lnkCancel34_Click(sender As Object, e As EventArgs) Handles lnkCancel34.Click
        loadgrid(myInmateBook, DropDownList1.Text)
        PanelsOff()
        Panel1.Visible = True
    End Sub

    Sub DefaultTransaction()
        hdnAcctID.Text = "0"
        lblAcctDescr.Text = ""
        txtPayAmt.Text = ""
        txtTotalAmt.Text = "99999.00"
        'txtWorkReleasePrd.Text = ""
        txtPaySeq.Text = ""
        txtTransCode.Text = ""
        txtMEMO.Text = ""
        txtCaseNbr.Text = ""

        '  Dim con As vwInmate_WR_Current = DB.vwInmate_WR_Current.FirstOrDefault(Function(m) m.InmateId = myInmateBook)
        Dim con As New vw_vwInmate_WR_Current(myInmateBook)
        txtPRDstart.Text = JNTS.FormatDate(con.WR_Began, "mm/dd/yyyy")
        txtPRDEnd.Text = JNTS.FormatDate(con.WR_End, "mm/dd/yyyy")

    End Sub

    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim l As LinkButton = TryCast(e.Row.Controls(0).Controls(0), LinkButton)
            l.Text = DataBinder.Eval(e.Row.DataItem, "Acct_ID").ToString()
        End If
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim RowID As Integer = GridView1.SelectedValue
        hdnRowID.Text = RowID

        'Dim con As wrk_Inmate_PaySched = DB.wrk_Inmate_PaySched.FirstOrDefault(Function(m) m.SchdID = RowID)
        Dim con As New tbl_wrk_Inmate_PaySched(RowID)
        txtTransCode.Text = con.TransCode
        txtPaySeq.Text = con.Sequence
        txtPayAmt.Text = con.PrdAmount
        txtTotalAmt.Text = con.TotalAmount
        txtWorkReleasePrd.Text = con.WRID
        hdnAcctID.Text = con.AcctID
        txtPRDstart.Text = JNTS.FormatDate(con.PrdStart, "mm/dd/yyyy")
        txtPRDEnd.Text = JNTS.FormatDate(con.PrdEnd, "mm/dd/yyyy")
        txtMEMO.Text = con.Comments
        txtCaseNbr.Text = con.Case_No

        ' Dim con2 As wrk_Account = DB.wrk_Account.FirstOrDefault(Function(m) m.AcctDBID = con.AcctID)
        Dim con2 As New tbl_wrk_Account(con.AcctID)
        lblAcctDescr.Text = con2.AcctName


        PanelsOff()
        Panel4.Visible = True

        btnUpdateTrans.Visible = True
        btnAddTrans.Visible = False

        'HyperLink1.NavigateUrl = "javascript:_OpenMemo('Accounts.aspx?accountid=" & hdnAcctID.Text & "')"
        'HyperLink1.Text = "Edit Address"

    End Sub

    Protected Sub btnUpdateTrans_Click(sender As Object, e As EventArgs) Handles btnUpdateTrans.Click
        Dim RowID As Integer = hdnRowID.Text

        lblMessage.Text = ""

        If hdnAcctID.Text = "0" Then
            lblMessage.Text = "A account is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If txtTransCode.Text = "" Then
            lblMessage.Text = "A transaction code is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Exit Sub
        End If

        If JNTS.ValidateIsDate(txtPRDstart.Text) = False Then
            txtPRDstart.Text = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
        End If

        If JNTS.ValidateIsDate(txtPRDEnd.Text) = False Then
            lblMessage.Text = "The ending date is not valid. Enter a valid date."
            lblMessage.CssClass = "SaveConfirmMaroon"
            Exit Sub
        Else
            If JNTS.FormatDate(txtPRDEnd.Text, "yyyy-mm-dd") < JNTS.FormatDate(txtPRDstart.Text, "yyyy-mm-dd") Then
                lblMessage.Text = "The ending date is before the start date."
                lblMessage.CssClass = "SaveConfirmMaroon"
                Exit Sub
            End If
        End If

        If JNTS.ValidateIsNumeric(txtPaySeq.Text) = False Then
            txtPaySeq.Text = "100"
        End If

        If JNTS.ValidateIsNumeric(txtPayAmt.Text) = False Then
            txtPayAmt.Text = "0"
        End If

        If JNTS.ValidateIsNumeric(txtTotalAmt.Text) = False Then
            txtTotalAmt.Text = "0"
        End If


        '  Dim con As wrk_Inmate_PaySched = DB.wrk_Inmate_PaySched.First(Function(m) m.SchdID = RowID)
        Dim con As New tbl_wrk_Inmate_PaySched(RowID)
        con.AcctID = hdnAcctID.Text
        con.CalendarID = "0"
        con.CourtID = "0"
        con.PrdAmount = txtPayAmt.Text
        con.TotalAmount = txtTotalAmt.Text
        con.WRID = txtWorkReleasePrd.Text
        con.Sequence = txtPaySeq.Text
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.EffDate = Date.Now
        con.TransCode = txtTransCode.Text
        con.PrdStart = txtPRDstart.Text
        con.PrdEnd = txtPRDEnd.Text
        con.Comments = txtMEMO.Text
        con.Case_No = txtCaseNbr.Text

        con.SaveChangesUpdate()


        loadgrid(myInmateBook, DropDownList1.Text)
        PanelsOff()
        Panel1.Visible = True

        RaiseEvent IWasSaved()

        Dim sql As String = "select top 1 * from vwAccount where 1 = 2"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()
        defaultvalues()
    End Sub

    Protected Sub lnkreturnacct_Click(sender As Object, e As EventArgs) Handles lnkreturnacct.Click
        PanelsOff()
        Panel4.Visible = True

    End Sub

    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        Panel5.Visible = True
        GridView3.Visible = False
    End Sub


    Protected Sub btnSearchCity_Click(sender As Object, e As EventArgs) Handles btnSearchCity.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@search", "%" & txtSrchCity.Text & "%")
        Dim sql As String = "Select * from sp_ZipCode where City like @Search or ZipCode like @Search"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView3.DataSource = dt
        GridView3.DataBind()

        If dt.Rows.Count = 0 Then
            Label3.Text = "No City was found."
            GridView3.Visible = False
        Else
            Label3.Text = ""
            GridView3.Visible = True
        End If


    End Sub

    Protected Sub GridView3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView3.SelectedIndexChanged
        Label3.Text = ""
        GridView3.Visible = False
        Panel5.Visible = False
        Dim serchid As Integer = GridView3.SelectedValue
        txtSrchCity.Text = ""



        ' Dim con As sp_ZipCode = db.sp_ZipCode.FirstOrDefault(Function(m) m.ZipID = serchid)
        Dim con As New tbl_sp_zipcode(serchid)
        txtZip.Text = con.ZipCode
        lblCity.Text = con.City
        lblState.Text = con.State


    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged

        Button1.Text = "Hide Expired"
        hdnFlag.Text = "S"
        loadgrid(myInmateBook, DropDownList1.Text, "Y")
    End Sub


    Protected Sub GridView2_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView2.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim link = New HyperLink()
            link.Text = "Edit"

            link.NavigateUrl = "javascript:_OpenMemo('Accounts.aspx?accountid=" & e.Row.Cells(7).Text & "')"
            e.Row.Cells(7).Controls.Add(link)

        End If
    End Sub

   
    Protected Sub lnkEditPayAccount_Click(sender As Object, e As EventArgs) Handles lnkEditPayAccount.Click
        PanelsOff()
        Panel3.Visible = True

        'Dim db As New DB_Work
        'Dim con As wrk_Account = db.wrk_Account.FirstOrDefault(Function(m) m.AcctDBID = hdnAcctID.Text)

        Dim con As New tbl_wrk_Account(hdnAcctID.Text)
        txtAcctName.Text = con.AcctName
        txtAcctNbr.Text = con.Acct_ID
        txtAddress1.Text = con.Address1
        txtAddress2.Text = con.Address2
        txtZip.Text = con.Zip

        ' Dim con3 As sp_ZipCode = db.sp_ZipCode.FirstOrDefault(Function(m) m.ZipID = con.Zip)
        Dim con3 As New tbl_sp_zipcode("", con.Zip)
        lblCity.Text = con3.City
        lblState.Text = con3.State

        'lblCity.Text = con.city
        'lblState.Text = ""
        txtMEMO.Text = ""
        UniversalAccount.Text = con.UniversalAcct

        btnUpdateAcct.Visible = True
        btnAddAcct.Visible = False


    End Sub

    Protected Sub btnUpdateAcct_Click(sender As Object, e As EventArgs) Handles btnUpdateAcct.Click
        'Dim db As New DB_Work
        'Dim con As wrk_Account = db.wrk_Account.First(Function(m) m.AcctDBID = hdnAcctID.Text)
        Dim con As New tbl_wrk_Account(hdnAcctID.Text)
        con.AcctName = txtAcctName.Text
        con.Address1 = txtAddress1.Text
        con.Address2 = txtAddress2.Text
        con.EffDt = Date.Now
        con.UniversalAcct = UniversalAccount.Text
        con.Zip = txtZip.Text
        con.Acct_ID = txtAcctNbr.Text
        ' con.PrintCk = printacct.Text
        con.SaveChangesUpdate()

        PanelsOff()
        Panel4.Visible = True


        btnUpdateAcct.Visible = False
        btnAddAcct.Visible = True
        txtAcctName.Text = ""
        txtAcctNbr.Text = ""
        txtAddress1.Text = ""
        txtAddress2.Text = ""
        txtZip.Text = ""
        lblCity.Text = ""
        lblState.Text = ""
        txtMEMO.Text = ""

    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim DeleteText As String = ""
        DeleteText += "The following Scheduled Charge was deleted:<br>"
        DeleteText += "Transcode: " & txtTransCode.Text & "<br>"
        DeleteText += "Start Date: " & txtPRDstart.Text & "<br>"
        DeleteText += "End Date:: " & txtPRDEnd.Text & "<br>"
        DeleteText += "Period Amount: $ " & txtPayAmt.Text & "<br>"
        DeleteText += "Total Amount: $" & txtTotalAmt.Text & "<br>"


        Dim con As New tbl_wrk_inmate_memo
        con.InmateID = myInmateBook
        con.MemoAuthor = JNTS.CookieGetValue("WrkUserName")
        con.MemoDate = Date.Now
        con.MemoExpireDt = Date.Now
        con.MemoTxt = DeleteText
        con.SaveChangesInsert()

        Dim nvc As New NameValueCollection
        nvc.Add("@rowid", hdnRowID.Text)
        Dim sql As String = "Delete from wrk_Inmate_PaySched where SchdID = @rowid"
        JNTS.QueryExec(sql, "db.dsn", nvc)


        loadgrid(myInmateBook, startwrid.Text)

        defaultvalues()
        PanelsOff()
        Panel1.Visible = True




    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If hdnFlag.Text = "S" Then
            hdnFlag.Text = "H" 'S = show H=Hidden
            loadgrid(myInmateBook, startwrid.Text, "N")
            Button1.Text = "Show All"
        Else
            hdnFlag.Text = "S" 'S = show H=Hidden
            loadgrid(myInmateBook, startwrid.Text, "Y")
            Button1.Text = "Hide Expired"
        End If



        defaultvalues()
        PanelsOff()
        Panel1.Visible = True


    End Sub
End Class
