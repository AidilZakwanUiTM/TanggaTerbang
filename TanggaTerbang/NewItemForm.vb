' Design only: the data shown is sample data.
Public Class NewItemForm

    Private Sub NewItemForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlForm)
        Ui.DrawCard(pnlPartId)
        pic6.Image = Ui.Glyph(Me, &HE8EC, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlPartName)
        Ui.DrawCard(pnlDescription)
        Ui.DrawCard(pnlQuantity)
        Ui.DrawCard(pnlCost)
        Ui.DrawCard(pnlPrice)
        Ui.DrawCard(pnlSupplier)
        cboSupplier.SelectedIndex = 0
        Ui.DrawCard(pnlCategory)
        cboCategory.SelectedIndex = 0
        Ui.RoundCorners(btnCancel, 7)
        Ui.RoundCorners(btnSave, 7)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Ui.GoToPage(Me, New StockForm())
    End Sub

End Class
