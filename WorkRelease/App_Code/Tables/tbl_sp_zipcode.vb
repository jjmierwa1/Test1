Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_sp_zipcode
    Private _ZipID As String = ""
    Private _ZipCode As String = ""
    Private _City As String = ""
    Private _State As String = ""
    Private _Type As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String, ByVal Zipcode As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", Zipcode)
        Dim sql As String = "Select * from sp_zipcode where Zipcode = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _ZipID = x("ZipID")
            _ZipCode = x("ZipCode")
            _City = x("City")
            _State = x("State")
            _Type = x("Type")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from sp_zipcode where ZipID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _ZipID = x("ZipID")
            _ZipCode = x("ZipCode")
            _City = x("City")
            _State = x("State")
            _Type = x("Type")
        Next

        _isChanged = False


    End Sub

    Public Property ZipID() As String
        Set(value As String)
            If Me._ZipID <> value Then
                _ZipID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ZipID
        End Get
    End Property

    Public Property ZipCode() As String
        Set(value As String)
            If Me._ZipCode <> value Then
                _ZipCode = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ZipCode
        End Get
    End Property

    Public Property City() As String
        Set(value As String)
            If Me._City <> value Then
                _City = value
                _isChanged = True
            End If
        End Set
        Get
            Return _City
        End Get
    End Property

    Public Property State() As String
        Set(value As String)
            If Me._State <> value Then
                _State = value
                _isChanged = True
            End If
        End Set
        Get
            Return _State
        End Get
    End Property

    Public Property Type() As String
        Set(value As String)
            If Me._Type <> value Then
                _Type = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Type
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ZipCode", ZipCode)
        nvc.Add("@City", City)
        nvc.Add("@State", State)
        nvc.Add("@Type", Type)

        sql = "Insert into sp_zipcode("
        sql += "ZipCode,City,State,Type) Values ("
        sql += "@ZipCode,@City,@State,@Type)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ZipID", ZipID)
        nvc.Add("@ZipCode", ZipCode)
        nvc.Add("@City", City)
        nvc.Add("@State", State)
        nvc.Add("@Type", Type)

        sql = "Update sp_zipcode set "
        sql += "ZipCode = @ZipCode,City = @City,State = @State,Type = @Type where ZipID = @ZipID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
