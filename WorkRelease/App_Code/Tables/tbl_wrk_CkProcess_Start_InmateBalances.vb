Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_CkProcess_Start_InmateBalances
    Private _ID As String = ""
    Private _ProcessID As String = ""
    Private _Inmateid As String = ""
    Private _Deposits As String = ""
    Private _Expenses As String = ""
    Private _Accruals As String = ""
    Private _BalanceHold As String = ""
    Private _SecurityHold As String = ""
    Private _Effdate As String = ""
    Private _UpDtBy As String = ""
    Private _TranType As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable
    Public _QueryValues As DataTable

    Sub New()


    End Sub
    Sub New(ByVal FieldName As String, ByVal FieldValue As String)

        Dim nvc As New NameValueCollection
        nvc.Add("FieldValue", FieldValue)
        Dim sql As String = "Select * from wrk_CkProcess_Start_InmateBalances where " & FieldName & " = @FieldValue order by MemoDate"
        _QueryValues = JNTS.QueryDataTable(sql, "db.dsn", nvc)

    End Sub

    Public ReadOnly Property TableList() As DataTable
        Get
            Return _QueryValues
        End Get
    End Property

    Sub New(ByVal InmateID As String, ByVal ProcessID As String, Optional ByVal myType As String = "B")

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", InmateID)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@myType", myType)
        Dim sql As String = "Select * from wrk_CkProcess_Start_InmateBalances where InmateID = @tableid and ProcessID = @ProcessID and TranType = @myType"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _ID = x("ID")
            _ProcessID = x("ProcessID")
            _Inmateid = x("Inmateid")
            _Deposits = x("Deposits")
            _Expenses = x("Expenses")
            _Accruals = x("Accruals")
            _BalanceHold = x("BalanceHold")
            _SecurityHold = x("SecurityHold")
            _Effdate = x("Effdate")
            _UpDtBy = x("UpDtBy")
        Next

        _isChanged = False


    End Sub


    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_CkProcess_Start_InmateBalances where ID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _ID = x("ID")
            _ProcessID = x("ProcessID")
            _Inmateid = x("Inmateid")
            _Deposits = x("Deposits")
            _Expenses = x("Expenses")
            _Accruals = x("Accruals")
            _BalanceHold = x("BalanceHold")
            _SecurityHold = x("SecurityHold")
            _Effdate = x("Effdate")
            _UpDtBy = x("UpDtBy")
            _TranType = x("TranType")
        Next

        _isChanged = False


    End Sub

    Public Property ID() As String
        Set(value As String)
            If Me._ID <> value Then
                _ID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ID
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

    Public Property Inmateid() As String
        Set(value As String)
            If Me._Inmateid <> value Then
                _Inmateid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Inmateid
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

    Public Property SecurityHold() As String
        Set(value As String)
            If Me._SecurityHold <> value Then
                _SecurityHold = value
                _isChanged = True
            End If
        End Set
        Get
            Return _SecurityHold
        End Get
    End Property

    Public Property Effdate() As String
        Set(value As String)
            If Me._Effdate <> value Then
                _Effdate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Effdate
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

    Public Property TranType() As String
        Set(value As String)
            If Me._TranType <> value Then
                _TranType = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TranType
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@Inmateid", Inmateid)
        nvc.Add("@Deposits", Deposits)
        nvc.Add("@Expenses", Expenses)
        nvc.Add("@Accruals", Accruals)
        nvc.Add("@BalanceHold", BalanceHold)
        nvc.Add("@SecurityHold", SecurityHold)
        nvc.Add("@Effdate", Effdate)
        nvc.Add("@UpDtBy", UpDtBy)
        nvc.Add("@TranType", TranType)

        sql = "Insert into wrk_CkProcess_Start_InmateBalances("
        sql += "ProcessID,Inmateid,Deposits,Expenses,Accruals,BalanceHold,SecurityHold,Effdate,UpDtBy,TranType) Values ("
        sql += "@ProcessID,@Inmateid,@Deposits,@Expenses,@Accruals,@BalanceHold,@SecurityHold,@Effdate,@UpDtBy,@TranType)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ID", ID)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@Inmateid", Inmateid)
        nvc.Add("@Deposits", Deposits)
        nvc.Add("@Expenses", Expenses)
        nvc.Add("@Accruals", Accruals)
        nvc.Add("@BalanceHold", BalanceHold)
        nvc.Add("@SecurityHold", SecurityHold)
        nvc.Add("@Effdate", Effdate)
        nvc.Add("@UpDtBy", UpDtBy)
        nvc.Add("@TranType", TranType)

        sql = "Update wrk_CkProcess_Start_InmateBalances set "
        sql += "ProcessID = @ProcessID,Inmateid = @Inmateid,Deposits = @Deposits,Expenses = @Expenses,Accruals = @Accruals,BalanceHold = @BalanceHold,SecurityHold = @SecurityHold,Effdate = @Effdate,UpDtBy = @UpDtBy,TranType = @TranType where ID = @ID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveDelete() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ID", ID)
       

        sql = "Delete from wrk_CkProcess_Start_InmateBalances where ID = @ID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return "String"
    End Function
End Class
