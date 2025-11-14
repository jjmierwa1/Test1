
Partial Class UserControls_WrkRelPrd
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Public Event IWasDeleted()
    Dim DBID As String = "0"
    ' Dim DB As New DB_Work

    Public Property myInmateBook() As String
        Get
            Return hdnBookNbr.Text
        End Get
        Set(ByVal value As String)
            hdnBookNbr.Text = value

            loadgrid(value)

            If value = 0 Then
                defaultvalues()
                PanelsOff()
                Panel1.Visible = True
            End If

            HyperLink1.NavigateUrl = "javascript:_OpenMemo('Reports/WrkRelAudit.aspx?inmateid=" & value & "')"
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
            Return Label2.Text
        End Get
        Set(ByVal value As String)
            Label2.Text = "Name: " & value
        End Set
    End Property

    Sub loadgrid(ByVal BookNbr As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@BookNbr", BookNbr)
        Dim dt As DataTable = JNTS.QueryDataTable("select * from vwInmate_WR Where InmateId = @BookNbr  order by WrkRelBegan Desc", "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        For Each x As DataRow In dt.Rows
            hdnWrType.Text = x("WrType")
        Next

        hdnBookNbr.Text = BookNbr

    End Sub
    Sub PanelsOff()
        Panel1hdnValues.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            txtFrequecy.DataSource = SysFunctions.PayFrequency
            txtFrequecy.DataBind()

            txtProcessingDay.DataSource = SysFunctions.DayOfWeek
            txtProcessingDay.DataBind()


            defaultvalues()
            PanelsOff()
            Panel1.Visible = True

        End If
    End Sub
    Sub defaultvalues()
        txtCkDate.Text = ""
        txtLstChkDt.Text = ""
        txtWrEnd.Text = ""
        TextBox1.Text = ""
        hdnBookNbr.Text = "0"
        hdnRowID.Text = "0"
        txtHrlRate.Text = "0"
        txtNbrHours.Text = "0"
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        lblMessage.Text = ""
        lblMessage.Visible = True
        lblMessage.CssClass = "SaveConfirmMaroon"
        txtCkDate.CssClass = "resetHighlightInputBox"
        txtLstChkDt.CssClass = "resetHighlightInputBox"
        TextBox1.CssClass = "resetHighlightInputBox"
        txtWrEnd.CssClass = "resetHighlightInputBox"

        If IsDate(txtCkDate.Text) = False Then
            lblMessage.Text = "A valid first check date is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtCkDate.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If IsDate(txtLstChkDt.Text) = False Then
            'lblMessage.Text = "A valid last check date is required."
            'lblMessage.CssClass = "SaveConfirmMaroon"
            'txtLstChkDt.CssClass = "errorHighlightInputBox"
            'Exit Sub

            txtLstChkDt.Text = txtCkDate.Text
        End If

        If IsDate(TextBox1.Text) = False Then
            lblMessage.Text = "A valid date that work release began is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            TextBox1.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If IsDate(txtWrEnd.Text) = False Then
            lblMessage.Text = "A valid end date for work release is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtWrEnd.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        ' Dim db As New DB_Work
        Dim con As New tbl_wrk_Inmate_WR
        con.CkRunfirst = JNTS.FormatDate(txtCkDate.Text, "mm/dd/yyyy")
        con.CkRunLast = JNTS.FormatDate(txtLstChkDt.Text, "mm/dd/yyyy")
        con.EffDate = Date.Now
        con.PayFreq = txtFrequecy.Text
        con.WR_Began = JNTS.FormatDate(TextBox1.Text, "mm/dd/yyyy")
        con.WR_End = JNTS.FormatDate(txtWrEnd.Text, "mm/dd/yyyy")
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.InmateId = hdnBookNbr.Text

        con.CkRunDt = txtProcessingDay.Text
        con.HrlyRate = txtHrlRate.Text
        con.StdHrs = txtNbrHours.Text
        con.LstDayWrkRel = txtLstDay.Text
        Dim wrid As String = con.SaveChangesInsert()

        'db.wrk_Inmate_WR.AddObject(con)
        'db.SaveChanges()





        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        'Add default transaction codes for intmate period.

        Dim y As New SystemRates

        Dim con2 As New tbl_wrk_Inmate_PaySched
        con2.AcctID = "7182"
        con2.CalendarID = "0"
        con2.Comments = ""
        con2.CourtID = ""
        con2.EffDate = Date.Now
        con2.InmateID = hdnBookNbr.Text
        con2.PrdEnd = JNTS.FormatDate(txtWrEnd.Text, "mm/dd/yyyy")
        con2.PrdStart = JNTS.FormatDate(TextBox1.Text, "mm/dd/yyyy")
        ' con.SchdID = 999
        con2.Sequence = "15"
        con2.TotalAmount = "99999"
        If hdnWrType.Text = "H" Then
            con2.PrdAmount = y.HomeDetention
            con2.TransCode = "HD"
        Else
            con2.PrdAmount = y.RoomBoard
            con2.TransCode = "RB"
        End If

        con2.Updtby = JNTS.CookieGetValue("WrkLogID")
        con2.WRID = wrid
        con2.SaveChangesInsert()


        Dim con3 As New tbl_wrk_Inmate_PaySched
        con3.AcctID = "7182"
        con3.CalendarID = "0"
        con3.Comments = ""
        con3.CourtID = ""
        con3.EffDate = Date.Now
        con3.InmateID = hdnBookNbr.Text
        con3.PrdAmount = y.StartupKit
        con3.PrdEnd = JNTS.FormatDate(txtWrEnd.Text, "mm/dd/yyyy")
        con3.PrdStart = JNTS.FormatDate(TextBox1.Text, "mm/dd/yyyy")
        ' con.SchdID = 999
        con3.Sequence = "10"
        con3.TotalAmount = y.StartupKit
        con3.TransCode = "SK"
        con3.Updtby = JNTS.CookieGetValue("WrkLogID")
        con3.WRID = wrid
        con3.SaveChangesInsert()


        Dim con4 As New tbl_wrk_Inmate_PaySched
        con4.AcctID = "8825"
        con4.CalendarID = "0"
        con4.Comments = ""
        con4.CourtID = ""
        con4.EffDate = Date.Now
        con4.InmateID = hdnBookNbr.Text
        con4.PrdAmount = y.SecurityDeposit
        con4.PrdEnd = JNTS.FormatDate(txtWrEnd.Text, "mm/dd/yyyy")
        con4.PrdStart = JNTS.FormatDate(TextBox1.Text, "mm/dd/yyyy")
        ' con.SchdID = 999
        con4.Sequence = "5"
        con4.TotalAmount = y.SecurityDeposit
        con4.TransCode = "SD"
        con4.Updtby = JNTS.CookieGetValue("WrkLogID")
        con4.WRID = wrid
        con4.SaveChangesInsert()

        Dim AcctID As String = "0"
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateiD", hdnBookNbr.Text)
        AcctID = JNTS.QuerySelectValue("select AcctDBID from wrk_Account where Acct_ID = (Select Book_no from wrk_inmate where inmateid = @InmateiD)", "db.dsn", nvc)

        If AcctID > 0 Then
            Dim con5 As New tbl_wrk_Inmate_PaySched
            con5.AcctID = AcctID
            con5.CalendarID = "0"
            con5.Comments = ""
            con5.CourtID = ""
            con5.EffDate = Date.Now
            con5.InmateID = hdnBookNbr.Text
            con5.PrdAmount = "0"
            con5.PrdEnd = JNTS.FormatDate(txtWrEnd.Text, "mm/dd/yyyy")
            con5.PrdStart = JNTS.FormatDate(TextBox1.Text, "mm/dd/yyyy")
            ' con.SchdID = 999
            con5.Sequence = "999"
            con5.TotalAmount = "99999"
            con5.TransCode = "BA"
            con5.Updtby = JNTS.CookieGetValue("WrkLogID")
            con5.WRID = wrid
            con5.SaveChangesInsert()
        End If
       

        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////




        RaiseEvent IWasSaved()


        loadgrid(hdnBookNbr.Text)

        PanelsOff()
        Panel1.Visible = True
        defaultvalues()


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Panel1.Visible = False
        Panel2.Visible = True
        btnAdd.Visible = True
        btnUpdate.Visible = False
        btnCancel.Visible = True


    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

        Dim WRID As Integer = GridView1.SelectedValue
        ' Dim con As wrk_Inmate_WR = db.wrk_Inmate_WR.FirstOrDefault(Function(m) m.WRID = WRID)
        Dim con As New tbl_wrk_Inmate_WR(WRID)
        txtFrequecy.Text = con.PayFreq

        txtCkDate.Text = JNTS.FormatDate(con.CkRunfirst, "mm/dd/yyyy")
        txtLstChkDt.Text = JNTS.FormatDate(con.CkRunLast, "mm/dd/yyyy")
        txtFrequecy.Text = con.PayFreq
        TextBox1.Text = JNTS.FormatDate(con.WR_Began, "mm/dd/yyyy")
        txtWrEnd.Text = JNTS.FormatDate(con.WR_End, "mm/dd/yyyy")
        hdnBookNbr.Text = con.InmateId
        hdnRowID.Text = con.WRID
        hdnWrEnd.Text = JNTS.FormatDate(con.WR_End, "mm/dd/yyyy")
        txtProcessingDay.Text = con.CkRunDt
        txtHrlRate.Text = con.HrlyRate
        txtNbrHours.Text = con.StdHrs
        txtLstDay.Text = con.LstDayWrkRel
        'Label2.Text = con.PayFreq

        hdnFirstCk.Text = con.CkRunfirst
        hdnLastCk.Text = con.CkRunLast
        hdnPayFreq.Text = con.PayFreq
        hdnWrkBegan.Text = con.WR_Began
        hdnWrEnd.Text = con.WR_End
        hdnCkRun.Text = con.CkRunDt
        'con.SaveChangesUpdate()

       
        Panel1.Visible = False
        Panel2.Visible = True
        btnAdd.Visible = False
        btnUpdate.Visible = True
        btnCancel.Visible = True
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        lblMessage.Text = ""
        lblMessage.Visible = True
        lblMessage.CssClass = "SaveConfirmMaroon"
        txtCkDate.CssClass = "resetHighlightInputBox"
        txtLstChkDt.CssClass = "resetHighlightInputBox"
        TextBox1.CssClass = "resetHighlightInputBox"
        txtWrEnd.CssClass = "resetHighlightInputBox"

        If IsDate(txtCkDate.Text) = False Then
            lblMessage.Text = "A valid first check date is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtCkDate.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If IsDate(txtLstChkDt.Text) = False Then
            lblMessage.Text = "A valid last check date is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtLstChkDt.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If IsDate(TextBox1.Text) = False Then
            lblMessage.Text = "A valid date that work release began is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            TextBox1.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If IsDate(txtWrEnd.Text) = False Then
            lblMessage.Text = "A valid end date for work release is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtWrEnd.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        'Removed per Claudia on 4/16/2015
        'If JNTS.FormatDate(txtWrEnd.Text, "yyyymmdd") < JNTS.FormatDate(txtLstChkDt.Text, "yyyymmdd") Then
        '    lblMessage.Text = "The last check date is after the release date has expired."
        '    lblMessage.CssClass = "SaveConfirmMaroon"
        '    txtWrEnd.CssClass = "errorHighlightInputBox"
        '    Exit Sub
        'End If

        'Dim db As New DB_Work
        Dim WRID As Integer = hdnRowID.Text
        ' Dim con As wrk_Inmate_WR = db.wrk_Inmate_WR.First(Function(m) m.WRID = WRID)
        Dim con As New tbl_wrk_Inmate_WR(WRID)
        con.CkRunfirst = txtCkDate.Text
        con.CkRunLast = txtLstChkDt.Text
        con.EffDate = Date.Now
        con.PayFreq = txtFrequecy.Text
        con.WR_Began = TextBox1.Text
        con.WR_End = txtWrEnd.Text
        con.CkRunDt = txtProcessingDay.Text
        con.HrlyRate = txtHrlRate.Text
        con.StdHrs = txtNbrHours.Text
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.CkRunDt = txtProcessingDay.Text
        con.LstDayWrkRel = txtLstDay.Text
        ' db.SaveChanges()
        con.SaveChangesUpdate()

        loadgrid(hdnBookNbr.Text)



        If JNTS.FormatDate(hdnWrEnd.Text, "mm/dd/yyyy") <> JNTS.FormatDate(txtWrEnd.Text, "mm/dd/yyyy") Then
            'Update the ending period on scheduled expenses.
            Dim nvc As New NameValueCollection
            nvc.Add("@PrdAdd", txtWrEnd.Text)
            nvc.Add("@PrdOldDate", hdnWrEnd.Text)
            nvc.Add("@WRID", WRID)
            Dim sql As String = "update wrk_Inmate_PaySched set PrdEnd = @PrdAdd where wrid = @WRID and PrdEnd = @PrdOldDate"
            JNTS.QueryExec(sql, "db.dsn", nvc)
        End If

        Dim temp As String = hdnBookNbr.Text

        If con.CkRunfirst = hdnFirstCk.Text And hdnRowID.Text > 0 Then
        Else
            WrkRelFunctions.wrkAudit("wrk_Inmate_wr", hdnRowID.Text, "FirstCk", hdnFirstCk.Text, con.CkRunfirst)
        End If

        If con.CkRunLast = hdnLastCk.Text And hdnRowID.Text > 0 Then
        Else
            WrkRelFunctions.wrkAudit("wrk_Inmate_wr", hdnRowID.Text, "LastCk", hdnLastCk.Text, con.CkRunLast)
        End If

        If con.PayFreq = hdnPayFreq.Text And hdnRowID.Text > 0 Then
        Else
            WrkRelFunctions.wrkAudit("wrk_Inmate_wr", hdnRowID.Text, "PayFreq", hdnPayFreq.Text, con.PayFreq)
        End If

        If con.WR_Began = hdnWrkBegan.Text And hdnRowID.Text > 0 Then
        Else
            WrkRelFunctions.wrkAudit("wrk_Inmate_wr", hdnRowID.Text, "WrkBegan", hdnWrkBegan.Text, con.WR_Began)
        End If

        If con.WR_End = hdnWrEnd.Text And hdnRowID.Text > 0 Then
        Else
            WrkRelFunctions.wrkAudit("wrk_Inmate_wr", hdnRowID.Text, "WrEnd", hdnWrEnd.Text, con.WR_End)
        End If

        If con.CkRunDt = hdnCkRun.Text And hdnRowID.Text > 0 Then
        Else
            WrkRelFunctions.wrkAudit("wrk_Inmate_wr", hdnRowID.Text, "CkRun", hdnCkRun.Text, con.CkRunDt)
        End If

        RaiseEvent IWasSaved()
        PanelsOff()
        Panel1.Visible = True
        defaultvalues()

        hdnBookNbr.Text = temp
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        PanelsOff()
        Panel1.Visible = True
        defaultvalues()
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@WRID", hdnRowID.Text)

        Dim Sql As String = "Delete From wrk_Inmate_WR where "
        Sql += "WRID = @WRID"

        JNTS.QueryExec(Sql, "db.dsn", nvc)

        Sql = "Delete from [wrk_Inmate_PaySched] where WRID = @WRID"
        JNTS.QueryExec(Sql, "db.dsn", nvc)


        loadgrid(hdnBookNbr.Text)

        Panel1.Visible = True
        Panel2.Visible = False

        RaiseEvent IWasDeleted()

    End Sub
End Class
