
Partial Class Updates_ConversionAudit
    Inherits System.Web.UI.Page

    'Create this view in old system to get balances.

    'Create view xxBalanceSystem
    'as
    'select BOOK_NO,Sum(TRANS_AMT) as Checks,'0' as expenses from tblTrans where trans_code in ('C')
    'and BOOK_NO in (
    'select BOOK_NO from tblinmate where date_wr_began is not null
    'and last_pay <> '1900-01-01 00:00:00.000'
    'and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')
    'and pay_frequency in (1,2)
    ')
    'group by BOOK_NO
    'union all
    'select BOOK_NO,'0' as Checks,Sum(TRANS_AMT) as expenses from tblTrans where trans_code not in ('C')
    'and BOOK_NO in (
    'select BOOK_NO from tblinmate where date_wr_began is not null
    'and last_pay <> '1900-01-01 00:00:00.000'
    'and BOOK_NO NOT LIKE 'A%' AND BOOK_NO <> '' AND FULL_NAME NOT LIKE '%INMATE%' AND FULL_NAME NOT IN ('')
    'and pay_frequency in (1,2)
    ')
    'group by BOOK_NO

    'select book_no,sum(checks),sum(expenses),sum(checks)-sum(expenses) as Diff from xxBalanceSystem
    'group by book_no
    'having sum(checks)-sum(expenses) <> 0


    Sub balancesys()
        'Create this table before running this.
        Dim sql As String = "select a.inmateid,a.deposits,a.expenses,a.Accruals,(a.deposits + a.Accruals) - expenses as diff ,b.Book_No,b.FirstName,b.LastName"
        sql += " from [vwCkFinal_InmateBalance] a,wrk_inmate b"
        sql += " where (a.deposits + a.Accruals) - a.expenses <> 0"
        sql += " and a.InmateID = b.InmateID"
        sql += " order by b.Book_No"

        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim expenses As Decimal = "0"
        Dim Income As Decimal = "0"
        Dim arrerage As Decimal = "0"
        Dim myDiff As Decimal = "0"
        Dim Book_no As String = ""
        Dim InmateID As String = ""

        Dim legacyExpense As Decimal = "0"
        Dim LegacyIncome As Decimal = "0"
        Dim LegacymyDiff As Decimal = "0"
        Label1.Text = ""

        For Each x As DataRow In dt.Rows
            Book_no = x("Book_No")
            expenses = x("Expenses")
            Income = x("Deposits")
            InmateID = x("InmateID")
            myDiff = x("diff")
            arrerage = x("Accruals")
            legacyExpense = "0"
            LegacyIncome = "0"


            sql = "select book_no,sum(checks) as checks,sum(expenses) as expenses,sum(checks)-sum(expenses) as Diff from xxBalanceSystem"
            sql += " where BOOK_NO = '" & Book_no & "'"
            sql += " group by book_no"
            Dim dt1 As DataTable = JNTS.QueryDataTable(sql, "Convert.dsn")

            For Each y As DataRow In dt1.Rows
                legacyExpense = y("checks")
                LegacyIncome = y("expenses")
                LegacymyDiff = y("Diff")
            Next


            If myDiff <> LegacymyDiff Then
                Dim incomediff As Decimal = "0"
                incomediff = Income - LegacyIncome

                Dim expensediff As Decimal = "0"
                expensediff = expenses - legacyExpense

                Label1.Text += InmateID & " - Income:  " & Income & " " & LegacyIncome & " " & incomediff & " ----- Expenses:  " & expenses & " " & legacyExpense & " " & expensediff & "<br>"
            End If

        Next

    End Sub

    Sub audit2()
        Dim sql As String = "select A.InmateID,A.Deposits,A.Expenses,A.Accruals, A.AccrualBalance,A.balance,B.Book_No,B.FirstName,B.LastName"
        sql += " from vwCkFinal_InmateBalance A,wrk_Inmate B"
        sql += " where A.AccrualBalance <> 0"
        sql += " and A.InmateID = B.InmateID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Dim expenses As Decimal = "0"
        Dim Income As Decimal = "0"
        Dim myDiff As Decimal = "0"
        Dim Book_no As String = ""
        Dim InmateID As String = ""

        Dim legacyExpense As Decimal = "0"
        Dim LegacyIncome As Decimal = "0"
        Dim LegacymyDiff As Decimal = "0"

        Label1.Text = ""

        For Each x As DataRow In dt.Rows
            Book_no = x("Book_No")
            expenses = x("Expenses")
            Income = x("Deposits")
            InmateID = x("InmateID")
            myDiff = x("balance")
            legacyExpense = "0"
            LegacyIncome = "0"





            sql = " select Sum(TRANS_AMT) "
            sql += " from tbltrans where book_no = '" & Book_no & "'"
            sql += " and TRANS_CODE not in ('C')"
            Try
                legacyExpense = JNTS.QuerySelectValue(sql, "Convert.dsn")
            Catch ex As Exception
                Label1.Text += InmateID & " expense - " & Book_no
            End Try



            sql = " select Sum(TRANS_AMT) "
            sql += " from tbltrans where book_no = '" & Book_no & "'"
            sql += " and TRANS_CODE in ('C')"
            Try
                LegacyIncome = JNTS.QuerySelectValue(sql, "Convert.dsn")
            Catch ex As Exception
                Label1.Text += InmateID & " Income - " & Book_no
            End Try



            LegacymyDiff = LegacyIncome - legacyExpense


            Dim diffFlag As String = "N"
            If expenses <> legacyExpense Then
                diffFlag = "Y"
            End If


            If Income <> LegacyIncome Then
                diffFlag = "Y"
            End If

            If myDiff <> LegacymyDiff Then
                diffFlag = "Y"
            End If

            If diffFlag = "Y" Then
                Dim incomediff As Decimal = "0"
                incomediff = Income - LegacyIncome

                Dim expensediff As Decimal = "0"
                expensediff = expenses - legacyExpense
                Label1.Text += InmateID & " - Income:  " & Income & " " & LegacyIncome & " " & incomediff & " ----- Expenses:  " & expenses & " " & legacyExpense & " " & expensediff & "<br>"
            End If



        Next


    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        balancesys()

       



    End Sub
End Class
