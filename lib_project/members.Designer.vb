<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class members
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.pnlTotalMembers = New System.Windows.Forms.Panel()
        Me.lblTotalMembersTitle = New System.Windows.Forms.Label()
        Me.lblTotalMembers = New System.Windows.Forms.Label()
        Me.pnlStudents = New System.Windows.Forms.Panel()
        Me.lblStudentsTitle = New System.Windows.Forms.Label()
        Me.lblStudents = New System.Windows.Forms.Label()
        Me.pnlTeachers = New System.Windows.Forms.Panel()
        Me.lblTeachersTitle = New System.Windows.Forms.Label()
        Me.lblTeachers = New System.Windows.Forms.Label()
        Me.pnlActiveMembers = New System.Windows.Forms.Panel()
        Me.lblActiveMembersTitle = New System.Windows.Forms.Label()
        Me.lblActiveMembers = New System.Windows.Forms.Label()
        Me.pnlInformation = New System.Windows.Forms.Panel()
        Me.lblInformation = New System.Windows.Forms.Label()
        Me.lblMemberID = New System.Windows.Forms.Label()
        Me.txtMemberID = New System.Windows.Forms.TextBox()
        Me.lblMembershipNumber = New System.Windows.Forms.Label()
        Me.txtMembershipNumber = New System.Windows.Forms.TextBox()
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.lblMemberType = New System.Windows.Forms.Label()
        Me.cmbMemberType = New System.Windows.Forms.ComboBox()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblRegistrationDate = New System.Windows.Forms.Label()
        Me.dtpRegistrationDate = New System.Windows.Forms.DateTimePicker()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.pnlList = New System.Windows.Forms.Panel()
        Me.lblList = New System.Windows.Forms.Label()
        Me.cmbSearchBy = New System.Windows.Forms.ComboBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnShowAll = New System.Windows.Forms.Button()
        Me.cmbFilterType = New System.Windows.Forms.ComboBox()
        Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
        Me.dgvMembers = New System.Windows.Forms.DataGridView()
        Me.colMemberID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMembershipNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFullName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMemberType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPhone = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRegistrationDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblTotalRecords = New System.Windows.Forms.Label()
        Me.btnDeactivate = New System.Windows.Forms.Button()
        Me.btnViewBorrowings = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlTotalMembers.SuspendLayout()
        Me.pnlStudents.SuspendLayout()
        Me.pnlTeachers.SuspendLayout()
        Me.pnlActiveMembers.SuspendLayout()
        Me.pnlInformation.SuspendLayout()
        Me.pnlList.SuspendLayout()
        CType(Me.dgvMembers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblPageTitle)
        Me.pnlHeader.Controls.Add(Me.btnBack)
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1200, 76)
        Me.pnlHeader.TabIndex = 0
        '
        'lblPageTitle
        '
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblPageTitle.Location = New System.Drawing.Point(30, 18)
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Size = New System.Drawing.Size(800, 45)
        Me.lblPageTitle.TabIndex = 0
        Me.lblPageTitle.Text = "Members Management"
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(990, 19)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(180, 38)
        Me.btnBack.TabIndex = 1
        Me.btnBack.Text = "Back to Dashboard"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'pnlTotalMembers
        '
        Me.pnlTotalMembers.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTotalMembers.Controls.Add(Me.lblTotalMembersTitle)
        Me.pnlTotalMembers.Controls.Add(Me.lblTotalMembers)
        Me.pnlTotalMembers.Location = New System.Drawing.Point(25, 96)
        Me.pnlTotalMembers.Name = "pnlTotalMembers"
        Me.pnlTotalMembers.Size = New System.Drawing.Size(274, 85)
        Me.pnlTotalMembers.TabIndex = 1
        '
        'lblTotalMembersTitle
        '
        Me.lblTotalMembersTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalMembersTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblTotalMembersTitle.Location = New System.Drawing.Point(17, 8)
        Me.lblTotalMembersTitle.Name = "lblTotalMembersTitle"
        Me.lblTotalMembersTitle.Size = New System.Drawing.Size(240, 24)
        Me.lblTotalMembersTitle.TabIndex = 0
        Me.lblTotalMembersTitle.Text = "Total Members"
        '
        'lblTotalMembers
        '
        Me.lblTotalMembers.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMembers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.lblTotalMembers.Location = New System.Drawing.Point(17, 32)
        Me.lblTotalMembers.Name = "lblTotalMembers"
        Me.lblTotalMembers.Size = New System.Drawing.Size(240, 48)
        Me.lblTotalMembers.TabIndex = 1
        Me.lblTotalMembers.Text = "0"
        '
        'pnlStudents
        '
        Me.pnlStudents.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlStudents.Controls.Add(Me.lblStudentsTitle)
        Me.pnlStudents.Controls.Add(Me.lblStudents)
        Me.pnlStudents.Location = New System.Drawing.Point(317, 96)
        Me.pnlStudents.Name = "pnlStudents"
        Me.pnlStudents.Size = New System.Drawing.Size(274, 85)
        Me.pnlStudents.TabIndex = 2
        '
        'lblStudentsTitle
        '
        Me.lblStudentsTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStudentsTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblStudentsTitle.Location = New System.Drawing.Point(17, 8)
        Me.lblStudentsTitle.Name = "lblStudentsTitle"
        Me.lblStudentsTitle.Size = New System.Drawing.Size(240, 24)
        Me.lblStudentsTitle.TabIndex = 0
        Me.lblStudentsTitle.Text = "Students"
        '
        'lblStudents
        '
        Me.lblStudents.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblStudents.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.lblStudents.Location = New System.Drawing.Point(17, 32)
        Me.lblStudents.Name = "lblStudents"
        Me.lblStudents.Size = New System.Drawing.Size(240, 48)
        Me.lblStudents.TabIndex = 1
        Me.lblStudents.Text = "0"
        '
        'pnlTeachers
        '
        Me.pnlTeachers.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTeachers.Controls.Add(Me.lblTeachersTitle)
        Me.pnlTeachers.Controls.Add(Me.lblTeachers)
        Me.pnlTeachers.Location = New System.Drawing.Point(609, 96)
        Me.pnlTeachers.Name = "pnlTeachers"
        Me.pnlTeachers.Size = New System.Drawing.Size(274, 85)
        Me.pnlTeachers.TabIndex = 3
        '
        'lblTeachersTitle
        '
        Me.lblTeachersTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTeachersTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblTeachersTitle.Location = New System.Drawing.Point(17, 8)
        Me.lblTeachersTitle.Name = "lblTeachersTitle"
        Me.lblTeachersTitle.Size = New System.Drawing.Size(240, 24)
        Me.lblTeachersTitle.TabIndex = 0
        Me.lblTeachersTitle.Text = "Teachers"
        '
        'lblTeachers
        '
        Me.lblTeachers.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTeachers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(197, Byte), Integer))
        Me.lblTeachers.Location = New System.Drawing.Point(17, 32)
        Me.lblTeachers.Name = "lblTeachers"
        Me.lblTeachers.Size = New System.Drawing.Size(240, 48)
        Me.lblTeachers.TabIndex = 1
        Me.lblTeachers.Text = "0"
        '
        'pnlActiveMembers
        '
        Me.pnlActiveMembers.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlActiveMembers.Controls.Add(Me.lblActiveMembersTitle)
        Me.pnlActiveMembers.Controls.Add(Me.lblActiveMembers)
        Me.pnlActiveMembers.Location = New System.Drawing.Point(901, 96)
        Me.pnlActiveMembers.Name = "pnlActiveMembers"
        Me.pnlActiveMembers.Size = New System.Drawing.Size(274, 85)
        Me.pnlActiveMembers.TabIndex = 4
        '
        'lblActiveMembersTitle
        '
        Me.lblActiveMembersTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblActiveMembersTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblActiveMembersTitle.Location = New System.Drawing.Point(17, 8)
        Me.lblActiveMembersTitle.Name = "lblActiveMembersTitle"
        Me.lblActiveMembersTitle.Size = New System.Drawing.Size(240, 24)
        Me.lblActiveMembersTitle.TabIndex = 0
        Me.lblActiveMembersTitle.Text = "Active Members"
        '
        'lblActiveMembers
        '
        Me.lblActiveMembers.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblActiveMembers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblActiveMembers.Location = New System.Drawing.Point(17, 32)
        Me.lblActiveMembers.Name = "lblActiveMembers"
        Me.lblActiveMembers.Size = New System.Drawing.Size(240, 48)
        Me.lblActiveMembers.TabIndex = 1
        Me.lblActiveMembers.Text = "0"
        '
        'pnlInformation
        '
        Me.pnlInformation.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlInformation.Controls.Add(Me.lblInformation)
        Me.pnlInformation.Controls.Add(Me.lblMemberID)
        Me.pnlInformation.Controls.Add(Me.txtMemberID)
        Me.pnlInformation.Controls.Add(Me.lblMembershipNumber)
        Me.pnlInformation.Controls.Add(Me.txtMembershipNumber)
        Me.pnlInformation.Controls.Add(Me.lblFullName)
        Me.pnlInformation.Controls.Add(Me.txtFullName)
        Me.pnlInformation.Controls.Add(Me.lblMemberType)
        Me.pnlInformation.Controls.Add(Me.cmbMemberType)
        Me.pnlInformation.Controls.Add(Me.lblPhone)
        Me.pnlInformation.Controls.Add(Me.txtPhone)
        Me.pnlInformation.Controls.Add(Me.lblRegistrationDate)
        Me.pnlInformation.Controls.Add(Me.dtpRegistrationDate)
        Me.pnlInformation.Controls.Add(Me.lblStatus)
        Me.pnlInformation.Controls.Add(Me.cmbStatus)
        Me.pnlInformation.Controls.Add(Me.btnAdd)
        Me.pnlInformation.Controls.Add(Me.btnUpdate)
        Me.pnlInformation.Controls.Add(Me.btnDelete)
        Me.pnlInformation.Controls.Add(Me.btnClear)
        Me.pnlInformation.Location = New System.Drawing.Point(25, 200)
        Me.pnlInformation.Name = "pnlInformation"
        Me.pnlInformation.Size = New System.Drawing.Size(350, 520)
        Me.pnlInformation.TabIndex = 5
        '
        'lblInformation
        '
        Me.lblInformation.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblInformation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblInformation.Location = New System.Drawing.Point(20, 10)
        Me.lblInformation.Name = "lblInformation"
        Me.lblInformation.Size = New System.Drawing.Size(310, 34)
        Me.lblInformation.TabIndex = 0
        Me.lblInformation.Text = "Member Information"
        '
        'lblMemberID
        '
        Me.lblMemberID.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMemberID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblMemberID.Location = New System.Drawing.Point(20, 48)
        Me.lblMemberID.Name = "lblMemberID"
        Me.lblMemberID.Size = New System.Drawing.Size(310, 20)
        Me.lblMemberID.TabIndex = 1
        Me.lblMemberID.Text = "Member ID"
        '
        'txtMemberID
        '
        Me.txtMemberID.Location = New System.Drawing.Point(20, 68)
        Me.txtMemberID.Name = "txtMemberID"
        Me.txtMemberID.ReadOnly = True
        Me.txtMemberID.Size = New System.Drawing.Size(310, 30)
        Me.txtMemberID.TabIndex = 2
        '
        'lblMembershipNumber
        '
        Me.lblMembershipNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMembershipNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblMembershipNumber.Location = New System.Drawing.Point(20, 96)
        Me.lblMembershipNumber.Name = "lblMembershipNumber"
        Me.lblMembershipNumber.Size = New System.Drawing.Size(310, 20)
        Me.lblMembershipNumber.TabIndex = 3
        Me.lblMembershipNumber.Text = "Membership Number"
        '
        'txtMembershipNumber
        '
        Me.txtMembershipNumber.Location = New System.Drawing.Point(20, 116)
        Me.txtMembershipNumber.Name = "txtMembershipNumber"
        Me.txtMembershipNumber.Size = New System.Drawing.Size(310, 30)
        Me.txtMembershipNumber.TabIndex = 4
        '
        'lblFullName
        '
        Me.lblFullName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblFullName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblFullName.Location = New System.Drawing.Point(20, 144)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(310, 20)
        Me.lblFullName.TabIndex = 5
        Me.lblFullName.Text = "Full Name"
        '
        'txtFullName
        '
        Me.txtFullName.Location = New System.Drawing.Point(20, 164)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(310, 30)
        Me.txtFullName.TabIndex = 6
        '
        'lblMemberType
        '
        Me.lblMemberType.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMemberType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblMemberType.Location = New System.Drawing.Point(20, 192)
        Me.lblMemberType.Name = "lblMemberType"
        Me.lblMemberType.Size = New System.Drawing.Size(310, 20)
        Me.lblMemberType.TabIndex = 7
        Me.lblMemberType.Text = "Member Type"
        '
        'cmbMemberType
        '
        Me.cmbMemberType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMemberType.Items.AddRange(New Object() {"Student", "Teacher"})
        Me.cmbMemberType.Location = New System.Drawing.Point(20, 212)
        Me.cmbMemberType.Name = "cmbMemberType"
        Me.cmbMemberType.Size = New System.Drawing.Size(310, 31)
        Me.cmbMemberType.TabIndex = 8
        '
        'lblPhone
        '
        Me.lblPhone.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPhone.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblPhone.Location = New System.Drawing.Point(20, 240)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(310, 20)
        Me.lblPhone.TabIndex = 9
        Me.lblPhone.Text = "Phone Number"
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(20, 260)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(310, 30)
        Me.txtPhone.TabIndex = 10
        '
        'lblRegistrationDate
        '
        Me.lblRegistrationDate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblRegistrationDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblRegistrationDate.Location = New System.Drawing.Point(20, 288)
        Me.lblRegistrationDate.Name = "lblRegistrationDate"
        Me.lblRegistrationDate.Size = New System.Drawing.Size(310, 20)
        Me.lblRegistrationDate.TabIndex = 11
        Me.lblRegistrationDate.Text = "Registration Date"
        '
        'dtpRegistrationDate
        '
        Me.dtpRegistrationDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpRegistrationDate.Location = New System.Drawing.Point(20, 308)
        Me.dtpRegistrationDate.Name = "dtpRegistrationDate"
        Me.dtpRegistrationDate.Size = New System.Drawing.Size(310, 30)
        Me.dtpRegistrationDate.TabIndex = 12
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(20, 336)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(310, 20)
        Me.lblStatus.TabIndex = 13
        Me.lblStatus.Text = "Membership Status"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        Me.cmbStatus.Location = New System.Drawing.Point(20, 356)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(310, 31)
        Me.cmbStatus.TabIndex = 14
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(20, 410)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(150, 36)
        Me.btnAdd.TabIndex = 15
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btnUpdate.FlatAppearance.BorderSize = 0
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.Location = New System.Drawing.Point(180, 410)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 36)
        Me.btnUpdate.TabIndex = 16
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnDelete.FlatAppearance.BorderSize = 0
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(20, 453)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 36)
        Me.btnDelete.TabIndex = 17
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(180, 453)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(150, 36)
        Me.btnClear.TabIndex = 18
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'pnlList
        '
        Me.pnlList.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlList.Controls.Add(Me.lblList)
        Me.pnlList.Controls.Add(Me.cmbSearchBy)
        Me.pnlList.Controls.Add(Me.txtSearch)
        Me.pnlList.Controls.Add(Me.btnSearch)
        Me.pnlList.Controls.Add(Me.btnShowAll)
        Me.pnlList.Controls.Add(Me.cmbFilterType)
        Me.pnlList.Controls.Add(Me.cmbFilterStatus)
        Me.pnlList.Controls.Add(Me.dgvMembers)
        Me.pnlList.Controls.Add(Me.lblTotalRecords)
        Me.pnlList.Controls.Add(Me.btnDeactivate)
        Me.pnlList.Controls.Add(Me.btnViewBorrowings)
        Me.pnlList.Location = New System.Drawing.Point(395, 200)
        Me.pnlList.Name = "pnlList"
        Me.pnlList.Size = New System.Drawing.Size(780, 520)
        Me.pnlList.TabIndex = 6
        '
        'lblList
        '
        Me.lblList.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblList.Location = New System.Drawing.Point(20, 10)
        Me.lblList.Name = "lblList"
        Me.lblList.Size = New System.Drawing.Size(740, 34)
        Me.lblList.TabIndex = 0
        Me.lblList.Text = "Members List"
        '
        'cmbSearchBy
        '
        Me.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSearchBy.Items.AddRange(New Object() {"Full Name", "Membership Number"})
        Me.cmbSearchBy.Location = New System.Drawing.Point(20, 50)
        Me.cmbSearchBy.Name = "cmbSearchBy"
        Me.cmbSearchBy.Size = New System.Drawing.Size(170, 31)
        Me.cmbSearchBy.TabIndex = 1
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(200, 50)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(340, 30)
        Me.txtSearch.TabIndex = 2
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(550, 50)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(100, 32)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'btnShowAll
        '
        Me.btnShowAll.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.btnShowAll.FlatAppearance.BorderSize = 0
        Me.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShowAll.ForeColor = System.Drawing.Color.White
        Me.btnShowAll.Location = New System.Drawing.Point(660, 50)
        Me.btnShowAll.Name = "btnShowAll"
        Me.btnShowAll.Size = New System.Drawing.Size(100, 32)
        Me.btnShowAll.TabIndex = 4
        Me.btnShowAll.Text = "Show All"
        Me.btnShowAll.UseVisualStyleBackColor = False
        '
        'cmbFilterType
        '
        Me.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterType.Items.AddRange(New Object() {"All Member Types", "Student", "Teacher"})
        Me.cmbFilterType.Location = New System.Drawing.Point(20, 95)
        Me.cmbFilterType.Name = "cmbFilterType"
        Me.cmbFilterType.Size = New System.Drawing.Size(170, 31)
        Me.cmbFilterType.TabIndex = 5
        '
        'cmbFilterStatus
        '
        Me.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterStatus.Items.AddRange(New Object() {"All Statuses", "Active", "Inactive"})
        Me.cmbFilterStatus.Location = New System.Drawing.Point(200, 95)
        Me.cmbFilterStatus.Name = "cmbFilterStatus"
        Me.cmbFilterStatus.Size = New System.Drawing.Size(170, 31)
        Me.cmbFilterStatus.TabIndex = 6
        '
        'dgvMembers
        '
        Me.dgvMembers.AllowUserToAddRows = False
        Me.dgvMembers.AllowUserToDeleteRows = False
        Me.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMembers.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(78, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvMembers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvMembers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colMemberID, Me.colMembershipNumber, Me.colFullName, Me.colMemberType, Me.colPhone, Me.colRegistrationDate, Me.colStatus})
        Me.dgvMembers.EnableHeadersVisualStyles = False
        Me.dgvMembers.Location = New System.Drawing.Point(20, 140)
        Me.dgvMembers.MultiSelect = False
        Me.dgvMembers.Name = "dgvMembers"
        Me.dgvMembers.ReadOnly = True
        Me.dgvMembers.RowHeadersVisible = False
        Me.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMembers.Size = New System.Drawing.Size(740, 310)
        Me.dgvMembers.TabIndex = 7
        '
        'colMemberID
        '
        Me.colMemberID.HeaderText = "ID"
        Me.colMemberID.Name = "colMemberID"
        Me.colMemberID.ReadOnly = True
        '
        'colMembershipNumber
        '
        Me.colMembershipNumber.HeaderText = "Member No."
        Me.colMembershipNumber.Name = "colMembershipNumber"
        Me.colMembershipNumber.ReadOnly = True
        '
        'colFullName
        '
        Me.colFullName.HeaderText = "Full Name"
        Me.colFullName.Name = "colFullName"
        Me.colFullName.ReadOnly = True
        '
        'colMemberType
        '
        Me.colMemberType.HeaderText = "Type"
        Me.colMemberType.Name = "colMemberType"
        Me.colMemberType.ReadOnly = True
        '
        'colPhone
        '
        Me.colPhone.HeaderText = "Phone"
        Me.colPhone.Name = "colPhone"
        Me.colPhone.ReadOnly = True
        '
        'colRegistrationDate
        '
        Me.colRegistrationDate.HeaderText = "Registered"
        Me.colRegistrationDate.Name = "colRegistrationDate"
        Me.colRegistrationDate.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.HeaderText = "Status"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'lblTotalRecords
        '
        Me.lblTotalRecords.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalRecords.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblTotalRecords.Location = New System.Drawing.Point(20, 470)
        Me.lblTotalRecords.Name = "lblTotalRecords"
        Me.lblTotalRecords.Size = New System.Drawing.Size(300, 30)
        Me.lblTotalRecords.TabIndex = 8
        Me.lblTotalRecords.Text = "Total Records: 0"
        '
        'btnDeactivate
        '
        Me.btnDeactivate.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.btnDeactivate.FlatAppearance.BorderSize = 0
        Me.btnDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeactivate.ForeColor = System.Drawing.Color.White
        Me.btnDeactivate.Location = New System.Drawing.Point(400, 463)
        Me.btnDeactivate.Name = "btnDeactivate"
        Me.btnDeactivate.Size = New System.Drawing.Size(170, 37)
        Me.btnDeactivate.TabIndex = 9
        Me.btnDeactivate.Text = "Deactivate Member"
        Me.btnDeactivate.UseVisualStyleBackColor = False
        '
        'btnViewBorrowings
        '
        Me.btnViewBorrowings.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(154, Byte), Integer))
        Me.btnViewBorrowings.FlatAppearance.BorderSize = 0
        Me.btnViewBorrowings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnViewBorrowings.ForeColor = System.Drawing.Color.White
        Me.btnViewBorrowings.Location = New System.Drawing.Point(580, 463)
        Me.btnViewBorrowings.Name = "btnViewBorrowings"
        Me.btnViewBorrowings.Size = New System.Drawing.Size(180, 37)
        Me.btnViewBorrowings.TabIndex = 10
        Me.btnViewBorrowings.Text = "View Borrowings"
        Me.btnViewBorrowings.UseVisualStyleBackColor = False
        '
        'members
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 750)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlTotalMembers)
        Me.Controls.Add(Me.pnlStudents)
        Me.Controls.Add(Me.pnlTeachers)
        Me.Controls.Add(Me.pnlActiveMembers)
        Me.Controls.Add(Me.pnlInformation)
        Me.Controls.Add(Me.pnlList)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "members"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "School Library - Members Management"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlTotalMembers.ResumeLayout(False)
        Me.pnlStudents.ResumeLayout(False)
        Me.pnlTeachers.ResumeLayout(False)
        Me.pnlActiveMembers.ResumeLayout(False)
        Me.pnlInformation.ResumeLayout(False)
        Me.pnlInformation.PerformLayout()
        Me.pnlList.ResumeLayout(False)
        Me.pnlList.PerformLayout()
        CType(Me.dgvMembers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents pnlTotalMembers As System.Windows.Forms.Panel
    Friend WithEvents lblTotalMembersTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalMembers As System.Windows.Forms.Label
    Friend WithEvents pnlStudents As System.Windows.Forms.Panel
    Friend WithEvents lblStudentsTitle As System.Windows.Forms.Label
    Friend WithEvents lblStudents As System.Windows.Forms.Label
    Friend WithEvents pnlTeachers As System.Windows.Forms.Panel
    Friend WithEvents lblTeachersTitle As System.Windows.Forms.Label
    Friend WithEvents lblTeachers As System.Windows.Forms.Label
    Friend WithEvents pnlActiveMembers As System.Windows.Forms.Panel
    Friend WithEvents lblActiveMembersTitle As System.Windows.Forms.Label
    Friend WithEvents lblActiveMembers As System.Windows.Forms.Label
    Friend WithEvents pnlInformation As System.Windows.Forms.Panel
    Friend WithEvents lblInformation As System.Windows.Forms.Label
    Friend WithEvents lblMemberID As System.Windows.Forms.Label
    Friend WithEvents txtMemberID As System.Windows.Forms.TextBox
    Friend WithEvents lblMembershipNumber As System.Windows.Forms.Label
    Friend WithEvents txtMembershipNumber As System.Windows.Forms.TextBox
    Friend WithEvents lblFullName As System.Windows.Forms.Label
    Friend WithEvents txtFullName As System.Windows.Forms.TextBox
    Friend WithEvents lblMemberType As System.Windows.Forms.Label
    Friend WithEvents cmbMemberType As System.Windows.Forms.ComboBox
    Friend WithEvents lblPhone As System.Windows.Forms.Label
    Friend WithEvents txtPhone As System.Windows.Forms.TextBox
    Friend WithEvents lblRegistrationDate As System.Windows.Forms.Label
    Friend WithEvents dtpRegistrationDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents pnlList As System.Windows.Forms.Panel
    Friend WithEvents lblList As System.Windows.Forms.Label
    Friend WithEvents cmbSearchBy As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents btnShowAll As System.Windows.Forms.Button
    Friend WithEvents cmbFilterType As System.Windows.Forms.ComboBox
    Friend WithEvents cmbFilterStatus As System.Windows.Forms.ComboBox
    Friend WithEvents dgvMembers As System.Windows.Forms.DataGridView
    Friend WithEvents colMemberID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMembershipNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFullName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMemberType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPhone As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colRegistrationDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lblTotalRecords As System.Windows.Forms.Label
    Friend WithEvents btnDeactivate As System.Windows.Forms.Button
    Friend WithEvents btnViewBorrowings As System.Windows.Forms.Button
End Class
