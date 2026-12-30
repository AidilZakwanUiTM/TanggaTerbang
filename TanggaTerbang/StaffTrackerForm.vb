' Design only: the data shown is sample data.
Public Class StaffTrackerForm

    Private Sub StaffTrackerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnEdit, &HE8FA, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnNew, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvStaff, 53, 54, 4)
        dgvStaff.Rows.Add("ST-0042", "Ahmad Zaki", "Mechanic / Engine Specialist", "94% (Excellent)", "Active")
        dgvStaff.Rows.Add("ST-0045", "Siti Nurhaliza", "Service Advisor", "88% (Good)", "Active")
        dgvStaff.Rows.Add("ST-0047", "Mohd Faiz", "Junior Technician", "76% (On Track)", "Active")
        dgvStaff.Rows.Add("ST-0051", "Tan Wei Sheng", "Senior Mechanic", "91% (Excellent)", "Active")
        dgvStaff.Rows.Add("ST-0053", "Kumar Subramaniam", "Electrical Specialist", "82% (Good)", "On Leave")
        dgvStaff.Rows.Add("ST-0058", "Azlan Shah", "Apprentice Mechanic", "70% (Improving)", "Active")
        dgvStaff.ClearSelection()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New AddStaffForm())
    End Sub

End Class
