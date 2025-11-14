
Partial Class Reports_InmateInfo
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Inmateid As String = JNTS.URL("inmateid")

            InmateName1.myInmateBook = Inmateid
            WrkRelPrd1.myInmateBook = Inmateid
            ' PaySchedule1.mypayschedID = UrlID
            PaySchedule1.myInmateBook = Inmateid
            Sentence3.myInmateBook = Inmateid
            Charges2.myInmateBook = Inmateid
            Transactions1.InmateID = Inmateid
            Memos2.myInmateBook = Inmateid

            Dim con As New tbl_wrk_inmate(Inmateid)
            Sentence3.InmateArNo = "Arrest No: " & con.Book_No
            Charges2.InmateArNo = "Arrest No: " & con.Book_No
            Memos2.InmateArNo = "Arrest No: " & con.Book_No
            PaySchedule1.InmateArNo = "Arrest No: " & con.Book_No
            WrkRelPrd1.InmateArNo = "Arrest No: " & con.Book_No

            Dim InmateName As String = con.LastName & ", " & con.FirstName
            WrkRelPrd1.InmateName = InmateName
            PaySchedule1.InmateName = InmateName
            Memos2.InmateName = InmateName
            Sentence3.InmateName = InmateName
            Charges2.InmateName = InmateName
            Transactions1.InmateName = InmateName


        End If
    End Sub
End Class
