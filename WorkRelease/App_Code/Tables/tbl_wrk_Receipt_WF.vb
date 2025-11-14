Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_Receipt_WF
    Private _RecWfDBID As String = ""
    Private _InmateID As String = ""
    Private _RecptID As String = ""
    Private _ProcessStatus As String = ""
    Private _ProcessID As String = ""
    Private _EffDate As String = ""
    Private _UpdtBy As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Receipt_WF where RecWfDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RecWfDBID = x("RecWfDBID")
            _InmateID = x("InmateID")
            _RecptID = x("RecptID")
            _ProcessStatus = x("ProcessStatus")
            _ProcessID = x("ProcessID")
            _EffDate = x("EffDate")
            _UpdtBy = x("UpdtBy")
        Next

        _isChanged = False


    End Sub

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

    Public Property UpdtBy() As String
        Set(value As String)
            If Me._UpdtBy <> value Then
                _UpdtBy = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UpdtBy
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@RecptID", RecptID)
        nvc.Add("@ProcessStatus", ProcessStatus)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@UpdtBy", UpdtBy)

        sql = "Insert into wrk_Receipt_WF("
        sql += "InmateID,RecptID,ProcessStatus,ProcessID,EffDate,UpdtBy) Values ("
        sql += "@InmateID,@RecptID,@ProcessStatus,@ProcessID,@EffDate,@UpdtBy)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@RecWfDBID", RecWfDBID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@RecptID", RecptID)
        nvc.Add("@ProcessStatus", ProcessStatus)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@UpdtBy", UpdtBy)

        sql = "Update wrk_Receipt_WF set "
        sql += "InmateID = @InmateID,RecptID = @RecptID,ProcessStatus = @ProcessStatus,ProcessID = @ProcessID,EffDate = @EffDate,UpdtBy = @UpdtBy where RecWfDBID = @RecWfDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
