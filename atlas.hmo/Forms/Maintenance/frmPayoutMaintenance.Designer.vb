<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPayoutMaintenance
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
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Elipse2 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.btnRefresh = New Guna.UI2.WinForms.Guna2Button()
        Me.cboYear = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dgManagePayout = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnAddPayout = New Guna.UI2.WinForms.Guna2Button()
        Me.txtId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.Year = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnRemove = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.txtDatePicker = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.lblPayoutDate = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtIteration = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblIteration = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.subFormBodyPanel.SuspendLayout()
        Me.Guna2GroupBox1.SuspendLayout()
        CType(Me.dgManagePayout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 15
        Me.Guna2Elipse1.TargetControl = Me
        '
        'subFormHeaderPanel
        '
        Me.subFormHeaderPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.subFormHeaderPanel.BackColor = System.Drawing.Color.White
        Me.subFormHeaderPanel.Location = New System.Drawing.Point(-1, 0)
        Me.subFormHeaderPanel.Name = "subFormHeaderPanel"
        Me.subFormHeaderPanel.Size = New System.Drawing.Size(1066, 71)
        Me.subFormHeaderPanel.TabIndex = 2
        '
        'Guna2Elipse2
        '
        Me.Guna2Elipse2.BorderRadius = 0
        '
        'subFormBodyPanel
        '
        Me.subFormBodyPanel.AutoScroll = True
        Me.subFormBodyPanel.BackColor = System.Drawing.Color.White
        Me.subFormBodyPanel.Controls.Add(Me.Guna2GroupBox1)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 71)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1062, 538)
        Me.subFormBodyPanel.TabIndex = 3
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GroupBox1.Controls.Add(Me.btnRefresh)
        Me.Guna2GroupBox1.Controls.Add(Me.cboYear)
        Me.Guna2GroupBox1.Controls.Add(Me.dgManagePayout)
        Me.Guna2GroupBox1.Controls.Add(Me.btnAddPayout)
        Me.Guna2GroupBox1.Controls.Add(Me.txtId)
        Me.Guna2GroupBox1.Controls.Add(Me.btnSearch)
        Me.Guna2GroupBox1.Controls.Add(Me.Year)
        Me.Guna2GroupBox1.Controls.Add(Me.btnRemove)
        Me.Guna2GroupBox1.Controls.Add(Me.btnSave)
        Me.Guna2GroupBox1.Controls.Add(Me.txtDatePicker)
        Me.Guna2GroupBox1.Controls.Add(Me.lblPayoutDate)
        Me.Guna2GroupBox1.Controls.Add(Me.txtIteration)
        Me.Guna2GroupBox1.Controls.Add(Me.lblIteration)
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.Black
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(3, 0)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(1056, 535)
        Me.Guna2GroupBox1.TabIndex = 3
        Me.Guna2GroupBox1.Text = "Manage Payout Date"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.BackColor = System.Drawing.Color.Transparent
        Me.btnRefresh.BorderColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnRefresh.BorderRadius = 5
        Me.btnRefresh.BorderThickness = 1
        Me.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRefresh.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRefresh.ForeColor = System.Drawing.Color.White
        Me.btnRefresh.Location = New System.Drawing.Point(942, 51)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(109, 22)
        Me.btnRefresh.TabIndex = 121
        Me.btnRefresh.Text = "Refresh"
        '
        'cboYear
        '
        Me.cboYear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboYear.BackColor = System.Drawing.Color.Transparent
        Me.cboYear.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.cboYear.BorderRadius = 5
        Me.cboYear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cboYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboYear.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboYear.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.cboYear.ForeColor = System.Drawing.Color.Black
        Me.cboYear.ItemHeight = 16
        Me.cboYear.Location = New System.Drawing.Point(427, 51)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(394, 22)
        Me.cboYear.TabIndex = 120
        '
        'dgManagePayout
        '
        Me.dgManagePayout.AllowUserToAddRows = False
        Me.dgManagePayout.AllowUserToDeleteRows = False
        Me.dgManagePayout.AllowUserToResizeColumns = False
        Me.dgManagePayout.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgManagePayout.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgManagePayout.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgManagePayout.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgManagePayout.BackgroundColor = System.Drawing.Color.White
        Me.dgManagePayout.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgManagePayout.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgManagePayout.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgManagePayout.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgManagePayout.ColumnHeadersHeight = 21
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgManagePayout.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgManagePayout.EnableHeadersVisualStyles = False
        Me.dgManagePayout.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgManagePayout.Location = New System.Drawing.Point(277, 79)
        Me.dgManagePayout.Name = "dgManagePayout"
        Me.dgManagePayout.ReadOnly = True
        Me.dgManagePayout.RowHeadersVisible = False
        Me.dgManagePayout.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgManagePayout.Size = New System.Drawing.Size(774, 447)
        Me.dgManagePayout.TabIndex = 13
        Me.dgManagePayout.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        Me.dgManagePayout.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgManagePayout.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgManagePayout.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgManagePayout.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgManagePayout.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgManagePayout.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgManagePayout.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgManagePayout.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dgManagePayout.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgManagePayout.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgManagePayout.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgManagePayout.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgManagePayout.ThemeStyle.HeaderStyle.Height = 21
        Me.dgManagePayout.ThemeStyle.ReadOnly = True
        Me.dgManagePayout.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgManagePayout.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgManagePayout.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgManagePayout.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgManagePayout.ThemeStyle.RowsStyle.Height = 22
        Me.dgManagePayout.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.dgManagePayout.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'btnAddPayout
        '
        Me.btnAddPayout.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAddPayout.BackColor = System.Drawing.Color.Transparent
        Me.btnAddPayout.BorderColor = System.Drawing.Color.Transparent
        Me.btnAddPayout.BorderRadius = 5
        Me.btnAddPayout.BorderThickness = 1
        Me.btnAddPayout.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPayout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPayout.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddPayout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddPayout.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnAddPayout.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAddPayout.ForeColor = System.Drawing.Color.White
        Me.btnAddPayout.Location = New System.Drawing.Point(3, 433)
        Me.btnAddPayout.Name = "btnAddPayout"
        Me.btnAddPayout.Size = New System.Drawing.Size(268, 27)
        Me.btnAddPayout.TabIndex = 12
        Me.btnAddPayout.Text = "Add Payout Date"
        '
        'txtId
        '
        Me.txtId.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(159, Byte), Integer))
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
        Me.txtId.Location = New System.Drawing.Point(9, 170)
        Me.txtId.Name = "txtId"
        Me.txtId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtId.PlaceholderText = ""
        Me.txtId.SelectedText = ""
        Me.txtId.Size = New System.Drawing.Size(262, 27)
        Me.txtId.TabIndex = 11
        Me.txtId.Visible = False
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
        Me.btnSearch.Location = New System.Drawing.Point(827, 51)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(109, 22)
        Me.btnSearch.TabIndex = 9
        Me.btnSearch.Text = "Filter"
        '
        'Year
        '
        Me.Year.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Year.BackColor = System.Drawing.Color.Transparent
        Me.Year.Location = New System.Drawing.Point(396, 58)
        Me.Year.Name = "Year"
        Me.Year.Size = New System.Drawing.Size(25, 15)
        Me.Year.TabIndex = 7
        Me.Year.Text = "Year"
        '
        'btnRemove
        '
        Me.btnRemove.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnRemove.BackColor = System.Drawing.Color.Transparent
        Me.btnRemove.BorderColor = System.Drawing.Color.Transparent
        Me.btnRemove.BorderRadius = 5
        Me.btnRemove.BorderThickness = 1
        Me.btnRemove.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRemove.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRemove.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRemove.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRemove.Enabled = False
        Me.btnRemove.FillColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnRemove.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRemove.ForeColor = System.Drawing.Color.White
        Me.btnRemove.Location = New System.Drawing.Point(3, 499)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(268, 27)
        Me.btnRemove.TabIndex = 6
        Me.btnRemove.Text = "Remove Payout Date"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.BackColor = System.Drawing.Color.Transparent
        Me.btnSave.BorderColor = System.Drawing.Color.Transparent
        Me.btnSave.BorderRadius = 5
        Me.btnSave.BorderThickness = 1
        Me.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSave.Enabled = False
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(3, 466)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(268, 27)
        Me.btnSave.TabIndex = 5
        Me.btnSave.Text = "Update Payout Date"
        '
        'txtDatePicker
        '
        Me.txtDatePicker.BorderColor = System.Drawing.Color.Transparent
        Me.txtDatePicker.BorderRadius = 5
        Me.txtDatePicker.BorderThickness = 1
        Me.txtDatePicker.Checked = True
        Me.txtDatePicker.FillColor = System.Drawing.Color.White
        Me.txtDatePicker.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDatePicker.Location = New System.Drawing.Point(9, 137)
        Me.txtDatePicker.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.txtDatePicker.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.txtDatePicker.Name = "txtDatePicker"
        Me.txtDatePicker.Size = New System.Drawing.Size(262, 22)
        Me.txtDatePicker.TabIndex = 4
        Me.txtDatePicker.Value = New Date(2022, 6, 14, 1, 13, 35, 900)
        '
        'lblPayoutDate
        '
        Me.lblPayoutDate.BackColor = System.Drawing.Color.Transparent
        Me.lblPayoutDate.Location = New System.Drawing.Point(9, 116)
        Me.lblPayoutDate.Name = "lblPayoutDate"
        Me.lblPayoutDate.Size = New System.Drawing.Size(62, 15)
        Me.lblPayoutDate.TabIndex = 3
        Me.lblPayoutDate.Text = "Payout Date"
        '
        'txtIteration
        '
        Me.txtIteration.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtIteration.BorderRadius = 5
        Me.txtIteration.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtIteration.DefaultText = "-- Auto Create --"
        Me.txtIteration.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtIteration.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtIteration.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtIteration.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtIteration.Enabled = False
        Me.txtIteration.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtIteration.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtIteration.ForeColor = System.Drawing.Color.Black
        Me.txtIteration.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtIteration.Location = New System.Drawing.Point(9, 81)
        Me.txtIteration.Name = "txtIteration"
        Me.txtIteration.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtIteration.PlaceholderText = ""
        Me.txtIteration.ReadOnly = True
        Me.txtIteration.SelectedText = ""
        Me.txtIteration.Size = New System.Drawing.Size(262, 22)
        Me.txtIteration.TabIndex = 2
        '
        'lblIteration
        '
        Me.lblIteration.BackColor = System.Drawing.Color.Transparent
        Me.lblIteration.Location = New System.Drawing.Point(9, 58)
        Me.lblIteration.Name = "lblIteration"
        Me.lblIteration.Size = New System.Drawing.Size(41, 15)
        Me.lblIteration.TabIndex = 1
        Me.lblIteration.Text = "Iteration"
        '
        'frmPayoutMaintenance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 613)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPayoutMaintenance"
        Me.Text = "Payout Maintenance"
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        CType(Me.dgManagePayout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse2 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents txtIteration As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblIteration As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtDatePicker As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents lblPayoutDate As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnRemove As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Year As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnAddPayout As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgManagePayout As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents cboYear As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnRefresh As Guna.UI2.WinForms.Guna2Button
End Class
