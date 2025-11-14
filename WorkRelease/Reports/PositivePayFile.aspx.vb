'///////////////////////////////////////////////////////////////////////////////////////////////////////////////
'Program created by Dan Cree on 11/17/2011
'This script pulls checks that need to be cleared at the bank from the workrelease database.  The file is created on the Peoplesoft
'Server and imported to Peoplesoft. The job in Peoplesoft that uses this file is sqr fcgwr100 and fcgwr150.
'The file is created at 1 pm and then imported to PS at 1:10pm.  After the file is imported it is then transmitted
'to the bank.
'A backup of the file is created in the ProgramHist folder at the time the file is created.
'Check the backup file in case a file could have been created on a day other than the normal check days.
'Checks are created on Monday and Thursday.
'This job runs every day.  A file is created only if there is more than 1 record in the vwPncDetail table. This table reflects
'check activity in the work release system.
'///////////////////////////////////////////////////////////////////////////////////////////////////////////////


Partial Class PositivePayFile
    Inherits System.Web.UI.Page

  

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        'ClearRegister()
        'Label1.Text = "Cleared"

        CreateFile("7770")

    End Sub

    Sub CreateFile(ByVal ProcessID As String)

        Dim q As New SysDefaults
        Dim CurTime As String = JNTS.FormatDate(Date.Now, "yyyymmdd")
        Dim FileName As String = "WR_PositivePay"
        Dim FileExt As String = ".txt"
        'Dim LocalFileLoc As String = "C:\Inetpub\wwwroot\DotNet\Workrelease\Database\" & FileName & FileExt
        Dim DestinationLoc As String = q.POSFileLoc & FileName & FileExt
        Dim DestinationBackupName As String = q.POSFileLoc & "ProgramHist\" & FileName & "_" & CurTime & FileExt
        Dim AcctNbr As String = q.POSAcctNbr
        Label1.Text = "dd" & q.POSFileLoc

        Try
            Dim filefolder As String = q.POSFileLoc & "ProgramHist"
            JNTS.DirectoryAction(filefolder, "create")
            '  JNTS.FileAction(filefolder, "create")
            JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)

        Catch ex As Exception

        End Try


        Dim StringToPad As String = " "
        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        Dim Sql As String = "SELECT	* FROM	VWCKFINAL_ACCTDETAIL WHERE	PROCESSID = @ProcessID"
        Dim Dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn", nvc)
        Dim RecdCnt As Integer = Dt.Rows.Count
        Dim CheckAmt As Integer = "0"
        Dim CurString As String = ""

        If RecdCnt > 0 Then 'This process only needs to run if checks are available.

            Try
                JNTS.FileAction(DestinationLoc, "delete")
            Catch ex As Exception

            End Try

            Dim ReportTotal As Integer = "0"

            Dim myDate As String = JNTS.FormatDate(Date.Now, "mm") & JNTS.FormatDate(Date.Now, "dd") & JNTS.FormatDate(Date.Now, "yyyy")
            Dim myHeader As String = AcctNbr & "H" & myDate & StringToPad.PadLeft(159, " ")



            JNTS.FileAction(DestinationLoc, "create")
            JNTS.FileAction(DestinationLoc, "append", "a", myHeader)
            Dim cnt As Integer = 0
            For Each x As DataRow In Dt.Rows
                cnt += 1
                CheckAmt = x("CkAmount") * 100
                ReportTotal += CheckAmt
                CurString = AcctNbr & "O" & JNTS.FormatPadDigits(x("CheckNbr"), "10") & JNTS.FormatPadDigits(CheckAmt, "12") & JNTS.FormatDate(x("CkDate"), "MM") & JNTS.FormatDate(x("CkDate"), "DD") & JNTS.FormatDate(x("CkDate"), "YYYY") & " " & UCase(Mid(x("ACCTNAME"), 1, 50))

                If cnt <= RecdCnt Then
                    JNTS.FileAction(DestinationLoc, "append", "a", CurString)
                End If


            Next

            Dim myFooter As String = AcctNbr & "T" & JNTS.FormatPadDigits(cnt, 10) & JNTS.FormatPadDigits(ReportTotal, 12) & StringToPad.PadLeft(145, " ")
            JNTS.FileAction(DestinationLoc, "append", "a", myFooter)


            ' JNTS.FileAction(DestinationLoc, "copy", "a", DestinationBackupName)

            Label1.Text = cnt
        End If



    End Sub

    Sub ClearRegister()
        Dim Sql As String = "update tblBankRef"
        Sql += " set transmitted = '1'"
        Sql += " where transmitted = '0'"
        JNTS.QueryExec(Sql, "db.dsn")


    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Try
        '    Dim filefolder As String = x.POSAcctNbr & "ProgramHist"
        '    JNTS.FileAction(filefolder, "create")
        'Catch ex As Exception

        'End Try

        'CreateFile("7770", AcctNbr)
        ' ClearRegister()

    End Sub

End Class
