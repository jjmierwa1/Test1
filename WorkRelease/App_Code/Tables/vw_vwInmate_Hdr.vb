Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_vwInmate_Hdr
    Private _InmateID As String = ""
    Private _Book_No As String = ""
    Private _FirstName As String = ""
    Private _LastName As String = ""
    Private _Middle As String = ""
    Private _Gender As String = ""
    Private _DOB As String = ""
    Private _HomePh As String = ""
    Private _CellPh As String = ""
    Private _WorkPh As String = ""
    Private _WrkExt As String = ""
    Private _Updtby As String = ""
    Private _EffDate As String = ""
    Private _AddressID As String = ""
    Private _Street1 As String = ""
    Private _AptNbr As String = ""
    Private _City As String = ""
    Private _State As String = ""
    Private _Zip As String = ""
    Private _AddressEffDT As String = ""
    Private _WRType As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from vwInmate_Hdr where InmateID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _InmateID = x("InmateID")
            _Book_No = x("Book_No")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _Middle = x("Middle")
            _Gender = x("Gender")
            _DOB = x("DOB")
            _HomePh = x("HomePh")
            _CellPh = x("CellPh")
            _WorkPh = x("WorkPh")
            _WrkExt = x("WrkExt")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
            _AddressID = x("AddressID")
            _Street1 = x("Street1")
            _AptNbr = x("AptNbr")
            _City = x("City")
            _State = x("State")
            _Zip = x("Zip")
            _AddressEffDT = x("AddressEffDT")
            _WRType = x("WRType")
        Next

        _isChanged = False


    End Sub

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

    Public Property Middle() As String
        Set(value As String)
            If Me._Middle <> value Then
                _Middle = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Middle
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

    Public Property DOB() As String
        Set(value As String)
            If Me._DOB <> value Then
                _DOB = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DOB
        End Get
    End Property

    Public Property HomePh() As String
        Set(value As String)
            If Me._HomePh <> value Then
                _HomePh = value
                _isChanged = True
            End If
        End Set
        Get
            Return _HomePh
        End Get
    End Property

    Public Property CellPh() As String
        Set(value As String)
            If Me._CellPh <> value Then
                _CellPh = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CellPh
        End Get
    End Property

    Public Property WorkPh() As String
        Set(value As String)
            If Me._WorkPh <> value Then
                _WorkPh = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WorkPh
        End Get
    End Property

    Public Property WrkExt() As String
        Set(value As String)
            If Me._WrkExt <> value Then
                _WrkExt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WrkExt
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

    Public Property AddressID() As String
        Set(value As String)
            If Me._AddressID <> value Then
                _AddressID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AddressID
        End Get
    End Property

    Public Property Street1() As String
        Set(value As String)
            If Me._Street1 <> value Then
                _Street1 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Street1
        End Get
    End Property

    Public Property AptNbr() As String
        Set(value As String)
            If Me._AptNbr <> value Then
                _AptNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AptNbr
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

    Public Property AddressEffDT() As String
        Set(value As String)
            If Me._AddressEffDT <> value Then
                _AddressEffDT = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AddressEffDT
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




End Class
