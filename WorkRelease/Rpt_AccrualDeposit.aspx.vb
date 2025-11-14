
Partial Class Rpt_AccrualDeposit
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Panel1.Visible = False
            CheckBox1.Checked = True

        End If
    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim sql As String = ""
        

        If RadioButtonList1.Text = "A" Then
            sql += "select Inmateid,Accruals as Balance,Book_no,FirstName,LastName,Wrtype,TypeDescr from vwCkFinal_InmateBalance_wNames"
            sql += " where Accruals <> 0"

            Label3.Text = "Accrual Report"
        ElseIf RadioButtonList1.Text = "H" Then
            sql += "select Inmateid,BalanceHold as Balance,Book_no,FirstName,LastName,Wrtype,TypeDescr from vwCkFinal_InmateBalance_wNames"
            sql += " where BalanceHold <> 0"
            Label3.Text = "Balance Hold Report"
        Else
            sql += "select Inmateid,SecurityDeposit as Balance,Book_no,FirstName,LastName,Wrtype,TypeDescr from vwCkFinal_InmateBalance_wNames"
            sql += " where SecurityDeposit <> 0"

            Label3.Text = "Security Deposit Report"
        End If

        If CheckBox1.Checked = True Then
            sql += " and inmateid in (select inmateid from vwInmate_WR_Active)"
        End If

        sql += " Order By Lastname,FirstName"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        If dt.Rows.Count = 0 Then
            Label2.Text = "No records were found."
        Else
            GridView2.DataSource = dt
            GridView2.DataBind()
            Label2.Text = dt.Rows.Count & " Records where found."
        End If

       

        Label1.Text = "Report Date: " & Date.Now
        Panel1.Visible = True


    End Sub
End Class
