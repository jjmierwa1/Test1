
Partial Class xxtest
    Inherits System.Web.UI.Page
    Dim mNos(99) As String
    Dim strAmount As String

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        'Dim mydate As DateTime = "3/13/2015"
        'Dim mycalc As DateTime = "3/29/2015"
        'Dim nbrdays As Integer = JNTS.DateDiff(mydate, mycalc, "days")
        'Dim myresult As Decimal = nbrdays Mod 2

        'Dim myother As Integer = myresult
        'Label1.Text = nbrdays & " " & myresult & "  " & PayWeekDecision(mydate, mycalc)

        ' Label1.Text = BalanceTransPayCode("121")
        ' StartingBalancesNotFound("7798")

        WrkRelFunctions.EndingBalances("7798")

        'Dim Database1 As String = "Data Source=nt1s160vma\std2008;Initial Catalog=DC_WorkRelease;Persist Security Info=True;user id=sa;Password=daihatsu"

        'Session("myConnection") = Database1

        'Label1.Text = "Database 1 connection string is set."

    End Sub

    Public Shared Function StartingBalancesNotFound(ByVal ProcessID As String) As String
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim sql As String = ""
        sql += "select Distinct inmateid from wrk_CKProcess_Temp1 where ProcessID = @ProcessID"
        sql += " and inmateid not in (select inmateid from wrk_CkProcess_Start_InmateBalances where processid = @ProcessID)"


        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            Dim con As New tbl_wrk_CkProcess_Start_InmateBalances
            con.Accruals = "0"
            con.BalanceHold = "0"
            con.Deposits = "0"
            con.Effdate = Date.Now
            con.Expenses = "0"
            con.Inmateid = x("InmateID")
            con.ProcessID = ProcessID
            con.SecurityHold = "0"
            con.UpDtBy = JNTS.CookieGetValue("WrkLogID")
            con.SaveChangesInsert()

        Next


        Return "Done"
    End Function

    Public Shared Function BalanceTransPayCode(ByVal InmateID As String) As String
        Dim sql As String = ""
        Dim nvc As New NameValueCollection
        nvc.Add("@inmateid", InmateID)

        sql = "select WR_Began,wr_end,Wrid,InmateId from vwInmate_WR_Current where inmateid = 121"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim wrid As String = ""
        Dim startdt As String = ""
        Dim enddt As String = ""

        For Each x As DataRow In dt.Rows
            wrid = x("wrid")
            startdt = x("WR_Began")
            enddt = x("wr_end")
            nvc.Add("@Wrid", x("Wrid"))
        Next


        sql = "select distinct TransCode as Trans_Code,AcctID as Acct_ID,WRID from  wrk_Inmate_PaySched where inmateid = @inmateid and wrid = @Wrid"
        Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)


        sql = "select Trans_Code,Acct_ID,Sum(PayAmt) as AcctTotal  from wrk_CkProcess_Checks_Trans where inmateid = @inmateid and Trans_Code in (select TranCode from vwTransCodes where type = 'E') group by Trans_Code,Acct_ID"
        Dim dt3 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Dim trans_Trans_Code As String = ""
        Dim trans_AcctID As String = ""
        Dim trans_wrid As String = ""
        Dim TranTotal As String = ""
        Dim setflag As String = "N"
        Dim temp As String = ""
        For Each y As DataRow In dt3.Rows
            trans_Trans_Code = y("Trans_Code")
            trans_AcctID = y("Acct_ID")
            TranTotal = y("AcctTotal")

            setflag = "N"
            For Each q As DataRow In dt2.Rows
                If trans_Trans_Code = q("Trans_Code") And trans_AcctID = q("Acct_ID") Then
                    setflag = "Y"
                End If
            Next

            If setflag = "N" Then
                temp += trans_Trans_Code & " " & trans_AcctID & " " & TranTotal & "<br>"
                Dim con As New tbl_wrk_Inmate_PaySched
                con.AcctID = trans_AcctID
                con.CalendarID = "0"
                con.Comments = ""
                con.CourtID = ""
                con.EffDate = Date.Now
                con.InmateID = InmateID
                con.PrdAmount = TranTotal
                con.PrdEnd = enddt
                con.PrdStart = startdt
                ' con.SchdID = 999
                con.Sequence = "999"
                con.TotalAmount = TranTotal
                con.TransCode = trans_Trans_Code
                con.Updtby = "System"
                con.WRID = wrid
                con.SaveChangesInsert()

            End If

        Next


        Return temp
    End Function

    Public Shared Function PayWeekDecision(ByVal StartDate As DateTime, ByVal EndDate As DateTime) As Boolean
        'If the number of days is in the zero week that means they deposited a check or that a check is due.
        Dim mydate As DateTime = StartDate
        Dim mycalc As DateTime = EndDate
        Dim nbrdays As Integer = JNTS.DateDiff(mydate, mycalc, "days")
        Dim myresult As Decimal = nbrdays Mod 2

        Dim Decision As Boolean = False

        If myresult = 0 Then
            Decision = True
        End If

        Return Decision
    End Function

    Public Shared Function QueryDatatable(ByVal SQL As String, ByVal DataSourceName As String, Optional ByVal Parameters As NameValueCollection = Nothing) As DataTable

        Dim _conn As New SqlConnection
        _conn = New SqlConnection(DataSourceName)
        Dim dt As New DataTable

        Dim oAdapter As New SqlDataAdapter()
        Dim oCmd As SqlCommand

        Try
            oCmd = New SqlCommand(SQL, _conn)
            If Parameters IsNot Nothing Then
                For Each key As String In Parameters.AllKeys
                    oCmd.Parameters.AddWithValue(key, Parameters(key))
                Next
            End If

            oAdapter.SelectCommand = oCmd
            oAdapter.Fill(dt)

        Catch ex As Exception
            Throw New Exception("<SQLAccess:GetDataTable> DataAdapter.Fill(DateTable) failed.", ex)
        Finally
            oAdapter = Nothing
            oCmd = Nothing
        End Try



        Return dt.Copy()



    End Function





    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim Database2 As String = "Data Source=nt1s160vma\std2008;Initial Catalog=DC_Leave;Persist Security Info=True;user id=sa;Password=daihatsu"
        Session("myConnection") = Database2

        Label1.Text = "Database 2 connection string is set."

    End Sub

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Database3 As String = "Data Source=nt1s160vma\std2008;Initial Catalog=DC_JobTitle;Persist Security Info=True;user id=sa;Password=daihatsu"
        Session("myConnection") = Database3

        Label1.Text = "Database 3 connection string is set."

    End Sub

    Protected Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim sql As String = "Select * from sp_xlat"
        Dim Dt As DataTable = QueryDatatable(sql, Session("myConnection"))
        GridView1.DataSource = Dt
        GridView1.DataBind()

    End Sub

    Protected Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim nvc As New NameValueCollection
        Dim batchID As String = "5010"
        nvc.Add("@batchid", batchID)
        Dim sql As String = " SELECT * FROM vwCkFinal_AcctDetail where ProcessID = @batchid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Label1.Text = ""
        Dim myvar As String = ""
        Dim AcctID As String = ""
        Dim rowid As String = ""
        Dim myPayAmt As String = ""


        For Each x As DataRow In dt.Rows
            AcctID = x("VendorAcctID")
            rowid = x("cklndbid")

            nvc.Clear()
            nvc.Add("@batchid2", batchID)
            nvc.Add("@AcctID2", AcctID)

            sql = " select * "
            sql += " from vwCkProcess_Checks_Trans"
            sql += " where ProcessID = @batchid2"
            sql += " and Trans_code not in (select Trancode from vwTransCodes where Type in ('D'))"
            sql += " and Acct_ID = @AcctID2"
            sql += " and payamtcalc <> 0"
            Dim dt2 As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

            myvar = ""
            Dim rowcount As Integer = 0
            For Each w As DataRow In dt2.Rows
                rowcount = rowcount + 1
                If rowcount > 1 Then
                    myvar += "" & Trim(w("FirstName")) & " " & Trim(w("LastName")) & " (" & Trim(w("Book_No")) & ")  $" & Trim(w("payAmtCalc")) & "" & vbCrLf
                Else
                    myvar += Trim(w("FirstName")) & " " & Trim(w("LastName")) & " (" & Trim(w("Book_No")) & ")  $" & Trim(w("payAmtCalc")) & "" & vbCrLf
                End If

            Next

            nvc.Clear()
            nvc.Add("@AcctID", AcctID)
            nvc.Add("@rowid", rowid)
            nvc.Add("@myvar", myvar)

            sql = "Update wrk_CkProcess_Checks_Ln set ckmemo = @myvar where cklndbid = @rowid"
            JNTS.QueryExec(sql, "db.dsn", nvc)
            Label1.Text += myvar
        Next

    End Sub
End Class




'Dim inmateid As Integer = "4"
'WrkRelFunctions.ChargesAdd("4")
'WrkRelFunctions.SentenceAdd(inmateid)

'WrkRelFunctions.myAmount = "2589.420"
'Label1.Text = "2589.420"
'WrkRelFunctions.myAmount(Label1.Text)

'strAmount = "4589.42"

'Dim x As New clsConversion
'Label1.Text = x.ConvertNumberToWords(strAmount)

'Dim w As New NbrToWords


'Dim sql As String = "select * from vwCkFinal_InmateDetail where Processid = 1035 and Trans_Code not in ('C') Order By Acct_ID"
'Dim Dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
'Dim VendorTotal As Decimal = 0
'Dim RowCnt As Integer = Dt.Rows.Count
'Dim TotalChecks As Decimal = 0

'Response.Write("<Table>")
'Response.Write("<tr>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("<td width=100 align=left>&nbsp;</td>")
'Response.Write("</tr>")

'Response.Write("<tr>")
'Response.Write("<td>Acct Nbr</td>")
'Response.Write("<td>Acct Name</td>")
'Response.Write("<td>Book No</td>")
'Response.Write("<td>Inmate First</td>")
'Response.Write("<td>Inmate Last</td>")
'Response.Write("<td>Trans Code</td>")
'Response.Write("<td align=right>Ck Amount</td>")
'Response.Write("</tr>")

'Dim acctIdCur As String = "0"
'Dim acctIDLst As String = "99"
'Dim rowfirst As Integer = 0
'Dim myCount As Integer = 0
'For Each x As DataRow In Dt.Rows
'    acctIdCur = x("Acct_ID")

'    If acctIDLst <> acctIdCur Then
'        If rowfirst = 0 Then
'            rowfirst = 1
'        Else
'            Response.Write("<tr><td colspan=5></td><td>Vendor Total:</td><td align=right>$" & VendorTotal & "</td></tr>")
'            Response.Write("<tr><td colspan=7><br></td></tr>")
'            VendorTotal = 0
'        End If
'        Response.Write("<tr><td>" & x("AcctNbr") & "</td><td>" & x("AcctName") & "</td><td colspan=5></td></tr>")
'        Response.Write("<tr><td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & x("PayAmt") & "</td></tr>")
'        VendorTotal += x("PayAmt")
'        TotalChecks += x("PayAmt")
'    Else
'        Response.Write("<tr><td colspan=2></td><td>" & x("Book_No") & "</td><td>" & x("FirstName") & "</td><td>" & x("LastName") & "</td><td>" & x("Trans_Code") & "</td><td align=right>$ " & x("PayAmt") & "</td></tr>")
'        VendorTotal += x("PayAmt")
'        TotalChecks += x("PayAmt")
'    End If
'    myCount += 1

'    If myCount = RowCnt Then
'        Response.Write("<tr><td colspan=5></td><td>Vendor Total:</td><td align=right>$" & VendorTotal & "</td></tr>")
'    End If
'    acctIDLst = acctIdCur
'Next
'Response.Write("<tr><td colspan=5></td><td>Total Checks:</td><td align=right>$" & TotalChecks & "</td></tr>")

'Response.Write("</Table>")

'Label1.Text = w.ToNumericPhrase(TotalChecks)

''Response.Write("<Table width=100%>")
''Response.Write("<tr><td colspan=6 height=398>&nbsp;</td></tr>")
''Response.Write("<tr><td align=right colspan=6><font size=2 face='times new roman'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5,324.34</font></td></tr>")
''Response.Write("<tr><td align=right colspan=6><font size=3 face='times new roman'></font>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td></tr>")
''Response.Write("<tr><td align=left colspan=6><font size=2 face='times new roman'>One Thousand Seven Hundered and five.</font></td></tr>")
''Response.Write("<tr><td align=left colspan=6><font size=2 face='times new roman'>TREASURER OF FREDERICK COUNTY</FONT></td></tr>")
''Response.Write("<tr><td align=left colspan=6><font size=2 face='times new roman'>12 E. CHURCH STREET</FONT></td></tr>")
''Response.Write("<tr><td align=left colspan=6><font size=2 face='times new roman'>FREDERICK, MD 21701</FONT></td></tr>")
''Response.Write("<TR><TD colspan=6></TD></TR>")
' ''put in spaces to get to the pay to and check number information
''Response.Write("<TR><TD colspan=6>&nbsp;</TD></TR><TR><TR><TD colspan=6>&nbsp;</TD></TR><TR><TD colspan=6>&nbsp;</TD></TR><TR><TD colspan=6>&nbsp;</TD></TR><TR><TD colspan=6>&nbsp;</TD></TR><TR><TD colspan=6>&nbsp;</TD></TR>")
''Response.Write("<TR><TD colspan=6><font size=2 face='times new roman'>Pay To:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;TREASURER OF FREDERICK COUNTY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Check Number:</font></TD></TR>")
''Response.Write("<TR><TD colspan=6><font size=2 face='times new roman'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;12 E. CHURCH STREET&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Check Date:&nbsp;&nbsp;" & System.DateTime.Today & "</font></TD></TR>")
''Response.Write("<TR><TD colspan=6><font size=2 face='times new roman'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;FREDERICK, MD 21701</TD></TR>")





