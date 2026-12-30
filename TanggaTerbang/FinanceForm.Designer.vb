<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FinanceForm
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
        Me.pnlMonth = New Panel()
        Me.cboMonth = New ComboBox()
        Me.btnPdf = New Button()
        Me.btnExcel = New Button()
        Me.btnPrint = New Button()
        Me.pnlSales = New Panel()
        Me.pic4 = New PictureBox()
        Me.lbl5 = New Label()
        Me.lblSalesValue = New Label()
        Me.lbl6 = New Label()
        Me.pnlJobs = New Panel()
        Me.pic7 = New PictureBox()
        Me.lbl8 = New Label()
        Me.lblJobsValue = New Label()
        Me.lbl9 = New Label()
        Me.pnlCost = New Panel()
        Me.pic10 = New PictureBox()
        Me.lbl11 = New Label()
        Me.lblCostValue = New Label()
        Me.lbl12 = New Label()
        Me.pnlTrend = New Panel()
        Me.lbl13 = New Label()
        Me.lbl14 = New Label()
        Me.pnlChart = New Panel()
        Me.pnlLatest = New Panel()
        Me.lbl15 = New Label()
        Me.btnRefresh = New Button()
        Me.dgvCompleted = New DataGridView()
        Me.dgvCompletedCol0 = New DataGridViewTextBoxColumn()
        Me.dgvCompletedCol1 = New DataGridViewTextBoxColumn()
        Me.dgvCompletedCol2 = New DataGridViewTextBoxColumn()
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
        Me.btnFinance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        Me.btnFinance.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnFinance.ForeColor = Color.FromArgb(27, 36, 48)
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
        Me.lblTitle.Text = "Finance Report For The [Month]"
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
        Me.lblSubtitle.Text = "Internal Recording System • Financial Overview"
        Me.lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.lblSubtitle.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lblSubtitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblSubtitle.UseMnemonic = False
        '
        'pnlMonth
        '
        Me.pnlMonth.Name = "pnlMonth"
        Me.pnlMonth.Location = New Point(743, 49)
        Me.pnlMonth.Size = New Size(156, 41)
        Me.pnlMonth.BackColor = Color.FromArgb(255, 255, 255)
        '
        'cboMonth
        '
        Me.cboMonth.Name = "cboMonth"
        Me.cboMonth.Location = New Point(4, 8)
        Me.cboMonth.Size = New Size(149, 24)
        Me.cboMonth.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboMonth.FlatStyle = FlatStyle.Flat
        Me.cboMonth.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.cboMonth.BackColor = Color.FromArgb(255, 255, 255)
        Me.cboMonth.Items.AddRange(New Object() {"December 2026", "November 2026", "October 2026"})
        '
        'btnPdf
        '
        Me.btnPdf.Name = "btnPdf"
        Me.btnPdf.Location = New Point(919, 49)
        Me.btnPdf.Size = New Size(83, 41)
        Me.btnPdf.Text = "PDF"
        Me.btnPdf.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnPdf.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnPdf.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnPdf.FlatStyle = FlatStyle.Flat
        Me.btnPdf.FlatAppearance.BorderSize = 1
        Me.btnPdf.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 218)
        Me.btnPdf.TextAlign = ContentAlignment.MiddleCenter
        Me.btnPdf.UseMnemonic = False
        Me.btnPdf.Cursor = Cursors.Hand
        Me.btnPdf.UseVisualStyleBackColor = False
        '
        'btnExcel
        '
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Location = New Point(1014, 49)
        Me.btnExcel.Size = New Size(92, 41)
        Me.btnExcel.Text = "Excel"
        Me.btnExcel.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnExcel.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnExcel.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnExcel.FlatStyle = FlatStyle.Flat
        Me.btnExcel.FlatAppearance.BorderSize = 1
        Me.btnExcel.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 218)
        Me.btnExcel.TextAlign = ContentAlignment.MiddleCenter
        Me.btnExcel.UseMnemonic = False
        Me.btnExcel.Cursor = Cursors.Hand
        Me.btnExcel.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Location = New Point(1118, 49)
        Me.btnPrint.Size = New Size(88, 41)
        Me.btnPrint.Text = "Print"
        Me.btnPrint.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnPrint.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnPrint.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnPrint.FlatStyle = FlatStyle.Flat
        Me.btnPrint.FlatAppearance.BorderSize = 1
        Me.btnPrint.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 218)
        Me.btnPrint.TextAlign = ContentAlignment.MiddleCenter
        Me.btnPrint.UseMnemonic = False
        Me.btnPrint.Cursor = Cursors.Hand
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'pnlSales
        '
        Me.pnlSales.Name = "pnlSales"
        Me.pnlSales.Location = New Point(271, 140)
        Me.pnlSales.Size = New Size(299, 130)
        Me.pnlSales.BackColor = Color.FromArgb(255, 255, 255)
        '
        'pic4
        '
        Me.pic4.Name = "pic4"
        Me.pic4.Location = New Point(22, 19)
        Me.pic4.Size = New Size(20, 20)
        Me.pic4.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl5
        '
        Me.lbl5.Name = "lbl5"
        Me.lbl5.Location = New Point(46, 18)
        Me.lbl5.Size = New Size(220, 22)
        Me.lbl5.Text = "Total Sales"
        Me.lbl5.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lbl5.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl5.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl5.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl5.UseMnemonic = False
        '
        'lblSalesValue
        '
        Me.lblSalesValue.Name = "lblSalesValue"
        Me.lblSalesValue.Location = New Point(15, 46)
        Me.lblSalesValue.Size = New Size(270, 48)
        Me.lblSalesValue.Text = "RM 24,000"
        Me.lblSalesValue.Font = New Font("Bahnschrift SemiCondensed", 29.25F, FontStyle.Bold)
        Me.lblSalesValue.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblSalesValue.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblSalesValue.TextAlign = ContentAlignment.MiddleLeft
        Me.lblSalesValue.UseMnemonic = False
        '
        'lbl6
        '
        Me.lbl6.Name = "lbl6"
        Me.lbl6.Location = New Point(17, 93)
        Me.lbl6.Size = New Size(260, 20)
        Me.lbl6.Text = "+14% vs last month"
        Me.lbl6.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl6.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl6.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl6.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl6.UseMnemonic = False
        '
        'pnlJobs
        '
        Me.pnlJobs.Name = "pnlJobs"
        Me.pnlJobs.Location = New Point(589, 140)
        Me.pnlJobs.Size = New Size(299, 130)
        Me.pnlJobs.BackColor = Color.FromArgb(255, 255, 255)
        '
        'pic7
        '
        Me.pic7.Name = "pic7"
        Me.pic7.Location = New Point(22, 19)
        Me.pic7.Size = New Size(20, 20)
        Me.pic7.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl8
        '
        Me.lbl8.Name = "lbl8"
        Me.lbl8.Location = New Point(46, 18)
        Me.lbl8.Size = New Size(220, 22)
        Me.lbl8.Text = "Jobs Completed"
        Me.lbl8.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lbl8.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl8.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl8.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl8.UseMnemonic = False
        '
        'lblJobsValue
        '
        Me.lblJobsValue.Name = "lblJobsValue"
        Me.lblJobsValue.Location = New Point(15, 46)
        Me.lblJobsValue.Size = New Size(270, 48)
        Me.lblJobsValue.Text = "86"
        Me.lblJobsValue.Font = New Font("Bahnschrift SemiCondensed", 29.25F, FontStyle.Bold)
        Me.lblJobsValue.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblJobsValue.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblJobsValue.TextAlign = ContentAlignment.MiddleLeft
        Me.lblJobsValue.UseMnemonic = False
        '
        'lbl9
        '
        Me.lbl9.Name = "lbl9"
        Me.lbl9.Location = New Point(17, 93)
        Me.lbl9.Size = New Size(260, 20)
        Me.lbl9.Text = "Jobs processed"
        Me.lbl9.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl9.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl9.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl9.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl9.UseMnemonic = False
        '
        'pnlCost
        '
        Me.pnlCost.Name = "pnlCost"
        Me.pnlCost.Location = New Point(907, 140)
        Me.pnlCost.Size = New Size(299, 130)
        Me.pnlCost.BackColor = Color.FromArgb(255, 255, 255)
        '
        'pic10
        '
        Me.pic10.Name = "pic10"
        Me.pic10.Location = New Point(22, 19)
        Me.pic10.Size = New Size(20, 20)
        Me.pic10.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl11
        '
        Me.lbl11.Name = "lbl11"
        Me.lbl11.Location = New Point(46, 18)
        Me.lbl11.Size = New Size(220, 22)
        Me.lbl11.Text = "Total Cost"
        Me.lbl11.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lbl11.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl11.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl11.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl11.UseMnemonic = False
        '
        'lblCostValue
        '
        Me.lblCostValue.Name = "lblCostValue"
        Me.lblCostValue.Location = New Point(15, 46)
        Me.lblCostValue.Size = New Size(270, 48)
        Me.lblCostValue.Text = "RM 15,294"
        Me.lblCostValue.Font = New Font("Bahnschrift SemiCondensed", 29.25F, FontStyle.Bold)
        Me.lblCostValue.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblCostValue.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblCostValue.TextAlign = ContentAlignment.MiddleLeft
        Me.lblCostValue.UseMnemonic = False
        '
        'lbl12
        '
        Me.lbl12.Name = "lbl12"
        Me.lbl12.Location = New Point(17, 93)
        Me.lbl12.Size = New Size(260, 20)
        Me.lbl12.Text = "Cost of materials & labor"
        Me.lbl12.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl12.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl12.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl12.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl12.UseMnemonic = False
        '
        'pnlTrend
        '
        Me.pnlTrend.Name = "pnlTrend"
        Me.pnlTrend.Location = New Point(271, 290)
        Me.pnlTrend.Size = New Size(457, 301)
        Me.pnlTrend.BackColor = Color.FromArgb(255, 255, 255)
        '
        'lbl13
        '
        Me.lbl13.Name = "lbl13"
        Me.lbl13.Location = New Point(18, 15)
        Me.lbl13.Size = New Size(280, 30)
        Me.lbl13.Text = "Monthly Sales Trend"
        Me.lbl13.Font = New Font("Bahnschrift SemiCondensed", 14.25F, FontStyle.Bold)
        Me.lbl13.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl13.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl13.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl13.UseMnemonic = False
        '
        'lbl14
        '
        Me.lbl14.Name = "lbl14"
        Me.lbl14.Location = New Point(19, 46)
        Me.lbl14.Size = New Size(200, 20)
        Me.lbl14.Text = "Sales Distribution"
        Me.lbl14.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl14.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl14.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl14.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl14.UseMnemonic = False
        '
        'pnlChart
        '
        Me.pnlChart.Name = "pnlChart"
        Me.pnlChart.Location = New Point(9, 72)
        Me.pnlChart.Size = New Size(440, 216)
        Me.pnlChart.BackColor = Color.FromArgb(255, 255, 255)
        '
        'pnlLatest
        '
        Me.pnlLatest.Name = "pnlLatest"
        Me.pnlLatest.Location = New Point(749, 290)
        Me.pnlLatest.Size = New Size(457, 301)
        Me.pnlLatest.BackColor = Color.FromArgb(255, 255, 255)
        '
        'lbl15
        '
        Me.lbl15.Name = "lbl15"
        Me.lbl15.Location = New Point(18, 22)
        Me.lbl15.Size = New Size(280, 30)
        Me.lbl15.Text = "Latest Completed Job"
        Me.lbl15.Font = New Font("Bahnschrift SemiCondensed", 14.25F, FontStyle.Bold)
        Me.lbl15.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl15.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl15.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl15.UseMnemonic = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Location = New Point(365, 21)
        Me.btnRefresh.Size = New Size(71, 31)
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.btnRefresh.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnRefresh.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnRefresh.FlatStyle = FlatStyle.Flat
        Me.btnRefresh.FlatAppearance.BorderSize = 1
        Me.btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(253, 185, 39)
        Me.btnRefresh.TextAlign = ContentAlignment.MiddleCenter
        Me.btnRefresh.UseMnemonic = False
        Me.btnRefresh.Cursor = Cursors.Hand
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'dgvCompleted
        '
        Me.dgvCompleted.Name = "dgvCompleted"
        Me.dgvCompleted.Location = New Point(21, 69)
        Me.dgvCompleted.Size = New Size(415, 225)
        Me.dgvCompleted.BackgroundColor = Color.FromArgb(255, 255, 255)
        Me.dgvCompleted.BorderStyle = BorderStyle.None
        Me.dgvCompleted.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.dgvCompleted.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCompleted.ColumnHeadersHeight = 44
        Me.dgvCompletedCol0.Name = "dgvCompletedCol0"
        Me.dgvCompletedCol0.HeaderText = "No Jobs"
        Me.dgvCompletedCol0.FillWeight = 110
        Me.dgvCompletedCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvCompletedCol1.Name = "dgvCompletedCol1"
        Me.dgvCompletedCol1.HeaderText = "Customer"
        Me.dgvCompletedCol1.FillWeight = 172
        Me.dgvCompletedCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvCompletedCol2.Name = "dgvCompletedCol2"
        Me.dgvCompletedCol2.HeaderText = "RM"
        Me.dgvCompletedCol2.FillWeight = 133
        Me.dgvCompletedCol2.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvCompleted.Columns.AddRange(New DataGridViewColumn() {Me.dgvCompletedCol0, Me.dgvCompletedCol1, Me.dgvCompletedCol2})
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.pnlMonth)
        Me.Controls.Add(Me.btnPdf)
        Me.Controls.Add(Me.btnExcel)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.pnlSales)
        Me.Controls.Add(Me.pnlJobs)
        Me.Controls.Add(Me.pnlCost)
        Me.Controls.Add(Me.pnlTrend)
        Me.Controls.Add(Me.pnlLatest)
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
        Me.pnlMonth.Controls.Add(Me.cboMonth)
        Me.pnlSales.Controls.Add(Me.pic4)
        Me.pnlSales.Controls.Add(Me.lbl5)
        Me.pnlSales.Controls.Add(Me.lblSalesValue)
        Me.pnlSales.Controls.Add(Me.lbl6)
        Me.pnlJobs.Controls.Add(Me.pic7)
        Me.pnlJobs.Controls.Add(Me.lbl8)
        Me.pnlJobs.Controls.Add(Me.lblJobsValue)
        Me.pnlJobs.Controls.Add(Me.lbl9)
        Me.pnlCost.Controls.Add(Me.pic10)
        Me.pnlCost.Controls.Add(Me.lbl11)
        Me.pnlCost.Controls.Add(Me.lblCostValue)
        Me.pnlCost.Controls.Add(Me.lbl12)
        Me.pnlTrend.Controls.Add(Me.lbl13)
        Me.pnlTrend.Controls.Add(Me.lbl14)
        Me.pnlTrend.Controls.Add(Me.pnlChart)
        Me.pnlLatest.Controls.Add(Me.lbl15)
        Me.pnlLatest.Controls.Add(Me.btnRefresh)
        Me.pnlLatest.Controls.Add(Me.dgvCompleted)
        '
        'FinanceForm
        '
        Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(248, 249, 251)
        Me.ClientSize = New Size(1244, 620)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FinanceForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Tangga Terbang Workshop Sdn. Bhd. - Finance Report"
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
    Friend WithEvents pnlMonth As Panel
    Friend WithEvents cboMonth As ComboBox
    Friend WithEvents btnPdf As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents pnlSales As Panel
    Friend WithEvents pic4 As PictureBox
    Friend WithEvents lbl5 As Label
    Friend WithEvents lblSalesValue As Label
    Friend WithEvents lbl6 As Label
    Friend WithEvents pnlJobs As Panel
    Friend WithEvents pic7 As PictureBox
    Friend WithEvents lbl8 As Label
    Friend WithEvents lblJobsValue As Label
    Friend WithEvents lbl9 As Label
    Friend WithEvents pnlCost As Panel
    Friend WithEvents pic10 As PictureBox
    Friend WithEvents lbl11 As Label
    Friend WithEvents lblCostValue As Label
    Friend WithEvents lbl12 As Label
    Friend WithEvents pnlTrend As Panel
    Friend WithEvents lbl13 As Label
    Friend WithEvents lbl14 As Label
    Friend WithEvents pnlChart As Panel
    Friend WithEvents pnlLatest As Panel
    Friend WithEvents lbl15 As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvCompleted As DataGridView
    Friend WithEvents dgvCompletedCol0 As DataGridViewTextBoxColumn
    Friend WithEvents dgvCompletedCol1 As DataGridViewTextBoxColumn
    Friend WithEvents dgvCompletedCol2 As DataGridViewTextBoxColumn
End Class
