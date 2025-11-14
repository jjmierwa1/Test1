
Partial Class UserMaint
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ddRoleList.DataSource = SysFunctions.DefineRoles
            ddRoleList.DataBind()

            ddDepartment.DataSource = SysFunctions.DepartList
            ddDepartment.DataBind()
            hdnUserID.Text = "0"

            paneldefaults()
            Panel1Search.Visible = True

            txtsearchUser.Focus()
            btnAddingUser.Visible = False
            btnUpdate.Visible = True


           
        End If
    End Sub

    Sub paneldefaults()
        Panel1Password.Visible = False
        Panel1Search.Visible = False
        Panel1SearchResults.Visible = False

        PanelEditEmployee.Visible = False
        PanelEditEmployee.Visible = False
        Panel1Detail.Visible = False
        Panel2SearchingEmp.Visible = False
        hdnUserID.Visible = False
        Label1.Visible = False
    End Sub

    Sub fielddefaults()
        txtFirstName.Text = ""
        txtlastName.Text = ""
        txtEmpid.Text = ""
        txtEmail.Text = ""
        ddDepartment.Text = ""
        txtStatus.Text = "A"
        txtWrkPhone.Text = ""
        txtLogin.Text = ""
        txtID.Text = "0"
        hdnUserID.Text = "999"
        txtUseAD.Text = "Y"

        Dim sql As String = "select * from sp_Role where 1 = 2"
        Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")


        GridView3.DataSource = Dt
        GridView3.DataBind()

        ''UserRole.SelectParameters.Clear()


    End Sub

    Protected Sub btnFind_Click(sender As Object, e As System.EventArgs) Handles btnFind.Click
        'GridView3.DataSource = SysFunctions.IdentitySrch(txtSearch.Text)
        'GridView3.DataBind()

        Dim dt As DataTable = JustInTimeSolutions.Functions.JNTS.ActiveDirectory.ADSearch(txtSearch.Text)
        GridView3.DataSource = dt
        GridView3.DataBind()

        paneldefaults()
        Panel1Detail.Visible = False
        PanelEditEmployee.Visible = True
        Panel2SearchingEmp.Visible = True
    End Sub

    Protected Sub GridView3_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView3.SelectedIndexChanged
        '  Dim Dt As DataTable = SysFunctions.IdentityResults(GridView3.SelectedValue)
        ' Dim dt As DataTable = JustInTimeSolutions.Functions.JNTS.ActiveDirectory.ADSearch(txtSearch.Text, "loginid")
        If txtID.Text = "0" Then
            txtID.Text = GridView3.SelectedValue
            btnAddingUser.Visible = True
        Else
            If JNTS.ValidateIsNumeric(txtID.Text) Then
                btnAddingUser.Visible = False
                btnUpdate.Visible = True
            End If
           
        End If


        'For Each x As DataRow In dt.Rows
        '    txtLogin.Text = x("userID")
        '    txtFirstName.Text = x("First")
        '    txtlastName.Text = x("Last")
        '    txtEmpid.Text = x("Empid")
        '    txtEmail.Text = x("Email")
        '    '   ddDepartment.Text = Trim(x("DepartID"))
        '    txtStatus.Text = "A"
        '    txtUseAD.Text = "Y"
        'Next

        'Dim con As New JustInTimeSolutions.Functions.JNTS.User(txtSearch.Text)
        txtLogin.Text = GridView3.SelectedRow.Cells(1).Text
        txtFirstName.Text = GridView3.SelectedRow.Cells(2).Text
        txtlastName.Text = GridView3.SelectedRow.Cells(3).Text
        txtEmpid.Text = GridView3.SelectedRow.Cells(4).Text
        txtEmail.Text = GridView3.SelectedRow.Cells(5).Text
        ddDepartment.Text = "1253"
        txtStatus.Text = "A"
        txtUseAD.Text = "Y"

        


        Panel1Detail.Visible = True
        PanelEditEmployee.Visible = True
        Panel2SearchingEmp.Visible = False

    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As System.EventArgs) Handles btnUpdate.Click
        ' Dim db As New DB_Work
        'Dim RowToUpdate As sp_User = db.sp_User.First(Function(m) m.UserDBID = txtID.Text)
        Dim RowToUpdate As New tbl_sp_user(txtID.Text)
        Dim today As String = Date.Now

        RowToUpdate.FirstName = txtFirstName.Text
        RowToUpdate.LastName = txtlastName.Text
        RowToUpdate.Empid = txtEmpid.Text
        RowToUpdate.Email = txtEmail.Text
        RowToUpdate.DeptID = ddDepartment.Text
        RowToUpdate.Status = txtStatus.Text
        RowToUpdate.Phone = txtWrkPhone.Text
        RowToUpdate.EffDate = Date.Now
        RowToUpdate.LoginID = txtLogin.Text
        RowToUpdate.instance = "1"
        RowToUpdate.UseAD = txtUseAD.Text

        If txtUseAD.Text = "N" Then
            RowToUpdate.password = SysFunctions.EncBU(txtPassword.Text)
        Else
            RowToUpdate.password = ""
        End If


        RowToUpdate.SaveChangesUpdate()

        GridView1.DataBind()

    End Sub

    Protected Sub btnAddingUser_Click(sender As Object, e As System.EventArgs) Handles btnAddingUser.Click
        Dim db As New tbl_sp_user
        db.FirstName = txtFirstName.Text
        db.LastName = txtlastName.Text
        db.Empid = txtEmpid.Text
        db.Email = txtEmail.Text
        db.DeptID = ddDepartment.Text
        db.Status = txtStatus.Text
        db.Phone = txtWrkPhone.Text
        db.EffDate = Date.Now
        db.LoginID = txtLogin.Text
        db.UseAD = txtUseAD.Text
        db.instance = "1"

        If txtUseAD.Text = "N" Then
            db.password = SysFunctions.EncBU(txtPassword.Text)
        Else
            db.password = ""
        End If



        'Return the value from the database.
        txtID.Text = db.SaveChangesInsert()

        Dim con As New tbl_sp_Role
        con.instance = "0"
        con.UserDBId = txtID.Text
        con.RoleName = "AddCheck"
        ' con.UserDBId = ""
        con.SaveChangesInsert()



        btnAddingUser.Visible = False
        btnUpdate.Visible = True
        TabPanel2.Visible = True
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles GridView1.SelectedIndexChanged

        ' Dim con As New DB_Work 'define the database name
        Dim id As Integer = Integer.Parse(GridView1.SelectedValue)
        'Dim RowToUpdate As sp_User = con.sp_User.First(Function(m) m.UserDBID = id) 'Contact is the table name in the Model
        Dim rowtoupdate As New tbl_sp_user(id)
        txtFirstName.Text = RowToUpdate.FirstName
        txtlastName.Text = RowToUpdate.LastName
        txtEmpid.Text = RowToUpdate.Empid
        txtEmail.Text = RowToUpdate.Email
        ddDepartment.Text = RowToUpdate.DeptID
        txtStatus.Text = RowToUpdate.Status
        txtWrkPhone.Text = RowToUpdate.Phone
        txtLogin.Text = RowToUpdate.LoginID
        txtID.Text = RowToUpdate.UserDBID
        hdnUserID.Text = rowtoupdate.UserDBID
        txtUseAD.Text = rowtoupdate.UseAD


        paneldefaults()
        Panel1Detail.Visible = True
        PanelEditEmployee.Visible = True

        '  
        'Dim x2 As New SysFunctions()
        'AddHandler x2.Event1, AddressOf eeHandler
        'x2.ee()

        'txtlastName.Text = x2.eestring

    End Sub
    'Public Sub eeHandler(ByRef sender As SysFunctions, ByVal s As String)
    '    txtEmail.Text = sender.eestring
    '    txtFirstName.Text = s & "-" & sender.eestring
    'End Sub

    Protected Sub lnkFindEmp_Click(sender As Object, e As System.EventArgs) Handles lnkFindEmp.Click
        Panel1Detail.Visible = False
        Panel2SearchingEmp.Visible = True

    End Sub

    Protected Sub btnReturn_Click(sender As Object, e As System.EventArgs) Handles btnReturn.Click

        paneldefaults()
        Panel1Search.Visible = True
        Panel1SearchResults.Visible = True


    End Sub

    Protected Sub btnClear_Click(sender As Object, e As System.EventArgs) Handles btnClear.Click
        Panel1Detail.Visible = True
        Panel2SearchingEmp.Visible = False
    End Sub

    Protected Sub GridView2_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles GridView2.SelectedIndexChanged
        'Dim con As New DB_Work 'define the database name

        Dim id As Integer = Integer.Parse(GridView2.SelectedValue)
        Dim con As New tbl_sp_Role(id)
        Dim RoleName As String = con.RoleName

        If RoleName = "SysAdmin" Then
            Label1.Text = "<strong>The System Admin cannot be deleted.</strong>"
            Label1.Visible = True
        Else
            JNTS.QueryExec("Delete from sp_role where roledbid = " & id, "db.dsn")
            Label1.Visible = False
        End If



        GridView2.DataBind()
    End Sub

    Protected Sub btnSearchUser_Click(sender As Object, e As System.EventArgs) Handles btnSearchUser.Click
        Panel1SearchResults.Visible = True

        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & txtsearchUser.Text & "%")
        nvc.Add("@Status", srcStatus.Text)
        nvc.Add("@Role", srcRole.Text)

        Dim sql As String = "Select * from sp_user where (FirstName Like @Search or LastName like @Search or LoginID like @Search) and LoginID Not like ('Ext_%')"
        If srcStatus.Text = "L" Then
            'don't do anything.
        Else
            sql += " and Status = @Status"
        End If

        If srcRole.Text = "L" Then
            'don't do anything.
        ElseIf srcRole.Text = "A" Then
            sql += " and UserDBID in (select UserDBId from sp_Role where rolename = 'AddCheck')"
        ElseIf srcRole.Text = "S" Then
            sql += " and UserDBID in (select UserDBId from sp_Role where rolename = 'SysAdmin')"
        ElseIf srcRole.Text = "R" Then
            sql += " and UserDBID in (select UserDBId from sp_Role where rolename = 'SECURITY SETUP')"
        End If

        Dim DT As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = DT
        GridView1.DataBind()


    End Sub

    Protected Sub btnAddRole_Click(sender As Object, e As System.EventArgs) Handles btnAddRole.Click
        Dim db As New tbl_sp_Role
        db.RoleName = ddRoleList.Text
        db.UserDBId = hdnUserID.Text
        db.SaveChangesInsert()

        GridView2.DataBind()

    End Sub

    Protected Sub btnAddUser_Click(sender As Object, e As System.EventArgs) Handles btnAddUser.Click
        paneldefaults()

        Panel1Detail.Visible = True
        PanelEditEmployee.Visible = True
        fielddefaults()

        btnAddingUser.Visible = True
        btnUpdate.Visible = False
        TabPanel2.Visible = False

    End Sub

    Protected Sub btnRtnLst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRtnLst.Click
        TabContainer1.ActiveTabIndex = 0
        paneldefaults()
        Panel1Search.Visible = True
        Panel1SearchResults.Visible = True

    End Sub

    Protected Sub txtUseAD_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtUseAD.SelectedIndexChanged
        If txtUseAD.Text = "N" Then
            Panel1Password.Visible = True
        Else
            Panel1Password.Visible = False
        End If
    End Sub
End Class
