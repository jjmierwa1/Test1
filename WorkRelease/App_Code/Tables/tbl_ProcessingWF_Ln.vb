Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_ProcessingWF_Ln
    Private _IDLNWF As String = ""
    Private _CkProcDBID As String = ""
    Private _ProcessID As String = ""
    Private _InmateID As String = ""
    Private _Status As String = ""
    Private _EffDate As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from ProcessingWF_Ln where IDLNWF = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _IDLNWF = x("IDLNWF")
            _CkProcDBID = x("CkProcDBID")
            _ProcessID = x("ProcessID")
            _InmateID = x("InmateID")
            _Status = x("Status")
            _EffDate = x("EffDate")
        Next

        _isChanged = False


    End Sub

    Public Property IDLNWF() As String
        Set(value As String)
            If Me._IDLNWF <> value Then
                _IDLNWF = value
                _isChanged = True
            End If
        End Set
        Get
            Return _IDLNWF
        End Get
    End Property

    Public Property CkProcDBID() As String
        Set(value As String)
            If Me._CkProcDBID <> value Then
                _CkProcDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkProcDBID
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

    Public Property Status() As String
        Set(value As String)
            If Me._Status <> value Then
                _Status = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Status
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




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@CkProcDBID", CkProcDBID)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Status", Status)
        nvc.Add("@EffDate", EffDate)

        sql = "Insert into ProcessingWF_Ln("
        sql += "CkProcDBID,ProcessID,InmateID,Status,EffDate) Values ("
        sql += "@CkProcDBID,@ProcessID,@InmateID,@Status,@EffDate)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@IDLNWF", IDLNWF)
        nvc.Add("@CkProcDBID", CkProcDBID)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Status", Status)
        nvc.Add("@EffDate", EffDate)

        sql = "Update ProcessingWF_Ln set "
        sql += "CkProcDBID = @CkProcDBID,ProcessID = @ProcessID,InmateID = @InmateID,Status = @Status,EffDate = @EffDate where IDLNWF = @IDLNWF"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
