Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_Process_Schedule
    Private _SchdID As String = ""
    Private _ProcessID As String = ""
    Private _ProcessName As String = ""
    Private _ProcessDate As String = Date.Now
    Private _AccrueThruDT As String = ""
    Private _EffDt As String = ""
    Private _UpDtBy As String = ""
    Private _Batchtotal As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Process_Schedule where SchdID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _SchdID = x("SchdID")
            _ProcessID = x("ProcessID")
            _ProcessName = x("ProcessName")
            _ProcessDate = x("ProcessDate")
            _AccrueThruDT = x("AccrueThruDT")
            _EffDt = x("EffDt")
            _UpDtBy = x("UpDtBy")
            _Batchtotal = x("Batchtotal")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String, ByVal ProcessID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", ProcessID)
        Dim sql As String = "Select * from wrk_Process_Schedule where ProcessID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _SchdID = x("SchdID")
            _ProcessID = x("ProcessID")
            _ProcessName = x("ProcessName")
            _ProcessDate = x("ProcessDate")
            _AccrueThruDT = x("AccrueThruDT")
            _EffDt = x("EffDt")
            _UpDtBy = x("UpDtBy")
            _Batchtotal = x("Batchtotal")
        Next

        _isChanged = False


    End Sub

    Public Property SchdID() As String
        Set(value As String)
            If Me._SchdID <> value Then
                _SchdID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _SchdID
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

    Public Property ProcessName() As String
        Set(value As String)
            If Me._ProcessName <> value Then
                _ProcessName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessName
        End Get
    End Property

    Public Property ProcessDate() As String
        Set(value As String)
            If Me._ProcessDate <> value Then
                _ProcessDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessDate
        End Get
    End Property

    Public Property AccrueThruDT() As String
        Set(value As String)
            If Me._AccrueThruDT <> value Then
                _AccrueThruDT = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AccrueThruDT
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

    Public Property Batchtotal() As String
        Set(value As String)
            If Me._Batchtotal <> value Then
                _Batchtotal = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Batchtotal
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@ProcessName", ProcessName)
        nvc.Add("@ProcessDate", ProcessDate)
        nvc.Add("@AccrueThruDT", AccrueThruDT)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@UpDtBy", UpDtBy)
        nvc.Add("@Batchtotal", Batchtotal)

        sql = "Insert into wrk_Process_Schedule("
        sql += "ProcessID,ProcessName,ProcessDate,AccrueThruDT,EffDt,UpDtBy,Batchtotal) Values ("
        sql += "@ProcessID,@ProcessName,@ProcessDate,@AccrueThruDT,@EffDt,@UpDtBy,@Batchtotal)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@SchdID", SchdID)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@ProcessName", ProcessName)
        nvc.Add("@ProcessDate", ProcessDate)
        nvc.Add("@AccrueThruDT", AccrueThruDT)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@UpDtBy", UpDtBy)
        nvc.Add("@Batchtotal", Batchtotal)

        sql = "Update wrk_Process_Schedule set "
        sql += "ProcessID = @ProcessID,ProcessName = @ProcessName,ProcessDate = @ProcessDate,AccrueThruDT = @AccrueThruDT,EffDt = @EffDt,UpDtBy = @UpDtBy,Batchtotal = @Batchtotal where SchdID = @SchdID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
