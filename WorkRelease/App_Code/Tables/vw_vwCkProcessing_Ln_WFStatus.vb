Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_vwCkProcessing_Ln_WFStatus
    Private _CKProcDBID As String = ""
    Private _ProcessID As String = ""
    Private _Schdid As String = ""
    Private _Trans_Code As String = ""
    Private _InmateID As String = ""
    Private _Trans_Amt As String = ""
    Private _Trans_Note As String = ""
    Private _ProcessStatus As String = ""
    Private _Trans_Type As String = ""
    Private _UpDtBy As String = ""
    Private _ProcessDT As String = ""
    Private _SeqNbr As String = ""
    Private _payamt As String = ""
    Private _Acct_id As String = ""
    Private _TransCodeDescr As String = ""
    Private _AcctName As String = ""
    Private _acctnbr As String = ""
    Private _WFStatus As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from vwCkProcessing_Ln_WFStatus where CKProcDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _CKProcDBID = x("CKProcDBID")
            _ProcessID = x("ProcessID")
            _Schdid = x("Schdid")
            _Trans_Code = x("Trans_Code")
            _InmateID = x("InmateID")
            _Trans_Amt = x("Trans_Amt")
            _Trans_Note = x("Trans_Note")
            _ProcessStatus = x("ProcessStatus")
            _Trans_Type = x("Trans_Type")
            _UpDtBy = x("UpDtBy")
            _ProcessDT = x("ProcessDT")
            _SeqNbr = x("SeqNbr")
            _payamt = x("payamt")
            _Acct_id = x("Acct_id")
            _TransCodeDescr = x("TransCodeDescr")
            _AcctName = x("AcctName")
            _acctnbr = x("acctnbr")
            _WFStatus = x("WFStatus")
        Next

        _isChanged = False


    End Sub

    Public Property CKProcDBID() As String
        Set(value As String)
            If Me._CKProcDBID <> value Then
                _CKProcDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CKProcDBID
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

    Public Property Schdid() As String
        Set(value As String)
            If Me._Schdid <> value Then
                _Schdid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Schdid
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

    Public Property Trans_Amt() As String
        Set(value As String)
            If Me._Trans_Amt <> value Then
                _Trans_Amt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Amt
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

    Public Property Trans_Type() As String
        Set(value As String)
            If Me._Trans_Type <> value Then
                _Trans_Type = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Type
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

    Public Property ProcessDT() As String
        Set(value As String)
            If Me._ProcessDT <> value Then
                _ProcessDT = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessDT
        End Get
    End Property

    Public Property SeqNbr() As String
        Set(value As String)
            If Me._SeqNbr <> value Then
                _SeqNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _SeqNbr
        End Get
    End Property

    Public Property payamt() As String
        Set(value As String)
            If Me._payamt <> value Then
                _payamt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _payamt
        End Get
    End Property

    Public Property Acct_id() As String
        Set(value As String)
            If Me._Acct_id <> value Then
                _Acct_id = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Acct_id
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

    Public Property acctnbr() As String
        Set(value As String)
            If Me._acctnbr <> value Then
                _acctnbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _acctnbr
        End Get
    End Property

    Public Property WFStatus() As String
        Set(value As String)
            If Me._WFStatus <> value Then
                _WFStatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WFStatus
        End Get
    End Property




End Class
