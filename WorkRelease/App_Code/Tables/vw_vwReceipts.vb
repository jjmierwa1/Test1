Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_vwReceipts
    Private _RecptID As String = ""
    Private _InmateID As String = ""
    Private _InmateReceiptID As String = ""
    Private _CheckDate As String = ""
    Private _CkAmt As String = ""
    Private _CkVendor As String = ""
    Private _CkNbr As String = ""
    Private _Notes As String = ""
    Private _ReferenceInfo As String = ""
    Private _ProcessStatus As String = ""
    Private _FirstName As String = ""
    Private _LastName As String = ""
    Private _Book_No As String = ""
    Private _WRType As String = ""
    Private _UpdtBy As String = ""
    Private _OfficerFirst As String = ""
    Private _OfficerLast As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal RecptID As String, ByVal InmateID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", RecptID)
        nvc.Add("@InmateID", InmateID)
        Dim sql As String = "Select * from vwReceipts where RecptID = @tableid and Inmateid = @InmateID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RecptID = x("RecptID")
            _InmateID = x("InmateID")
            _InmateReceiptID = x("InmateReceiptID")
            _CheckDate = x("CheckDate")
            _CkAmt = x("CkAmt")
            _CkVendor = x("CkVendor")
            _CkNbr = x("CkNbr")
            _Notes = x("Notes")
            _ReferenceInfo = x("ReferenceInfo")
            _ProcessStatus = x("ProcessStatus")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _Book_No = x("Book_No")
            _WRType = x("WRType")
            _UpdtBy = x("UpdtBy")
            _OfficerFirst = x("OfficerFirst")
            _OfficerLast = x("OfficerLast")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from vwReceipts where ID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RecptID = x("RecptID")
            _InmateID = x("InmateID")
            _InmateReceiptID = x("InmateReceiptID")
            _CheckDate = x("CheckDate")
            _CkAmt = x("CkAmt")
            _CkVendor = x("CkVendor")
            _CkNbr = x("CkNbr")
            _Notes = x("Notes")
            _ReferenceInfo = x("ReferenceInfo")
            _ProcessStatus = x("ProcessStatus")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _Book_No = x("Book_No")
            _WRType = x("WRType")
            _UpdtBy = x("UpdtBy")
            _OfficerFirst = x("OfficerFirst")
            _OfficerLast = x("OfficerLast")
        Next

        _isChanged = False


    End Sub

    Public Property RecptID() As String
        Set(value As String)
            If Me._RecptID <> value Then
                _RecptID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _RecptID
        End Get
    End Property

    Public Property InmateID() As String
        Set(value As String)
            If Me._InmateID <> value Then
                _InmateID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateID
        End Get
    End Property

    Public Property InmateReceiptID() As String
        Set(value As String)
            If Me._InmateReceiptID <> value Then
                _InmateReceiptID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateReceiptID
        End Get
    End Property

    Public Property CheckDate() As String
        Set(value As String)
            If Me._CheckDate <> value Then
                _CheckDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CheckDate
        End Get
    End Property

    Public Property CkAmt() As String
        Set(value As String)
            If Me._CkAmt <> value Then
                _CkAmt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkAmt
        End Get
    End Property

    Public Property CkVendor() As String
        Set(value As String)
            If Me._CkVendor <> value Then
                _CkVendor = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkVendor
        End Get
    End Property

    Public Property CkNbr() As String
        Set(value As String)
            If Me._CkNbr <> value Then
                _CkNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkNbr
        End Get
    End Property

    Public Property Notes() As String
        Set(value As String)
            If Me._Notes <> value Then
                _Notes = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Notes
        End Get
    End Property

    Public Property ReferenceInfo() As String
        Set(value As String)
            If Me._ReferenceInfo <> value Then
                _ReferenceInfo = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ReferenceInfo
        End Get
    End Property

    Public Property ProcessStatus() As String
        Set(value As String)
            If Me._ProcessStatus <> value Then
                _ProcessStatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessStatus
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

    Public Property WRType() As String
        Set(value As String)
            If Me._WRType <> value Then
                _WRType = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WRType
        End Get
    End Property

    Public Property UpdtBy() As String
        Set(value As String)
            If Me._UpdtBy <> value Then
                _UpdtBy = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UpdtBy
        End Get
    End Property

    Public Property OfficerFirst() As String
        Set(value As String)
            If Me._OfficerFirst <> value Then
                _OfficerFirst = value
                _isChanged = True
            End If
        End Set
        Get
            Return _OfficerFirst
        End Get
    End Property

    Public Property OfficerLast() As String
        Set(value As String)
            If Me._OfficerLast <> value Then
                _OfficerLast = value
                _isChanged = True
            End If
        End Set
        Get
            Return _OfficerLast
        End Get
    End Property




End Class
