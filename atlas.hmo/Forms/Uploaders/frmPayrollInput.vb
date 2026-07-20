Imports atlas.hmo.UtilityService
Imports atlas.hmo.PayrollInputController
Imports atlas.hmo.LoggerService
Imports System.IO
Imports System.Text
Imports System.ComponentModel
Imports System.Threading

Public Class frmPayrollInput
    Dim payrollInputTemplate As String = "PayrollInput_Template"
    Dim payrollInputData As DataSet
    Dim ExceptionRows, ExceptionDetails As New DataTable
    Dim tempId, templateFile As String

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


        dgException.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgUpload.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgProcess.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgUpload.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgUpload.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgUpload.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgProcess.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcess.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcess.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgException.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ThemeStyle.HeaderStyle.ForeColor = Color.White

        PayrollTabControl.ItemSize = New Size(130, 30)


    End Sub

    <STAThread()>
    Sub DownloadTemplate()
        Try
            GetTemplate(payrollInputTemplate)
            MsgBox("Successfully downloaded", vbInformation, "Payroll Input Template")

            Process.Start(GetLocalTemplatePath)
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    <STAThread()>
    Private Sub btnGenerateTemplate_Click(sender As Object, e As EventArgs) Handles btnGenerateTemplate.Click
        Try

            frmMain.ShowStatus("Downloading...")

            RunInAsync(New Thread(AddressOf DownloadTemplate))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
    Sub UploadPayrollInput()
        Try
            templateFile = FileDialog()

            If String.IsNullOrEmpty(templateFile) Then
                MsgBox("No selected file", vbExclamation, "Payroll Input Template")
                Exit Sub
            End If

            If Not Path.GetFileNameWithoutExtension(templateFile).Contains(payrollInputTemplate) Then
                MsgBox("Filename format is not followed. ", vbExclamation, "Payroll Input Template")
                Exit Sub
            End If
            tempId = Date.Now.ToString("MMddyyyyhhmmssfff")


            frmMain.ShowStatus("Uploading...")
            RunInAsync(New Thread(AddressOf UploadPayrollAsync))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub UploadPayrollAsync()
        Try
            payrollInputData = LoadPayrollInput(templateFile, tempId)

            Invoke(Sub()
                       dgUpload.DataSource = payrollInputData.Tables(0)
                       dgUpload.Columns.Remove("TempId")
                       dgUpload.Columns.Remove("IsFromAmendment")

                       dgUpload = PayrollInputService.RenameDatagridHeader(dgUpload, "Payroll_Input") 'Rename header

                       If payrollInputData.Tables(0).Columns.Contains("RowNo") Then
                           dgUpload.Columns.Remove("RowNo")
                       End If

                       dgException.DataSource = payrollInputData.Tables(1)

                       'remove Columns
                       payrollInputData.Tables(2).Columns.RemoveAt(34)
                       ExceptionDetails = payrollInputData.Tables(1)
                       ExceptionRows = payrollInputData.Tables(2)

                       dgProcess.DataSource = New DataTable

                       PayrollTabControl.TabPages(0).Text = $"Template rows({dgUpload.Rows.Count})"
                       PayrollTabControl.TabPages(1).Text = $"Exceptions({dgException.Rows.Count})"


                       Result()

                       If payrollInputData.Tables(0).Rows.Count = 0 Then
                           MsgBox($"No row to be uploaded, Please check template file.", vbExclamation, "Payroll Input")
                           btnApplyRecords.Enabled = False
                           Exit Sub
                       End If

                       If payrollInputData.Tables(1).Rows.Count = 0 Then
                           MsgBox($"Template has been validated, you may now proceed to saving to the database.", vbInformation, "Payroll Input")
                           btnApplyRecords.Enabled = True
                           PayrollTabControl.SelectedIndex = 0
                           PayrollTabControl.TabPages(2).Text = "Processed"
                           dgProcess.DataSource = Nothing
                           btnApplyRecords.Enabled = True
                       Else
                           btnApplyRecords.Enabled = False

                       End If

                       If payrollInputData.Tables(1).Rows.Count >= 1 Then
                           MsgBox($"Template has been validated and found {GetExceptionCount(payrollInputData.Tables(1))} exceptions, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
                       End If


                   End Sub)

        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub



    Private Sub btnUploadTemplate_Click(sender As Object, e As EventArgs) Handles btnUploadTemplate.Click
        If dgUpload.Rows.Count > 1 Then
            If MsgBox($"Data has been loaded in the 'Template Rows' tab. {Environment.NewLine}Click ""Yes"" if you want to upload a new file.", MsgBoxStyle.YesNo, "Upload Template") = MsgBoxResult.Yes Then
                UploadPayrollInput()
            End If
        Else
            UploadPayrollInput()
        End If

    End Sub

    Sub Result()

        txtTemplateSearch.Enabled = True
        btnTemplateSearch.Enabled = True

        If dgException.Rows.Count >= 1 Then

            'InvalidGrids()

            PayrollTabControl.SelectedIndex = 1
            btnExport.Enabled = True
            btnApplyRecords.Enabled = False



            txtExceptionsSearch.Enabled = True
            btnExceptionSearch.Enabled = True
        Else

            'ValidGrids()
            btnExport.Enabled = False
        End If

    End Sub

    Async Sub SaveAsynch()
        Try
            payrollInputData = Await SavePayrollInput(payrollInputData.Tables(0), payrollInputData.Tables(1), payrollInputTemplate, True, tempId)

            Invoke(Sub()
                       dgProcess.DataSource = payrollInputData.Tables(0)

                       dgProcess = PayrollInputService.RenameDatagridHeader(dgProcess, "Payroll_Input") 'Rename header

                       dgException.DataSource = payrollInputData.Tables(1)
                       ExceptionDetails = payrollInputData.Tables(1)
                       dgUpload.DataSource = payrollInputData.Tables(2)
                       ExceptionRows = payrollInputData.Tables(3)

                       PayrollTabControl.TabPages(0).Text = $"Template rows({dgUpload.Rows.Count()})"
                       PayrollTabControl.TabPages(1).Text = $"Exceptions({GetExceptionCount(payrollInputData.Tables(1))})"
                       PayrollTabControl.TabPages(2).Text = $"Processed({dgProcess.Rows.Count})"

                       Result()

                       txtProcessedSearch.Enabled = True
                       btnProcessedSearch.Enabled = True

                       If payrollInputData.Tables(1).Rows.Count = 0 Then
                           'MsgBox("Successfully saved.", vbInformation, "Save Payroll Input")
                           PayrollTabControl.SelectedIndex = 2
                           btnApplyRecords.Enabled = False

                           dgUpload.DataSource = payrollInputData.Tables(2)
                       End If

                   End Sub)
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                       btnApplyRecords.Enabled = False
                   End Sub)
        End Try
    End Sub
    Private Sub btnApplyRecords_Click(sender As Object, e As EventArgs) Handles btnApplyRecords.Click


        If dgException.Rows.Count <= 0 And dgUpload.Rows.Count <= 0 Then

            MsgBox("Please upload template first.", vbExclamation, "Save Payroll Input")

        Else

            Try
                frmMain.ShowStatus("Uploading....")

                RunInAsync(New Thread(AddressOf SaveAsynch))

            Catch ex As Exception
                ExceptionLog(ex)
            End Try

        End If


    End Sub

    Sub ExportExceptionsAsync()
        Try

            Dim newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, payrollInputTemplate, "Payroll-Input")

            MsgBox($"Successfully Exported {newFileName}", vbInformation, "Export Exceptions")

            Process.Start(GetLocalExceptionTemplatePath())

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click


        If dgException.Rows.Count <= 0 Then

            MsgBox("No exception found.", vbExclamation, "Export Exceptions")
        Else
            frmMain.ShowStatus("Exporting...")

            RunInAsync(New Thread(AddressOf ExportExceptionsAsync))

        End If

    End Sub

    Private Sub btnTemplateSearch_Click(sender As Object, e As EventArgs) Handles btnTemplateSearch.Click
        Try
            If btnProcessedSearch.Enabled = True Then
                dgUpload.DataSource() = payrollInputData.Tables(2).Search(txtTemplateSearch.Text)
            Else
                dgUpload.DataSource() = payrollInputData.Tables(0).Search(txtTemplateSearch.Text)
            End If
        Catch ex As Exception
            ExceptionLog(ex)
        End Try


    End Sub

    Private Sub btnExceptionSearch_Click(sender As Object, e As EventArgs) Handles btnExceptionSearch.Click
        dgException.DataSource() = payrollInputData.Tables(1).Search(txtExceptionsSearch.Text)
    End Sub

    Private Sub btnProcessedSearch_Click(sender As Object, e As EventArgs) Handles btnProcessedSearch.Click
        dgProcess.DataSource = payrollInputData.Tables(0).Search(txtProcessedSearch.Text)
    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint

    End Sub

    Private Sub bwPayrollInput_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwPayrollInput.DoWork
        DownloadTemplate()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        frmPayrollInputValidationList.Show()
    End Sub
End Class