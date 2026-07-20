Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports System.Threading

Public Class frmActualDeductionReport
    Dim actualTable As New DataTable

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

        dgReportRows.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgReportRows.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgReportRows.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgReportRows.ThemeStyle.HeaderStyle.ForeColor = Color.White


    End Sub

    Private Sub subMainPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Guna2ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try

            If dtpStartDate.Value.Date > dtpEndDate.Value.Date Then
                MsgBox("Invalid date filter", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            Dim daysCount = (dtpEndDate.Value.Date - dtpStartDate.Value.Date).TotalDays
            If daysCount >= 30 Then
                MsgBox("Date filter should be 30 days only.", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            frmMain.ShowStatus("Loading...")
            RunInAsync(New Thread(AddressOf LoadActualReport))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub LoadActualReport()
        Try
            actualTable = Await ReportController.LoadActualReport(dtpStartDate.Value.Date, dtpEndDate.Value.Date, txtEmpNo.Text)
            Invoke(Sub()
                       If actualTable.Rows.Count > 1000 Then
                           If MsgBox($"The report is big and it will be downloaded if you click 'YES'. {vbNewLine}Click 'NO' to disregard.", MsgBoxStyle.YesNo, "Actual report") = MsgBoxResult.Yes Then
                               Dim newFileName = ReportService.GenerateActualReport(actualTable, "Deduction_Report", "Actual_Report")
                               MsgBox($"{newFileName} successfully generated.", vbInformation, "Actual report")
                               Process.Start(GetLocalReportTemplatePath())
                               Exit Sub
                           End If
                       Else
                           dgReportRows.DataSource = actualTable
                       End If

                       DeductionTab.TabPages(0).Text = $"Rows({actualTable.Rows.Count})"
                   End Sub)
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
            If dgReportRows.Rows.Count = 0 Then
                MsgBox("No data display", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            frmMain.ShowStatus("Generating report...")
            RunInAsync(New Thread(AddressOf GenerateActReportAsync))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub GenerateActReportAsync()
        Try
            'Dim newFileName = GenerateReport(actualTable, "Deduction_Report", "Actual_Report")
            Dim newFileName = ReportService.GenerateActualReport(actualTable, "Deduction_Report", "Actual_Report")

            Await LoggerService.AuditTrailLogs(newFileName)
            MsgBox($"{newFileName} successfully generated.", vbInformation, "Actual report")
            Process.Start(GetLocalReportTemplatePath())
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
End Class