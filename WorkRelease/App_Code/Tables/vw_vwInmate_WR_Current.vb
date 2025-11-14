Imports Microsoft.VisualBasic
Imports System.Data


Public Class vw_vwInmate_WR_Current
    Private _WRID As String = ""
    Private _InmateId As String = ""
    Private _WR_Began As String = ""
    Private _WR_End As String = ""
    Private _PayFreq As String = ""
    Private _CkRunfirst As String = ""
    Private _CkRunLast As String = ""
    Private _Updtby As String = ""
    Private _EffDate As String = ""
    Private _CkRunDt As String = ""
    Private _HrlyRate As String = ""
    Private _StdHrs As String = ""
    Private _Book_No As String = ""
    Private _FirstName As String = ""
    Private _LastName As String = ""
    Private _Gender As String = ""
    Private _wrtype As String = ""
    Private _WRStart As String = ""
    Private _WREnd As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from vwInmate_WR_Current where InmateId = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _WRID = x("WRID")
            _InmateId = x("InmateId")
            _WR_Began = x("WR_Began")
            _WR_End = x("WR_End")
            _PayFreq = x("PayFreq")
            _CkRunfirst = x("CkRunfirst")
            _CkRunLast = x("CkRunLast")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
            _CkRunDt = x("CkRunDt")
            _HrlyRate = x("HrlyRate")
            _StdHrs = x("StdHrs")
            _Book_No = x("Book_No")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _Gender = x("Gender")
            _wrtype = x("wrtype")
            _WRStart = x("WRStart")
            _WREnd = x("WREnd")
        Next

        _isChanged = False


    End Sub

    Public Property WRID() As String
        Set(value As String)
            If Me._WRID <> value Then
                _WRID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WRID
        End Get
    End Property

    Public Property InmateId() As String
        Set(value As String)
            If Me._InmateId <> value Then
                _InmateId = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateId
        End Get
    End Property

    Public Property WR_Began() As String
        Set(value As String)
            If Me._WR_Began <> value Then
                _WR_Began = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WR_Began
        End Get
    End Property

    Public Property WR_End() As String
        Set(value As String)
            If Me._WR_End <> value Then
                _WR_End = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WR_End
        End Get
    End Property

    Public Property PayFreq() As String
        Set(value As String)
            If Me._PayFreq <> value Then
                _PayFreq = value
                _isChanged = True
            End If
        End Set
        Get
            Return _PayFreq
        End Get
    End Property

    Public Property CkRunfirst() As String
        Set(value As String)
            If Me._CkRunfirst <> value Then
                _CkRunfirst = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkRunfirst
        End Get
    End Property

    Public Property CkRunLast() As String
        Set(value As String)
            If Me._CkRunLast <> value Then
                _CkRunLast = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkRunLast
        End Get
    End Property

    Public Property Updtby() As String
        Set(value As String)
            If Me._Updtby <> value Then
                _Updtby = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Updtby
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

    Public Property CkRunDt() As String
        Set(value As String)
            If Me._CkRunDt <> value Then
                _CkRunDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkRunDt
        End Get
    End Property

    Public Property HrlyRate() As String
        Set(value As String)
            If Me._HrlyRate <> value Then
                _HrlyRate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _HrlyRate
        End Get
    End Property

    Public Property StdHrs() As String
        Set(value As String)
            If Me._StdHrs <> value Then
                _StdHrs = value
                _isChanged = True
            End If
        End Set
        Get
            Return _StdHrs
        End Get
    End Property

    Public Property Book_No() As String
        Set(value As String)
            If Me._Book_No <> value Then
                _Book_No = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Book_No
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

    Public Property Gender() As String
        Set(value As String)
            If Me._Gender <> value Then
                _Gender = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Gender
        End Get
    End Property

    Public Property wrtype() As String
        Set(value As String)
            If Me._wrtype <> value Then
                _wrtype = value
                _isChanged = True
            End If
        End Set
        Get
            Return _wrtype
        End Get
    End Property

    Public Property WRStart() As String
        Set(value As String)
            If Me._WRStart <> value Then
                _WRStart = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WRStart
        End Get
    End Property

    Public Property WREnd() As String
        Set(value As String)
            If Me._WREnd <> value Then
                _WREnd = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WREnd
        End Get
    End Property




End Class
