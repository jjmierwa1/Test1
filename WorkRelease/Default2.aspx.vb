
Partial Class Default2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim UserDBID As String = JNTS.CookieGetValue("WrkDBID")
            Dim MenuID_temp As String = "14"

            Try
                MenuID_temp = JNTS.URL("menuid")
            Catch ex As Exception

            End Try

            If MenuID_temp = "14" Then
                lblHeader.Text = "Work Release Inmate Menu"
            ElseIf MenuID_temp = "3" Then
                lblHeader.Text = "Work Release Administration"
            ElseIf MenuID_temp = "13" Then
                lblHeader.Text = "Work Release Reports"
            End If
            Dim MenuId As String = MenuID_temp
            Dim nvc As New NameValueCollection
            nvc.Add("@UserDBID", UserDBID)
            nvc.Add("@MenuID", MenuID)

            Dim sql2 As String = "select *"
            sql2 += " from vwMenus"
            sql2 += " where LinkStatus = 'A' and UserId = @UserDBID and parentid = @MenuID"
            sql2 += " order by categorysort,OrderByNbr"

            Dim Dt As DataTable = JNTS.QueryDataTable(sql2, "db.dsn", nvc)

            If Dt.Rows.Count > 0 Then
                myRepeaterAltSep.DataSource = Dt
                myRepeaterAltSep.DataBind()
                Panel1.Visible = True
                Panel2.Visible = False
            Else
                Panel1.Visible = False
                Panel2.Visible = True
                Label1.Text = "You do not have security access to this section."
            End If
           

        End If
    End Sub
End Class
