<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmUserMaintenance
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Guna2MessageDialog1 = New Guna.UI2.WinForms.Guna2MessageDialog()
        Me.bwUserMaintenance = New System.ComponentModel.BackgroundWorker()
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.txtSearchLastName = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.dgManageUser = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cboSearchUtype = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel6 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.cboClassfication = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2HtmlLabel4 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtDesignation = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtFirstName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtLastName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnAddUser = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.lblEmpNo = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnRemoveUser = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpdateUser = New Guna.UI2.WinForms.Guna2Button()
        Me.txtEmpNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEmpID = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.txtSearchEmpNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.subFormBodyPanel.SuspendLayout()
        Me.txtSearchLastName.SuspendLayout()
        CType(Me.dgManageUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2MessageDialog1
        '
        Me.Guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK
        Me.Guna2MessageDialog1.Caption = Nothing
        Me.Guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.None
        Me.Guna2MessageDialog1.Parent = Nothing
        Me.Guna2MessageDialog1.Style = Guna.UI2.WinForms.MessageDialogStyle.[Default]
        Me.Guna2MessageDialog1.Text = Nothing
        '
        'bwUserMaintenance
        '
        '
        'subFormHeaderPanel
        '
        Me.subFormHeaderPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.subFormHeaderPanel.BackColor = System.Drawing.Color.White
        Me.subFormHeaderPanel.Location = New System.Drawing.Point(0, -1)
        Me.subFormHeaderPanel.Name = "subFormHeaderPanel"
        Me.subFormHeaderPanel.Size = New System.Drawing.Size(1063, 58)
        Me.subFormHeaderPanel.TabIndex = 2
        '
        'subFormBodyPanel
        '
        Me.subFormBodyPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.subFormBodyPanel.AutoScroll = True
        Me.subFormBodyPanel.BackColor = System.Drawing.Color.White
        Me.subFormBodyPanel.Controls.Add(Me.txtSearchLastName)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 54)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 612)
        Me.subFormBodyPanel.TabIndex = 3
        '
        'txtSearchLastName
        '
        Me.txtSearchLastName.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearchLastName.Controls.Add(Me.txtSearchEmpNo)
        Me.txtSearchLastName.Controls.Add(Me.dgManageUser)
        Me.txtSearchLastName.Controls.Add(Me.cboSearchUtype)
        Me.txtSearchLastName.Controls.Add(Me.txtId)
        Me.txtSearchLastName.Controls.Add(Me.Guna2HtmlLabel6)
        Me.txtSearchLastName.Controls.Add(Me.cboClassfication)
        Me.txtSearchLastName.Controls.Add(Me.Guna2HtmlLabel4)
        Me.txtSearchLastName.Controls.Add(Me.txtDesignation)
        Me.txtSearchLastName.Controls.Add(Me.Guna2HtmlLabel3)
        Me.txtSearchLastName.Controls.Add(Me.txtFirstName)
        Me.txtSearchLastName.Controls.Add(Me.Guna2HtmlLabel2)
        Me.txtSearchLastName.Controls.Add(Me.txtLastName)
        Me.txtSearchLastName.Controls.Add(Me.Guna2HtmlLabel1)
        Me.txtSearchLastName.Controls.Add(Me.btnAddUser)
        Me.txtSearchLastName.Controls.Add(Me.btnSearch)
        Me.txtSearchLastName.Controls.Add(Me.lblEmpNo)
        Me.txtSearchLastName.Controls.Add(Me.btnRemoveUser)
        Me.txtSearchLastName.Controls.Add(Me.btnUpdateUser)
        Me.txtSearchLastName.Controls.Add(Me.txtEmpNo)
        Me.txtSearchLastName.Controls.Add(Me.lblEmpID)
        Me.txtSearchLastName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchLastName.ForeColor = System.Drawing.Color.Black
        Me.txtSearchLastName.Location = New System.Drawing.Point(3, 3)
        Me.txtSearchLastName.Name = "txtSearchLastName"
        Me.txtSearchLastName.Size = New System.Drawing.Size(1057, 606)
        Me.txtSearchLastName.TabIndex = 4
        Me.txtSearchLastName.Text = "Manage User Account"
        '
        'dgManageUser
        '
        Me.dgManageUser.AllowUserToAddRows = False
        Me.dgManageUser.AllowUserToDeleteRows = False
        Me.dgManageUser.AllowUserToResizeColumns = False
        Me.dgManageUser.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgManageUser.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgManageUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgManageUser.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgManageUser.BackgroundColor = System.Drawing.Color.White
        Me.dgManageUser.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgManageUser.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgManageUser.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgManageUser.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgManageUser.ColumnHeadersHeight = 21
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgManageUser.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgManageUser.EnableHeadersVisualStyles = False
        Me.dgManageUser.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgManageUser.Location = New System.Drawing.Point(277, 79)
        Me.dgManageUser.Name = "dgManageUser"
        Me.dgManageUser.ReadOnly = True
        Me.dgManageUser.RowHeadersVisible = False
        Me.dgManageUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgManageUser.Size = New System.Drawing.Size(777, 518)
        Me.dgManageUser.TabIndex = 136
        Me.dgManageUser.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        Me.dgManageUser.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgManageUser.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgManageUser.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgManageUser.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgManageUser.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgManageUser.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgManageUser.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgManageUser.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dgManageUser.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgManageUser.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgManageUser.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgManageUser.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgManageUser.ThemeStyle.HeaderStyle.Height = 21
        Me.dgManageUser.ThemeStyle.ReadOnly = True
        Me.dgManageUser.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgManageUser.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgManageUser.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgManageUser.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgManageUser.ThemeStyle.RowsStyle.Height = 22
        Me.dgManageUser.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.dgManageUser.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'cboSearchUtype
        '
        Me.cboSearchUtype.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboSearchUtype.BackColor = System.Drawing.Color.Transparent
        Me.cboSearchUtype.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.cboSearchUtype.BorderRadius = 5
        Me.cboSearchUtype.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cboSearchUtype.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboSearchUtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSearchUtype.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboSearchUtype.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboSearchUtype.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.cboSearchUtype.ForeColor = System.Drawing.Color.Black
        Me.cboSearchUtype.ItemHeight = 16
        Me.cboSearchUtype.Location = New System.Drawing.Point(682, 51)
        Me.cboSearchUtype.Name = "cboSearchUtype"
        Me.cboSearchUtype.Size = New System.Drawing.Size(257, 22)
        Me.cboSearchUtype.TabIndex = 135
        '
        'txtId
        '
        Me.txtId.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtId.BorderRadius = 5
        Me.txtId.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtId.DefaultText = "0"
        Me.txtId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtId.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtId.Enabled = False
        Me.txtId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtId.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtId.ForeColor = System.Drawing.Color.Black
        Me.txtId.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtId.Location = New System.Drawing.Point(6, 56)
        Me.txtId.Name = "txtId"
        Me.txtId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtId.PlaceholderText = ""
        Me.txtId.ReadOnly = True
        Me.txtId.SelectedText = ""
        Me.txtId.Size = New System.Drawing.Size(262, 22)
        Me.txtId.TabIndex = 134
        Me.txtId.Visible = False
        '
        'Guna2HtmlLabel6
        '
        Me.Guna2HtmlLabel6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel6.Location = New System.Drawing.Point(620, 56)
        Me.Guna2HtmlLabel6.Name = "Guna2HtmlLabel6"
        Me.Guna2HtmlLabel6.Size = New System.Drawing.Size(52, 15)
        Me.Guna2HtmlLabel6.TabIndex = 132
        Me.Guna2HtmlLabel6.Text = "User Type"
        '
        'cboClassfication
        '
        Me.cboClassfication.BackColor = System.Drawing.Color.Transparent
        Me.cboClassfication.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.cboClassfication.BorderRadius = 5
        Me.cboClassfication.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cboClassfication.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboClassfication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboClassfication.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboClassfication.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboClassfication.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.cboClassfication.ForeColor = System.Drawing.Color.Black
        Me.cboClassfication.ItemHeight = 16
        Me.cboClassfication.Location = New System.Drawing.Point(9, 311)
        Me.cboClassfication.Name = "cboClassfication"
        Me.cboClassfication.Size = New System.Drawing.Size(262, 22)
        Me.cboClassfication.TabIndex = 128
        '
        'Guna2HtmlLabel4
        '
        Me.Guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel4.Location = New System.Drawing.Point(9, 288)
        Me.Guna2HtmlLabel4.Name = "Guna2HtmlLabel4"
        Me.Guna2HtmlLabel4.Size = New System.Drawing.Size(89, 15)
        Me.Guna2HtmlLabel4.TabIndex = 127
        Me.Guna2HtmlLabel4.Text = "User Classification"
        '
        'txtDesignation
        '
        Me.txtDesignation.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtDesignation.BorderRadius = 5
        Me.txtDesignation.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtDesignation.DefaultText = ""
        Me.txtDesignation.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtDesignation.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtDesignation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtDesignation.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtDesignation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtDesignation.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtDesignation.ForeColor = System.Drawing.Color.Black
        Me.txtDesignation.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtDesignation.Location = New System.Drawing.Point(9, 260)
        Me.txtDesignation.Name = "txtDesignation"
        Me.txtDesignation.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtDesignation.PlaceholderText = ""
        Me.txtDesignation.SelectedText = ""
        Me.txtDesignation.Size = New System.Drawing.Size(262, 22)
        Me.txtDesignation.TabIndex = 126
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(9, 237)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(59, 15)
        Me.Guna2HtmlLabel3.TabIndex = 125
        Me.Guna2HtmlLabel3.Text = "Designation"
        '
        'txtFirstName
        '
        Me.txtFirstName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtFirstName.BorderRadius = 5
        Me.txtFirstName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFirstName.DefaultText = ""
        Me.txtFirstName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFirstName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFirstName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFirstName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFirstName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFirstName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFirstName.ForeColor = System.Drawing.Color.Black
        Me.txtFirstName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFirstName.Location = New System.Drawing.Point(9, 209)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtFirstName.PlaceholderText = ""
        Me.txtFirstName.SelectedText = ""
        Me.txtFirstName.Size = New System.Drawing.Size(262, 22)
        Me.txtFirstName.TabIndex = 124
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(9, 186)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(53, 15)
        Me.Guna2HtmlLabel2.TabIndex = 123
        Me.Guna2HtmlLabel2.Text = "First Name"
        '
        'txtLastName
        '
        Me.txtLastName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtLastName.BorderRadius = 5
        Me.txtLastName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLastName.DefaultText = ""
        Me.txtLastName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtLastName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtLastName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLastName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLastName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtLastName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtLastName.ForeColor = System.Drawing.Color.Black
        Me.txtLastName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtLastName.Location = New System.Drawing.Point(9, 158)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtLastName.PlaceholderText = ""
        Me.txtLastName.SelectedText = ""
        Me.txtLastName.Size = New System.Drawing.Size(262, 22)
        Me.txtLastName.TabIndex = 122
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(9, 135)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(54, 15)
        Me.Guna2HtmlLabel1.TabIndex = 121
        Me.Guna2HtmlLabel1.Text = "Last Name"
        '
        'btnAddUser
        '
        Me.btnAddUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAddUser.BackColor = System.Drawing.Color.Transparent
        Me.btnAddUser.BorderColor = System.Drawing.Color.Transparent
        Me.btnAddUser.BorderRadius = 5
        Me.btnAddUser.BorderThickness = 1
        Me.btnAddUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddUser.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnAddUser.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAddUser.ForeColor = System.Drawing.Color.White
        Me.btnAddUser.Location = New System.Drawing.Point(3, 504)
        Me.btnAddUser.Name = "btnAddUser"
        Me.btnAddUser.Size = New System.Drawing.Size(268, 27)
        Me.btnAddUser.TabIndex = 12
        Me.btnAddUser.Text = "Add User"
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSearch.BackColor = System.Drawing.Color.Transparent
        Me.btnSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnSearch.BorderRadius = 5
        Me.btnSearch.BorderThickness = 1
        Me.btnSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(945, 51)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(109, 22)
        Me.btnSearch.TabIndex = 9
        Me.btnSearch.Text = "Filter"
        '
        'lblEmpNo
        '
        Me.lblEmpNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblEmpNo.BackColor = System.Drawing.Color.Transparent
        Me.lblEmpNo.Location = New System.Drawing.Point(277, 56)
        Me.lblEmpNo.Name = "lblEmpNo"
        Me.lblEmpNo.Size = New System.Drawing.Size(66, 15)
        Me.lblEmpNo.TabIndex = 7
        Me.lblEmpNo.Text = "Employee No"
        '
        'btnRemoveUser
        '
        Me.btnRemoveUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnRemoveUser.BackColor = System.Drawing.Color.Transparent
        Me.btnRemoveUser.BorderColor = System.Drawing.Color.Transparent
        Me.btnRemoveUser.BorderRadius = 5
        Me.btnRemoveUser.BorderThickness = 1
        Me.btnRemoveUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRemoveUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRemoveUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRemoveUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRemoveUser.Enabled = False
        Me.btnRemoveUser.FillColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnRemoveUser.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRemoveUser.ForeColor = System.Drawing.Color.White
        Me.btnRemoveUser.Location = New System.Drawing.Point(3, 570)
        Me.btnRemoveUser.Name = "btnRemoveUser"
        Me.btnRemoveUser.Size = New System.Drawing.Size(268, 27)
        Me.btnRemoveUser.TabIndex = 6
        Me.btnRemoveUser.Text = "Remove User"
        '
        'btnUpdateUser
        '
        Me.btnUpdateUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUpdateUser.BackColor = System.Drawing.Color.Transparent
        Me.btnUpdateUser.BorderColor = System.Drawing.Color.Transparent
        Me.btnUpdateUser.BorderRadius = 5
        Me.btnUpdateUser.BorderThickness = 1
        Me.btnUpdateUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdateUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdateUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUpdateUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUpdateUser.Enabled = False
        Me.btnUpdateUser.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnUpdateUser.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnUpdateUser.ForeColor = System.Drawing.Color.White
        Me.btnUpdateUser.Location = New System.Drawing.Point(3, 537)
        Me.btnUpdateUser.Name = "btnUpdateUser"
        Me.btnUpdateUser.Size = New System.Drawing.Size(268, 27)
        Me.btnUpdateUser.TabIndex = 5
        Me.btnUpdateUser.Text = "Update User"
        '
        'txtEmpNo
        '
        Me.txtEmpNo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtEmpNo.BorderRadius = 5
        Me.txtEmpNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEmpNo.DefaultText = ""
        Me.txtEmpNo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEmpNo.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEmpNo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEmpNo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEmpNo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEmpNo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEmpNo.ForeColor = System.Drawing.Color.Black
        Me.txtEmpNo.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEmpNo.Location = New System.Drawing.Point(9, 107)
        Me.txtEmpNo.Name = "txtEmpNo"
        Me.txtEmpNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtEmpNo.PlaceholderText = ""
        Me.txtEmpNo.SelectedText = ""
        Me.txtEmpNo.Size = New System.Drawing.Size(262, 22)
        Me.txtEmpNo.TabIndex = 2
        '
        'lblEmpID
        '
        Me.lblEmpID.BackColor = System.Drawing.Color.Transparent
        Me.lblEmpID.Location = New System.Drawing.Point(9, 84)
        Me.lblEmpID.Name = "lblEmpID"
        Me.lblEmpID.Size = New System.Drawing.Size(66, 15)
        Me.lblEmpID.TabIndex = 1
        Me.lblEmpID.Text = "Employee No"
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 0
        '
        'txtSearchEmpNo
        '
        Me.txtSearchEmpNo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtSearchEmpNo.BorderRadius = 5
        Me.txtSearchEmpNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearchEmpNo.DefaultText = ""
        Me.txtSearchEmpNo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSearchEmpNo.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSearchEmpNo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearchEmpNo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearchEmpNo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearchEmpNo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSearchEmpNo.ForeColor = System.Drawing.Color.Black
        Me.txtSearchEmpNo.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearchEmpNo.Location = New System.Drawing.Point(349, 51)
        Me.txtSearchEmpNo.Name = "txtSearchEmpNo"
        Me.txtSearchEmpNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtSearchEmpNo.PlaceholderText = ""
        Me.txtSearchEmpNo.SelectedText = ""
        Me.txtSearchEmpNo.Size = New System.Drawing.Size(262, 22)
        Me.txtSearchEmpNo.TabIndex = 137
        '
        'frmUserMaintenance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmUserMaintenance"
        Me.Text = "Account Management"
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.txtSearchLastName.ResumeLayout(False)
        Me.txtSearchLastName.PerformLayout()
        CType(Me.dgManageUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2MessageDialog1 As Guna.UI2.WinForms.Guna2MessageDialog
    Friend WithEvents bwUserMaintenance As System.ComponentModel.BackgroundWorker
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents txtSearchLastName As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents btnAddUser As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblEmpNo As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnRemoveUser As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpdateUser As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtEmpNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEmpID As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtDesignation As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtFirstName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtLastName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel4 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents cboClassfication As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Guna2HtmlLabel6 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cboSearchUtype As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dgManageUser As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents txtSearchEmpNo As Guna.UI2.WinForms.Guna2TextBox
End Class
