Imports System.Windows
Imports System.Windows.Input
Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports System.Threading
Imports System.Configuration
Imports atlas.hmo.LoginService

Public Class frmMain

    Public Shared ModalStatus As Panel
    Public Shared PanelStatus As Panel
    Public Shared _mTab As TabControl
    Public Shared _status As frmStatus
    Public Shared _this As frmMain

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Size = MainFormSize
        PanelStatus = pnlStatus
        _mTab = mainTab


        If My.Application.IsNetworkDeployed Then
            Me.Text = $"ATLAS HMO Management Solution - v{My.Application.Deployment.CurrentVersion}"


        End If

        tsPending.Text = $"{EmailCount()}"
        tsSchedEmails.Text = $"{SchedEmailCount()}"

        'If frmLogin.LoginInfo.UserType.ToUpper = "ADMIN" Or frmLogin.LoginInfo.UserType.ToUpper = "ADMINISTRATOR" Then
        '    UserMaintenanceToolStripMenuItem.Visible = True
        'End If


    End Sub



    Public Shared Sub ShowStatus(statusMessage As String)

        _status = New frmStatus(statusMessage)
        PanelStatus.Visible = True
        _mTab.Enabled = False

        frmMain.ControlBox = False

        _status.TopLevel = False
        _status.Dock = DockStyle.Fill
        PanelStatus.Controls.Clear()
        PanelStatus.Controls.Add(_status)
        _status.Show()


    End Sub


    Public Shared Sub CloseStatus()
        _mTab.Enabled = True
        PanelStatus.Visible = False
        frmMain.ControlBox = True
    End Sub

    Public Shared Sub ReportStatus(message As String)


        _status.Invoke(Sub()
                           _status.lblMessage.Text = message
                       End Sub)

    End Sub


    Public Shared Sub OpenModal(m As Form)

        ModalStatus.Visible = True

        m.TopLevel = False
        m.Dock = DockStyle.Fill
        ModalStatus.Controls.Add(m)

        m.Show()


    End Sub

    Sub OpenMenu(frm As Form)


        If mainTab.Visible = False Then
            'ModalStatus.Visible = True
            mainTab.Visible = True
            'ModalStatus.Visible = False
        End If


        If Not mainTab.TabPages.ContainsKey(frm.Text) Then
            Dim newTab As TabPage = New TabPage With {
                .Text = Ellipsis(frm.Text),
                .Name = frm.Text,
                .ImageKey = frm.Text,
                .Cursor = Forms.Cursors.Default,
                .BackColor = Color.White
            }

            mainTab.TabPages.Add(newTab)

            frm.Dock = DockStyle.Fill
            'frm.Anchor = AnchorStyles.Top + AnchorStyles.Bottom + AnchorStyles.Right + AnchorStyles.Left
            frm.TopLevel = False
            mainTab.SelectedTab = newTab
            mainTab.SelectedTab.Controls.Add(frm)

            frm.Show()

        Else
            mainTab.SelectedTab = mainTab.TabPages(frm.Text)
        End If

    End Sub



    Private Sub CloseTabToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseTabToolStripMenuItem.Click

        mainTab.TabPages.Remove(mainTab.SelectedTab)

        If mainTab.TabCount = 0 Then
            mainTab.Visible = False
        End If
    End Sub

    Private Sub ToolStripMenuItem_Click(sender As Object, e As EventArgs)

        mainTab.Visible = False
    End Sub

    Private Sub PayoutMaintenanceToolStripMenuItem_Click(sender As Object, e As EventArgs)
        'OpenMenu(New frmPayoutMaintenance)
    End Sub

    Private Sub EnrollmentToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EnrollmentToolStripMenuItem1.Click
        OpenMenu(New frmEnrollment)
    End Sub

    Private Sub PayrollInputToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PayrollInputToolStripMenuItem1.Click
        OpenMenu(New frmPayrollInput)
    End Sub

    Private Sub ActualDeductionToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ActualDeductionToolStripMenuItem1.Click
        OpenMenu(New frmDeductions)
    End Sub

    Private Sub PayoutMaintenanceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PayoutMaintenanceToolStripMenuItem1.Click
        OpenMenu(New frmPayoutMaintenance_new)
    End Sub

    Private Sub PlanUpgradeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PlanUpgradeToolStripMenuItem.Click
        OpenMenu(New frmPlanUpgrade)
    End Sub

    Private Sub FullAndFinalPayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FullAndFinalPayToolStripMenuItem.Click
        OpenMenu(New frmFullAndFinalPay)
    End Sub

    Private Sub MemberRecordsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MemberRecordsToolStripMenuItem.Click
        OpenMenu(New frmMemberRecord)
    End Sub

    Private Sub AmendmentsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AmendmentsToolStripMenuItem.Click
        OpenMenu(New frmAmendments)
    End Sub

    Private Sub ReportsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReportsToolStripMenuItem.Click

    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        Select Case MsgBox($"Are you sure you want to Logout?", MsgBoxStyle.YesNo, "Warning!")
            Case MsgBoxResult.No
                Return
        End Select


        frmLoginInfo.Close()
        frmLogin.Show()
        Me.Close()

        UpdateLogs().Wait()
    End Sub

    Private Sub UserMaintenanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserMaintenanceToolStripMenuItem.Click
        OpenMenu(New frmUserMaintenance)
    End Sub

    Private Sub EmailMaintenanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EmailMaintenanceToolStripMenuItem.Click
        OpenMenu(New frmEmailTemplate)
    End Sub

    Private Sub CustomReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomReportToolStripMenuItem.Click
        OpenMenu(New frmCustomReport)
    End Sub

    Private Sub EmailReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EmailReportToolStripMenuItem.Click
        OpenMenu(New frmEmailReport)
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        Dim connectionString = String.Empty
        connectionString = ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString
        MsgBox($"You are currently connected to: {connectionString.Split(";")(0).Split("=")(1)}", MsgBoxStyle.OkOnly, "About")

    End Sub

    Private Sub ActualReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ActualReportToolStripMenuItem.Click
        OpenMenu(New frmActualDeductionReport)
    End Sub

    Private Sub FFPReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FFPReportToolStripMenuItem.Click
        OpenMenu(New frmFfpReport)
    End Sub

    Private Sub ToolStripSplitButton1_ButtonClick(sender As Object, e As EventArgs) Handles ToolStripSplitButton1.ButtonClick
        Try
            tsPending.Text = $"{EmailCount()}"
            tsSchedEmails.Text = $"{SchedEmailCount()}"
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
End Class