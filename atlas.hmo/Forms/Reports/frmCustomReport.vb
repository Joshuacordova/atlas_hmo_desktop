Imports atlas.hmo.LoggerService
Imports atlas.hmo.UtilityService
Imports atlas.hmo.ReportController
Imports atlas.hmo.ReportService
Imports System.Threading
Imports System.Windows.Controls


Public Class frmCustomReport
    Dim customReportDataSet As DataSet
    Dim customReportData As DataTable
    Dim yearSet, StatusSet, memberType As String 'report parameter
    Dim tempData As New ListBox
    Dim reportName As String = String.Empty

    Public Shared customItem As New List(Of String)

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

        GenerateYear(cboItemYear)

        cboStatus.Items.Add("")
        cboStatus.Items.Add("All")
        cboStatus.Items.Add("Active")
        cboStatus.Items.Add("Inactive")
        cboStatus.Items.Add("Attrited")

        'Member Type
        cboMemberType.Items.Add("")
        cboMemberType.Items.Add("All")
        cboMemberType.Items.Add("Principal")
        cboMemberType.Items.Add("Dependent")

        frmMain.ShowStatus("Please wait...")
        RunInAsync(New Thread(AddressOf LoadAllColumns))

    End Sub
    Async Sub LoadAllColumns()
        Try

            Dim col As List(Of String) = Await LoadCustomColumns()

            Invoke(Async Sub()
                       Await LoadCustomReportName(cboReportType)

                       For Each val As String In col.ToList
                           Dim newCol = ReportService.RenameReportColumns(val)

                           lvlColumns.Items.Add(newCol)
                       Next
                   End Sub)
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnCustomReports_Click(sender As Object, e As EventArgs) Handles btnCustomReports.Click
        Try
            yearSet = cboItemYear.Text
            StatusSet = cboStatus.Text
            memberType = cboMemberType.Text

            If lvlItems.Items.Count = 0 Then
                MsgBox("No selected items to generate a report", vbExclamation, "Custom reports")
                Exit Sub
            End If

            If String.IsNullOrEmpty(yearSet) Then
                MsgBox("No selected year", MsgBoxStyle.Exclamation, "Custom Reports")
                Exit Sub
            End If

            If String.IsNullOrEmpty(StatusSet) Then
                MsgBox("No selected status", MsgBoxStyle.Exclamation, "Custom Reports")
                Exit Sub
            End If

            If String.IsNullOrEmpty(memberType) Then
                MsgBox("No selected member type", MsgBoxStyle.Exclamation, "Custom Reports")
                Exit Sub
            End If

            frmMain.ShowStatus("Downloading report...")
            RunInAsync(New Thread(AddressOf GenerateReportAsync))

            btnCustomReports.Enabled = True
            SaveReport.Enabled = True
            cboReportType.SelectedItem = ""
            cboItemYear.SelectedItem = ""
            cboStatus.SelectedItem = ""
            cboMemberType.SelectedItem = ""

            btnDelete.Enabled = False
            btnUpdateReport.Enabled = False

        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub
    Async Sub GenerateReportAsync()
        Try
            customReportDataSet = GenerateReports(lvlItems, yearSet, StatusSet, memberType)
            Invoke(Sub()
                       customReportData = customReportDataSet.Tables(0)
                       lvlItems.Items.Clear()
                   End Sub)

            'Dim newFilename = ExportCustomReports(customReportData, "Generated_Report", "Custom_Report")
            Dim newFilename = ExportToExcelReport(customReportData, "Generated_Report", "Custom_Report")
            Await LoggerService.AuditTrailLogs(newFilename)
            MsgBox($"{newFilename} successfully generated.", vbInformation, "Custom report")

            Process.Start(GetLocalReportTemplatePath())

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Try
            If lvlColumns.SelectedItems.Count = 0 Then
                MsgBox($"No selected item to be added.", MsgBoxStyle.Exclamation, "Custom report")
            Else
                AddItems()
            End If

        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If lvlItems.SelectedItems.Count = 0 Then
            MsgBox("No selected item to be remove.", MsgBoxStyle.Exclamation, "Custom report")
        Else
            lvlItems.Items.Remove(lvlItems.SelectedItem)
        End If

    End Sub
    Private Sub RemoveItems()
        Try
            If lvlItems.SelectedItems.Count = 0 Then
                MsgBox("No selected item to be remove.", MsgBoxStyle.Exclamation, "Custom report")
            Else
                lvlItems.Items.Remove(lvlItems.SelectedItem)
            End If
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub AddItems()
        Try
            If lvlItems.Items.Contains(lvlColumns.SelectedItem) Then
                MsgBox($"Already added {lvlColumns.SelectedItem}", MsgBoxStyle.Information, "Custom report")
            Else
                lvlItems.Items.Add(lvlColumns.SelectedItem)
            End If
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub lvlColumns_DoubleClick(sender As Object, e As EventArgs) Handles lvlColumns.DoubleClick
        Try
            AddItems()
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub lvlItems_DoubleClick(sender As Object, e As EventArgs) Handles lvlItems.DoubleClick
        RemoveItems()
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        If lvlItems.Items.Count <> 0 Then
            If MsgBox("Remove all selected items?", MsgBoxStyle.YesNo, "Custom report") = MsgBoxResult.Yes Then
                lvlItems.Items.Clear()
                SaveReport.Enabled = True
                btnUpdateReport.Enabled = False
                btnDelete.Enabled = False
                cboReportType.SelectedItem = ""
            End If
        Else
            MsgBox("No selected items to remove", MsgBoxStyle.Exclamation, "Custom report")
        End If

    End Sub

    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        lvlItems.Items.Clear()
        For i As Integer = 0 To lvlColumns.Items.Count - 1
            lvlItems.Items.Add(lvlColumns.Items(i))

        Next
    End Sub

    Private Sub cboReportType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReportType.SelectedIndexChanged
        Try
            'yearValue = cboYear.Text
            If Not String.IsNullOrEmpty(cboReportType.Text) Then
                lvlItems.Items.Clear()
                btnUpdateReport.Enabled = True
                btnDelete.Enabled = True
                reportName = cboReportType.Text

                frmMain.ShowStatus("Loading...")
                RunInAsync(New Threading.Thread(AddressOf LoadItems))
            End If

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Sub LoadItems()
        Try
            Invoke(Async Sub()
                       Await LoadListItem(cboReportType.Text, lvlItems)
                       SaveReport.Enabled = False
                   End Sub)
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub SaveReport_Click(sender As Object, e As EventArgs) Handles SaveReport.Click
        Try
            If lvlItems.Items.Count = 0 Then
                MsgBox("No selected item", vbExclamation, "Custom reports")
                Exit Sub
            End If

            'clear existing Items
            customItem.Clear()
            If lvlItems.Items.Count <> 0 Then
                For Each itm In lvlItems.Items
                    customItem.Add(itm)
                Next

                frmCustomMessage.ShowDialog()
                'lvlColumns.Items.Clear()

                frmMain.ShowStatus("Loading...")
                RunInAsync(New Thread(AddressOf LoadSaveReportName))
            End If

        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Sub LoadSaveReportName()
        Try
            Invoke(Async Sub()
                       Await LoadCustomReportName(cboReportType)
                   End Sub)
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If tempData.Items.Count = 0 Then
                For Each colItm In lvlColumns.Items
                    tempData.Items.Add(colItm)
                Next
            End If

            If String.IsNullOrEmpty(txtSearch.Text) Then
                lvlColumns.Items.Clear()

                For Each itm As String In tempData.Items
                    lvlColumns.Items.Add(itm)
                Next
            End If

            Dim listCol As List(Of Object) = (From itms As Object In tempData.Items
                                              Where CStr(itms).Contains(txtSearch.Text)).ToList()

            If Not String.IsNullOrEmpty(txtSearch.Text) Then
                If listCol.Count <> 0 Then
                    lvlColumns.Items.Clear()

                    For Each itm As String In listCol
                        lvlColumns.Items.Add(itm)
                    Next

                End If
            End If
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub btnUpdateReport_Click(sender As Object, e As EventArgs) Handles btnUpdateReport.Click
        Try
            frmMain.ShowStatus("Saving...")
            RunInAsync(New Threading.Thread(AddressOf UpdateItems))

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub UpdateItems()
        Try
            If lvlItems.Items.Count <> 0 Then
                customItem.Clear()

                For Each itm In lvlItems.Items
                    customItem.Add(itm)
                Next

                Await UpdateReport(reportName, customItem)
                MsgBox("Succesfully saved", MsgBoxStyle.Information, "Custom report")
            End If

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If String.IsNullOrEmpty(cboReportType.Text) Then
                MsgBox("Please select template to be remove.", vbExclamation, "Custom reports")
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(cboReportType.Text) Then
                If MsgBox($"Do you want to remove ""{reportName}"" tempates?", MsgBoxStyle.YesNo, "Custom reports") = DialogResult.Yes Then
                    frmMain.ShowStatus("Removing...")
                    RunInAsync(New Threading.Thread(AddressOf RemoveItemsTemplates))

                    btnUpdateReport.Enabled = False
                    btnDelete.Enabled = False

                    SaveReport.Enabled = True
                End If

            End If

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Async Sub RemoveItemsTemplates()
        Try
            Await RemoveReport(reportName)

            Invoke(Async Sub()
                       Await LoadCustomReportName(cboReportType)
                       lvlItems.Items.Clear()
                   End Sub)

            MsgBox("Succesfully removed", MsgBoxStyle.Information, "Custom report")

        Catch ex As Exception
            ExceptionLog(ex)
        Finally

            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
End Class