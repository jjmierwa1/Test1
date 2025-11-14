Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_Inmate_PaySched
    Private _SchdID As String = ""
    Private _TransCode As String = ""
    Private _Sequence As String = ""
    Private _AcctID As String = ""
    Private _CourtID As String = ""
    Private _WRID As String = ""
    Private _CalendarID As String = ""
    Private _PrdAmount As String = ""
    Private _TotalAmount As String = ""
    Private _Updtby As String = ""
    Private _EffDate As String = ""
    Private _InmateID As String = ""
    Private _PrdEnd As String = ""
    Private _Comments As String = ""
    Private _PrdStart As String = ""
    Private _Case_No As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable
    Public _QueryValues As DataTable

    Sub New()


    End Sub
    Sub New(ByVal FieldName As String, ByVal FieldValue As String)

        Dim nvc As New NameValueCollection
        nvc.Add("FieldValue", FieldValue)
        Dim sql As String = "Select * from wrk_Inmate_PaySched where " & FieldName & " = @FieldValue order by MemoDate"
        _QueryValues = JNTS.QueryDataTable(sql, "db.dsn", nvc)

    End Sub

    Public ReadOnly Property TableList() As DataTable
        Get
            Return _QueryValues
        End Get
    End Property


    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Inmate_PaySched where SchdID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _SchdID = x("SchdID")
            _TransCode = x("TransCode")
            _Sequence = x("Sequence")
            _AcctID = x("AcctID")
            _CourtID = x("CourtID")
            _WRID = x("WRID")
            _CalendarID = x("CalendarID")
            _PrdAmount = x("PrdAmount")
            _TotalAmount = x("TotalAmount")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
            _InmateID = x("InmateID")
            _PrdEnd = x("PrdEnd")
            _Comments = x("Comments")
            _PrdStart = x("PrdStart")
            _Case_No = x("Case_No")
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

    Public Property TransCode() As String
        Set(value As String)
            If Me._TransCode <> value Then
                _TransCode = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TransCode
        End Get
    End Property

    Public Property Sequence() As String
        Set(value As String)
            If Me._Sequence <> value Then
                _Sequence = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Sequence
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

    Public Property CourtID() As String
        Set(value As String)
            If Me._CourtID <> value Then
                _CourtID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CourtID
        End Get
    End Property

    Public Property WRID() As String
        Set(value As String)
            If Me._WRID <> value Then
                _WRID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WRID
        End Get
    End Property

    Public Property CalendarID() As String
        Set(value As String)
            If Me._CalendarID <> value Then
                _CalendarID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CalendarID
        End Get
    End Property

    Public Property PrdAmount() As String
        Set(value As String)
            If Me._PrdAmount <> value Then
                _PrdAmount = value
                _isChanged = True
            End If
        End Set
        Get
            Return _PrdAmount
        End Get
    End Property

    Public Property TotalAmount() As String
        Set(value As String)
            If Me._TotalAmount <> value Then
                _TotalAmount = value
                _isChanged = True
            End If
        End Set
        Get
            Return _TotalAmount
        End Get
    End Property

    Public Property Updtby() As String
        Set(value As String)
            If Me._Updtby <> value Then
                _Updtby = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Updtby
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

    Public Property PrdEnd() As String
        Set(value As String)
            If Me._PrdEnd <> value Then
                _PrdEnd = value
                _isChanged = True
            End If
        End Set
        Get
            Return _PrdEnd
        End Get
    End Property

    Public Property Comments() As String
        Set(value As String)
            If Me._Comments <> value Then
                _Comments = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Comments
        End Get
    End Property

    Public Property PrdStart() As String
        Set(value As String)
            If Me._PrdStart <> value Then
                _PrdStart = value
                _isChanged = True
            End If
        End Set
        Get
            Return _PrdStart
        End Get
    End Property

    Public Property Case_No() As String
        Set(value As String)
            If Me._Case_No <> value Then
                _Case_No = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Case_No
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@TransCode", TransCode)
        nvc.Add("@Sequence", Sequence)
        nvc.Add("@AcctID", AcctID)
        nvc.Add("@CourtID", CourtID)
        nvc.Add("@WRID", WRID)
        nvc.Add("@CalendarID", CalendarID)
        nvc.Add("@PrdAmount", PrdAmount)
        nvc.Add("@TotalAmount", TotalAmount)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@PrdEnd", PrdEnd)
        nvc.Add("@Comments", Comments)
        nvc.Add("@PrdStart", PrdStart)
        nvc.Add("@Case_No", Case_No)

        sql = "Insert into wrk_Inmate_PaySched("
        sql += "TransCode,Sequence,AcctID,CourtID,WRID,CalendarID,PrdAmount,TotalAmount,Updtby,EffDate,InmateID,PrdEnd,Comments,PrdStart,Case_No) Values ("
        sql += "@TransCode,@Sequence,@AcctID,@CourtID,@WRID,@CalendarID,@PrdAmount,@TotalAmount,@Updtby,@EffDate,@InmateID,@PrdEnd,@Comments,@PrdStart,@Case_No)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@SchdID", SchdID)
        nvc.Add("@TransCode", TransCode)
        nvc.Add("@Sequence", Sequence)
        nvc.Add("@AcctID", AcctID)
        nvc.Add("@CourtID", CourtID)
        nvc.Add("@WRID", WRID)
        nvc.Add("@CalendarID", CalendarID)
        nvc.Add("@PrdAmount", PrdAmount)
        nvc.Add("@TotalAmount", TotalAmount)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@PrdEnd", PrdEnd)
        nvc.Add("@Comments", Comments)
        nvc.Add("@PrdStart", PrdStart)
        nvc.Add("@Case_No", Case_No)

        sql = "Update wrk_Inmate_PaySched set "
        sql += "TransCode = @TransCode,Sequence = @Sequence,AcctID = @AcctID,CourtID = @CourtID,WRID = @WRID,CalendarID = @CalendarID,PrdAmount = @PrdAmount,TotalAmount = @TotalAmount,Updtby = @Updtby,EffDate = @EffDate,InmateID = @InmateID,PrdEnd = @PrdEnd,Comments = @Comments,PrdStart = @PrdStart,Case_No = @Case_No where SchdID = @SchdID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveDelete() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@SchdID", SchdID)

        sql = "Delete from wrk_Inmate_PaySched where SchdID = @SchdID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return "String"
    End Function
End Class
