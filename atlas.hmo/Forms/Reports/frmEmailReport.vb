Imports atlas.hmo.UtilityService
Imports atlas.hmo.ReportService
Imports atlas.hmo.LoggerService
Imports System.Threading

Public Class frmEmailReport
    Dim reportType As String
    Dim emailSet As New DataTable
    Dim reportFile = String.Empty

    Private Sub frmEnrollment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Size = SubFormSize

        subFormBodyPanel.Anchor = AnchorStyles.Right + AnchorStyles.Left + AnchorStyles.Bottom + AnchorStyles.Top
        subFormHeaderPanel.Anchor = AnchorStyles.Right + AnchorStyles.Left + AnchorStyles.Top

        subFormBodyPanel.Location = SubFormBodyPanelLocation
        subFormHeaderPanel.Location = SubFormHeaderPanelLocation

        subFormBodyPanel.Size = SubFormBodyPanelSize
        subFormHeaderPanel.Size = SubFormHeaderPanelSize

        Dim header As frmHeader = New frmHeader
        header.Anchor = AnchorStyles.Right + AnchorStyles.Left
        header.TopLevel = False
        header.lblHeaderTitle.Text = Me.Text
        subFormHeaderPanel.Controls.Add(header)
        header.Show()

        dgEmailView.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgEmailView.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgEmailView.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgEmailView.ThemeStyle.HeaderStyle.ForeColor = Color.White

        cboTransacType.Items.Clear()
        cboTransacType.Items.Add("")
        cboTransacType.Items.Add("Enrollment")
        cboTransacType.Items.Add("Payroll Input")
        cboTransacType.Items.Add("Plan Upgrade")

    End Sub

    Private Sub subMainPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Guna2ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim daysCount = (dtpEndDate.Value.Date - dtpStartDate.Value.Date).TotalDays

            If dtpStartDate.Value.Date > dtpEndDate.Value.Date Then
                MsgBox("Invalid date filter", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If
            If daysCount >= 30 Then
                MsgBox("Date filter should be 30 days only.", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            If cboTransacType.Text = "" Then
                MsgBox("Please select template type", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            reportType = cboTransacType.Text

            If reportType = "Enrollment" Then
                reportFile = "Enrollment_Email_Report"

            End If

            If reportType = "Payroll Input" Then
                reportFile = "Payroll_Input_Email_Report"
            End If


            If reportType = "Plan Upgrade" Then
                reportFile = "Plan_Upgrade_Email_Report"
            End If

            frmMain.ShowStatus("Loading...")
            RunInAsync(New Threading.Thread(AddressOf LoadEmail))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub LoadEmail()
        Try
            emailSet = Await ReportController.LoadEmail(reportType, dtpStartDate.Value.Date, dtpEndDate.Value.Date)
            Dim dateFormat = "MM/dd/yyyy HH:mm:ss"

            Invoke(Sub()
                       If emailSet.Rows.Count > 1000 Then
                           If MsgBox($"The report is big and it will be downloaded if you click 'YES'. {vbNewLine}Click 'NO' to disregard.", MsgBoxStyle.YesNo, "Email report") = MsgBoxResult.Yes Then
                               Dim newFileName = GenerateReport(emailSet, $"{reportFile}", "Emails")
                               MsgBox($"{newFileName} successfully generated.", vbInformation, "Custom report")
                               Process.Start(GetLocalReportTemplatePath())
                               Exit Sub
                           End If
                       Else
                           dgEmailView.DataSource = emailSet
                           'dgEmailView.Columns(8).DefaultCellStyle.Format = dateFormat
                           'dgEmailView.Columns(10).DefaultCellStyle.Format = dateFormat
                           'dgEmailView.Columns(11).DefaultCellStyle.Format = dateFormat
                       End If

                       MemberTab.TabPages(0).Text = $"Email rows({emailSet.Rows.Count()})"
                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Function GenerateReport(dTable As DataTable, fileName As String, sheetName As String) As String
        Try
            Dim newFileName = ExportEmailReports(dTable, fileName, sheetName)
            Return newFileName
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

        Return Nothing
    End Function

    Async Sub GenerateEmailReportAsync()
        Try
            Dim newFileName = GenerateReport(emailSet, $"{reportFile}", "Emails")

            Await LoggerService.AuditTrailLogs(newFileName)
            MsgBox($"{newFileName} successfully generated.", vbInformation, "Custom report")
            Process.Start(GetLocalReportTemplatePath())
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Try
            If dgEmailView.Rows.Count = 0 Then
                MsgBox("No data display", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            frmMain.ShowStatus("Generating report...")
            RunInAsync(New Thread(AddressOf GenerateEmailReportAsync))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub subFormHeaderPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormHeaderPanel.Paint

    End Sub
End Class