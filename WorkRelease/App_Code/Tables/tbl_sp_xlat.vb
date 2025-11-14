Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_sp_xlat
    Private _XlatDBID As String = ""
    Private _Instance As String = ""
    Private _TranslateName As String = ""
    Private _Description As String = ""
    Private _Value_Text As String = ""
    Private _Value_Number As String = ""
    Private _Value_Integer As String = ""
    Private _Value_Longtext As String = ""
    Private _OrderByNbr As String = ""
    Private _Lstupdt As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal Translatename As String, ByVal Description As String)
        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", Translatename)
        nvc.Add("@Description", Description)
        Dim sql As String = "Select * from sp_xlat where TranslateName = @tableid and Description = @Description"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _XlatDBID = x("XlatDBID")
            _Instance = x("Instance")
            _TranslateName = x("TranslateName")
            _Description = x("Description")
            _Value_Text = x("Value_Text")
            _Value_Number = x("Value_Number")
            _Value_Integer = x("Value_Integer")
            _Value_Longtext = x("Value_Longtext")
            _OrderByNbr = x("OrderByNbr")
            _Lstupdt = x("Lstupdt")
        Next

    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from sp_xlat where XlatDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _XlatDBID = x("XlatDBID")
            _Instance = x("Instance")
            _TranslateName = x("TranslateName")
            _Description = x("Description")
            _Value_Text = x("Value_Text")
            _Value_Number = x("Value_Number")
            _Value_Integer = x("Value_Integer")
            _Value_Longtext = x("Value_Longtext")
            _OrderByNbr = x("OrderByNbr")
            _Lstupdt = x("Lstupdt")
        Next

        _isChanged = False


    End Sub

    Public Property XlatDBID() As String
        Set(value As String)
            If Me._XlatDBID <> value Then
                _XlatDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _XlatDBID
        End Get
    End Property

    Public Property Instance() As String
        Set(value As String)
            If Me._Instance <> value Then
                _Instance = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Instance
        End Get
    End Property

    Public Property TranslateName() As String
        Set(value As String)
            If Me._TranslateName <> value Then
                _TranslateName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TranslateName
        End Get
    End Property

    Public Property Description() As String
        Set(value As String)
            If Me._Description <> value Then
                _Description = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Description
        End Get
    End Property

    Public Property Value_Text() As String
        Set(value As String)
            If Me._Value_Text <> value Then
                _Value_Text = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Value_Text
        End Get
    End Property

    Public Property Value_Number() As String
        Set(value As String)
            If Me._Value_Number <> value Then
                _Value_Number = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Value_Number
        End Get
    End Property

    Public Property Value_Integer() As String
        Set(value As String)
            If Me._Value_Integer <> value Then
                _Value_Integer = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Value_Integer
        End Get
    End Property

    Public Property Value_Longtext() As String
        Set(value As String)
            If Me._Value_Longtext <> value Then
                _Value_Longtext = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Value_Longtext
        End Get
    End Property

    Public Property OrderByNbr() As String
        Set(value As String)
            If Me._OrderByNbr <> value Then
                _OrderByNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _OrderByNbr
        End Get
    End Property

    Public Property Lstupdt() As String
        Set(value As String)
            If Me._Lstupdt <> value Then
                _Lstupdt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Lstupdt
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@Instance", Instance)
        nvc.Add("@TranslateName", TranslateName)
        nvc.Add("@Description", Description)
        nvc.Add("@Value_Text", Value_Text)
        nvc.Add("@Value_Number", Value_Number)
        nvc.Add("@Value_Integer", Value_Integer)
        nvc.Add("@Value_Longtext", Value_Longtext)
        nvc.Add("@OrderByNbr", OrderByNbr)
        nvc.Add("@Lstupdt", Lstupdt)

        sql = "Insert into sp_xlat("
        sql += "Instance,TranslateName,Description,Value_Text,Value_Number,Value_Integer,Value_Longtext,OrderByNbr,Lstupdt) Values ("
        sql += "@Instance,@TranslateName,@Description,@Value_Text,@Value_Number,@Value_Integer,@Value_Longtext,@OrderByNbr,@Lstupdt)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@XlatDBID", XlatDBID)
        nvc.Add("@Instance", Instance)
        nvc.Add("@TranslateName", TranslateName)
        nvc.Add("@Description", Description)
        nvc.Add("@Value_Text", Value_Text)
        nvc.Add("@Value_Number", Value_Number)
        nvc.Add("@Value_Integer", Value_Integer)
        nvc.Add("@Value_Longtext", Value_Longtext)
        nvc.Add("@OrderByNbr", OrderByNbr)
        nvc.Add("@Lstupdt", Lstupdt)

        sql = "Update sp_xlat set "
        sql += "Instance = @Instance,TranslateName = @TranslateName,Description = @Description,Value_Text = @Value_Text,Value_Number = @Value_Number,Value_Integer = @Value_Integer,Value_Longtext = @Value_Longtext,OrderByNbr = @OrderByNbr,Lstupdt = @Lstupdt where XlatDBID = @XlatDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
