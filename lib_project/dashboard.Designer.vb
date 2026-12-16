<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dashboard
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.btnBooks = New System.Windows.Forms.Button()
        Me.btnCopies = New System.Windows.Forms.Button()
        Me.btnMembers = New System.Windows.Forms.Button()
        Me.btnBorrow = New System.Windows.Forms.Button()
        Me.btnReturn = New System.Windows.Forms.Button()
        Me.btnHistory = New System.Windows.Forms.Button()
        Me.btnReports = New System.Windows.Forms.Button()
        Me.btnUsers = New System.Windows.Forms.Button()
        Me.btnCategories = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlTopbar = New System.Windows.Forms.Panel()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.lblWelcomeUser = New System.Windows.Forms.Label()
        Me.lblUserRole = New System.Windows.Forms.Label()
        Me.lblOverview = New System.Windows.Forms.Label()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.pnlTotalBooks = New System.Windows.Forms.Panel()
        Me.lblTotalBooksTitle = New System.Windows.Forms.Label()
        Me.lblTotalBooks = New System.Windows.Forms.Label()
        Me.pnlAvailable = New System.Windows.Forms.Panel()
        Me.lblAvailableTitle = New System.Windows.Forms.Label()
        Me.lblAvailable = New System.Windows.Forms.Label()
        Me.pnlBorrowed = New System.Windows.Forms.Panel()
        Me.lblBorrowedTitle = New System.Windows.Forms.Label()
        Me.lblBorrowed = New System.Windows.Forms.Label()
        Me.pnlMembers = New System.Windows.Forms.Panel()
        Me.lblMembersTitle = New System.Windows.Forms.Label()
        Me.lblMembers = New System.Windows.Forms.Label()
        Me.pnlOverdue = New System.Windows.Forms.Panel()
        Me.lblOverdueTitle = New System.Windows.Forms.Label()
        Me.lblOverdue = New System.Windows.Forms.Label()
        Me.pnlQuickActions = New System.Windows.Forms.Panel()
        Me.lblQuickActions = New System.Windows.Forms.Label()
        Me.btnQuickAddBook = New System.Windows.Forms.Button()
        Me.btnQuickAddMember = New System.Windows.Forms.Button()
        Me.btnQuickBorrow = New System.Windows.Forms.Button()
        Me.btnQuickReturn = New System.Windows.Forms.Button()
        Me.pnlRecentBorrowings = New System.Windows.Forms.Panel()
        Me.lblRecentTitle = New System.Windows.Forms.Label()
        Me.btnViewAll = New System.Windows.Forms.Button()
        Me.dgvRecentBorrowings = New System.Windows.Forms.DataGridView()
        Me.colBorrowingID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMemberName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBookTitle = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDueDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblFooter = New System.Windows.Forms.Label()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlTopbar.SuspendLayout()
        Me.pnlTotalBooks.SuspendLayout()
        Me.pnlAvailable.SuspendLayout()
        Me.pnlBorrowed.SuspendLayout()
        Me.pnlMembers.SuspendLayout()
        Me.pnlOverdue.SuspendLayout()
        Me.pnlQuickActions.SuspendLayout()
        Me.pnlRecentBorrowings.SuspendLayout()
        CType(Me.dgvRecentBorrowings, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.lblLogo)
        Me.pnlSidebar.Controls.Add(Me.lblMenu)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnBooks)
        Me.pnlSidebar.Controls.Add(Me.btnCopies)
        Me.pnlSidebar.Controls.Add(Me.btnMembers)
        Me.pnlSidebar.Controls.Add(Me.btnBorrow)
        Me.pnlSidebar.Controls.Add(Me.btnReturn)
        Me.pnlSidebar.Controls.Add(Me.btnHistory)
        Me.pnlSidebar.Controls.Add(Me.btnReports)
        Me.pnlSidebar.Controls.Add(Me.btnUsers)
        Me.pnlSidebar.Controls.Add(Me.btnCategories)
        Me.pnlSidebar.Controls.Add(Me.btnSettings)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(220, 750)
        Me.pnlSidebar.TabIndex = 0
        '
        'lblLogo
        '
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblLogo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblLogo.Location = New System.Drawing.Point(18, 20)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Size = New System.Drawing.Size(200, 40)
        Me.lblLogo.TabIndex = 1
        Me.lblLogo.Text = "SCHOOL LIBRARY"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblMenu
        '
        Me.lblMenu.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblMenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(207, Byte), Integer))
        Me.lblMenu.Location = New System.Drawing.Point(20, 77)
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.Size = New System.Drawing.Size(180, 25)
        Me.lblMenu.TabIndex = 2
        Me.lblMenu.Text = "MAIN MENU"
        Me.lblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDashboard.Location = New System.Drawing.Point(10, 110)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnDashboard.Size = New System.Drawing.Size(200, 40)
        Me.btnDashboard.TabIndex = 3
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnBooks
        '
        Me.btnBooks.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnBooks.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBooks.FlatAppearance.BorderSize = 0
        Me.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBooks.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBooks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnBooks.Location = New System.Drawing.Point(10, 156)
        Me.btnBooks.Name = "btnBooks"
        Me.btnBooks.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnBooks.Size = New System.Drawing.Size(200, 40)
        Me.btnBooks.TabIndex = 4
        Me.btnBooks.Text = "Books Management"
        Me.btnBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBooks.UseVisualStyleBackColor = False
        '
        'btnCopies
        '
        Me.btnCopies.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnCopies.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCopies.FlatAppearance.BorderSize = 0
        Me.btnCopies.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCopies.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnCopies.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCopies.Location = New System.Drawing.Point(10, 202)
        Me.btnCopies.Name = "btnCopies"
        Me.btnCopies.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnCopies.Size = New System.Drawing.Size(200, 40)
        Me.btnCopies.TabIndex = 5
        Me.btnCopies.Text = "Book Copies"
        Me.btnCopies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCopies.UseVisualStyleBackColor = False
        '
        'btnMembers
        '
        Me.btnMembers.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnMembers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMembers.FlatAppearance.BorderSize = 0
        Me.btnMembers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMembers.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMembers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnMembers.Location = New System.Drawing.Point(10, 248)
        Me.btnMembers.Name = "btnMembers"
        Me.btnMembers.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnMembers.Size = New System.Drawing.Size(200, 40)
        Me.btnMembers.TabIndex = 6
        Me.btnMembers.Text = "Members"
        Me.btnMembers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMembers.UseVisualStyleBackColor = False
        '
        'btnBorrow
        '
        Me.btnBorrow.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnBorrow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBorrow.FlatAppearance.BorderSize = 0
        Me.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBorrow.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBorrow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnBorrow.Location = New System.Drawing.Point(10, 294)
        Me.btnBorrow.Name = "btnBorrow"
        Me.btnBorrow.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnBorrow.Size = New System.Drawing.Size(200, 40)
        Me.btnBorrow.TabIndex = 7
        Me.btnBorrow.Text = "Borrow Books"
        Me.btnBorrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBorrow.UseVisualStyleBackColor = False
        '
        'btnReturn
        '
        Me.btnReturn.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReturn.FlatAppearance.BorderSize = 0
        Me.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReturn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnReturn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnReturn.Location = New System.Drawing.Point(10, 340)
        Me.btnReturn.Name = "btnReturn"
        Me.btnReturn.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnReturn.Size = New System.Drawing.Size(200, 40)
        Me.btnReturn.TabIndex = 8
        Me.btnReturn.Text = "Return Books"
        Me.btnReturn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReturn.UseVisualStyleBackColor = False
        '
        'btnHistory
        '
        Me.btnHistory.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHistory.FlatAppearance.BorderSize = 0
        Me.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHistory.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnHistory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnHistory.Location = New System.Drawing.Point(10, 386)
        Me.btnHistory.Name = "btnHistory"
        Me.btnHistory.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnHistory.Size = New System.Drawing.Size(200, 40)
        Me.btnHistory.TabIndex = 9
        Me.btnHistory.Text = "Borrowing History"
        Me.btnHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHistory.UseVisualStyleBackColor = False
        '
        'btnReports
        '
        Me.btnReports.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnReports.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReports.FlatAppearance.BorderSize = 0
        Me.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReports.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnReports.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnReports.Location = New System.Drawing.Point(10, 432)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnReports.Size = New System.Drawing.Size(200, 40)
        Me.btnReports.TabIndex = 10
        Me.btnReports.Text = "Reports"
        Me.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReports.UseVisualStyleBackColor = False
        '
        'btnUsers
        '
        Me.btnUsers.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUsers.FlatAppearance.BorderSize = 0
        Me.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUsers.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnUsers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUsers.Location = New System.Drawing.Point(10, 478)
        Me.btnUsers.Name = "btnUsers"
        Me.btnUsers.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnUsers.Size = New System.Drawing.Size(200, 40)
        Me.btnUsers.TabIndex = 11
        Me.btnUsers.Text = "Users Management"
        Me.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUsers.UseVisualStyleBackColor = False
        '
        'btnCategories
        '
        Me.btnCategories.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnCategories.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCategories.FlatAppearance.BorderSize = 0
        Me.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCategories.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnCategories.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCategories.Location = New System.Drawing.Point(10, 524)
        Me.btnCategories.Name = "btnCategories"
        Me.btnCategories.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnCategories.Size = New System.Drawing.Size(200, 40)
        Me.btnCategories.TabIndex = 12
        Me.btnCategories.Text = "Categories"
        Me.btnCategories.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCategories.UseVisualStyleBackColor = False
        '
        'btnSettings
        '
        Me.btnSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSettings.FlatAppearance.BorderSize = 0
        Me.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSettings.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnSettings.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSettings.Location = New System.Drawing.Point(10, 570)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnSettings.Size = New System.Drawing.Size(200, 40)
        Me.btnSettings.TabIndex = 13
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnLogout.Location = New System.Drawing.Point(15, 690)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(190, 40)
        Me.btnLogout.TabIndex = 14
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlTopbar
        '
        Me.pnlTopbar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTopbar.Controls.Add(Me.lblPageTitle)
        Me.pnlTopbar.Controls.Add(Me.lblWelcomeUser)
        Me.pnlTopbar.Controls.Add(Me.lblUserRole)
        Me.pnlTopbar.Location = New System.Drawing.Point(220, 0)
        Me.pnlTopbar.Name = "pnlTopbar"
        Me.pnlTopbar.Size = New System.Drawing.Size(980, 76)
        Me.pnlTopbar.TabIndex = 15
        '
        'lblPageTitle
        '
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblPageTitle.Location = New System.Drawing.Point(25, 15)
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Size = New System.Drawing.Size(350, 46)
        Me.lblPageTitle.TabIndex = 16
        Me.lblPageTitle.Text = "Dashboard"
        Me.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblWelcomeUser
        '
        Me.lblWelcomeUser.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblWelcomeUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblWelcomeUser.Location = New System.Drawing.Point(730, 12)
        Me.lblWelcomeUser.Name = "lblWelcomeUser"
        Me.lblWelcomeUser.Size = New System.Drawing.Size(225, 28)
        Me.lblWelcomeUser.TabIndex = 17
        Me.lblWelcomeUser.Text = "Welcome"
        Me.lblWelcomeUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblUserRole
        '
        Me.lblUserRole.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblUserRole.Location = New System.Drawing.Point(730, 40)
        Me.lblUserRole.Name = "lblUserRole"
        Me.lblUserRole.Size = New System.Drawing.Size(225, 22)
        Me.lblUserRole.TabIndex = 18
        Me.lblUserRole.Text = "User"
        Me.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblOverview
        '
        Me.lblOverview.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblOverview.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblOverview.Location = New System.Drawing.Point(245, 88)
        Me.lblOverview.Name = "lblOverview"
        Me.lblOverview.Size = New System.Drawing.Size(700, 35)
        Me.lblOverview.TabIndex = 19
        Me.lblOverview.Text = "Library Overview"
        Me.lblOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDescription
        '
        Me.lblDescription.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblDescription.Location = New System.Drawing.Point(245, 120)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(900, 25)
        Me.lblDescription.TabIndex = 20
        Me.lblDescription.Text = "Monitor your library activities and statistics."
        Me.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlTotalBooks
        '
        Me.pnlTotalBooks.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTotalBooks.Controls.Add(Me.lblTotalBooksTitle)
        Me.pnlTotalBooks.Controls.Add(Me.lblTotalBooks)
        Me.pnlTotalBooks.Location = New System.Drawing.Point(245, 153)
        Me.pnlTotalBooks.Name = "pnlTotalBooks"
        Me.pnlTotalBooks.Size = New System.Drawing.Size(174, 112)
        Me.pnlTotalBooks.TabIndex = 21
        '
        'lblTotalBooksTitle
        '
        Me.lblTotalBooksTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalBooksTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblTotalBooksTitle.Location = New System.Drawing.Point(12, 12)
        Me.lblTotalBooksTitle.Name = "lblTotalBooksTitle"
        Me.lblTotalBooksTitle.Size = New System.Drawing.Size(150, 30)
        Me.lblTotalBooksTitle.TabIndex = 22
        Me.lblTotalBooksTitle.Text = "Total Books"
        Me.lblTotalBooksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTotalBooks
        '
        Me.lblTotalBooks.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBooks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.lblTotalBooks.Location = New System.Drawing.Point(12, 43)
        Me.lblTotalBooks.Name = "lblTotalBooks"
        Me.lblTotalBooks.Size = New System.Drawing.Size(150, 58)
        Me.lblTotalBooks.TabIndex = 23
        Me.lblTotalBooks.Text = "0"
        Me.lblTotalBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlAvailable
        '
        Me.pnlAvailable.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlAvailable.Controls.Add(Me.lblAvailableTitle)
        Me.pnlAvailable.Controls.Add(Me.lblAvailable)
        Me.pnlAvailable.Location = New System.Drawing.Point(432, 153)
        Me.pnlAvailable.Name = "pnlAvailable"
        Me.pnlAvailable.Size = New System.Drawing.Size(174, 112)
        Me.pnlAvailable.TabIndex = 24
        '
        'lblAvailableTitle
        '
        Me.lblAvailableTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAvailableTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblAvailableTitle.Location = New System.Drawing.Point(12, 12)
        Me.lblAvailableTitle.Name = "lblAvailableTitle"
        Me.lblAvailableTitle.Size = New System.Drawing.Size(150, 30)
        Me.lblAvailableTitle.TabIndex = 25
        Me.lblAvailableTitle.Text = "Available Copies"
        Me.lblAvailableTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAvailable
        '
        Me.lblAvailable.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblAvailable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblAvailable.Location = New System.Drawing.Point(12, 43)
        Me.lblAvailable.Name = "lblAvailable"
        Me.lblAvailable.Size = New System.Drawing.Size(150, 58)
        Me.lblAvailable.TabIndex = 26
        Me.lblAvailable.Text = "0"
        Me.lblAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlBorrowed
        '
        Me.pnlBorrowed.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlBorrowed.Controls.Add(Me.lblBorrowedTitle)
        Me.pnlBorrowed.Controls.Add(Me.lblBorrowed)
        Me.pnlBorrowed.Location = New System.Drawing.Point(619, 153)
        Me.pnlBorrowed.Name = "pnlBorrowed"
        Me.pnlBorrowed.Size = New System.Drawing.Size(174, 112)
        Me.pnlBorrowed.TabIndex = 27
        '
        'lblBorrowedTitle
        '
        Me.lblBorrowedTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBorrowedTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblBorrowedTitle.Location = New System.Drawing.Point(12, 12)
        Me.lblBorrowedTitle.Name = "lblBorrowedTitle"
        Me.lblBorrowedTitle.Size = New System.Drawing.Size(150, 30)
        Me.lblBorrowedTitle.TabIndex = 28
        Me.lblBorrowedTitle.Text = "Borrowed Copies"
        Me.lblBorrowedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBorrowed
        '
        Me.lblBorrowed.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblBorrowed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBorrowed.Location = New System.Drawing.Point(12, 43)
        Me.lblBorrowed.Name = "lblBorrowed"
        Me.lblBorrowed.Size = New System.Drawing.Size(150, 58)
        Me.lblBorrowed.TabIndex = 29
        Me.lblBorrowed.Text = "0"
        Me.lblBorrowed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlMembers
        '
        Me.pnlMembers.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlMembers.Controls.Add(Me.lblMembersTitle)
        Me.pnlMembers.Controls.Add(Me.lblMembers)
        Me.pnlMembers.Location = New System.Drawing.Point(806, 153)
        Me.pnlMembers.Name = "pnlMembers"
        Me.pnlMembers.Size = New System.Drawing.Size(174, 112)
        Me.pnlMembers.TabIndex = 30
        '
        'lblMembersTitle
        '
        Me.lblMembersTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMembersTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblMembersTitle.Location = New System.Drawing.Point(12, 12)
        Me.lblMembersTitle.Name = "lblMembersTitle"
        Me.lblMembersTitle.Size = New System.Drawing.Size(150, 30)
        Me.lblMembersTitle.TabIndex = 31
        Me.lblMembersTitle.Text = "Total Members"
        Me.lblMembersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblMembers
        '
        Me.lblMembers.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblMembers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(197, Byte), Integer))
        Me.lblMembers.Location = New System.Drawing.Point(12, 43)
        Me.lblMembers.Name = "lblMembers"
        Me.lblMembers.Size = New System.Drawing.Size(150, 58)
        Me.lblMembers.TabIndex = 32
        Me.lblMembers.Text = "0"
        Me.lblMembers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlOverdue
        '
        Me.pnlOverdue.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlOverdue.Controls.Add(Me.lblOverdueTitle)
        Me.pnlOverdue.Controls.Add(Me.lblOverdue)
        Me.pnlOverdue.Location = New System.Drawing.Point(993, 153)
        Me.pnlOverdue.Name = "pnlOverdue"
        Me.pnlOverdue.Size = New System.Drawing.Size(174, 112)
        Me.pnlOverdue.TabIndex = 33
        '
        'lblOverdueTitle
        '
        Me.lblOverdueTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblOverdueTitle.Location = New System.Drawing.Point(12, 12)
        Me.lblOverdueTitle.Name = "lblOverdueTitle"
        Me.lblOverdueTitle.Size = New System.Drawing.Size(150, 30)
        Me.lblOverdueTitle.TabIndex = 34
        Me.lblOverdueTitle.Text = "Overdue Loans"
        Me.lblOverdueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblOverdue
        '
        Me.lblOverdue.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblOverdue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblOverdue.Location = New System.Drawing.Point(12, 43)
        Me.lblOverdue.Name = "lblOverdue"
        Me.lblOverdue.Size = New System.Drawing.Size(150, 58)
        Me.lblOverdue.TabIndex = 35
        Me.lblOverdue.Text = "0"
        Me.lblOverdue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlQuickActions
        '
        Me.pnlQuickActions.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlQuickActions.Controls.Add(Me.lblQuickActions)
        Me.pnlQuickActions.Controls.Add(Me.btnQuickAddBook)
        Me.pnlQuickActions.Controls.Add(Me.btnQuickAddMember)
        Me.pnlQuickActions.Controls.Add(Me.btnQuickBorrow)
        Me.pnlQuickActions.Controls.Add(Me.btnQuickReturn)
        Me.pnlQuickActions.Location = New System.Drawing.Point(245, 287)
        Me.pnlQuickActions.Name = "pnlQuickActions"
        Me.pnlQuickActions.Size = New System.Drawing.Size(930, 104)
        Me.pnlQuickActions.TabIndex = 36
        '
        'lblQuickActions
        '
        Me.lblQuickActions.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblQuickActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblQuickActions.Location = New System.Drawing.Point(18, 8)
        Me.lblQuickActions.Name = "lblQuickActions"
        Me.lblQuickActions.Size = New System.Drawing.Size(400, 30)
        Me.lblQuickActions.TabIndex = 37
        Me.lblQuickActions.Text = "Quick Actions"
        Me.lblQuickActions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnQuickAddBook
        '
        Me.btnQuickAddBook.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnQuickAddBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQuickAddBook.FlatAppearance.BorderSize = 0
        Me.btnQuickAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnQuickAddBook.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnQuickAddBook.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnQuickAddBook.Location = New System.Drawing.Point(18, 44)
        Me.btnQuickAddBook.Name = "btnQuickAddBook"
        Me.btnQuickAddBook.Size = New System.Drawing.Size(210, 42)
        Me.btnQuickAddBook.TabIndex = 38
        Me.btnQuickAddBook.Text = "+ Add Book"
        Me.btnQuickAddBook.UseVisualStyleBackColor = False
        '
        'btnQuickAddMember
        '
        Me.btnQuickAddMember.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnQuickAddMember.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQuickAddMember.FlatAppearance.BorderSize = 0
        Me.btnQuickAddMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnQuickAddMember.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnQuickAddMember.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnQuickAddMember.Location = New System.Drawing.Point(243, 44)
        Me.btnQuickAddMember.Name = "btnQuickAddMember"
        Me.btnQuickAddMember.Size = New System.Drawing.Size(210, 42)
        Me.btnQuickAddMember.TabIndex = 39
        Me.btnQuickAddMember.Text = "+ Add Member"
        Me.btnQuickAddMember.UseVisualStyleBackColor = False
        '
        'btnQuickBorrow
        '
        Me.btnQuickBorrow.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnQuickBorrow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQuickBorrow.FlatAppearance.BorderSize = 0
        Me.btnQuickBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnQuickBorrow.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnQuickBorrow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnQuickBorrow.Location = New System.Drawing.Point(468, 44)
        Me.btnQuickBorrow.Name = "btnQuickBorrow"
        Me.btnQuickBorrow.Size = New System.Drawing.Size(210, 42)
        Me.btnQuickBorrow.TabIndex = 40
        Me.btnQuickBorrow.Text = "Borrow Book"
        Me.btnQuickBorrow.UseVisualStyleBackColor = False
        '
        'btnQuickReturn
        '
        Me.btnQuickReturn.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnQuickReturn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQuickReturn.FlatAppearance.BorderSize = 0
        Me.btnQuickReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnQuickReturn.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnQuickReturn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnQuickReturn.Location = New System.Drawing.Point(693, 44)
        Me.btnQuickReturn.Name = "btnQuickReturn"
        Me.btnQuickReturn.Size = New System.Drawing.Size(210, 42)
        Me.btnQuickReturn.TabIndex = 41
        Me.btnQuickReturn.Text = "Return Book"
        Me.btnQuickReturn.UseVisualStyleBackColor = False
        '
        'pnlRecentBorrowings
        '
        Me.pnlRecentBorrowings.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRecentBorrowings.Controls.Add(Me.lblRecentTitle)
        Me.pnlRecentBorrowings.Controls.Add(Me.btnViewAll)
        Me.pnlRecentBorrowings.Controls.Add(Me.dgvRecentBorrowings)
        Me.pnlRecentBorrowings.Location = New System.Drawing.Point(245, 410)
        Me.pnlRecentBorrowings.Name = "pnlRecentBorrowings"
        Me.pnlRecentBorrowings.Size = New System.Drawing.Size(930, 305)
        Me.pnlRecentBorrowings.TabIndex = 42
        '
        'lblRecentTitle
        '
        Me.lblRecentTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblRecentTitle.Location = New System.Drawing.Point(18, 10)
        Me.lblRecentTitle.Name = "lblRecentTitle"
        Me.lblRecentTitle.Size = New System.Drawing.Size(500, 35)
        Me.lblRecentTitle.TabIndex = 43
        Me.lblRecentTitle.Text = "Recent Borrowings"
        Me.lblRecentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnViewAll
        '
        Me.btnViewAll.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnViewAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnViewAll.FlatAppearance.BorderSize = 0
        Me.btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnViewAll.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnViewAll.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnViewAll.Location = New System.Drawing.Point(790, 10)
        Me.btnViewAll.Name = "btnViewAll"
        Me.btnViewAll.Size = New System.Drawing.Size(122, 35)
        Me.btnViewAll.TabIndex = 44
        Me.btnViewAll.Text = "View All"
        Me.btnViewAll.UseVisualStyleBackColor = False
        '
        'dgvRecentBorrowings
        '
        Me.dgvRecentBorrowings.AllowUserToAddRows = False
        Me.dgvRecentBorrowings.AllowUserToDeleteRows = False
        Me.dgvRecentBorrowings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRecentBorrowings.BackgroundColor = System.Drawing.Color.White
        Me.dgvRecentBorrowings.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRecentBorrowings.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvRecentBorrowings.ColumnHeadersHeight = 36
        Me.dgvRecentBorrowings.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colBorrowingID, Me.colMemberName, Me.colBookTitle, Me.colBorrowDate, Me.colDueDate, Me.colStatus})
        Me.dgvRecentBorrowings.EnableHeadersVisualStyles = False
        Me.dgvRecentBorrowings.Location = New System.Drawing.Point(18, 50)
        Me.dgvRecentBorrowings.MultiSelect = False
        Me.dgvRecentBorrowings.Name = "dgvRecentBorrowings"
        Me.dgvRecentBorrowings.ReadOnly = True
        Me.dgvRecentBorrowings.RowHeadersVisible = False
        Me.dgvRecentBorrowings.RowTemplate.Height = 32
        Me.dgvRecentBorrowings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRecentBorrowings.Size = New System.Drawing.Size(894, 236)
        Me.dgvRecentBorrowings.TabIndex = 45
        '
        'colBorrowingID
        '
        Me.colBorrowingID.FillWeight = 45.0!
        Me.colBorrowingID.HeaderText = "ID"
        Me.colBorrowingID.Name = "colBorrowingID"
        Me.colBorrowingID.ReadOnly = True
        '
        'colMemberName
        '
        Me.colMemberName.FillWeight = 150.0!
        Me.colMemberName.HeaderText = "Member Name"
        Me.colMemberName.Name = "colMemberName"
        Me.colMemberName.ReadOnly = True
        '
        'colBookTitle
        '
        Me.colBookTitle.FillWeight = 200.0!
        Me.colBookTitle.HeaderText = "Book Title"
        Me.colBookTitle.Name = "colBookTitle"
        Me.colBookTitle.ReadOnly = True
        '
        'colBorrowDate
        '
        Me.colBorrowDate.HeaderText = "Borrow Date"
        Me.colBorrowDate.Name = "colBorrowDate"
        Me.colBorrowDate.ReadOnly = True
        '
        'colDueDate
        '
        Me.colDueDate.HeaderText = "Due Date"
        Me.colDueDate.Name = "colDueDate"
        Me.colDueDate.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.FillWeight = 85.0!
        Me.colStatus.HeaderText = "Status"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'lblFooter
        '
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblFooter.Location = New System.Drawing.Point(245, 720)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.Size = New System.Drawing.Size(930, 24)
        Me.lblFooter.TabIndex = 46
        Me.lblFooter.Text = "School Library Management System"
        Me.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dashboard
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 750)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.pnlTopbar)
        Me.Controls.Add(Me.lblOverview)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.pnlTotalBooks)
        Me.Controls.Add(Me.pnlAvailable)
        Me.Controls.Add(Me.pnlBorrowed)
        Me.Controls.Add(Me.pnlMembers)
        Me.Controls.Add(Me.pnlOverdue)
        Me.Controls.Add(Me.pnlQuickActions)
        Me.Controls.Add(Me.pnlRecentBorrowings)
        Me.Controls.Add(Me.lblFooter)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "School Library - Dashboard"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlTopbar.ResumeLayout(False)
        Me.pnlTotalBooks.ResumeLayout(False)
        Me.pnlAvailable.ResumeLayout(False)
        Me.pnlBorrowed.ResumeLayout(False)
        Me.pnlMembers.ResumeLayout(False)
        Me.pnlOverdue.ResumeLayout(False)
        Me.pnlQuickActions.ResumeLayout(False)
        Me.pnlRecentBorrowings.ResumeLayout(False)
        CType(Me.dgvRecentBorrowings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents lblLogo As System.Windows.Forms.Label
    Friend WithEvents lblMenu As System.Windows.Forms.Label
    Friend WithEvents btnDashboard As System.Windows.Forms.Button
    Friend WithEvents btnBooks As System.Windows.Forms.Button
    Friend WithEvents btnCopies As System.Windows.Forms.Button
    Friend WithEvents btnMembers As System.Windows.Forms.Button
    Friend WithEvents btnBorrow As System.Windows.Forms.Button
    Friend WithEvents btnReturn As System.Windows.Forms.Button
    Friend WithEvents btnHistory As System.Windows.Forms.Button
    Friend WithEvents btnReports As System.Windows.Forms.Button
    Friend WithEvents btnUsers As System.Windows.Forms.Button
    Friend WithEvents btnCategories As System.Windows.Forms.Button
    Friend WithEvents btnSettings As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents pnlTopbar As System.Windows.Forms.Panel
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents lblWelcomeUser As System.Windows.Forms.Label
    Friend WithEvents lblUserRole As System.Windows.Forms.Label
    Friend WithEvents lblOverview As System.Windows.Forms.Label
    Friend WithEvents lblDescription As System.Windows.Forms.Label
    Friend WithEvents pnlTotalBooks As System.Windows.Forms.Panel
    Friend WithEvents lblTotalBooksTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalBooks As System.Windows.Forms.Label
    Friend WithEvents pnlAvailable As System.Windows.Forms.Panel
    Friend WithEvents lblAvailableTitle As System.Windows.Forms.Label
    Friend WithEvents lblAvailable As System.Windows.Forms.Label
    Friend WithEvents pnlBorrowed As System.Windows.Forms.Panel
    Friend WithEvents lblBorrowedTitle As System.Windows.Forms.Label
    Friend WithEvents lblBorrowed As System.Windows.Forms.Label
    Friend WithEvents pnlMembers As System.Windows.Forms.Panel
    Friend WithEvents lblMembersTitle As System.Windows.Forms.Label
    Friend WithEvents lblMembers As System.Windows.Forms.Label
    Friend WithEvents pnlOverdue As System.Windows.Forms.Panel
    Friend WithEvents lblOverdueTitle As System.Windows.Forms.Label
    Friend WithEvents lblOverdue As System.Windows.Forms.Label
    Friend WithEvents pnlQuickActions As System.Windows.Forms.Panel
    Friend WithEvents lblQuickActions As System.Windows.Forms.Label
    Friend WithEvents btnQuickAddBook As System.Windows.Forms.Button
    Friend WithEvents btnQuickAddMember As System.Windows.Forms.Button
    Friend WithEvents btnQuickBorrow As System.Windows.Forms.Button
    Friend WithEvents btnQuickReturn As System.Windows.Forms.Button
    Friend WithEvents pnlRecentBorrowings As System.Windows.Forms.Panel
    Friend WithEvents lblRecentTitle As System.Windows.Forms.Label
    Friend WithEvents btnViewAll As System.Windows.Forms.Button
    Friend WithEvents dgvRecentBorrowings As System.Windows.Forms.DataGridView
    Friend WithEvents lblFooter As System.Windows.Forms.Label
    Friend WithEvents colBorrowingID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMemberName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colBookTitle As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colBorrowDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDueDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
