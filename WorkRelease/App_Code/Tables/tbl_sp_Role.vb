Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_sp_Role
    Private _RoleDBID As String = ""
    Private _UserDBId As String = ""
    Private _RoleName As String = ""
    Private _instance As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from sp_Role where RoleDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RoleDBID = x("RoleDBID")
            _UserDBId = x("UserDBId")
            _RoleName = x("RoleName")
            _instance = x("instance")
        Next

        _isChanged = False


    End Sub

    Public Property RoleDBID() As String
        Set(value As String)
            If Me._RoleDBID <> value Then
                _RoleDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _RoleDBID
        End Get
    End Property

    Public Property UserDBId() As String
        Set(value As String)
            If Me._UserDBId <> value Then
                _UserDBId = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UserDBId
        End Get
    End Property

    Public Property RoleName() As String
        Set(value As String)
            If Me._RoleName <> value Then
                _RoleName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _RoleName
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




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@UserDBId", UserDBId)
        nvc.Add("@RoleName", RoleName)
        nvc.Add("@instance", instance)

        sql = "Insert into sp_Role("
        sql += "UserDBId,RoleName,instance) Values ("
        sql += "@UserDBId,@RoleName,@instance)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@RoleDBID", RoleDBID)
        nvc.Add("@UserDBId", UserDBId)
        nvc.Add("@RoleName", RoleName)
        nvc.Add("@instance", instance)

        sql = "Update sp_Role set "
        sql += "UserDBId = @UserDBId,RoleName = @RoleName,instance = @instance where RoleDBID = @RoleDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
