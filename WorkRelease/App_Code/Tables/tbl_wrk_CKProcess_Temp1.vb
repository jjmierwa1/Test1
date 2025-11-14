Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_CKProcess_Temp1
    Private _CKProcDBID As String = ""
    Private _ProcessID As String = ""
    Private _Schdid As String = ""
    Private _Trans_Code As String = ""
    Private _InmateID As String = ""
    Private _Trans_Amt As String = ""
    Private _Trans_Note As String = ""
    Private _ProcessStatus As String = ""
    Private _Trans_Type As String = ""
    Private _UpDtBy As String = ""
    Private _ProcessDT As String = ""
    Private _SeqNbr As String = ""
    Private _payamt As String = ""
    Private _Acct_id As String = ""
    Private _ReturnCk As String = ""
    Private _Case_No As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable
    Public _QueryValues As DataTable

    Sub New()


    End Sub
    Sub New(ByVal FieldName As String, ByVal FieldValue As String)

        Dim nvc As New NameValueCollection
        nvc.Add("FieldValue", FieldValue)
        Dim sql As String = "Select * from wrk_CKProcess_Temp1 where " & FieldName & " = @FieldValue order by MemoDate"
        _QueryValues = JNTS.QueryDataTable(sql, "db.dsn", nvc)

    End Sub

    Public ReadOnly Property TableList() As DataTable
        Get
            Return _QueryValues
        End Get
    End Property


    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_CKProcess_Temp1 where CKProcDBID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _CKProcDBID = x("CKProcDBID")
            _ProcessID = x("ProcessID")
            _Schdid = x("Schdid")
            _Trans_Code = x("Trans_Code")
            _InmateID = x("InmateID")
            _Trans_Amt = x("Trans_Amt")
            _Trans_Note = x("Trans_Note")
            _ProcessStatus = x("ProcessStatus")
            _Trans_Type = x("Trans_Type")
            _UpDtBy = x("UpDtBy")
            _ProcessDT = x("ProcessDT")
            _SeqNbr = x("SeqNbr")
            _payamt = x("payamt")
            _Acct_id = x("Acct_id")
            _ReturnCk = x("ReturnCk")
            _Case_No = x("Case_No")
        Next

        _isChanged = False


    End Sub

    Public Property CKProcDBID() As String
        Set(value As String)
            If Me._CKProcDBID <> value Then
                _CKProcDBID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CKProcDBID
        End Get
    End Property

    Public Property ProcessID() As String
        Set(value As String)
            If Me._ProcessID <> value Then
                _ProcessID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessID
        End Get
    End Property

    Public Property Schdid() As String
        Set(value As String)
            If Me._Schdid <> value Then
                _Schdid = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Schdid
        End Get
    End Property

    Public Property Trans_Code() As String
        Set(value As String)
            If Me._Trans_Code <> value Then
                _Trans_Code = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Code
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

    Public Property Trans_Amt() As String
        Set(value As String)
            If Me._Trans_Amt <> value Then
                _Trans_Amt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Amt
        End Get
    End Property

    Public Property Trans_Note() As String
        Set(value As String)
            If Me._Trans_Note <> value Then
                _Trans_Note = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Note
        End Get
    End Property

    Public Property ProcessStatus() As String
        Set(value As String)
            If Me._ProcessStatus <> value Then
                _ProcessStatus = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessStatus
        End Get
    End Property

    Public Property Trans_Type() As String
        Set(value As String)
            If Me._Trans_Type <> value Then
                _Trans_Type = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Trans_Type
        End Get
    End Property

    Public Property UpDtBy() As String
        Set(value As String)
            If Me._UpDtBy <> value Then
                _UpDtBy = value
                _isChanged = True
            End If
        End Set
        Get
            Return _UpDtBy
        End Get
    End Property

    Public Property ProcessDT() As String
        Set(value As String)
            If Me._ProcessDT <> value Then
                _ProcessDT = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ProcessDT
        End Get
    End Property

    Public Property SeqNbr() As String
        Set(value As String)
            If Me._SeqNbr <> value Then
                _SeqNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _SeqNbr
        End Get
    End Property

    Public Property payamt() As String
        Set(value As String)
            If Me._payamt <> value Then
                _payamt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _payamt
        End Get
    End Property

    Public Property Acct_id() As String
        Set(value As String)
            If Me._Acct_id <> value Then
                _Acct_id = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Acct_id
        End Get
    End Property

    Public Property ReturnCk() As String
        Set(value As String)
            If Me._ReturnCk <> value Then
                _ReturnCk = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ReturnCk
        End Get
    End Property

    Public Property Case_No() As String
        Set(value As String)
            If Me._Case_No <> value Then
                _Case_No = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Case_No
        End Get
    End Property




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@Schdid", Schdid)
        nvc.Add("@Trans_Code", Trans_Code)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Trans_Amt", Trans_Amt)
        nvc.Add("@Trans_Note", Trans_Note)
        nvc.Add("@ProcessStatus", ProcessStatus)
        nvc.Add("@Trans_Type", Trans_Type)
        nvc.Add("@UpDtBy", UpDtBy)
        nvc.Add("@ProcessDT", ProcessDT)
        nvc.Add("@SeqNbr", SeqNbr)
        nvc.Add("@payamt", payamt)
        nvc.Add("@Acct_id", Acct_id)
        nvc.Add("@ReturnCk", ReturnCk)
        nvc.Add("@Case_No", Case_No)

        sql = "Insert into wrk_CKProcess_Temp1("
        sql += "ProcessID,Schdid,Trans_Code,InmateID,Trans_Amt,Trans_Note,ProcessStatus,Trans_Type,UpDtBy,ProcessDT,SeqNbr,payamt,Acct_id,ReturnCk,Case_No) Values ("
        sql += "@ProcessID,@Schdid,@Trans_Code,@InmateID,@Trans_Amt,@Trans_Note,@ProcessStatus,@Trans_Type,@UpDtBy,@ProcessDT,@SeqNbr,@payamt,@Acct_id,@ReturnCk,@Case_No)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@CKProcDBID", CKProcDBID)
        nvc.Add("@ProcessID", ProcessID)
        nvc.Add("@Schdid", Schdid)
        nvc.Add("@Trans_Code", Trans_Code)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@Trans_Amt", Trans_Amt)
        nvc.Add("@Trans_Note", Trans_Note)
        nvc.Add("@ProcessStatus", ProcessStatus)
        nvc.Add("@Trans_Type", Trans_Type)
        nvc.Add("@UpDtBy", UpDtBy)
        nvc.Add("@ProcessDT", ProcessDT)
        nvc.Add("@SeqNbr", SeqNbr)
        nvc.Add("@payamt", payamt)
        nvc.Add("@Acct_id", Acct_id)
        nvc.Add("@ReturnCk", ReturnCk)
        nvc.Add("@Case_No", Case_No)

        sql = "Update wrk_CKProcess_Temp1 set "
        sql += "ProcessID = @ProcessID,Schdid = @Schdid,Trans_Code = @Trans_Code,InmateID = @InmateID,Trans_Amt = @Trans_Amt,Trans_Note = @Trans_Note,ProcessStatus = @ProcessStatus,Trans_Type = @Trans_Type,UpDtBy = @UpDtBy,ProcessDT = @ProcessDT,SeqNbr = @SeqNbr,payamt = @payamt,Acct_id = @Acct_id,ReturnCk = @ReturnCk,Case_No = @Case_No where CKProcDBID = @CKProcDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveDelete() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@CKProcDBID", CKProcDBID)

        sql = "Delete from wrk_CKProcess_Temp1 where CKProcDBID = @CKProcDBID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return "String"
    End Function
End Class
