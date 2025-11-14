Imports Microsoft.VisualBasic
Imports System.Data


Partial Public Class tbl_wrk_Receipts
    Private _RecptID As String = ""
    Private _InmateID As String = ""
    Private _InmateReceiptID As String = ""
    Private _CheckDate As String = ""
    Private _CkAmt As String = ""
    Private _CkVendor As String = ""
    Private _CkNbr As String = ""
    Private _Notes As String = ""
    Private _ReferenceInfo As String = ""
    Private _ProcessStatus As String = ""
    Private _isChanged As Boolean = False
    Public _ReturnValues As DataTable

    Sub New()


    End Sub

    Sub New(ByVal TableID As String)

        Dim nvc As New NameValueCollection
        nvc.Add("@TableID", TableID)
        Dim sql As String = "Select * from wrk_Receipts where RecptID = @tableid"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        For Each x As DataRow In dt.Rows

            _RecptID = x("RecptID")
            _InmateID = x("InmateID")
            _InmateReceiptID = x("InmateReceiptID")
            _CheckDate = x("CheckDate")
            _CkAmt = x("CkAmt")
            _CkVendor = x("CkVendor")
            _CkNbr = x("CkNbr")
            _Notes = x("Notes")
            _ReferenceInfo = x("ReferenceInfo")
            _ProcessStatus = x("ProcessStatus")
        Next

        _isChanged = False


    End Sub

    Public Property RecptID() As String
        Set(value As String)
            If Me._RecptID <> value Then
                _RecptID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _RecptID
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

    Public Property InmateReceiptID() As String
        Set(value As String)
            If Me._InmateReceiptID <> value Then
                _InmateReceiptID = value
                _isChanged = True
            End If
        End Set
        Get
            Return _InmateReceiptID
        End Get
    End Property

    Public Property CheckDate() As String
        Set(value As String)
            If Me._CheckDate <> value Then
                _CheckDate = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CheckDate
        End Get
    End Property

    Public Property CkAmt() As String
        Set(value As String)
            If Me._CkAmt <> value Then
                _CkAmt = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkAmt
        End Get
    End Property

    Public Property CkVendor() As String
        Set(value As String)
            If Me._CkVendor <> value Then
                _CkVendor = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkVendor
        End Get
    End Property

    Public Property CkNbr() As String
        Set(value As String)
            If Me._CkNbr <> value Then
                _CkNbr = value
                _isChanged = True
            End If
        End Set
        Get
            Return _CkNbr
        End Get
    End Property

    Public Property Notes() As String
        Set(value As String)
            If Me._Notes <> value Then
                _Notes = value
                _isChanged = True
            End If
        End Set
        Get
            Return _Notes
        End Get
    End Property

    Public Property ReferenceInfo() As String
        Set(value As String)
            If Me._ReferenceInfo <> value Then
                _ReferenceInfo = value
                _isChanged = True
            End If
        End Set
        Get
            Return _ReferenceInfo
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




    Public Function SaveChangesInsert() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@InmateReceiptID", InmateReceiptID)
        nvc.Add("@CheckDate", CheckDate)
        nvc.Add("@CkAmt", CkAmt)
        nvc.Add("@CkVendor", CkVendor)
        nvc.Add("@CkNbr", CkNbr)
        nvc.Add("@Notes", Notes)
        nvc.Add("@ReferenceInfo", ReferenceInfo)
        nvc.Add("@ProcessStatus", ProcessStatus)

        sql = "Insert into wrk_Receipts("
        sql += "InmateID,InmateReceiptID,CheckDate,CkAmt,CkVendor,CkNbr,Notes,ReferenceInfo,ProcessStatus) Values ("
        sql += "@InmateID,@InmateReceiptID,@CheckDate,@CkAmt,@CkVendor,@CkNbr,@Notes,@ReferenceInfo,@ProcessStatus)"

        RecordID = JNTS.QueryInsertAuto(sql, "db.dsn", nvc)

        Return RecordID
    End Function



    Public Function SaveChangesUpdate() As String
        Dim RecordID As String = "0"
        Dim sql As String = ""

        Dim nvc As New NameValueCollection
        nvc.Add("@RecptID", RecptID)
        nvc.Add("@InmateID", InmateID)
        nvc.Add("@InmateReceiptID", InmateReceiptID)
        nvc.Add("@CheckDate", CheckDate)
        nvc.Add("@CkAmt", CkAmt)
        nvc.Add("@CkVendor", CkVendor)
        nvc.Add("@CkNbr", CkNbr)
        nvc.Add("@Notes", Notes)
        nvc.Add("@ReferenceInfo", ReferenceInfo)
        nvc.Add("@ProcessStatus", ProcessStatus)

        sql = "Update wrk_Receipts set "
        sql += "InmateID = @InmateID,InmateReceiptID = @InmateReceiptID,CheckDate = @CheckDate,CkAmt = @CkAmt,CkVendor = @CkVendor,CkNbr = @CkNbr,Notes = @Notes,ReferenceInfo = @ReferenceInfo,ProcessStatus = @ProcessStatus where RecptID = @RecptID"

        JNTS.QueryExec(sql, "db.dsn", nvc)

        Return RecordID
    End Function
End Class
