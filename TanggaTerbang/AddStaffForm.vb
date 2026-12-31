' Design only: the data shown is sample data.
Public Class AddStaffForm

    Private Sub AddStaffForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlForm)
        Ui.DrawCard(pnlEmployeeId)
        Ui.DrawCard(pnlFirstName)
        Ui.DrawCard(pnlLastName)
        Ui.DrawCard(pnlIC)
        Ui.DrawCard(pnlStatus)
        cboStatus.SelectedIndex = 0
        Ui.DrawCard(pnlRole)
        cboRole.SelectedIndex = 0
        Ui.DrawCard(pnlPhone)
        Ui.DrawCard(pnlEmail)
        Ui.DrawCard(pnlAddress)
        Ui.DrawCard(pnlKpi)
        Ui.DrawCard(pnlDepartment)
        cboDepartment.SelectedIndex = 0
        Ui.DrawCard(pnlUsername)
        Ui.DrawCard(pnlPassword)
        pic23.Image = Ui.Glyph(Me, &HED1A, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlShift)
        Ui.DrawCard(pnlNormalRate)
        Ui.DrawCard(pnlOvertimeRate)
        Ui.RoundCorners(btnCancel, 7)
        Ui.RoundCorners(btnSave, 7)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Ui.GoToPage(Me, New StaffTrackerForm())
    End Sub

    Private Sub cboDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDepartment.SelectedIndexChanged

    End Sub
End Class
