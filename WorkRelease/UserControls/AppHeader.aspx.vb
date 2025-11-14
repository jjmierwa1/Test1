Imports System.Drawing
Imports System.Drawing.Text
Imports System.Drawing.Imaging

Partial Class AppHeader
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Dim imgfile As String = HttpContext.Current.Request.PhysicalApplicationPath("images/CountyBanner1000.png")

        Dim imgfile As String = HttpContext.Current.Request.PhysicalApplicationPath & _
               "\Images\CountyBanner1000.png"

        'Dim imgFile As String = "images/CountyBanner1000.png"
        Dim bmp As New Bitmap(imgfile)

        Dim g As Graphics = Graphics.FromImage(bmp)

        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim font_TOP As New Font("Tahoma", 14, FontStyle.Bold, GraphicsUnit.Pixel)
        Dim font_BOT As New Font("Tahoma", 14, FontStyle.Regular, GraphicsUnit.Pixel)
        Dim font_System As New Font("Corbel", 14, FontStyle.Regular, GraphicsUnit.Pixel)

        'This is the top center box.
        Dim rect_TOP As New RectangleF(290, 5, 414, 22)
        Dim rect_BOT As New RectangleF(407, 83, 180, 16)

        'this is the date box on top right.
        Dim rect_Date As New RectangleF(750, 2, 245, 16)

        'top left box
        Dim rect_Welcome As New RectangleF(5, 2, 200, 16)

        Dim sf_Center As New StringFormat()
        sf_Center.Alignment = StringAlignment.Center
        sf_Center.LineAlignment = StringAlignment.Center

        Dim sf_Right As New StringFormat()
        sf_Right.Alignment = StringAlignment.Far
        sf_Right.LineAlignment = StringAlignment.Center

        Dim sf_Left As New StringFormat()
        sf_Left.Alignment = StringAlignment.Near
        sf_Left.LineAlignment = StringAlignment.Center

        Dim txtTOP As String = "Frederick County Government"
        g.DrawString(txtTOP, font_TOP, Brushes.White, rect_TOP, sf_Center)

        Dim txtBOT As String = ""
        Try
            txtBOT = "Work Release"
        Catch ex As Exception
            txtBOT = "Work Release"
        End Try
        g.DrawString(txtBOT, font_BOT, Brushes.Black, rect_BOT, sf_Center)

        Dim sDate As String = FormatDateTime(Now, DateFormat.LongDate)
        g.DrawString(sDate, font_System, Brushes.Black, rect_Date, sf_Right)

        Dim swelcome As String = JNTS.CookieGetValue("WrkUserName")
        If swelcome Is Nothing Then
            swelcome = "Welcome!"
        ElseIf swelcome = "" Then
            swelcome = "Welcome!"
        Else
            swelcome = "Welcome, " & JNTS.CookieGetValue("WrkUserName")
        End If

        g.DrawString(swelcome, font_System, Brushes.Black, rect_Welcome, sf_Left)

        Response.ContentType = "image/jpeg"
        bmp.Save(Response.OutputStream, ImageFormat.Jpeg)



    End Sub
End Class
