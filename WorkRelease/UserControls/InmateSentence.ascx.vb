
Partial Class UserControls_InmateSentence
    Inherits System.Web.UI.UserControl
    Public Event IWasSaved()
    Dim DBID As String = "0"
    '  Dim DB As New DB_Work

    Public Property myInmateBook() As String
        Get
            Return hdnBookNbr.Text
        End Get
        Set(ByVal value As String)
            hdnBookNbr.Text = value
            Dim nvc As New NameValueCollection
            nvc.Add("@InmateID", value)
            Dim dt As DataTable = JNTS.QueryDataTable("select * from vwInmate_Sentence where Inmateid = @InmateID order by inmateid,SortDate desc, minreldate desc,maxreldate desc", "db.dsn", nvc)

            GridView1.DataSource = dt
            GridView1.DataBind()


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


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Panel1hdnValues.Visible = False

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblGrid2Label.Text = WrkRelFunctions.SentenceAdd(hdnBookNbr.Text) & " records were found in Ileads."


        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", hdnBookNbr.Text)
        Dim dt As DataTable = JNTS.QueryDataTable("select * from vwInmate_Sentence where Inmateid = @InmateID order by inmateid,SortDate desc, minreldate desc,maxreldate desc", "db.dsn", nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()

        ' lblGrid2Label.Text = "Sentence values were updated."
    End Sub
End Class
