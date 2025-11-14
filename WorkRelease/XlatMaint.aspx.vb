
Partial Class XlatMaint
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then


            ' Dim db As New DB_Work
            'Dim query = From x In db.sp_Xlat Where x.TranslateName = "Xlatnames" Select x Order By x.OrderByNbr, x.Description

            Dim query As DataTable = JNTS.QueryDataTable("Select * from sp_xlat where Translatename = 'Xlatnames' order by Orderbynbr,Description", "db.dsn")
            GridView1.DataSource = query
            GridView1.DataBind()

            DropDownList1.DataSource = query
            DropDownList1.DataBind()


            DropDownList1.Text = "Xlatnames"
            Panel1.Visible = True
            Panel2.Visible = False
            Panel3.Visible = True
            lblSystemID.Visible = False

        End If
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles DropDownList1.SelectedIndexChanged
       populategrid()
    End Sub


    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        lblSystemID.Text = GridView1.SelectedValue
        buttonDefaults()
        btnDelete.Visible = True
        btnUpdate.Visible = True
        Panel1.Visible = False
        Panel2.Visible = True
        Panel3.Visible = False

        ' Dim db As New DB_Work
        Dim id As Integer = Integer.Parse(lblSystemID.Text)
        'Dim RowToUpdate As sp_Xlat = db.sp_Xlat.First(Function(m) m.XlatDBID = id)

        Dim RowToUpdate As New tbl_sp_xlat(id)
        lblTranslateName.Text = RowToUpdate.TranslateName
        Value_LongText.Text = RowToUpdate.Value_Longtext
        OrderByNbr.Text = RowToUpdate.OrderByNbr
        Value_Integer.Text = RowToUpdate.Value_Integer
        Value_Number.Text = RowToUpdate.Value_Number
        Value_Text.Text = RowToUpdate.Value_Text
        Description.Text = RowToUpdate.Description


    End Sub

    Sub buttonDefaults()
        btnDelete.Visible = False
        btnSave.Visible = False
        btnUpdate.Visible = False
        btncancel.Visible = True
    End Sub





    'Private Function ConvertSortDirectionToSql(ByVal sortDireciton As SortDirection) As String

    '    Dim newSortDirection As String = String.Empty
    '    Select Case sortDireciton
    '        Case SortDirection.Ascending
    '            newSortDirection = "ASC"
    '        Case SortDirection.Descending
    '            newSortDirection = "DESC"
    '    End Select
    '    Return newSortDirection

    'End Function

    'Protected Sub gridView_PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
    '    GridView1.PageIndex = e.NewPageIndex
    '    GridView1.DataBind()

    'End Sub



    'Protected Sub gridView_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs)

    '    Dim dataTable As DataTable = TryCast(GridView1.DataSource, DataTable)

    '    If Not dataTable Is Nothing Then

    '        Dim dataView As DataView = New DataView(dataTable)

    '        dataView.Sort = e.SortExpression & " " & ConvertSortDirectionToSql(e.SortDirection)
    '        GridView1.DataSource = dataView
    '        GridView1.DataBind()

    '    End If

    'End Sub

    Sub resetvalues()
        Description.Text = ""
        Value_Integer.Text = "0"
        Value_Number.Text = "0.00"
        Value_Text.Text = ""
        Value_LongText.Text = ""

    End Sub

    Sub populategrid()
        'Dim db As New DB_Work
        'Dim query = From x In db.sp_Xlat Where x.TranslateName = DropDownList1.Text Select x Order By x.OrderByNbr, x.Description
        Dim dt As DataTable = JNTS.QueryDataTable("Select * from sp_xlat where translatename = '" & DropDownList1.Text & "' Order By Orderbynbr, Description", "db.dsn")

        GridView1.DataSource = dt
        GridView1.DataBind()

    End Sub

    Protected Sub btncancel_Click(sender As Object, e As System.EventArgs) Handles btncancel.Click
        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = True
        resetvalues()

    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As System.EventArgs) Handles btnUpdate.Click
        Value_Integer.CssClass = "resetHighlightInputBox"
        Value_Number.CssClass = "resetHighlightInputBox"
        OrderByNbr.CssClass = "resetHighlightInputBox"

        If JNTS.ValidateIsNumeric(Value_Integer.Text) = False Then
            lblMessage.Text = "<br>Value Integer is not a number."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            Value_Integer.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If JNTS.ValidateIsNumeric(OrderByNbr.Text) = False Then
            lblMessage.Text = "<br>Value Integer is not a number."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            OrderByNbr.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If JNTS.ValidateIsNumeric(Value_Number.Text) = False Then
            lblMessage.Text = "<br>Value Integer is not a number."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            Value_Number.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If


        ' Dim db As New DB_Work
        Dim id As Integer = Integer.Parse(lblSystemID.Text)
        'Dim UpdateRow As sp_Xlat = db.sp_Xlat.First(Function(m) m.XlatDBID = id)

        Dim UpdateRow As New tbl_sp_xlat(id)
        UpdateRow.Value_Longtext = Value_LongText.Text
        UpdateRow.OrderByNbr = OrderByNbr.Text
        UpdateRow.Value_Integer = Value_Integer.Text
        UpdateRow.Value_Number = Value_Number.Text
        UpdateRow.Value_Text = Value_Text.Text
        UpdateRow.Description = Description.Text

        UpdateRow.SaveChangesUpdate()

        'Populate the grid and reset the field data.
        populategrid()

        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = True
        lblMessage.Text = ""
        resetvalues()

    End Sub

    Protected Sub lnkAddRecord_Click(sender As Object, e As System.EventArgs) Handles lnkAddRecord.Click
        Panel1.Visible = False
        Panel2.Visible = True
        Panel3.Visible = False
        lblMessage.Text = ""
        resetvalues()

        lblTranslateName.Text = DropDownList1.Text
        lblSystemID.Text = "0"
        buttonDefaults()
        btnSave.Visible = True

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click
        Value_Integer.CssClass = "resetHighlightInputBox"
        Value_Number.CssClass = "resetHighlightInputBox"
        OrderByNbr.CssClass = "resetHighlightInputBox"

        If JNTS.ValidateIsNumeric(Value_Integer.Text) = False Then
            lblMessage.Text = "<br>Value Integer is not a number."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            Value_Integer.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If JNTS.ValidateIsNumeric(OrderByNbr.Text) = False Then
            lblMessage.Text = "<br>Value Integer is not a number."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            OrderByNbr.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        If JNTS.ValidateIsNumeric(Value_Number.Text) = False Then
            lblMessage.Text = "<br>Value Integer is not a number."
            lblMessage.CssClass = "ErrorConfirmMaroon14"
            Value_Number.CssClass = "errorHighlightInputBox"
            Exit Sub
        End If

        'Dim db As New DB_Work

        Dim con As New tbl_sp_xlat
        con.Value_Longtext = Value_LongText.Text
        con.OrderByNbr = OrderByNbr.Text
        con.Value_Integer = Value_Integer.Text
        con.Value_Number = Value_Number.Text
        con.Value_Text = Value_Text.Text
        con.Description = Description.Text
        con.Lstupdt = Date.Now
        con.TranslateName = lblTranslateName.Text
        con.Instance = "1"
        con.SaveChangesInsert()

        populategrid()

        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = True
        lblMessage.Text = ""
        resetvalues()

    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As System.EventArgs) Handles btnDelete.Click
        '**************Delete code **************************************
        'Dim db As New DB_Work
        'Dim DeleteRow As sp_Xlat = db.sp_Xlat.First(Function(m) m.XlatDBID = lblSystemID.Text)

        'db.DeleteObject(DeleteRow)
        'db.SaveChanges()

        JNTS.QueryExec("Delete from sp_xlat where xlatdbid = " & lblSystemID.Text, "db.dsn")

        populategrid()

        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = True
        lblMessage.Text = ""
        resetvalues()

    End Sub
End Class
