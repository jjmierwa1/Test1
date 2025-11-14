Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_inmate
    Private _InmateID As String = "0"
    Private _Book_No As String = ""
    Private _FirstName As String = ""
    Private _LastName As String = ""
    Private _Middle As String = ""
    Private _Gender As String = ""
    Private _DOB As String = ""
    Private _HomePh As String = ""
    Private _CellPh As String = ""
    Private _WorkPh As String = ""
    Private _WrkExt As String = ""
    Private _Updtby As String = ""
    Private _EffDate As String = ""
    Private _WRType As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_inmate where InmateID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _InmateID = x("InmateID")
            _Book_No = x("Book_No")
            _FirstName = x("FirstName")
            _LastName = x("LastName")
            _Middle = x("Middle")
            _Gender = x("Gender")
            _DOB = x("DOB")
            _HomePh = x("HomePh")
            _CellPh = x("CellPh")
            _WorkPh = x("WorkPh")
            _WrkExt = x("WrkExt")
            _Updtby = x("Updtby")
            _EffDate = x("EffDate")
            _WRType = x("WRType")
        Next

        _isChanged = False


    End Sub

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

    Public Property Book_No() As String
        Set(value As String)
            If Me._Book_No <> value Then
                _Book_No = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Book_No
        End Get
    End Property

    Public Property FirstName() As String
        Set(value As String)
            If Me._FirstName <> value Then
                _FirstName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _FirstName
        End Get
    End Property

    Public Property LastName() As String
        Set(value As String)
            If Me._LastName <> value Then
                _LastName = value
                _isChanged = True
            End If
        End Set
        Get
            Return _LastName
        End Get
    End Property

    Public Property Middle() As String
        Set(value As String)
            If Me._Middle <> value Then
                _Middle = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Middle
        End Get
    End Property

    Public Property Gender() As String
        Set(value As String)
            If Me._Gender <> value Then
                _Gender = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Gender
        End Get
    End Property

    Public Property DOB() As String
        Set(value As String)
            If Me._DOB <> value Then
                _DOB = value
                _isChanged = True
            End If
        End Set
        Get
            Return _DOB
        End Get
    End Property

    Public Property HomePh() As String
        Set(value As String)
            If Me._HomePh <> value Then
                _HomePh = value
                _isChanged = True
            End If
        End Set
        Get
            Return _HomePh
        End Get
    End Property

    Public Property CellPh() As String
        Set(value As String)
            If Me._CellPh <> value Then
                _CellPh = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CellPh
        End Get
    End Property

    Public Property WorkPh() As String
        Set(value As String)
            If Me._WorkPh <> value Then
                _WorkPh = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WorkPh
        End Get
    End Property

    Public Property WrkExt() As String
        Set(value As String)
            If Me._WrkExt <> value Then
                _WrkExt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WrkExt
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

    Public Property WRType() As String
        Set(value As String)
            If Me._WRType <> value Then
                _WRType = value
                _isChanged = True
            End If
        End Set
        Get
            Return _WRType
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@Book_No", Book_No)
        nvc.Add("@FirstName", FirstName)
        nvc.Add("@LastName", LastName)
        nvc.Add("@Middle", Middle)
        nvc.Add("@Gender", Gender)
        nvc.Add("@DOB", DOB)
        nvc.Add("@HomePh", HomePh)
        nvc.Add("@CellPh", CellPh)
        nvc.Add("@WorkPh", WorkPh)
        nvc.Add("@WrkExt", WrkExt)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@WRType", WRType)

        sql = "Insert into wrk_inmate("
        sql += "Book_No,FirstName,LastName,Middle,Gender,DOB,HomePh,CellPh,WorkPh,WrkExt,Updtby,EffDate,WRType) Values ("
        sql += "@Book_No,@FirstName,@LastName,@Middle,@Gender,@DOB,@HomePh,@CellPh,@WorkPh,@WrkExt,@Updtby,@EffDate,@WRType)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Book_No", Book_No)
        nvc.Add("@FirstName", FirstName)
        nvc.Add("@LastName", LastName)
        nvc.Add("@Middle", Middle)
        nvc.Add("@Gender", Gender)
        nvc.Add("@DOB", DOB)
        nvc.Add("@HomePh", HomePh)
        nvc.Add("@CellPh", CellPh)
        nvc.Add("@WorkPh", WorkPh)
        nvc.Add("@WrkExt", WrkExt)
        nvc.Add("@Updtby", Updtby)
        nvc.Add("@EffDate", EffDate)
        nvc.Add("@WRType", WRType)

        sql = "Update wrk_inmate set "
        sql += "Book_No = @Book_No,FirstName = @FirstName,LastName = @LastName,Middle = @Middle,Gender = @Gender,DOB = @DOB,HomePh = @HomePh,CellPh = @CellPh,WorkPh = @WorkPh,WrkExt = @WrkExt,Updtby = @Updtby,EffDate = @EffDate,WRType = @WRType where InmateID = @InmateID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
