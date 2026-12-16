<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class bookcopies
    Inherits System.Windows.Forms.Form
    Private components As System.ComponentModel.IContainer
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.pnlBook = New System.Windows.Forms.Panel()
        Me.lblSelectBook = New System.Windows.Forms.Label()
        Me.cmbBooks = New System.Windows.Forms.ComboBox()
        Me.pnlTotalCopies = New System.Windows.Forms.Panel()
        Me.lblTotalCopiesTitle = New System.Windows.Forms.Label()
        Me.lblTotalCopies = New System.Windows.Forms.Label()
        Me.pnlAvailable = New System.Windows.Forms.Panel()
        Me.lblAvailableTitle = New System.Windows.Forms.Label()
        Me.lblAvailable = New System.Windows.Forms.Label()
        Me.pnlBorrowed = New System.Windows.Forms.Panel()
        Me.lblBorrowedTitle = New System.Windows.Forms.Label()
        Me.lblBorrowed = New System.Windows.Forms.Label()
        Me.pnlInformation = New System.Windows.Forms.Panel()
        Me.lblInformation = New System.Windows.Forms.Label()
        Me.lblCopyID = New System.Windows.Forms.Label()
        Me.txtCopyID = New System.Windows.Forms.TextBox()
        Me.lblCopyNumber = New System.Windows.Forms.Label()
        Me.txtCopyNumber = New System.Windows.Forms.TextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.lblQuantity = New System.Windows.Forms.Label()
        Me.nudQuantity = New System.Windows.Forms.NumericUpDown()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.pnlList = New System.Windows.Forms.Panel()
        Me.lblList = New System.Windows.Forms.Label()
        Me.cmbFilter = New System.Windows.Forms.ComboBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.dgvCopies = New System.Windows.Forms.DataGridView()
        Me.colCopyID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBookTitle = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCopyNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblTotalRecords = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBook.SuspendLayout()
        Me.pnlTotalCopies.SuspendLayout()
        Me.pnlAvailable.SuspendLayout()
        Me.pnlBorrowed.SuspendLayout()
        Me.pnlInformation.SuspendLayout()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlList.SuspendLayout()
        CType(Me.dgvCopies, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblPageTitle)
        Me.pnlHeader.Controls.Add(Me.btnBack)
        Me.pnlHeader.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1200, 76)
        Me.pnlHeader.TabIndex = 0
        '
        'lblPageTitle
        '
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold)
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblPageTitle.Location = New System.Drawing.Point(30, 18)
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Size = New System.Drawing.Size(800, 45)
        Me.lblPageTitle.TabIndex = 0
        Me.lblPageTitle.Text = "Book Copies Management"
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBack.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnBack.Location = New System.Drawing.Point(990, 19)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(180, 38)
        Me.btnBack.TabIndex = 1
        Me.btnBack.Text = "Back"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'pnlBook
        '
        Me.pnlBook.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlBook.Controls.Add(Me.lblSelectBook)
        Me.pnlBook.Controls.Add(Me.cmbBooks)
        Me.pnlBook.Controls.Add(Me.pnlTotalCopies)
        Me.pnlBook.Controls.Add(Me.pnlAvailable)
        Me.pnlBook.Controls.Add(Me.pnlBorrowed)
        Me.pnlBook.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlBook.Location = New System.Drawing.Point(25, 100)
        Me.pnlBook.Name = "pnlBook"
        Me.pnlBook.Size = New System.Drawing.Size(1150, 100)
        Me.pnlBook.TabIndex = 1
        '
        'lblSelectBook
        '
        Me.lblSelectBook.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelectBook.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblSelectBook.Location = New System.Drawing.Point(20, 12)
        Me.lblSelectBook.Name = "lblSelectBook"
        Me.lblSelectBook.Size = New System.Drawing.Size(420, 30)
        Me.lblSelectBook.TabIndex = 0
        Me.lblSelectBook.Text = "Select Book"
        '
        'cmbBooks
        '
        Me.cmbBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBooks.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbBooks.Location = New System.Drawing.Point(20, 44)
        Me.cmbBooks.Name = "cmbBooks"
        Me.cmbBooks.Size = New System.Drawing.Size(420, 31)
        Me.cmbBooks.TabIndex = 1
        '
        'pnlTotalCopies
        '
        Me.pnlTotalCopies.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.pnlTotalCopies.Controls.Add(Me.lblTotalCopiesTitle)
        Me.pnlTotalCopies.Controls.Add(Me.lblTotalCopies)
        Me.pnlTotalCopies.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlTotalCopies.Location = New System.Drawing.Point(475, 16)
        Me.pnlTotalCopies.Name = "pnlTotalCopies"
        Me.pnlTotalCopies.Size = New System.Drawing.Size(205, 68)
        Me.pnlTotalCopies.TabIndex = 2
        '
        'lblTotalCopiesTitle
        '
        Me.lblTotalCopiesTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalCopiesTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblTotalCopiesTitle.Location = New System.Drawing.Point(12, 5)
        Me.lblTotalCopiesTitle.Name = "lblTotalCopiesTitle"
        Me.lblTotalCopiesTitle.Size = New System.Drawing.Size(180, 23)
        Me.lblTotalCopiesTitle.TabIndex = 0
        Me.lblTotalCopiesTitle.Text = "Total Copies"
        '
        'lblTotalCopies
        '
        Me.lblTotalCopies.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalCopies.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.lblTotalCopies.Location = New System.Drawing.Point(12, 28)
        Me.lblTotalCopies.Name = "lblTotalCopies"
        Me.lblTotalCopies.Size = New System.Drawing.Size(180, 37)
        Me.lblTotalCopies.TabIndex = 1
        Me.lblTotalCopies.Text = "0"
        '
        'pnlAvailable
        '
        Me.pnlAvailable.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.pnlAvailable.Controls.Add(Me.lblAvailableTitle)
        Me.pnlAvailable.Controls.Add(Me.lblAvailable)
        Me.pnlAvailable.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlAvailable.Location = New System.Drawing.Point(695, 16)
        Me.pnlAvailable.Name = "pnlAvailable"
        Me.pnlAvailable.Size = New System.Drawing.Size(205, 68)
        Me.pnlAvailable.TabIndex = 3
        '
        'lblAvailableTitle
        '
        Me.lblAvailableTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAvailableTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblAvailableTitle.Location = New System.Drawing.Point(12, 5)
        Me.lblAvailableTitle.Name = "lblAvailableTitle"
        Me.lblAvailableTitle.Size = New System.Drawing.Size(180, 23)
        Me.lblAvailableTitle.TabIndex = 0
        Me.lblAvailableTitle.Text = "Available"
        '
        'lblAvailable
        '
        Me.lblAvailable.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblAvailable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblAvailable.Location = New System.Drawing.Point(12, 28)
        Me.lblAvailable.Name = "lblAvailable"
        Me.lblAvailable.Size = New System.Drawing.Size(180, 37)
        Me.lblAvailable.TabIndex = 1
        Me.lblAvailable.Text = "0"
        '
        'pnlBorrowed
        '
        Me.pnlBorrowed.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.pnlBorrowed.Controls.Add(Me.lblBorrowedTitle)
        Me.pnlBorrowed.Controls.Add(Me.lblBorrowed)
        Me.pnlBorrowed.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlBorrowed.Location = New System.Drawing.Point(915, 16)
        Me.pnlBorrowed.Name = "pnlBorrowed"
        Me.pnlBorrowed.Size = New System.Drawing.Size(205, 68)
        Me.pnlBorrowed.TabIndex = 4
        '
        'lblBorrowedTitle
        '
        Me.lblBorrowedTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBorrowedTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblBorrowedTitle.Location = New System.Drawing.Point(12, 5)
        Me.lblBorrowedTitle.Name = "lblBorrowedTitle"
        Me.lblBorrowedTitle.Size = New System.Drawing.Size(180, 23)
        Me.lblBorrowedTitle.TabIndex = 0
        Me.lblBorrowedTitle.Text = "Borrowed"
        '
        'lblBorrowed
        '
        Me.lblBorrowed.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblBorrowed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblBorrowed.Location = New System.Drawing.Point(12, 28)
        Me.lblBorrowed.Name = "lblBorrowed"
        Me.lblBorrowed.Size = New System.Drawing.Size(180, 37)
        Me.lblBorrowed.TabIndex = 1
        Me.lblBorrowed.Text = "0"
        '
        'pnlInformation
        '
        Me.pnlInformation.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlInformation.Controls.Add(Me.lblInformation)
        Me.pnlInformation.Controls.Add(Me.lblCopyID)
        Me.pnlInformation.Controls.Add(Me.txtCopyID)
        Me.pnlInformation.Controls.Add(Me.lblCopyNumber)
        Me.pnlInformation.Controls.Add(Me.txtCopyNumber)
        Me.pnlInformation.Controls.Add(Me.lblStatus)
        Me.pnlInformation.Controls.Add(Me.cmbStatus)
        Me.pnlInformation.Controls.Add(Me.lblQuantity)
        Me.pnlInformation.Controls.Add(Me.nudQuantity)
        Me.pnlInformation.Controls.Add(Me.btnAdd)
        Me.pnlInformation.Controls.Add(Me.btnUpdate)
        Me.pnlInformation.Controls.Add(Me.btnDelete)
        Me.pnlInformation.Controls.Add(Me.btnClear)
        Me.pnlInformation.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlInformation.Location = New System.Drawing.Point(25, 220)
        Me.pnlInformation.Name = "pnlInformation"
        Me.pnlInformation.Size = New System.Drawing.Size(350, 500)
        Me.pnlInformation.TabIndex = 2
        '
        'lblInformation
        '
        Me.lblInformation.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblInformation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblInformation.Location = New System.Drawing.Point(20, 12)
        Me.lblInformation.Name = "lblInformation"
        Me.lblInformation.Size = New System.Drawing.Size(310, 40)
        Me.lblInformation.TabIndex = 0
        Me.lblInformation.Text = "Copy Information"
        '
        'lblCopyID
        '
        Me.lblCopyID.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblCopyID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblCopyID.Location = New System.Drawing.Point(20, 65)
        Me.lblCopyID.Name = "lblCopyID"
        Me.lblCopyID.Size = New System.Drawing.Size(310, 24)
        Me.lblCopyID.TabIndex = 1
        Me.lblCopyID.Text = "Copy ID"
        '
        'txtCopyID
        '
        Me.txtCopyID.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.txtCopyID.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtCopyID.Location = New System.Drawing.Point(20, 90)
        Me.txtCopyID.Name = "txtCopyID"
        Me.txtCopyID.ReadOnly = True
        Me.txtCopyID.Size = New System.Drawing.Size(310, 34)
        Me.txtCopyID.TabIndex = 2
        '
        'lblCopyNumber
        '
        Me.lblCopyNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblCopyNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblCopyNumber.Location = New System.Drawing.Point(20, 142)
        Me.lblCopyNumber.Name = "lblCopyNumber"
        Me.lblCopyNumber.Size = New System.Drawing.Size(310, 24)
        Me.lblCopyNumber.TabIndex = 3
        Me.lblCopyNumber.Text = "Copy Number"
        '
        'txtCopyNumber
        '
        Me.txtCopyNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.txtCopyNumber.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtCopyNumber.Location = New System.Drawing.Point(20, 167)
        Me.txtCopyNumber.Name = "txtCopyNumber"
        Me.txtCopyNumber.Size = New System.Drawing.Size(310, 34)
        Me.txtCopyNumber.TabIndex = 4
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(20, 219)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(310, 24)
        Me.lblStatus.TabIndex = 5
        Me.lblStatus.Text = "Status"
        '
        'cmbStatus
        '
        Me.cmbStatus.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.cmbStatus.Items.AddRange(New Object() {"Available", "Borrowed"})
        Me.cmbStatus.Location = New System.Drawing.Point(20, 244)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(310, 36)
        Me.cmbStatus.TabIndex = 6
        '
        'lblQuantity
        '
        Me.lblQuantity.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblQuantity.Location = New System.Drawing.Point(20, 296)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.Size = New System.Drawing.Size(310, 24)
        Me.lblQuantity.TabIndex = 7
        Me.lblQuantity.Text = "Number of Copies to Add"
        '
        'nudQuantity
        '
        Me.nudQuantity.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.nudQuantity.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.nudQuantity.Location = New System.Drawing.Point(20, 321)
        Me.nudQuantity.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.nudQuantity.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudQuantity.Name = "nudQuantity"
        Me.nudQuantity.Size = New System.Drawing.Size(310, 34)
        Me.nudQuantity.TabIndex = 8
        Me.nudQuantity.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnAdd.Location = New System.Drawing.Point(20, 400)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(150, 36)
        Me.btnAdd.TabIndex = 9
        Me.btnAdd.Text = "Add Copies"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnUpdate.FlatAppearance.BorderSize = 0
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdate.Location = New System.Drawing.Point(180, 400)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 36)
        Me.btnUpdate.TabIndex = 10
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnDelete.FlatAppearance.BorderSize = 0
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDelete.Location = New System.Drawing.Point(20, 443)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 36)
        Me.btnDelete.TabIndex = 11
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnClear.Location = New System.Drawing.Point(180, 443)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(150, 36)
        Me.btnClear.TabIndex = 12
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'pnlList
        '
        Me.pnlList.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlList.Controls.Add(Me.lblList)
        Me.pnlList.Controls.Add(Me.cmbFilter)
        Me.pnlList.Controls.Add(Me.txtSearch)
        Me.pnlList.Controls.Add(Me.btnSearch)
        Me.pnlList.Controls.Add(Me.dgvCopies)
        Me.pnlList.Controls.Add(Me.lblTotalRecords)
        Me.pnlList.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlList.Location = New System.Drawing.Point(395, 220)
        Me.pnlList.Name = "pnlList"
        Me.pnlList.Size = New System.Drawing.Size(780, 500)
        Me.pnlList.TabIndex = 3
        '
        'lblList
        '
        Me.lblList.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblList.Location = New System.Drawing.Point(20, 12)
        Me.lblList.Name = "lblList"
        Me.lblList.Size = New System.Drawing.Size(740, 40)
        Me.lblList.TabIndex = 0
        Me.lblList.Text = "Book Copies List"
        '
        'cmbFilter
        '
        Me.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilter.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbFilter.Items.AddRange(New Object() {"All Statuses", "Available", "Borrowed"})
        Me.cmbFilter.Location = New System.Drawing.Point(20, 54)
        Me.cmbFilter.Name = "cmbFilter"
        Me.cmbFilter.Size = New System.Drawing.Size(190, 31)
        Me.cmbFilter.TabIndex = 1
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtSearch.Location = New System.Drawing.Point(220, 54)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(420, 34)
        Me.txtSearch.TabIndex = 2
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSearch.Location = New System.Drawing.Point(650, 54)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(110, 34)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'dgvCopies
        '
        Me.dgvCopies.AllowUserToAddRows = False
        Me.dgvCopies.AllowUserToDeleteRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.dgvCopies.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvCopies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCopies.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvCopies.ColumnHeadersHeight = 36
        Me.dgvCopies.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCopyID, Me.colBookTitle, Me.colCopyNumber, Me.colStatus})
        Me.dgvCopies.EnableHeadersVisualStyles = False
        Me.dgvCopies.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dgvCopies.Location = New System.Drawing.Point(20, 110)
        Me.dgvCopies.MultiSelect = False
        Me.dgvCopies.Name = "dgvCopies"
        Me.dgvCopies.ReadOnly = True
        Me.dgvCopies.RowHeadersVisible = False
        Me.dgvCopies.RowTemplate.Height = 32
        Me.dgvCopies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCopies.Size = New System.Drawing.Size(740, 325)
        Me.dgvCopies.TabIndex = 4
        '
        'colCopyID
        '
        Me.colCopyID.FillWeight = 65.0!
        Me.colCopyID.HeaderText = "Copy ID"
        Me.colCopyID.Name = "colCopyID"
        Me.colCopyID.ReadOnly = True
        '
        'colBookTitle
        '
        Me.colBookTitle.FillWeight = 150.0!
        Me.colBookTitle.HeaderText = "Book Title"
        Me.colBookTitle.Name = "colBookTitle"
        Me.colBookTitle.ReadOnly = True
        '
        'colCopyNumber
        '
        Me.colCopyNumber.HeaderText = "Copy Number"
        Me.colCopyNumber.Name = "colCopyNumber"
        Me.colCopyNumber.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.FillWeight = 90.0!
        Me.colStatus.HeaderText = "Status"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'lblTotalRecords
        '
        Me.lblTotalRecords.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalRecords.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblTotalRecords.Location = New System.Drawing.Point(20, 450)
        Me.lblTotalRecords.Name = "lblTotalRecords"
        Me.lblTotalRecords.Size = New System.Drawing.Size(740, 30)
        Me.lblTotalRecords.TabIndex = 5
        Me.lblTotalRecords.Text = "Total Records: 0"
        '
        'bookcopies
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 750)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlBook)
        Me.Controls.Add(Me.pnlInformation)
        Me.Controls.Add(Me.pnlList)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "bookcopies"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "School Library - Book Copies"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlBook.ResumeLayout(False)
        Me.pnlTotalCopies.ResumeLayout(False)
        Me.pnlAvailable.ResumeLayout(False)
        Me.pnlBorrowed.ResumeLayout(False)
        Me.pnlInformation.ResumeLayout(False)
        Me.pnlInformation.PerformLayout()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlList.ResumeLayout(False)
        Me.pnlList.PerformLayout()
        CType(Me.dgvCopies, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents pnlBook As System.Windows.Forms.Panel
    Friend WithEvents lblSelectBook As System.Windows.Forms.Label
    Friend WithEvents cmbBooks As System.Windows.Forms.ComboBox
    Friend WithEvents pnlTotalCopies As System.Windows.Forms.Panel
    Friend WithEvents lblTotalCopiesTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalCopies As System.Windows.Forms.Label
    Friend WithEvents pnlAvailable As System.Windows.Forms.Panel
    Friend WithEvents lblAvailableTitle As System.Windows.Forms.Label
    Friend WithEvents lblAvailable As System.Windows.Forms.Label
    Friend WithEvents pnlBorrowed As System.Windows.Forms.Panel
    Friend WithEvents lblBorrowedTitle As System.Windows.Forms.Label
    Friend WithEvents lblBorrowed As System.Windows.Forms.Label
    Friend WithEvents pnlInformation As System.Windows.Forms.Panel
    Friend WithEvents lblInformation As System.Windows.Forms.Label
    Friend WithEvents lblCopyID As System.Windows.Forms.Label
    Friend WithEvents txtCopyID As System.Windows.Forms.TextBox
    Friend WithEvents lblCopyNumber As System.Windows.Forms.Label
    Friend WithEvents txtCopyNumber As System.Windows.Forms.TextBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblQuantity As System.Windows.Forms.Label
    Friend WithEvents nudQuantity As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents pnlList As System.Windows.Forms.Panel
    Friend WithEvents lblList As System.Windows.Forms.Label
    Friend WithEvents cmbFilter As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgvCopies As System.Windows.Forms.DataGridView
    Friend WithEvents colCopyID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colBookTitle As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCopyNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lblTotalRecords As System.Windows.Forms.Label
End Class
