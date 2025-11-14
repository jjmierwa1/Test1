Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_Inmate_WR
    Private _WRID As String = ""
    Private _InmateId As String = ""
    Private _WR_Began As String = ""
    Private _WR_End As String = ""
    Private _PayFreq As String = ""
    Private _CkRunfirst As String = ""
    Private _CkRunLast As String = ""
    Private _Updtby As String = ""
    Private _EffDate As String = ""
    Private _CkRunDt As String = ""
    Private _HrlyRate As String = ""
    Private _StdHrs As String = ""
    Private _LstDayWrkRel As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal InmateID As String, ByVal MaxFlag As String)
        'Get the most current period for the inmate.

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        Dim sql As String = "select * from wrk_Inmate_wr where inmateid = @InmateID and wr_end = (select max(wr_end) from wrk_Inmate_wr where inmateid = @InmateID )"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _WRID = x("WRID")
            _InmateId = x("InmateId")
            _WR_Began = x("WR_Began")
            _WR_End = x("WR_End")
            _PayFreq = x("PayFreq")
            _CkRunfirst = x("CkRunfirst")
            _CkRunLast = x("CkRunLast")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
            _CkRunDt = x("CkRunDt")
            _HrlyRate = x("HrlyRate")
            _StdHrs = x("StdHrs")
            _LstDayWrkRel = x("LstDayWrkRel")
        Next

        _isChanged = False


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Inmate_WR where WRID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _WRID = x("WRID")
            _InmateId = x("InmateId")
            _WR_Began = x("WR_Began")
            _WR_End = x("WR_End")
            _PayFreq = x("PayFreq")
            _CkRunfirst = x("CkRunfirst")
            _CkRunLast = x("CkRunLast")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
            _CkRunDt = x("CkRunDt")
            _HrlyRate = x("HrlyRate")
            _StdHrs = x("StdHrs")
            _LstDayWrkRel = x("LstDayWrkRel")
        Next

        _isChanged = False


    End Sub

    Public Property LstDayWrkRel() As String
        Set(value As String)
            If Me._LstDayWrkRel <> value Then
                _LstDayWrkRel = value
                _isChanged = True
            End If
        End Set
        Get
            Return _LstDayWrkRel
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

    Public Property InmateId() As String
        Set(value As String)
            If Me._InmateId <> value Then
                _InmateId = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateId
        End Get
    End Property

    Public Property WR_Began() As String
        Set(value As String)
            If Me._WR_Began <> value Then
                _WR_Began = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WR_Began
        End Get
    End Property

    Public Property WR_End() As String
        Set(value As String)
            If Me._WR_End <> value Then
                _WR_End = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WR_End
        End Get
    End Property

    Public Property PayFreq() As String
        Set(value As String)
            If Me._PayFreq <> value Then
                _PayFreq = value
                _isChanged = True
            End If
        End Set
        Get
            Return _PayFreq
        End Get
    End Property

    Public Property CkRunfirst() As String
        Set(value As String)
            If Me._CkRunfirst <> value Then
                _CkRunfirst = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkRunfirst
        End Get
    End Property

    Public Property CkRunLast() As String
        Set(value As String)
            If Me._CkRunLast <> value Then
                _CkRunLast = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkRunLast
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

    Public Property CkRunDt() As String
        Set(value As String)
            If Me._CkRunDt <> value Then
                _CkRunDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkRunDt
        End Get
    End Property

    Public Property HrlyRate() As String
        Set(value As String)
            If Me._HrlyRate <> value Then
                _HrlyRate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _HrlyRate
        End Get
    End Property

    Public Property StdHrs() As String
        Set(value As String)
            If Me._StdHrs <> value Then
                _StdHrs = value
                _isChanged = True
            End If
        End Set
        Get
            Return _StdHrs
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateId", InmateId)
        nvc.Add("@WR_Began", WR_Began)
        nvc.Add("@WR_End", WR_End)
        nvc.Add("@PayFreq", PayFreq)
        nvc.Add("@CkRunfirst", CkRunfirst)
        nvc.Add("@CkRunLast", CkRunLast)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@CkRunDt", CkRunDt)
        nvc.Add("@HrlyRate", HrlyRate)
        nvc.Add("@StdHrs", StdHrs)
        nvc.Add("@LstDayWrkRel", LstDayWrkRel)

        sql = "Insert into wrk_Inmate_WR("
        sql += "InmateId,WR_Began,WR_End,PayFreq,CkRunfirst,CkRunLast,Updtby,EffDate,CkRunDt,HrlyRate,StdHrs,LstDayWrkRel) Values ("
        sql += "@InmateId,@WR_Began,@WR_End,@PayFreq,@CkRunfirst,@CkRunLast,@Updtby,@EffDate,@CkRunDt,@HrlyRate,@StdHrs,@LstDayWrkRel)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@WRID", WRID)
        nvc.Add("@InmateId", InmateId)
        nvc.Add("@WR_Began", WR_Began)
        nvc.Add("@WR_End", WR_End)
        nvc.Add("@PayFreq", PayFreq)
        nvc.Add("@CkRunfirst", CkRunfirst)
        nvc.Add("@CkRunLast", CkRunLast)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@CkRunDt", CkRunDt)
        nvc.Add("@HrlyRate", HrlyRate)
        nvc.Add("@StdHrs", StdHrs)
        nvc.Add("@LstDayWrkRel", LstDayWrkRel)

        sql = "Update wrk_Inmate_WR set "
        sql += "InmateId = @InmateId,WR_Began = @WR_Began,LstDayWrkRel = @LstDayWrkRel, WR_End = @WR_End,PayFreq = @PayFreq,CkRunfirst = @CkRunfirst,CkRunLast = @CkRunLast,Updtby = @Updtby,EffDate = @EffDate,CkRunDt = @CkRunDt,HrlyRate = @HrlyRate,StdHrs = @StdHrs where WRID = @WRID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function

    Public Function SaveChangesDelete() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@WRID", WRID)

        sql = "Delete From wrk_Inmate_WR where "
        sql += "WRID = @WRID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
