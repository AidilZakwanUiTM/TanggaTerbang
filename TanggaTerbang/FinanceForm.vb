' Design only: the data shown is sample data.
Public Class FinanceForm

    Private Sub FinanceForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlMonth)
        cboMonth.SelectedIndex = 0
        Ui.SetIcon(btnPdf, &HEA90, Color.FromArgb(27, 36, 48))
        Ui.SetIcon(btnExcel, &HE9F9, Color.FromArgb(27, 36, 48))
        Ui.SetIcon(btnPrint, &HE749, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlSales)
        pic4.Image = Ui.Glyph(Me, &HE8C7, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlJobs)
        pic7.Image = Ui.Glyph(Me, &HE90F, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlCost)
        pic10.Image = Ui.Glyph(Me, &HE8EF, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlTrend)
        AddHandler pnlChart.Paint, AddressOf DrawChart
        Ui.DrawCard(pnlLatest)
        Ui.StyleGrid(dgvCompleted, 44, 45, -1)
        dgvCompleted.Rows.Add("JB-0123", "Customer Name", "RM 450.00")
        dgvCompleted.Rows.Add("JB-0122", "Customer Name", "RM 320.00")
        dgvCompleted.Rows.Add("JB-0121", "Customer Name", "RM 890.00")
        dgvCompleted.Rows.Add("JB-0120", "Customer Name", "RM 1,200.00")
        dgvCompleted.ClearSelection()
    End Sub

    Private Sub DrawChart(sender As Object, e As PaintEventArgs)
        Dim values = {0, 73, 83, 72, 22, 81, 39, 0}
        Dim g = e.Graphics
        Dim k = DeviceDpi / 96.0F
        Dim left = 46 * k, top = 15 * k, bottom = pnlChart.Height - 33 * k
        Dim slot = (pnlChart.Width - left - 16 * k) / values.Length

        Using f As New Font("Bahnschrift SemiCondensed", 10.5F),
              grid As New Pen(Color.FromArgb(218, 222, 229)),
              bar As New SolidBrush(Color.FromArgb(59, 130, 246))
            For v = 0 To 100 Step 20
                Dim y = bottom - (bottom - top) * v / 100.0F
                g.DrawLine(grid, left, y, pnlChart.Width - 10 * k, y)
                g.DrawString(v.ToString(), f, Brushes.Black, 8 * k, y - 8 * k)
            Next
            For i = 0 To values.Length - 1
                Dim h = (bottom - top) * values(i) / 100.0F
                g.FillRectangle(bar, left + slot * i + slot * 0.12F, bottom - h, slot * 0.76F, h)
                g.DrawString((i + 1).ToString(), f, Brushes.Black, left + slot * i + slot * 0.38F, bottom + 8 * k)
            Next
        End Using
    End Sub

End Class
