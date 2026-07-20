<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmActualDeductionReport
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Guna2MessageDialog1 = New Guna.UI2.WinForms.Guna2MessageDialog()
        Me.bwEnrollment = New System.ComponentModel.BackgroundWorker()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Guna2HtmlLabel5 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel4 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.dgReportRows = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.DeductionTab = New Guna.UI2.WinForms.Guna2TabControl()
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnGenerate = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtEmpNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgReportRows, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DeductionTab.SuspendLayout()
        Me.subFormBodyPanel.SuspendLayout()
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
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.Guna2HtmlLabel5)
        Me.TabPage1.Controls.Add(Me.Guna2HtmlLabel4)
        Me.TabPage1.Controls.Add(Me.dgReportRows)
        Me.TabPage1.Location = New System.Drawing.Point(4, 39)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1040, 510)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = " Rows"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'Guna2HtmlLabel5
        '
        Me.Guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel5.Location = New System.Drawing.Point(40, 6)
        Me.Guna2HtmlLabel5.Name = "Guna2HtmlLabel5"
        Me.Guna2HtmlLabel5.Size = New System.Drawing.Size(272, 15)
        Me.Guna2HtmlLabel5.TabIndex = 16
        Me.Guna2HtmlLabel5.Text = "The table can display up to 1000 search results only."
        '
        'Guna2HtmlLabel4
        '
        Me.Guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel4.Location = New System.Drawing.Point(4, 6)
        Me.Guna2HtmlLabel4.Name = "Guna2HtmlLabel4"
        Me.Guna2HtmlLabel4.Size = New System.Drawing.Size(32, 15)
        Me.Guna2HtmlLabel4.TabIndex = 15
        Me.Guna2HtmlLabel4.Text = "Note:"
        '
        'dgReportRows
        '
        Me.dgReportRows.AllowUserToAddRows = False
        Me.dgReportRows.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgReportRows.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgReportRows.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgReportRows.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgReportRows.BackgroundColor = System.Drawing.Color.White
        Me.dgReportRows.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgReportRows.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgReportRows.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgReportRows.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgReportRows.ColumnHeadersHeight = 21
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgReportRows.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgReportRows.EnableHeadersVisualStyles = False
        Me.dgReportRows.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgReportRows.Location = New System.Drawing.Point(3, 32)
        Me.dgReportRows.Name = "dgReportRows"
        Me.dgReportRows.ReadOnly = True
        Me.dgReportRows.RowHeadersVisible = False
        Me.dgReportRows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgReportRows.Size = New System.Drawing.Size(1034, 475)
        Me.dgReportRows.TabIndex = 2
        Me.dgReportRows.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        Me.dgReportRows.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgReportRows.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgReportRows.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgReportRows.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgReportRows.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgReportRows.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgReportRows.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgReportRows.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dgReportRows.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgReportRows.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgReportRows.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgReportRows.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgReportRows.ThemeStyle.HeaderStyle.Height = 21
        Me.dgReportRows.ThemeStyle.ReadOnly = True
        Me.dgReportRows.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgReportRows.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgReportRows.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgReportRows.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgReportRows.ThemeStyle.RowsStyle.Height = 22
        Me.dgReportRows.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.dgReportRows.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'DeductionTab
        '
        Me.DeductionTab.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DeductionTab.Controls.Add(Me.TabPage1)
        Me.DeductionTab.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DeductionTab.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DeductionTab.ItemSize = New System.Drawing.Size(110, 35)
        Me.DeductionTab.Location = New System.Drawing.Point(12, 50)
        Me.DeductionTab.Name = "DeductionTab"
        Me.DeductionTab.SelectedIndex = 0
        Me.DeductionTab.Size = New System.Drawing.Size(1048, 553)
        Me.DeductionTab.TabButtonHoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.DeductionTab.TabButtonHoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.DeductionTab.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonIdleState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.DeductionTab.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.DeductionTab.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonSelectedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.DeductionTab.TabButtonSelectedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.DeductionTab.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.DeductionTab.TabButtonSize = New System.Drawing.Size(110, 35)
        Me.DeductionTab.TabIndex = 1
        Me.DeductionTab.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.DeductionTab.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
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
        Me.subFormBodyPanel.Controls.Add(Me.txtEmpNo)
        Me.subFormBodyPanel.Controls.Add(Me.Guna2HtmlLabel1)
        Me.subFormBodyPanel.Controls.Add(Me.dtpEndDate)
        Me.subFormBodyPanel.Controls.Add(Me.Guna2HtmlLabel3)
        Me.subFormBodyPanel.Controls.Add(Me.dtpStartDate)
        Me.subFormBodyPanel.Controls.Add(Me.Guna2HtmlLabel2)
        Me.subFormBodyPanel.Controls.Add(Me.btnGenerate)
        Me.subFormBodyPanel.Controls.Add(Me.btnSearch)
        Me.subFormBodyPanel.Controls.Add(Me.DeductionTab)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 63)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 606)
        Me.subFormBodyPanel.TabIndex = 3
        '
        'dtpEndDate
        '
        Me.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpEndDate.Location = New System.Drawing.Point(508, 15)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New System.Drawing.Size(113, 20)
        Me.dtpEndDate.TabIndex = 147
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(449, 15)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(54, 17)
        Me.Guna2HtmlLabel3.TabIndex = 146
        Me.Guna2HtmlLabel3.Text = "End Date:"
        '
        'dtpStartDate
        '
        Me.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpStartDate.Location = New System.Drawing.Point(321, 15)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New System.Drawing.Size(113, 20)
        Me.dtpStartDate.TabIndex = 145
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(256, 15)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(59, 17)
        Me.Guna2HtmlLabel2.TabIndex = 144
        Me.Guna2HtmlLabel2.Text = "Start Date:"
        '
        'btnGenerate
        '
        Me.btnGenerate.BorderRadius = 10
        Me.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerate.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnGenerate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnGenerate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnGenerate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnGenerate.FillColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.btnGenerate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnGenerate.ForeColor = System.Drawing.Color.White
        Me.btnGenerate.Location = New System.Drawing.Point(755, 10)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(109, 27)
        Me.btnGenerate.TabIndex = 142
        Me.btnGenerate.Text = "Download"
        '
        'btnSearch
        '
        Me.btnSearch.BorderRadius = 10
        Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.btnSearch.Location = New System.Drawing.Point(640, 10)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(109, 27)
        Me.btnSearch.TabIndex = 143
        Me.btnSearch.Text = "Search"
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 0
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(12, 13)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(77, 17)
        Me.Guna2HtmlLabel1.TabIndex = 148
        Me.Guna2HtmlLabel1.Text = "Employee No:"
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
        Me.txtEmpNo.Location = New System.Drawing.Point(95, 13)
        Me.txtEmpNo.Name = "txtEmpNo"
        Me.txtEmpNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtEmpNo.PlaceholderText = ""
        Me.txtEmpNo.SelectedText = ""
        Me.txtEmpNo.Size = New System.Drawing.Size(155, 22)
        Me.txtEmpNo.TabIndex = 149
        '
        'frmActualDeductionReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmActualDeductionReport"
        Me.Text = "Actual Deduction Report"
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.dgReportRows, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DeductionTab.ResumeLayout(False)
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.subFormBodyPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2MessageDialog1 As Guna.UI2.WinForms.Guna2MessageDialog
    Friend WithEvents bwEnrollment As System.ComponentModel.BackgroundWorker
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents dgReportRows As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents DeductionTab As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnGenerate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2HtmlLabel5 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel4 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtEmpNo As Guna.UI2.WinForms.Guna2TextBox
End Class
