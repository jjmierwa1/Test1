Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class vw_VWRUNCTNL_PROCESSING
    Private _Runctnldb As String = ""
    Private _Processid As String = ""
    Private _frequencyid As String = ""
    Private _startdate As String = ""
    Private _EndDate As String = ""
    Private _effdtopen As String = ""
    Private _effdtclosed As String = ""
    Private _updtby As String = ""
    Private _BatchStatus As String = ""
    Private _FrequencyIdDescr As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from VWRUNCTNL_PROCESSING where Processid = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _Runctnldb = x("Runctnldb")
            _Processid = x("Processid")
            _frequencyid = x("frequencyid")
            _startdate = x("startdate")
            _EndDate = x("EndDate")
            _effdtopen = x("effdtopen")
            _effdtclosed = x("effdtclosed")
            _updtby = x("updtby")
            _BatchStatus = x("BatchStatus")
            _FrequencyIdDescr = x("FrequencyIdDescr")
        Next

        _isChanged = False


    End Sub

    Public Property Runctnldb() As String
        Set(value As String)
            If Me._Runctnldb <> value Then
                _Runctnldb = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Runctnldb
        End Get
    End Property

    Public Property Processid() As String
        Set(value As String)
            If Me._Processid <> value Then
                _Processid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Processid
        End Get
    End Property

    Public Property frequencyid() As String
        Set(value As String)
            If Me._frequencyid <> value Then
                _frequencyid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _frequencyid
        End Get
    End Property

    Public Property startdate() As String
        Set(value As String)
            If Me._startdate <> value Then
                _startdate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _startdate
        End Get
    End Property

    Public Property EndDate() As String
        Set(value As String)
            If Me._EndDate <> value Then
                _EndDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _EndDate
        End Get
    End Property

    Public Property effdtopen() As String
        Set(value As String)
            If Me._effdtopen <> value Then
                _effdtopen = value
                _isChanged = True
            End If
        End Set
        Get
            Return _effdtopen
        End Get
    End Property

    Public Property effdtclosed() As String
        Set(value As String)
            If Me._effdtclosed <> value Then
                _effdtclosed = value
                _isChanged = True
            End If
        End Set
        Get
            Return _effdtclosed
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

    Public Property BatchStatus() As String
        Set(value As String)
            If Me._BatchStatus <> value Then
                _BatchStatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _BatchStatus
        End Get
    End Property

    Public Property FrequencyIdDescr() As String
        Set(value As String)
            If Me._FrequencyIdDescr <> value Then
                _FrequencyIdDescr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _FrequencyIdDescr
        End Get
    End Property




End Class
