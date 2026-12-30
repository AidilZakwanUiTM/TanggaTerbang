' Design only: the data shown is sample data.
Public Class NewJobForm

    Private Sub NewJobForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlForm)
        Ui.DrawCard(pnlCustomer)
        Ui.DrawCard(pnlPlate)
        Ui.DrawCard(pnlContact)
        Ui.DrawCard(pnlVehicle)
        Ui.DrawCard(pnlReview)
        Ui.DrawCard(pnlDone)
        Ui.DrawCard(pnlNotes)
        Ui.DrawCard(pnlMechanic)
        cboMechanic.SelectedIndex = 0
        Ui.DrawCard(pnlStatus)
        cboStatus.SelectedIndex = 0
        Ui.RoundCorners(btnCancel, 7)
        Ui.RoundCorners(btnSave, 7)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Ui.GoToPage(Me, New JobListForm())
    End Sub

End Class
