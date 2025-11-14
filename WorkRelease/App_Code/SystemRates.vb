Imports Microsoft.VisualBasic

Public Class SystemRates
    Public _ReturnValues As DataTable
    Private _HD As String
    Private _SK As String
    Private _SD As String
    Private _RB As String


    Sub New()
        _ReturnValues = JNTS.QueryDataTable("select * from sp_xlat where TranslateName = 'SystemRates'", "db.dsn")
        For Each x As DataRow In _ReturnValues.Rows

            If Trim(UCase(x("Value_Text"))) = "HD" Then
                _HD = x("Value_LongText")
            End If

            If Trim(UCase(x("Value_Text"))) = "SK" Then
                _SK = x("Value_LongText")
            End If

            If Trim(UCase(x("Value_Text"))) = "RB" Then
                _RB = x("Value_LongText")
            End If

            If Trim(UCase(x("Value_Text"))) = "SD" Then
                _SD = x("Value_LongText")
            End If


        Next
    End Sub

    Public Shared Function RateList() As DataTable
        Dim dt As DataTable = JNTS.QueryDataTable("select * from sp_xlat where TranslateName = 'SystemRates'", "db.dsn")

        Return dt
    End Function

    Public ReadOnly Property HomeDetention() As String
        Get
            Return _HD
        End Get
    End Property

    Public ReadOnly Property StartupKit() As String
        Get
            Return _SK
        End Get
    End Property

    Public ReadOnly Property RoomBoard() As String
        Get
            Return _RB
        End Get
    End Property

    Public ReadOnly Property SecurityDeposit() As String
        Get
            Return _SD
        End Get
    End Property

End Class
