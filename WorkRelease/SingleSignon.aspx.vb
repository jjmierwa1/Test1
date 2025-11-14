
Partial Class SingleSignon
    Inherits System.Web.UI.Page

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If ConfigurationManager.AppSettings("DevelopmentEnviron") = "upgrade" Then
            Response.Redirect("ADLogin.aspx")
        End If

        Dim NetworkID As String = JNTS.ADNetworkID
        Dim Validate As String = ValidateUser(NetworkID)

        Label1.Text = "Network ID: " & NetworkID

        If Validate = "True" Then
            Response.Redirect("Default2.aspx")
        Else
            ' The user is in active directory but not in the leave system
            Response.Redirect("Adlogin.aspx")
        End If




    End Sub

    ' ////////// Is User authorized to access this application  ////////
    Function ValidateUser(ByVal lvUserID As String) As String
        Dim ValidUser As String = "False"

        Dim FirstName As String = ""
        Dim LastName As String = ""
        Dim UserId As String = ""
        Dim DBID As Integer = "0"
        Dim Instance As String = ""
        Dim UseAD As String = "Y"
        Dim myPass As String = ""


        Dim con As New tbl_sp_user("0", lvUserID)
        Try
            ' Dim con As sp_User = db.sp_User.FirstOrDefault(Function(m) m.LoginID = LCase(lvUserID))
            FirstName = con.FirstName
            DBID = con.UserDBID
            LastName = con.LastName
            UserId = con.LoginID
            UseAD = con.UseAD
            myPass = con.password

        Catch ex As Exception
            FirstName = ""
        End Try
       

        If FirstName = "" Then
            ValidUser = "False"

        Else
            ValidUser = "True"

            JNTS.CookieSet("WrkLogID", UserId, 0)
            JNTS.CookieSet("WrkUserName", FirstName & " " & LastName, 0)
            JNTS.CookieSet("WrkDBID", DBID, 0)
            Session("WrkDBID") = DBID
            Session("WrkLogID") = UserId

            '*********Update the login time********************
            con.LoginDTTM = Date.Now
            con.SaveChangesUpdate()

            'Dim UpdateRow As sp_User = db.sp_User.First(Function(m) m.UserDBID = DBID)
            'UpdateRow.LoginDTTM = Date.Now
            'db.SaveChanges()
            '*********Update the login time********************


        End If




        Return ValidUser
    End Function

End Class
