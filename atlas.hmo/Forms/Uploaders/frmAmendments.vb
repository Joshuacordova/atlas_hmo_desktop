Imports System.Runtime.InteropServices
Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.AmendmentController
Imports System.Threading
Imports System.IO
Imports atlas.hmo.ReportService

Public Class frmAmendments

    Dim amendmentAddTamplate As String = "Amendment_Add_Template"
    Dim amendmentUpdateTamplate As String = "Amendment_Update_Template"
    Dim amendmentDeleteTamplate As String = "Amendment_Delete_Template"

    Dim rankAndAssignmentCategory As New DataSet

    Dim tempId, templateFile, selectedTemplate As String
    Dim ExceptionRows, ExceptionDetails, TemplateRows As Data.DataTable

    Dim _enrollmentService As EnrollmentService
    Dim amendmentData As DataSet

    Public Shared hasEmpNo, hasCardNo, hasFirstName, hasLastName, hasMiddleName As Boolean
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        _enrollmentService = New EnrollmentService

    End Sub


    <DllImport("user32.dll")>
    Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal Msg As UInt32, ByVal wParam As Int32, ByVal lParam As Int32) As IntPtr

    End Function

    Private Const CB_SETITEMHEIGHT As Int32 = &H153

    Private Sub SetComboBoxHeight(ByVal comboBoxHandle As IntPtr, ByVal comboBoxDesiredHeight As Int32)
        SendMessage(comboBoxHandle, CB_SETITEMHEIGHT, -1, comboBoxDesiredHeight)
    End Sub


    Private Sub frmEnrollment_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        SetComboBoxHeight(cmbGetTamplate.Handle, 23.5)
        cmbGetTamplate.Refresh()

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

        dgException.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgTemplateRows.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light
        dgProcessed.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgTemplateRows.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgTemplateRows.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgTemplateRows.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgProcessed.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcessed.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgProcessed.ThemeStyle.HeaderStyle.ForeColor = Color.White

        dgException.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgException.ThemeStyle.HeaderStyle.ForeColor = Color.White

        cmbGetTamplate.Items.Add("Get Template")
        cmbGetTamplate.Items.Add("Add Template")
        cmbGetTamplate.Items.Add("Update Template")
        cmbGetTamplate.Items.Add("Delete Template")

        cmbGetTamplate.SelectedIndex = 0
    End Sub

    Public Async Sub DownloadTemplate()
        Try

            Invoke(Sub()
                       Select Case cmbGetTamplate.SelectedIndex
                           Case 1
                               selectedTemplate = amendmentAddTamplate
                           Case 2
                               selectedTemplate = amendmentUpdateTamplate
                           Case 3
                               selectedTemplate = amendmentDeleteTamplate
                       End Select
                   End Sub)


            If selectedTemplate = "Amendment_Add_Template" Then

                If rankAndAssignmentCategory.Tables.Count = 0 Then
                    rankAndAssignmentCategory = Await _enrollmentService.LoadRankAndAssignmentCategory()
                End If

                GetTemplate(selectedTemplate, rankAndAssignmentCategory, 2, 4)
            Else

                GetTemplate(selectedTemplate)
            End If


            MsgBox("Successfully downloaded.", vbInformation, "Get Amendment Template")

            Process.Start(GetLocalTemplatePath())


        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Sub Result()


        If dgException.Rows.Count >= 1 Then

            InvalidGrids()
            Guna2TabControl1.SelectedIndex = 1

        ElseIf dgTemplateRows.Rows.Count <= 0 Then
            Guna2TabControl1.SelectedIndex = 0
            MsgBox($"No rows to be uploaded, please check template file.", vbExclamation, "Upload Template")

        End If

    End Sub

    Sub InvalidGrids()

        dgException.Columns(0).Width = 100
        dgException.Columns(1).Width = 150
        dgException.Columns(2).Width = 200

    End Sub


    Async Sub SaveAsych()

        Try
            If templateFile.Contains("Amendment_Add") Then
                amendmentData = Await SaveAmendment(amendmentData.Tables(0), amendmentData.Tables(1), selectedTemplate, True, tempId)
            End If

            If templateFile.Contains("Amendment_Update") Then
                amendmentData = Await SaveAmendmentUpdate(amendmentData.Tables(0), amendmentData.Tables(1), selectedTemplate, True, tempId)

            End If

            If templateFile.Contains("Amendment_Delete") Then
                amendmentData = Await SaveAmendmentDelete(amendmentData.Tables(0), amendmentData.Tables(1), selectedTemplate, True, tempId)

            End If


            Invoke(Sub()
                       dgProcessed.DataSource = amendmentData.Tables(0)

                       If Not templateFile.Contains("Amendment_Delete_Template") Then
                           dgProcessed = PayrollInputService.RenameDatagridHeader(dgProcessed, "Amendment")
                       End If

                       dgException.DataSource = amendmentData.Tables(1)
                       ExceptionDetails = amendmentData.Tables(1)


                       If templateFile.Contains("Amendment_Delete") Then
                           'Template rows
                           dgTemplateRows.DataSource = amendmentData.Tables(3)
                           dgTemplateRows.Columns("OriginalExpiryDate").Visible = False
                           dgTemplateRows.Columns("IsPrincipal").Visible = False
                           dgTemplateRows.Columns("EmployeeNo").Visible = False

                           'Processed rows
                           dgProcessed.Columns("Action").Visible = False
                           dgProcessed.Columns("DateReported").Visible = False
                           dgProcessed.Columns("ReportedBy").Visible = False
                           dgProcessed.Columns("TempId").Visible = False
                           dgProcessed.Columns("FinalPayStatus").Visible = False

                           amendmentData.Tables(2).Columns.Remove("DateReported")
                           amendmentData.Tables(2).Columns.Remove("Action")
                           amendmentData.Tables(2).Columns.Remove("ReportedBy")
                           amendmentData.Tables(2).Columns.Remove("FinalPayStatus")
                           amendmentData.Tables(2).Columns.Remove("EmployeeNo")
                           amendmentData.Tables(2).Columns.Remove("OriginalExpiryDate")
                           amendmentData.Tables(2).Columns.Remove("PayrollInputAction")
                           amendmentData.Tables(2).Columns.Remove("TempId")
                           amendmentData.Tables(2).Columns.Remove("IsPrincipal")


                       Else
                           'dgTemplateRows.DataSource = amendmentData.Tables(2)

                       End If


                       ExceptionRows = amendmentData.Tables(2)

                       Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count(), 0)
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(amendmentData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(dgProcessed.Rows.Count, 2)

                       If templateFile.Contains("Amendment_Add") Then
                           dgProcessed.Columns("DateReported").Visible = False
                           dgProcessed.Columns("ReportedBy").Visible = False
                           dgProcessed.Columns("Action").Visible = False
                           dgProcessed.Columns("OriginalExpiryDate").Visible = False
                           dgProcessed.Columns("PayrollInputAction").Visible = False
                           dgProcessed.Columns("TempId").Visible = False
                           dgProcessed.Columns("FinalPayStatus").Visible = False

                           btnExportTemplate.Visible = True
                       End If

                       Result()

                       If dgException.Rows.Count = 0 Then
                           Guna2TabControl1.SelectedIndex = 2
                           btnSave.Enabled = False
                       End If

                       If dgProcessed.Rows.Count >= 1 Then
                           btnProcessedSearch.Enabled = True
                       End If

                       If dgException.Rows.Count >= 1 Then
                           btnExceptionSearch.Enabled = True
                       End If

                       btnSave.Enabled = False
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

            If dgException.Rows.Count <= 0 And dgTemplateRows.Rows.Count <= 0 Then

                MsgBox("Please upload template first.", vbExclamation, "Save Amendment")

            Else
                Try

                    frmMain.ShowStatus("Preparing rows..")

                    RunInAsync(New Thread(AddressOf SaveAsych))
                Catch ex As Exception
                    ExceptionLog(ex)
                End Try

            End If


        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub btnExceptionSearch_Click(sender As Object, e As EventArgs) Handles btnExceptionSearch.Click

        dgException.DataSource = amendmentData.Tables(1).Search(txtExceptionSearch.Text)

    End Sub

    Sub ExportExceptionAsync()
        Try

            Dim newFileName = ""

            If templateFile.Contains("Amendment_Add") Then
                ExceptionRows.Columns.Remove("UniqueId")
                newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, amendmentAddTamplate, "Amendment_Add", rankAndAssignmentCategory, 2, 4, True)
            End If

            If templateFile.Contains("Amendment_Update") Then
                newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, amendmentUpdateTamplate, "Amendment_Update", rankAndAssignmentCategory, 2, 4, True)

            End If

            If templateFile.Contains("Amendment_Delete") Then
                newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, amendmentDeleteTamplate, "Amendment_Delete", rankAndAssignmentCategory, 2, 4, True)

            End If

            If newFileName = "" Then
                MsgBox($"No rows to be export.", vbExclamation, "Export Exceptions")
                Return
            End If

            MsgBox($"Successfully Exported {newFileName}.", vbInformation, "Export Exceptions")

            Process.Start(GetLocalExceptionTemplatePath())


        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try

    End Sub

    Sub ExportAmendmentProcess()
        Try
            Dim newFileName = ExportAmendmentProcessedAsync(amendmentData.Tables(0), "PayrollInput_Template", "Payroll-Input")

            MsgBox($"Successfully Exported {newFileName}.", vbInformation, "Export Payroll Input")

            Process.Start(GetLocalTemplatePath())
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnExportTemplate_Click(sender As Object, e As EventArgs) Handles btnExportTemplate.Click
        Try
            frmMain.ShowStatus("Exporting Payroll Input template...")
            RunInAsync(New Thread(AddressOf ExportAmendmentProcess))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If dgException.Rows.Count <= 0 Then

                MsgBox("No exception found.", vbExclamation, "Export Exceptions")
            Else
                frmMain.ShowStatus("Exporting...")
                RunInAsync(New Thread(AddressOf ExportExceptionAsync))
            End If



        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub btnTemplateSearch_Click(sender As Object, e As EventArgs) Handles btnTemplateSearch.Click
        dgTemplateRows.DataSource = TemplateRows.Search(txtTemplateSearch.Text)
    End Sub

    Private Sub btnProcessedSearch_Click(sender As Object, e As EventArgs) Handles btnProcessedSearch.Click
        dgProcessed.DataSource = amendmentData.Tables(0).Search(txtProcessedSearch.Text)
    End Sub




    Async Sub UploadAsync()
        Try

            If rankAndAssignmentCategory.Tables.Count = 0 Then
                rankAndAssignmentCategory = Await _enrollmentService.LoadRankAndAssignmentCategory()
            End If

            If Path.GetFileName(templateFile).Contains("Amendment_Add_Template") Then

                amendmentData = LoadAmendment(templateFile, tempId, rankAndAssignmentCategory, "Add")

            End If

            If Path.GetFileName(templateFile).Contains("Amendment_Update_Template") Then
                amendmentData = LoadAmendment(templateFile, tempId, rankAndAssignmentCategory, "Update")

            End If

            If templateFile.Contains("Amendment_Delete_Template") Then
                amendmentData = LoadAmendment(templateFile, tempId, rankAndAssignmentCategory, "Delete")
            End If



            Invoke(Sub()

                       dgTemplateRows.DataSource = amendmentData.Tables(0)

                       If Not templateFile.Contains("Amendment_Delete_Template") Then
                           dgTemplateRows = PayrollInputService.RenameDatagridHeader(dgTemplateRows, "Amendment")

                       End If

                       TemplateRows = amendmentData.Tables(0)
                       dgException.DataSource = amendmentData.Tables(1)
                       ExceptionDetails = amendmentData.Tables(1)
                       ExceptionRows = amendmentData.Tables(2)
                       dgProcessed.DataSource = Nothing


                       Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count(), 0)
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(amendmentData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(0, 2)

                       ''''----Remove extra columns that does not in the template
                       dgTemplateRows.Columns("RowNo").Visible = False ''RowNo
                       dgTemplateRows.Columns("TempId").Visible = False ''TempId
                       dgTemplateRows.Columns("ReportedBy").Visible = False ''reportedBy
                       dgTemplateRows.Columns("DateReported").Visible = False ''DateReported
                       dgTemplateRows.Columns("Action").Visible = False ''Action


                       If templateFile.Contains("Amendment_Update") Then

                           dgTemplateRows.Columns("FinalPayStatus").Visible = False
                           dgTemplateRows.Columns("NewUniqueID").Visible = False
                           dgTemplateRows.Columns("ToInsertPayrollInput").Visible = False
                           dgTemplateRows.Columns("ToInsertActualDeduction").Visible = False
                           dgTemplateRows.Columns("ToInsertPlanUpgrade").Visible = False
                           dgTemplateRows.Columns("ToInsertFinalPay").Visible = False
                       Else
                           dgTemplateRows.Columns("UniqueID").Visible = False ''UniqueID
                       End If


                       dgTemplateRows.Columns("PayrollInputAction").Visible = False ''UniqueID
                       dgTemplateRows.Columns.Remove("OriginalExpiryDate")  ''UniqueID

                       If templateFile.Contains("Amendment_Delete") Then
                           dgTemplateRows.Columns("UniqueID").Visible = True
                           dgTemplateRows.Columns("FinalPayStatus").Visible = False
                       End If

                       Result()

                       If dgException.Rows.Count = 0 And dgTemplateRows.Rows.Count >= 1 Then

                           If Path.GetFileName(templateFile).Contains("Amendment_Update_Template") Then
                               Dim payrollInput = 0
                               Dim actualDeduction = 0
                               Dim planUpgrade = 0
                               Dim finaPay = 0


                               ''payroll
                               Dim p = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertPayrollInput") = "1")
                               If p IsNot Nothing And p.Any Then
                                   payrollInput = p.ToList.Count
                               End If

                               ''actual
                               Dim a = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertActualDeduction") = "1")
                               If a IsNot Nothing And a.Any Then
                                   actualDeduction = a.ToList.Count
                               End If

                               ''plan
                               Dim u = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertPlanUpgrade") = "1")
                               If u IsNot Nothing And u.Any Then
                                   planUpgrade = u.ToList.Count
                               End If



                               ''final
                               Dim f = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertFinalPay") = "1")
                               If f IsNot Nothing And f.Any Then
                                   finaPay = f.ToList.Count
                               End If

                               If payrollInput >= 1 Or actualDeduction >= 1 Or planUpgrade >= 1 Or finaPay >= 1 Then
                                   MsgBox($"Your template has been validated and found row/s to be insert: {vbNewLine}{vbNewLine}Row/s to be insert:{vbNewLine}Payroll Input: {payrollInput}{vbNewLine}Actual Deduction: {actualDeduction}{vbNewLine}Plan Upgrade: {planUpgrade}{vbNewLine}Full and Final Pay: {finaPay}{vbNewLine}{vbNewLine}You may now proceed to saving to the  database.", vbInformation, "Upload Template")

                               Else
                                   MsgBox("Template has been validated, you may now proceed to saving to the  database.", vbInformation, "Upload Template")
                               End If


                           Else
                               MsgBox("Template has been validated, you may now proceed to saving to the  database.", vbInformation, "Upload Template")
                           End If


                           Guna2TabControl1.SelectedIndex = 0
                           btnSave.Enabled = True
                       Else
                           btnSave.Enabled = False
                       End If

                       If dgTemplateRows.Rows.Count >= 1 Then
                           btnTemplateSearch.Enabled = True
                       End If

                       If dgException.Rows.Count >= 1 Then
                           btnExceptionSearch.Enabled = True


                           If Path.GetFileName(templateFile).Contains("Amendment_Update_Template") Then
                               Dim payrollInput = 0
                               Dim actualDeduction = 0
                               Dim planUpgrade = 0
                               Dim finaPay = 0


                               ''payroll
                               Dim p = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertPayrollInput") = "1")
                               If p IsNot Nothing And p.Any Then
                                   payrollInput = p.ToList.Count
                               End If

                               ''actual
                               Dim a = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertActualDeduction") = "1")
                               If a IsNot Nothing And a.Any Then
                                   actualDeduction = a.ToList.Count
                               End If

                               ''plan
                               Dim u = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertPlanUpgrade") = "1")
                               If u IsNot Nothing And u.Any Then
                                   planUpgrade = u.ToList.Count
                               End If



                               ''final
                               Dim f = amendmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertFinalPay") = "1")
                               If f IsNot Nothing And f.Any Then
                                   finaPay = f.ToList.Count
                               End If

                               If payrollInput >= 1 Or actualDeduction >= 1 Or planUpgrade >= 1 Or finaPay >= 1 Then
                                   MsgBox($"Your template has been validated and found {GetExceptionCount(amendmentData.Tables(1))} exception/s and row/s to be insert: {vbNewLine}{vbNewLine}Row/s to be insert:{vbNewLine}Payroll Input: {payrollInput}{vbNewLine}Actual Deduction: {actualDeduction}{vbNewLine}Plan Upgrade: {planUpgrade}{vbNewLine}Full and Final Pay: {finaPay}{vbNewLine}{vbNewLine}Please refer to the Exception tab.", vbExclamation, "Upload Template")

                               Else
                                   MsgBox($"Template has been validated and found {GetExceptionCount(amendmentData.Tables(1))} exception/s, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
                               End If


                           Else
                               MsgBox($"Template has been validated and found {GetExceptionCount(amendmentData.Tables(1))} exception/s, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
                           End If


                       End If

                       btnExportTemplate.Visible = False
                   End Sub)


        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try

    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint




    End Sub

    Public Sub Upload()
        Try

            selectedTemplate = Nothing
            templateFile = FileDialog()

            If String.IsNullOrEmpty(templateFile) Then
                MsgBox("No selected file", vbExclamation, "Upload Enrollment Template")
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(templateFile) Then
                If templateFile.Contains("Amendment_Add") Then
                    selectedTemplate = amendmentAddTamplate

                End If

                If templateFile.Contains("Amendment_Update") Then
                    selectedTemplate = amendmentUpdateTamplate
                End If

                If templateFile.Contains("Amendment_Delete") Then
                    selectedTemplate = amendmentDeleteTamplate
                End If
            End If
            If selectedTemplate Is Nothing Then

                MsgBox("Filename format Is Not followed. ", vbExclamation, "Upload Enrollment Template")
                Exit Sub
            End If

            tempId = Date.Now.ToString("mmddyyyyhhmmssfff")
            lblSelectedTemplate.Text = $"Template: {Path.GetFileName(templateFile)}"

            frmMain.ShowStatus("Uploading...")

            RunInAsync(New Thread(AddressOf UploadAsync))


        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        If dgTemplateRows.Rows.Count > 1 Then
            If MsgBox($"Data has been loaded In the 'Template Rows' tab. {Environment.NewLine}Click ""Yes"" if you want to upload a new file.", MsgBoxStyle.YesNo, "Upload Template") = MsgBoxResult.Yes Then
                Upload()
            End If
        Else
            Upload()
        End If
    End Sub


    Private Sub cmbGetTamplate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbGetTamplate.SelectedIndexChanged
        Try

            If cmbGetTamplate.SelectedIndex <> 0 Then
                frmMain.ShowStatus("Downloading...")

                RunInAsync(New Thread(AddressOf DownloadTemplate))

            End If


        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub



End Class
