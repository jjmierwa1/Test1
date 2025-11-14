
Partial Class RPT_CheckMemo
    Inherits System.Web.UI.Page

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        InmateVendorDescr(TextBox1.Text, TextBox2.Text)

    End Sub

    Sub InmateVendorDescr(ByVal CheckNbr As String, ByVal batchID As String)
        Dim nvc As New NameValueCollection
        ' Dim batchID As String = "5010"
        nvc.Add("@batchid", batchID)
        nvc.Add("@CheckNbr", CheckNbr)
        Dim sql As String = ""
        sql = " SELECT	Book_No,FirstName,LastName,ProcessID,Acct_ID,Sum(PayAmtCalc) as PayAmtCalc "
        sql += " from vwCkProcess_Checks_Trans"
        sql += " where ProcessID =@BATCHID"
        sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
        ' sql += " and Acct_ID = @AcctID2"
        sql += " AND Acct_ID = (SELECT VENDORACCTID FROM VWCKFINAL_ACCTDETAIL WHERE CHECKNBR = @CHECKNBR AND PROCESSID = @BATCHID)"
        sql += " and payamtcalc <> 0"
        sql += " group by Book_No,FirstName,LastName,ProcessID,Acct_ID"
        sql += " Having Sum(PayAmtCalc) <> 0"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Label1.Text = ""
        Dim myvar As String = ""
        Dim AcctID As String = ""
        Dim rowid As String = "0"
        Dim myPayAmt As String = "0"

        myvar += "<br>"
        For Each W As DataRow In dt.Rows
            rowid = rowid + 1
            If rowid > 1 Then
                myvar += "" & Trim(W("FirstName")) & " " & Trim(W("LastName")) & " (" & Trim(W("Book_No")) & ") -  $" & Trim(W("payAmtCalc")) & "<br>" & vbCrLf
            Else
                myvar += Trim(W("FirstName")) & " " & Trim(W("LastName")) & " (" & Trim(W("Book_No")) & ") -  $" & Trim(W("payAmtCalc")) & "<br>" & vbCrLf
            End If
            myvar += "<br>"
            myPayAmt += W("payAmtCalc")
        Next
        myvar += "<br><br>"

        Label1.Text = myvar
        Label2.Text = "Total Check: $ " & myPayAmt
        Label3.Text = "Check Detail for check number: " & CheckNbr & "<br>"
    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim batchnbr As String = "0"
            Try
                TextBox2.Text = JNTS.URL("batchid")
            Catch ex As Exception

            End Try
        End If
       
    End Sub
End Class
