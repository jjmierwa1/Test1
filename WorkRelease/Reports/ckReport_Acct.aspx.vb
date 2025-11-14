
Partial Class Reports_ckReport_Acct
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'Security Stuff.
            Dim myID As String = "0"
            Dim Sql As String = ""
            If JNTS.CookieGetValue("WrkDBID") = "" Then
                Dim myNetworkID As String = JNTS.ADNetworkID

                Sql = "select userdbid from sp_user where loginid = '" & myNetworkID & "'"
                myID = JNTS.QuerySelectValue(Sql, "db.dsn")
            Else
                myID = JNTS.CookieGetValue("WrkDBID")
            End If

            Dim securitystatus As String = "fail"
            If myID = "" Or myID = "0" Then
                'security status fails
            Else
                Sql = "select * from sp_role where RoleName IN ('AcctRpts','SysAdmin') and userdbid = " & myID
                Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn")

                If dt.rows.count > 0 Then
                    securitystatus = "pass"
                End If
            End If


            panelsoff()

            If securitystatus = "pass" Then
                Panel1.Visible = True
            Else
                Label2.Text = "Security has not been set up to have you run this report. Contact the work release staff to get this set up."
                Panel3.Visible = True
            End If

        End If
    End Sub

    Sub panelsoff()
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False

    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nvc As New NameValueCollection
        nvc.Add("@Start", txtStartDate.Text)
        nvc.Add("@End", txtEndDate.Text)
        Dim sql As String = "select * from vwCkFinal_AcctDetail where effdate >= @Start and effdate <= @End order by ckdate,CheckNbr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        GridView1.DataSource = dt
        GridView1.DataBind()

        Dim cktotal As Decimal = 0
        For Each x As DataRow In dt.Rows
            cktotal += x("CkAmount")
        Next

        Label1.Text = "Total Checks: $ " & JNTS.FormatDecimal(cktotal, 2, "Y")
        Label3.Text = "Start Date: " & txtStartDate.Text & "<br>End Date: " & txtEndDate.Text & "<br>Report Date: " & Date.Now & "<br>Number of checks: " & dt.Rows.Count

        panelsoff()
        Panel2.Visible = True


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Dim SB As New StringBuilder

        Response.ContentType = "application/vnd.ms-excel"
        Response.Charset = ""
        Me.EnableViewState = False
        Dim tw As New System.IO.StringWriter(SB)
        Dim hw As New System.Web.UI.HtmlTextWriter(tw)
        GridView1.RenderControl(hw)
        Response.Write(tw.ToString())
        Response.End()
    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
        'this needs to be here for the exporting of excel data.
    End Sub

    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        panelsoff()
        Panel1.Visible = True

        Dim sql As String = "select * from vwCkFinal_AcctDetail where 1 = 2"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        GridView1.DataSource = dt
        GridView1.DataBind()

    End Sub

    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        Response.Redirect("~/Default2.aspx?menuid=13")
    End Sub
End Class
