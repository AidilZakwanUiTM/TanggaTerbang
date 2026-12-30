Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO

' Shared drawing and navigation code used by all the screens
Friend Module Ui

    Friend NextPage As Form

    Private Function S(c As Control, value As Integer) As Integer
        Return CInt(value * c.DeviceDpi / 96.0)
    End Function

    Friend Sub GoToPage(current As Form, page As Form)
        NextPage = page
        current.Close()
    End Sub

    ' Shows the dashboard, then whichever page is chosen next
    Friend Sub RunPages()
        Dim page As Form = New MainForm()
        While page IsNot Nothing
            NextPage = Nothing
            Using page
                page.ShowDialog()
            End Using
            page = NextPage
        End While
    End Sub

    Friend Sub SetupSidebar(form As Form)
        Dim side = form.Controls("pnlSidebar")

        Dim logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.png")
        If File.Exists(logoPath) Then DirectCast(side.Controls("picLogo"), PictureBox).Image = Image.FromFile(logoPath)

        Dim names = {"btnDashboard", "btnJob", "btnStock", "btnFinance", "btnTracker", "btnLogout"}
        Dim icons = {&HE80A, &HE90F, &HE7B8, &HE9D2, &HE916, &HE7E8}
        For i = 0 To names.Length - 1
            Dim btn = DirectCast(side.Controls(names(i)), Button)
            SetIcon(btn, icons(i), btn.ForeColor)
            btn.Padding = New Padding(S(btn, 10), 0, 0, 0)
            RoundCorners(btn, 8)
            Dim target = names(i)
            AddHandler btn.Click, Sub(o, a) OpenMenu(form, target)
        Next
    End Sub

    Private Sub OpenMenu(current As Form, name As String)
        Select Case name
            Case "btnDashboard" : GoToPage(current, New MainForm())
            Case "btnJob" : GoToPage(current, New JobListForm())
            Case "btnStock" : GoToPage(current, New StockForm())
            Case "btnFinance" : GoToPage(current, New FinanceForm())
            Case "btnTracker" : GoToPage(current, New StaffTrackerForm())
            Case Else
                If MessageBox.Show("Log out of the system?", "Log Out", MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question) = DialogResult.Yes Then current.Close()
        End Select
    End Sub

    Friend Function Glyph(owner As Control, code As Integer, colour As Color) As Bitmap
        Dim bmp As New Bitmap(S(owner, 20), S(owner, 20))
        Using g = Graphics.FromImage(bmp),
              f As New Font("Segoe MDL2 Assets", S(owner, 17), GraphicsUnit.Pixel),
              b As New SolidBrush(colour),
              fmt As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
            g.DrawString(ChrW(code).ToString(), f, b, New RectangleF(0, 0, bmp.Width, bmp.Height), fmt)
        End Using
        Return bmp
    End Function

    Friend Sub SetIcon(btn As Button, code As Integer, colour As Color)
        btn.Image = Glyph(btn, code, colour)
        btn.ImageAlign = If(btn.TextAlign = ContentAlignment.MiddleLeft, ContentAlignment.MiddleLeft, ContentAlignment.MiddleCenter)
        btn.TextImageRelation = TextImageRelation.ImageBeforeText
        btn.Text = " " & btn.Text
    End Sub

    Private Function RoundedPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim d = radius * 2
        Dim p As New GraphicsPath()
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    Friend Sub RoundCorners(c As Control, radius As Integer)
        Using p = RoundedPath(New Rectangle(0, 0, c.Width, c.Height), S(c, radius))
            c.Region = New Region(p)
        End Using
    End Sub

    ' Rounded border for cards and input boxes
    Friend Sub DrawCard(panel As Panel)
        AddHandler panel.Paint,
            Sub(o, e)
                e.Graphics.Clear(panel.Parent.BackColor)
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                Using p = RoundedPath(New Rectangle(0, 0, panel.Width - 1, panel.Height - 1), S(panel, 7)),
                      b As New SolidBrush(panel.BackColor),
                      pen As New Pen(Color.FromArgb(210, 215, 223))
                    e.Graphics.FillPath(b, p)
                    e.Graphics.DrawPath(pen, p)
                End Using
            End Sub
    End Sub

    Friend Sub StyleGrid(grid As DataGridView, headerHeight As Integer, rowHeight As Integer, statusColumn As Integer)
        grid.RowHeadersVisible = False
        grid.AllowUserToAddRows = False
        grid.AllowUserToResizeRows = False
        grid.AllowUserToResizeColumns = False
        grid.ReadOnly = True
        grid.MultiSelect = False
        grid.ScrollBars = ScrollBars.None
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.EnableHeadersVisualStyles = False
        grid.GridColor = Color.FromArgb(227, 230, 235)
        grid.ColumnHeadersHeight = S(grid, headerHeight)
        grid.RowTemplate.Height = S(grid, rowHeight)

        With grid.ColumnHeadersDefaultCellStyle
            .Font = grid.Font
            .BackColor = Color.FromArgb(242, 244, 247)
            .ForeColor = Color.FromArgb(58, 66, 82)
            .SelectionBackColor = .BackColor
            .SelectionForeColor = .ForeColor
            .Padding = New Padding(S(grid, 8), 0, 0, 0)
        End With
        With grid.DefaultCellStyle
            .Font = grid.Font
            .BackColor = Color.White
            .ForeColor = Color.FromArgb(27, 36, 48)
            .SelectionBackColor = Color.FromArgb(255, 248, 230)
            .SelectionForeColor = .ForeColor
            .Padding = New Padding(S(grid, 8), 0, 0, 0)
        End With

        If statusColumn >= 0 Then
            AddHandler grid.CellPainting, Sub(o, e) PaintBadge(grid, statusColumn, e)
        End If
    End Sub

    Private Sub PaintBadge(grid As DataGridView, column As Integer, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex <> column Then Return

        Dim status = CStr(e.Value)
        Dim back = Color.FromArgb(223, 227, 235)
        Dim fore = Color.FromArgb(58, 66, 82)
        Select Case status
            Case "In Progress", "Low Stock", "On Leave"
                back = Color.FromArgb(255, 241, 204) : fore = Color.FromArgb(176, 112, 0)
            Case "Done", "Active", "In Stock"
                back = Color.FromArgb(218, 245, 227) : fore = Color.FromArgb(30, 132, 73)
        End Select

        e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border Or DataGridViewPaintParts.SelectionBackground)

        Dim size = TextRenderer.MeasureText(status, grid.Font)
        Dim badge As New Rectangle(e.CellBounds.X + S(grid, 8), e.CellBounds.Y + (e.CellBounds.Height - S(grid, 28)) \ 2,
                                   size.Width + S(grid, 12), S(grid, 28))
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using p = RoundedPath(badge, S(grid, 6)), b As New SolidBrush(back)
            e.Graphics.FillPath(b, p)
        End Using
        TextRenderer.DrawText(e.Graphics, status, grid.Font, badge, fore,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        e.Handled = True
    End Sub

End Module
