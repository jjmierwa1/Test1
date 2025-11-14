Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_Inmate_Charges
    Private _ChargeID As String
    Private _InmateID As String
    Private _FCCIRCNO As String
    Private _Book_Num As String
    Private _Book_ID As String
    Private _armainid As String
    Private _Arre_ID As String
    Private _Charge As String
    Private _EffDt As String
    Private _UpDtBy As String
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Inmate_Charges where ChargeID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _ChargeID = x("ChargeID")
            _InmateID = x("InmateID")
            _FCCIRCNO = x("FCCIRCNO")
            _Book_Num = x("Book_Num")
            _Book_ID = x("Book_ID")
            _armainid = x("armainid")
            _Arre_ID = x("Arre_ID")
            _Charge = x("Charge")
            _EffDt = x("EffDt")
            _UpDtBy = x("UpDtBy")
        Next
    End Sub

    Public Property ChargeID() As String
        Set(value As String)
            _ChargeID = value
            _isChanged = True
        End Set
        Get
            Return _ChargeID
        End Get
    End Property

    Public Property InmateID() As String
        Set(value As String)
            _InmateID = value
            _isChanged = True
        End Set
        Get
            Return _InmateID
        End Get
    End Property

    Public Property FCCIRCNO() As String
        Set(value As String)
            _FCCIRCNO = value
            _isChanged = True
        End Set
        Get
            Return _FCCIRCNO
        End Get
    End Property

    Public Property Book_Num() As String
        Set(value As String)
            _Book_Num = value
            _isChanged = True
        End Set
        Get
            Return _Book_Num
        End Get
    End Property

    Public Property Book_ID() As String
        Set(value As String)
            _Book_ID = value
            _isChanged = True
        End Set
        Get
            Return _Book_ID
        End Get
    End Property

    Public Property armainid() As String
        Set(value As String)
            _armainid = value
            _isChanged = True
        End Set
        Get
            Return _armainid
        End Get
    End Property

    Public Property Arre_ID() As String
        Set(value As String)
            _Arre_ID = value
            _isChanged = True
        End Set
        Get
            Return _Arre_ID
        End Get
    End Property

    Public Property Charge() As String
        Set(value As String)
            _Charge = value
            _isChanged = True
        End Set
        Get
            Return _Charge
        End Get
    End Property

    Public Property EffDt() As String
        Set(value As String)
            _EffDt = value
            _isChanged = True
        End Set
        Get
            Return _EffDt
        End Get
    End Property

    Public Property UpDtBy() As String
        Set(value As String)
            _UpDtBy = value
            _isChanged = True
        End Set
        Get
            Return _UpDtBy
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@FCCIRCNO", FCCIRCNO)
        nvc.Add("@Book_Num", Book_Num)
        nvc.Add("@Book_ID", Book_ID)
        nvc.Add("@armainid", armainid)
        nvc.Add("@Arre_ID", Arre_ID)
        nvc.Add("@Charge", Charge)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@UpDtBy", UpDtBy)

        sql = "Insert into wrk_Inmate_Charges("
        sql += "InmateID,FCCIRCNO,Book_Num,Book_ID,armainid,Arre_ID,Charge,EffDt,UpDtBy) Values ("
        sql += "@InmateID,@FCCIRCNO,@Book_Num,@Book_ID,@armainid,@Arre_ID,@Charge,@EffDt,@UpDtBy)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
