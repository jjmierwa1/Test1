Imports Microsoft.VisualBasic
Imports System.Data


Public Class vw_vwtm_CurrentWrkd
Private _ID As String = ""
Private _PAYPERIOD As String = ""
Private _WEEKNBR As String = ""
Private _JOBRECID As String = ""
Private _DAYNBR As String = ""
Private _time_in As String = ""
Private _time_out As String = ""
Private _totaltime As String = ""
Private _totalcalc As String = ""
Private _totalrule As String = ""
Private _autoinoutflag As String = ""
Private _Ruleflag As String = ""
Private _noteflag As String = ""
Private _processed As String = ""
Private _comments As String = ""
Private _updtby As String = ""
Private _updttime As String = ""
Private _TRC As String = ""
Private _wrkday As String = ""
Private _DayDescr As String = ""
Private _DisplayDate As String = ""
Private _timein As String = ""
Private _timeout As String = ""
Private _isChanged As Boolean = False
Public _ReturnValues As DataTable

Sub New()


End Sub

Sub New(ByVal TableID as string)

Dim nvc As New NameValueCollection
nvc.Add("@TableID", TableID)
Dim sql As String = "Select * from vwtm_CurrentWrkd where ID = @tableid"
Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

For Each x As DataRow In dt.Rows

_ID = x("ID")
_PAYPERIOD = x("PAYPERIOD")
_WEEKNBR = x("WEEKNBR")
_JOBRECID = x("JOBRECID")
_DAYNBR = x("DAYNBR")
_time_in = x("time_in")
_time_out = x("time_out")
_totaltime = x("totaltime")
_totalcalc = x("totalcalc")
_totalrule = x("totalrule")
_autoinoutflag = x("autoinoutflag")
_Ruleflag = x("Ruleflag")
_noteflag = x("noteflag")
_processed = x("processed")
_comments = x("comments")
_updtby = x("updtby")
_updttime = x("updttime")
_TRC = x("TRC")
_wrkday = x("wrkday")
_DayDescr = x("DayDescr")
_DisplayDate = x("DisplayDate")
_timein = x("timein")
_timeout = x("timeout")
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

Public Property PAYPERIOD() As String
Set(value As String)
If Me._PAYPERIOD <> value Then
_PAYPERIOD = value
_isChanged = True
End If
End Set
Get
Return _PAYPERIOD
End Get
End Property

Public Property WEEKNBR() As String
Set(value As String)
If Me._WEEKNBR <> value Then
_WEEKNBR = value
_isChanged = True
End If
End Set
Get
Return _WEEKNBR
End Get
End Property

Public Property JOBRECID() As String
Set(value As String)
If Me._JOBRECID <> value Then
_JOBRECID = value
_isChanged = True
End If
End Set
Get
Return _JOBRECID
End Get
End Property

Public Property DAYNBR() As String
Set(value As String)
If Me._DAYNBR <> value Then
_DAYNBR = value
_isChanged = True
End If
End Set
Get
Return _DAYNBR
End Get
End Property

Public Property time_in() As String
Set(value As String)
If Me._time_in <> value Then
_time_in = value
_isChanged = True
End If
End Set
Get
Return _time_in
End Get
End Property

Public Property time_out() As String
Set(value As String)
If Me._time_out <> value Then
_time_out = value
_isChanged = True
End If
End Set
Get
Return _time_out
End Get
End Property

Public Property totaltime() As String
Set(value As String)
If Me._totaltime <> value Then
_totaltime = value
_isChanged = True
End If
End Set
Get
Return _totaltime
End Get
End Property

Public Property totalcalc() As String
Set(value As String)
If Me._totalcalc <> value Then
_totalcalc = value
_isChanged = True
End If
End Set
Get
Return _totalcalc
End Get
End Property

Public Property totalrule() As String
Set(value As String)
If Me._totalrule <> value Then
_totalrule = value
_isChanged = True
End If
End Set
Get
Return _totalrule
End Get
End Property

Public Property autoinoutflag() As String
Set(value As String)
If Me._autoinoutflag <> value Then
_autoinoutflag = value
_isChanged = True
End If
End Set
Get
Return _autoinoutflag
End Get
End Property

Public Property Ruleflag() As String
Set(value As String)
If Me._Ruleflag <> value Then
_Ruleflag = value
_isChanged = True
End If
End Set
Get
Return _Ruleflag
End Get
End Property

Public Property noteflag() As String
Set(value As String)
If Me._noteflag <> value Then
_noteflag = value
_isChanged = True
End If
End Set
Get
Return _noteflag
End Get
End Property

Public Property processed() As String
Set(value As String)
If Me._processed <> value Then
_processed = value
_isChanged = True
End If
End Set
Get
Return _processed
End Get
End Property

Public Property comments() As String
Set(value As String)
If Me._comments <> value Then
_comments = value
_isChanged = True
End If
End Set
Get
Return _comments
End Get
End Property

Public Property updtby() As String
Set(value As String)
If Me._updtby <> value Then
_updtby = value
_isChanged = True
End If
End Set
Get
Return _updtby
End Get
End Property

Public Property updttime() As String
Set(value As String)
If Me._updttime <> value Then
_updttime = value
_isChanged = True
End If
End Set
Get
Return _updttime
End Get
End Property

Public Property TRC() As String
Set(value As String)
If Me._TRC <> value Then
_TRC = value
_isChanged = True
End If
End Set
Get
Return _TRC
End Get
End Property

Public Property wrkday() As String
Set(value As String)
If Me._wrkday <> value Then
_wrkday = value
_isChanged = True
End If
End Set
Get
Return _wrkday
End Get
End Property

Public Property DayDescr() As String
Set(value As String)
If Me._DayDescr <> value Then
_DayDescr = value
_isChanged = True
End If
End Set
Get
Return _DayDescr
End Get
End Property

Public Property DisplayDate() As String
Set(value As String)
If Me._DisplayDate <> value Then
_DisplayDate = value
_isChanged = True
End If
End Set
Get
Return _DisplayDate
End Get
End Property

Public Property timein() As String
Set(value As String)
If Me._timein <> value Then
_timein = value
_isChanged = True
End If
End Set
Get
Return _timein
End Get
End Property

Public Property timeout() As String
Set(value As String)
If Me._timeout <> value Then
_timeout = value
_isChanged = True
End If
End Set
Get
Return _timeout
End Get
End Property




end class
