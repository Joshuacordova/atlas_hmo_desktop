<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPayrollInput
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Elipse2 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnApplyRecords = New Guna.UI2.WinForms.Guna2Button()
        Me.PayrollTabControl = New Guna.UI2.WinForms.Guna2TabControl()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.dgUpload = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnTemplateSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtTemplateSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.dgException = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnExceptionSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtExceptionsSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnExport = New Guna.UI2.WinForms.Guna2Button()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.dgProcess = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnProcessedSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtProcessedSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnUploadTemplate = New Guna.UI2.WinForms.Guna2Button()
        Me.btnList = New Guna.UI2.WinForms.Guna2Button()
        Me.btnGenerateTemplate = New Guna.UI2.WinForms.Guna2Button()
        Me.bwSave = New System.ComponentModel.BackgroundWorker()
        Me.bwPayrollInput = New System.ComponentModel.BackgroundWorker()
        Me.subFormBodyPanel.SuspendLayout()
        Me.PayrollTabControl.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        CType(Me.dgUpload, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgProcess, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.subFormHeaderPanel.Size = New System.Drawing.Size(1063, 58)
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
        Me.subFormBodyPanel.Controls.Add(Me.btnApplyRecords)
        Me.subFormBodyPanel.Controls.Add(Me.PayrollTabControl)
        Me.subFormBodyPanel.Controls.Add(Me.btnUploadTemplate)
        Me.subFormBodyPanel.Controls.Add(Me.btnList)
        Me.subFormBodyPanel.Controls.Add(Me.btnGenerateTemplate)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 58)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 613)
        Me.subFormBodyPanel.TabIndex = 3
        '
        'btnApplyRecords
        '
        Me.btnApplyRecords.BorderRadius = 10
        Me.btnApplyRecords.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnApplyRecords.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnApplyRecords.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnApplyRecords.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnApplyRecords.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnApplyRecords.FillColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnApplyRecords.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnApplyRecords.ForeColor = System.Drawing.Color.White
        Me.btnApplyRecords.Location = New System.Drawing.Point(299, 8)
        Me.btnApplyRecords.Name = "btnApplyRecords"
        Me.btnApplyRecords.Size = New System.Drawing.Size(135, 31)
        Me.btnApplyRecords.TabIndex = 126
        Me.btnApplyRecords.Text = "Save to database"
        '
        'PayrollTabControl
        '
        Me.PayrollTabControl.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PayrollTabControl.Controls.Add(Me.TabPage3)
        Me.PayrollTabControl.Controls.Add(Me.TabPage2)
        Me.PayrollTabControl.Controls.Add(Me.TabPage1)
        Me.PayrollTabControl.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PayrollTabControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PayrollTabControl.ItemSize = New System.Drawing.Size(110, 35)
        Me.PayrollTabControl.Location = New System.Drawing.Point(8, 49)
        Me.PayrollTabControl.Name = "PayrollTabControl"
        Me.PayrollTabControl.SelectedIndex = 0
        Me.PayrollTabControl.Size = New System.Drawing.Size(1043, 561)
        Me.PayrollTabControl.TabButtonHoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.PayrollTabControl.TabButtonHoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.PayrollTabControl.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonIdleState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.PayrollTabControl.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.PayrollTabControl.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonSelectedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.PayrollTabControl.TabButtonSelectedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.PayrollTabControl.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.PayrollTabControl.TabButtonSize = New System.Drawing.Size(110, 35)
        Me.PayrollTabControl.TabIndex = 125
        Me.PayrollTabControl.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.PayrollTabControl.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.dgUpload)
        Me.TabPage3.Controls.Add(Me.btnTemplateSearch)
        Me.TabPage3.Controls.Add(Me.txtTemplateSearch)
        Me.TabPage3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabPage3.Location = New System.Drawing.Point(4, 39)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(1035, 518)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Template rows"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'dgUpload
        '
        Me.dgUpload.AllowUserToAddRows = False
        Me.dgUpload.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.dgUpload.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgUpload.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgUpload.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgUpload.BackgroundColor = System.Drawing.Color.White
        Me.dgUpload.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgUpload.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgUpload.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgUpload.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgUpload.ColumnHeadersHeight = 21
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgUpload.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgUpload.EnableHeadersVisualStyles = False
        Me.dgUpload.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgUpload.Location = New System.Drawing.Point(3, 39)
        Me.dgUpload.Name = "dgUpload"
        Me.dgUpload.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgUpload.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgUpload.RowHeadersVisible = False
        Me.dgUpload.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgUpload.Size = New System.Drawing.Size(1029, 477)
        Me.dgUpload.TabIndex = 11
        Me.dgUpload.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgUpload.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgUpload.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgUpload.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgUpload.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgUpload.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgUpload.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgUpload.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgUpload.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgUpload.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgUpload.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgUpload.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgUpload.ThemeStyle.HeaderStyle.Height = 21
        Me.dgUpload.ThemeStyle.ReadOnly = True
        Me.dgUpload.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgUpload.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgUpload.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgUpload.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgUpload.ThemeStyle.RowsStyle.Height = 22
        Me.dgUpload.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgUpload.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'btnTemplateSearch
        '
        Me.btnTemplateSearch.BorderRadius = 10
        Me.btnTemplateSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTemplateSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnTemplateSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnTemplateSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTemplateSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnTemplateSearch.Enabled = False
        Me.btnTemplateSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnTemplateSearch.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.btnTemplateSearch.ForeColor = System.Drawing.Color.White
        Me.btnTemplateSearch.Location = New System.Drawing.Point(146, 5)
        Me.btnTemplateSearch.Name = "btnTemplateSearch"
        Me.btnTemplateSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnTemplateSearch.TabIndex = 10
        Me.btnTemplateSearch.Text = "Search"
        '
        'txtTemplateSearch
        '
        Me.txtTemplateSearch.BorderRadius = 10
        Me.txtTemplateSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtTemplateSearch.DefaultText = ""
        Me.txtTemplateSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtTemplateSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtTemplateSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtTemplateSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtTemplateSearch.Enabled = False
        Me.txtTemplateSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTemplateSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtTemplateSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTemplateSearch.Location = New System.Drawing.Point(6, 5)
        Me.txtTemplateSearch.Name = "txtTemplateSearch"
        Me.txtTemplateSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtTemplateSearch.PlaceholderText = "Search"
        Me.txtTemplateSearch.SelectedText = ""
        Me.txtTemplateSearch.Size = New System.Drawing.Size(134, 28)
        Me.txtTemplateSearch.TabIndex = 9
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.dgException)
        Me.TabPage2.Controls.Add(Me.btnExceptionSearch)
        Me.TabPage2.Controls.Add(Me.txtExceptionsSearch)
        Me.TabPage2.Controls.Add(Me.btnExport)
        Me.TabPage2.Location = New System.Drawing.Point(4, 39)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1035, 518)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Exceptions"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'dgException
        '
        Me.dgException.AllowUserToAddRows = False
        Me.dgException.AllowUserToDeleteRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        Me.dgException.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgException.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgException.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgException.BackgroundColor = System.Drawing.Color.White
        Me.dgException.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgException.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgException.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgException.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgException.ColumnHeadersHeight = 21
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgException.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgException.EnableHeadersVisualStyles = False
        Me.dgException.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.Location = New System.Drawing.Point(0, 40)
        Me.dgException.Name = "dgException"
        Me.dgException.ReadOnly = True
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgException.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgException.RowHeadersVisible = False
        Me.dgException.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgException.Size = New System.Drawing.Size(1035, 477)
        Me.dgException.TabIndex = 130
        Me.dgException.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgException.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgException.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgException.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgException.ThemeStyle.HeaderStyle.Height = 21
        Me.dgException.ThemeStyle.ReadOnly = True
        Me.dgException.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgException.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgException.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgException.ThemeStyle.RowsStyle.Height = 22
        Me.dgException.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'btnExceptionSearch
        '
        Me.btnExceptionSearch.BorderRadius = 10
        Me.btnExceptionSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExceptionSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnExceptionSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnExceptionSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnExceptionSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnExceptionSearch.Enabled = False
        Me.btnExceptionSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnExceptionSearch.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.btnExceptionSearch.ForeColor = System.Drawing.Color.White
        Me.btnExceptionSearch.Location = New System.Drawing.Point(146, 5)
        Me.btnExceptionSearch.Name = "btnExceptionSearch"
        Me.btnExceptionSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnExceptionSearch.TabIndex = 129
        Me.btnExceptionSearch.Text = "Search"
        '
        'txtExceptionsSearch
        '
        Me.txtExceptionsSearch.BorderRadius = 10
        Me.txtExceptionsSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtExceptionsSearch.DefaultText = ""
        Me.txtExceptionsSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtExceptionsSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtExceptionsSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtExceptionsSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtExceptionsSearch.Enabled = False
        Me.txtExceptionsSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtExceptionsSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtExceptionsSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtExceptionsSearch.Location = New System.Drawing.Point(6, 5)
        Me.txtExceptionsSearch.Name = "txtExceptionsSearch"
        Me.txtExceptionsSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtExceptionsSearch.PlaceholderText = "Search"
        Me.txtExceptionsSearch.SelectedText = ""
        Me.txtExceptionsSearch.Size = New System.Drawing.Size(134, 28)
        Me.txtExceptionsSearch.TabIndex = 128
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.BorderRadius = 10
        Me.btnExport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExport.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnExport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnExport.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.ForeColor = System.Drawing.Color.White
        Me.btnExport.Location = New System.Drawing.Point(908, 5)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(121, 28)
        Me.btnExport.TabIndex = 3
        Me.btnExport.Text = "Export"
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.dgProcess)
        Me.TabPage1.Controls.Add(Me.btnProcessedSearch)
        Me.TabPage1.Controls.Add(Me.txtProcessedSearch)
        Me.TabPage1.Location = New System.Drawing.Point(4, 39)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1035, 518)
        Me.TabPage1.TabIndex = 3
        Me.TabPage1.Text = "Processed"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'dgProcess
        '
        Me.dgProcess.AllowUserToAddRows = False
        Me.dgProcess.AllowUserToDeleteRows = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        Me.dgProcess.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgProcess.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgProcess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgProcess.BackgroundColor = System.Drawing.Color.White
        Me.dgProcess.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgProcess.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcess.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgProcess.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.dgProcess.ColumnHeadersHeight = 21
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgProcess.DefaultCellStyle = DataGridViewCellStyle11
        Me.dgProcess.EnableHeadersVisualStyles = False
        Me.dgProcess.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcess.Location = New System.Drawing.Point(0, 39)
        Me.dgProcess.Name = "dgProcess"
        Me.dgProcess.ReadOnly = True
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgProcess.RowHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.dgProcess.RowHeadersVisible = False
        Me.dgProcess.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgProcess.Size = New System.Drawing.Size(1035, 477)
        Me.dgProcess.TabIndex = 13
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgProcess.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcess.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcess.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgProcess.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgProcess.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgProcess.ThemeStyle.HeaderStyle.Height = 21
        Me.dgProcess.ThemeStyle.ReadOnly = True
        Me.dgProcess.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcess.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgProcess.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgProcess.ThemeStyle.RowsStyle.Height = 22
        Me.dgProcess.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcess.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'btnProcessedSearch
        '
        Me.btnProcessedSearch.BorderRadius = 10
        Me.btnProcessedSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProcessedSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnProcessedSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnProcessedSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnProcessedSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnProcessedSearch.Enabled = False
        Me.btnProcessedSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnProcessedSearch.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.btnProcessedSearch.ForeColor = System.Drawing.Color.White
        Me.btnProcessedSearch.Location = New System.Drawing.Point(146, 5)
        Me.btnProcessedSearch.Name = "btnProcessedSearch"
        Me.btnProcessedSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnProcessedSearch.TabIndex = 12
        Me.btnProcessedSearch.Text = "Search"
        '
        'txtProcessedSearch
        '
        Me.txtProcessedSearch.BorderRadius = 10
        Me.txtProcessedSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtProcessedSearch.DefaultText = ""
        Me.txtProcessedSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtProcessedSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtProcessedSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProcessedSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProcessedSearch.Enabled = False
        Me.txtProcessedSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProcessedSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProcessedSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProcessedSearch.Location = New System.Drawing.Point(6, 5)
        Me.txtProcessedSearch.Name = "txtProcessedSearch"
        Me.txtProcessedSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtProcessedSearch.PlaceholderText = "Search"
        Me.txtProcessedSearch.SelectedText = ""
        Me.txtProcessedSearch.Size = New System.Drawing.Size(134, 28)
        Me.txtProcessedSearch.TabIndex = 11
        '
        'btnUploadTemplate
        '
        Me.btnUploadTemplate.BorderColor = System.Drawing.Color.White
        Me.btnUploadTemplate.BorderRadius = 10
        Me.btnUploadTemplate.BorderThickness = 1
        Me.btnUploadTemplate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUploadTemplate.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUploadTemplate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUploadTemplate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUploadTemplate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUploadTemplate.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnUploadTemplate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnUploadTemplate.ForeColor = System.Drawing.Color.White
        Me.btnUploadTemplate.Location = New System.Drawing.Point(158, 8)
        Me.btnUploadTemplate.Name = "btnUploadTemplate"
        Me.btnUploadTemplate.Size = New System.Drawing.Size(135, 31)
        Me.btnUploadTemplate.TabIndex = 123
        Me.btnUploadTemplate.Text = "Upload and validate"
        '
        'btnList
        '
        Me.btnList.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnList.BorderRadius = 10
        Me.btnList.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnList.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnList.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnList.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnList.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.btnList.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnList.ForeColor = System.Drawing.Color.White
        Me.btnList.Location = New System.Drawing.Point(912, 8)
        Me.btnList.Name = "btnList"
        Me.btnList.Size = New System.Drawing.Size(135, 31)
        Me.btnList.TabIndex = 127
        Me.btnList.Text = "List of validations"
        '
        'btnGenerateTemplate
        '
        Me.btnGenerateTemplate.BorderColor = System.Drawing.Color.Transparent
        Me.btnGenerateTemplate.BorderRadius = 10
        Me.btnGenerateTemplate.BorderThickness = 1
        Me.btnGenerateTemplate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerateTemplate.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnGenerateTemplate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnGenerateTemplate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnGenerateTemplate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnGenerateTemplate.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnGenerateTemplate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnGenerateTemplate.ForeColor = System.Drawing.Color.White
        Me.btnGenerateTemplate.Location = New System.Drawing.Point(18, 8)
        Me.btnGenerateTemplate.Name = "btnGenerateTemplate"
        Me.btnGenerateTemplate.PressedColor = System.Drawing.Color.Transparent
        Me.btnGenerateTemplate.Size = New System.Drawing.Size(134, 31)
        Me.btnGenerateTemplate.TabIndex = 1
        Me.btnGenerateTemplate.Text = "Get Template"
        '
        'bwSave
        '
        Me.bwSave.WorkerReportsProgress = True
        '
        'bwPayrollInput
        '
        '
        'frmPayrollInput
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPayrollInput"
        Me.Text = "Payroll Input"
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.PayrollTabControl.ResumeLayout(False)
        Me.TabPage3.ResumeLayout(False)
        CType(Me.dgUpload, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage1.ResumeLayout(False)
        CType(Me.dgProcess, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse2 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents btnGenerateTemplate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUploadTemplate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents PayrollTabControl As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents bwSave As System.ComponentModel.BackgroundWorker
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents btnApplyRecords As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnExport As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnList As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTemplateSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtTemplateSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnExceptionSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtExceptionsSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnProcessedSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtProcessedSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents bwPayrollInput As System.ComponentModel.BackgroundWorker
    Friend WithEvents dgUpload As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents dgProcess As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents dgException As Guna.UI2.WinForms.Guna2DataGridView
End Class
