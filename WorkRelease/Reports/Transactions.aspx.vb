
Partial Class Reports_Transactions
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Panel1.Visible = False

        If Not IsPostBack Then
            Dim inmateid As String = ""

            Try
                inmateid = JNTS.URL("inmateid")
            Catch ex As Exception

            End Try

            Dim nvc As New NameValueCollection
            nvc.Add("@inmateid", inmateid)
            Dim sql As String = ""
            sql += " Select CONVERT(VARCHAR(10), CKDate, 101)  as Ckdate,Trans_Code,PayAmt,Trans_Note,AcctName,AcctNbr,TransCodeDescr,CONVERT(VARCHAR(8), CKDate, 112)  as SortDate,ckTransDBID,Trans_Note "
            sql += " from vwCkFinal_InmateDetail where Trancodetype = 'A' and inmateid = @inmateid Order by SortDate Desc"

            Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            GridView1.DataSource = dt
            GridView1.DataBind()

            hdnInmateid.Text = inmateid


        End If
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged
        Dim nvc As New NameValueCollection
        nvc.Add("@inmateid", hdnInmateid.Text)
        nvc.Add("@TransCode", DropDownList1.Text)

        Dim sql As String = "Select CONVERT(VARCHAR(10), CKDate, 101)  as Ckdate,Trans_Code,PayAmt,Trans_Note,AcctName,AcctNbr,TransCodeDescr,CONVERT(VARCHAR(8), CKDate, 112)  as SortDate,ckTransDBID,Trans_Note "
        sql += " from vwCkFinal_InmateDetail where "
        If DropDownList1.Text = "All" Then
            sql += " Trancodetype = 'A'"
        Else
            sql += " trans_code = @TransCode "
        End If

        sql += " and inmateid = @inmateid Order by SortDate Desc"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView1.DataSource = dt
        GridView1.DataBind()
    End Sub
End Class
