
Partial Class Admin_sp_MaintainMenu
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblMenuID.Visible = False

        If Not IsPostBack Then
            'If SysFunctions.ValidatePageSecurity(JNTS.CookieGetValue("nip_UserID"), SysFunctions.GetCurrentPageName) = False Then
            '    Response.Redirect("~/Admin/Login.aspx?errormsg=notlogged")
            'End If

            Call LoadValues()
            'DropDownList1.SelectedValue = "0"
        End If

    End Sub

    Sub LoadValues()
        pnlGrid.Visible = True
        AddEditRow.Visible = False

        btnUpdate.Visible = False
        btnAdd.Visible = True
        btnDelete.Visible = False

        Description.Text = ""
        Url.Text = ""
        lblMessage.Text = ""
        OrderBy.Text = "0"
        CatSort.Text = "0"
        metaKeyWords.Text = ""
        metaDescription.Text = ""

    End Sub
    Protected Sub Add_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Add.Click

        AddEditRow.Visible = True
        DropDownList2.Text = "L"

        btnUpdate.Visible = False
        btnAdd.Visible = True
        btnDelete.Visible = False

        Description.Text = ""
        Url.Text = ""
        OrderBy.Text = "0"
        CatSort.Text = "0"

    End Sub

    Protected Sub Cancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Call LoadValues()

    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim SortOrder As Integer = 0 'This number should always be zero because it is the start of the section.
        'Dim MenuName As String = "Main"
        Dim Status As String = "A"
        Dim LinkType As String = "L"
        Dim ParentId As Integer = 0
        Dim CategorySort As Integer = 0
        Dim OrderByNbr As Integer = 0
        '////////// get the last sequence number used /////////////
        Dim strTableName As String = "sp_Menu"
        Dim strFieldName As String = "MenuID"

        Dim NextNbr As Integer = JNTS.QueryNextNbr(strTableName, strFieldName, "db.dsn")

        Dim nvc As New NameValueCollection
        If DropDownList2.Text = "P" Or DropDownList2.Text = "H" Then
            ParentId = "0"
            CategorySort = CatSort.Text
            OrderByNbr = "0"
            LinkType = DropDownList2.Text
            nvc.Add("@ParentId", ParentId)
        Else

            If DropDownList2.Text = "P" Or DropDownList2.Text = "H" Then
                ParentId = "0"
                CategorySort = CatSort.Text
                OrderByNbr = "0"
                LinkType = DropDownList2.Text
                nvc.Add("@ParentId", ParentId)
            Else
                If DropDownList1.Text = -1 Then 'this will put the hyperlink in the top of the tree as a hyperlink.
                    LinkType = "H"
                    ParentId = "0"
                Else
                    LinkType = DropDownList2.Text
                    ParentId = DropDownList1.Text
                End If


                nvc.Add("@ParentId", ParentId)
                CategorySort = JNTS.QuerySelectValue("Select CategorySort from sp_menu where MenuID= @ParentID", "db.dsn", nvc)
                OrderByNbr = OrderBy.Text
            End If
        End If


        nvc.Add("@NextNbr", NextNbr)
        nvc.Add("@CategorySort", CategorySort)
        nvc.Add("@Description", Description.Text)
        nvc.Add("@Url", Url.Text)

        nvc.Add("@OrderByNbr", OrderByNbr)
        nvc.Add("@MenuName", txtMenuName.Text)
        nvc.Add("@LinkType", LinkType)
        nvc.Add("@Status", Status)
        nvc.Add("@EffDate", Date.Now)
        nvc.Add("@metaKeyWords", metaKeyWords.Text)
        nvc.Add("@metaDescription", metaDescription.Text)
        nvc.Add("@txtComments", txtComments.Text)
        nvc.Add("@Instance", "1")


        Dim sql As String = "INSERT INTO sp_Menu (MenuID,Instance,CategorySort,Description,ParentID,URL,OrderByNbr,MenuName,LinkType,Status,EffDate,MetaKeywords,MetaDescription,Documentation) Values ("
        sql += "@NextNbr"
        sql += ",@Instance"
        sql += ",@CategorySort"
        sql += ",@Description"
        sql += ",@ParentId"
        sql += ",@Url"
        sql += ",@OrderByNbr"
        sql += ",@MenuName"
        sql += ",@LinkType"
        sql += ",@Status"
        sql += ",@EffDate"
        sql += ",@metaKeyWords"
        sql += ",@metaDescription"
        sql += ",@txtComments"
        sql += ")"
        JNTS.QueryExec(sql, "db.dsn", nvc) 'run the sql

        '//////// add all new menu items to security for the Admin user group////////////////////////////
        Dim SQL2 As String = "insert into sp_Menulist (RoleName,MenuID) Values ('SysAdmin',@NextNbr)"
        JNTS.QueryExec(SQL2, "db.dsn", nvc)

        '////////////////End updating security ///////////////////////////////////////////////////////////

        GridView1.DataBind() 'Bind the data to the grid.
        lblMessage.Text = SysFunctions.ConfirmMessage("1")
        lblMessage.CssClass = "greenBOLD"

        Call LoadValues()


    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged

        Try
            Dim myCatType As String = ""
            Dim nvc As New NameValueCollection
            nvc.Add("@MenuID", GridView1.SelectedValue)

            Dim dr As DataRow = JNTS.QueryDataTable("Select * from sp_menu where MenuID = @MenuID", "db.dsn", nvc).Rows(0)
            myCatType = dr.Item("LinkType").ToString

            Description.Text = dr.Item("Description").ToString
            Url.Text = dr.Item("URL").ToString
            OrderBy.Text = dr.Item("OrderByNbr").ToString
            CatSort.Text = dr.Item("CategorySort").ToString
            lblMenuID.Text = dr.Item("menuid").ToString
            DropDownList2.Text = dr.Item("LinkType").ToString
            metaDescription.Text = dr.Item("metaDescription").ToString
            txtComments.Text = dr.Item("Documentation").ToString
            metaKeyWords.Text = dr.Item("metaKeyWords").ToString
            txtStatus.Text = dr.Item("Status").ToString

            AddEditRow.Visible = True
            btnUpdate.Visible = True
            btnDelete.Visible = True
            btnAdd.Visible = False

            lblMenuMessage.Text = ""

            lblMessage.Text = ""

        Catch ex As Exception
            lblMessage.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@MenuID", lblMenuID.Text)

        Dim sql As String = "Delete From sp_Menu Where MenuID = @MenuID"
        JNTS.QueryExec(sql, "db.dsn", nvc)

        Dim sql2 As String = "Delete From sp_MenuList Where MenuID = @MenuID"
        JNTS.QueryExec(sql2, "db.dsn", nvc)

        lblMessage.Text = ""
        lblMessage.CssClass = "SaveConfirmBlue"
        lblMenuMessage.Text = ""

        GridView1.DataBind() 'Bind the data to the grid.
        Call LoadValues()   ' Go Back To the Grid


    End Sub


    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim SortOrder As Integer = 0 'This number should always be zero because it is the start of the section.
        Dim MenuName As String = "Main"
        Dim Status As String = "A"
        Dim LinkType As String = "L"
        Dim ParentId As Integer = 0
        Dim CategorySort As Integer = 0
        Dim OrderByNbr As Integer = 0

        Dim nvc As New NameValueCollection

        If DropDownList2.Text = "P" Or DropDownList2.Text = "H" Then
            ParentId = lblMenuID.Text
            CategorySort = CatSort.Text
            OrderByNbr = "0"
            LinkType = DropDownList2.Text
            nvc.Add("@ParentId", ParentId)
        Else
            If DropDownList1.Text = -1 Then 'this will put the hyperlink in the top of the tree as a hyperlink.
                LinkType = "H"
                ParentId = "0"
            Else
                LinkType = DropDownList2.Text
                ParentId = DropDownList1.Text
            End If


            nvc.Add("@ParentId", ParentId)
            CategorySort = JNTS.QuerySelectValue("Select CategorySort from sp_menu where MenuID= @ParentID", "db.dsn", nvc)
            OrderByNbr = OrderBy.Text
        End If


        nvc.Add("@CategorySort", CategorySort)
        nvc.Add("@Description", Description.Text)
        nvc.Add("@Url", Url.Text)

        nvc.Add("@OrderByNbr", OrderByNbr)
        nvc.Add("@MenuName", txtMenuName.Text)
        nvc.Add("@LinkType", LinkType)
        nvc.Add("@Status", txtStatus.Text)
        nvc.Add("@EffDate", Date.Now)
        nvc.Add("@metaKeyWords", metaKeyWords.Text)
        nvc.Add("@metaDescription", metaDescription.Text)
        nvc.Add("@txtComments", txtComments.Text)
        nvc.Add("@MenuID", lblMenuID.Text)

        Dim sql As String = "Update sp_Menu set Description = @Description"
        sql += " ,URL = @Url"
        sql += " ,OrderByNbr = @OrderByNbr"
        sql += " ,ParentID = @ParentId"
        sql += " ,CategorySort = @CategorySort"
        sql += " ,LinkType = @LinkType"
        sql += " ,metaKeyWords = @metaKeyWords"
        sql += " ,Documentation = @txtComments"
        sql += " ,MetaDescription = @metaDescription"
        sql += " Where MenuID = @MenuID"
        JNTS.QueryExec(sql, "Db.dsn", nvc)

        lblMenuMessage.Text = ""

        GridView1.DataBind() 'Bind the data to the grid.
        Call LoadValues()
        lblMessage.Text = "<br>" & SysFunctions.ConfirmMessage("1") & "<br>"
        lblMessage.CssClass = "greenBOLD"

    End Sub



End Class
