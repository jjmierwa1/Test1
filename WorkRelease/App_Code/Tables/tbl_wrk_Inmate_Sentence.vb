Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_Inmate_Sentence
    Private _SentenceID As String
    Private _InmateID As String
    Private _IleadSentID As String
    Private _Book_ID As String
    Private _SentDate As String
    Private _SentYear As String
    Private _SentMonth As String
    Private _SentDay As String
    Private _MaxRelDate As String
    Private _MinRelDate As String
    Private _Sentnote As String
    Private _EffDt As String
    Private _UpDtBy As String
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Inmate_Sentence where SentenceID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _SentenceID = x("SentenceID")
            _InmateID = x("InmateID")
            _IleadSentID = x("IleadSentID")
            _Book_ID = x("Book_ID")
            _SentDate = x("SentDate")
            _SentYear = x("SentYear")
            _SentMonth = x("SentMonth")
            _SentDay = x("SentDay")
            _MaxRelDate = x("MaxRelDate")
            _MinRelDate = x("MinRelDate")
            _Sentnote = x("Sentnote")
            _EffDt = x("EffDt")
            _UpDtBy = x("UpDtBy")
        Next
    End Sub

    Public Property SentenceID() As String
        Set(value As String)
            _SentenceID = value
            _isChanged = True
        End Set
        Get
            Return _SentenceID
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

    Public Property IleadSentID() As String
        Set(value As String)
            _IleadSentID = value
            _isChanged = True
        End Set
        Get
            Return _IleadSentID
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

    Public Property SentDate() As String
        Set(value As String)
            _SentDate = value
            _isChanged = True
        End Set
        Get
            Return _SentDate
        End Get
    End Property

    Public Property SentYear() As String
        Set(value As String)
            _SentYear = value
            _isChanged = True
        End Set
        Get
            Return _SentYear
        End Get
    End Property

    Public Property SentMonth() As String
        Set(value As String)
            _SentMonth = value
            _isChanged = True
        End Set
        Get
            Return _SentMonth
        End Get
    End Property

    Public Property SentDay() As String
        Set(value As String)
            _SentDay = value
            _isChanged = True
        End Set
        Get
            Return _SentDay
        End Get
    End Property

    Public Property MaxRelDate() As String
        Set(value As String)
            _MaxRelDate = value
            _isChanged = True
        End Set
        Get
            Return _MaxRelDate
        End Get
    End Property

    Public Property MinRelDate() As String
        Set(value As String)
            _MinRelDate = value
            _isChanged = True
        End Set
        Get
            Return _MinRelDate
        End Get
    End Property

    Public Property Sentnote() As String
        Set(value As String)
            _Sentnote = value
            _isChanged = True
        End Set
        Get
            Return _Sentnote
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
        nvc.Add("@IleadSentID", IleadSentID)
        nvc.Add("@Book_ID", Book_ID)
        nvc.Add("@SentDate", SentDate)
        nvc.Add("@SentYear", SentYear)
        nvc.Add("@SentMonth", SentMonth)
        nvc.Add("@SentDay", SentDay)
        nvc.Add("@MaxRelDate", MaxRelDate)
        nvc.Add("@MinRelDate", MinRelDate)
        nvc.Add("@Sentnote", Sentnote)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@UpDtBy", UpDtBy)

        sql = "Insert into wrk_Inmate_Sentence("
        sql += "InmateID,IleadSentID,Book_ID,SentDate,SentYear,SentMonth,SentDay,MaxRelDate,MinRelDate,Sentnote,EffDt,UpDtBy) Values ("
        sql += "@InmateID,@IleadSentID,@Book_ID,@SentDate,@SentYear,@SentMonth,@SentDay,@MaxRelDate,@MinRelDate,@Sentnote,@EffDt,@UpDtBy)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
