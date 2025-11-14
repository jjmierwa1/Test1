
Partial Class xxtest34
    Inherits System.Web.UI.Page




    Sub EmailNotification()
        Dim SQL As String = "select distinct FIRSTNAME,EMAIL from PAYADVICE_EMAIL_AUDIT where EMAILTIME > '2015-07-29'"
        SQL += " and EMAIL not in (select DISTINCT EMAIL from PAYADVICE_EMAIL_AUDIT where EMAILTIME > '2015-07-29' AND EMAIL LIKE '%frederickcountymd.gov')"
        ' SQL += " AND EMPID In ('1003920','1005137')"
        Dim DT As DataTable = JNTS.QueryDataTable(SQL, "time.dsn")
        'nt1s21z

        Dim EFrom As String = "Payroll@frederickcountymd.gov"
        Dim Subject As String = "e-PayStub Information for the pay check date of 07/23/2015"
        Dim EmailTo As String = "dcree@frederickcountymd.gov,dwcree@nipdal.com"
        Dim mServer As String = "mail.nt1.local"
        Dim Body As String = ""

        Dim con As New SysDefaults
        mServer = con.EmailServer

        For Each x As DataRow In DT.Rows
            EmailTo = x("EMAIL")
            ' Console.WriteLine(x("EMAIL"))
            Label1.Text += x("EMAIL") & "<br>"
            Body = ""
            Body += x("FIRSTNAME") & ",<br><br>"
            Body += "Please disregard the e-PayStub you received yesterday.  It is a duplicate of last week’s e-PayStub and was sent out in error as a result of testing that occurred earlier in the day. I am sorry to say that you did not get paid a second time.<br><br>"
            Body += " I apologize for any inconvenience.<br><br>"
            Body += " Dan Cree<br>"
            Body += " Software Programmer<br>"
            Body += " X11510()<br>"
            JustInTimeSolutions.Functions.JNTS.Email(EmailTo, EFrom, Subject, Body, mServer)
        Next

       


        'For Each x As DataRow In DT.Rows
        '    EmailTo = x("EMAIL")
        '    Console.WriteLine(x("EMAIL"))
        '    Body = ""
        '    Body += x("FIRSTNAME") & ",<br><br>"
        '    Body += "Please disregard the e-PayStub you received this evening.  It is a duplicate of last week’s e-PayStub and was sent out in error as a result of testing that occurred earlier in the day. I am sorry to say that you did not get paid a second time.<br><br>"
        '    Body += " I apologize for any inconvenience.<br><br>"
        '    Body += " Dan Cree<br>"
        '    Body += " Software Programmer<br>"
        '    Body += " X11510()<br>"
        '    JustInTimeSolutions.Functions.JNTS.Email(EmailTo, EFrom, Subject, Body, Server)
        'Next

        'EmailTo = "dcree@frederickcountymd.gov,dwcree@nipdal.com,dwcree@gmail.com"
        'Body = ""
        'Body += "Test17,<br><br>"
        'Body += "Please disregard the e-PayStub you received this evening.  It is a duplicate of last week’s e-PayStub and was sent out in error as a result of testing that occurred earlier in the day. I am sorry to say that you did not get paid a second time.<br><br>"
        'Body += " I apologize for any inconvenience.<br><br>"
        'Body += " Dan Cree<br>"
        'Body += " Software Programmer<br>"
        'Body += " X11510()<br>"
        'JustInTimeSolutions.Functions.JNTS.Email(EmailTo, EFrom, Subject, Body, mServer)
        'Label1.Text += "Test 1"


        'EmailTo = "dwcree@nipdal.com"
        'Body = ""
        'Body += "Test27,<br><br>"
        'Body += "Please disregard the e-PayStub you received this evening.  It is a duplicate of last week’s e-PayStub and was sent out in error as a result of testing that occurred earlier in the day. I am sorry to say that you did not get paid a second time.<br><br>"
        'Body += " I apologize for any inconvenience.<br><br>"
        'Body += " Dan Cree<br>"
        'Body += " Software Programmer<br>"
        'Body += " X11510()<br>"
        'JustInTimeSolutions.Functions.JNTS.Email(EmailTo, EFrom, Subject, Body, mServer)
        'Label1.Text += "Test 2"

        'EmailTo = "dwcree@gmail.com"
        'Body = ""
        'Body += "Test37,<br><br>"
        'Body += "Please disregard the e-PayStub you received this evening.  It is a duplicate of last week’s e-PayStub and was sent out in error as a result of testing that occurred earlier in the day. I am sorry to say that you did not get paid a second time.<br><br>"
        'Body += " I apologize for any inconvenience.<br><br>"
        'Body += " Dan Cree<br>"
        'Body += " Software Programmer<br>"
        'Body += " X11510()<br>"
        'JustInTimeSolutions.Functions.JNTS.Email(EmailTo, EFrom, Subject, Body, mServer)
        'Label1.Text += "Test 3"

        'EmailTo = "dcree@frederickcountymd.gov"
        'Body = ""
        'Body += "Test47,<br><br>"
        'Body += "Please disregard the e-PayStub you received this evening.  It is a duplicate of last week’s e-PayStub and was sent out in error as a result of testing that occurred earlier in the day. I am sorry to say that you did not get paid a second time.<br><br>"
        'Body += " I apologize for any inconvenience.<br><br>"
        'Body += " Dan Cree<br>"
        'Body += " Software Programmer<br>"
        'Body += " X11510()<br>"
        'JustInTimeSolutions.Functions.JNTS.Email(EmailTo, EFrom, Subject, Body, mServer)
        'Label1.Text += "Test 4"



    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        EmailNotification()

    End Sub



    Public Shared Function Email(ByVal EmailTo As String, ByVal EmailFrom As String, ByVal EmailSubject As String, ByVal EmailBody As String, ByVal EmailServer As String, Optional ByVal EmailCC As String = "", Optional ByVal MyAttachment As String = "", Optional ByVal ServerPort As String = "25") As Object
        '!!! UPDATE THIS VALUE TO YOUR EMAIL ADDRESS
        Dim Status As String = "Sent"
        'Const Subject As String = "Open Pluto Requests"



        '(1) Create the MailMessage instance
        Dim mm As New MailMessage()

        '(2) Assign the MailMessage's properties
        ' Dim x As New EmailAddress

        mm.To.Add(EmailTo)
        mm.From = New MailAddress(EmailFrom)
        mm.Subject = EmailSubject
        mm.Body = EmailBody
        mm.IsBodyHtml = True
        mm.Priority = MailPriority.Normal


        If EmailCC <> "" Then
            mm.CC.Add(EmailCC)
        End If

        'mm.Bcc.Add("dcree@test.com")

        If Not String.IsNullOrEmpty(MyAttachment) Then

            For Each c As String In Split(MyAttachment, ",")
                mm.Attachments.Add(New Attachment(c))
            Next

            ' mm.Attachments.Add(New Attachment(MyAttachment))
        End If

        'If ConfigurationManager.AppSettings("ReturnReciept") = "Y" Then
        '    'Set this value in the web config.  Requirement that person sending email get notification that it was read.
        '    mm.Headers.Add("Return-Receipt-To", mm.From.Address)
        '    mm.Headers.Add("Disposition-Notification-To", mm.From.Address)
        'End If


        '(3) Create the SmtpClient object
        Dim smtp As New SmtpClient()
        If String.IsNullOrEmpty(ServerPort) Then
            smtp.Port = 25
        Else
            smtp.Port = ServerPort
        End If

        smtp.Host = EmailServer

        '(4) Send the MailMessage (will use the Web.config settings)

        'Dim SMTPUserInfo As New System.Net.NetworkCredential("dwcree@justntimesolutions.com", "daihatsu")
        'smtp.UseDefaultCredentials = False
        'smtp.Credentials = SMTPUserInfo
        smtp.Send(mm)
        Status = "Message was sent successfully!"


        Return Status

    End Function
End Class
