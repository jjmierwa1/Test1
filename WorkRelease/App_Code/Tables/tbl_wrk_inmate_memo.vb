Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_inmate_memo
    Private _MemoDBID As String = ""
    Private _InmateID As String = ""
    Private _MemoDate As String = ""
    Private _MemoAuthor As String = ""
    Private _MemoTxt As String = ""
    Private _MemoExpireDt As String = ""
    Private _MemoExpire As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_inmate_memo where MemoDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _MemoDBID = x("MemoDBID")
            _InmateID = x("InmateID")
            _MemoDate = x("MemoDate")
            _MemoAuthor = x("MemoAuthor")
            _MemoTxt = x("MemoTxt")
            _MemoExpireDt = x("MemoExpireDt")
            _MemoExpire = x("MemoExpire")
        Next

        _isChanged = False


    End Sub

    Public Property MemoDBID() As String
        Set(value As String)
            If Me._MemoDBID <> value Then
                _MemoDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _MemoDBID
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

    Public Property MemoDate() As String
        Set(value As String)
            If Me._MemoDate <> value Then
                _MemoDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _MemoDate
        End Get
    End Property

    Public Property MemoAuthor() As String
        Set(value As String)
            If Me._MemoAuthor <> value Then
                _MemoAuthor = value
                _isChanged = True
            End If
        End Set
        Get
            Return _MemoAuthor
        End Get
    End Property

    Public Property MemoTxt() As String
        Set(value As String)
            If Me._MemoTxt <> value Then
                _MemoTxt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _MemoTxt
        End Get
    End Property

    Public Property MemoExpireDt() As String
        Set(value As String)
            If Me._MemoExpireDt <> value Then
                _MemoExpireDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _MemoExpireDt
        End Get
    End Property

    Public Property MemoExpire() As String
        Set(value As String)
            If Me._MemoExpire <> value Then
                _MemoExpire = value
                _isChanged = True
            End If
        End Set
        Get
            Return _MemoExpire
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@MemoDate", MemoDate)
        nvc.Add("@MemoAuthor", MemoAuthor)
        nvc.Add("@MemoTxt", MemoTxt)
        nvc.Add("@MemoExpireDt", MemoExpireDt)
        nvc.Add("@MemoExpire", MemoExpire)

        sql = "Insert into wrk_inmate_memo("
        sql += "InmateID,MemoDate,MemoAuthor,MemoTxt,MemoExpireDt,MemoExpire) Values ("
        sql += "@InmateID,@MemoDate,@MemoAuthor,@MemoTxt,@MemoExpireDt,@MemoExpire)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@MemoDBID", MemoDBID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@MemoDate", MemoDate)
        nvc.Add("@MemoAuthor", MemoAuthor)
        nvc.Add("@MemoTxt", MemoTxt)
        nvc.Add("@MemoExpireDt", MemoExpireDt)
        nvc.Add("@MemoExpire", MemoExpire)

        sql = "Update wrk_inmate_memo set "
        sql += "InmateID = @InmateID,MemoDate = @MemoDate,MemoAuthor = @MemoAuthor,MemoTxt = @MemoTxt,MemoExpireDt = @MemoExpireDt,MemoExpire = @MemoExpire where MemoDBID = @MemoDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
