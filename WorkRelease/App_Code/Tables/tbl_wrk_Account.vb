Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_Account
    Private _AcctDBID As String = ""
    Private _Acct_ID As String = ""
    Private _AcctName As String = ""
    Private _Address1 As String = ""
    Private _Address2 As String = ""
    Private _Zip As String = ""
    Private _UniversalAcct As String = ""
    Private _EffDt As String = ""
    Private _PrintCk As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Account where AcctDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _AcctDBID = x("AcctDBID")
            _Acct_ID = x("Acct_ID")
            _AcctName = x("AcctName")
            _Address1 = x("Address1")
            _Address2 = x("Address2")
            _Zip = x("Zip")
            _UniversalAcct = x("UniversalAcct")
            _EffDt = x("EffDt")
            _PrintCk = x("PrintCk")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String, ByVal Acct_ID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", Acct_ID)
        Dim sql As String = "Select * from wrk_Account where Acct_ID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _AcctDBID = x("AcctDBID")
            _Acct_ID = x("Acct_ID")
            _AcctName = x("AcctName")
            _Address1 = x("Address1")
            _Address2 = x("Address2")
            _Zip = x("Zip")
            _UniversalAcct = x("UniversalAcct")
            _EffDt = x("EffDt")
            _PrintCk = x("PrintCk")
        Next

        _isChanged = False


    End Sub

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

    Public Property Acct_ID() As String
        Set(value As String)
            If Me._Acct_ID <> value Then
                _Acct_ID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Acct_ID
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

    Public Property UniversalAcct() As String
        Set(value As String)
            If Me._UniversalAcct <> value Then
                _UniversalAcct = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UniversalAcct
        End Get
    End Property

    Public Property EffDt() As String
        Set(value As String)
            If Me._EffDt <> value Then
                _EffDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _EffDt
        End Get
    End Property

    Public Property PrintCk() As String
        Set(value As String)
            If Me._PrintCk <> value Then
                _PrintCk = value
                _isChanged = True
            End If
        End Set
        Get
            Return _PrintCk
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@Acct_ID", Acct_ID)
        nvc.Add("@AcctName", AcctName)
        nvc.Add("@Address1", Address1)
        nvc.Add("@Address2", Address2)
        nvc.Add("@Zip", Zip)
        nvc.Add("@UniversalAcct", UniversalAcct)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@PrintCk", PrintCk)

        sql = "Insert into wrk_Account("
        sql += "Acct_ID,AcctName,Address1,Address2,Zip,UniversalAcct,EffDt,PrintCk) Values ("
        sql += "@Acct_ID,@AcctName,@Address1,@Address2,@Zip,@UniversalAcct,@EffDt,@PrintCk)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@AcctDBID", AcctDBID)
        nvc.Add("@Acct_ID", Acct_ID)
        nvc.Add("@AcctName", AcctName)
        nvc.Add("@Address1", Address1)
        nvc.Add("@Address2", Address2)
        nvc.Add("@Zip", Zip)
        nvc.Add("@UniversalAcct", UniversalAcct)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@PrintCk", PrintCk)

        sql = "Update wrk_Account set "
        sql += "Acct_ID = @Acct_ID,AcctName = @AcctName,Address1 = @Address1,Address2 = @Address2,Zip = @Zip,UniversalAcct = @UniversalAcct,EffDt = @EffDt,PrintCk = @PrintCk where AcctDBID = @AcctDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
