Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_CkProcess_Checks_Hdr
    Private _CkHdrDBID As String = ""
    Private _CheckStartNbr As String = ""
    Private _CheckEndNbr As String = ""
    Private _ProcessStatus As String = ""
    Private _Processid As String = ""
    Private _CkDate As String = ""
    Private _ProcessorID As String = ""
    Private _ProcessDt As String = ""
    Private _createtransactions As String = ""
    Private _createvendors As String = ""
    Private _createchecknbrs As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String, ByVal Processid As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", Processid)
        Dim sql As String = "Select * from wrk_CkProcess_Checks_Hdr where Processid = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _CkHdrDBID = x("CkHdrDBID")
            _CheckStartNbr = x("CheckStartNbr")
            _CheckEndNbr = x("CheckEndNbr")
            _ProcessStatus = x("ProcessStatus")
            _Processid = x("Processid")
            _CkDate = x("CkDate")
            _ProcessorID = x("ProcessorID")
            _ProcessDt = x("ProcessDt")
            _createtransactions = x("createtransactions")
            _createvendors = x("createvendors")
            _createchecknbrs = x("createchecknbrs")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_CkProcess_Checks_Hdr where CkHdrDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _CkHdrDBID = x("CkHdrDBID")
            _CheckStartNbr = x("CheckStartNbr")
            _CheckEndNbr = x("CheckEndNbr")
            _ProcessStatus = x("ProcessStatus")
            _Processid = x("Processid")
            _CkDate = x("CkDate")
            _ProcessorID = x("ProcessorID")
            _ProcessDt = x("ProcessDt")
            _createtransactions = x("createtransactions")
            _createvendors = x("createvendors")
            _createchecknbrs = x("createchecknbrs")
        Next

        _isChanged = False


    End Sub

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

    Public Property CheckStartNbr() As String
        Set(value As String)
            If Me._CheckStartNbr <> value Then
                _CheckStartNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CheckStartNbr
        End Get
    End Property

    Public Property CheckEndNbr() As String
        Set(value As String)
            If Me._CheckEndNbr <> value Then
                _CheckEndNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CheckEndNbr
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

    Public Property Processid() As String
        Set(value As String)
            If Me._Processid <> value Then
                _Processid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Processid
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

    Public Property ProcessDt() As String
        Set(value As String)
            If Me._ProcessDt <> value Then
                _ProcessDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessDt
        End Get
    End Property

    Public Property createtransactions() As String
        Set(value As String)
            If Me._createtransactions <> value Then
                _createtransactions = value
                _isChanged = True
            End If
        End Set
        Get
            Return _createtransactions
        End Get
    End Property

    Public Property createvendors() As String
        Set(value As String)
            If Me._createvendors <> value Then
                _createvendors = value
                _isChanged = True
            End If
        End Set
        Get
            Return _createvendors
        End Get
    End Property

    Public Property createchecknbrs() As String
        Set(value As String)
            If Me._createchecknbrs <> value Then
                _createchecknbrs = value
                _isChanged = True
            End If
        End Set
        Get
            Return _createchecknbrs
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@CheckStartNbr", CheckStartNbr)
        nvc.Add("@CheckEndNbr", CheckEndNbr)
        nvc.Add("@ProcessStatus", ProcessStatus)
        nvc.Add("@Processid", Processid)
        nvc.Add("@CkDate", CkDate)
        nvc.Add("@ProcessorID", ProcessorID)
        nvc.Add("@ProcessDt", ProcessDt)
        nvc.Add("@createtransactions", createtransactions)
        nvc.Add("@createvendors", createvendors)
        nvc.Add("@createchecknbrs", createchecknbrs)

        sql = "Insert into wrk_CkProcess_Checks_Hdr("
        sql += "CheckStartNbr,CheckEndNbr,ProcessStatus,Processid,CkDate,ProcessorID,ProcessDt,createtransactions,createvendors,createchecknbrs) Values ("
        sql += "@CheckStartNbr,@CheckEndNbr,@ProcessStatus,@Processid,@CkDate,@ProcessorID,@ProcessDt,@createtransactions,@createvendors,@createchecknbrs)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@CkHdrDBID", CkHdrDBID)
        nvc.Add("@CheckStartNbr", CheckStartNbr)
        nvc.Add("@CheckEndNbr", CheckEndNbr)
        nvc.Add("@ProcessStatus", ProcessStatus)
        nvc.Add("@Processid", Processid)
        nvc.Add("@CkDate", CkDate)
        nvc.Add("@ProcessorID", ProcessorID)
        nvc.Add("@ProcessDt", ProcessDt)
        nvc.Add("@createtransactions", createtransactions)
        nvc.Add("@createvendors", createvendors)
        nvc.Add("@createchecknbrs", createchecknbrs)

        sql = "Update wrk_CkProcess_Checks_Hdr set "
        sql += "CheckStartNbr = @CheckStartNbr,CheckEndNbr = @CheckEndNbr,ProcessStatus = @ProcessStatus,Processid = @Processid,CkDate = @CkDate,ProcessorID = @ProcessorID,ProcessDt = @ProcessDt,createtransactions = @createtransactions,createvendors = @createvendors,createchecknbrs = @createchecknbrs where CkHdrDBID = @CkHdrDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
