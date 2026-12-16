<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class books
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.pnlBookInfo = New System.Windows.Forms.Panel()
        Me.lblBookInfo = New System.Windows.Forms.Label()
        Me.lblBookID = New System.Windows.Forms.Label()
        Me.txtBookID = New System.Windows.Forms.TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.lblAuthor = New System.Windows.Forms.Label()
        Me.txtAuthor = New System.Windows.Forms.TextBox()
        Me.lblClassification = New System.Windows.Forms.Label()
        Me.txtClassification = New System.Windows.Forms.TextBox()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.txtCategory = New System.Windows.Forms.TextBox()
        Me.lblPublisher = New System.Windows.Forms.Label()
        Me.txtPublisher = New System.Windows.Forms.TextBox()
        Me.lblPublicationYear = New System.Windows.Forms.Label()
        Me.txtPublicationYear = New System.Windows.Forms.TextBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.pnlBooksList = New System.Windows.Forms.Panel()
        Me.lblBooksList = New System.Windows.Forms.Label()
        Me.cmbSearchBy = New System.Windows.Forms.ComboBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnShowAll = New System.Windows.Forms.Button()
        Me.dgvBooks = New System.Windows.Forms.DataGridView()
        Me.lblTotalRecords = New System.Windows.Forms.Label()
        Me.btnManageCopies = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBookInfo.SuspendLayout()
        Me.pnlBooksList.SuspendLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblPageTitle.Size = New System.Drawing.Size(700, 45)
        Me.lblPageTitle.TabIndex = 0
        Me.lblPageTitle.Text = "Books Management"
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBack.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnBack.Location = New System.Drawing.Point(990, 19)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(180, 38)
        Me.btnBack.TabIndex = 1
        Me.btnBack.Text = "Back to Dashboard"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'pnlBookInfo
        '
        Me.pnlBookInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlBookInfo.Controls.Add(Me.lblBookInfo)
        Me.pnlBookInfo.Controls.Add(Me.lblBookID)
        Me.pnlBookInfo.Controls.Add(Me.txtBookID)
        Me.pnlBookInfo.Controls.Add(Me.lblTitle)
        Me.pnlBookInfo.Controls.Add(Me.txtTitle)
        Me.pnlBookInfo.Controls.Add(Me.lblAuthor)
        Me.pnlBookInfo.Controls.Add(Me.txtAuthor)
        Me.pnlBookInfo.Controls.Add(Me.lblClassification)
        Me.pnlBookInfo.Controls.Add(Me.txtClassification)
        Me.pnlBookInfo.Controls.Add(Me.lblCategory)
        Me.pnlBookInfo.Controls.Add(Me.txtCategory)
        Me.pnlBookInfo.Controls.Add(Me.lblPublisher)
        Me.pnlBookInfo.Controls.Add(Me.txtPublisher)
        Me.pnlBookInfo.Controls.Add(Me.lblPublicationYear)
        Me.pnlBookInfo.Controls.Add(Me.txtPublicationYear)
        Me.pnlBookInfo.Controls.Add(Me.btnAdd)
        Me.pnlBookInfo.Controls.Add(Me.btnUpdate)
        Me.pnlBookInfo.Controls.Add(Me.btnDelete)
        Me.pnlBookInfo.Controls.Add(Me.btnClear)
        Me.pnlBookInfo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlBookInfo.Location = New System.Drawing.Point(25, 100)
        Me.pnlBookInfo.Name = "pnlBookInfo"
        Me.pnlBookInfo.Size = New System.Drawing.Size(350, 620)
        Me.pnlBookInfo.TabIndex = 1
        '
        'lblBookInfo
        '
        Me.lblBookInfo.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBookInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblBookInfo.Location = New System.Drawing.Point(20, 12)
        Me.lblBookInfo.Name = "lblBookInfo"
        Me.lblBookInfo.Size = New System.Drawing.Size(310, 35)
        Me.lblBookInfo.TabIndex = 0
        Me.lblBookInfo.Text = "Book Information"
        '
        'lblBookID
        '
        Me.lblBookID.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBookID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblBookID.Location = New System.Drawing.Point(20, 65)
        Me.lblBookID.Name = "lblBookID"
        Me.lblBookID.Size = New System.Drawing.Size(310, 20)
        Me.lblBookID.TabIndex = 1
        Me.lblBookID.Text = "Book ID"
        '
        'txtBookID
        '
        Me.txtBookID.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtBookID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBookID.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtBookID.Location = New System.Drawing.Point(20, 88)
        Me.txtBookID.Name = "txtBookID"
        Me.txtBookID.ReadOnly = True
        Me.txtBookID.Size = New System.Drawing.Size(310, 30)
        Me.txtBookID.TabIndex = 2
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(20, 127)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(310, 20)
        Me.lblTitle.TabIndex = 3
        Me.lblTitle.Text = "Title"
        '
        'txtTitle
        '
        Me.txtTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTitle.Location = New System.Drawing.Point(20, 150)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(310, 30)
        Me.txtTitle.TabIndex = 4
        '
        'lblAuthor
        '
        Me.lblAuthor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAuthor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblAuthor.Location = New System.Drawing.Point(20, 189)
        Me.lblAuthor.Name = "lblAuthor"
        Me.lblAuthor.Size = New System.Drawing.Size(310, 20)
        Me.lblAuthor.TabIndex = 5
        Me.lblAuthor.Text = "Author"
        '
        'txtAuthor
        '
        Me.txtAuthor.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtAuthor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAuthor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtAuthor.Location = New System.Drawing.Point(20, 212)
        Me.txtAuthor.Name = "txtAuthor"
        Me.txtAuthor.Size = New System.Drawing.Size(310, 30)
        Me.txtAuthor.TabIndex = 6
        '
        'lblClassification
        '
        Me.lblClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblClassification.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblClassification.Location = New System.Drawing.Point(20, 251)
        Me.lblClassification.Name = "lblClassification"
        Me.lblClassification.Size = New System.Drawing.Size(310, 20)
        Me.lblClassification.TabIndex = 7
        Me.lblClassification.Text = "Classification Number"
        '
        'txtClassification
        '
        Me.txtClassification.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtClassification.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtClassification.Location = New System.Drawing.Point(20, 274)
        Me.txtClassification.Name = "txtClassification"
        Me.txtClassification.Size = New System.Drawing.Size(310, 30)
        Me.txtClassification.TabIndex = 8
        '
        'lblCategory
        '
        Me.lblCategory.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblCategory.Location = New System.Drawing.Point(20, 313)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(310, 20)
        Me.lblCategory.TabIndex = 9
        Me.lblCategory.Text = "Category"
        '
        'txtCategory
        '
        Me.txtCategory.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCategory.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCategory.Location = New System.Drawing.Point(20, 336)
        Me.txtCategory.Name = "txtCategory"
        Me.txtCategory.Size = New System.Drawing.Size(310, 30)
        Me.txtCategory.TabIndex = 10
        '
        'lblPublisher
        '
        Me.lblPublisher.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPublisher.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblPublisher.Location = New System.Drawing.Point(20, 375)
        Me.lblPublisher.Name = "lblPublisher"
        Me.lblPublisher.Size = New System.Drawing.Size(310, 20)
        Me.lblPublisher.TabIndex = 11
        Me.lblPublisher.Text = "Publisher"
        '
        'txtPublisher
        '
        Me.txtPublisher.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtPublisher.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPublisher.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPublisher.Location = New System.Drawing.Point(20, 398)
        Me.txtPublisher.Name = "txtPublisher"
        Me.txtPublisher.Size = New System.Drawing.Size(310, 30)
        Me.txtPublisher.TabIndex = 12
        '
        'lblPublicationYear
        '
        Me.lblPublicationYear.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPublicationYear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblPublicationYear.Location = New System.Drawing.Point(20, 437)
        Me.lblPublicationYear.Name = "lblPublicationYear"
        Me.lblPublicationYear.Size = New System.Drawing.Size(310, 20)
        Me.lblPublicationYear.TabIndex = 13
        Me.lblPublicationYear.Text = "Publication Year"
        '
        'txtPublicationYear
        '
        Me.txtPublicationYear.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtPublicationYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPublicationYear.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPublicationYear.Location = New System.Drawing.Point(20, 460)
        Me.txtPublicationYear.Name = "txtPublicationYear"
        Me.txtPublicationYear.Size = New System.Drawing.Size(310, 30)
        Me.txtPublicationYear.TabIndex = 14
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnAdd.Location = New System.Drawing.Point(20, 515)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(150, 36)
        Me.btnAdd.TabIndex = 15
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.FlatAppearance.BorderSize = 0
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdate.Location = New System.Drawing.Point(180, 515)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 36)
        Me.btnUpdate.TabIndex = 16
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatAppearance.BorderSize = 0
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDelete.Location = New System.Drawing.Point(20, 558)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 36)
        Me.btnDelete.TabIndex = 17
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnClear.Location = New System.Drawing.Point(180, 558)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(150, 36)
        Me.btnClear.TabIndex = 18
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'pnlBooksList
        '
        Me.pnlBooksList.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlBooksList.Controls.Add(Me.lblBooksList)
        Me.pnlBooksList.Controls.Add(Me.cmbSearchBy)
        Me.pnlBooksList.Controls.Add(Me.txtSearch)
        Me.pnlBooksList.Controls.Add(Me.btnSearch)
        Me.pnlBooksList.Controls.Add(Me.btnShowAll)
        Me.pnlBooksList.Controls.Add(Me.dgvBooks)
        Me.pnlBooksList.Controls.Add(Me.lblTotalRecords)
        Me.pnlBooksList.Controls.Add(Me.btnManageCopies)
        Me.pnlBooksList.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.pnlBooksList.Location = New System.Drawing.Point(395, 100)
        Me.pnlBooksList.Name = "pnlBooksList"
        Me.pnlBooksList.Size = New System.Drawing.Size(780, 620)
        Me.pnlBooksList.TabIndex = 2
        '
        'lblBooksList
        '
        Me.lblBooksList.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBooksList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblBooksList.Location = New System.Drawing.Point(20, 12)
        Me.lblBooksList.Name = "lblBooksList"
        Me.lblBooksList.Size = New System.Drawing.Size(400, 35)
        Me.lblBooksList.TabIndex = 0
        Me.lblBooksList.Text = "Books List"
        '
        'cmbSearchBy
        '
        Me.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSearchBy.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbSearchBy.Items.AddRange(New Object() {"Title", "Author", "Classification Number"})
        Me.cmbSearchBy.Location = New System.Drawing.Point(20, 55)
        Me.cmbSearchBy.Name = "cmbSearchBy"
        Me.cmbSearchBy.Size = New System.Drawing.Size(155, 31)
        Me.cmbSearchBy.TabIndex = 1
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.Location = New System.Drawing.Point(185, 55)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(350, 30)
        Me.txtSearch.TabIndex = 2
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSearch.Location = New System.Drawing.Point(545, 55)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(100, 36)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'btnShowAll
        '
        Me.btnShowAll.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnShowAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShowAll.FlatAppearance.BorderSize = 0
        Me.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShowAll.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnShowAll.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnShowAll.Location = New System.Drawing.Point(655, 55)
        Me.btnShowAll.Name = "btnShowAll"
        Me.btnShowAll.Size = New System.Drawing.Size(105, 36)
        Me.btnShowAll.TabIndex = 4
        Me.btnShowAll.Text = "Show All"
        Me.btnShowAll.UseVisualStyleBackColor = False
        '
        'dgvBooks
        '
        Me.dgvBooks.AllowUserToAddRows = False
        Me.dgvBooks.AllowUserToDeleteRows = False
        Me.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvBooks.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvBooks.ColumnHeadersHeight = 42
        Me.dgvBooks.EnableHeadersVisualStyles = False
        Me.dgvBooks.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dgvBooks.Location = New System.Drawing.Point(20, 111)
        Me.dgvBooks.MultiSelect = False
        Me.dgvBooks.Name = "dgvBooks"
        Me.dgvBooks.ReadOnly = True
        Me.dgvBooks.RowHeadersVisible = False
        Me.dgvBooks.RowTemplate.Height = 35
        Me.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBooks.Size = New System.Drawing.Size(740, 440)
        Me.dgvBooks.TabIndex = 5
        '
        'lblTotalRecords
        '
        Me.lblTotalRecords.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalRecords.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblTotalRecords.Location = New System.Drawing.Point(20, 575)
        Me.lblTotalRecords.Name = "lblTotalRecords"
        Me.lblTotalRecords.Size = New System.Drawing.Size(350, 30)
        Me.lblTotalRecords.TabIndex = 6
        Me.lblTotalRecords.Text = "Total Records: 0"
        '
        'btnManageCopies
        '
        Me.btnManageCopies.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnManageCopies.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnManageCopies.FlatAppearance.BorderSize = 0
        Me.btnManageCopies.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnManageCopies.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnManageCopies.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnManageCopies.Location = New System.Drawing.Point(590, 565)
        Me.btnManageCopies.Name = "btnManageCopies"
        Me.btnManageCopies.Size = New System.Drawing.Size(170, 35)
        Me.btnManageCopies.TabIndex = 7
        Me.btnManageCopies.Text = "Manage Copies"
        Me.btnManageCopies.UseVisualStyleBackColor = False
        '
        'books
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 750)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlBookInfo)
        Me.Controls.Add(Me.pnlBooksList)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "books"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "School Library - Books Management"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlBookInfo.ResumeLayout(False)
        Me.pnlBookInfo.PerformLayout()
        Me.pnlBooksList.ResumeLayout(False)
        Me.pnlBooksList.PerformLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents pnlBookInfo As System.Windows.Forms.Panel
    Friend WithEvents lblBookInfo As System.Windows.Forms.Label
    Friend WithEvents lblBookID As System.Windows.Forms.Label
    Friend WithEvents txtBookID As System.Windows.Forms.TextBox
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents txtTitle As System.Windows.Forms.TextBox
    Friend WithEvents lblAuthor As System.Windows.Forms.Label
    Friend WithEvents txtAuthor As System.Windows.Forms.TextBox
    Friend WithEvents lblClassification As System.Windows.Forms.Label
    Friend WithEvents txtClassification As System.Windows.Forms.TextBox
    Friend WithEvents lblCategory As System.Windows.Forms.Label
    Friend WithEvents txtCategory As System.Windows.Forms.TextBox
    Friend WithEvents lblPublisher As System.Windows.Forms.Label
    Friend WithEvents txtPublisher As System.Windows.Forms.TextBox
    Friend WithEvents lblPublicationYear As System.Windows.Forms.Label
    Friend WithEvents txtPublicationYear As System.Windows.Forms.TextBox
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents pnlBooksList As System.Windows.Forms.Panel
    Friend WithEvents lblBooksList As System.Windows.Forms.Label
    Friend WithEvents cmbSearchBy As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents btnShowAll As System.Windows.Forms.Button
    Friend WithEvents dgvBooks As System.Windows.Forms.DataGridView
    Friend WithEvents colID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTitle As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colAuthor As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colClassification As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTotal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colAvailable As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lblTotalRecords As System.Windows.Forms.Label
    Friend WithEvents btnManageCopies As System.Windows.Forms.Button
End Class
