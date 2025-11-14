<%@ Application Language="VB" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
    End Sub
    
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
    End Sub
     
    'Sub test()
    '    ' Get the exception object.
    '    Dim exc As Exception = Server.GetLastError
    '    ' Log the exception and notify system operators
    '    ExceptionUtility.LogException(exc, "WorkRelease")
    '    ' ExceptionUtility.LogEventLog(exc, "WorkRelease")
    '    ExceptionUtility.NotifySystemOps(exc)
        
        
    '    ' Handle HTTP errors.
    '    If (exc.GetType Is GetType(HttpException)) Then
    '        If exc.Message.Contains("NoCatch") Or exc.Message.Contains("maxUrlLength") Then
    '            Return
    '        End If

    '        'Redirect HTTP errors to HttpError page
    '        Server.Transfer("HTTPErrorPage.aspx?error=http")
    '    End If

    '    Server.Transfer("HTTPErrorPage.aspx?error=all")

       

    '    ' Clear the error from the server
    '    Server.ClearError()
    'End Sub
    
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs

        ' Get the exception object.
        'Dim exc As Exception = Server.GetLastError
        '' Log the exception and notify system operators
        'ExceptionUtility.LogException(exc, "WorkRelease")
        '' ExceptionUtility.LogEventLog(exc, "WorkRelease")
        'ExceptionUtility.NotifySystemOps(exc)
        
        
        '' Handle HTTP errors.
        'If (exc.GetType Is GetType(HttpException)) Then
        '    If exc.Message.Contains("NoCatch") Or exc.Message.Contains("maxUrlLength") Then
        '        Return
        '    End If

        '    'Redirect HTTP errors to HttpError page
        '    Server.Transfer("HTTPErrorPage.aspx?error=http")
        'End If

        'Server.Transfer("HTTPErrorPage.aspx?error=all")

       

        '' Clear the error from the server
        'Server.ClearError()
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a new session is started
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a session ends. 
        ' Note: The Session_End event is raised only when the sessionstate mode
        ' is set to InProc in the Web.config file. If session mode is set to StateServer 
        ' or SQLServer, the event is not raised.
    End Sub
    
      
    Protected Sub Application_PostRequestHandlerExecute(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim TestIP As String = JustInTimeSolutions.Support.Debug.RunDebugger()
        If TestIP = "True" Then
            
       
            Dim Appdebugger As String = "N"

            Dim myDataSet As New DataSet()
            myDataSet.ReadXml(JustInTimeSolutions.Support.Debug.DebugFileLoc)

            Dim ds As DataSet = myDataSet
            Dim dt As DataTable

            dt = ds.Tables(0)

            For Each dr In dt.Rows
                Appdebugger = dr("Debugging")
            Next

            If Appdebugger = "Y" Then
 					JustInTimeSolutions.Support.Debug.Add("SessionVariables", JustInTimeSolutions.Support.Debug.SessionVariables)
					JustInTimeSolutions.Support.Debug.Add("RequestCookies", JustInTimeSolutions.Support.Debug.RequestCookies)
					JustInTimeSolutions.Support.Debug.Add("ServerVariables", JustInTimeSolutions.Support.Debug.ServerVariables)
					JustInTimeSolutions.Support.Debug.Add("RequestForms", JustInTimeSolutions.Support.Debug.RequestForms)
					JustInTimeSolutions.Support.Debug.Add("QueryString", JustInTimeSolutions.Support.Debug.QueryString)
					JNTS.CookieSet("QueryDebug", "True")
                
                Response.Write(JustInTimeSolutions.Support.Debug.Show)
                JustInTimeSolutions.Support.Debug.Clear()
            End If
        
        End If
        

    End Sub


</script>