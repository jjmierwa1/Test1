Imports Microsoft.VisualBasic
Imports System.Data


Public Class tbl_wrk_xxSearchName
    Private _id As String = ""
    Private _Guid As String = ""
    Private _FcarNo As String = ""
    Private _First As String = ""
    Private _Last As String = ""
    Private _Middle As String = ""
    Private _DOB As String = ""
    Private _myBirthday As String = ""
    Private _Street1 As String = ""
    Private _City As String = ""
    Private _state As String = ""
    Private _Zip As String = ""
    Private _HomePh As String = ""
    Private _EffDt As String = ""
    Private _AddedBy As String = ""
    Private _Sex As String = ""
    Private _APT_FLR As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_xxSearchName where id = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _id = x("id")
            _Guid = x("Guid")
            _FcarNo = x("FcarNo")
            _First = x("First")
            _Last = x("Last")
            _Middle = x("Middle")
            _DOB = x("DOB")
            _myBirthday = x("myBirthday")
            _Street1 = x("Street1")
            _City = x("City")
            _state = x("state")
            _Zip = x("Zip")
            _HomePh = x("HomePh")
            _EffDt = x("EffDt")
            _AddedBy = x("AddedBy")
            _Sex = x("Sex")
            _APT_FLR = x("APT_FLR")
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

    Public Property Guid() As String
        Set(value As String)
            If Me._Guid <> value Then
                _Guid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Guid
        End Get
    End Property

    Public Property FcarNo() As String
        Set(value As String)
            If Me._FcarNo <> value Then
                _FcarNo = value
                _isChanged = True
            End If
        End Set
        Get
            Return _FcarNo
        End Get
    End Property

    Public Property First() As String
        Set(value As String)
            If Me._First <> value Then
                _First = value
                _isChanged = True
            End If
        End Set
        Get
            Return _First
        End Get
    End Property

    Public Property Last() As String
        Set(value As String)
            If Me._Last <> value Then
                _Last = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Last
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

    Public Property myBirthday() As String
        Set(value As String)
            If Me._myBirthday <> value Then
                _myBirthday = value
                _isChanged = True
            End If
        End Set
        Get
            Return _myBirthday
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

    Public Property state() As String
        Set(value As String)
            If Me._state <> value Then
                _state = value
                _isChanged = True
            End If
        End Set
        Get
            Return _state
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

    Public Property EffDt() As String
        Set(value As String)
            If Me._EffDt <> value Then
                _EffDt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _EffDt
        End Get
    End Property

    Public Property AddedBy() As String
        Set(value As String)
            If Me._AddedBy <> value Then
                _AddedBy = value
                _isChanged = True
            End If
        End Set
        Get
            Return _AddedBy
        End Get
    End Property

    Public Property Sex() As String
        Set(value As String)
            If Me._Sex <> value Then
                _Sex = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Sex
        End Get
    End Property

    Public Property APT_FLR() As String
        Set(value As String)
            If Me._APT_FLR <> value Then
                _APT_FLR = value
                _isChanged = True
            End If
        End Set
        Get
            Return _APT_FLR
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@Guid", Guid)
        nvc.Add("@FcarNo", FcarNo)
        nvc.Add("@First", First)
        nvc.Add("@Last", Last)
        nvc.Add("@Middle", Middle)
        nvc.Add("@DOB", DOB)
        nvc.Add("@myBirthday", myBirthday)
        nvc.Add("@Street1", Street1)
        nvc.Add("@City", City)
        nvc.Add("@state", state)
        nvc.Add("@Zip", Zip)
        nvc.Add("@HomePh", HomePh)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@AddedBy", AddedBy)
        nvc.Add("@Sex", Sex)
        nvc.Add("@APT_FLR", APT_FLR)

        sql = "Insert into wrk_xxSearchName("
        sql += "Guid,FcarNo,First,Last,Middle,DOB,myBirthday,Street1,City,state,Zip,HomePh,EffDt,AddedBy,Sex,APT_FLR) Values ("
        sql += "@Guid,@FcarNo,@First,@Last,@Middle,@DOB,@myBirthday,@Street1,@City,@state,@Zip,@HomePh,@EffDt,@AddedBy,@Sex,@APT_FLR)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return Recordid
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@id", id)
        nvc.Add("@Guid", Guid)
        nvc.Add("@FcarNo", FcarNo)
        nvc.Add("@First", First)
        nvc.Add("@Last", Last)
        nvc.Add("@Middle", Middle)
        nvc.Add("@DOB", DOB)
        nvc.Add("@myBirthday", myBirthday)
        nvc.Add("@Street1", Street1)
        nvc.Add("@City", City)
        nvc.Add("@state", state)
        nvc.Add("@Zip", Zip)
        nvc.Add("@HomePh", HomePh)
        nvc.Add("@EffDt", EffDt)
        nvc.Add("@AddedBy", AddedBy)
        nvc.Add("@Sex", Sex)
        nvc.Add("@APT_FLR", APT_FLR)

        sql = "Update wrk_xxSearchName set "
        sql += "Guid = @Guid,FcarNo = @FcarNo,First = @First,Last = @Last,Middle = @Middle,DOB = @DOB,myBirthday = @myBirthday,Street1 = @Street1,City = @City,state = @state,Zip = @Zip,HomePh = @HomePh,EffDt = @EffDt,AddedBy = @AddedBy,Sex = @Sex,APT_FLR = @APT_FLR where id = @id"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return Recordid
    End Function
End Class
