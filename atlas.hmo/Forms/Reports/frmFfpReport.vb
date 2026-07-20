Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.ReportService
Imports System.Threading

Public Class frmFfpReport
    Dim ffpReportTable As New DataTable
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

        dgFfpReportview.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgFfpReportview.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgFfpReportview.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgFfpReportview.ThemeStyle.HeaderStyle.ForeColor = Color.White
    End Sub

    Private Sub subMainPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Guna2ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnSearch_Click_1(sender As Object, e As EventArgs) Handles btnSearch.Click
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

            frmMain.ShowStatus("Loading...")
            RunInAsync(New Threading.Thread(AddressOf LoadFFPReport))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub LoadFFPReport()
        Try
            ffpReportTable = Await ReportController.LoadFFPReport(txtEmpNo.Text, dtpStartDate.Value.Date, dtpEndDate.Value.Date)
            Dim dateFormat = "MM/dd/yyyy HH:mm:ss"
            Invoke(Sub()
                       If ffpReportTable.Rows.Count > 1000 Then
                           If MsgBox($"The report is big and it will be downloaded if you click 'YES'. {vbNewLine}Click 'NO' to disregard.", MsgBoxStyle.YesNo, "FFP report") = MsgBoxResult.Yes Then
                               GenerateFFPReportAsync()
                               Process.Start(GetLocalReportTemplatePath())
                               Exit Sub
                           End If
                       Else
                           dgFfpReportview.DataSource = ffpReportTable
                           'dgEmailView.Columns(8).DefaultCellStyle.Format = dateFormat
                           'dgEmailView.Columns(10).DefaultCellStyle.Format = dateFormat
                           'dgEmailView.Columns(11).DefaultCellStyle.Format = dateFormat
                       End If

                       FfpReportTab.TabPages(0).Text = $"Rows({ffpReportTable.Rows.Count()})"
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
            If dgFfpReportview.Rows.Count = 0 Then
                MsgBox("No data display", MsgBoxStyle.Critical, "Email report")
                Exit Sub
            End If

            frmMain.ShowStatus("Generating report...")
            RunInAsync(New Thread(AddressOf GenerateFFPReportAsync))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub GenerateFFPReportAsync()
        Try
            Dim newFileName = GenerateFFPReport(ffpReportTable, "FFP_Report", "FFP")

            Await LoggerService.AuditTrailLogs(newFileName)
            MsgBox($"{newFileName} successfully generated.", vbInformation, "FFP report")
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