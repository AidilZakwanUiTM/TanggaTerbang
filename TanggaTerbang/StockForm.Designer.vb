<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StockForm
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
        Me.lbl5 = New Label()
        Me.lbl6 = New Label()
        Me.dgvStock = New DataGridView()
        Me.dgvStockCol0 = New DataGridViewTextBoxColumn()
        Me.dgvStockCol1 = New DataGridViewTextBoxColumn()
        Me.dgvStockCol2 = New DataGridViewTextBoxColumn()
        Me.dgvStockCol3 = New DataGridViewTextBoxColumn()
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
        Me.btnJob.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnJob.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnJob.ForeColor = Color.FromArgb(232, 235, 240)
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
        Me.btnStock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        Me.btnStock.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnStock.ForeColor = Color.FromArgb(27, 36, 48)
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
        Me.lblTitle.Text = "Inventory / Stock"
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
        Me.lblSubtitle.Text = "Track spare parts and workshop supplies"
        Me.lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.lblSubtitle.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lblSubtitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblSubtitle.UseMnemonic = False
        '
        'btnNew
        '
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Location = New Point(1061, 45)
        Me.btnNew.Size = New Size(145, 48)
        Me.btnNew.Text = "+  New Items"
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
        Me.pnlSearch.Location = New Point(271, 134)
        Me.pnlSearch.Size = New Size(370, 44)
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
        Me.txtSearch.Size = New Size(324, 21)
        Me.txtSearch.BorderStyle = BorderStyle.None
        Me.txtSearch.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.txtSearch.BackColor = Color.FromArgb(255, 255, 255)
        Me.txtSearch.ForeColor = Color.FromArgb(27, 36, 48)
        Me.txtSearch.PlaceholderText = "Search items / part ID..."
        '
        'btnRefresh
        '
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Location = New Point(1091, 134)
        Me.btnRefresh.Size = New Size(115, 44)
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
        Me.pnlGrid.Location = New Point(271, 204)
        Me.pnlGrid.Size = New Size(935, 382)
        Me.pnlGrid.BackColor = Color.FromArgb(255, 255, 255)
        '
        'lbl5
        '
        Me.lbl5.Name = "lbl5"
        Me.lbl5.Location = New Point(18, 18)
        Me.lbl5.Size = New Size(85, 26)
        Me.lbl5.Text = "All Items"
        Me.lbl5.Font = New Font("Bahnschrift SemiCondensed", 15.00F, FontStyle.Bold)
        Me.lbl5.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl5.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl5.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl5.UseMnemonic = False
        '
        'lbl6
        '
        Me.lbl6.Name = "lbl6"
        Me.lbl6.Location = New Point(102, 21)
        Me.lbl6.Size = New Size(100, 22)
        Me.lbl6.Text = "(5 items)"
        Me.lbl6.Font = New Font("Bahnschrift SemiCondensed", 11.25F, FontStyle.Regular)
        Me.lbl6.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl6.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl6.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl6.UseMnemonic = False
        '
        'dgvStock
        '
        Me.dgvStock.Name = "dgvStock"
        Me.dgvStock.Location = New Point(1, 61)
        Me.dgvStock.Size = New Size(933, 317)
        Me.dgvStock.BackgroundColor = Color.FromArgb(255, 255, 255)
        Me.dgvStock.BorderStyle = BorderStyle.None
        Me.dgvStock.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStock.ColumnHeadersHeight = 46
        Me.dgvStockCol0.Name = "dgvStockCol0"
        Me.dgvStockCol0.HeaderText = "Items"
        Me.dgvStockCol0.FillWeight = 380
        Me.dgvStockCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvStockCol1.Name = "dgvStockCol1"
        Me.dgvStockCol1.HeaderText = "Cost/unit"
        Me.dgvStockCol1.FillWeight = 185
        Me.dgvStockCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvStockCol2.Name = "dgvStockCol2"
        Me.dgvStockCol2.HeaderText = "Balance"
        Me.dgvStockCol2.FillWeight = 158
        Me.dgvStockCol2.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvStockCol3.Name = "dgvStockCol3"
        Me.dgvStockCol3.HeaderText = "Status"
        Me.dgvStockCol3.FillWeight = 210
        Me.dgvStockCol3.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvStock.Columns.AddRange(New DataGridViewColumn() {Me.dgvStockCol0, Me.dgvStockCol1, Me.dgvStockCol2, Me.dgvStockCol3})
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
        Me.pnlGrid.Controls.Add(Me.lbl5)
        Me.pnlGrid.Controls.Add(Me.lbl6)
        Me.pnlGrid.Controls.Add(Me.dgvStock)
        '
        'StockForm
        '
        Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(248, 249, 251)
        Me.ClientSize = New Size(1244, 620)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "StockForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Tangga Terbang Workshop Sdn. Bhd. - Inventory/Stock"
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
    Friend WithEvents lbl5 As Label
    Friend WithEvents lbl6 As Label
    Friend WithEvents dgvStock As DataGridView
    Friend WithEvents dgvStockCol0 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStockCol1 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStockCol2 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStockCol3 As DataGridViewTextBoxColumn
End Class
