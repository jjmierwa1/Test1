
Partial Class Inmate
    Inherits System.Web.UI.Page
    '  Dim DB As New DB_Work

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Search As String = "Y"
            Dim UrlID As String = "0"
            Dim WrID As String = "0"
            Dim UrlSearch As String = "Not"
            Dim InmateID As String = "0"
            Try
                UrlID = JNTS.URL("rowid")
                UrlSearch = JNTS.URL("Payschedule")
            Catch ex As Exception

            End Try

            If LCase(UrlSearch) = "yes" Then
                Dim nvc As New NameValueCollection
                nvc.Add("@URLID", UrlID)
                InmateID = JNTS.QuerySelectValue("select Inmateid from wrk_inmate_paysched where SchdID = @URLID", "db.dsn", nvc)


                InmateName1.myInmateBook = InmateID
                WrkRelPrd1.myInmateBook = InmateID
                PaySchedule1.mypayschedID = UrlID
                PaySchedule1.myInmateBook = InmateID
                Sentence3.myInmateBook = InmateID
                Charges2.myInmateBook = InmateID
                Transactions1.InmateID = InmateID


                ' Dim con As wrk_Inmate = DB.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = InmateID)
                Dim con As New tbl_wrk_inmate(InmateID)
                If con Is Nothing Then
                    Sentence3.InmateArNo = "Arrest No: New"
                    Charges2.InmateArNo = "Arrest No: New"
                    Memos2.InmateArNo = "Arrest No: New"
                    PaySchedule1.InmateArNo = "Arrest No: New"
                    WrkRelPrd1.InmateArNo = "Arrest No: New"

                Else
                    Sentence3.InmateArNo = "Arrest No: " & con.Book_No
                    Charges2.InmateArNo = "Arrest No: " & con.Book_No
                    Memos2.InmateArNo = "Arrest No: " & con.Book_No
                    PaySchedule1.InmateArNo = "Arrest No: " & con.Book_No
                    WrkRelPrd1.InmateArNo = "Arrest No: " & con.Book_No
                End If

                Memos2.myInmateBook = InmateID

                TabPanel1.Visible = True
                TabPanel2.Visible = True
                TabPanel3.Visible = True

                PanelsOff()
                Panel3EditRecord.Visible = True

                TabContainer1.ActiveTabIndex = 2


            Else
                Label1.Text = "(ar number,First or Last name)"
                Label1.CssClass = "NoteCommentsMaroon"

                PanelsOff()
                Panel1Search.Visible = True
            End If

            txtBookNbr.Focus()

        End If
    End Sub

    Sub PanelsOff()
        Panel1Search.Visible = False
        Panel2DisplayGrid.Visible = False
        Panel3EditRecord.Visible = False
        Panel1hdnValues.Visible = False
        'Panel1SearchIleads.Visible = False
        'Panel1IleadSearch.Visible = False
        'Panel1IleadsResult.Visible = False
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtBookNbr.Text & "%")
        Dim dt As DataTable = JNTS.QueryDataTable("select * from vwInmate_Hdr where Book_no like @Search or LastName like @Search or FirstName like @Search", "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        PanelsOff()
        Panel1Search.Visible = True
        Panel2DisplayGrid.Visible = True




    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        InmateName1.myInmateBook = "0"
        WrkRelPrd1.myInmateBook = "0"
        PaySchedule1.myInmateBook = "0"
        Memos2.myInmateBook = "0"
        Sentence3.myInmateBook = "0"
        Charges2.myInmateBook = "0"
        Transactions1.InmateID = "0"

        Sentence3.InmateArNo = "Arrest No: New"
        Charges2.InmateArNo = "Arrest No: New"
        Memos2.InmateArNo = "Arrest No: New"
        PaySchedule1.InmateArNo = "Arrest No: New"
        WrkRelPrd1.InmateArNo = "Arrest No: New"

        TabPanel1.Visible = False
        TabPanel2.Visible = False
        TabPanel3.Visible = False
        TabPanel4.Visible = False
        TabPanel5.Visible = False
        TabPanel6.Visible = False

        PanelsOff()
        Panel3EditRecord.Visible = True

        lblHdrInfo.Text = "Inmate Maintenance"
        txtBookNbr.Focus()

    End Sub

    Protected Sub UCEventHandler22() Handles InmateName1.IWasFound
        Dim bookNo As String = InmateName1.myInmateBook
        ' Dim con As wrk_Inmate = DB.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = bookNo)
        Dim con As New tbl_wrk_inmate(bookNo)

        Dim InmateName As String = con.LastName & ", " & con.FirstName
        hdnInmateName.Text = InmateName

        InmateName1.myInmateBook = bookNo
        WrkRelPrd1.myInmateBook = bookNo
        WrkRelPrd1.InmateName = InmateName

        PaySchedule1.myInmateBook = bookNo
        PaySchedule1.InmateName = InmateName

        Memos2.myInmateBook = bookNo
        Memos2.InmateName = InmateName

        Sentence3.myInmateBook = bookNo
        Sentence3.InmateName = InmateName

        Charges2.myInmateBook = bookNo
        Charges2.InmateName = InmateName

        Transactions1.InmateID = bookNo
        Transactions1.InmateName = InmateName


        If con Is Nothing Then
            Sentence3.InmateArNo = "Arrest No: New"
            Charges2.InmateArNo = "Arrest No: New"
            Memos2.InmateArNo = "Arrest No: New"
            PaySchedule1.InmateArNo = "Arrest No: New"
            WrkRelPrd1.InmateArNo = "Arrest No: New"

            WrkRelPrd1.InmateName = ""
            PaySchedule1.InmateName = ""
            Memos2.InmateName = ""
            Charges2.InmateName = ""
            Sentence3.InmateName = ""
        Else
            Sentence3.InmateArNo = "Arrest No: " & con.Book_No
            Charges2.InmateArNo = "Arrest No: " & con.Book_No
            Memos2.InmateArNo = "Arrest No: " & con.Book_No
            PaySchedule1.InmateArNo = "Arrest No: " & con.Book_No
            WrkRelPrd1.InmateArNo = "Arrest No: " & con.Book_No


            WrkRelPrd1.InmateName = InmateName
            PaySchedule1.InmateName = InmateName
            Memos2.InmateName = InmateName
            Charges2.InmateName = InmateName
            Sentence3.InmateName = InmateName


        End If

        TabPanel1.Visible = True
        TabPanel2.Visible = True
        TabPanel3.Visible = True

        PanelsOff()
        Panel3EditRecord.Visible = True

        TabContainer1.ActiveTabIndex = 0
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim bookNo As String = GridView1.SelectedValue
        ' Dim con As wrk_Inmate = DB.wrk_Inmate.FirstOrDefault(Function(m) m.InmateID = bookNo)
        Dim con As New tbl_wrk_inmate(bookNo)


        '//////////////////////////////////////////////////////////////////////
        '////////////////////////////////////////////////////////////////////
        'This logic populates the work release period with schedule amounts based on transactions in the database.
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateiD", bookNo)
        Dim sql As String = "select wrid from wrk_inmate_wr where WR_Began = (select MAX(wr_began) from wrk_inmate_wr where InmateID = @InmateiD)  and InmateId = @InmateiD"
        Dim wrid As String = "0"
        wrid = JNTS.QuerySelectValue(sql, "db.dsn", nvc)
        If wrid <> "" Or wrid <> "0" Then
            WrkRelFunctions.BalanceTransPayCode(bookNo, wrid)
        End If
        '//////////////////////////////////////////////////////////////////////
        '////////////////////////////////////////////////////////////////////


        Dim InmateName As String = con.LastName & ", " & con.FirstName
        hdnInmateName.Text = InmateName

        InmateName1.myInmateBook = bookNo
        WrkRelPrd1.myInmateBook = bookNo
        WrkRelPrd1.InmateName = InmateName

        PaySchedule1.myInmateBook = bookNo
        PaySchedule1.InmateName = InmateName

        Memos2.myInmateBook = bookNo
        Memos2.InmateName = InmateName

        Sentence3.myInmateBook = bookNo
        Sentence3.InmateName = InmateName

        Charges2.myInmateBook = bookNo
        Charges2.InmateName = InmateName

        Transactions1.InmateID = bookNo
        Transactions1.InmateName = InmateName


        If con Is Nothing Then
            Sentence3.InmateArNo = "Arrest No: New"
            Charges2.InmateArNo = "Arrest No: New"
            Memos2.InmateArNo = "Arrest No: New"
            PaySchedule1.InmateArNo = "Arrest No: New"
            WrkRelPrd1.InmateArNo = "Arrest No: New"

            WrkRelPrd1.InmateName = ""
            PaySchedule1.InmateName = ""
            Memos2.InmateName = ""
            Charges2.InmateName = ""
            Sentence3.InmateName = ""
        Else
            Sentence3.InmateArNo = "Arrest No: " & con.Book_No
            Charges2.InmateArNo = "Arrest No: " & con.Book_No
            Memos2.InmateArNo = "Arrest No: " & con.Book_No
            PaySchedule1.InmateArNo = "Arrest No: " & con.Book_No
            WrkRelPrd1.InmateArNo = "Arrest No: " & con.Book_No


            WrkRelPrd1.InmateName = InmateName
            PaySchedule1.InmateName = InmateName
            Memos2.InmateName = InmateName
            Charges2.InmateName = InmateName
            Sentence3.InmateName = InmateName


        End If

        TabPanel1.Visible = True
        TabPanel2.Visible = True
        TabPanel3.Visible = True

        PanelsOff()
        Panel3EditRecord.Visible = True

        TabContainer1.ActiveTabIndex = 0

    End Sub

    Protected Sub UCEventHandler2() Handles InmateName1.IWasSaved
        TabPanel1.Visible = True
        TabPanel2.Visible = True
        TabPanel3.Visible = True



        WrkRelPrd1.myInmateBook = InmateName1.myInmateBook
        PaySchedule1.myInmateBook = InmateName1.myInmateBook
        Memos2.myInmateBook = InmateName1.myInmateBook
        Sentence3.myInmateBook = InmateName1.myInmateBook
        Charges2.myInmateBook = InmateName1.myInmateBook
        Transactions1.InmateID = InmateName1.myInmateBook

        WrkRelPrd1.InmateName = InmateName1.myInmateName
        PaySchedule1.InmateName = InmateName1.myInmateName
        Memos2.InmateName = InmateName1.myInmateName
        Charges2.InmateName = InmateName1.myInmateName
        Sentence3.InmateName = InmateName1.myInmateName
    End Sub

    Protected Sub UCEventHandler3() Handles WrkRelPrd1.IWasSaved
        'TabPanel1.Visible = True
        'TabPanel2.Visible = True
        'TabPanel3.Visible = True



        'WrkRelPrd1.myInmateBook = InmateName1.myInmateBook
        PaySchedule1.myInmateBook = InmateName1.myInmateBook
        'Memos2.myInmateBook = InmateName1.myInmateBook
        'Sentence3.myInmateBook = InmateName1.myInmateBook
        'Charges2.myInmateBook = InmateName1.myInmateBook
        'Transactions1.InmateID = InmateName1.myInmateBook

        'WrkRelPrd1.InmateName = InmateName1.myInmateName
        PaySchedule1.InmateName = InmateName1.myInmateName
        'Memos2.InmateName = InmateName1.myInmateName
        'Charges2.InmateName = InmateName1.myInmateName
        'Sentence3.InmateName = InmateName1.myInmateName
    End Sub

    Protected Sub UCEventHandler4() Handles WrkRelPrd1.IWasDeleted
        'TabPanel1.Visible = True
        'TabPanel2.Visible = True
        'TabPanel3.Visible = True



        'WrkRelPrd1.myInmateBook = InmateName1.myInmateBook
        PaySchedule1.myInmateBook = InmateName1.myInmateBook
        'Memos2.myInmateBook = InmateName1.myInmateBook
        'Sentence3.myInmateBook = InmateName1.myInmateBook
        'Charges2.myInmateBook = InmateName1.myInmateBook
        'Transactions1.InmateID = InmateName1.myInmateBook

        'WrkRelPrd1.InmateName = InmateName1.myInmateName
        PaySchedule1.InmateName = InmateName1.myInmateName
        'Memos2.InmateName = InmateName1.myInmateName
        'Charges2.InmateName = InmateName1.myInmateName
        'Sentence3.InmateName = InmateName1.myInmateName
    End Sub

    Protected Sub lnkReturnsearch_Click(sender As Object, e As EventArgs) Handles lnkReturnsearch.Click
        PanelsOff()
        Panel1Search.Visible = True
        txtBookNbr.Focus()


        InmateName1.myInmateBook = "0"
        WrkRelPrd1.myInmateBook = "0"
        PaySchedule1.mypayschedID = "0"
        PaySchedule1.myInmateBook = "0"
        Sentence3.myInmateBook = "0"
        Charges2.myInmateBook = "0"
        Transactions1.InmateID = "0"

    End Sub
End Class
