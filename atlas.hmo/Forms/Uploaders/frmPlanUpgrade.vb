Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.PlanUpgradeController
Imports System.IO
Imports System.Threading

Public Class frmPlanUpgrade

    Dim planUpgradeTamplate As String = "Plan_Upgrade_Template"
    Dim tempId, templateFile As String
    Dim ExceptionRows, ExceptionDetails As New DataTable
    Dim planUpgradeData As DataSet

    Private Sub frmPlanUpgrade_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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


        dgTemplateRows.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgException.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgProcessed.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
    End Sub
    <STAThread>
    Sub DownloadTemplate()
        Try
            GetTemplate(planUpgradeTamplate)

            MsgBox("Successfully downloaded", vbInformation, "Get Plan Upgrade Template")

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

    Private Sub UploadPlanUpgradeAsync()
        Try
            planUpgradeData = LoadPlanUpgrade(templateFile, tempId)

            Invoke(Sub()
                       dgTemplateRows.DataSource = planUpgradeData.Tables(0)
                       dgException.DataSource = planUpgradeData.Tables(1)
                       ExceptionDetails = planUpgradeData.Tables(1)
                       ExceptionRows = planUpgradeData.Tables(2)
                       dgProcessed.DataSource = Nothing


                       Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count(), 0)
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(planUpgradeData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(0, 2)

                       ''''----Remove extra columns that does not in the template
                       dgTemplateRows.Columns.Remove("Action") ''Actio
                       dgTemplateRows.Columns.Remove("RowNo") ''RowNo
                       dgTemplateRows.Columns.Remove("TempId") ''TempId
                       dgTemplateRows.Columns.Remove("UploadedBy") ''UploadedBy
                       dgTemplateRows.Columns.Remove("DateReported") ''DateReported
                       dgTemplateRows.Columns.Remove("EmployeeEmail") ''EmployeeEmail
                       dgTemplateRows.Columns.Remove("SupervisorEmail") ''SupervisorEmail
                       dgTemplateRows.Columns.Remove("MemberType") ''MemberType

                       'dgTemplateRows = PayrollInputService.RenameDatagridHeader(dgTemplateRows, "Plan_Upgrade")

                       Result()

                       If dgTemplateRows.Rows.Count = 0 Then
                           MsgBox($"No row to be uploaded, Please check template file.", vbExclamation, "Plan Upgrade")
                           btnSave.Enabled = False
                           Exit Sub
                       End If

                       If dgException.Rows.Count = 0 Then
                           MsgBox("Template has been validated, you may now proceed to saving to the  database", vbInformation, "Upload Template")
                           Guna2TabControl1.SelectedIndex = 0
                           btnSave.Enabled = True
                       End If

                       If planUpgradeData.Tables(1).Rows.Count >= 1 Then
                           MsgBox($"Template has been validated and found {GetExceptionCount(planUpgradeData.Tables(1))} exceptions, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
                       End If

                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
    Private Sub UploadPlanUpgrade()
        Try
            templateFile = FileDialog()

            If String.IsNullOrEmpty(templateFile) Then
                MsgBox("No selected file", vbExclamation, "Upload Plan Upgrade Template")
                Exit Sub
            End If

            If Not Path.GetFileNameWithoutExtension(templateFile).Contains(planUpgradeTamplate) Then
                MsgBox("Filename format is not followed. ", vbExclamation, "Upload Plan Upgrade Template")
                Exit Sub
            End If

            tempId = Date.Now.ToString("mmddyyyyhhmmssfff")

            frmMain.ShowStatus("Uploading...")
            RunInAsync(New Thread(AddressOf UploadPlanUpgradeAsync))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        If dgTemplateRows.Rows.Count > 1 Then
            If MsgBox($"Data has been loaded in the 'Template Rows' tab. {Environment.NewLine}Click ""Yes"" if you want to upload a new file.", MsgBoxStyle.YesNo, "Upload Template") = MsgBoxResult.Yes Then
                UploadPlanUpgrade()
            End If
        Else
            UploadPlanUpgrade()
        End If
    End Sub
    Sub Result()

        txtTemplateSearch.Enabled = True
        btnTemplateSearch.Enabled = True
        If dgException.Rows.Count >= 1 Then

            InvalidGrids()
            Guna2TabControl1.SelectedIndex = 1
            'MsgBox($"Please check 'Exception Tab' for details.", vbExclamation, "Upload Template")
            btnSave.Enabled = False

            txtExceptionsSearch.Enabled = True
            btnExceptionSearch.Enabled = True
        Else
            ValidGrids()
        End If

    End Sub

    Sub InvalidGrids()

        dgException.Columns(0).Width = 100
        dgException.Columns(1).Width = 150
        dgException.Columns(2).Width = 200

        dgException.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml("#073474")
        dgException.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#073474")
        dgException.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgTemplateRows.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml("#073474")
        dgTemplateRows.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#073474")
        dgTemplateRows.ThemeStyle.HeaderStyle.ForeColor = Color.White

    End Sub

    Sub ValidGrids()

        dgTemplateRows.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml("#073474")
        dgTemplateRows.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#073474")
        dgTemplateRows.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgProcessed.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml("#073474")
        dgProcessed.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#073474")
        dgProcessed.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgException.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
    End Sub
    Async Sub SaveAsync()
        Try

            planUpgradeData = Await SavePlanUpgrade(planUpgradeData.Tables(0), planUpgradeData.Tables(1), planUpgradeTamplate, True, tempId)

            Invoke(Sub()
                       dgProcessed.DataSource = planUpgradeData.Tables(0)
                       dgException.DataSource = planUpgradeData.Tables(1)
                       ExceptionDetails = planUpgradeData.Tables(1)
                       ExceptionRows = planUpgradeData.Tables(2)

                       'Rename header
                       'dgProcessed = PayrollInputService.RenameDatagridHeader(dgProcessed, "Plan_Upgrade")

                       Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count(), 0)
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(planUpgradeData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(dgProcessed.Rows.Count, 2)

                       Result()

                       txtProcessedSearch.Enabled = True
                       btnProcessedSearch.Enabled = True
                       btnSave.Enabled = False

                       If dgException.Rows.Count = 0 Then
                           'MsgBox("Template rows has been successfully uploaded to the database", vbInformation, "Save Plan Upgrade")
                           Guna2TabControl1.SelectedIndex = 2
                           btnSave.Enabled = False
                       End If

                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            If dgException.Rows.Count <= 0 And dgTemplateRows.Rows.Count <= 0 Then

                MsgBox("Please upload template first.", vbExclamation, "Save Plan Upgrade")
            Else
                frmMain.ShowStatus("Uploading....")

                RunInAsync(New Thread(AddressOf SaveAsync))
            End If


        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Sub ExportExceptionAsync()
        Try
            Dim newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, planUpgradeTamplate, "Plan_Upgrade")

            MsgBox($"Successfully Exported {newFileName}", vbInformation, "Export Exceptions")

            Process.Start(GetLocalExceptionTemplatePath())
        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                       btnSave.Enabled = False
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

    Private Sub dgException_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgException.CellContentClick

    End Sub

    Private Sub btnTemplateSearch_Click(sender As Object, e As EventArgs) Handles btnTemplateSearch.Click
        If btnProcessedSearch.Enabled = True Then
            dgTemplateRows.DataSource() = planUpgradeData.Tables(2).Search(txtTemplateSearch.Text)
            dgTemplateRows.Columns.Remove("RowNo")
        Else
            dgTemplateRows.DataSource() = planUpgradeData.Tables(0).Search(txtTemplateSearch.Text)
        End If
    End Sub

    Private Sub btnExceptionSearch_Click(sender As Object, e As EventArgs) Handles btnExceptionSearch.Click
        dgException.DataSource = planUpgradeData.Tables(1).Search(txtExceptionsSearch.Text)
    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint

    End Sub

    Private Sub btnProcessedSearch_Click(sender As Object, e As EventArgs) Handles btnProcessedSearch.Click
        dgProcessed.DataSource = planUpgradeData.Tables(0).Search(txtProcessedSearch.Text)
    End Sub


    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        frmPlanUpgardeValidationList.Show()
    End Sub
End Class