<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class JobListForm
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
        Me.lbl1 = New Label()
        Me.lbl2 = New Label()
        Me.lbl3 = New Label()
        Me.btnDashboard = New Button()
        Me.btnJob = New Button()
        Me.btnStock = New Button()
        Me.btnFinance = New Button()
        Me.btnTracker = New Button()
        Me.btnLogout = New Button()
        Me.lblTitle = New Label()
        Me.lblSubtitle = New Label()
        Me.btnNew = New Button()
        Me.pnlSearch = New Panel()
        Me.pic4 = New PictureBox()
        Me.txtSearch = New TextBox()
        Me.btnRefresh = New Button()
        Me.pnlGrid = New Panel()
        Me.dgvJobs = New DataGridView()
        Me.dgvJobsCol0 = New DataGridViewTextBoxColumn()
        Me.dgvJobsCol1 = New DataGridViewTextBoxColumn()
        Me.dgvJobsCol2 = New DataGridViewTextBoxColumn()
        Me.dgvJobsCol3 = New DataGridViewTextBoxColumn()
        Me.lbl5 = New Label()
        Me.btnPrev = New Button()
        Me.btnNext = New Button()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Location = New Point(0, 0)
        Me.pnlSidebar.Size = New Size(242, 620)
        Me.pnlSidebar.BackColor = Color.FromArgb(27, 36, 48)
        '
        'picLogo
        '
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Location = New Point(23, 38)
        Me.picLogo.Size = New Size(78, 58)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl1
        '
        Me.lbl1.Name = "lbl1"
        Me.lbl1.Location = New Point(104, 35)
        Me.lbl1.Size = New Size(138, 22)
        Me.lbl1.Text = "Tangga Terbang"
        Me.lbl1.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Bold)
        Me.lbl1.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lbl1.BackColor = Color.FromArgb(27, 36, 48)
        Me.lbl1.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl1.UseMnemonic = False
        '
        'lbl2
        '
        Me.lbl2.Name = "lbl2"
        Me.lbl2.Location = New Point(104, 56)
        Me.lbl2.Size = New Size(138, 22)
        Me.lbl2.Text = "Workshop"
        Me.lbl2.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Bold)
        Me.lbl2.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lbl2.BackColor = Color.FromArgb(27, 36, 48)
        Me.lbl2.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl2.UseMnemonic = False
        '
        'lbl3
        '
        Me.lbl3.Name = "lbl3"
        Me.lbl3.Location = New Point(104, 80)
        Me.lbl3.Size = New Size(138, 20)
        Me.lbl3.Text = "Sdn. Bhd."
        Me.lbl3.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl3.ForeColor = Color.FromArgb(154, 163, 178)
        Me.lbl3.BackColor = Color.FromArgb(27, 36, 48)
        Me.lbl3.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl3.UseMnemonic = False
        '
        'btnDashboard
        '
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Location = New Point(20, 137)
        Me.btnDashboard.Size = New Size(202, 49)
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnDashboard.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnDashboard.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnDashboard.FlatStyle = FlatStyle.Flat
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        Me.btnDashboard.UseMnemonic = False
        Me.btnDashboard.Cursor = Cursors.Hand
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnJob
        '
        Me.btnJob.Name = "btnJob"
        Me.btnJob.Location = New Point(20, 196)
        Me.btnJob.Size = New Size(202, 49)
        Me.btnJob.Text = "Job"
        Me.btnJob.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        Me.btnJob.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnJob.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnJob.FlatStyle = FlatStyle.Flat
        Me.btnJob.FlatAppearance.BorderSize = 0
        Me.btnJob.TextAlign = ContentAlignment.MiddleLeft
        Me.btnJob.UseMnemonic = False
        Me.btnJob.Cursor = Cursors.Hand
        Me.btnJob.UseVisualStyleBackColor = False
        '
        'btnStock
        '
        Me.btnStock.Name = "btnStock"
        Me.btnStock.Location = New Point(20, 255)
        Me.btnStock.Size = New Size(202, 49)
        Me.btnStock.Text = "Stock"
        Me.btnStock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnStock.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnStock.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnStock.FlatStyle = FlatStyle.Flat
        Me.btnStock.FlatAppearance.BorderSize = 0
        Me.btnStock.TextAlign = ContentAlignment.MiddleLeft
        Me.btnStock.UseMnemonic = False
        Me.btnStock.Cursor = Cursors.Hand
        Me.btnStock.UseVisualStyleBackColor = False
        '
        'btnFinance
        '
        Me.btnFinance.Name = "btnFinance"
        Me.btnFinance.Location = New Point(20, 314)
        Me.btnFinance.Size = New Size(202, 49)
        Me.btnFinance.Text = "Finance Report"
        Me.btnFinance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnFinance.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnFinance.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnFinance.FlatStyle = FlatStyle.Flat
        Me.btnFinance.FlatAppearance.BorderSize = 0
        Me.btnFinance.TextAlign = ContentAlignment.MiddleLeft
        Me.btnFinance.UseMnemonic = False
        Me.btnFinance.Cursor = Cursors.Hand
        Me.btnFinance.UseVisualStyleBackColor = False
        '
        'btnTracker
        '
        Me.btnTracker.Name = "btnTracker"
        Me.btnTracker.Location = New Point(20, 373)
        Me.btnTracker.Size = New Size(202, 49)
        Me.btnTracker.Text = "Work Tracker"
        Me.btnTracker.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnTracker.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnTracker.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnTracker.FlatStyle = FlatStyle.Flat
        Me.btnTracker.FlatAppearance.BorderSize = 0
        Me.btnTracker.TextAlign = ContentAlignment.MiddleLeft
        Me.btnTracker.UseMnemonic = False
        Me.btnTracker.Cursor = Cursors.Hand
        Me.btnTracker.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Location = New Point(20, 550)
        Me.btnLogout.Size = New Size(202, 49)
        Me.btnLogout.Text = "Log Out"
        Me.btnLogout.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnLogout.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnLogout.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnLogout.FlatStyle = FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.TextAlign = ContentAlignment.MiddleLeft
        Me.btnLogout.UseMnemonic = False
        Me.btnLogout.Cursor = Cursors.Hand
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'lblTitle
        '
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Location = New Point(267, 32)
        Me.lblTitle.Size = New Size(472, 40)
        Me.lblTitle.Text = "List Of Jobs"
        Me.lblTitle.Font = New Font("Bahnschrift SemiCondensed", 22.50F, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblTitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblTitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitle.UseMnemonic = False
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Location = New Point(269, 72)
        Me.lblSubtitle.Size = New Size(450, 22)
        Me.lblSubtitle.Text = "Manage and track workshop repair jobs"
        Me.lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.lblSubtitle.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lblSubtitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblSubtitle.UseMnemonic = False
        '
        'btnNew
        '
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Location = New Point(1065, 45)
        Me.btnNew.Size = New Size(141, 48)
        Me.btnNew.Text = "+  New Jobs"
        Me.btnNew.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        Me.btnNew.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnNew.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnNew.FlatStyle = FlatStyle.Flat
        Me.btnNew.FlatAppearance.BorderSize = 0
        Me.btnNew.TextAlign = ContentAlignment.MiddleCenter
        Me.btnNew.UseMnemonic = False
        Me.btnNew.Cursor = Cursors.Hand
        Me.btnNew.UseVisualStyleBackColor = False
        '
        'pnlSearch
        '
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Location = New Point(271, 140)
        Me.pnlSearch.Size = New Size(410, 44)
        Me.pnlSearch.BackColor = Color.FromArgb(255, 255, 255)
        '
        'pic4
        '
        Me.pic4.Name = "pic4"
        Me.pic4.Location = New Point(11, 13)
        Me.pic4.Size = New Size(18, 18)
        Me.pic4.SizeMode = PictureBoxSizeMode.Zoom
        '
        'txtSearch
        '
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Location = New Point(38, 11)
        Me.txtSearch.Size = New Size(364, 21)
        Me.txtSearch.BorderStyle = BorderStyle.None
        Me.txtSearch.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.txtSearch.BackColor = Color.FromArgb(255, 255, 255)
        Me.txtSearch.ForeColor = Color.FromArgb(27, 36, 48)
        Me.txtSearch.PlaceholderText = "Find no. job / plat"
        '
        'btnRefresh
        '
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Location = New Point(1090, 140)
        Me.btnRefresh.Size = New Size(116, 44)
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnRefresh.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnRefresh.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnRefresh.FlatStyle = FlatStyle.Flat
        Me.btnRefresh.FlatAppearance.BorderSize = 1
        Me.btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 218)
        Me.btnRefresh.TextAlign = ContentAlignment.MiddleCenter
        Me.btnRefresh.UseMnemonic = False
        Me.btnRefresh.Cursor = Cursors.Hand
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'pnlGrid
        '
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Location = New Point(271, 211)
        Me.pnlGrid.Size = New Size(935, 379)
        Me.pnlGrid.BackColor = Color.FromArgb(255, 255, 255)
        '
        'dgvJobs
        '
        Me.dgvJobs.Name = "dgvJobs"
        Me.dgvJobs.Location = New Point(1, 1)
        Me.dgvJobs.Size = New Size(933, 323)
        Me.dgvJobs.BackgroundColor = Color.FromArgb(255, 255, 255)
        Me.dgvJobs.BorderStyle = BorderStyle.None
        Me.dgvJobs.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.dgvJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvJobs.ColumnHeadersHeight = 46
        Me.dgvJobsCol0.Name = "dgvJobsCol0"
        Me.dgvJobsCol0.HeaderText = "No. Jobs"
        Me.dgvJobsCol0.FillWeight = 112
        Me.dgvJobsCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvJobsCol1.Name = "dgvJobsCol1"
        Me.dgvJobsCol1.HeaderText = "Customers"
        Me.dgvJobsCol1.FillWeight = 275
        Me.dgvJobsCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvJobsCol2.Name = "dgvJobsCol2"
        Me.dgvJobsCol2.HeaderText = "Work To Do"
        Me.dgvJobsCol2.FillWeight = 357
        Me.dgvJobsCol2.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvJobsCol3.Name = "dgvJobsCol3"
        Me.dgvJobsCol3.HeaderText = "Status"
        Me.dgvJobsCol3.FillWeight = 170
        Me.dgvJobsCol3.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvJobs.Columns.AddRange(New DataGridViewColumn() {Me.dgvJobsCol0, Me.dgvJobsCol1, Me.dgvJobsCol2, Me.dgvJobsCol3})
        '
        'lbl5
        '
        Me.lbl5.Name = "lbl5"
        Me.lbl5.Location = New Point(18, 342)
        Me.lbl5.Size = New Size(420, 22)
        Me.lbl5.Text = "Showing 1 to 6 of 24 jobs  •  Page 1 of 4"
        Me.lbl5.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.lbl5.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl5.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl5.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl5.UseMnemonic = False
        '
        'btnPrev
        '
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.Location = New Point(854, 337)
        Me.btnPrev.Size = New Size(30, 32)
        Me.btnPrev.Text = "‹"
        Me.btnPrev.Font = New Font("Bahnschrift SemiCondensed", 16.50F, FontStyle.Regular)
        Me.btnPrev.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnPrev.ForeColor = Color.FromArgb(95, 103, 117)
        Me.btnPrev.FlatStyle = FlatStyle.Flat
        Me.btnPrev.FlatAppearance.BorderSize = 0
        Me.btnPrev.TextAlign = ContentAlignment.MiddleCenter
        Me.btnPrev.UseMnemonic = False
        Me.btnPrev.Cursor = Cursors.Hand
        Me.btnPrev.UseVisualStyleBackColor = False
        '
        'btnNext
        '
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Location = New Point(890, 337)
        Me.btnNext.Size = New Size(30, 32)
        Me.btnNext.Text = "›"
        Me.btnNext.Font = New Font("Bahnschrift SemiCondensed", 16.50F, FontStyle.Regular)
        Me.btnNext.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnNext.ForeColor = Color.FromArgb(95, 103, 117)
        Me.btnNext.FlatStyle = FlatStyle.Flat
        Me.btnNext.FlatAppearance.BorderSize = 0
        Me.btnNext.TextAlign = ContentAlignment.MiddleCenter
        Me.btnNext.UseMnemonic = False
        Me.btnNext.Cursor = Cursors.Hand
        Me.btnNext.UseVisualStyleBackColor = False
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.btnNew)
        Me.Controls.Add(Me.pnlSearch)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.pnlGrid)
        Me.pnlSidebar.Controls.Add(Me.picLogo)
        Me.pnlSidebar.Controls.Add(Me.lbl1)
        Me.pnlSidebar.Controls.Add(Me.lbl2)
        Me.pnlSidebar.Controls.Add(Me.lbl3)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnJob)
        Me.pnlSidebar.Controls.Add(Me.btnStock)
        Me.pnlSidebar.Controls.Add(Me.btnFinance)
        Me.pnlSidebar.Controls.Add(Me.btnTracker)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSearch.Controls.Add(Me.pic4)
        Me.pnlSearch.Controls.Add(Me.txtSearch)
        Me.pnlGrid.Controls.Add(Me.dgvJobs)
        Me.pnlGrid.Controls.Add(Me.lbl5)
        Me.pnlGrid.Controls.Add(Me.btnPrev)
        Me.pnlGrid.Controls.Add(Me.btnNext)
        '
        'JobListForm
        '
        Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(248, 249, 251)
        Me.ClientSize = New Size(1244, 620)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "JobListForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Tangga Terbang Workshop Sdn. Bhd. - Job List"
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnFinance As Button
    Friend WithEvents btnTracker As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents btnNew As Button
    Friend WithEvents pnlSearch As Panel
    Friend WithEvents pic4 As PictureBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents pnlGrid As Panel
    Friend WithEvents dgvJobs As DataGridView
    Friend WithEvents dgvJobsCol0 As DataGridViewTextBoxColumn
    Friend WithEvents dgvJobsCol1 As DataGridViewTextBoxColumn
    Friend WithEvents dgvJobsCol2 As DataGridViewTextBoxColumn
    Friend WithEvents dgvJobsCol3 As DataGridViewTextBoxColumn
    Friend WithEvents lbl5 As Label
    Friend WithEvents btnPrev As Button
    Friend WithEvents btnNext As Button
End Class
