Imports System.Data

Partial Class AdLogin
    Inherits System.Web.UI.Page


    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            '///////////////// This deletes all the cookies that have been set for this program ///////////////////////////////////
            '////////////////////It is not necessary to delete each cookie set.  This handles all of them./////////////////////////
            JNTS.CookieClearAll()

            'Dim a As Array = Split(User.Identity.Name, "\")
            'Dim name As String = a(a.Length - 1) ' This gets the last element of the array.
            'txtUserName.Text = name

            txtUserName.Text = JNTS.ADNetworkID

        End If


        'If Page.Request.QueryString("error") = "yes" Then
        '    lblMessage.Text = Page.Request.QueryString("message")
        'End If

        txtUserName.Focus()

    End Sub

    Protected Sub cmdLogin_Click(ByVal sender As Object, ByVal e As EventArgs) Handles cmdLogin.Click

        ' //////  first use active directory to login then ValidateUser
        ' //////  to determine if he/she should have access to the application
        Try

            'Trace.Warn("START")
            lblMessage.Text = ""

            If ConfigurationManager.AppSettings("DevelopmentEnviron") = "No" Then 'This variable is set in the web config.  Set to Yes if in production or wanting to authenticate against active directory.
                'log onto active directory.  LogonUser is the function above.  It appears the variables are passed in order above.
                Dim x As New SysDefaults
                Dim Domain As String = x.Domain
                Dim DomainPath As String = x.DomainPath

                Dim adu As New JNTS.Authenticate(Domain, txtUserName.Text, txtPassword.Text, "LDAP://" & DomainPath & "")

                If adu.IsAuthenticated = True Then
                    'the validateuser function runs the program below to get login information about the user.
                    If ValidateUser(Trim(txtUserName.Text)) = True Then
                        Response.Redirect("Default2.aspx")
                    Else
                        lblMessage.Text = "Invalid Program Credentials: Please try again"
                    End If
                ElseIf CheckNonAD(txtUserName.Text, txtPassword.Text) = "True" Then
                    If ValidateUser(Trim(txtUserName.Text)) = True Then
                        Response.Redirect("Default2.aspx")
                    Else
                        lblMessage.Text = "Invalid Program Credentials: Please try again"
                    End If

                Else
                    lblMessage.Text = "Invalid Network Credentials: Please try again"
                End If

            Else
                Dim retstring As String = ValidateUser(Trim(txtUserName.Text))
                If retstring = "True" Then
                    Response.Redirect("Default2.aspx")

                Else
                    'Response.Redirect("AdLogin3.aspx")
                    lblMessage.Text = "Invalid Program Credentials: Please try again."

                End If

            End If



        Catch ex As Exception
            lblMessage.Text = ex.ToString
        End Try

    End Sub

    Function CheckNonAD(ByVal UserID As String, ByVal Password As String) As String
        Dim ValidUser As String = "False"
        Dim UseAd As String = "Y"
        Dim myDBPassword As String = "xx"
        Dim TypedPassord As String = SysFunctions.EncBU(Password)

        Dim con As New tbl_sp_user("0", UserID)
        Try
            ' Dim con As New sp_User
            ' Dim query = From m In db.sp_User Where m.LoginID = Trim(UserID) Select m
            myDBPassword = con.password
            UseAd = con.UseAD
        Catch ex As Exception
            UseAd = "Y"
            myDBPassword = "YY"
        End Try

        If UseAd = "N" Then
            If TypedPassord = myDBPassword Then
                ValidUser = "True"
            End If
        End If

        Return ValidUser
    End Function

    ' ////////// Is User authorized to access this application  ////////
    Function ValidateUser(ByVal lvUserID As String) As String
        Dim ValidUser As String = "False"

        '************Get the Employee Record******************
        Dim FirstName As String = ""
        Dim LastName As String = ""
        Dim UserId As String = ""
        Dim DBID As Integer = "0"
        Dim Instance As String = ""
        Dim UseAD As String = "Y"
        Dim myPass As String = ""
        Dim con As New tbl_sp_user("0", lvUserID)

        Try
            'Method 3
            'Dim sql As String = "select * from sp_user where loginid = '" & Trim(lvUserID) & "'"
            'Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

            ' Method 2
            ' Dim query = From m In db.sp_User Where m.LoginID = LCase(lvUserID) Select m
            'FirstName = query.First.FirstName
            'LastName = query.First.LastName
            'UserId = query.First.LoginID
            'DBID = query.First.UserDBID
            'Instance = query.First.instance
            'UseAD = query.First.UseAD
            'myPass = query.First.password

            'Method 1 This is strongly typed.
            'Dim con As sp_User = db.sp_User.FirstOrDefault(Function(m) m.LoginID = LCase(lvUserID))
            FirstName = con.FirstName
            DBID = con.UserDBID
            LastName = con.LastName
            UserId = con.LoginID
            UseAD = con.UseAD
            myPass = con.password

           


        Catch ex As Exception
            FirstName = ""
        End Try
        '************Get the Employee Record******************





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
