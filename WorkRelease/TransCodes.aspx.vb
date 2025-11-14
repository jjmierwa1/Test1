
Partial Class TransCodes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadgrid()
            panelsoff()
            Panel1.Visible = True

        End If
    End Sub

    Sub panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
    End Sub
    Sub loadgrid()
        Dim sql As String = "select * from vwTransCodes order by TYPE,TranscodeDescr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView2.DataSource = dt
        GridView2.DataBind()

    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        ' Dim db As New DB_Work
        Dim rowid As Integer = GridView2.SelectedValue
        hdnRowID.Text = GridView2.SelectedValue
        'Dim con As vwTransCode = db.vwTransCodes.FirstOrDefault(Function(m) m.xlatDBID = rowid)
        Dim con As New vw_vwTransCodes(rowid)
        TextBox1.Text = con.TransCodeDescr
        TextBox2.Text = con.Trancode
        RadioButtonList1.Text = con.Type

        panelsoff()
        Panel2.Visible = True

        Button1.Visible = False
        Button2.Visible = True
        Button3.Visible = True
        Button4.Visible = True

    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        RadioButtonList1.Text = "E"
        panelsoff()
        Panel2.Visible = True
        Button1.Visible = True
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = True
    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim db As New DB_Work
        Dim con As New tbl_sp_xlat
        con.TranslateName = "TransCodes"
        con.Description = TextBox1.Text
        If RadioButtonList1.Text = "E" Then
            con.Value_Integer = "-1"
        ElseIf RadioButtonList1.Text = "A" Then
            con.Value_Integer = "2"
        Else
            con.Value_Integer = "1"
        End If

        con.Value_Longtext = ""
        con.Value_Number = "0"
        con.Value_Text = TextBox2.Text
        con.Lstupdt = Date.Now
        con.OrderByNbr = "0"
        con.Instance = "1"
        con.SaveChangesInsert()


        loadgrid()
        panelsoff()
        Panel1.Visible = True

    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Dim db As New DB_Work
        'Dim con As sp_Xlat = db.sp_Xlat.First(Function(M) M.XlatDBID = hdnRowID.Text)
        Dim con As New tbl_sp_xlat(hdnRowID.Text)
        con.Description = TextBox1.Text
        If RadioButtonList1.Text = "E" Then
            con.Value_Integer = "-1"
        ElseIf RadioButtonList1.Text = "A" Then
            con.Value_Integer = "2"
        Else
            con.Value_Integer = "1"
        End If

        con.Value_Text = TextBox2.Text
        con.Lstupdt = Date.Now
        con.SaveChangesUpdate()

        loadgrid()
        panelsoff()
        Panel1.Visible = True
    End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        JNTS.QueryExec("Delete from sp_xlat where xlatdbid = " & hdnRowID.Text, "db.dsn")
        loadgrid()
        panelsoff()
        Panel1.Visible = True

    End Sub

    Protected Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        loadgrid()
        panelsoff()
        Panel1.Visible = True
    End Sub
End Class
