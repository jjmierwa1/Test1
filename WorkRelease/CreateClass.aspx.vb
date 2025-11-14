
Partial Class CreateClass
    Inherits System.Web.UI.Page

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ddType.Text = "T" Then
            CreateTable(txtTableName.Text)
        Else
            CreateViews(txtTableName.Text)
        End If

    End Sub



    Sub CreateTable(ByVal TableName As String)
        Dim FilePath As String = ""
        FilePath = "C:\Files\webdevelopment\WorkRelease\Dev40\App_Code\Tables\"

        ' Dim Tablename As String = "sp_user"
        Dim sql As String = "select * from sys.columns where object_id in (select object_id from sys.tables where name = '" & Tablename & "')"
        Dim dt As DataTable = jnts.QueryDataTable(sql, "db.dsn")

        Dim fileclass As String = FilePath & "tbl_" & TableName & ".vb"
        Dim PrimaryKey As String = "ID"


        For Each x As DataRow In dt.Rows
            If x("is_identity") = "1" Then
                PrimaryKey = x("name")
            End If
        Next

        Try
            jnts.FileAction(fileclass, "delete")
        Catch ex As Exception

        End Try

        jnts.FileAction(fileclass, "create")
        jnts.FileAction(fileclass, "append", "A", "Imports Microsoft.VisualBasic")
        jnts.FileAction(fileclass, "append", "A", "Imports System.Data")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    Public Class tbl_" & Tablename)

        'Private _EmailServer As String

        For Each x As DataRow In dt.Rows
            jnts.FileAction(fileclass, "append", "A", "    Private _" & x("name") & " As String = """"")
        Next
        jnts.FileAction(fileclass, "append", "A", "    Private _isChanged As Boolean = False")
        jnts.FileAction(fileclass, "append", "A", "    Public _ReturnValues As DataTable")

        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    Sub New()")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    End Sub")

        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    Sub New(ByVal TableID as string)")
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", "Dim nvc As New NameValueCollection")
        jnts.FileAction(fileclass, "append", "A", "nvc.Add(""@TableID"", TableID)")
        jnts.FileAction(fileclass, "append", "A", "Dim sql As String = ""Select * from " & Tablename & " where " & PrimaryKey & " = @tableid""")
        jnts.FileAction(fileclass, "append", "A", "Dim dt As DataTable = JNTS.QueryDataTable(sql, ""db.dsn"", nvc)")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "For Each x As DataRow In dt.Rows")
        jnts.FileAction(fileclass, "append", "A", "")

        For Each x As DataRow In dt.Rows
            jnts.FileAction(fileclass, "append", "A", "_" & x("name") & " = x(""" & x("name") & """)")
        Next


        jnts.FileAction(fileclass, "append", "A", "Next")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "_isChanged = False")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    End Sub")

        jnts.FileAction(fileclass, "append", "A", "")

        For Each x As DataRow In dt.Rows

            jnts.FileAction(fileclass, "append", "A", " Public Property " & x("name") & "() As String")
            jnts.FileAction(fileclass, "append", "A", "     Set(value As String)")
            jnts.FileAction(fileclass, "append", "A", "         If Me._" & x("name") & " <> value Then")
            jnts.FileAction(fileclass, "append", "A", "             _" & x("name") & " = value")
            jnts.FileAction(fileclass, "append", "A", "             _isChanged = True")
            jnts.FileAction(fileclass, "append", "A", "         End If")
            jnts.FileAction(fileclass, "append", "A", "     End Set")

            jnts.FileAction(fileclass, "append", "A", "     Get")
            jnts.FileAction(fileclass, "append", "A", "         Return _" & x("name") & "")
            jnts.FileAction(fileclass, "append", "A", "     End Get")
            jnts.FileAction(fileclass, "append", "A", " End Property")

            jnts.FileAction(fileclass, "append", "A", "")
        Next


        Dim counter As String = 0
        Dim inputstring As String = ""


        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Save Changes Insert Record/////////////////////////////////////////////////////////////////////////////////////////////
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", "Public Function SaveChangesInsert() As String")
        jnts.FileAction(fileclass, "append", "A", "Dim RecordID As String = ""0""")
        jnts.FileAction(fileclass, "append", "A", "Dim sql As String = """)
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", "Dim nvc As New NameValueCollection")
        For Each x As DataRow In dt.Rows
            If x("is_identity") = "0" Then
                jnts.FileAction(fileclass, "append", "A", "nvc.Add(""@" & x("name") & """, " & x("name") & ")")
            End If

        Next
        jnts.FileAction(fileclass, "append", "A", "")


        jnts.FileAction(fileclass, "append", "A", "sql = ""Insert into " & Tablename & "(""")

        inputstring = ""
        counter = 0
        For Each x As DataRow In dt.Rows
            If x("is_identity") = "0" Then
                counter = counter + 1
                If counter = 1 Then
                    inputstring += "" & x("name") & ""
                Else
                    inputstring += "," & x("name") & ""
                End If
            End If


        Next
        jnts.FileAction(fileclass, "append", "A", "sql += """ & inputstring & ") Values (""")

        inputstring = ""
        counter = 0
        For Each x As DataRow In dt.Rows
            If x("is_identity") = "0" Then
                counter = counter + 1
                If counter = 1 Then
                    inputstring += "@" & x("name") & ""
                Else
                    inputstring += ",@" & x("name") & ""
                End If
            End If


        Next
        jnts.FileAction(fileclass, "append", "A", "sql += """ & inputstring & ")""")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", " RecordID = JNTS.QueryInsertAuto(sql, ""db.dsn"", nvc)")
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", " Return Recordid")
        jnts.FileAction(fileclass, "append", "A", " End Function")
        '           

        '
        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Insert value/////////////////////////////////////////////////////////////////////////////////////////////


        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Update value/////////////////////////////////////////////////////////////////////////////////////////////
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", "Public Function SaveChangesUpdate() As String")
        jnts.FileAction(fileclass, "append", "A", "Dim RecordID As String = ""0""")
        jnts.FileAction(fileclass, "append", "A", "Dim sql As String = """)
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", "Dim nvc As New NameValueCollection")
        For Each x As DataRow In dt.Rows
            If x("is_identity") = "0" Then
                'set the identity for an update statement.
            End If
            jnts.FileAction(fileclass, "append", "A", "nvc.Add(""@" & x("name") & """, " & x("name") & ")")
        Next
        jnts.FileAction(fileclass, "append", "A", "")


        jnts.FileAction(fileclass, "append", "A", "sql = ""Update " & Tablename & " set """)

        inputstring = ""
        counter = 0
        For Each x As DataRow In dt.Rows
            If x("is_identity") = "0" Then
                counter = counter + 1
                If counter = 1 Then
                    inputstring += "" & x("name") & " = @" & x("name") & ""
                Else
                    inputstring += "," & x("name") & " = @" & x("name") & ""
                End If
            End If


        Next


        inputstring += " where " & PrimaryKey & " = @" & PrimaryKey

        jnts.FileAction(fileclass, "append", "A", "sql += """ & inputstring & """")


        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", " JNTS.QueryExec(sql, ""db.dsn"", nvc)")
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", " Return Recordid")
        jnts.FileAction(fileclass, "append", "A", " End Function")
        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Insert value/////////////////////////////////////////////////////////////////////////////////////////////



        jnts.FileAction(fileclass, "append", "A", "end class")
    End Sub



    Sub CreateViews(ByVal TableName As String)
        Dim FilePath As String = "E:\Storage\Web\Development\Timesheet\Dev\App_Code\"
        FilePath = "C:\Files\webdevelopment\WorkRelease\Dev40\App_Code\Tables\"

        ' Dim Tablename As String = "sp_user"
        Dim sql As String = "select * from sys.columns where object_id in (select object_id from sys.views where name = '" & TableName & "')"
        Dim dt As DataTable = jnts.QueryDataTable(sql, "db.dsn")

        Dim fileclass As String = FilePath & "vw_" & TableName & ".vb"
        Dim PrimaryKey As String = "ID"


        For Each x As DataRow In dt.Rows
            If x("is_identity") = "1" Then
                PrimaryKey = x("name")
            End If
        Next

        Try
            jnts.FileAction(fileclass, "delete")
        Catch ex As Exception

        End Try

        jnts.FileAction(fileclass, "create")
        jnts.FileAction(fileclass, "append", "A", "Imports Microsoft.VisualBasic")
        jnts.FileAction(fileclass, "append", "A", "Imports System.Data")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    Public Class vw_" & TableName)

        'Private _EmailServer As String

        For Each x As DataRow In dt.Rows
            jnts.FileAction(fileclass, "append", "A", "    Private _" & x("name") & " As String = """"")
        Next
        jnts.FileAction(fileclass, "append", "A", "    Private _isChanged As Boolean = False")
        jnts.FileAction(fileclass, "append", "A", "    Public _ReturnValues As DataTable")

        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    Sub New()")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    End Sub")

        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    Sub New(ByVal TableID as string)")
        jnts.FileAction(fileclass, "append", "A", "")

        jnts.FileAction(fileclass, "append", "A", "Dim nvc As New NameValueCollection")
        jnts.FileAction(fileclass, "append", "A", "nvc.Add(""@TableID"", TableID)")
        jnts.FileAction(fileclass, "append", "A", "Dim sql As String = ""Select * from " & TableName & " where " & PrimaryKey & " = @tableid""")
        jnts.FileAction(fileclass, "append", "A", "Dim dt As DataTable = JNTS.QueryDataTable(sql, ""db.dsn"", nvc)")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "For Each x As DataRow In dt.Rows")
        jnts.FileAction(fileclass, "append", "A", "")

        For Each x As DataRow In dt.Rows
            jnts.FileAction(fileclass, "append", "A", "_" & x("name") & " = x(""" & x("name") & """)")
        Next


        jnts.FileAction(fileclass, "append", "A", "Next")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "_isChanged = False")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "    End Sub")

        jnts.FileAction(fileclass, "append", "A", "")

        For Each x As DataRow In dt.Rows

            jnts.FileAction(fileclass, "append", "A", " Public Property " & x("name") & "() As String")
            jnts.FileAction(fileclass, "append", "A", "     Set(value As String)")
            jnts.FileAction(fileclass, "append", "A", "         If Me._" & x("name") & " <> value Then")
            jnts.FileAction(fileclass, "append", "A", "             _" & x("name") & " = value")
            jnts.FileAction(fileclass, "append", "A", "             _isChanged = True")
            jnts.FileAction(fileclass, "append", "A", "         End If")
            jnts.FileAction(fileclass, "append", "A", "     End Set")

            jnts.FileAction(fileclass, "append", "A", "     Get")
            jnts.FileAction(fileclass, "append", "A", "         Return _" & x("name") & "")
            jnts.FileAction(fileclass, "append", "A", "     End Get")
            jnts.FileAction(fileclass, "append", "A", " End Property")

            jnts.FileAction(fileclass, "append", "A", "")
        Next


        Dim counter As String = 0
        Dim inputstring As String = ""


        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Save Changes Insert Record/////////////////////////////////////////////////////////////////////////////////////////////
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")
        jnts.FileAction(fileclass, "append", "A", "")

        'jnts.FileAction(fileclass, "append", "A", "Public Function SaveChangesInsert() As String")
        'jnts.FileAction(fileclass, "append", "A", "Dim RecordID As String = ""0""")
        'jnts.FileAction(fileclass, "append", "A", "Dim sql As String = """)
        'jnts.FileAction(fileclass, "append", "A", "")

        'jnts.FileAction(fileclass, "append", "A", "Dim nvc As New NameValueCollection")
        'For Each x As DataRow In dt.Rows
        '    If x("is_identity") = "0" Then
        '        jnts.FileAction(fileclass, "append", "A", "nvc.Add(""@" & x("name") & """, " & x("name") & ")")
        '    End If

        'Next
        'jnts.FileAction(fileclass, "append", "A", "")


        'jnts.FileAction(fileclass, "append", "A", "sql = ""Insert into " & TableName & "(""")

        'inputstring = ""
        'counter = 0
        'For Each x As DataRow In dt.Rows
        '    If x("is_identity") = "0" Then
        '        counter = counter + 1
        '        If counter = 1 Then
        '            inputstring += "" & x("name") & ""
        '        Else
        '            inputstring += "," & x("name") & ""
        '        End If
        '    End If


        'Next
        'jnts.FileAction(fileclass, "append", "A", "sql += """ & inputstring & ") Values (""")

        'inputstring = ""
        'counter = 0
        'For Each x As DataRow In dt.Rows
        '    If x("is_identity") = "0" Then
        '        counter = counter + 1
        '        If counter = 1 Then
        '            inputstring += "@" & x("name") & ""
        '        Else
        '            inputstring += ",@" & x("name") & ""
        '        End If
        '    End If


        'Next
        'jnts.FileAction(fileclass, "append", "A", "sql += """ & inputstring & ")""")
        'jnts.FileAction(fileclass, "append", "A", "")
        'jnts.FileAction(fileclass, "append", "A", " RecordID = JNTS.QueryInsertAuto(sql, ""db.dsn"", nvc)")
        'jnts.FileAction(fileclass, "append", "A", "")

        'jnts.FileAction(fileclass, "append", "A", " Return Recordid")
        'jnts.FileAction(fileclass, "append", "A", " End Function")
        ''           

        '
        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Insert value/////////////////////////////////////////////////////////////////////////////////////////////


        '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '///////////Update value/////////////////////////////////////////////////////////////////////////////////////////////
        'jnts.FileAction(fileclass, "append", "A", "")
        'jnts.FileAction(fileclass, "append", "A", "")
        'jnts.FileAction(fileclass, "append", "A", "")

        'jnts.FileAction(fileclass, "append", "A", "Public Function SaveChangesUpdate() As String")
        'jnts.FileAction(fileclass, "append", "A", "Dim RecordID As String = ""0""")
        'jnts.FileAction(fileclass, "append", "A", "Dim sql As String = """)
        'jnts.FileAction(fileclass, "append", "A", "")

        'jnts.FileAction(fileclass, "append", "A", "Dim nvc As New NameValueCollection")
        'For Each x As DataRow In dt.Rows
        '    If x("is_identity") = "0" Then
        '        'set the identity for an update statement.
        '    End If
        '    jnts.FileAction(fileclass, "append", "A", "nvc.Add(""@" & x("name") & """, " & x("name") & ")")
        'Next
        'jnts.FileAction(fileclass, "append", "A", "")


        'jnts.FileAction(fileclass, "append", "A", "sql = ""Update " & TableName & " set """)

        'inputstring = ""
        'counter = 0
        'For Each x As DataRow In dt.Rows
        '    If x("is_identity") = "0" Then
        '        counter = counter + 1
        '        If counter = 1 Then
        '            inputstring += "" & x("name") & " = @" & x("name") & ""
        '        Else
        '            inputstring += "," & x("name") & " = @" & x("name") & ""
        '        End If
        '    End If


        'Next


        'inputstring += " where " & PrimaryKey & " = @" & PrimaryKey

        'jnts.FileAction(fileclass, "append", "A", "sql += """ & inputstring & """")


        'jnts.FileAction(fileclass, "append", "A", "")
        'jnts.FileAction(fileclass, "append", "A", " JNTS.QueryExec(sql, ""db.dsn"", nvc)")
        'jnts.FileAction(fileclass, "append", "A", "")

        'jnts.FileAction(fileclass, "append", "A", " Return Recordid")
        'jnts.FileAction(fileclass, "append", "A", " End Function")
        ''////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ''///////////Insert value/////////////////////////////////////////////////////////////////////////////////////////////



        jnts.FileAction(fileclass, "append", "A", "end class")
    End Sub

End Class
