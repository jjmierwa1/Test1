Imports Microsoft.VisualBasic
Imports System.Data

Public Class SysDefaults
    Public _ReturnValues As DataTable
    Private _EmailServer As String
    Private _EmailFrom As String
    Private _EmailTo As String
    Private _EmailToTest As String
    Private _ProgramLoc As String
    Private _ProgramVersion As String
    Private _Company As String
    Private _FileLocation As String
    Private _Domain As String
    Private _POSFileLoc As String
    Private _POSAcctNbr As String
    Private _DomainPath As String
    Private _LstNbrUsed As Integer = 0
    Private _AuditNbrDays As Integer = 0
    Private _LstReceiptNbr As Integer = 0

    Sub New()
        _ReturnValues = JNTS.QueryDataTable("select * from sp_xlat where TranslateName = 'SysDefaults'", "db.dsn")
        For Each x As DataRow In _ReturnValues.Rows
            If Trim(LCase(x("Description"))) = "posacctnbr" Then
                _POSAcctNbr = x("Value_LongText")
            End If

            If Trim(LCase(x("Description"))) = "posdestinationloc" Then
                _POSFileLoc = x("Value_LongText")
            End If


            If Trim(LCase(x("Description"))) = "lstnbrused" Then
                _LstNbrUsed = x("Value_Integer")
            End If

            If Trim(LCase(x("Description"))) = "lastreceiptnbr" Then
                _LstReceiptNbr = x("Value_Integer")
            End If

            If Trim(LCase(x("Description"))) = "emailserver" Then
                _EmailServer = x("Value_LongText")
            End If

            If Trim(LCase(x("Description"))) = "emailfrom" Then
                _EmailFrom = x("Value_LongText")
            End If

            If Trim(LCase(x("Description"))) = "emailto" Then
                _EmailTo = x("Value_longText")
            End If

            If Trim(LCase(x("Description"))) = "programurl" Then
                _ProgramLoc = x("Value_longText")
            End If

            If Trim(LCase(x("Description"))) = "releasenbr" Then
                _ProgramVersion = x("Value_longText")
            End If

            If Trim(LCase(x("Description"))) = "auditfrequency" Then
                _AuditNbrDays = x("Value_Integer")
            End If

            If Trim(LCase(x("Description"))) = "filelocation" Then
                _FileLocation = x("Value_LongText")
            End If

            If Trim(LCase(x("Description"))) = "company" Then
                _Company = x("Value_LongText")
            End If

            If Trim(LCase(x("Description"))) = "domain" Then
                _Domain = x("Value_LongText")
            End If

            If Trim(LCase(x("Description"))) = "domainpath" Then
                _DomainPath = x("Value_LongText")
            End If


        Next
    End Sub

    Public Property LstNbrUsed() As Integer
        Get
            Return _LstNbrUsed
        End Get
        Set(ByVal value As Integer)

            _LstNbrUsed = value
            Dim sql As String = "Update sp_xlat set Value_Integer = " & _LstNbrUsed & " Where TranslateName = 'IdentitySysDefaults' and Description = 'LstNbrUsed'"
            JNTS.QueryExec(sql, "db.dsn")

            'example
            '_LstNbrUsed = Convert.ToInt32(value)

            'If JNTS.ValidateIsNumeric(value) = True Then
            '    'yellow box error.
            '    Throw New Exception("Value must be an integer. The current value is: --" & value & "--")
            'Else
            '    _LstNbrUsed = value
            '    Dim sql As String = "Update sp_xlat set Value_Integer = " & _LstNbrUsed & " Where TranslateName = 'IdentitySysDefaults' and Description = 'LstNbrUsed'"
            '    JNTS.QueryExec(sql, "db.dsn")
            'End If

        End Set
    End Property

    Public ReadOnly Property POSAcctNbr() As String
        Get
            Return _POSAcctNbr
        End Get
    End Property

    Public ReadOnly Property POSFileLoc() As String
        Get
            Return _POSFileLoc
        End Get
    End Property


    Public ReadOnly Property Domain() As String
        Get
            Return _Domain
        End Get
    End Property

    Public ReadOnly Property DomainPath() As String
        Get
            Return _DomainPath
        End Get
    End Property


    Public ReadOnly Property AuditNbrDays() As Integer
        Get
            Return _AuditNbrDays
        End Get
    End Property

    Public ReadOnly Property Company() As String
        Get
            Return _Company
        End Get
    End Property

    Public ReadOnly Property FileLocation() As String
        Get
            Return _FileLocation
        End Get
    End Property

    Public ReadOnly Property EmailToTest() As String
        Get
            Return _EmailToTest
        End Get
    End Property

    Public ReadOnly Property ProgramVersion() As String
        Get
            Return _ProgramVersion
        End Get
    End Property

    Public ReadOnly Property ProgramLoc() As String
        Get
            Return _ProgramLoc
        End Get
    End Property

    Public ReadOnly Property EmailServer() As String
        Get
            Return _EmailServer
        End Get
    End Property

    Public ReadOnly Property EmailFrom() As String
        Get
            Return _EmailFrom
        End Get
    End Property

    Public ReadOnly Property EmailTo() As String
        Get
            Return _EmailTo
        End Get
    End Property
End Class
