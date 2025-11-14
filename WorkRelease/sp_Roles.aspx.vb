Imports System.Data.Objects
Imports System.Linq



Partial Class Admin_sp_Roles
    Inherits System.Web.UI.Page


    Protected Sub Page_PreRenderComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRenderComplete
        Dim ctr As Integer
        For ctr = 0 To MenuItems.Items.Count - 1
            MenuItems.Items(ctr).Selected = False
        Next

        Dim nvc As New NameValueCollection
        nvc.Add("@roleName", lblRole.Text)

        Dim dr As DataTable = JNTS.QueryDataTable("Select * from sp_MenuList Where RoleName = @roleName", "db.dsn", nvc)
        Trace.Warn(lblRole.Text)
        For Each x As DataRow In dr.Rows
            For ctr = 0 To MenuItems.Items.Count - 1
                If MenuItems.Items(ctr).Value = x("MenuID").ToString Then
                    MenuItems.Items(ctr).Selected = True
                End If
            Next
        Next

    End Sub

    Protected Sub GridView1_RowEditing(sender As Object, e As GridViewEditEventArgs) Handles GridView1.RowEditing
        lblMessage.Text = ""
    End Sub

    Protected Sub GridView1_RowUpdated(sender As Object, e As GridViewUpdatedEventArgs) Handles GridView1.RowUpdated
        lblMessage.Text = "Row was updated!"
        lblMessage.CssClass = "SaveConfirmBlue"
    End Sub


    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Panel3.Visible = True
        Panel1.Visible = False
        Panel2.Visible = False
        Dim nvc As New NameValueCollection
        nvc.Add("@roleid", GridView1.SelectedValue())

        lblRole.Text = JNTS.QuerySelectValue("select Description from vwRoles where XlatDBID = @roleid", "db.dsn", nvc)
        MenuListing.SelectParameters.Clear()

        nvc.Clear()
        nvc.Add("@Role", lblRole.Text)

        Dim sql As String = "select * from vwRoleAll where Rolename = @Role"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        
        GridView2.DataSource = Dt
        GridView2.DataBind()

    End Sub


    Protected Sub LinkButton1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LinkButton1.Click
        Panel2.Visible = True
        lblMessage.Text = ""
    End Sub
    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Panel2.Visible = False
        lblMessage.Text = ""
    End Sub
    Protected Sub btnRoleList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRoleList.Click
        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = False
        lblMessage.Text = ""

    End Sub
    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Panel2.Visible = False
        Try
            ' Dim db As New DB_Work
            Dim con As New tbl_sp_xlat
            con.Value_Longtext = txtRoleDescr.Text
            con.OrderByNbr = "100"
            con.Value_Integer = "0"
            con.Value_Number = "0"
            con.Value_Text = txtDescription.Text
            con.Description = txtDescription.Text
            con.Lstupdt = Date.Now
            con.TranslateName = "Roles"
            con.SaveChangesInsert()


            lblMessage.Text = "Role Added!"
            lblMessage.CssClass = "SaveConfirmBlue"
        Catch ex As Exception
            lblMessage.Text = ex.Message
        End Try

        GridView1.DataBind() 'Bind the data to the grid.

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not IsPostBack Then
            'If SysFunctions.ValidatePageSecurity(JNTS.CookieGetValue("nip_UserID"), SysFunctions.GetCurrentPageName) = False Then
            '    Response.Redirect("Login.aspx?errormsg=notlogged")
            'End If

            Panel1.Visible = True
            Panel2.Visible = False
            Panel3.Visible = False
            lblRole.Text = "SysAdmin"
            lblTitleRole.CssClass = "NavigationTitle"
            lblRole.CssClass = "NavigationTitle"


        End If

    End Sub


    Protected Sub btnSaveMenu_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSaveMenu.Click
        If lblRole.Text = "SysAdmin" Then
            lblMessage.Text = "<br />" & SysFunctions.ConfirmMessage(3) & "<br />"
            lblMessage.CssClass = "redBOLD"
        Else

            Dim nvc As New NameValueCollection
            nvc.Add("@roleName", lblRole.Text)

            JNTS.QueryExec("Delete From sp_MenuList Where RoleName = @roleName", "db.dsn", nvc)

            Dim ctr4 As Integer
            For ctr4 = 0 To MenuItems.Items.Count - 1
                If MenuItems.Items(ctr4).Selected Then

                    JNTS.QueryExec("Insert Into sp_MenuList(RoleName,MenuID) Values (" & _
                                      " @roleName" & _
                                      ",'" & MenuItems.Items(ctr4).Value & "')", "db.dsn", nvc)
                End If
            Next

            lblMessage.Text = "<br />" & SysFunctions.ConfirmMessage(4) & "<br />"
            lblMessage.CssClass = "greenBOLD"

        End If
    End Sub


    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView2.SelectedIndexChanged
        Dim nvc As New NameValueCollection
        nvc.Add("@Role", lblRole.Text)
        nvc.Add("@UserID", GridView2.SelectedValue)

        Dim sql2 As String = "Delete from sp_role where UserDBId = @UserID and rolename = @Role"
        JNTS.QueryExec(sql2, "db.dsn", nvc)

        Dim sql As String = "select * from vwRoleAll where Rolename = @Role"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        GridView2.DataSource = Dt
        GridView2.DataBind()
    End Sub
End Class
