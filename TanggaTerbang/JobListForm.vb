' Design only: the data shown is sample data.
Public Class JobListForm

    Private Sub JobListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.RoundCorners(btnNew, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvJobs, 46, 46, 3)
        dgvJobs.Rows.Add("JB-0123", "Farhan bin Ahmad (WXC 4821)", "Engine Overhaul & Oil Filter Replacement", "In Progress")
        dgvJobs.Rows.Add("JB-0122", "Siti Aminah (VBG 7890)", "Brake Pad Change & Disc Skimming", "Waiting For Part")
        dgvJobs.Rows.Add("JB-0121", "Tan Boon Kiat (KCE 9932)", "Aircond Servicing & Gas Top-up", "Done")
        dgvJobs.Rows.Add("JB-0120", "Ramasamy (PBA 5114)", "Battery Replacement & Wiring Check", "Done")
        dgvJobs.Rows.Add("JB-0119", "Chong Wei (WTM 2281)", "Suspension Repair & Alignment", "In Progress")
        dgvJobs.Rows.Add("JB-0118", "Nurul Izzah (TR 330)", "Periodic Maintenance 10,000km", "Done")
        dgvJobs.ClearSelection()
        Ui.RoundCorners(btnPrev, 7)
        Ui.RoundCorners(btnNext, 7)
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New NewJobForm())
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

    End Sub

    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

    End Sub
End Class
