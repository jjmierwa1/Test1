Imports Microsoft.VisualBasic

Public Class SysFunctions

    Private Shared Function BUKey() As String
        Return "LfYn^%g$#gdUIgh7yv%$wP&hnmzPedw"
    End Function

    Private Shared Function LicenseKey() As String
        Return JustInTimeSolutions.myLicenseInfo.ALicense.Var4
    End Function

    Public Shared Function EncBU(ByVal Variable As String) As String
        Dim EncryptVal As String = JNTS.EncryptCipher(Variable, BUKey)
        Dim FinalEncryp As String = JNTS.EncodeBase64(EncryptVal)

        Return FinalEncryp
    End Function

    Public Shared Function DecryptBU(ByVal Variable As String) As String
        Dim FinalUnEncryp As String = JNTS.DecodeBase64(Variable)
        Dim EncryptVal As String = JNTS.DecryptCipher(FinalUnEncryp, BUKey)

        Return EncryptVal
    End Function

    Public Shared Function DepartList() As DataTable
        'select example
        'Dim db As New DB_Work
        'Dim q = (From x In db.vwDepartments Order By x.DisplayValue)

        'Return q.ToList()


        Dim sql As String = "Select DisplayValue,Rtrim(DeptID) as DeptID from vwDepartments order by DisplayValue"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function

    Public Shared Function DefineRoles() As DataTable
        'Dim db As New DB_Work
        'Dim q = (From x In db.vwRoles Order By x.SortOrder)

        'Return q.ToList()

        Dim sql As String = "Select * from vwRoles order by sortOrder"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function

    Public Shared Function StateList() As DataTable
        Dim sql As String = "Select '' as Description,'' as ShortDescr Union All Select Description,Value_Text as ShortDescr from sp_xlat where TranslateName = 'States' Order By ShortDescr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function

    Public Shared Function ConfirmMessage(ByVal MessageID As Integer) As String
        'Dim db As New DB_Work
        'Dim q = (From x In db.sp_Xlat Where x.Value_Integer = MessageID And x.TranslateName = "ProgramMessages").First
        'Dim ab As String = q.Value_Longtext

        'Return ab

        Dim sql As String = "Select Value_Longtext from sp_Xlat Where Value_Integer = " & MessageID & " And TranslateName = 'ProgramMessages'"
        Dim db As String = JNTS.QuerySelectValue(sql, "db.dsn")

        Return db

    End Function

    Public Shared Function IdentityResults(ByVal SearchID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@SearchID", SearchID)

        Dim sql As String = "Select * from vwid_Employee_Identity where (TargetID = @SearchID)"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Identity.dsn", nvc)

        Return dt
    End Function

    Public Shared Function IdentityResults2(ByVal SearchID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@SearchID", SearchID)

        Dim sql As String = "Select * from vwid_Employee_Identity where (TargetID = @SearchID)"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "Identity.dsn")

        Return dt
    End Function
    Public Shared Function DayOfWeek() As DataTable
        Dim sql As String = "Select * from vwDayOfWeek order by DayNbr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function

    Public Shared Function TransCodeDD() As DataTable
        Dim sql As String = "Select '' as Trans_code,'' as Description,'' as TYPE,'' as Transcodedescr union all"
        sql += " select Trancode as Trans_Code,Trancode + ' - ' + TransCodeDescr as Description,TYPE,Transcodedescr "
        sql += " from vwTransCodes order by TYPE,Transcodedescr"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function

    Public Shared Function InmateprdDD(ByVal InmateID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@InmateID", InmateID)

        Dim sql As String = "select Wrid,CONVERT(varchar(10),wr_began,101) + ' - ' + CONVERT(varchar(10),wr_End,101) as WRPeriod ,InmateId"
        sql += " from wrk_Inmate_WR"
        sql += " where InmateId = @InmateID order by wr_began desc"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Return dt
    End Function

    Public Shared Function LstAcctNbr() As String
        Dim sql As String = "select Value_Text + 1 as NewNbr from sp_Xlat where TranslateName = 'SysDefaults' and Description= 'AccountNumber'"
        Dim AcctNbr As String = JNTS.QuerySelectValue(sql, "db.dsn")

        Dim nvc As New NameValueCollection
        nvc.Add("@AcctNbr", AcctNbr)

        sql = "update sp_Xlat set Value_Text = @AcctNbr where TranslateName = 'SysDefaults' and Description= 'AccountNumber'"
        JNTS.QueryExec(sql, "db.dsn", nvc)



        Return AcctNbr
    End Function




    '************************************************************************************************************************************************
    '************************************************************************************************************************************************
    '*************************UserMaint.aspx page ***************************************************************************************************

    Public Shared Function SecuritySrch(ByVal searchterm As String, ByVal Status As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & searchterm & "%")
        nvc.Add("@Status", Status)

        Dim sql As String = "Select * from sp_user where (FirstName Like @Search or LastName like @Search or LoginID like @Search) and LoginID Not like ('Ext_%')"
        If Status = "L" Then
            'don't do anything.
        Else
            sql += " and Status = @Status"
        End If

        Dim DT As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)
        Return DT
    End Function

    Public Shared Function IdentitySrch(ByVal searchterm As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@Search", "%" & searchterm & "%")

        Dim sql As String = "Select * from vwid_Employee_Identity where (FirstName Like @Search or LastName like @Search or TargetID like @Search) and TargetID not like ('Ext_%')"

        Dim DT As DataTable = JNTS.QueryDataTable(sql, "Identity.dsn", nvc)
        Return DT

        ' create view [dbo].[vwid_Employee_Identity]
        'as
        'select A.MRID,A.TargetID,B.FirstName,B.LastName,A.ID as DBID,B.Email,B.DepartID,b.jobtitle,B.Empid,A.SystemType,C.Description as SysTypeDescr,C.ShortDescr as TypeShortDescr,A.SystemID,D.Description as SystemName,A.AccountType,E.Description as EmployeeType,A.EffDate 
        'from id_Employee_Identity A,id_Employee_Info B,vwSystemType C,vwSystemNames D,vwEmployeeType E
        'Where A.MRID = B.IdentityID
        'and A.SystemType = C.TypeID
        'and A.SystemID = D.TypeID
        'and A.AccountType = E.TypeID
        'GO
    End Function

  

    Public Shared Function UserRoles(ByVal myUserID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@myUserID", myUserID)

        Dim sql As String = "Select * from sp_Role where UserDBID = @myUserID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Return dt
    End Function

    Public Shared Function UserRoles2(ByVal myUserID As String) As DataTable
        Dim nvc As New NameValueCollection
        nvc.Add("@myUserID", myUserID)

        Dim sql As String = "Select * from sp_Role where UserDBID = @myUserID"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn", nvc)

        Return dt
    End Function

    '************************************************************************************************************************************************
    '************************************************************************************************************************************************
    '*************************sp_MaintainMenu.aspx page ***************************************************************************************************


    Public Shared Function myMenuCategories(ByVal MenuName As String) As DataTable

        Dim sql As String = "Select (-1) as MenuId,'Select' as Description, -1 as OrderByNbr Union All SELECT MenuID,Description,OrderByNbr FROM [sp_menu] WHERE ([LinkType] = 'P' and MenuName='" & MenuName & "') Order by OrderByNbr"
        Dim Ds As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Return Ds

    End Function

    Public Shared Function MenuList(ByVal ParentID As Integer, ByVal MenuName As String) As DataTable
        Dim sql As String = ""
        If ParentID = -1 Then
            sql = "SELECT * FROM [sp_Menu] WHERE MenuName = '" & MenuName & "' and LinkType in ('P','H')"
        Else
            sql = "SELECT * FROM [sp_Menu] WHERE MenuName = '" & MenuName & "' and ([ParentID] = " & ParentID & " and LinkType Not in ('P'))"
        End If

        Dim Ds As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Return Ds

    End Function

    Public Shared Function MenuLst() As DataTable
        Dim sql As String = ""
        sql = "SELECT * FROM [sp_Menu] Order By LinkType, Description"

        Dim Ds As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Return Ds


    End Function

    Public Shared Function MenuList2() As DataTable
        Dim sql As String = ""
        sql = "SELECT * FROM [sp_Menu] Order By LinkType, Description"

        Dim Ds As DataTable = JNTS.QueryDataTable(sql, "db.dsn")
        Return Ds

    End Function

    Public Shared Function UpdateMenu(ByVal MenuID As Integer, ByVal OrderByNbr As Integer) As Object

        JNTS.QueryExec("Update sp_Menu Set OrderByNbr = " & OrderByNbr & " Where MenuID = " & MenuID, "db.dsn")

        Return 1
    End Function

    Public Shared Function MenuTypes() As DataTable
        Dim sql As String = "select Description,Value_Text,OrderByNbr from sp_Xlat where TranslateName = 'MenuType'"
        Dim dt As DataTable = JNTS.QueryDataTable(sql, "db.dsn")

        Return dt
    End Function

    Public Shared Function PayFrequency() As DataTable
        Dim Dt As DataTable = JNTS.QueryDataTable("select * from vwPayFrequency", "db.dsn")
        Return Dt
    End Function
End Class
