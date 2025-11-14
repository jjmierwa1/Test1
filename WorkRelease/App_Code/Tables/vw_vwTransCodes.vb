Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_vwTransCodes
    Private _xlatDBID As String = ""
    Private _TransCodeDescr As String = ""
    Private _Trancode As String = ""
    Private _ProcessingOrder As String = ""
    Private _Type As String = ""
    Private _TypeDescr As String = ""
    Private _DefaultAcct As String = ""
    Private _DisplaySort As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from vwTransCodes where xlatDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _xlatDBID = x("xlatDBID")
            _TransCodeDescr = x("TransCodeDescr")
            _Trancode = x("Trancode")
            _ProcessingOrder = x("ProcessingOrder")
            _Type = x("Type")
            _TypeDescr = x("TypeDescr")
            _DefaultAcct = x("DefaultAcct")
            _DisplaySort = x("DisplaySort")
        Next

        _isChanged = False


    End Sub

    Public Property xlatDBID() As String
        Set(value As String)
            If Me._xlatDBID <> value Then
                _xlatDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _xlatDBID
        End Get
    End Property

    Public Property TransCodeDescr() As String
        Set(value As String)
            If Me._TransCodeDescr <> value Then
                _TransCodeDescr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TransCodeDescr
        End Get
    End Property

    Public Property Trancode() As String
        Set(value As String)
            If Me._Trancode <> value Then
                _Trancode = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trancode
        End Get
    End Property

    Public Property ProcessingOrder() As String
        Set(value As String)
            If Me._ProcessingOrder <> value Then
                _ProcessingOrder = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessingOrder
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

    Public Property TypeDescr() As String
        Set(value As String)
            If Me._TypeDescr <> value Then
                _TypeDescr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TypeDescr
        End Get
    End Property

    Public Property DefaultAcct() As String
        Set(value As String)
            If Me._DefaultAcct <> value Then
                _DefaultAcct = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DefaultAcct
        End Get
    End Property

    Public Property DisplaySort() As String
        Set(value As String)
            If Me._DisplaySort <> value Then
                _DisplaySort = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DisplaySort
        End Get
    End Property




End Class
