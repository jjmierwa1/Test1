
Partial Class SecurityMaint
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            getConnections()
            RoleListing()
            ManagerDefaults()

            Label1.Text = "0"
            Label1.Visible = False
            Panel2.Visible = False
            Panel1.Visible = False
            Panel3.Visible = False

        End If
    End Sub

    Sub ManagerDefaults()
        Dim sql As String = "select * from vwsys_Password_Manager order by username"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        ddManager1.DataSource = dt
        ddManager1.DataBind()

        ddManager2.DataSource = dt
        ddManager2.DataBind()

        Button1.Visible = False
        Dim NetworkID As String = JNTS.CookieGetValue("WrkLogID")
        For Each x As DataRow In dt.Rows
            If LCase(NetworkID) = LCase(x("LoginID")) Then
                Button1.Visible = True
            End If
        Next

    End Sub

    Sub getConnections()
        Dim nvc As New NameValueCollection
        nvc.Add("@Name", JNTS.CookieGetValue("WrkLogID"))

        Dim sql As String = "select Connid as DBID,SourceName as Description,DbName,ServerName,UpdtBy,CONVERT(VARCHAR(10), LstUpdt, 101) as LstUpdt,Case PWtype when '1' then 'Active Directory' when '2' then 'Database' when '3' then 'Application' when '4' then 'Website' else '' End as PWType  from sys_vault"
        sql += " Where 1=1"
        sql += " and UpDtBy = @Name"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

    End Sub

    Sub RoleListing()
        Dim sql As String = "Select 'None' as Description,'0' as SortOrder union all Select Distinct Description,SortOrder from vwVaultRoles order by SortOrder,Description"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        txtAccessRole.DataSource = dt
        txtAccessRole.DataBind()

    End Sub

    'Protected Sub Button1_Click(sender As Object, e As System.EventArgs) Handles Button1.Click
    '    Dim xxID As String = SysFunctions.EncBU(TextBox1.Text)
    '    Dim xxPW As String = SysFunctions.EncBU(TextBox2.Text)



    '    Dim nvc As New NameValueCollection
    '    nvc.Add("@UserID", xxID)
    '    nvc.Add("@PW", xxPW)
    '    nvc.Add("@Variable", "Var34")
    '    nvc.Add("@BU", "1")

    '    Dim isitSql As String = "Select * from sp_xlat where TranslateName = 'Adsettings'"
    '    Dim dt As DataTable = JNTS.QueryDataTable(isitSql, "db.dsn")

    '    Dim sql As String = ""

    '    If dt.Rows.Count = 0 Then
    '        sql = "INSERT INTO sp_xlat (TranslateName,Description,Orderbynbr,Value_Text,Value_LongText,LstUpDt,Value_Number,BusinessUnitID,Value_Integer) Values (" & _
    '       "'Adsettings'" & _
    '       ",@Variable" & _
    '       ",0" & _
    '       ",@UserID" & _
    '       ",@PW" & _
    '       ",'" & Date.Now & "'" & _
    '       ",'0'" & _
    '       ",@BU" & _
    '       ",'0')"
    '    Else
    '        sql = "Update sp_xlat set Description = @Variable, Value_LongText = @PW, Value_Text = @UserID where TranslateName = 'Adsettings' "
    '    End If
    '    JNTS.QueryExec(sql, "db.dsn", nvc)


    '    TextBox1.Text = ""
    '    TextBox2.Text = ""

    'End Sub

    'Protected Sub Button2_Click(sender As Object, e As System.EventArgs) Handles Button2.Click
    '    Dim xxID As String = ""
    '    Dim xxPW As String = ""

    '    Dim sql As String = "Select * from sp_xlat where TranslateName = 'Adsettings' "
    '    Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
    '    For Each x As DataRow In Dt.Rows
    '        xxID = x("Value_Text")
    '        xxPW = x("Value_LongText")
    '    Next

    '    TextBox1.Text = SysFunctions.DecryptBU(xxID)
    '    TextBox2.Text = SysFunctions.DecryptBU(xxPW)


    'End Sub



    Protected Sub Button3_Click(sender As Object, e As System.EventArgs) Handles Button3.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@ServerName", TextBox3.Text)
        nvc.Add("@PW", SysFunctions.EncBU(TextBox5.Text))
        nvc.Add("@Acct", SysFunctions.EncBU(TextBox4.Text))
        nvc.Add("@DB", TextBox6.Text)
        nvc.Add("@SourceName", TextBox7.Text)
        nvc.Add("@Comments", TextBox8.Text)
        nvc.Add("@Instance", "1")
        nvc.Add("@PWType", ListBox1.Text)
        nvc.Add("@UpDtBy", "Dcree")
        nvc.Add("@TstTablename", TextBox9.Text)
        nvc.Add("@PWID", Label1.Text)
        nvc.Add("@AccessRole", txtAccessRole.Text)
        nvc.Add("@WebSite", txtWebSiteAdd.Text)
        nvc.Add("@AppID", "0")
        nvc.Add("@ServerID", "0")


        If Label1.Text = 0 Then
            Dim sql As String = "Insert into sys_Vault (SourceName,DBLoginID,DBPass,DBName,ServerName,Comments,LstUpDt,UpDtBy,Instance,PWType,TestTblName,RoleAccess,URL,AppID,ServerID)"
            sql += " Values (@SourceName,@Acct,@PW,@DB,@ServerName,@Comments,GETDATE(),@UpDtBy,@Instance,@PWType,@TstTablename,@AccessRole,@WebSite,@AppID,@ServerID)"
            Label1.Text = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)
        Else
            Dim Sql As String = "Update sys_Vault set Appid = @AppID, Serverid = @ServerID, URL = @WebSite, RoleAccess = @AccessRole,SourceName = @SourceName,DBName = @DB,ServerName = @ServerName,Comments = @Comments,PWType=@PWType,TestTblName=@TstTablename"
            If TextBox5.Text <> "" And TextBox4.Text <> "" Then
                Sql += ",DBLoginID = @Acct,DBPass = @PW"
            End If
            Sql += " where ConnID = @PWID"
            JNTS.QueryExec(Sql, "db.dsn", nvc)
            Label2.Text = "Datasource was updated!"
        End If




        TextBox4.Text = ""
        TextBox5.Text = ""

        getConnections()

    End Sub

    Sub clearconnection()
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""
        ListBox1.Text = "1"
        txtWebSiteAdd.Text = ""
        HyperLink1.NavigateUrl = ""
        hyperlabledescr.Text = ""
        Panel1.Visible = False
    End Sub

    Protected Sub Button4_Click(sender As Object, e As System.EventArgs) Handles Button4.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Connection", Label1.Text)

        Dim sql As String = "Select * from sys_Vault where ConnID = @Connection"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim ConnectName As String = ""
        Dim QryTable As String = ""

        For Each x As DataRow In dt.Rows
            ConnectName = x("SourceName")
            QryTable = x("TestTblName")
        Next

        Dim sqlTest As String = "Select Top 10 * from " & QryTable
        Dim Dt2 As DataTable = JNTS.QueryDataTable(sqlTest, ConnectName, nvc, "Y")

        Label2.Text = Dt2.Rows.Count & " rows were found.  The connection is successful."
        'Label2.Text = ConnectName

    End Sub

    Protected Sub Button5_Click(sender As Object, e As System.EventArgs) Handles Button5.Click

    End Sub

    Protected Sub ListBox1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ListBox1.SelectedIndexChanged
       listboxpaneldefault()

    End Sub

    Sub listboxpaneldefault()
        If ListBox1.Text = "2" Then
            Panel1.Visible = True
            Button4.Visible = True
            Panel3website.Visible = False
        ElseIf ListBox1.Text = "3" Then
            Panel3website.Visible = True
            Button4.Visible = False
            Panel3website.Visible = True
            Panel1.Visible = False
        ElseIf ListBox1.Text = "4" Then
            Panel3website.Visible = True
            Button4.Visible = False
            Panel3website.Visible = True
            Panel1.Visible = False

        Else

            Panel1.Visible = False
            Button4.Visible = False
            Panel3website.Visible = False
        End If
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As System.EventArgs) Handles LinkButton1.Click
        clearconnection()

        Panel2.Visible = True
        Label1.Text = "0"
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Dim myUserID As String = JNTS.CookieGetValue("WrkLogID")
        Dim DBUserID As String = ""

        Panel2.Visible = True
        Label1.Text = GridView1.SelectedValue
        Dim nvc As New NameValueCollection
        nvc.Add("@DBID", Label1.Text)


        Dim Sql As String = "Select * from sys_vault where ConnID = @DBID"
        Dim Dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)

        For Each x As DataRow In Dt.Rows
            TextBox3.Text = x("ServerName")
            TextBox4.Text = SysFunctions.DecryptBU(x("DBLoginID"))
            TextBox5.Text = SysFunctions.DecryptBU(x("DBPass"))
            TextBox6.Text = x("DBName")
            TextBox7.Text = x("SourceName")
            TextBox8.Text = x("Comments")
            TextBox9.Text = x("TestTblName")
            ListBox1.Text = x("PWType")
            DBUserID = x("UpDtBy")

            ' txtServerID.Text = x("ServerID")
            ' txtApplicationID.Text = x("AppID")
            txtWebSiteAdd.Text = x("URL")
            If x("url") <> "" Then
                HyperLink1.NavigateUrl = x("url")
                hyperlabledescr.Text = x("SourceName")
            End If

            txtAccessRole.Text = x("RoleAccess")
        Next

       listboxpaneldefault()

        If LCase(myUserID) <> LCase(DBUserID) Then
            TextBox4.Text = ""
            TextBox5.Text = ""
        End If


    End Sub

    Protected Sub Button6_Click(sender As Object, e As System.EventArgs) Handles Button6.Click
        Label1.Text = "0"
        Label1.Visible = False
        Panel2.Visible = False
        Panel1.Visible = False

        clearconnection()

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Panel3.Visible = True
    End Sub
End Class
