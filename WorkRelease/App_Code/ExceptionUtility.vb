Imports Microsoft.VisualBasic
Imports System
Imports System.IO
Imports System.Web
Imports System.Diagnostics


Public Class ExceptionUtility
    ' All methods are static, so this can be private 
    Private Sub New()
        MyBase.New()
    End Sub


    Public Shared Sub LogEventLog(ByVal exc As Exception, ByVal source As String)
        Dim sSource As String
        Dim sLog As String
        Dim sEvent As String
        Dim sMachine As String

        sSource = source
        sLog = "Application"
        sEvent = "Sample Event"
        sMachine = "."

        If Not System.Diagnostics.EventLog.SourceExists(sSource, sMachine) Then
            System.Diagnostics.EventLog.CreateEventSource(sSource, sLog)
        End If

        Dim ELog As New EventLog(sLog, sMachine, sSource)
        ' ELog.WriteEntry(sEvent)
        ELog.WriteEntry(exc.Message, EventLogEntryType.Error, 5534, CType(3, Short))

    End Sub

    ' Log an Exception 
    Public Shared Sub LogException(ByVal exc As Exception, ByVal source As String)
        ' Include enterprise logic for logging exceptions 
        ' Get the absolute path to the log file 
        Dim logFile = "App_Errors/ErrorLog.txt"
        logFile = HttpContext.Current.Server.MapPath(logFile)

        ' Open the log file for append and write the log 
        Dim sw = New StreamWriter(logFile, True)
        sw.WriteLine("**** " & DateTime.Now & " ****")
        If exc.InnerException IsNot Nothing Then
            sw.Write("Inner Exception Type: ")
            sw.WriteLine(exc.InnerException.GetType.ToString)
            sw.Write("Inner Exception: ")
            sw.WriteLine(exc.InnerException.Message)
            sw.Write("Inner Source: ")
            sw.WriteLine(exc.InnerException.Source)
            If exc.InnerException.StackTrace IsNot Nothing Then
                sw.WriteLine("Inner Stack Trace: ")
                sw.WriteLine(exc.InnerException.StackTrace)
            End If
        End If
        sw.Write("Exception Type: ")
        sw.WriteLine(exc.GetType.ToString)
        sw.WriteLine("Exception: " & exc.Message)
        ' sw.WriteLine("Exception2: " & Err.Description)
        sw.WriteLine("Exception3: " & exc.GetBaseException.ToString)
        Dim stringlen As Integer = JNTS.FindInString(exc.GetBaseException.ToString, "at ")
        sw.WriteLine("Exception4: " & Mid(exc.GetBaseException.ToString, 1, stringlen - 1))
        sw.WriteLine("Source: " & source)
        If exc.StackTrace IsNot Nothing Then
            sw.WriteLine("Stack Trace: ")
            sw.WriteLine(exc.StackTrace)
        End If
        sw.Write("User Name: " & JNTS.CookieGetValue("WrkUserName") & vbLf)
        sw.WriteLine("Database ID: " & JNTS.CookieGetValue("WrkLogID") & vbLf)
        sw.WriteLine()
        sw.Close()
    End Sub

    ' Notify System Operators about an exception 
    Public Shared Sub NotifySystemOps(ByVal exc As Exception)
        ' Include code for notifying IT system operators 
        Dim con As New SysDefaults
        Dim emailserver As String = "mail.nt1.local"
        Dim emailfrom As String = con.EmailFrom
        Dim emailTo As String = "dcree@frederickcountymd.gov"
        Dim EmailSubject As String = "Work Release Error"
        Dim body As String = ""
        body += "An error was created in the Work Release system.<br><br>The error was created by " & JNTS.CookieGetValue("WrkUserName")
        body += "<br><br>Here is the message that was created:<br><br>" & exc.GetBaseException.ToString

        Dim filepath As String = "http://" & HttpContext.Current.Request.Url.Host & "" & HttpContext.Current.Request.ApplicationPath & "/app_errors/errorlog.txt"

        body += "<br><br>More information is in the ErrorLog.txt file<br><br><a href=" & filepath & ">Click to view log</a>"

        JNTS.Email(emailTo, emailfrom, EmailSubject, body, emailserver)

    End Sub
End Class
