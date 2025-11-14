Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_vwCkFinal_CheckDetail
    Private _CkLnDBID As String = ""
    Private _CkHdrDBID As String = ""
    Private _ProcessID As String = ""
    Private _VendorAcctID As String = ""
    Private _CheckNbr As String = ""
    Private _CkAmount As String = ""
    Private _CkDate As String = ""
    Private _CKMemo As String = ""
    Private _CKStatus As String = ""
    Private _CheckProcessDt As String = ""
    Private _CKTransDBID As String = ""
    Private _InmateCkProcID As String = ""
    Private _InmateID As String = ""
    Private _Trans_Code As String = ""
    Private _InmatePayAmt As String = ""
    Private _Trans_Note As String = ""
    Private _ProcessorID As String = ""
    Private _InmateProcessDt As String = ""
    Private _AcctID As String = ""
    Private _VendorName As String = ""
    Private _VendorAddress1 As String = ""
    Private _VendorAddress2 As String = ""
    Private _VendorCity As String = ""
    Private _VendorState As String = ""
    Private _VendorZip As String = ""
    Private _Book_No As String = ""
    Private _InmateFirst As String = ""
    Private _InmateLast As String = ""
    Private _DOB As String = ""
    Private _HomePh As String = ""
    Private _InmateAddress1 As String = ""
    Private _InmateAptNbr As String = ""
    Private _InmateCity As String = ""
    Private _InmateState As String = ""
    Private _InmateZip As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from vwCkFinal_CheckDetail where CheckNbr = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _CkLnDBID = x("CkLnDBID")
            _CkHdrDBID = x("CkHdrDBID")
            _ProcessID = x("ProcessID")
            _VendorAcctID = x("VendorAcctID")
            _CheckNbr = x("CheckNbr")
            _CkAmount = x("CkAmount")
            _CkDate = x("CkDate")
            _CKMemo = x("CKMemo")
            _CKStatus = x("CKStatus")
            _CheckProcessDt = x("CheckProcessDt")
            _CKTransDBID = x("CKTransDBID")
            _InmateCkProcID = x("InmateCkProcID")
            _InmateID = x("InmateID")
            _Trans_Code = x("Trans_Code")
            _InmatePayAmt = x("InmatePayAmt")
            _Trans_Note = x("Trans_Note")
            _ProcessorID = x("ProcessorID")
            _InmateProcessDt = x("InmateProcessDt")
            _AcctID = x("AcctID")
            _VendorName = x("VendorName")
            _VendorAddress1 = x("VendorAddress1")
            _VendorAddress2 = x("VendorAddress2")
            _VendorCity = x("VendorCity")
            _VendorState = x("VendorState")
            _VendorZip = x("VendorZip")
            _Book_No = x("Book_No")
            _InmateFirst = x("InmateFirst")
            _InmateLast = x("InmateLast")
            _DOB = x("DOB")
            _HomePh = x("HomePh")
            _InmateAddress1 = x("InmateAddress1")
            _InmateAptNbr = x("InmateAptNbr")
            _InmateCity = x("InmateCity")
            _InmateState = x("InmateState")
            _InmateZip = x("InmateZip")
        Next

        _isChanged = False


    End Sub

    Public Property CkLnDBID() As String
        Set(value As String)
            If Me._CkLnDBID <> value Then
                _CkLnDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkLnDBID
        End Get
    End Property

    Public Property CkHdrDBID() As String
        Set(value As String)
            If Me._CkHdrDBID <> value Then
                _CkHdrDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkHdrDBID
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

    Public Property VendorAcctID() As String
        Set(value As String)
            If Me._VendorAcctID <> value Then
                _VendorAcctID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorAcctID
        End Get
    End Property

    Public Property CheckNbr() As String
        Set(value As String)
            If Me._CheckNbr <> value Then
                _CheckNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CheckNbr
        End Get
    End Property

    Public Property CkAmount() As String
        Set(value As String)
            If Me._CkAmount <> value Then
                _CkAmount = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkAmount
        End Get
    End Property

    Public Property CkDate() As String
        Set(value As String)
            If Me._CkDate <> value Then
                _CkDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkDate
        End Get
    End Property

    Public Property CKMemo() As String
        Set(value As String)
            If Me._CKMemo <> value Then
                _CKMemo = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CKMemo
        End Get
    End Property

    Public Property CKStatus() As String
        Set(value As String)
            If Me._CKStatus <> value Then
                _CKStatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CKStatus
        End Get
    End Property

    Public Property CheckProcessDt() As String
        Set(value As String)
            If Me._CheckProcessDt <> value Then
                _CheckProcessDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CheckProcessDt
        End Get
    End Property

    Public Property CKTransDBID() As String
        Set(value As String)
            If Me._CKTransDBID <> value Then
                _CKTransDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CKTransDBID
        End Get
    End Property

    Public Property InmateCkProcID() As String
        Set(value As String)
            If Me._InmateCkProcID <> value Then
                _InmateCkProcID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateCkProcID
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

    Public Property Trans_Code() As String
        Set(value As String)
            If Me._Trans_Code <> value Then
                _Trans_Code = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Code
        End Get
    End Property

    Public Property InmatePayAmt() As String
        Set(value As String)
            If Me._InmatePayAmt <> value Then
                _InmatePayAmt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmatePayAmt
        End Get
    End Property

    Public Property Trans_Note() As String
        Set(value As String)
            If Me._Trans_Note <> value Then
                _Trans_Note = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Note
        End Get
    End Property

    Public Property ProcessorID() As String
        Set(value As String)
            If Me._ProcessorID <> value Then
                _ProcessorID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessorID
        End Get
    End Property

    Public Property InmateProcessDt() As String
        Set(value As String)
            If Me._InmateProcessDt <> value Then
                _InmateProcessDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateProcessDt
        End Get
    End Property

    Public Property AcctID() As String
        Set(value As String)
            If Me._AcctID <> value Then
                _AcctID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AcctID
        End Get
    End Property

    Public Property VendorName() As String
        Set(value As String)
            If Me._VendorName <> value Then
                _VendorName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorName
        End Get
    End Property

    Public Property VendorAddress1() As String
        Set(value As String)
            If Me._VendorAddress1 <> value Then
                _VendorAddress1 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorAddress1
        End Get
    End Property

    Public Property VendorAddress2() As String
        Set(value As String)
            If Me._VendorAddress2 <> value Then
                _VendorAddress2 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorAddress2
        End Get
    End Property

    Public Property VendorCity() As String
        Set(value As String)
            If Me._VendorCity <> value Then
                _VendorCity = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorCity
        End Get
    End Property

    Public Property VendorState() As String
        Set(value As String)
            If Me._VendorState <> value Then
                _VendorState = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorState
        End Get
    End Property

    Public Property VendorZip() As String
        Set(value As String)
            If Me._VendorZip <> value Then
                _VendorZip = value
                _isChanged = True
            End If
        End Set
        Get
            Return _VendorZip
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

    Public Property InmateAddress1() As String
        Set(value As String)
            If Me._InmateAddress1 <> value Then
                _InmateAddress1 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateAddress1
        End Get
    End Property

    Public Property InmateAptNbr() As String
        Set(value As String)
            If Me._InmateAptNbr <> value Then
                _InmateAptNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateAptNbr
        End Get
    End Property

    Public Property InmateCity() As String
        Set(value As String)
            If Me._InmateCity <> value Then
                _InmateCity = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateCity
        End Get
    End Property

    Public Property InmateState() As String
        Set(value As String)
            If Me._InmateState <> value Then
                _InmateState = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateState
        End Get
    End Property

    Public Property InmateZip() As String
        Set(value As String)
            If Me._InmateZip <> value Then
                _InmateZip = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateZip
        End Get
    End Property




End Class
