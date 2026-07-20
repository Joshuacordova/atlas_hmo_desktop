
Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports Microsoft.Office.Interop.Excel

Public Class frmPayoutMaintenance_new


    Private Shared OldValue As String = String.Empty
    Dim yearValue As String = DateTime.Now.Year
    Dim payoutSet As DataSet
    Dim model As New PayoutMaintenanceModel()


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



        dgManagePayout.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgManagePayout.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgManagePayout.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgManagePayout.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgManagePayout.BorderStyle = BorderStyle.FixedSingle

        GenerateYear(cboYear)


        cboYear.SelectedIndex = cboYear.Items.IndexOf(yearValue)

        frmMain.ShowStatus("Loading...")
        RunInAsync(New Threading.Thread(AddressOf LoadData))
    End Sub

    Private Sub btnAddPayout_Click(sender As Object, e As EventArgs) Handles btnAddPayout.Click
        Try

            SavingPayoutMaintenanceAsync()
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Sub SavingPayoutMaintenanceAsync()
        Try
            model.ID = Convert.ToInt32(txtId.Text)
            model.Iteration = txtIteration.Text
            model.PayoutDate = txtDatePicker.Value.Date

            frmMain.ShowStatus("Saving to database...")
            RunInAsync(New Threading.Thread(AddressOf SaveMaintenance))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Async Sub SaveMaintenance()
        Try
            Dim isExist = Await ActualDeductionController.HasExistingPayoutDate(model.PayoutDate)
            If isExist = True Then
                MsgBox("Duplicate payout date", MsgBoxStyle.Exclamation, "Payout Maintenance")
                Exit Sub
            End If
            Await ActualDeductionController.SavePayoutMaintenance(model)

            MsgBox("Successfully saved", vbInformation, "Payout Maintenance")
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
            LoadData()

        End Try

    End Sub

    Private Async Sub LoadData()

        Try
            If String.IsNullOrEmpty(yearValue) Or yearValue = "" Then
                MsgBox("Please select year item", MsgBoxStyle.Exclamation, "Payout Maintenance")
            Else
                payoutSet = Await ActualDeductionController.LoadPayoutMaintenance(yearValue)
                Invoke(Sub()
                           dgManagePayout.DataSource = payoutSet.Tables(0)

                           dgManagePayout.Columns("ID").Visible = False

                           With dgManagePayout
                               .RowHeadersVisible = False
                               .Columns(2).HeaderCell.Value = "Payout Date"
                           End With

                       End Sub)
            End If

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

            SavingPayoutMaintenanceAsync()

            ClearField()
            btnAddPayout.Enabled = True
            btnSave.Enabled = False
            btnRemove.Enabled = False
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub ClearField()
        txtId.Text = 0
        txtIteration.Text = "-- Auto Create --"
        txtDatePicker.Value = DateTime.Today.Date
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            If MsgBox("Are you sure you want to remove this payout date?", MsgBoxStyle.YesNo + MsgBoxStyle.Exclamation, "Payout Maintenance") = MsgBoxResult.Yes Then
                model.ID = Convert.ToInt32(txtId.Text)
                frmMain.ShowStatus("Removing...")
                RunInAsync(New Threading.Thread(AddressOf RemoveMaintenance))
            End If

            ClearField()
            btnAddPayout.Enabled = True
            btnSave.Enabled = False
            btnRemove.Enabled = False

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub RemoveMaintenance()
        Try
            ActualDeductionController.RemovePayoutMaintenance(model.ID)
            MsgBox("Successfully removed", vbInformation, "Payout Maintenance")
        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
            LoadData()

        End Try

    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        ClearField()
        btnAddPayout.Enabled = True
        btnSave.Enabled = False
        btnRemove.Enabled = False
    End Sub

    Private Sub cboYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboYear.SelectedIndexChanged
        Try
            yearValue = cboYear.Text

            frmMain.ShowStatus("Loading...")
            RunInAsync(New Threading.Thread(AddressOf LoadData))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub subFormBodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles subFormBodyPanel.Paint

    End Sub

    Private Sub dgManagePayout_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub dgManagePayout_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgManagePayout.CellDoubleClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow
            row = Me.dgManagePayout.Rows(e.RowIndex)
            txtId.Text = Convert.ToInt32(row.Cells("ID").Value.ToString)
            txtIteration.Text = row.Cells("Iteration").Value().ToString
            txtDatePicker.Value = Convert.ToDateTime(row.Cells("PayoutDate").Value.ToString())
            OldValue = Convert.ToDateTime(row.Cells("PayoutDate").Value.ToString())
        End If

        If Not String.IsNullOrEmpty(txtId.Text) Then
            btnAddPayout.Enabled = False
            btnSave.Enabled = True
            btnRemove.Enabled = True
        End If
    End Sub

    Private Sub txtDatePicker_ValueChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtIteration_TextChanged(sender As Object, e As EventArgs) Handles txtIteration.TextChanged

    End Sub


End Class