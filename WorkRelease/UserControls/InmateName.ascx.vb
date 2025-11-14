Partial Class UserControls_InmateName
    Inherits System.Web.UI.UserControl

    Public Event IWasSaved()
    Public Event IWasFound()
    Dim DBID As String = "0"

    Public Property myInmateName() As String
        Get
            Return hdnInmateName.Text
        End Get
        Set(value As String)
            hdnInmateName.Text = value
        End Set
    End Property


    Public Property myInmateBook() As String
        Get
            Return hdnBookNbr.Text
        End Get
        Set(ByVal value As String)
            hdnBookNbr.Text = value
            PanelsOff()
            Panel1.Visible = True
            Dim sql As String = "Select Description,Value_Text from sp_xlat where translatename = 'WRType' Order By OrderByNbr"
            Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
            ddWRType.DataSource = Dt
            ddWRType.DataBind()

            If value = "0" Then
                btnAdd.Visible = True
                btnUpdate.Visible = False
                DefaultPanelValues()


                PanelsOff()
                Panel2.Visible = True
                Panel1Search.Visible = True
                txtBookNbr.Text = ""
                txtBookNbr.Focus()

            Else
                btnAdd.Visible = False
                btnUpdate.Visible = True


                Dim con As New vw_vwInmate_Hdr(value)
                ' Dim con As vwInmate_Hdr = db.vwInmate_Hdr.FirstOrDefault(Function(M) M.InmateID = value)
                txtBook.Text = con.Book_No
                txtCell.Text = con.CellPh
                txtDOB.Text = con.DOB
                txtFirst.Text = con.FirstName
                txtLast.Text = con.LastName
                hdnInmateName.Text = con.FirstName & ", " & con.LastName
                txtMiddle.Text = con.Middle
                txtWkrPhone.Text = con.WorkPh
                txtCell.Text = con.CellPh
                txtHomePh.Text = con.HomePh
                txtCity.Text = con.City
                txtState.Text = con.State
                txtZip.Text = con.Zip
                txtStreet.Text = con.Street1
                lblAdddt.Text = con.EffDate
                txtApt.Text = con.AptNbr
                hdnInmateDBID.Text = con.InmateID
                ddWRType.Text = con.WRType

                hdnCity.Text = con.City
                hdnState.Text = con.State
                hdnZip.Text = con.Zip
                hdnStreet1.Text = con.Street1
                hdnstreet2.Text = con.AptNbr
                hdnAddressDBID.Text = con.AddressID
            End If
        End Set
    End Property

    Sub DefaultPanelValues()
        txtBook.Text = ""
        txtCell.Text = ""
        txtDOB.Text = ""
        txtFirst.Text = ""
        txtLast.Text = ""
        txtMiddle.Text = ""
        txtWkrPhone.Text = ""
        txtCell.Text = ""
        txtHomePh.Text = ""
        txtCity.Text = ""
        txtState.Text = "MD"
        txtZip.Text = ""
        txtStreet.Text = ""
        lblAdddt.Text = Date.Now
        txtApt.Text = ""
        hdnInmateDBID.Text = "0"

        hdnCity.Text = ""
        hdnState.Text = ""
        hdnZip.Text = ""
        hdnStreet1.Text = ""
        hdnstreet2.Text = ""

        lblMessage.Text = ""
        lblmessagesrch.Text = "<br>Use this screen to search the ileads system for inmate information.<br>Search using last name or arrest number"
        LinkButton1.Visible = False

    End Sub
    Sub PanelsOff()
        Panel1hdnValues.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False
        Panel2DisplayGrid.Visible = False
        Panel3AddressHistory.Visible = False
        lnkCloseAddress.Visible = False

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            defaultvalues()
            'PanelsOff()




        End If
    End Sub
    Sub defaultvalues()
        txtState.DataSource = SysFunctions.StateList
        txtState.DataBind()


    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        lblMessage.Text = ""
        lblMessage.Visible = True
        lblMessage.CssClass = "SaveConfirmMaroon"
        txtBook.CssClass = "resetHighlightInputBox"
        txtFirst.CssClass = "resetHighlightInputBox"
        txtLast.CssClass = "resetHighlightInputBox"

        If txtBook.Text = "" Then
            lblMessage.Text = "The book number is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtBook.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If txtFirst.Text = "" Then
            lblMessage.Text = "A first name is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtFirst.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If txtLast.Text = "" Then
            lblMessage.Text = "A last name is required."
            lblMessage.CssClass = "SaveConfirmMaroon"
            txtLast.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        Dim nvc As New NameValueCollection
        nvc.Add("@BookNo", txtBook.Text)
        Dim Dt As DataTable = JNTS.QueryDataTable("Select * from wrk_Inmate where Book_No = @BookNo", "db.dsn", nvc)


        If Dt.Rows.Count = 0 Then
            Dim con As New tbl_wrk_Inmate
            ' Dim con As New wrk_Inmate
            con.Book_No = txtBook.Text
            con.CellPh = txtCell.Text
            con.DOB = txtDOB.Text
            con.FirstName = txtFirst.Text
            con.LastName = txtLast.Text
            con.Middle = txtLast.Text
            con.Updtby = JNTS.CookieGetValue("WrkLogID")
            con.WorkPh = txtWkrPhone.Text
            con.WrkExt = ""
            con.Gender = txtGender.Text
            con.HomePh = txtHomePh.Text
            con.EffDate = Date.Now
            con.WRType = ddWRType.Text

            'Add Address information
            Dim InmateID As Integer = con.SaveChangesInsert
            hdnInmateDBID.Text = con.InmateID
            'Not needed. Session("InmateID_Temp") = InmateID

            hdnInmateName.Text = txtLast.Text & ", " & txtFirst.Text

            Dim con2 As New tbl_wrk_Inmate_Address(InmateID)
            con2.AptNbr = txtApt.Text
            con2.City = txtCity.Text
            con2.EffDate = Date.Now
            con2.InmateID = InmateID
            con2.State = txtState.Text
            con2.Street1 = txtStreet.Text
            con.Updtby = JNTS.CookieGetValue("WrkLogID")
            con2.Zip = txtZip.Text
            con2.EffDate = Date.Now
            con2.SaveChangesInsert()
           

            hdnAddressDBID.Text = con2.AddressID
            hdnAddFlag.Text = "Y"

            Dim dt2 As DataTable = JNTS.QueryDataTable("select * from wrk_account where acct_id = @BookNo", "db.dsn", nvc)
            If dt2.Rows.Count = 0 Then
                'Set up the Inmate account.  Payments to inmate are set up at beginning.
                Dim con3 As New tbl_wrk_Account("0")
                con3.Acct_ID = txtBook.Text
                con3.AcctName = JNTS.TitleCase(txtFirst.Text) & " " & Mid(txtMiddle.Text, 1, 1) & " " & JNTS.TitleCase(txtLast.Text)
                con3.Address1 = txtStreet.Text
                con3.Address2 = txtApt.Text
                con3.Zip = txtZip.Text
                con3.EffDt = Date.Now
                con3.UniversalAcct = "N"
                con3.PrintCk = "Y"
                con3.SaveChangesInsert()
               
            End If

            'Add legal charges and Sentence information.
            WrkRelFunctions.ChargesAdd(InmateID)
            WrkRelFunctions.SentenceAdd(InmateID)
            WrkRelFunctions.AddWrkRelPrd(InmateID)


            Dim con4 As New tbl_wrk_inmate_memo
            con4.MemoAuthor = JNTS.CookieGetValue("WrkUserName")
            con4.MemoDate = Date.Now
            con4.MemoExpireDt = JNTS.FormatDate(Date.Now, "mm/dd/yyyy")
            con4.InmateID = myInmateBook
            con4.MemoTxt = "Inmate was added to the work release system."
            con4.SaveChangesInsert()

            myInmateBook() = InmateID
            RaiseEvent IWasSaved()

            btnAdd.Visible = False
            btnUpdate.Visible = True


            lblMessage.Text = "The Inmate has been added."
            lblMessage.CssClass = "SaveConfirmBlue"
        Else
            lblMessage.Text = "The Book Number you are trying to add already exsists.  Please check the number and try again."
            lblMessage.CssClass = "SaveConfirmMaroon"

        End If

    End Sub

   

    Protected Sub lnkButton_Click(sender As Object, e As EventArgs) Handles lnkButton.Click
        PanelsOff()
        Panel2.Visible = True
        Panel1Search.Visible = True
        txtBookNbr.Text = ""
        txtBookNbr.Focus()

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@search", "%" & txtBookNbr.Text & "%")

        Dim deletedate As DateTime = JNTS.DateAdd(Date.Now, "minutes", -60)
        nvc.Add("@CleanDB", deletedate)
        'this is a temp table and does not need to keep historical information.
        JNTS.QueryExec("delete from wrk_xxsearchname where Effdt < @CleanDB", "db.dsn", nvc)

        Dim sql2 As String = "select Inmateid as id,book_no as fcarno,firstname as first,lastname as last,middle,DOB as mybirthday,Gender as sex,HomePH,street1,city,state"
        sql2 += "  from vwInmate_Hdr where Book_No like @search or LastName like @search"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql2, "db.dsn", nvc)

        If dt2.Rows.Count > 0 Then
            lblmessagesrch.Text = "The following inmates are already in the system.<br>Click to open Inmate Record."
            lblMessage.CssClass = "SaveConfirmMaroon"

            Panel2DisplayGrid.Visible = True
            LinkButton1.Visible = True
            hdnInmateFound.Text = "Y"

            GridView1.DataSource = dt2
            GridView1.DataBind()
        Else
            hdnInmateFound.Text = "N"
            LinkButton1.Visible = False

            Dim sql As String = "Select FCARNO,LAST,FIRST,MIDDLE,DOB,convert(varchar(10),dob,101) as myBirthday,rtrim(StreetNbr) + ' ' + Street as Street1"
            sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
            sql += " FROM NMMAIN"
            sql += " where last like @search or FCARNO Like @search"
            sql += " and FCARNO <> ''"
            Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)

            Dim Guid As String = JNTS.RandomKeyGUID(15)
            For Each x As DataRow In dt.Rows
                nvc.Clear()
                nvc.Add("@GUID", Guid)
                nvc.Add("@FcarNo", x("FcarNo"))
                nvc.Add("@First", x("First"))
                nvc.Add("@Last", x("Last"))
                nvc.Add("@Middle", x("Middle"))
                If IsDBNull(x("DOB")) = True Then
                    nvc.Add("@DOB", "01/01/1900")
                Else
                    nvc.Add("@DOB", x("DOB"))
                End If
                If IsDBNull(x("DOB")) = True Then
                    nvc.Add("@myBirthday", "01/01/1900")
                Else
                    nvc.Add("@myBirthday", x("myBirthday"))
                End If


                nvc.Add("@Street1", x("Street1"))
                nvc.Add("@City", x("City"))
                nvc.Add("@State", x("State"))
                nvc.Add("@Zip", x("Zip"))
                nvc.Add("@HomePh", x("HomePh"))
                nvc.Add("@Sex", x("Sex"))
                nvc.Add("@APT_FLR", x("APT_FLR"))


                sql = "Insert into wrk_xxsearchName(GUID,FcarNo,First,Last,Middle,DOB,myBirthday,Street1,City,State,Zip,HomePh,EffDt,AddedBy,Sex,APT_FLR)"
                sql += " values(@GUID,@FcarNo,@First,@Last,@Middle,@DOB,@myBirthday,@Street1,@City,@State,@Zip,@HomePh,getdate(),'',@Sex,@APT_FLR)"

                JNTS.QueryExec(sql, "db.dsn", nvc)

            Next

            nvc.Clear()
            nvc.Add("@GUID", Guid)
            dt = JNTS.QueryDataTable("Select * from wrk_xxsearchName where guid = @guid", "db.dsn", nvc)

            GridView1.DataSource = dt
            GridView1.DataBind()

            If dt.Rows.Count > 0 Then
                Panel2DisplayGrid.Visible = True
                lblmessagesrch.Text = "The following records were found in Ileads.<br>Click select to pull the information into the system."
                LinkButton2.Visible = True
            Else
                lblmessagesrch.Text = "No records were found in Ileads."
                lblMessage.CssClass = "SaveConfirmMaroon"
                LinkButton2.Visible = True
            End If

        End If



    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim RowID As Integer = GridView1.SelectedValue

        If hdnInmateFound.Text = "Y" Then
            '  hdnBookNbr.Text = JNTS.QuerySelectValue("select Book_No from wrk_inmate where InmateID = " & GridView1.SelectedValue, "db.dsn")
            hdnBookNbr.Text = RowID
            RaiseEvent IWasFound()

        Else
            Dim con As New tbl_wrk_xxSearchName(RowID)
            '  Dim con As wrk_xxSearchName = db.wrk_xxSearchName.First(Function(m) m.id = RowID)
            txtApt.Text = con.APT_FLR
            txtBook.Text = con.FcarNo
            txtCell.Text = ""
            txtCity.Text = con.City
            txtDOB.Text = con.DOB
            txtFirst.Text = con.First
            txtGender.Text = con.Sex
            txtHomePh.Text = con.HomePh
            txtLast.Text = con.Last
            txtMiddle.Text = con.Middle
            txtState.Text = con.state
            txtStreet.Text = con.Street1
            txtZip.Text = con.Zip
            lblAdddt.Text = Date.Now


            PanelsOff()
            Panel1.Visible = True
        End If
       

    End Sub

    Protected Sub lnkReturnAddScreen_Click(sender As Object, e As EventArgs) Handles lnkReturnAddScreen.Click
        btnAdd.Visible = True
        btnUpdate.Visible = False
        DefaultPanelValues()

        Panel1.Visible = True
        Panel2.Visible = False
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        'update the header information
        Dim con As New tbl_wrk_Inmate(hdnInmateDBID.Text)
        ' Dim con As wrk_Inmate = db.wrk_Inmate.First(Function(m) m.InmateID = hdnInmateDBID.Text)
        con.Book_No = txtBook.Text
        con.CellPh = txtCell.Text
        con.DOB = txtDOB.Text
        con.FirstName = txtFirst.Text
        con.LastName = txtLast.Text
        con.Middle = txtMiddle.Text
        con.Updtby = JNTS.CookieGetValue("WrkLogID")
        con.WorkPh = txtWkrPhone.Text
        con.WrkExt = ""
        con.HomePh = txtHomePh.Text
        con.EffDate = Date.Now
        con.WRType = ddWRType.Text
        con.SaveChangesUpdate()
        'db.SaveChanges()

        Dim AddressChangesYN As String = "N"
        If LCase(hdnCity.Text) <> LCase(txtCity.Text) Then
            AddressChangesYN = "Y"
        End If
        If LCase(hdnState.Text) <> LCase(txtState.Text) Then
            AddressChangesYN = "Y"
        End If
        If LCase(hdnZip.Text) <> LCase(txtZip.Text) Then
            AddressChangesYN = "Y"
        End If
        If LCase(hdnStreet1.Text) <> LCase(txtStreet.Text) Then
            AddressChangesYN = "Y"
        End If
        If LCase(hdnstreet2.Text) <> LCase(txtApt.Text) Then
            AddressChangesYN = "Y"
        End If

        If hdnAddFlag.Text = "Y" Then
            Dim con2 As New tbl_wrk_Inmate_Address(hdnAddressDBID.Text)
            ' Dim con2 As wrk_Inmate_Address = db.wrk_Inmate_Address.First(Function(m) m.AddressID = hdnAddressDBID.Text)
            con2.AptNbr = txtApt.Text
            con2.City = txtCity.Text
            con2.State = txtState.Text
            con2.Street1 = txtStreet.Text
            con2.Updtby = JNTS.CookieGetValue("WrkLogID")
            con2.Zip = txtZip.Text
            con2.EffDate = Date.Now
            con2.SaveChangesUpdate()
            ' db.SaveChanges()
            hdnAddFlag.Text = "N"
        Else
            If AddressChangesYN = "Y" Then
                Dim con3 As New tbl_wrk_Inmate_Address()
                con3.AptNbr = txtApt.Text
                con3.City = txtCity.Text
                con3.State = txtState.Text
                con3.Street1 = txtStreet.Text
                con3.Updtby = JNTS.CookieGetValue("WrkLogID")
                con3.Zip = txtZip.Text
                con3.InmateID = hdnInmateDBID.Text
                con3.EffDate = Date.Now
                con3.SaveChangesInsert()
            End If

        End If

        Dim nvc As New NameValueCollection
        nvc.Add("@AcctID", txtBook.Text)
        Dim dt2 As DataTable = JNTS.QueryDataTable("select * from wrk_account where acct_id = @AcctID", "db.dsn", nvc)
        If dt2.Rows.Count = 1 Then
            'Set up the Inmate account.  Payments to inmate are set up at beginning.
            Dim con3 As New tbl_wrk_Account("0", txtBook.Text)
            ' Dim con3 As wrk_Account = db.wrk_Account.First(Function(m) m.Acct_ID = txtBook.Text)
            con3.Address1 = txtStreet.Text
            con3.Address2 = txtApt.Text
            con3.Zip = txtZip.Text
            con3.EffDt = Date.Now
            ' con3.UniversalAcct = "N"
            con3.SaveChangesUpdate()
        ElseIf dt2.Rows.Count = 0 Then
            Dim con3 As New tbl_wrk_Account("0")
            con3.Acct_ID = txtBook.Text
            con3.AcctName = JNTS.TitleCase(txtFirst.Text) & " " & Mid(txtMiddle.Text, 1, 1) & " " & JNTS.TitleCase(txtLast.Text)
            con3.Address1 = txtStreet.Text
            con3.Address2 = txtApt.Text
            con3.Zip = txtZip.Text
            con3.EffDt = Date.Now
            con3.UniversalAcct = "N"
            con3.PrintCk = "Y"
            con3.SaveChangesInsert()
        End If

        lblMessage.Text = "Saved!"
        lblMessage.CssClass = "SaveConfirmBlue"

    End Sub

    Protected Sub lnkAddressHist_Click(sender As Object, e As EventArgs) Handles lnkAddressHist.Click
        Panel3AddressHistory.Visible = True
        lnkCloseAddress.Visible = True
        lnkAddressHist.Visible = False

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", hdnInmateDBID.Text)
        Dim Dt As DataTable = JNTS.QueryDataTable("Select * from wrk_Inmate_Address where InmateID = @InmateID order by effdate desc", "db.dsn", nvc)
        GridView2.DataSource = Dt
        GridView2.DataBind()
        lblGrid2Label.Text = "Historical Addresses"
        lblGrid2Label.CssClass = "NavigationTitle"
    End Sub

    Protected Sub lnkCloseAddress_Click(sender As Object, e As EventArgs) Handles lnkCloseAddress.Click
        Panel3AddressHistory.Visible = False
        lnkCloseAddress.Visible = False
        lnkAddressHist.Visible = True


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@search", "%" & txtBookNbr.Text & "%")

        hdnInmateFound.Text = "N"
        LinkButton1.Visible = False

        Dim sql As String = "Select FCARNO,LAST,FIRST,MIDDLE,DOB,convert(varchar(10),dob,101) as myBirthday,rtrim(StreetNbr) + ' ' + Street as Street1"
        sql += " ,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HomePH,Sex"
        sql += " FROM NMMAIN"
        sql += " where last like @search or FCARNO Like @search"
        sql += " and FCARNO <> ''"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "ileads", nvc)

        Dim Guid As String = JNTS.RandomKeyGUID(15)
        For Each x As DataRow In dt.Rows
            nvc.Clear()
            nvc.Add("@GUID", Guid)
            nvc.Add("@FcarNo", x("FcarNo"))
            nvc.Add("@First", x("First"))
            nvc.Add("@Last", x("Last"))
            nvc.Add("@Middle", x("Middle"))
            If IsDBNull(x("DOB")) = True Then
                nvc.Add("@DOB", "01/01/1900")
            Else
                nvc.Add("@DOB", x("DOB"))
            End If
            If IsDBNull(x("DOB")) = True Then
                nvc.Add("@myBirthday", "01/01/1900")
            Else
                nvc.Add("@myBirthday", x("myBirthday"))
            End If


            nvc.Add("@Street1", x("Street1"))
            nvc.Add("@City", x("City"))
            nvc.Add("@State", x("State"))
            nvc.Add("@Zip", x("Zip"))
            nvc.Add("@HomePh", x("HomePh"))
            nvc.Add("@Sex", x("Sex"))
            nvc.Add("@APT_FLR", x("APT_FLR"))


            sql = "Insert into wrk_xxsearchName(GUID,FcarNo,First,Last,Middle,DOB,myBirthday,Street1,City,State,Zip,HomePh,EffDt,AddedBy,Sex,APT_FLR)"
            sql += " values(@GUID,@FcarNo,@First,@Last,@Middle,@DOB,@myBirthday,@Street1,@City,@State,@Zip,@HomePh,getdate(),'',@Sex,@APT_FLR)"

            JNTS.QueryExec(sql, "db.dsn", nvc)

        Next

        nvc.Clear()
        nvc.Add("@GUID", Guid)
        dt = JNTS.QueryDataTable("Select * from wrk_xxsearchName where guid = @guid", "db.dsn", nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()

        If dt.Rows.Count > 0 Then
            Panel2DisplayGrid.Visible = True
        Else
            lblmessagesrch.Text = "No records were found in Ileads."
            lblMessage.CssClass = "SaveConfirmMaroon"
        End If

    End Sub

    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click

        Panel1.Visible = True
        Panel2.Visible = False

    End Sub
End Class
