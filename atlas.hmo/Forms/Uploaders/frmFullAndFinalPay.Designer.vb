<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFullAndFinalPay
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
        Me.Guna2MessageDialog1 = New Guna.UI2.WinForms.Guna2MessageDialog()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpload = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDownload = New Guna.UI2.WinForms.Guna2Button()
        Me.dgProcessed = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.btnProcessedSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtProcessedSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.bwFullAndFinalPay = New System.ComponentModel.BackgroundWorker()
        Me.btnExport = New Guna.UI2.WinForms.Guna2Button()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btnTemplateSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtTemplateSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dgTemplateRows = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.Guna2TabControl1 = New Guna.UI2.WinForms.Guna2TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.dgException = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnExceptionSearch = New Guna.UI2.WinForms.Guna2Button()
        Me.txtExceptionsSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnListOfValidations = New Guna.UI2.WinForms.Guna2Button()
        Me.subFormHeaderPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.subFormBodyPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        CType(Me.dgProcessed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgTemplateRows, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2TabControl1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.btnSave.Location = New System.Drawing.Point(294, 19)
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
        Me.btnUpload.Location = New System.Drawing.Point(153, 19)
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
        Me.btnDownload.Location = New System.Drawing.Point(12, 19)
        Me.btnDownload.Name = "btnDownload"
        Me.btnDownload.Size = New System.Drawing.Size(135, 31)
        Me.btnDownload.TabIndex = 0
        Me.btnDownload.Text = "Get Template"
        '
        'dgProcessed
        '
        Me.dgProcessed.AllowUserToAddRows = False
        Me.dgProcessed.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgProcessed.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgProcessed.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgProcessed.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgProcessed.BackgroundColor = System.Drawing.Color.White
        Me.dgProcessed.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgProcessed.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcessed.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgProcessed.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgProcessed.ColumnHeadersHeight = 21
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgProcessed.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgProcessed.EnableHeadersVisualStyles = False
        Me.dgProcessed.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgProcessed.Location = New System.Drawing.Point(0, 38)
        Me.dgProcessed.Name = "dgProcessed"
        Me.dgProcessed.ReadOnly = True
        Me.dgProcessed.RowHeadersVisible = False
        Me.dgProcessed.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgProcessed.Size = New System.Drawing.Size(1040, 473)
        Me.dgProcessed.TabIndex = 3
        Me.dgProcessed.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.SunFlower
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgProcessed.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgProcessed.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgProcessed.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgProcessed.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dgProcessed.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgProcessed.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgProcessed.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgProcessed.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgProcessed.ThemeStyle.HeaderStyle.Height = 21
        Me.dgProcessed.ThemeStyle.ReadOnly = True
        Me.dgProcessed.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgProcessed.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgProcessed.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgProcessed.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgProcessed.ThemeStyle.RowsStyle.Height = 22
        Me.dgProcessed.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.dgProcessed.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.btnProcessedSearch)
        Me.TabPage3.Controls.Add(Me.txtProcessedSearch)
        Me.TabPage3.Controls.Add(Me.dgProcessed)
        Me.TabPage3.Location = New System.Drawing.Point(4, 39)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(1040, 511)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Processed"
        Me.TabPage3.UseVisualStyleBackColor = True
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
        Me.btnProcessedSearch.Location = New System.Drawing.Point(190, 4)
        Me.btnProcessedSearch.Name = "btnProcessedSearch"
        Me.btnProcessedSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnProcessedSearch.TabIndex = 10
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
        Me.txtProcessedSearch.Location = New System.Drawing.Point(3, 4)
        Me.txtProcessedSearch.Name = "txtProcessedSearch"
        Me.txtProcessedSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtProcessedSearch.PlaceholderText = "Search"
        Me.txtProcessedSearch.SelectedText = ""
        Me.txtProcessedSearch.Size = New System.Drawing.Size(181, 28)
        Me.txtProcessedSearch.TabIndex = 9
        '
        'bwFullAndFinalPay
        '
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
        Me.btnExport.Location = New System.Drawing.Point(914, 3)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(121, 28)
        Me.btnExport.TabIndex = 2
        Me.btnExport.Text = "Export"
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.btnTemplateSearch)
        Me.TabPage1.Controls.Add(Me.txtTemplateSearch)
        Me.TabPage1.Controls.Add(Me.dgTemplateRows)
        Me.TabPage1.Location = New System.Drawing.Point(4, 39)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1040, 511)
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
        Me.btnTemplateSearch.Location = New System.Drawing.Point(137, 6)
        Me.btnTemplateSearch.Name = "btnTemplateSearch"
        Me.btnTemplateSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnTemplateSearch.TabIndex = 8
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
        Me.txtTemplateSearch.Location = New System.Drawing.Point(6, 6)
        Me.txtTemplateSearch.Name = "txtTemplateSearch"
        Me.txtTemplateSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtTemplateSearch.PlaceholderText = "Search"
        Me.txtTemplateSearch.SelectedText = ""
        Me.txtTemplateSearch.Size = New System.Drawing.Size(125, 28)
        Me.txtTemplateSearch.TabIndex = 7
        '
        'dgTemplateRows
        '
        Me.dgTemplateRows.AllowUserToAddRows = False
        Me.dgTemplateRows.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgTemplateRows.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgTemplateRows.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgTemplateRows.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgTemplateRows.BackgroundColor = System.Drawing.Color.White
        Me.dgTemplateRows.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgTemplateRows.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgTemplateRows.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgTemplateRows.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgTemplateRows.ColumnHeadersHeight = 21
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgTemplateRows.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgTemplateRows.EnableHeadersVisualStyles = False
        Me.dgTemplateRows.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgTemplateRows.Location = New System.Drawing.Point(3, 40)
        Me.dgTemplateRows.Name = "dgTemplateRows"
        Me.dgTemplateRows.ReadOnly = True
        Me.dgTemplateRows.RowHeadersVisible = False
        Me.dgTemplateRows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTemplateRows.Size = New System.Drawing.Size(1034, 468)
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
        Me.Guna2TabControl1.ItemSize = New System.Drawing.Size(110, 35)
        Me.Guna2TabControl1.Location = New System.Drawing.Point(12, 57)
        Me.Guna2TabControl1.Name = "Guna2TabControl1"
        Me.Guna2TabControl1.SelectedIndex = 0
        Me.Guna2TabControl1.Size = New System.Drawing.Size(1048, 554)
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
        Me.Guna2TabControl1.TabButtonSize = New System.Drawing.Size(110, 35)
        Me.Guna2TabControl1.TabIndex = 1
        Me.Guna2TabControl1.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Guna2TabControl1.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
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
        Me.TabPage2.Size = New System.Drawing.Size(1040, 511)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Exceptions"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'dgException
        '
        Me.dgException.AllowUserToAddRows = False
        Me.dgException.AllowUserToDeleteRows = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgException.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgException.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgException.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgException.BackgroundColor = System.Drawing.Color.White
        Me.dgException.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgException.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgException.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgException.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgException.ColumnHeadersHeight = 21
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgException.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgException.EnableHeadersVisualStyles = False
        Me.dgException.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgException.Location = New System.Drawing.Point(3, 39)
        Me.dgException.Name = "dgException"
        Me.dgException.ReadOnly = True
        Me.dgException.RowHeadersVisible = False
        Me.dgException.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgException.Size = New System.Drawing.Size(1034, 429)
        Me.dgException.TabIndex = 13
        Me.dgException.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        Me.dgException.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.dgException.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgException.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgException.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgException.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.dgException.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgException.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgException.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgException.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgException.ThemeStyle.HeaderStyle.Height = 21
        Me.dgException.ThemeStyle.ReadOnly = True
        Me.dgException.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgException.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgException.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgException.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgException.ThemeStyle.RowsStyle.Height = 22
        Me.dgException.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.dgException.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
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
        Me.btnExceptionSearch.Location = New System.Drawing.Point(190, 5)
        Me.btnExceptionSearch.Name = "btnExceptionSearch"
        Me.btnExceptionSearch.Size = New System.Drawing.Size(65, 28)
        Me.btnExceptionSearch.TabIndex = 12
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
        Me.txtExceptionsSearch.Location = New System.Drawing.Point(3, 5)
        Me.txtExceptionsSearch.Name = "txtExceptionsSearch"
        Me.txtExceptionsSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtExceptionsSearch.PlaceholderText = "Search"
        Me.txtExceptionsSearch.SelectedText = ""
        Me.txtExceptionsSearch.Size = New System.Drawing.Size(181, 28)
        Me.txtExceptionsSearch.TabIndex = 11
        '
        'btnListOfValidations
        '
        Me.btnListOfValidations.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnListOfValidations.BorderRadius = 10
        Me.btnListOfValidations.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnListOfValidations.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnListOfValidations.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnListOfValidations.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnListOfValidations.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnListOfValidations.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.btnListOfValidations.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnListOfValidations.ForeColor = System.Drawing.Color.White
        Me.btnListOfValidations.Location = New System.Drawing.Point(916, 19)
        Me.btnListOfValidations.Name = "btnListOfValidations"
        Me.btnListOfValidations.Size = New System.Drawing.Size(135, 31)
        Me.btnListOfValidations.TabIndex = 2
        Me.btnListOfValidations.Text = "List of validation"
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
        Me.subFormBodyPanel.Controls.Add(Me.Guna2TabControl1)
        Me.subFormBodyPanel.Controls.Add(Me.btnSave)
        Me.subFormBodyPanel.Controls.Add(Me.btnUpload)
        Me.subFormBodyPanel.Controls.Add(Me.btnListOfValidations)
        Me.subFormBodyPanel.Controls.Add(Me.btnDownload)
        Me.subFormBodyPanel.Location = New System.Drawing.Point(0, 55)
        Me.subFormBodyPanel.Name = "subFormBodyPanel"
        Me.subFormBodyPanel.Size = New System.Drawing.Size(1063, 614)
        Me.subFormBodyPanel.TabIndex = 3
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 0
        '
        'frmFullAndFinalPay
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1063, 669)
        Me.Controls.Add(Me.subFormHeaderPanel)
        Me.Controls.Add(Me.subFormBodyPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmFullAndFinalPay"
        Me.Text = "Full and Final Pay"
        CType(Me.dgProcessed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.dgTemplateRows, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2TabControl1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        CType(Me.dgException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.subFormBodyPanel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2MessageDialog1 As Guna.UI2.WinForms.Guna2MessageDialog
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDownload As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgProcessed As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents bwFullAndFinalPay As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnExport As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents dgTemplateRows As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents Guna2TabControl1 As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents subFormHeaderPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents subFormBodyPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents btnListOfValidations As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTemplateSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtTemplateSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnProcessedSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtProcessedSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnExceptionSearch As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtExceptionsSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dgException As Guna.UI2.WinForms.Guna2DataGridView
End Class
