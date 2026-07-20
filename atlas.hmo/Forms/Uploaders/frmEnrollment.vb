Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.EnrollmentController
Imports atlas.hmo.DataService
Imports System.IO
Imports System.Globalization
Imports Microsoft.Office.Interop
Imports Microsoft.Office.Interop.Excel
Imports System.Reflection
Imports System.Windows.Controls.Primitives
Imports System.Runtime.ExceptionServices
Imports System.Threading
Imports Guna.UI2.WinForms

Public Class frmEnrollment

    Dim enrollmentTamplate As String = "Enrollment_Template"
    Dim tempId, templateFile As String
    Dim rankAndAssignmentCategory As New DataSet
    Dim ExceptionRows, ExceptionDetails, TemplateRows As Data.DataTable

    Dim enrollmentData As DataSet


    Dim _enrollmentService As EnrollmentService
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        _enrollmentService = New EnrollmentService

    End Sub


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

    End Sub


    <STAThread()>
    Async Sub DownloadTemplate()

        Try

            If rankAndAssignmentCategory.Tables.Count = 0 Then
                rankAndAssignmentCategory = Await _enrollmentService.LoadRankAndAssignmentCategory()
            End If

            GetTemplate(enrollmentTamplate, rankAndAssignmentCategory, 2, 4)

            MsgBox("Successfully downloaded.", vbInformation, "Get Enrollment Template")

            Process.Start(GetLocalTemplatePath())


        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try

    End Sub

    <STAThread()>
    Private Sub btnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        Try

            frmMain.ShowStatus("Downloading...")

            'Task.Run(AddressOf DownloadTemplate)

            'bwEnrollment.RunWorkerAsync()
            RunInAsync(New Thread(AddressOf DownloadTemplate))


        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub


    Async Sub UploadAsync()
        Try

            If rankAndAssignmentCategory.Tables.Count = 0 Then
                rankAndAssignmentCategory = Await _enrollmentService.LoadRankAndAssignmentCategory()
            End If

            enrollmentData = LoadEnrollment(templateFile, tempId, rankAndAssignmentCategory)

            Invoke(Sub()

                       dgTemplateRows.DataSource = enrollmentData.Tables(0)

                       dgTemplateRows.Columns("RegDate").HeaderText = "EffectivityDate"


                       TemplateRows = enrollmentData.Tables(0)
                       dgException.DataSource = enrollmentData.Tables(1)
                       ExceptionDetails = enrollmentData.Tables(1)
                       ExceptionRows = enrollmentData.Tables(2)
                       dgProcessed.DataSource = Nothing


                       Guna2TabControl1.TabPages(0).Text = TabLabel(dgTemplateRows.Rows.Count, 0)
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(enrollmentData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(0, 2)

                       ''''----Remove extra columns that does not in the template
                       dgTemplateRows.Columns.Remove("RowNo") ''RowNo
                       dgTemplateRows.Columns.Remove("TempId") ''TempId
                       dgTemplateRows.Columns.Remove("Status") ''Status
                       dgTemplateRows.Columns.Remove("EnrolledBy") ''EnrolledBy
                       dgTemplateRows.Columns.Remove("DateReported") ''DateReported
                       dgTemplateRows.Columns.Remove("Action") ''Action
                       dgTemplateRows.Columns.Remove("UniqueID")  ''UniqueID
                       dgTemplateRows.Columns.Remove("OriginalExpiryDate")  ''UniqueID


                       Result()

                       If dgException.Rows.Count = 0 And dgTemplateRows.Rows.Count >= 1 Then
                           MsgBox("Template has been validated, you may now proceed to saving to the  database.", vbInformation, "Upload Template")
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
                           MsgBox($"Template has been validated and found {GetExceptionCount(enrollmentData.Tables(1))} exceptions, Please refer to the Exception tab.  ", vbExclamation, "Upload Template")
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


    Private Sub Upload()
        Try


            templateFile = FileDialog()

            If String.IsNullOrEmpty(templateFile) Then
                MsgBox("No selected file", vbExclamation, "Upload Enrollment Template")
                Exit Sub
            End If

            If Not Path.GetFileNameWithoutExtension(templateFile).Contains(enrollmentTamplate) Then
                MsgBox("Filename format is not followed. ", vbExclamation, "Upload Enrollment Template")
                Exit Sub
            End If
            tempId = Date.Now.ToString("mmddyyyyhhmmssfff")

            frmMain.ShowStatus("Uploading...")

            RunInAsync(New Thread(AddressOf UploadAsync))


        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click


        If dgTemplateRows.Rows.Count > 1 Then
            If MsgBox($"Data has been loaded in the 'Template Rows' tab. {Environment.NewLine}Click ""Yes"" if you want to upload a new file.", MsgBoxStyle.YesNo, "Upload Template") = MsgBoxResult.Yes Then
                Upload()
            End If
        Else
            Upload()
        End If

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

            'Dim watch As Stopwatch = Diagnostics.Stopwatch.StartNew()
            'watch.Start()

            enrollmentData = Await SaveEnrollment(enrollmentData.Tables(0), enrollmentData.Tables(1), enrollmentTamplate, True, tempId)
            'enrollmentData.Tables.Clear()


            Invoke(Sub()
                       dgProcessed.DataSource = enrollmentData.Tables(0)


                       dgProcessed.Columns("RegDate").HeaderText = "EffectivityDate"


                       dgException.DataSource = enrollmentData.Tables(1)
                       ExceptionDetails = enrollmentData.Tables(1)
                       'dgTemplateRows.DataSource = enrollmentData.Tables(2)
                       ExceptionRows = enrollmentData.Tables(2)

                       'Guna2TabControl1.TabPages(0).Text = $"Template rows({})"
                       Guna2TabControl1.TabPages(1).Text = TabLabel(GetExceptionCount(enrollmentData.Tables(1)), 1)
                       Guna2TabControl1.TabPages(2).Text = TabLabel(dgProcessed.Rows.Count, 2)

                       Result()

                       If dgException.Rows.Count = 0 Then
                           Guna2TabControl1.SelectedIndex = 2
                           btnSave.Enabled = False


                           dgTemplateRows.DataSource = Nothing
                           btnTemplateSearch.Enabled = False
                           txtTemplateSearch.Enabled = False
                       End If

                       If dgProcessed.Rows.Count >= 1 Then
                           btnProcessedSearch.Enabled = True
                           btnExportProcessed.Enabled = True

                       End If

                       If dgException.Rows.Count >= 1 Then
                           btnExceptionSearch.Enabled = True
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

            If dgException.Rows.Count <= 0 And dgTemplateRows.Rows.Count <= 0 Then

                MsgBox("Please upload template first.", vbExclamation, "Save Enrollment")

            Else
                Try

                    frmMain.ShowStatus("Uploading...")

                    RunInAsync(New Thread(AddressOf SaveAsych))
                Catch ex As Exception
                    ExceptionLog(ex)
                End Try

            End If


        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        'frmMain.OpenModal(New EnrollmentModal("TEst2"))
        frmMain.ShowStatus("Validating...2")
    End Sub

    Sub ExportExceptionAsync()
        Try

            Dim newFileName = ExportExceptions(ExceptionRows, ExceptionDetails, enrollmentTamplate, "Enrollment", rankAndAssignmentCategory, 2, 4)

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


    Private Sub btnExceptionSearch_Click(sender As Object, e As EventArgs) Handles btnExceptionSearch.Click
        dgException.DataSource = enrollmentData.Tables(1).Search(txtExceptionSearch.Text)
    End Sub

    Private Sub btnTemplateSearch_Click(sender As Object, e As EventArgs) Handles btnTemplateSearch.Click
        dgTemplateRows.DataSource = TemplateRows.Search(txtTemplateSearch.Text)
    End Sub

    Sub ExportProcessed()
        Try

            Dim newFileName = ExportProcessedAsync(enrollmentData.Tables(0), "PayrollInput_Template", "Payroll-Input")

            MsgBox($"Successfully Exported {newFileName}.", vbInformation, "Export Payroll input")

            Process.Start(GetLocalTemplatePath())

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try

    End Sub

    Private Sub btnExportProcessed_Click(sender As Object, e As EventArgs) Handles btnExportProcessed.Click
        Try

            frmMain.ShowStatus("Exporting payroll input template...")
            RunInAsync(New Thread(AddressOf ExportProcessed))

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint

    End Sub

    Private Sub subFormHeaderPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormHeaderPanel.Paint

    End Sub

    Private Sub btnProcessedSearch_Click(sender As Object, e As EventArgs) Handles btnProcessedSearch.Click
        dgProcessed.DataSource = enrollmentData.Tables(0).Search(txtProcessedSearch.Text)
    End Sub

    Private Sub bwEnrollment_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwEnrollment.DoWork
        DownloadTemplate()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        frmEnrollmentValidationList.Show()
    End Sub

End Class