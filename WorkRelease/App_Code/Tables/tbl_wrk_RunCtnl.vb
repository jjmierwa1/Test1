Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_RunCtnl
    Private _RunCtnlDB As String = ""
    Private _ProcessID As String = ""
    Private _FrequencyID As String = ""
    Private _StartDate As String = ""
    Private _AccrueThruDt As String = ""
    Private _EffDTOpen As String = ""
    Private _EffDTClosed As String = ""
    Private _BatchStatus As String = ""
    Private _UpDtBy As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String, ByVal ProcessID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", ProcessID)
        Dim sql As String = "Select * from wrk_RunCtnl where ProcessID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RunCtnlDB = x("RunCtnlDB")
            _ProcessID = x("ProcessID")
            _FrequencyID = x("FrequencyID")
            _StartDate = x("StartDate")
            _AccrueThruDt = x("AccrueThruDt")
            _EffDTOpen = x("EffDTOpen")
            _EffDTClosed = x("EffDTClosed")
            _BatchStatus = x("BatchStatus")
            _UpDtBy = x("UpDtBy")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_RunCtnl where RunCtnlDB = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RunCtnlDB = x("RunCtnlDB")
            _ProcessID = x("ProcessID")
            _FrequencyID = x("FrequencyID")
            _StartDate = x("StartDate")
            _AccrueThruDt = x("AccrueThruDt")
            _EffDTOpen = x("EffDTOpen")
            _EffDTClosed = x("EffDTClosed")
            _BatchStatus = x("BatchStatus")
            _UpDtBy = x("UpDtBy")
        Next

        _isChanged = False


    End Sub

    Public Property RunCtnlDB() As String
        Set(value As String)
            If Me._RunCtnlDB <> value Then
                _RunCtnlDB = value
                _isChanged = True
            End If
        End Set
        Get
            Return _RunCtnlDB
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

    Public Property FrequencyID() As String
        Set(value As String)
            If Me._FrequencyID <> value Then
                _FrequencyID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _FrequencyID
        End Get
    End Property

    Public Property StartDate() As String
        Set(value As String)
            If Me._StartDate <> value Then
                _StartDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _StartDate
        End Get
    End Property

    Public Property AccrueThruDt() As String
        Set(value As String)
            If Me._AccrueThruDt <> value Then
                _AccrueThruDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AccrueThruDt
        End Get
    End Property

    Public Property EffDTOpen() As String
        Set(value As String)
            If Me._EffDTOpen <> value Then
                _EffDTOpen = value
                _isChanged = True
            End If
        End Set
        Get
            Return _EffDTOpen
        End Get
    End Property

    Public Property EffDTClosed() As String
        Set(value As String)
            If Me._EffDTClosed <> value Then
                _EffDTClosed = value
                _isChanged = True
            End If
        End Set
        Get
            Return _EffDTClosed
        End Get
    End Property

    Public Property BatchStatus() As String
        Set(value As String)
            If Me._BatchStatus <> value Then
                _BatchStatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _BatchStatus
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




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@FrequencyID", FrequencyID)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@AccrueThruDt", AccrueThruDt)
        nvc.Add("@EffDTOpen", EffDTOpen)
        nvc.Add("@EffDTClosed", EffDTClosed)
        nvc.Add("@BatchStatus", BatchStatus)
        nvc.Add("@UpDtBy", UpDtBy)

        sql = "Insert into wrk_RunCtnl("
        sql += "ProcessID,FrequencyID,StartDate,AccrueThruDt,EffDTOpen,EffDTClosed,BatchStatus,UpDtBy) Values ("
        sql += "@ProcessID,@FrequencyID,@StartDate,@AccrueThruDt,@EffDTOpen,@EffDTClosed,@BatchStatus,@UpDtBy)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@RunCtnlDB", RunCtnlDB)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@FrequencyID", FrequencyID)
        nvc.Add("@StartDate", StartDate)
        nvc.Add("@AccrueThruDt", AccrueThruDt)
        nvc.Add("@EffDTOpen", EffDTOpen)
        nvc.Add("@EffDTClosed", EffDTClosed)
        nvc.Add("@BatchStatus", BatchStatus)
        nvc.Add("@UpDtBy", UpDtBy)

        sql = "Update wrk_RunCtnl set "
        sql += "ProcessID = @ProcessID,FrequencyID = @FrequencyID,StartDate = @StartDate,AccrueThruDt = @AccrueThruDt,EffDTOpen = @EffDTOpen,EffDTClosed = @EffDTClosed,BatchStatus = @BatchStatus,UpDtBy = @UpDtBy where RunCtnlDB = @RunCtnlDB"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
