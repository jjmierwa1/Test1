Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_VWCKFINAL_INMATEBALANCE
    Private _InmateID As String = ""
    Private _Deposits As String = ""
    Private _Expenses As String = ""
    Private _Accruals As String = ""
    Private _BalanceHold As String = ""
    Private _SecurityDeposit As String = ""
    Private _balance As String = ""
    Private _AccrualBalance As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from VWCKFINAL_INMATEBALANCE where InmateID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _InmateID = x("InmateID")
            _Deposits = x("Deposits")
            _Expenses = x("Expenses")
            _Accruals = x("Accruals")
            _BalanceHold = x("BalanceHold")
            _SecurityDeposit = x("SecurityDeposit")
            _balance = x("balance")
            _AccrualBalance = x("AccrualBalance")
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

    Public Property Deposits() As String
        Set(value As String)
            If Me._Deposits <> value Then
                _Deposits = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Deposits
        End Get
    End Property

    Public Property Expenses() As String
        Set(value As String)
            If Me._Expenses <> value Then
                _Expenses = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Expenses
        End Get
    End Property

    Public Property Accruals() As String
        Set(value As String)
            If Me._Accruals <> value Then
                _Accruals = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Accruals
        End Get
    End Property

    Public Property BalanceHold() As String
        Set(value As String)
            If Me._BalanceHold <> value Then
                _BalanceHold = value
                _isChanged = True
            End If
        End Set
        Get
            Return _BalanceHold
        End Get
    End Property

    Public Property SecurityDeposit() As String
        Set(value As String)
            If Me._SecurityDeposit <> value Then
                _SecurityDeposit = value
                _isChanged = True
            End If
        End Set
        Get
            Return _SecurityDeposit
        End Get
    End Property

    Public Property balance() As String
        Set(value As String)
            If Me._balance <> value Then
                _balance = value
                _isChanged = True
            End If
        End Set
        Get
            Return _balance
        End Get
    End Property

    Public Property AccrualBalance() As String
        Set(value As String)
            If Me._AccrualBalance <> value Then
                _AccrualBalance = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AccrualBalance
        End Get
    End Property




End Class
