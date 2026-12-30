<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlSidebar = New Panel()
        Me.picLogo = New PictureBox()
        Me.lblCompany = New Label()
        Me.lblCompany2 = New Label()
        Me.lblSdn = New Label()
        Me.btnDashboard = New Button()
        Me.btnJob = New Button()
        Me.btnStock = New Button()
        Me.btnFinance = New Button()
        Me.btnTracker = New Button()
        Me.btnLogout = New Button()
        Me.lblTitle = New Label()
        Me.lblSubtitle = New Label()
        Me.btnNewJobs = New Button()
        Me.pnlToday = New Panel()
        Me.picToday = New PictureBox()
        Me.lblTodayTitle = New Label()
        Me.lblTodayCount = New Label()
        Me.pnlProgress = New Panel()
        Me.picProgress = New PictureBox()
        Me.lblProgressTitle = New Label()
        Me.lblProgressCount = New Label()
        Me.pnlDone = New Panel()
        Me.picDone = New PictureBox()
        Me.lblDoneTitle = New Label()
        Me.lblDoneCount = New Label()
        Me.lblTrend = New Label()
        Me.lblNewJobs = New Label()
        Me.dgvJobs = New DataGridView()
        Me.colJobNo = New DataGridViewTextBoxColumn()
        Me.colCustomer = New DataGridViewTextBoxColumn()
        Me.colStatus = New DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Location = New Point(0, 0)
        Me.pnlSidebar.Size = New Size(242, 620)
        Me.pnlSidebar.BackColor = Color.FromArgb(27, 36, 48)
        Me.pnlSidebar.Dock = DockStyle.Left
        '
        'picLogo
        '
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Location = New Point(23, 38)
        Me.picLogo.Size = New Size(78, 58)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lblCompany
        '
        Me.lblCompany.Name = "lblCompany"
        Me.lblCompany.Location = New Point(104, 34)
        Me.lblCompany.Size = New Size(138, 22)
        Me.lblCompany.Text = "Tangga Terbang"
        Me.lblCompany.Font = New Font("Bahnschrift SemiCondensed", 12.0F, FontStyle.Bold)
        Me.lblCompany.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lblCompany.BackColor = Color.FromArgb(27, 36, 48)
        Me.lblCompany.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblCompany2
        '
        Me.lblCompany2.Name = "lblCompany2"
        Me.lblCompany2.Location = New Point(106, 56)
        Me.lblCompany2.Size = New Size(132, 22)
        Me.lblCompany2.Text = "Workshop"
        Me.lblCompany2.Font = New Font("Bahnschrift SemiCondensed", 12.0F, FontStyle.Bold)
        Me.lblCompany2.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lblCompany2.BackColor = Color.FromArgb(27, 36, 48)
        Me.lblCompany2.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblSdn
        '
        Me.lblSdn.Name = "lblSdn"
        Me.lblSdn.Location = New Point(106, 80)
        Me.lblSdn.Size = New Size(132, 20)
        Me.lblSdn.Text = "Sdn. Bhd."
        Me.lblSdn.Font = New Font("Bahnschrift SemiCondensed", 10.5F, FontStyle.Regular)
        Me.lblSdn.ForeColor = Color.FromArgb(154, 163, 178)
        Me.lblSdn.BackColor = Color.FromArgb(27, 36, 48)
        Me.lblSdn.TextAlign = ContentAlignment.MiddleLeft
        '
        'btnDashboard
        '
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Location = New Point(20, 137)
        Me.btnDashboard.Size = New Size(202, 50)
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnDashboard.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnDashboard.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnDashboard.FlatStyle = FlatStyle.Flat
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        Me.btnDashboard.Cursor = Cursors.Hand
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnJob
        '
        Me.btnJob.Name = "btnJob"
        Me.btnJob.Location = New Point(20, 196)
        Me.btnJob.Size = New Size(202, 50)
        Me.btnJob.Text = "Job"
        Me.btnJob.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnJob.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnJob.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnJob.FlatStyle = FlatStyle.Flat
        Me.btnJob.FlatAppearance.BorderSize = 0
        Me.btnJob.TextAlign = ContentAlignment.MiddleLeft
        Me.btnJob.Cursor = Cursors.Hand
        Me.btnJob.UseVisualStyleBackColor = False
        '
        'btnStock
        '
        Me.btnStock.Name = "btnStock"
        Me.btnStock.Location = New Point(20, 255)
        Me.btnStock.Size = New Size(202, 50)
        Me.btnStock.Text = "Stock"
        Me.btnStock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnStock.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnStock.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnStock.FlatStyle = FlatStyle.Flat
        Me.btnStock.FlatAppearance.BorderSize = 0
        Me.btnStock.TextAlign = ContentAlignment.MiddleLeft
        Me.btnStock.Cursor = Cursors.Hand
        Me.btnStock.UseVisualStyleBackColor = False
        '
        'btnFinance
        '
        Me.btnFinance.Name = "btnFinance"
        Me.btnFinance.Location = New Point(20, 314)
        Me.btnFinance.Size = New Size(202, 50)
        Me.btnFinance.Text = "Finance Report"
        Me.btnFinance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnFinance.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnFinance.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnFinance.FlatStyle = FlatStyle.Flat
        Me.btnFinance.FlatAppearance.BorderSize = 0
        Me.btnFinance.TextAlign = ContentAlignment.MiddleLeft
        Me.btnFinance.Cursor = Cursors.Hand
        Me.btnFinance.UseVisualStyleBackColor = False
        '
        'btnTracker
        '
        Me.btnTracker.Name = "btnTracker"
        Me.btnTracker.Location = New Point(20, 373)
        Me.btnTracker.Size = New Size(202, 50)
        Me.btnTracker.Text = "Work Tracker"
        Me.btnTracker.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnTracker.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnTracker.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnTracker.FlatStyle = FlatStyle.Flat
        Me.btnTracker.FlatAppearance.BorderSize = 0
        Me.btnTracker.TextAlign = ContentAlignment.MiddleLeft
        Me.btnTracker.Cursor = Cursors.Hand
        Me.btnTracker.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Location = New Point(20, 550)
        Me.btnLogout.Size = New Size(202, 50)
        Me.btnLogout.Text = "Log Out"
        Me.btnLogout.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnLogout.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnLogout.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnLogout.FlatStyle = FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.TextAlign = ContentAlignment.MiddleLeft
        Me.btnLogout.Cursor = Cursors.Hand
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'lblTitle
        '
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Location = New Point(265, 38)
        Me.lblTitle.Size = New Size(300, 40)
        Me.lblTitle.Text = "Dashboard"
        Me.lblTitle.Font = New Font("Bahnschrift SemiCondensed", 23.25F, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblTitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Location = New Point(267, 79)
        Me.lblSubtitle.Size = New Size(400, 22)
        Me.lblSubtitle.Text = "Internal Recording System • Overview"
        Me.lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lblSubtitle.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lblSubtitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        '
        'btnNewJobs
        '
        Me.btnNewJobs.Name = "btnNewJobs"
        Me.btnNewJobs.Location = New Point(1064, 44)
        Me.btnNewJobs.Size = New Size(142, 50)
        Me.btnNewJobs.Text = "+  New Jobs"
        Me.btnNewJobs.Font = New Font("Bahnschrift SemiCondensed", 13.5F, FontStyle.Regular)
        Me.btnNewJobs.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnNewJobs.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnNewJobs.FlatStyle = FlatStyle.Flat
        Me.btnNewJobs.FlatAppearance.BorderSize = 0
        Me.btnNewJobs.TextAlign = ContentAlignment.MiddleCenter
        Me.btnNewJobs.Cursor = Cursors.Hand
        Me.btnNewJobs.UseVisualStyleBackColor = False
        '
        'pnlToday
        '
        Me.pnlToday.Name = "pnlToday"
        Me.pnlToday.Location = New Point(271, 140)
        Me.pnlToday.Size = New Size(300, 123)
        Me.pnlToday.BackColor = Color.FromArgb(255, 255, 255)
        '
        'picToday
        '
        Me.picToday.Name = "picToday"
        Me.picToday.Location = New Point(21, 22)
        Me.picToday.Size = New Size(22, 22)
        '
        'lblTodayTitle
        '
        Me.lblTodayTitle.Name = "lblTodayTitle"
        Me.lblTodayTitle.Location = New Point(48, 22)
        Me.lblTodayTitle.Size = New Size(180, 22)
        Me.lblTodayTitle.Text = "Today Jobs"
        Me.lblTodayTitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lblTodayTitle.ForeColor = Color.FromArgb(58, 66, 82)
        Me.lblTodayTitle.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblTodayTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblTodayCount
        '
        Me.lblTodayCount.Name = "lblTodayCount"
        Me.lblTodayCount.Location = New Point(16, 48)
        Me.lblTodayCount.Size = New Size(115, 66)
        Me.lblTodayCount.Text = "12"
        Me.lblTodayCount.Font = New Font("Bahnschrift SemiCondensed", 31.5F, FontStyle.Bold)
        Me.lblTodayCount.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblTodayCount.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblTodayCount.TextAlign = ContentAlignment.MiddleLeft
        '
        'pnlProgress
        '
        Me.pnlProgress.Name = "pnlProgress"
        Me.pnlProgress.Location = New Point(589, 140)
        Me.pnlProgress.Size = New Size(300, 123)
        Me.pnlProgress.BackColor = Color.FromArgb(255, 255, 255)
        '
        'picProgress
        '
        Me.picProgress.Name = "picProgress"
        Me.picProgress.Location = New Point(21, 22)
        Me.picProgress.Size = New Size(22, 22)
        '
        'lblProgressTitle
        '
        Me.lblProgressTitle.Name = "lblProgressTitle"
        Me.lblProgressTitle.Location = New Point(48, 22)
        Me.lblProgressTitle.Size = New Size(180, 22)
        Me.lblProgressTitle.Text = "In Progress"
        Me.lblProgressTitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lblProgressTitle.ForeColor = Color.FromArgb(58, 66, 82)
        Me.lblProgressTitle.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblProgressTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblProgressCount
        '
        Me.lblProgressCount.Name = "lblProgressCount"
        Me.lblProgressCount.Location = New Point(16, 48)
        Me.lblProgressCount.Size = New Size(115, 66)
        Me.lblProgressCount.Text = "7"
        Me.lblProgressCount.Font = New Font("Bahnschrift SemiCondensed", 31.5F, FontStyle.Bold)
        Me.lblProgressCount.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblProgressCount.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblProgressCount.TextAlign = ContentAlignment.MiddleLeft
        '
        'pnlDone
        '
        Me.pnlDone.Name = "pnlDone"
        Me.pnlDone.Location = New Point(906, 140)
        Me.pnlDone.Size = New Size(300, 123)
        Me.pnlDone.BackColor = Color.FromArgb(255, 255, 255)
        '
        'picDone
        '
        Me.picDone.Name = "picDone"
        Me.picDone.Location = New Point(21, 22)
        Me.picDone.Size = New Size(22, 22)
        '
        'lblDoneTitle
        '
        Me.lblDoneTitle.Name = "lblDoneTitle"
        Me.lblDoneTitle.Location = New Point(48, 22)
        Me.lblDoneTitle.Size = New Size(180, 22)
        Me.lblDoneTitle.Text = "Done"
        Me.lblDoneTitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lblDoneTitle.ForeColor = Color.FromArgb(58, 66, 82)
        Me.lblDoneTitle.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblDoneTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblDoneCount
        '
        Me.lblDoneCount.Name = "lblDoneCount"
        Me.lblDoneCount.Location = New Point(16, 48)
        Me.lblDoneCount.Size = New Size(115, 66)
        Me.lblDoneCount.Text = "4"
        Me.lblDoneCount.Font = New Font("Bahnschrift SemiCondensed", 31.5F, FontStyle.Bold)
        Me.lblDoneCount.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblDoneCount.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblDoneCount.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblTrend
        '
        Me.lblTrend.Name = "lblTrend"
        Me.lblTrend.Location = New Point(155, 82)
        Me.lblTrend.Size = New Size(135, 22)
        Me.lblTrend.Text = "↗ +2 since morning"
        Me.lblTrend.Font = New Font("Bahnschrift SemiCondensed", 10.5F, FontStyle.Regular)
        Me.lblTrend.ForeColor = Color.FromArgb(30, 142, 78)
        Me.lblTrend.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblTrend.TextAlign = ContentAlignment.MiddleLeft
        '
        'lblNewJobs
        '
        Me.lblNewJobs.Name = "lblNewJobs"
        Me.lblNewJobs.Location = New Point(265, 292)
        Me.lblNewJobs.Size = New Size(250, 32)
        Me.lblNewJobs.Text = "New Jobs"
        Me.lblNewJobs.Font = New Font("Bahnschrift SemiCondensed", 17.25F, FontStyle.Bold)
        Me.lblNewJobs.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblNewJobs.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblNewJobs.TextAlign = ContentAlignment.MiddleLeft
        '
        'dgvJobs
        '
        Me.dgvJobs.Name = "dgvJobs"
        Me.dgvJobs.Location = New Point(271, 337)
        Me.dgvJobs.Size = New Size(930, 224)
        Me.dgvJobs.BackgroundColor = Color.FromArgb(255, 255, 255)
        Me.dgvJobs.BorderStyle = BorderStyle.None
        Me.dgvJobs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvJobs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        Me.dgvJobs.GridColor = Color.FromArgb(227, 230, 235)
        Me.dgvJobs.RowHeadersVisible = False
        Me.dgvJobs.AllowUserToAddRows = False
        Me.dgvJobs.AllowUserToDeleteRows = False
        Me.dgvJobs.AllowUserToResizeRows = False
        Me.dgvJobs.AllowUserToResizeColumns = False
        Me.dgvJobs.ReadOnly = True
        Me.dgvJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvJobs.MultiSelect = False
        Me.dgvJobs.EnableHeadersVisualStyles = False
        Me.dgvJobs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvJobs.ColumnHeadersHeight = 56
        Me.dgvJobs.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.colJobNo.Name = "colJobNo"
        Me.colJobNo.HeaderText = "No. Job"
        Me.colJobNo.FillWeight = 220
        Me.colJobNo.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colCustomer.Name = "colCustomer"
        Me.colCustomer.HeaderText = "Customer"
        Me.colCustomer.FillWeight = 404
        Me.colCustomer.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colStatus.Name = "colStatus"
        Me.colStatus.HeaderText = "Status"
        Me.colStatus.FillWeight = 304
        Me.colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvJobs.Columns.AddRange(New DataGridViewColumn() {Me.colJobNo, Me.colCustomer, Me.colStatus})
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.btnNewJobs)
        Me.Controls.Add(Me.pnlToday)
        Me.Controls.Add(Me.pnlProgress)
        Me.Controls.Add(Me.pnlDone)
        Me.Controls.Add(Me.lblNewJobs)
        Me.Controls.Add(Me.dgvJobs)
        Me.pnlSidebar.Controls.Add(Me.picLogo)
        Me.pnlSidebar.Controls.Add(Me.lblCompany)
        Me.pnlSidebar.Controls.Add(Me.lblCompany2)
        Me.pnlSidebar.Controls.Add(Me.lblSdn)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnJob)
        Me.pnlSidebar.Controls.Add(Me.btnStock)
        Me.pnlSidebar.Controls.Add(Me.btnFinance)
        Me.pnlSidebar.Controls.Add(Me.btnTracker)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlToday.Controls.Add(Me.picToday)
        Me.pnlToday.Controls.Add(Me.lblTodayTitle)
        Me.pnlToday.Controls.Add(Me.lblTodayCount)
        Me.pnlToday.Controls.Add(Me.lblTrend)
        Me.pnlProgress.Controls.Add(Me.picProgress)
        Me.pnlProgress.Controls.Add(Me.lblProgressTitle)
        Me.pnlProgress.Controls.Add(Me.lblProgressCount)
        Me.pnlDone.Controls.Add(Me.picDone)
        Me.pnlDone.Controls.Add(Me.lblDoneTitle)
        Me.pnlDone.Controls.Add(Me.lblDoneCount)
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(248, 249, 251)
        Me.ClientSize = New Size(1244, 620)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "MainForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Tangga Terbang Workshop Sdn. Bhd. - Internal Recording System"
        Me.ResumeLayout(False)
    End Sub

    Friend pnlSidebar As Panel
    Friend picLogo As PictureBox
    Friend lblCompany As Label
    Friend lblCompany2 As Label
    Friend lblSdn As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnFinance As Button
    Friend WithEvents btnTracker As Button
    Friend WithEvents btnLogout As Button
    Friend lblTitle As Label
    Friend lblSubtitle As Label
    Friend WithEvents btnNewJobs As Button
    Friend pnlToday As Panel
    Friend picToday As PictureBox
    Friend lblTodayTitle As Label
    Friend lblTodayCount As Label
    Friend pnlProgress As Panel
    Friend picProgress As PictureBox
    Friend lblProgressTitle As Label
    Friend lblProgressCount As Label
    Friend pnlDone As Panel
    Friend picDone As PictureBox
    Friend lblDoneTitle As Label
    Friend lblDoneCount As Label
    Friend lblTrend As Label
    Friend lblNewJobs As Label
    Friend WithEvents dgvJobs As DataGridView
    Friend WithEvents colJobNo As DataGridViewTextBoxColumn
    Friend WithEvents colCustomer As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
End Class
