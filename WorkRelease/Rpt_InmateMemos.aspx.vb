
Partial Class Rpt_InmateMemos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim EffDate As String = "01/01/2014"
        Try
            EffDate = JNTS.URL("effdate")
        Catch ex As Exception

        End Try


        Response.Write("<!DOCTYPE html>")
        Response.Write("<html xmlns=""http://www.w3.org/1999/xhtml"" >")
        Response.Write("<head id=Head1>")
        Response.Write("<link rel=""stylesheet"" type=""text/css"" href=""css/StyleSheet.css"" />")
        Response.Write("<title>Frederick County Work Release System</title>")

        Response.Write("</head>")

        Response.Write("<body><form id=""form1"" runat=""server""><div>")

        Response.Write("<div align=""left"">")
        Response.Write("<a href=""rpt_memos.aspx"">Return To Menu</a></br>")
        Response.Write("<strong>Work Release Center</strong><br>")
        Response.Write("<strong>Inmate Notes</strong><br>")
        Response.Write("Memos Created After: " & JNTS.FormatDate(EffDate, "mm/dd/yyyy") & "<br>")
        Response.Write("Report Date: " & Date.Now & "<br>")
        Response.Write("</div>")

        Response.Write("</br></br>")


        Dim Sql As String = "select * from wrk_Inmate order by LastName,FirstName"
        Dim dt As DataTable = JNTS.QueryDataTable(Sql, "db.dsn")
        Dim InmateName As String = ""
        Dim InmateBook As String = ""
        Dim InmateID As String = "0"

        Response.Write("<table style='font-size:14px;font-family:tahoma'>")

        Response.Write("<tr>")
        Response.Write("<td width=60 align=left><strong>Book No.</strong></td>")
        Response.Write("<td width=80 align=left><strong>Name</strong></td>")
        Response.Write("<td width=30 align=left><strong></strong></td>")
        Response.Write("<td width=180 align=left><strong>Memo Date</strong></td>")
        Response.Write("<td width=110 align=left><strong>Expire Date</strong></td>")
        Response.Write("<td width=150 align=left><strong>Author</strong></td>")
        Response.Write("<td width=500 align=left><strong>Memo</strong></td>")
        Response.Write("</tr>")

        For Each x As DataRow In dt.Rows
            

            'Display record only if inmate has memo to be displayed.

            InmateBook = x("Book_no")
            InmateID = x("InmateID")

            Sql = "select * from wrk_Inmate_Memo where InmateID = " & InmateID & " "
            If EffDate <> "01/01/2014" Then
                Sql += "and MemoExpireDt >= '" & JNTS.FormatDate(EffDate, "mm/dd/yyyy") & "'"
            End If
            Sql += " order by MemoExpireDt desc"

            Dim dt2 As DataTable = JNTS.QueryDataTable(Sql, "db.dsn")

            If dt2.Rows.Count > 0 Then
                InmateName = Trim(JNTS.TitleCase(x("LastName"))) & ", " & Trim(JNTS.TitleCase(x("FirstName")))

                Response.Write("<tr>")
                Response.Write("<td align=left valign=top>" & InmateBook & "</td>")
                Response.Write("<td align=left valign=top colspan=5>" & InmateName & "</td>")
                Response.Write("</tr>")



                For Each y As DataRow In dt2.Rows
                    Response.Write("<tr>")
                    Response.Write("<td></td><td></td><td></td>")
                    Response.Write("<td align=left valign=top>" & y("MemoDate") & "</td>")
                    Response.Write("<td align=left valign=top>" & JNTS.FormatDate(y("MemoExpireDt"), "mm/dd/yyyy") & "</td>")
                    Response.Write("<td align=left valign=top>" & y("MemoAuthor") & "</td>")
                    Response.Write("<td align=left valign=top>" & y("Memotxt") & "</td>")
                    Response.Write("</tr>")
                Next

                Response.Write("<tr><td colspan=6></br></td></tr>")


            End If
        Next
        Response.Write("</table>")


        Response.Write("</div></form></body></html>")
    End Sub
End Class
