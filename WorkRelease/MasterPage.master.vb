
Partial Class MasterPage
    Inherits System.Web.UI.MasterPage


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Page.MaintainScrollPositionOnPostBack = True

        '////////////////////////////////////////////////////////////////
        'Code to Keep Session from timing out.  Auto Refresh the session.
        'KeepAliveTimer.Interval = (Session.Timeout - 2) * 60000
        'KeepAliveTimer.Enabled = True

        'If IsPostBack Then
        '    If Session("StatusMessageFlag") Is Nothing Then
        '        StatusLabel.Text = ""
        '        StatusLabel.CssClass = "result"
        '    Else
        '        Session.Remove("StatusMessageFlag")
        '    End If
        'Else
        '    If Not Session("PostBackMessage") Is Nothing Then
        '        StatusLabel.Text = Session("PostBackMessage")
        '        StatusLabel.CssClass = "result"
        '        Session.Remove("PostBackMessage")
        '    End If
        'End If
        '////////////////////////////////////////////////////////////////

        If JNTS.CookieGetValue("WrkDBID") = "" Then
            Response.Redirect("adlogin.aspx")
        End If

        If Not IsPostBack Then

            If Session("PageName") = "" Then
                Session("PageName") = "Work Release"
            End If
            lblCurYear.Text = JNTS.FormatDate(Date.Now, "yyyy")
            Image1.ImageUrl = "~\usercontrols\appheader.aspx"

            Dim x As New SysDefaults
            Label1.Text = x.ProgramVersion
            Label2.Text = x.Company

            Panel1.Visible = False

            'Dim UserDBID As String = JNTS.CookieGetValue("WrkDBID")
            'If UserDBID Is Nothing Then
            '    UserDBID = Session("WrkDBID")
            'ElseIf UserDBID = "" Then
            '    UserDBID = Session("WrkDBID")
            'Else
            '    UserDBID = JNTS.CookieGetValue("WrkDBID")
            'End If

            'Dim nvc As New NameValueCollection
            'nvc.Add("@UserDBID", UserDBID)

            'Dim sql2 As String = "select MenuID as ID,Description as InnerHTML,URL,ParentID,OrderByNbr,categorysort "
            'sql2 += " from vwMenus"
            'sql2 += " where LinkStatus = 'A' and UserId = @UserDBID"
            'sql2 += " order by categorysort,OrderByNbr"

            'Dim Dt As DataTable = JNTS.QueryDataTable(sql2, "db.dsn", nvc)
            'EasyMenuMain.DataSource = Dt
            'EasyMenuMain.DataBind()

        End If

        'Use this query to update the database every time something is saved.  This should help find what database was last.
        'Dim db As New DB_Work
        'Dim con As sp_Xlat = db.sp_Xlat.First(Function(m) m.TranslateName = "SysDefaults" And m.Description = "DevVersion")
        'con.Lstupdt = Date.Now
        'db.SaveChanges()

        'JNTS.QueryExec("Update sp_xlat set LstUpDt = getdate() where TranslateName = 'SysDefaults' and Description = 'DevVersion'", "db.dsn")

    End Sub

    'Protected Sub KeepAliveTimer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles KeepAliveTimer.Tick
    '    StatusLabel.Text = "Keep Alive" & Date.Now
    '    StatusLabel.CssClass = "result"
    '    Session("KeepAlive") = "True"
    'End Sub

End Class

