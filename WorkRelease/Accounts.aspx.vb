
Partial Class Accounts
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim acctid As String = "0"
            Try
                acctid = JNTS.URL("accountid")
            Catch ex As Exception

            End Try

            If acctid > "0" Then

                '  Dim db As New DB_Work
                Dim acctdbid As String = acctid
                hdnAcctID.Text = acctid
                'Dim con As wrk_Account = db.wrk_Account.FirstOrDefault(Function(m) m.AcctDBID = acctdbid)
                Dim con As New tbl_wrk_Account(acctdbid)
                txtAcctName.Text = con.AcctName
                txtAcctNbr.Text = con.Acct_ID
                txtAddress1.Text = con.Address1
                txtAddress2.Text = con.Address2
                txtZip.Text = Trim(con.Zip)
                UniversalAccount.Text = con.UniversalAcct
                printacct.Text = con.PrintCk

                ' Dim con2 As sp_ZipCode = db.sp_ZipCode.FirstOrDefault(Function(m) m.ZipCode = con.Zip)
                Dim con2 As New tbl_sp_zipcode("0", con.Zip)
                lblCity.Text = con2.City
                lblState.Text = con2.State

                panelsoff()
                Panel3.Visible = True
                btnAddAcct.Visible = False
                btnUpdate.Visible = True

            Else
                panelsoff()
                Panel1.Visible = True
                txtSearch.Focus()
            End If
           

        End If
    End Sub

    Sub panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel5.Visible = False
        btnUpdate.Visible = False
        btnAddAcct.Visible = True
        Panel1hdnValues.Visible = False
        Label5.Text = "(set to no for contra accounts)"
        Label5.CssClass = "NoteCommentsMaroon"
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        panelsoff()
        Panel3.Visible = True
        defaultvalues()
        lblMessageAcct.Text = ""

        ' Dim db As New DB_Work
        ' Dim con As sp_Xlat = db.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "AccountNumber")
        Dim con As New tbl_sp_xlat("sysdefaults", "AccountNumber")
        txtAcctNbr.Text = con.Value_Text + 1
        con.Value_Text = txtAcctNbr.Text
        Dim xlatid As String = con.XlatDBID
        con.SaveChangesUpdate()


    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtSearch.Text & "%")
        nvc.Add("@Search1", "%" & txtSearch1.Text & "%")
        'nvc.Add("@Search2", "%" & txtSearch2.Text & "%")


        Dim sql As String = "select top 250 * from vwAccount where acctname not in ('') "

        If txtSearch.Text <> "" Then
            sql += " and ACCT_ID like @SEARCH"
        End If

        If txtSearch1.Text <> "" Then
            sql += " and ACCTNAME like @SEARCH1"
        End If

        'If txtSearch2.Text <> "" Then
        '    sql += " and ACCTNAME like @SEARCH2"
        'End If

        sql += " order by Acct_ID"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView3.DataSource = dt
        GridView3.DataBind()

        Panel2.Visible = True
    End Sub


    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        ' Dim db As New DB_Work
        'Dim con34 As sp_ZipCode = db.sp_ZipCode.FirstOrDefault(Function(m) m.ZipCode = txtZip.Text)
        Dim con34 As New tbl_sp_zipcode("0", txtZip.Text)

        If con34 Is Nothing Then
            Panel3.Visible = True
            Panel5.Visible = True
            'Panel5.Visible = True
            ' GridView1.Visible = False
        Else
            lblState.Text = con34.State
            lblCity.Text = con34.City
            Panel5.Visible = False
            Panel3.Visible = True
        End If


        'Dim nvc As New NameValueCollection
        'nvc.Add("@search", "" & txtZip.Text & "")
        'Dim sql As String = "Select * from sp_ZipCode where ZipCode = @Search"
        'Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        'If dt.Rows.Count = 0 Then
        '    Panel5.Visible = True
        '    'Panel5.Visible = True
        '    GridView1.Visible = False
        'Else
        '    'lblState.Text = con.State
        '    'lblCity.Text = con.City
        '    Panel5.Visible = False

        'End If
        
    End Sub


    Protected Sub btnSearchCity_Click(sender As Object, e As EventArgs) Handles btnSearchCity.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@search", "%" & txtSrchCity.Text & "%")
        Dim sql As String = "Select * from sp_ZipCode where City like @Search or ZipCode like @Search"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        If dt.Rows.Count = 0 Then
            Label3.Text = "No City was found."
            GridView1.Visible = False
        Else
            Label3.Text = ""
            GridView1.Visible = True
        End If


    End Sub

    Protected Sub GridView3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Label3.Text = ""
        GridView1.Visible = False
        Panel5.Visible = False
        Dim serchid As Integer = GridView1.SelectedValue
        txtSrchCity.Text = ""


        ' Dim db As New DB_Work
        'Dim con As sp_ZipCode = db.sp_ZipCode.FirstOrDefault(Function(m) m.ZipID = serchid)
        Dim con As New tbl_sp_zipcode(serchid)
        txtZip.Text = con.ZipCode
        lblCity.Text = con.City
        lblState.Text = con.State


    End Sub

    Protected Sub GridView3_SelectedIndexChanged1(sender As Object, e As EventArgs) Handles GridView3.SelectedIndexChanged
        ' Dim db As New DB_Work
        Dim acctdbid As Integer = GridView3.SelectedValue
        hdnAcctID.Text = GridView3.SelectedValue
        'Dim con As wrk_Account = db.wrk_Account.FirstOrDefault(Function(m) m.AcctDBID = acctdbid)
        Dim con As New tbl_wrk_Account(acctdbid)
        txtAcctName.Text = con.AcctName
        txtAcctNbr.Text = con.Acct_ID
        txtAddress1.Text = con.Address1
        txtAddress2.Text = con.Address2
        txtZip.Text = con.Zip
        UniversalAccount.Text = con.UniversalAcct
        printacct.Text = con.PrintCk

        ' Dim con2 As sp_ZipCode = db.sp_ZipCode.FirstOrDefault(Function(m) m.ZipCode = con.Zip)
        Dim con2 As New tbl_sp_zipcode("", con.Zip)
        lblCity.Text = con2.City
        lblState.Text = con2.State

        panelsoff()
        Panel3.Visible = True
        btnAddAcct.Visible = False
        btnUpdate.Visible = True

    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        '  Dim db As New DB_Work
        'Dim con As wrk_Account = db.wrk_Account.First(Function(m) m.AcctDBID = hdnAcctID.Text)
        Dim con As New tbl_wrk_Account(hdnAcctID.Text)
        con.AcctName = txtAcctName.Text
        con.Address1 = txtAddress1.Text
        con.Address2 = txtAddress2.Text
        con.EffDt = Date.Now
        con.UniversalAcct = UniversalAccount.Text
        con.Zip = txtZip.Text
        con.Acct_ID = txtAcctNbr.Text
        con.PrintCk = printacct.Text
        con.SaveChangesUpdate()

        lblMessageAcct.Text = "Saved!"
        lblMessageAcct.CssClass = "SaveConfirmBlue"
    End Sub

    Protected Sub btnCancelAcct_Click(sender As Object, e As EventArgs) Handles btnCancelAcct.Click
        panelsoff()
        Panel1.Visible = True
        defaultvalues()
        txtSearch.Focus()
    End Sub

    Sub defaultvalues()
        txtAcctName.Text = ""
        txtAcctNbr.Text = ""
        txtAddress1.Text = ""
        txtAddress2.Text = ""
        txtZip.Text = ""
        UniversalAccount.Text = "N"
        printacct.Text = "Y"
        lblCity.Text = ""
        lblState.Text = ""
    End Sub

    Protected Sub lnkCancelReturn_Click(sender As Object, e As EventArgs) Handles lnkCancelReturn.Click
        panelsoff()
        Panel1.Visible = True
        defaultvalues()
        txtSearch.Focus()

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

        ' Dim db As New DB_Work
        'Dim con As New wrk_Account
        Dim con As New tbl_wrk_Account
        con.AcctName = txtAcctName.Text
        con.Address1 = txtAddress1.Text
        con.Address2 = txtAddress2.Text
        con.EffDt = Date.Now
        con.UniversalAcct = UniversalAccount.Text
        con.Zip = txtZip.Text
        con.Acct_ID = txtAcctNbr.Text
        con.PrintCk = printacct.Text

        con.SaveChangesInsert()

        lblMessageAcct.Text = "Account was Added!"
        lblMessageAcct.CssClass = "SaveConfirmBlue"

    End Sub
End Class
