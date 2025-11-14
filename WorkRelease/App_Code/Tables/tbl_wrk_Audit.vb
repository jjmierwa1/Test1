Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_Audit
    Private _AuditID As String = ""
    Private _TableName As String = ""
    Private _LineID As String = ""
    Private _FieldName As String = ""
    Private _OldValue As String = ""
    Private _NewValue As String = ""
    Private _EffDate As String = ""
    Private _UpDtBy As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Audit where AuditID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _AuditID = x("AuditID")
            _TableName = x("TableName")
            _LineID = x("LineID")
            _FieldName = x("FieldName")
            _OldValue = x("OldValue")
            _NewValue = x("NewValue")
            _EffDate = x("EffDate")
            _UpDtBy = x("UpDtBy")
        Next

        _isChanged = False


    End Sub

    Public Property AuditID() As String
        Set(value As String)
            If Me._AuditID <> value Then
                _AuditID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AuditID
        End Get
    End Property

    Public Property TableName() As String
        Set(value As String)
            If Me._TableName <> value Then
                _TableName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TableName
        End Get
    End Property

    Public Property LineID() As String
        Set(value As String)
            If Me._LineID <> value Then
                _LineID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _LineID
        End Get
    End Property

    Public Property FieldName() As String
        Set(value As String)
            If Me._FieldName <> value Then
                _FieldName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _FieldName
        End Get
    End Property

    Public Property OldValue() As String
        Set(value As String)
            If Me._OldValue <> value Then
                _OldValue = value
                _isChanged = True
            End If
        End Set
        Get
            Return _OldValue
        End Get
    End Property

    Public Property NewValue() As String
        Set(value As String)
            If Me._NewValue <> value Then
                _NewValue = value
                _isChanged = True
            End If
        End Set
        Get
            Return _NewValue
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

    Public Property UpDtBy() As String
        Set(value As String)
            If Me._UpDtBy <> value Then
                _UpDtBy = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UpDtBy
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@TableName", TableName)
        nvc.Add("@LineID", LineID)
        nvc.Add("@FieldName", FieldName)
        nvc.Add("@OldValue", OldValue)
        nvc.Add("@NewValue", NewValue)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@UpDtBy", UpDtBy)

        sql = "Insert into wrk_Audit("
        sql += "TableName,LineID,FieldName,OldValue,NewValue,EffDate,UpDtBy) Values ("
        sql += "@TableName,@LineID,@FieldName,@OldValue,@NewValue,@EffDate,@UpDtBy)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@AuditID", AuditID)
        nvc.Add("@TableName", TableName)
        nvc.Add("@LineID", LineID)
        nvc.Add("@FieldName", FieldName)
        nvc.Add("@OldValue", OldValue)
        nvc.Add("@NewValue", NewValue)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@UpDtBy", UpDtBy)

        sql = "Update wrk_Audit set "
        sql += "TableName = @TableName,LineID = @LineID,FieldName = @FieldName,OldValue = @OldValue,NewValue = @NewValue,EffDate = @EffDate,UpDtBy = @UpDtBy where AuditID = @AuditID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
