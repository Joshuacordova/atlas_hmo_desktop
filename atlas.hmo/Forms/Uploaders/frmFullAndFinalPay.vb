Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.FullAndFinaPayController
Imports System.IO
Imports System.Threading

Public Class frmFullAndFinalPay

    Dim attritionAndCancellationTemplate As String = "Full_And_FinalPay_Template"
    Dim tempId, templateFile As String
    Dim ExceptionRows, ExceptionDetails As New DataTable
    Dim attritionAndCancelationData As DataSet

    Private Sub frmFullAndFinalPay_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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


        Guna2TabControl1.ItemSize = New Size(130, 42)



        dgTemplateRows.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgTemplateRows.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgTemplateRows.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgProcessed.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcessed.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcessed.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgException.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ThemeStyle.HeaderStyle.ForeColor = Color.White
    End Sub

    <STAThread()>
    Sub DownloadTemplate()
        Try
            GetTemplate(attritionAndCancellationTemplate)

            MsgBox("Successfully downloaded", vbInformation, "Full and Final Pay")

            Process.Start(GetLocalTemplatePath())

        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        Try

            frmMain.ShowStatus("Downloading...")

            RunInAsync(New Thread(AddressOf DownloadTemplate))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub UploadFullandFinalPayAsync()
        Try
            Try

                attritionAndCancelationData = LoadAttritionAndCancellation(templateFile, tempId)

                Invoke(Sub()
                           dgTemplateRows.DataSource = attritionAndCancelationData.Tables(0)
                           If dgTemplateRows.Columns.Contains("Status") Then
                               dgTemplateRows.Columns.Remove("Status")
                           End If

                           dgTemplateRows.Columns.Remove("TempID")
                           dgTemplateRows.Columns.Remove("RowNo")

                           dgException.DataSource = attritionAndCancelationData.Tables(1)
                           ExceptionDetails = attritionAndCancelationData.Tables(1)
                           ExceptionRows = attritionAndCancelationData.Tables(2)

                           dgProcessed.DataSource = Nothing

                           Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count(), 0)
                           Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(attritionAndCancelationData.Tables(1)), 1)
                           Guna2TabControl1.TabPages(2).Text = TabLabel(0, 2)

                           Result()

                           If dgTemplateRows.Rows.Count = 0 Then
                               MsgBox($"No row to be uploaded, Please check template file.", vbExclamation, "Full and Final Pay")
                               btnSave.Enabled = False
                               Exit Sub
                           End If

                           If dgException.Rows.Count = 0 Then
                               MsgBox("Template has been validated, you may now proceed to saving to the  database", vbInformation, "Upload Template")
                               Guna2TabControl1.SelectedIndex = 0
                               btnSave.Enabled = True
                           End If

                           If attritionAndCancelationData.Tables(1).Rows.Count >= 1 Then
                               MsgBox($"Template has been validated and found {GetExceptionCount(attritionAndCancelationData.Tables(1))} exceptions, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
                           End If

                       End Sub)


            Catch ex As Exception
                ExceptionLog(ex)
            Finally
                Invoke(Sub()
                           frmMain.CloseStatus()
                       End Sub)
            End Try
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub UploadFullandFinalPay()
        Try
            templateFile = FileDialog()

            If String.IsNullOrEmpty(templateFile) Then
                MsgBox("No selected file", vbExclamation, "Upload Full and Final Pay Template")
                Exit Sub
            End If

            If Not Path.GetFileNameWithoutExtension(templateFile).Contains(attritionAndCancellationTemplate) Then
                MsgBox("Filename format is not followed. ", vbExclamation, "Upload Full and Final Pay Template")
                Exit Sub
            End If

            tempId = Date.Now.ToString("mmddyyyyhhmmssfff")

            frmMain.ShowStatus("Uploading...")
            RunInAsync(New Thread(AddressOf UploadFullandFinalPayAsync))

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        If dgTemplateRows.Rows.Count > 1 Then
            If MsgBox($"Data has been loaded in the 'Template Rows' tab. {Environment.NewLine}Click ""Yes"" if you want to upload a new file.", MsgBoxStyle.YesNo, "Upload Template") = MsgBoxResult.Yes Then
                UploadFullandFinalPay()
            End If
        Else
            UploadFullandFinalPay()
        End If
    End Sub
    Sub Result()

        txtTemplateSearch.Enabled = True
        btnTemplateSearch.Enabled = True

        If dgException.Rows.Count >= 1 Then

            InvalidGrids()
            Guna2TabControl1.SelectedIndex = 1

            btnSave.Enabled = False
            btnExport.Enabled = True

            txtExceptionsSearch.Enabled = True
            btnExceptionSearch.Enabled = True
        Else
            btnExport.Enabled = False
        End If

    End Sub

    Sub InvalidGrids()

        dgException.Columns(0).Width = 100
        dgException.Columns(1).Width = 150
        dgException.Columns(2).Width = 200

    End Sub


    Async Sub SaveAsync()
        Try
            attritionAndCancelationData = Await SaveAttritionAndCancellation(attritionAndCancelationData.Tables(0), attritionAndCancelationData.Tables(1), attritionAndCancellationTemplate, True, tempId)

            Invoke(Sub()
                       dgTemplateRows.DataSource = attritionAndCancelationData.Tables(2)

                       'dgTemplateRows.Columns("Status").Visible = False
                       'dgTemplateRows.Columns("RowNo").Visible = False

                       dgProcessed.DataSource = attritionAndCancelationData.Tables(0)
                       'dgProcessed.Columns("Status").Visible = False

                       dgException.DataSource = attritionAndCancelationData.Tables(1)
                       ExceptionDetails = attritionAndCancelationData.Tables(1)
                       ExceptionRows = attritionAndCancelationData.Tables(3)
                       'ExceptionRows.Columns().Remove("Fullname")
                       'ExceptionRows.Columns().Remove("CreatedDate")
                       'ExceptionRows.Columns().Remove("CreatedBy")

                       Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count(), 0)
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(attritionAndCancelationData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(dgProcessed.Rows.Count, 2)

                       Result()
                       txtProcessedSearch.Enabled = True
                       btnProcessedSearch.Enabled = True

                       If dgException.Rows.Count = 0 Then

                           Guna2TabControl1.SelectedIndex = 2
                           btnSave.Enabled = False
                           btnExport.Enabled = False

                           'dgTemplateRows.DataSource = Nothing
                           'btnTemplateSearch.Enabled = False
                           'txtTemplateSearch.Enabled = False
                       End If
                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       btnSave.Enabled = False
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If dgException.Rows.Count <= 0 And dgTemplateRows.Rows.Count <= 0 Then
            MsgBox("Please upload template first.", vbExclamation, "Full and Finalpay")
        Else
            Try
                frmMain.ShowStatus("Uploading....")

                RunInAsync(New Thread(AddressOf SaveAsync))
            Catch ex As Exception
                ExceptionLog(ex)
            End Try

        End If

    End Sub
    Sub ExportExceptionAsync()
        Try

            Dim newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, attritionAndCancellationTemplate, "Full_And_FinalPay")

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

        If btnProcessedSearch.Enabled = True Then
            dgTemplateRows.DataSource() = attritionAndCancelationData.Tables(2).Search(txtTemplateSearch.Text)
            dgTemplateRows.Columns("RowNo").Visible = False
        Else
            dgTemplateRows.DataSource() = attritionAndCancelationData.Tables(0).Search(txtTemplateSearch.Text)
        End If

    End Sub

    Private Sub btnProcessedSearch_Click(sender As Object, e As EventArgs) Handles btnProcessedSearch.Click
        dgProcessed.DataSource = attritionAndCancelationData.Tables(0).Search(txtProcessedSearch.Text)
    End Sub

    Private Sub bwFullAndFinalPay_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwFullAndFinalPay.DoWork
        DownloadTemplate()
    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint

    End Sub

    Private Sub btnExceptionSearch_Click(sender As Object, e As EventArgs) Handles btnExceptionSearch.Click
        dgException.DataSource = attritionAndCancelationData.Tables(1).Search(txtExceptionsSearch.Text)
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles btnListOfValidations.Click
        frmFullAndFinalPayValidationList.ShowDialog()
    End Sub
End Class