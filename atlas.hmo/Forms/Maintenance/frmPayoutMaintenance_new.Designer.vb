<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPayoutMaintenance_new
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
        Me.bwEnrollment = New System.ComponentModel.BackgroundWorker()
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgManagePayout = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnRefresh = New Guna.UI2.WinForms.Guna2Button()
        Me.cboYear = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblPayoutDate = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtIteration = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblIteration = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnRemove = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnAddPayout = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.txtDatePicker = New System.Windows.Forms.DateTimePicker()
        Me.subFormBodyPanel.SuspendLayout()
        CType(Me.dgManagePayout, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.subFormBodyPanel.Controls.Add(Me.txtDatePicker)
        Me.subFormBodyPanel.Controls.Add(Me.dgManagePayout)
        Me.subFormBodyPanel.Controls.Add(Me.btnRefresh)
        Me.subFormBodyPanel.Controls.Add(Me.cboYear)
        Me.subFormBodyPanel.Controls.Add(Me.txtId)
        Me.subFormBodyPanel.Controls.Add(Me.lblPayoutDate)
        Me.subFormBodyPanel.Controls.Add(Me.txtIteration)
        Me.subFormBodyPanel.Controls.Add(Me.lblIteration)
        Me.subFormBodyPanel.Controls.Add(Me.btnRemove)
        Me.subFormBodyPanel.Controls.Add(Me.btnSave)
        Me.subFormBodyPanel.Controls.Add(Me.btnAddPayout)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 56)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 613)
        Me.subFormBodyPanel.TabIndex = 3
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
        Me.dgManagePayout.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgManagePayout.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgManagePayout.EnableHeadersVisualStyles = False
        Me.dgManagePayout.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgManagePayout.Location = New System.Drawing.Point(209, 35)
        Me.dgManagePayout.Name = "dgManagePayout"
        Me.dgManagePayout.ReadOnly = True
        Me.dgManagePayout.RowHeadersVisible = False
        Me.dgManagePayout.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgManagePayout.Size = New System.Drawing.Size(846, 572)
        Me.dgManagePayout.TabIndex = 124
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
        Me.dgManagePayout.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.Red
        Me.dgManagePayout.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.Transparent
        Me.btnRefresh.BorderColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnRefresh.BorderRadius = 10
        Me.btnRefresh.BorderThickness = 1
        Me.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRefresh.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRefresh.ForeColor = System.Drawing.Color.White
        Me.btnRefresh.Location = New System.Drawing.Point(331, 7)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(74, 22)
        Me.btnRefresh.TabIndex = 123
        Me.btnRefresh.Text = "Refresh"
        '
        'cboYear
        '
        Me.cboYear.BackColor = System.Drawing.Color.Transparent
        Me.cboYear.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.cboYear.BorderRadius = 10
        Me.cboYear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cboYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboYear.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboYear.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.cboYear.ForeColor = System.Drawing.Color.Black
        Me.cboYear.ItemHeight = 16
        Me.cboYear.Location = New System.Drawing.Point(209, 7)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(116, 22)
        Me.cboYear.TabIndex = 121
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
        Me.txtId.Location = New System.Drawing.Point(8, 314)
        Me.txtId.Name = "txtId"
        Me.txtId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtId.PlaceholderText = ""
        Me.txtId.SelectedText = ""
        Me.txtId.Size = New System.Drawing.Size(191, 27)
        Me.txtId.TabIndex = 16
        Me.txtId.Visible = False
        '
        'lblPayoutDate
        '
        Me.lblPayoutDate.BackColor = System.Drawing.Color.Transparent
        Me.lblPayoutDate.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPayoutDate.Location = New System.Drawing.Point(6, 70)
        Me.lblPayoutDate.Name = "lblPayoutDate"
        Me.lblPayoutDate.Size = New System.Drawing.Size(87, 22)
        Me.lblPayoutDate.TabIndex = 14
        Me.lblPayoutDate.Text = "Payout Date"
        '
        'txtIteration
        '
        Me.txtIteration.BorderColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.txtIteration.BorderRadius = 10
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
        Me.txtIteration.Location = New System.Drawing.Point(6, 33)
        Me.txtIteration.Name = "txtIteration"
        Me.txtIteration.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtIteration.PlaceholderText = ""
        Me.txtIteration.ReadOnly = True
        Me.txtIteration.SelectedText = ""
        Me.txtIteration.Size = New System.Drawing.Size(197, 31)
        Me.txtIteration.TabIndex = 13
        '
        'lblIteration
        '
        Me.lblIteration.BackColor = System.Drawing.Color.Transparent
        Me.lblIteration.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIteration.Location = New System.Drawing.Point(8, 7)
        Me.lblIteration.Name = "lblIteration"
        Me.lblIteration.Size = New System.Drawing.Size(66, 23)
        Me.lblIteration.TabIndex = 12
        Me.lblIteration.Text = "Iteration"
        '
        'btnRemove
        '
        Me.btnRemove.BorderRadius = 10
        Me.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemove.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRemove.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRemove.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRemove.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRemove.FillColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnRemove.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnRemove.ForeColor = System.Drawing.Color.White
        Me.btnRemove.Location = New System.Drawing.Point(6, 229)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(197, 31)
        Me.btnRemove.TabIndex = 4
        Me.btnRemove.Text = "Remove"
        '
        'btnSave
        '
        Me.btnSave.BorderRadius = 10
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.btnSave.Location = New System.Drawing.Point(6, 192)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(197, 31)
        Me.btnSave.TabIndex = 5
        Me.btnSave.Text = "Update"
        '
        'btnAddPayout
        '
        Me.btnAddPayout.BorderRadius = 10
        Me.btnAddPayout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddPayout.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPayout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPayout.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddPayout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddPayout.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnAddPayout.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAddPayout.ForeColor = System.Drawing.Color.White
        Me.btnAddPayout.Location = New System.Drawing.Point(6, 155)
        Me.btnAddPayout.Name = "btnAddPayout"
        Me.btnAddPayout.Size = New System.Drawing.Size(197, 31)
        Me.btnAddPayout.TabIndex = 6
        Me.btnAddPayout.Text = "Add new"
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 0
        '
        'txtDatePicker
        '
        Me.txtDatePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDatePicker.Location = New System.Drawing.Point(6, 98)
        Me.txtDatePicker.Name = "txtDatePicker"
        Me.txtDatePicker.Size = New System.Drawing.Size(200, 22)
        Me.txtDatePicker.TabIndex = 125
        '
        'frmPayoutMaintenance_new
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPayoutMaintenance_new"
        Me.Text = "Payout Maintenance"
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.subFormBodyPanel.PerformLayout()
        CType(Me.dgManagePayout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2MessageDialog1 As Guna.UI2.WinForms.Guna2MessageDialog
    Friend WithEvents bwEnrollment As System.ComponentModel.BackgroundWorker
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents btnRemove As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnAddPayout As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblPayoutDate As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtIteration As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblIteration As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents cboYear As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnRefresh As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgManagePayout As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents txtDatePicker As DateTimePicker
End Class
