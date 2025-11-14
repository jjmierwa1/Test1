Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_xxLegacyArrearage
    Private _id As String = ""
    Private _Book_no As String = ""
    Private _Paid_ToDate As String = ""
    Private _Arrearage As String = ""
    Private _Total_Due As String = ""
    Private _Total_Paid As String = ""
    Private _Acct_ID As String = ""
    Private _TransCode As String = ""
    Private _EffDate As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from xxLegacyArrearage where id = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _id = x("id")
            _Book_no = x("Book_no")
            _Paid_ToDate = x("Paid_ToDate")
            _Arrearage = x("Arrearage")
            _Total_Due = x("Total_Due")
            _Total_Paid = x("Total_Paid")
            _Acct_ID = x("Acct_ID")
            _TransCode = x("TransCode")
            _EffDate = x("EffDate")
        Next

        _isChanged = False


    End Sub

    Public Property id() As String
        Set(value As String)
            If Me._id <> value Then
                _id = value
                _isChanged = True
            End If
        End Set
        Get
            Return _id
        End Get
    End Property

    Public Property Book_no() As String
        Set(value As String)
            If Me._Book_no <> value Then
                _Book_no = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Book_no
        End Get
    End Property

    Public Property Paid_ToDate() As String
        Set(value As String)
            If Me._Paid_ToDate <> value Then
                _Paid_ToDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Paid_ToDate
        End Get
    End Property

    Public Property Arrearage() As String
        Set(value As String)
            If Me._Arrearage <> value Then
                _Arrearage = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Arrearage
        End Get
    End Property

    Public Property Total_Due() As String
        Set(value As String)
            If Me._Total_Due <> value Then
                _Total_Due = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Total_Due
        End Get
    End Property

    Public Property Total_Paid() As String
        Set(value As String)
            If Me._Total_Paid <> value Then
                _Total_Paid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Total_Paid
        End Get
    End Property

    Public Property Acct_ID() As String
        Set(value As String)
            If Me._Acct_ID <> value Then
                _Acct_ID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Acct_ID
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
        nvc.Add("@Book_no", Book_no)
        nvc.Add("@Paid_ToDate", Paid_ToDate)
        nvc.Add("@Arrearage", Arrearage)
        nvc.Add("@Total_Due", Total_Due)
        nvc.Add("@Total_Paid", Total_Paid)
        nvc.Add("@Acct_ID", Acct_ID)
        nvc.Add("@TransCode", TransCode)
        nvc.Add("@EffDate", EffDate)

        sql = "Insert into xxLegacyArrearage("
        sql += "Book_no,Paid_ToDate,Arrearage,Total_Due,Total_Paid,Acct_ID,TransCode,EffDate) Values ("
        sql += "@Book_no,@Paid_ToDate,@Arrearage,@Total_Due,@Total_Paid,@Acct_ID,@TransCode,@EffDate)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@id", id)
        nvc.Add("@Book_no", Book_no)
        nvc.Add("@Paid_ToDate", Paid_ToDate)
        nvc.Add("@Arrearage", Arrearage)
        nvc.Add("@Total_Due", Total_Due)
        nvc.Add("@Total_Paid", Total_Paid)
        nvc.Add("@Acct_ID", Acct_ID)
        nvc.Add("@TransCode", TransCode)
        nvc.Add("@EffDate", EffDate)

        sql = "Update xxLegacyArrearage set "
        sql += "Book_no = @Book_no,Paid_ToDate = @Paid_ToDate,Arrearage = @Arrearage,Total_Due = @Total_Due,Total_Paid = @Total_Paid,Acct_ID = @Acct_ID,TransCode = @TransCode,EffDate = @EffDate where id = @id"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
