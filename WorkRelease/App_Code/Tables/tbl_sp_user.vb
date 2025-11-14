Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_sp_user
    Private _UserDBID As String = ""
    Private _LoginID As String = ""
    Private _Empid As String = ""
    Private _FirstName As String = ""
    Private _LastName As String = ""
    Private _DeptID As String = ""
    Private _Status As String = ""
    Private _Email As String = ""
    Private _Phone As String = ""
    Private _EffDate As String = ""
    Private _LoginDTTM As String = Date.Now
    Private _instance As String = ""
    Private _UseAD As String = ""
    Private _password As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New(ByVal TableID As String, ByVal LoginID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", LoginID)
        Dim sql As String = "Select * from sp_user where LoginID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _UserDBID = x("UserDBID")
            _LoginID = x("LoginID")
            _Empid = x("Empid")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _DeptID = x("DeptID")
            _Status = x("Status")
            _Email = x("Email")
            _Phone = x("Phone")
            _EffDate = x("EffDate")
            If IsDBNull(x("LoginDTTM")) = False Then
                _LoginDTTM = x("LoginDTTM")
            Else
                _LoginDTTM = ""
            End If

            _instance = x("instance")
            _UseAD = x("UseAD")
            _password = x("password")
        Next

        _isChanged = False


    End Sub

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from sp_user where UserDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _UserDBID = x("UserDBID")
            _LoginID = x("LoginID")
            _Empid = x("Empid")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _DeptID = x("DeptID")
            _Status = x("Status")
            _Email = x("Email")
            _Phone = x("Phone")
            _EffDate = x("EffDate")
            If IsDBNull(x("LoginDTTM")) = False Then
                _LoginDTTM = x("LoginDTTM")
            Else
                _LoginDTTM = ""
            End If
            _instance = x("instance")
            _UseAD = x("UseAD")
            _password = x("password")
        Next

        _isChanged = False


    End Sub

    Public Property UserDBID() As String
        Set(value As String)
            If Me._UserDBID <> value Then
                _UserDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UserDBID
        End Get
    End Property

    Public Property LoginID() As String
        Set(value As String)
            If Me._LoginID <> value Then
                _LoginID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _LoginID
        End Get
    End Property

    Public Property Empid() As String
        Set(value As String)
            If Me._Empid <> value Then
                _Empid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Empid
        End Get
    End Property

    Public Property FirstName() As String
        Set(value As String)
            If Me._FirstName <> value Then
                _FirstName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _FirstName
        End Get
    End Property

    Public Property LastName() As String
        Set(value As String)
            If Me._LastName <> value Then
                _LastName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _LastName
        End Get
    End Property

    Public Property DeptID() As String
        Set(value As String)
            If Me._DeptID <> value Then
                _DeptID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DeptID
        End Get
    End Property

    Public Property Status() As String
        Set(value As String)
            If Me._Status <> value Then
                _Status = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Status
        End Get
    End Property

    Public Property Email() As String
        Set(value As String)
            If Me._Email <> value Then
                _Email = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Email
        End Get
    End Property

    Public Property Phone() As String
        Set(value As String)
            If Me._Phone <> value Then
                _Phone = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Phone
        End Get
    End Property

    Public Property EffDate() As String
        Set(value As String)
            If Me._EffDate <> value Then
                _EffDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _EffDate
        End Get
    End Property

    Public Property LoginDTTM() As String
        Set(value As String)
            If Me._LoginDTTM <> value Then
                _LoginDTTM = value
                _isChanged = True
            End If
        End Set
        Get
            Return _LoginDTTM
        End Get
    End Property

    Public Property instance() As String
        Set(value As String)
            If Me._instance <> value Then
                _instance = value
                _isChanged = True
            End If
        End Set
        Get
            Return _instance
        End Get
    End Property

    Public Property UseAD() As String
        Set(value As String)
            If Me._UseAD <> value Then
                _UseAD = value
            ElseIf value = "" Then
                _UseAD = "Y"
            ElseIf value Is Nothing Then
                _UseAD = "Y"
            Else
                _UseAD = value
            End If

            _isChanged = True

        End Set
        Get
            Return _UseAD
        End Get
    End Property

    Public Property password() As String
        Set(value As String)
            If Me._password <> value Then
                _password = value
                _isChanged = True
            End If
        End Set
        Get
            Return _password
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@LoginID", LoginID)
        nvc.Add("@Empid", Empid)
        nvc.Add("@FirstName", FirstName)
        nvc.Add("@LastName", LastName)
        nvc.Add("@DeptID", DeptID)
        nvc.Add("@Status", Status)
        nvc.Add("@Email", Email)
        nvc.Add("@Phone", Phone)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@LoginDTTM", LoginDTTM)
        nvc.Add("@instance", instance)
        nvc.Add("@UseAD", UseAD)
        nvc.Add("@password", password)

        sql = "Insert into sp_user("
        sql += "LoginID,Empid,FirstName,LastName,DeptID,Status,Email,Phone,EffDate,LoginDTTM,instance,UseAD,password) Values ("
        sql += "@LoginID,@Empid,@FirstName,@LastName,@DeptID,@Status,@Email,@Phone,@EffDate,@LoginDTTM,@instance,@UseAD,@password)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@UserDBID", UserDBID)
        nvc.Add("@LoginID", LoginID)
        nvc.Add("@Empid", Empid)
        nvc.Add("@FirstName", FirstName)
        nvc.Add("@LastName", LastName)
        nvc.Add("@DeptID", DeptID)
        nvc.Add("@Status", Status)
        nvc.Add("@Email", Email)
        nvc.Add("@Phone", Phone)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@LoginDTTM", LoginDTTM)
        nvc.Add("@instance", instance)
        nvc.Add("@UseAD", UseAD)
        nvc.Add("@password", password)

        sql = "Update sp_user set "
        sql += "LoginID = @LoginID,Empid = @Empid,FirstName = @FirstName,LastName = @LastName,DeptID = @DeptID,Status = @Status,Email = @Email,Phone = @Phone,EffDate = @EffDate,LoginDTTM = @LoginDTTM,instance = @instance,UseAD = @UseAD,password = @password where UserDBID = @UserDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
end class
