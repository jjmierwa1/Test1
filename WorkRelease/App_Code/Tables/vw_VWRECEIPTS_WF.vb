Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_VWRECEIPTS_WF
    Private _RecptID As String = ""
    Private _InmateID As String = ""
    Private _CheckDate As String = ""
    Private _DisplayCheckDate As String = ""
    Private _CkAmt As String = ""
    Private _CkNbr As String = ""
    Private _CkVendor As String = ""
    Private _FirstName As String = ""
    Private _InmateReceiptID As String = ""
    Private _LastName As String = ""
    Private _Notes As String = ""
    Private _ProcessID As String = ""
    Private _Processstatus As String = ""
    Private _ReferenceInfo As String = ""
    Private _RecWfDBID As String = ""
    Private _EffDate As String = ""
    Private _DisplayEffectiveDate As String = ""
    Private _Book_No As String = ""
    Private _InmateFirst As String = ""
    Private _InmateLast As String = ""
    Private _AcctDBID As String = ""
    Private _AcctName As String = ""
    Private _Address1 As String = ""
    Private _Address2 As String = ""
    Private _Zip As String = ""
    Private _WRType As String = ""
    Private _WFDescr As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from VWRECEIPTS_WF where RecptID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RecptID = x("RecptID")
            _InmateID = x("InmateID")
            _CheckDate = x("CheckDate")
            _DisplayCheckDate = x("DisplayCheckDate")
            _CkAmt = x("CkAmt")
            _CkNbr = x("CkNbr")
            _CkVendor = x("CkVendor")
            _FirstName = x("FirstName")
            _InmateReceiptID = x("InmateReceiptID")
            _LastName = x("LastName")
            _Notes = x("Notes")
            _ProcessID = x("ProcessID")
            _Processstatus = x("Processstatus")
            _ReferenceInfo = x("ReferenceInfo")
            _RecWfDBID = x("RecWfDBID")
            _EffDate = x("EffDate")
            _DisplayEffectiveDate = x("DisplayEffectiveDate")
            _Book_No = x("Book_No")
            _InmateFirst = x("InmateFirst")
            _InmateLast = x("InmateLast")
            _AcctDBID = x("AcctDBID")
            _AcctName = x("AcctName")
            _Address1 = x("Address1")
            _Address2 = x("Address2")
            _Zip = x("Zip")
            _WRType = x("WRType")
            _WFDescr = x("WFDescr")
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

    Public Property DisplayCheckDate() As String
        Set(value As String)
            If Me._DisplayCheckDate <> value Then
                _DisplayCheckDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DisplayCheckDate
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

    Public Property ProcessID() As String
        Set(value As String)
            If Me._ProcessID <> value Then
                _ProcessID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessID
        End Get
    End Property

    Public Property Processstatus() As String
        Set(value As String)
            If Me._Processstatus <> value Then
                _Processstatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Processstatus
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

    Public Property RecWfDBID() As String
        Set(value As String)
            If Me._RecWfDBID <> value Then
                _RecWfDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _RecWfDBID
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

    Public Property DisplayEffectiveDate() As String
        Set(value As String)
            If Me._DisplayEffectiveDate <> value Then
                _DisplayEffectiveDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DisplayEffectiveDate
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

    Public Property InmateFirst() As String
        Set(value As String)
            If Me._InmateFirst <> value Then
                _InmateFirst = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateFirst
        End Get
    End Property

    Public Property InmateLast() As String
        Set(value As String)
            If Me._InmateLast <> value Then
                _InmateLast = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateLast
        End Get
    End Property

    Public Property AcctDBID() As String
        Set(value As String)
            If Me._AcctDBID <> value Then
                _AcctDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AcctDBID
        End Get
    End Property

    Public Property AcctName() As String
        Set(value As String)
            If Me._AcctName <> value Then
                _AcctName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AcctName
        End Get
    End Property

    Public Property Address1() As String
        Set(value As String)
            If Me._Address1 <> value Then
                _Address1 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Address1
        End Get
    End Property

    Public Property Address2() As String
        Set(value As String)
            If Me._Address2 <> value Then
                _Address2 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Address2
        End Get
    End Property

    Public Property Zip() As String
        Set(value As String)
            If Me._Zip <> value Then
                _Zip = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Zip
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

    Public Property WFDescr() As String
        Set(value As String)
            If Me._WFDescr <> value Then
                _WFDescr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WFDescr
        End Get
    End Property




End Class
