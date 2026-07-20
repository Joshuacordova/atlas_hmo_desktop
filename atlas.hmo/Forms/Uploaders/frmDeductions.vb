Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports System.IO
Imports System.Text
Imports atlas.hmo.ActualDeductionController
Imports System.ComponentModel
Imports System.Threading

Public Class frmDeductions
    Dim actualDeductionTemplate As String = "Actual_Deduction_Template"
    Dim actualDeductionData As DataSet
    Dim ExceptionRows, ExceptionDetails As New Data.DataTable

    Dim tempId, templateFile As String
    Private Sub frmDeductions_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Size = SubFormSize


        tempId = Date.Now.ToString("MMddyyyyhhmmssfff")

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

        dgValidDetails.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgException.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgProcess.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgValidDetails.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgValidDetails.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgValidDetails.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgProcess.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcess.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcess.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgException.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ThemeStyle.HeaderStyle.ForeColor = Color.White


        ActualDeductionTab.ItemSize = New Size(130, 30)

    End Sub

    Sub InvalidGrids()

        dgException.Columns(0).Width = 100
        dgException.Columns(1).Width = 150
        dgException.Columns(2).Width = 200


    End Sub

    Private Sub UploadActualAsync()
        Try
            actualDeductionData = LoadActualDeduction(templateFile, tempId)

            Invoke(Sub()
                       dgValidDetails.DataSource = actualDeductionData.Tables(0)

                       dgException.DataSource = actualDeductionData.Tables(1)
                       ExceptionDetails = actualDeductionData.Tables(1)
                       ExceptionRows = actualDeductionData.Tables(2)
                       dgProcess.DataSource = New DataTable

                       ActualDeductionTab.TabPages(0).Text = $"Template rows({dgValidDetails.Rows.Count})"
                       ActualDeductionTab.TabPages(1).Text = $"Exceptions({GetExceptionCount(actualDeductionData.Tables(1))})"

                       dgValidDetails.Columns.Remove("RowNo") ''RowNo
                       dgValidDetails.Columns.Remove("TempId") ''TempId
                       dgValidDetails.Columns("CreatedDate").Visible = False
                       dgValidDetails.Columns("CreatedBy").Visible = False
                       dgValidDetails.Columns("Action").Visible = False
                       dgValidDetails.Columns("TempPayoutDate").Visible = False

                       Result()

                       If dgValidDetails.Rows.Count = 0 Then
                           MsgBox($"No row to be uploaded, Please check template file.", vbExclamation, "Actual Deduction")
                           btnSave.Enabled = False
                           Exit Sub
                       End If

                       If actualDeductionData.Tables(1).Rows.Count = 0 Then
                           MsgBox($"Template has been validated, you may now proceed to saving to the database.", vbInformation, "Actual Deduction")
                           'btnSave.Enabled = True
                           ActualDeductionTab.SelectedIndex = 0
                           ActualDeductionTab.TabPages(2).Text = "Processed"
                           dgProcess.DataSource = Nothing

                       End If

                       If actualDeductionData.Tables(1).Rows.Count >= 1 Then
                           MsgBox($"Template has been validated and found {GetExceptionCount(actualDeductionData.Tables(1))} exceptions, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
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
    Private Sub UploadActualDeduction()
        Try
            templateFile = FileDialog()

            If String.IsNullOrEmpty(templateFile) Then
                MsgBox("No selected file", vbExclamation, "Upload Actual Deduction")
                Exit Sub
            End If

            If Not Path.GetFileNameWithoutExtension(templateFile).Contains(actualDeductionTemplate) Then
                MsgBox("Filename format is not followed. ", vbExclamation, "Upload Actual Deduction")
                Exit Sub
            End If


            frmMain.ShowStatus("Uploading...")
            RunInAsync(New Thread(AddressOf UploadActualAsync))



        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Try
            If dgValidDetails.Rows.Count > 1 Then
                If MsgBox($"Data has been loaded in the 'Template Rows' tab. {Environment.NewLine}Click ""Yes"" if you want to upload a new file.", MsgBoxStyle.YesNo, "Upload Template") = MsgBoxResult.Yes Then
                    UploadActualDeduction()
                End If

            Else
                UploadActualDeduction()
            End If

        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try

    End Sub

    Sub Result()

        txtTemplateSearch.Enabled = True
        btnTemplateSearch.Enabled = True

        If dgException.Rows.Count >= 1 Then

            InvalidGrids()

            ActualDeductionTab.SelectedIndex = 1
            btnSave.Enabled = False
            btnExport.Enabled = True

            txtExceptionsSearch.Enabled = True
            btnExceptionSearch.Enabled = True
        Else
            btnSave.Enabled = True
            btnExport.Enabled = False
        End If

    End Sub

    Sub SetGridTheme()

    End Sub



    <STAThread()>
    Sub DownloadTemplate()

        Try

            GetTemplate(actualDeductionTemplate)

            MsgBox("Successfully downloaded", vbInformation, "Get Template")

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
    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnTemplate.Click
        Try
            frmMain.ShowStatus("Downloading...")

            RunInAsync(New Thread(AddressOf DownloadTemplate))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub SaveAsych()
        Try
            actualDeductionData = Await SaveActualDeduction(actualDeductionData.Tables(0), actualDeductionData.Tables(1), actualDeductionTemplate, True, tempId)
            Invoke(Sub()
                       dgProcess.DataSource = actualDeductionData.Tables(0)
                       dgException.DataSource = actualDeductionData.Tables(1)
                       ExceptionDetails = actualDeductionData.Tables(1)
                       dgValidDetails.DataSource = actualDeductionData.Tables(2)

                       If actualDeductionData.Tables(1).Rows.Count > 1 Then
                           actualDeductionData.Tables(3).Columns.Remove("TempPayoutDate")
                           actualDeductionData.Tables(3).Columns.Remove("CreatedDate")
                           actualDeductionData.Tables(3).Columns.Remove("CreatedBy")
                           ExceptionRows = actualDeductionData.Tables(3)
                       End If

                       ActualDeductionTab.TabPages(0).Text = $"Template rows({dgValidDetails.Rows.Count})"
                       ActualDeductionTab.TabPages(1).Text = $"Exceptions({GetExceptionCount(actualDeductionData.Tables(1))})"
                       ActualDeductionTab.TabPages(2).Text = $"Processed({dgProcess.Rows.Count})"

                       Result()

                       txtProcessedSearch.Enabled = True
                       btnProcessedSearch.Enabled = True
                       btnSave.Enabled = False

                       If actualDeductionData.Tables(1).Rows.Count = 0 Then
                           ActualDeductionTab.SelectedIndex = 2
                           btnSave.Enabled = False
                           btnExport.Enabled = False

                           dgValidDetails.DataSource = Nothing
                           btnTemplateSearch.Enabled = False
                           txtTemplateSearch.Enabled = False

                       End If
                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                       btnSave.Enabled = False
                   End Sub)
        End Try

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            frmMain.ShowStatus("Saving to database...")

            RunInAsync(New Thread(AddressOf SaveAsych))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub
    Sub ExportExceptionAsync()
        Try
            Dim newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, actualDeductionTemplate, "Actual-Deduction")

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
        Try
            frmMain.ShowStatus("Exporting...")

            RunInAsync(New Thread(AddressOf ExportExceptionAsync))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub btnTemplateSearch_Click(sender As Object, e As EventArgs) Handles btnTemplateSearch.Click
        Try
            If btnProcessedSearch.Enabled = True Then
                dgValidDetails.DataSource() = actualDeductionData.Tables(3).Search(txtTemplateSearch.Text)
                dgValidDetails.Columns("RowNo").Visible = False
            Else
                dgValidDetails.DataSource() = actualDeductionData.Tables(0).Search(txtTemplateSearch.Text)
            End If
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub btnExceptionSearch_Click(sender As Object, e As EventArgs) Handles btnExceptionSearch.Click
        dgException.DataSource = actualDeductionData.Tables(1).Search(txtExceptionsSearch.Text)
    End Sub

    Private Sub btnProcessedSearch_Click(sender As Object, e As EventArgs) Handles btnProcessedSearch.Click
        dgProcess.DataSource = actualDeductionData.Tables(0).Search(txtProcessedSearch.Text)
    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint

    End Sub

    Private Sub bwActualDeductions_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwActualDeductions.DoWork
        DownloadTemplate()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        frmActualDeductionListValidationList.Show()
    End Sub
End Class