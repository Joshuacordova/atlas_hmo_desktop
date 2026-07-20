<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AccountToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LogoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UploadersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EnrollmentToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.PayrollInputToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ActualDeductionToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.FullAndFinalPayToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PlanUpgradeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MemberRecordsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AmendmentsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MaintenanceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PayoutMaintenanceToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.UserMaintenanceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EmailMaintenanceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CustomReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EmailReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ActualReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FFPReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Guna2ContextMenuStrip1 = New Guna.UI2.WinForms.Guna2ContextMenuStrip()
        Me.CloseTabToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mainTab = New Guna.UI2.WinForms.Guna2TabControl()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.pnlStatus = New Guna.UI2.WinForms.Guna2Panel()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsPending = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel4 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel5 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel6 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsSchedEmails = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel8 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripSplitButton1 = New System.Windows.Forms.ToolStripSplitButton()
        Me.MenuStrip1.SuspendLayout()
        Me.Guna2ContextMenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.UploadersToolStripMenuItem, Me.MaintenanceToolStripMenuItem, Me.ReportsToolStripMenuItem, Me.AboutToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1069, 24)
        Me.MenuStrip1.TabIndex = 2
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AccountToolStripMenuItem, Me.LogoutToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(34, 20)
        Me.FileToolStripMenuItem.Text = "•••"
        '
        'AccountToolStripMenuItem
        '
        Me.AccountToolStripMenuItem.Name = "AccountToolStripMenuItem"
        Me.AccountToolStripMenuItem.Size = New System.Drawing.Size(119, 22)
        Me.AccountToolStripMenuItem.Text = "Account"
        Me.AccountToolStripMenuItem.Visible = False
        '
        'LogoutToolStripMenuItem
        '
        Me.LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        Me.LogoutToolStripMenuItem.Size = New System.Drawing.Size(119, 22)
        Me.LogoutToolStripMenuItem.Text = "Logout"
        '
        'UploadersToolStripMenuItem
        '
        Me.UploadersToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EnrollmentToolStripMenuItem1, Me.PayrollInputToolStripMenuItem1, Me.ActualDeductionToolStripMenuItem1, Me.FullAndFinalPayToolStripMenuItem, Me.PlanUpgradeToolStripMenuItem, Me.MemberRecordsToolStripMenuItem, Me.AmendmentsToolStripMenuItem})
        Me.UploadersToolStripMenuItem.Name = "UploadersToolStripMenuItem"
        Me.UploadersToolStripMenuItem.Size = New System.Drawing.Size(84, 20)
        Me.UploadersToolStripMenuItem.Text = "Transactions"
        '
        'EnrollmentToolStripMenuItem1
        '
        Me.EnrollmentToolStripMenuItem1.Name = "EnrollmentToolStripMenuItem1"
        Me.EnrollmentToolStripMenuItem1.Size = New System.Drawing.Size(166, 22)
        Me.EnrollmentToolStripMenuItem1.Text = "Enrollment"
        '
        'PayrollInputToolStripMenuItem1
        '
        Me.PayrollInputToolStripMenuItem1.Name = "PayrollInputToolStripMenuItem1"
        Me.PayrollInputToolStripMenuItem1.Size = New System.Drawing.Size(166, 22)
        Me.PayrollInputToolStripMenuItem1.Text = "Payroll Input"
        '
        'ActualDeductionToolStripMenuItem1
        '
        Me.ActualDeductionToolStripMenuItem1.Name = "ActualDeductionToolStripMenuItem1"
        Me.ActualDeductionToolStripMenuItem1.Size = New System.Drawing.Size(166, 22)
        Me.ActualDeductionToolStripMenuItem1.Text = "Actual Deduction"
        '
        'FullAndFinalPayToolStripMenuItem
        '
        Me.FullAndFinalPayToolStripMenuItem.Name = "FullAndFinalPayToolStripMenuItem"
        Me.FullAndFinalPayToolStripMenuItem.Size = New System.Drawing.Size(166, 22)
        Me.FullAndFinalPayToolStripMenuItem.Text = "Full and Final pay"
        '
        'PlanUpgradeToolStripMenuItem
        '
        Me.PlanUpgradeToolStripMenuItem.Name = "PlanUpgradeToolStripMenuItem"
        Me.PlanUpgradeToolStripMenuItem.Size = New System.Drawing.Size(166, 22)
        Me.PlanUpgradeToolStripMenuItem.Text = "Plan upgrade"
        '
        'MemberRecordsToolStripMenuItem
        '
        Me.MemberRecordsToolStripMenuItem.Name = "MemberRecordsToolStripMenuItem"
        Me.MemberRecordsToolStripMenuItem.Size = New System.Drawing.Size(166, 22)
        Me.MemberRecordsToolStripMenuItem.Text = "Member Records"
        '
        'AmendmentsToolStripMenuItem
        '
        Me.AmendmentsToolStripMenuItem.Name = "AmendmentsToolStripMenuItem"
        Me.AmendmentsToolStripMenuItem.Size = New System.Drawing.Size(166, 22)
        Me.AmendmentsToolStripMenuItem.Text = "Amendments"
        '
        'MaintenanceToolStripMenuItem
        '
        Me.MaintenanceToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PayoutMaintenanceToolStripMenuItem1, Me.UserMaintenanceToolStripMenuItem, Me.EmailMaintenanceToolStripMenuItem})
        Me.MaintenanceToolStripMenuItem.Name = "MaintenanceToolStripMenuItem"
        Me.MaintenanceToolStripMenuItem.Size = New System.Drawing.Size(88, 20)
        Me.MaintenanceToolStripMenuItem.Text = "Maintenance"
        '
        'PayoutMaintenanceToolStripMenuItem1
        '
        Me.PayoutMaintenanceToolStripMenuItem1.Name = "PayoutMaintenanceToolStripMenuItem1"
        Me.PayoutMaintenanceToolStripMenuItem1.Size = New System.Drawing.Size(183, 22)
        Me.PayoutMaintenanceToolStripMenuItem1.Text = "Payout Maintenance"
        '
        'UserMaintenanceToolStripMenuItem
        '
        Me.UserMaintenanceToolStripMenuItem.Name = "UserMaintenanceToolStripMenuItem"
        Me.UserMaintenanceToolStripMenuItem.Size = New System.Drawing.Size(183, 22)
        Me.UserMaintenanceToolStripMenuItem.Text = "User Maintenance"
        Me.UserMaintenanceToolStripMenuItem.Visible = False
        '
        'EmailMaintenanceToolStripMenuItem
        '
        Me.EmailMaintenanceToolStripMenuItem.Name = "EmailMaintenanceToolStripMenuItem"
        Me.EmailMaintenanceToolStripMenuItem.Size = New System.Drawing.Size(183, 22)
        Me.EmailMaintenanceToolStripMenuItem.Text = "Email Maintenance"
        '
        'ReportsToolStripMenuItem
        '
        Me.ReportsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CustomReportToolStripMenuItem, Me.EmailReportToolStripMenuItem, Me.ActualReportToolStripMenuItem, Me.FFPReportToolStripMenuItem})
        Me.ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem"
        Me.ReportsToolStripMenuItem.Size = New System.Drawing.Size(59, 20)
        Me.ReportsToolStripMenuItem.Text = "Reports"
        '
        'CustomReportToolStripMenuItem
        '
        Me.CustomReportToolStripMenuItem.Name = "CustomReportToolStripMenuItem"
        Me.CustomReportToolStripMenuItem.Size = New System.Drawing.Size(151, 22)
        Me.CustomReportToolStripMenuItem.Text = "Custom report"
        '
        'EmailReportToolStripMenuItem
        '
        Me.EmailReportToolStripMenuItem.Name = "EmailReportToolStripMenuItem"
        Me.EmailReportToolStripMenuItem.Size = New System.Drawing.Size(151, 22)
        Me.EmailReportToolStripMenuItem.Text = "Email report"
        '
        'ActualReportToolStripMenuItem
        '
        Me.ActualReportToolStripMenuItem.Name = "ActualReportToolStripMenuItem"
        Me.ActualReportToolStripMenuItem.Size = New System.Drawing.Size(151, 22)
        Me.ActualReportToolStripMenuItem.Text = "Actual report"
        '
        'FFPReportToolStripMenuItem
        '
        Me.FFPReportToolStripMenuItem.Name = "FFPReportToolStripMenuItem"
        Me.FFPReportToolStripMenuItem.Size = New System.Drawing.Size(151, 22)
        Me.FFPReportToolStripMenuItem.Text = "FFP Report"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(52, 20)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'Guna2ContextMenuStrip1
        '
        Me.Guna2ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CloseTabToolStripMenuItem})
        Me.Guna2ContextMenuStrip1.Name = "Guna2ContextMenuStrip1"
        Me.Guna2ContextMenuStrip1.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.Guna2ContextMenuStrip1.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro
        Me.Guna2ContextMenuStrip1.RenderStyle.ColorTable = Nothing
        Me.Guna2ContextMenuStrip1.RenderStyle.RoundedEdges = True
        Me.Guna2ContextMenuStrip1.RenderStyle.SelectionArrowColor = System.Drawing.Color.White
        Me.Guna2ContextMenuStrip1.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.Guna2ContextMenuStrip1.RenderStyle.SelectionForeColor = System.Drawing.Color.White
        Me.Guna2ContextMenuStrip1.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro
        Me.Guna2ContextMenuStrip1.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.Guna2ContextMenuStrip1.Size = New System.Drawing.Size(124, 26)
        '
        'CloseTabToolStripMenuItem
        '
        Me.CloseTabToolStripMenuItem.Name = "CloseTabToolStripMenuItem"
        Me.CloseTabToolStripMenuItem.Size = New System.Drawing.Size(123, 22)
        Me.CloseTabToolStripMenuItem.Text = "Close tab"
        '
        'mainTab
        '
        Me.mainTab.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mainTab.ContextMenuStrip = Me.Guna2ContextMenuStrip1
        Me.mainTab.Cursor = System.Windows.Forms.Cursors.Hand
        Me.mainTab.ItemSize = New System.Drawing.Size(120, 26)
        Me.mainTab.Location = New System.Drawing.Point(0, 27)
        Me.mainTab.Name = "mainTab"
        Me.mainTab.SelectedIndex = 0
        Me.mainTab.Size = New System.Drawing.Size(1069, 669)
        Me.mainTab.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty
        Me.mainTab.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.mainTab.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.mainTab.TabButtonHoverState.ForeColor = System.Drawing.Color.White
        Me.mainTab.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.mainTab.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty
        Me.mainTab.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.mainTab.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.mainTab.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(167, Byte), Integer))
        Me.mainTab.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.mainTab.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty
        Me.mainTab.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.mainTab.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.mainTab.TabButtonSelectedState.ForeColor = System.Drawing.Color.White
        Me.mainTab.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.mainTab.TabButtonSize = New System.Drawing.Size(120, 26)
        Me.mainTab.TabIndex = 5
        Me.mainTab.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.mainTab.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
        Me.mainTab.Visible = False
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 20
        '
        'pnlStatus
        '
        Me.pnlStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlStatus.BackColor = System.Drawing.Color.Silver
        Me.pnlStatus.Location = New System.Drawing.Point(0, 664)
        Me.pnlStatus.Name = "pnlStatus"
        Me.pnlStatus.Size = New System.Drawing.Size(1069, 32)
        Me.pnlStatus.TabIndex = 7
        Me.pnlStatus.Visible = False
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.ToolStripStatusLabel2, Me.tsPending, Me.ToolStripStatusLabel4, Me.ToolStripStatusLabel5, Me.ToolStripStatusLabel6, Me.tsSchedEmails, Me.ToolStripStatusLabel8, Me.ToolStripSplitButton1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 701)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1069, 22)
        Me.StatusStrip1.TabIndex = 8
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(88, 17)
        Me.ToolStripStatusLabel1.Text = "Pending Emails"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(10, 17)
        Me.ToolStripStatusLabel2.Text = ":"
        '
        'tsPending
        '
        Me.tsPending.ForeColor = System.Drawing.Color.Red
        Me.tsPending.Name = "tsPending"
        Me.tsPending.Size = New System.Drawing.Size(31, 17)
        Me.tsPending.Text = "1000"
        '
        'ToolStripStatusLabel4
        '
        Me.ToolStripStatusLabel4.Name = "ToolStripStatusLabel4"
        Me.ToolStripStatusLabel4.Size = New System.Drawing.Size(10, 17)
        Me.ToolStripStatusLabel4.Text = "|"
        '
        'ToolStripStatusLabel5
        '
        Me.ToolStripStatusLabel5.Name = "ToolStripStatusLabel5"
        Me.ToolStripStatusLabel5.Size = New System.Drawing.Size(146, 17)
        Me.ToolStripStatusLabel5.Text = "Pending Scheduled Emails"
        '
        'ToolStripStatusLabel6
        '
        Me.ToolStripStatusLabel6.Name = "ToolStripStatusLabel6"
        Me.ToolStripStatusLabel6.Size = New System.Drawing.Size(10, 17)
        Me.ToolStripStatusLabel6.Text = ":"
        '
        'tsSchedEmails
        '
        Me.tsSchedEmails.Name = "tsSchedEmails"
        Me.tsSchedEmails.Size = New System.Drawing.Size(31, 17)
        Me.tsSchedEmails.Text = "1000"
        '
        'ToolStripStatusLabel8
        '
        Me.ToolStripStatusLabel8.Name = "ToolStripStatusLabel8"
        Me.ToolStripStatusLabel8.Size = New System.Drawing.Size(10, 17)
        Me.ToolStripStatusLabel8.Text = "|"
        '
        'ToolStripSplitButton1
        '
        Me.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripSplitButton1.DropDownButtonWidth = 0
        Me.ToolStripSplitButton1.Image = CType(resources.GetObject("ToolStripSplitButton1.Image"), System.Drawing.Image)
        Me.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripSplitButton1.Name = "ToolStripSplitButton1"
        Me.ToolStripSplitButton1.Size = New System.Drawing.Size(51, 20)
        Me.ToolStripSplitButton1.Text = "Refresh"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1069, 723)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.pnlStatus)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.mainTab)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ATLAS HMO Management Solution"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Guna2ContextMenuStrip1.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents Guna2ContextMenuStrip1 As Guna.UI2.WinForms.Guna2ContextMenuStrip
    Friend WithEvents CloseTabToolStripMenuItem As ToolStripMenuItem
    Public WithEvents mainTab As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AccountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UploadersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents pnlStatus As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents MemberRecordsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnrollmentToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents PayrollInputToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ActualDeductionToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents FullAndFinalPayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PlanUpgradeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AmendmentsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MaintenanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents PayoutMaintenanceToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents UserMaintenanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EmailMaintenanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CustomReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EmailReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ActualReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FFPReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents tsPending As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel4 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel5 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel6 As ToolStripStatusLabel
    Friend WithEvents tsSchedEmails As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel8 As ToolStripStatusLabel
    Friend WithEvents ToolStripSplitButton1 As ToolStripSplitButton
End Class
