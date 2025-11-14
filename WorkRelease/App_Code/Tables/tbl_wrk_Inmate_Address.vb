Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_Inmate_Address
    Private _AddressID As String = ""
    Private _InmateID As String = ""
    Private _Street1 As String = ""
    Private _AptNbr As String = ""
    Private _City As String = ""
    Private _State As String = ""
    Private _Zip As String = ""
    Private _Updtby As String = ""
    Private _EffDate As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Inmate_Address where AddressID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _AddressID = x("AddressID")
            _InmateID = x("InmateID")
            _Street1 = x("Street1")
            _AptNbr = x("AptNbr")
            _City = x("City")
            _State = x("State")
            _Zip = x("Zip")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
        Next

        _isChanged = False


    End Sub

    Public Property AddressID() As String
        Set(value As String)
            If Me._AddressID <> value Then
                _AddressID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AddressID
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

    Public Property Street1() As String
        Set(value As String)
            If Me._Street1 <> value Then
                _Street1 = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Street1
        End Get
    End Property

    Public Property AptNbr() As String
        Set(value As String)
            If Me._AptNbr <> value Then
                _AptNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AptNbr
        End Get
    End Property

    Public Property City() As String
        Set(value As String)
            If Me._City <> value Then
                _City = value
                _isChanged = True
            End If
        End Set
        Get
            Return _City
        End Get
    End Property

    Public Property State() As String
        Set(value As String)
            If Me._State <> value Then
                _State = value
                _isChanged = True
            End If
        End Set
        Get
            Return _State
        End Get
    End Property

    Public Property Zip() As String
        Set(value As String)
            If Me._Zip <> value Then
                _Zip = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Zip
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




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Street1", Street1)
        nvc.Add("@AptNbr", AptNbr)
        nvc.Add("@City", City)
        nvc.Add("@State", State)
        nvc.Add("@Zip", Zip)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)

        sql = "Insert into wrk_Inmate_Address("
        sql += "InmateID,Street1,AptNbr,City,State,Zip,Updtby,EffDate) Values ("
        sql += "@InmateID,@Street1,@AptNbr,@City,@State,@Zip,@Updtby,@EffDate)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@AddressID", AddressID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Street1", Street1)
        nvc.Add("@AptNbr", AptNbr)
        nvc.Add("@City", City)
        nvc.Add("@State", State)
        nvc.Add("@Zip", Zip)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)

        sql = "Update wrk_Inmate_Address set "
        sql += "InmateID = @InmateID,Street1 = @Street1,AptNbr = @AptNbr,City = @City,State = @State,Zip = @Zip,Updtby = @Updtby,EffDate = @EffDate where AddressID = @AddressID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
