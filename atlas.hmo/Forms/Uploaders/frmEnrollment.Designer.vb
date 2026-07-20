<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEnrollment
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
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnList = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2TabControl1 = New Guna.UI2.WinForms.Guna2TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btnTemplateSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtTemplateSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dgTemplateRows = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btnExceptionSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtExceptionSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnExport = New Guna.UI2.WinForms.Guna2Button()
        Me.dgException = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.btnExportProcessed = New Guna.UI2.WinForms.Guna2Button()
        Me.dgProcessed = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnProcessedSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtProcessedSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpload = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDownload = New Guna.UI2.WinForms.Guna2Button()
        Me.bwEnrollment = New System.ComponentModel.BackgroundWorker()
        Me.Guna2MessageDialog1 = New Guna.UI2.WinForms.Guna2MessageDialog()
        Me.subFormBodyPanel.SuspendLayout()
        Me.Guna2TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgTemplateRows, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        CType(Me.dgProcessed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 0
        Me.Guna2Elipse1.TargetControl = Me
        '
        'subFormHeaderPanel
        '
        Me.subFormHeaderPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.subFormHeaderPanel.BackColor = System.Drawing.Color.White
        Me.subFormHeaderPanel.Location = New System.Drawing.Point(0, 0)
        Me.subFormHeaderPanel.Name = "subFormHeaderPanel"
        Me.subFormHeaderPanel.Size = New System.Drawing.Size(1063, 58)
        Me.subFormHeaderPanel.TabIndex = 0
        '
        'subFormBodyPanel
        '
        Me.subFormBodyPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.subFormBodyPanel.AutoScroll = True
        Me.subFormBodyPanel.BackColor = System.Drawing.Color.White
        Me.subFormBodyPanel.Controls.Add(Me.btnList)
        Me.subFormBodyPanel.Controls.Add(Me.Guna2HtmlLabel1)
        Me.subFormBodyPanel.Controls.Add(Me.Guna2TabControl1)
        Me.subFormBodyPanel.Controls.Add(Me.Guna2Button1)
        Me.subFormBodyPanel.Controls.Add(Me.btnSave)
        Me.subFormBodyPanel.Controls.Add(Me.btnUpload)
        Me.subFormBodyPanel.Controls.Add(Me.btnDownload)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 57)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 613)
        Me.subFormBodyPanel.TabIndex = 1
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
        Me.btnList.Location = New System.Drawing.Point(912, 14)
        Me.btnList.Name = "btnList"
        Me.btnList.Size = New System.Drawing.Size(135, 31)
        Me.btnList.TabIndex = 3
        Me.btnList.Text = "List of validations"
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(565, 30)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(55, 15)
        Me.Guna2HtmlLabel1.TabIndex = 2
        Me.Guna2HtmlLabel1.Text = "TestSpeed"
        Me.Guna2HtmlLabel1.Visible = False
        '
        'Guna2TabControl1
        '
        Me.Guna2TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2TabControl1.Controls.Add(Me.TabPage1)
        Me.Guna2TabControl1.Controls.Add(Me.TabPage2)
        Me.Guna2TabControl1.Controls.Add(Me.TabPage3)
        Me.Guna2TabControl1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Guna2TabControl1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2TabControl1.ItemSize = New System.Drawing.Size(110, 60)
        Me.Guna2TabControl1.Location = New System.Drawing.Point(6, 51)
        Me.Guna2TabControl1.Name = "Guna2TabControl1"
        Me.Guna2TabControl1.SelectedIndex = 0
        Me.Guna2TabControl1.Size = New System.Drawing.Size(1048, 559)
        Me.Guna2TabControl1.TabButtonHoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonHoverState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Guna2TabControl1.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonSelectedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSize = New System.Drawing.Size(110, 60)
        Me.Guna2TabControl1.TabIndex = 1
        Me.Guna2TabControl1.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.btnTemplateSearch)
        Me.TabPage1.Controls.Add(Me.txtTemplateSearch)
        Me.TabPage1.Controls.Add(Me.dgTemplateRows)
        Me.TabPage1.Location = New System.Drawing.Point(4, 64)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1040, 491)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Template rows"
        Me.TabPage1.UseVisualStyleBackColor = True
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
        Me.btnTemplateSearch.Location = New System.Drawing.Point(148, 6)
        Me.btnTemplateSearch.Name = "btnTemplateSearch"
        Me.btnTemplateSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnTemplateSearch.TabIndex = 6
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
        Me.txtTemplateSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTemplateSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtTemplateSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTemplateSearch.Location = New System.Drawing.Point(7, 6)
        Me.txtTemplateSearch.Name = "txtTemplateSearch"
        Me.txtTemplateSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtTemplateSearch.PlaceholderText = "Search"
        Me.txtTemplateSearch.SelectedText = ""
        Me.txtTemplateSearch.Size = New System.Drawing.Size(135, 28)
        Me.txtTemplateSearch.TabIndex = 5
        '
        'dgTemplateRows
        '
        Me.dgTemplateRows.AllowUserToAddRows = False
        Me.dgTemplateRows.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgTemplateRows.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgTemplateRows.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgTemplateRows.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgTemplateRows.BackgroundColor = System.Drawing.Color.White
        Me.dgTemplateRows.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgTemplateRows.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgTemplateRows.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgTemplateRows.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgTemplateRows.ColumnHeadersHeight = 21
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgTemplateRows.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgTemplateRows.EnableHeadersVisualStyles = False
        Me.dgTemplateRows.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgTemplateRows.Location = New System.Drawing.Point(3, 40)
        Me.dgTemplateRows.Name = "dgTemplateRows"
        Me.dgTemplateRows.ReadOnly = True
        Me.dgTemplateRows.RowHeadersVisible = False
        Me.dgTemplateRows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTemplateRows.Size = New System.Drawing.Size(1034, 448)
        Me.dgTemplateRows.TabIndex = 2
        Me.dgTemplateRows.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        Me.dgTemplateRows.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgTemplateRows.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgTemplateRows.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgTemplateRows.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgTemplateRows.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgTemplateRows.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgTemplateRows.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgTemplateRows.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dgTemplateRows.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgTemplateRows.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgTemplateRows.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgTemplateRows.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgTemplateRows.ThemeStyle.HeaderStyle.Height = 21
        Me.dgTemplateRows.ThemeStyle.ReadOnly = True
        Me.dgTemplateRows.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgTemplateRows.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgTemplateRows.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgTemplateRows.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgTemplateRows.ThemeStyle.RowsStyle.Height = 22
        Me.dgTemplateRows.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.dgTemplateRows.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.btnExceptionSearch)
        Me.TabPage2.Controls.Add(Me.txtExceptionSearch)
        Me.TabPage2.Controls.Add(Me.btnExport)
        Me.TabPage2.Controls.Add(Me.dgException)
        Me.TabPage2.Location = New System.Drawing.Point(4, 64)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1040, 491)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Exceptions"
        Me.TabPage2.UseVisualStyleBackColor = True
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
        Me.btnExceptionSearch.Location = New System.Drawing.Point(148, 6)
        Me.btnExceptionSearch.Name = "btnExceptionSearch"
        Me.btnExceptionSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnExceptionSearch.TabIndex = 4
        Me.btnExceptionSearch.Text = "Search"
        '
        'txtExceptionSearch
        '
        Me.txtExceptionSearch.BorderRadius = 10
        Me.txtExceptionSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtExceptionSearch.DefaultText = ""
        Me.txtExceptionSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtExceptionSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtExceptionSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtExceptionSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtExceptionSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtExceptionSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtExceptionSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtExceptionSearch.Location = New System.Drawing.Point(7, 6)
        Me.txtExceptionSearch.Name = "txtExceptionSearch"
        Me.txtExceptionSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtExceptionSearch.PlaceholderText = "Search"
        Me.txtExceptionSearch.SelectedText = ""
        Me.txtExceptionSearch.Size = New System.Drawing.Size(135, 28)
        Me.txtExceptionSearch.TabIndex = 3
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
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.btnExport.ForeColor = System.Drawing.Color.White
        Me.btnExport.Location = New System.Drawing.Point(913, 6)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(124, 28)
        Me.btnExport.TabIndex = 2
        Me.btnExport.Text = "Export"
        '
        'dgException
        '
        Me.dgException.AllowUserToAddRows = False
        Me.dgException.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        Me.dgException.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgException.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgException.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgException.BackgroundColor = System.Drawing.Color.White
        Me.dgException.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgException.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgException.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgException.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgException.ColumnHeadersHeight = 21
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgException.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgException.EnableHeadersVisualStyles = False
        Me.dgException.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgException.Location = New System.Drawing.Point(3, 40)
        Me.dgException.Name = "dgException"
        Me.dgException.ReadOnly = True
        Me.dgException.RowHeadersVisible = False
        Me.dgException.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgException.Size = New System.Drawing.Size(1034, 473)
        Me.dgException.TabIndex = 1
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
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.btnExportProcessed)
        Me.TabPage3.Controls.Add(Me.dgProcessed)
        Me.TabPage3.Controls.Add(Me.btnProcessedSearch)
        Me.TabPage3.Controls.Add(Me.txtProcessedSearch)
        Me.TabPage3.Location = New System.Drawing.Point(4, 64)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(1040, 491)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Processed"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'btnExportProcessed
        '
        Me.btnExportProcessed.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExportProcessed.BorderRadius = 10
        Me.btnExportProcessed.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportProcessed.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnExportProcessed.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnExportProcessed.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnExportProcessed.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnExportProcessed.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnExportProcessed.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.btnExportProcessed.ForeColor = System.Drawing.Color.White
        Me.btnExportProcessed.Location = New System.Drawing.Point(895, 6)
        Me.btnExportProcessed.Name = "btnExportProcessed"
        Me.btnExportProcessed.Size = New System.Drawing.Size(142, 28)
        Me.btnExportProcessed.TabIndex = 8
        Me.btnExportProcessed.Text = "Generate Payroll Input"
        '
        'dgProcessed
        '
        Me.dgProcessed.AllowUserToAddRows = False
        Me.dgProcessed.AllowUserToDeleteRows = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        Me.dgProcessed.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgProcessed.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgProcessed.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgProcessed.BackgroundColor = System.Drawing.Color.White
        Me.dgProcessed.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgProcessed.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcessed.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgProcessed.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgProcessed.ColumnHeadersHeight = 21
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgProcessed.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgProcessed.EnableHeadersVisualStyles = False
        Me.dgProcessed.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcessed.Location = New System.Drawing.Point(3, 40)
        Me.dgProcessed.Name = "dgProcessed"
        Me.dgProcessed.ReadOnly = True
        Me.dgProcessed.RowHeadersVisible = False
        Me.dgProcessed.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgProcessed.Size = New System.Drawing.Size(1034, 473)
        Me.dgProcessed.TabIndex = 7
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgProcessed.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgProcessed.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcessed.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcessed.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgProcessed.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgProcessed.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgProcessed.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgProcessed.ThemeStyle.HeaderStyle.Height = 21
        Me.dgProcessed.ThemeStyle.ReadOnly = True
        Me.dgProcessed.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcessed.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcessed.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgProcessed.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgProcessed.ThemeStyle.RowsStyle.Height = 22
        Me.dgProcessed.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgProcessed.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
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
        Me.btnProcessedSearch.Location = New System.Drawing.Point(148, 6)
        Me.btnProcessedSearch.Name = "btnProcessedSearch"
        Me.btnProcessedSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnProcessedSearch.TabIndex = 6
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
        Me.txtProcessedSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProcessedSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProcessedSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProcessedSearch.Location = New System.Drawing.Point(7, 6)
        Me.txtProcessedSearch.Name = "txtProcessedSearch"
        Me.txtProcessedSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtProcessedSearch.PlaceholderText = "Search"
        Me.txtProcessedSearch.SelectedText = ""
        Me.txtProcessedSearch.Size = New System.Drawing.Size(135, 28)
        Me.txtProcessedSearch.TabIndex = 5
        '
        'Guna2Button1
        '
        Me.Guna2Button1.BorderRadius = 10
        Me.Guna2Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button1.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(146, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.Guna2Button1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Guna2Button1.ForeColor = System.Drawing.Color.White
        Me.Guna2Button1.Location = New System.Drawing.Point(626, 18)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.Size = New System.Drawing.Size(109, 27)
        Me.Guna2Button1.TabIndex = 0
        Me.Guna2Button1.Text = "Test"
        Me.Guna2Button1.Visible = False
        '
        'btnSave
        '
        Me.btnSave.BorderRadius = 10
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(299, 14)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(135, 31)
        Me.btnSave.TabIndex = 0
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
        Me.btnUpload.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.btnUpload.Location = New System.Drawing.Point(158, 14)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(135, 31)
        Me.btnUpload.TabIndex = 0
        Me.btnUpload.Text = "Upload and validate"
        '
        'btnDownload
        '
        Me.btnDownload.BorderRadius = 10
        Me.btnDownload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDownload.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDownload.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDownload.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDownload.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDownload.FillColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnDownload.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnDownload.ForeColor = System.Drawing.Color.White
        Me.btnDownload.Location = New System.Drawing.Point(17, 14)
        Me.btnDownload.Name = "btnDownload"
        Me.btnDownload.Size = New System.Drawing.Size(135, 31)
        Me.btnDownload.TabIndex = 0
        Me.btnDownload.Text = "Get Template"
        '
        'bwEnrollment
        '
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
        'frmEnrollment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmEnrollment"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.Text = "Enrollment"
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.subFormBodyPanel.PerformLayout()
        Me.Guna2TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.dgTemplateRows, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        CType(Me.dgProcessed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnDownload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2TabControl1 As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgException As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents dgTemplateRows As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents bwEnrollment As System.ComponentModel.BackgroundWorker
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents Guna2MessageDialog1 As Guna.UI2.WinForms.Guna2MessageDialog
    Friend WithEvents btnExport As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnList As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtExceptionSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnExceptionSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTemplateSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtTemplateSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnProcessedSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtProcessedSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgProcessed As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnExportProcessed As Guna.UI2.WinForms.Guna2Button
End Class
