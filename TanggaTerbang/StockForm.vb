' Design only: the data shown is sample data.
Public Class StockForm

    Private Sub StockForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.RoundCorners(btnNew, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvStock, 46, 54, 3)
        dgvStock.Rows.Add("Engine Oil 10W-40 (4L)", "RM 120.00", "34 units", "In Stock")
        dgvStock.Rows.Add("Brake Pads (Front)", "RM 85.00", "8 units", "Low Stock")
        dgvStock.Rows.Add("Spark Plug (NGK Platinum)", "RM 18.00", "45 units", "In Stock")
        dgvStock.Rows.Add("Oil Filter (Proton/Perodua)", "RM 15.00", "3 units", "Low Stock")
        dgvStock.Rows.Add("Coolant (1L)", "RM 25.00", "18 units", "In Stock")
        dgvStock.ClearSelection()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New NewItemForm())
    End Sub

End Class
