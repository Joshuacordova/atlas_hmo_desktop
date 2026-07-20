<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDeductions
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
        Me.ActualDeductionTab = New Guna.UI2.WinForms.Guna2TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.dgValidDetails = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnTemplateSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtTemplateSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.dgException = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnExceptionSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtExceptionsSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnExport = New Guna.UI2.WinForms.Guna2Button()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.dgProcess = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnProcessedSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtProcessedSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpload = New Guna.UI2.WinForms.Guna2Button()
        Me.btnList = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTemplate = New Guna.UI2.WinForms.Guna2Button()
        Me.bwActualDeductions = New System.ComponentModel.BackgroundWorker()
        Me.subFormBodyPanel.SuspendLayout()
        Me.ActualDeductionTab.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgValidDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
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
        Me.subFormBodyPanel.Controls.Add(Me.ActualDeductionTab)
        Me.subFormBodyPanel.Controls.Add(Me.btnSave)
        Me.subFormBodyPanel.Controls.Add(Me.btnUpload)
        Me.subFormBodyPanel.Controls.Add(Me.btnList)
        Me.subFormBodyPanel.Controls.Add(Me.btnTemplate)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 69)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 600)
        Me.subFormBodyPanel.TabIndex = 3
        '
        'ActualDeductionTab
        '
        Me.ActualDeductionTab.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ActualDeductionTab.Controls.Add(Me.TabPage1)
        Me.ActualDeductionTab.Controls.Add(Me.TabPage2)
        Me.ActualDeductionTab.Controls.Add(Me.TabPage3)
        Me.ActualDeductionTab.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ActualDeductionTab.ItemSize = New System.Drawing.Size(110, 35)
        Me.ActualDeductionTab.Location = New System.Drawing.Point(0, 40)
        Me.ActualDeductionTab.Name = "ActualDeductionTab"
        Me.ActualDeductionTab.SelectedIndex = 0
        Me.ActualDeductionTab.Size = New System.Drawing.Size(1060, 557)
        Me.ActualDeductionTab.TabButtonHoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.ActualDeductionTab.TabButtonHoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.ActualDeductionTab.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonIdleState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.ActualDeductionTab.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.ActualDeductionTab.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonSelectedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.ActualDeductionTab.TabButtonSelectedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.ActualDeductionTab.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.ActualDeductionTab.TabButtonSize = New System.Drawing.Size(110, 35)
        Me.ActualDeductionTab.TabIndex = 4
        Me.ActualDeductionTab.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ActualDeductionTab.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.dgValidDetails)
        Me.TabPage1.Controls.Add(Me.btnTemplateSearch)
        Me.TabPage1.Controls.Add(Me.txtTemplateSearch)
        Me.TabPage1.Location = New System.Drawing.Point(4, 39)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1052, 514)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Template Rows"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'dgValidDetails
        '
        Me.dgValidDetails.AllowUserToAddRows = False
        Me.dgValidDetails.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.dgValidDetails.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgValidDetails.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgValidDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgValidDetails.BackgroundColor = System.Drawing.Color.White
        Me.dgValidDetails.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgValidDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgValidDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgValidDetails.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgValidDetails.ColumnHeadersHeight = 21
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgValidDetails.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgValidDetails.EnableHeadersVisualStyles = False
        Me.dgValidDetails.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgValidDetails.Location = New System.Drawing.Point(0, 44)
        Me.dgValidDetails.Name = "dgValidDetails"
        Me.dgValidDetails.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgValidDetails.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgValidDetails.RowHeadersVisible = False
        Me.dgValidDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgValidDetails.Size = New System.Drawing.Size(1051, 477)
        Me.dgValidDetails.TabIndex = 12
        Me.dgValidDetails.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgValidDetails.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgValidDetails.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgValidDetails.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgValidDetails.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgValidDetails.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgValidDetails.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgValidDetails.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgValidDetails.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgValidDetails.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgValidDetails.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgValidDetails.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgValidDetails.ThemeStyle.HeaderStyle.Height = 21
        Me.dgValidDetails.ThemeStyle.ReadOnly = True
        Me.dgValidDetails.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgValidDetails.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgValidDetails.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgValidDetails.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgValidDetails.ThemeStyle.RowsStyle.Height = 22
        Me.dgValidDetails.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgValidDetails.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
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
        Me.btnTemplateSearch.Location = New System.Drawing.Point(195, 6)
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
        Me.txtTemplateSearch.Location = New System.Drawing.Point(8, 6)
        Me.txtTemplateSearch.Name = "txtTemplateSearch"
        Me.txtTemplateSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtTemplateSearch.PlaceholderText = "Search"
        Me.txtTemplateSearch.SelectedText = ""
        Me.txtTemplateSearch.Size = New System.Drawing.Size(181, 28)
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
        Me.TabPage2.Size = New System.Drawing.Size(1052, 514)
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
        Me.dgException.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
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
        Me.dgException.Location = New System.Drawing.Point(1, 37)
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
        Me.dgException.Size = New System.Drawing.Size(1051, 477)
        Me.dgException.TabIndex = 15
        Me.dgException.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgException.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgException.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgException.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgException.ThemeStyle.HeaderStyle.Height = 21
        Me.dgException.ThemeStyle.ReadOnly = True
        Me.dgException.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgException.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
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
        Me.btnExceptionSearch.Location = New System.Drawing.Point(195, 6)
        Me.btnExceptionSearch.Name = "btnExceptionSearch"
        Me.btnExceptionSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnExceptionSearch.TabIndex = 14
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
        Me.txtExceptionsSearch.Location = New System.Drawing.Point(8, 6)
        Me.txtExceptionsSearch.Name = "txtExceptionsSearch"
        Me.txtExceptionsSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtExceptionsSearch.PlaceholderText = "Search"
        Me.txtExceptionsSearch.SelectedText = ""
        Me.txtExceptionsSearch.Size = New System.Drawing.Size(181, 28)
        Me.txtExceptionsSearch.TabIndex = 13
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
        Me.btnExport.Enabled = False
        Me.btnExport.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.ForeColor = System.Drawing.Color.White
        Me.btnExport.Location = New System.Drawing.Point(917, 6)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(135, 28)
        Me.btnExport.TabIndex = 3
        Me.btnExport.Text = "Export"
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.dgProcess)
        Me.TabPage3.Controls.Add(Me.btnProcessedSearch)
        Me.TabPage3.Controls.Add(Me.txtProcessedSearch)
        Me.TabPage3.Location = New System.Drawing.Point(4, 39)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1052, 514)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Processed"
        Me.TabPage3.UseVisualStyleBackColor = True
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
        Me.dgProcess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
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
        Me.dgProcess.Location = New System.Drawing.Point(0, 42)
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
        Me.dgProcess.Size = New System.Drawing.Size(1051, 470)
        Me.dgProcess.TabIndex = 16
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgProcess.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgProcess.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcess.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcess.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgProcess.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgProcess.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgProcess.ThemeStyle.HeaderStyle.Height = 21
        Me.dgProcess.ThemeStyle.ReadOnly = True
        Me.dgProcess.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcess.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcess.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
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
        Me.btnProcessedSearch.Location = New System.Drawing.Point(195, 8)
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
        Me.txtProcessedSearch.Location = New System.Drawing.Point(8, 8)
        Me.txtProcessedSearch.Name = "txtProcessedSearch"
        Me.txtProcessedSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtProcessedSearch.PlaceholderText = "Search"
        Me.txtProcessedSearch.SelectedText = ""
        Me.txtProcessedSearch.Size = New System.Drawing.Size(181, 28)
        Me.txtProcessedSearch.TabIndex = 11
        '
        'btnSave
        '
        Me.btnSave.BorderRadius = 10
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSave.Enabled = False
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(285, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(135, 31)
        Me.btnSave.TabIndex = 1
        Me.btnSave.Text = "Save to database"
        '
        'btnUpload
        '
        Me.btnUpload.BorderRadius = 10
        Me.btnUpload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpload.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUpload.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUpload.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUpload.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUpload.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnUpload.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnUpload.ForeColor = System.Drawing.Color.White
        Me.btnUpload.Location = New System.Drawing.Point(144, 5)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(135, 31)
        Me.btnUpload.TabIndex = 2
        Me.btnUpload.Text = "Upload and validate"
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
        Me.btnList.Location = New System.Drawing.Point(921, 8)
        Me.btnList.Name = "btnList"
        Me.btnList.Size = New System.Drawing.Size(135, 28)
        Me.btnList.TabIndex = 5
        Me.btnList.Text = "List of validation"
        '
        'btnTemplate
        '
        Me.btnTemplate.BorderRadius = 10
        Me.btnTemplate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTemplate.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnTemplate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnTemplate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTemplate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnTemplate.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnTemplate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnTemplate.ForeColor = System.Drawing.Color.White
        Me.btnTemplate.Location = New System.Drawing.Point(3, 5)
        Me.btnTemplate.Name = "btnTemplate"
        Me.btnTemplate.Size = New System.Drawing.Size(135, 31)
        Me.btnTemplate.TabIndex = 3
        Me.btnTemplate.Text = "Get Template"
        '
        'bwActualDeductions
        '
        '
        'frmDeductions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmDeductions"
        Me.Text = "Actual Deduction"
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.ActualDeductionTab.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.dgValidDetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        CType(Me.dgProcess, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse2 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTemplate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents ActualDeductionTab As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents btnExport As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnList As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTemplateSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtTemplateSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnExceptionSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtExceptionsSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnProcessedSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtProcessedSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents bwActualDeductions As System.ComponentModel.BackgroundWorker
    Friend WithEvents dgValidDetails As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents dgException As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents dgProcess As Guna.UI2.WinForms.Guna2DataGridView
End Class
