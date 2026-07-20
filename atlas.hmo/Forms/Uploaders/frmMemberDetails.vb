Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports System.Threading

Public Class frmMemberDetails
    Dim year, uniqueId, _policyNo, _cardNo As String
    Dim memberRecords As DataTable

    Private Sub frmMemberDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgMemberDetails.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgMemberDetails.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgMemberDetails.ThemeStyle.HeaderStyle.ForeColor = Color.White

        GenerateYear(cboYear)
    End Sub

    Private Sub frmMemberDetails_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        cboYear.Items.Clear()
        dgMemberDetails.DataSource = Nothing
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) 


    End Sub

    Private Sub cboYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboYear.SelectedIndexChanged
        Try
            year = cboYear.Text
            uniqueId = txtuniqueid.Text
            _policyNo = txtpolicyno.Text
            _cardNo = txtcardno.Text

            frmMain.ShowStatus("Loading...")


            RunInAsync((New Thread(AddressOf LoadActualDeduction)))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub LoadActualDeduction()
        Try
            If year = "" Then
                MsgBox("No year has been selected.", MsgBoxStyle.Exclamation, "Member Details")
            Else
                memberRecords = MemberRecordController.LoadActualBalanceInfo(uniqueId, _policyNo, _cardNo, year)
                Invoke(Sub()

                           If memberRecords.Rows.Count <> 0 Then
                               dgMemberDetails.DataSource = memberRecords
                               With dgMemberDetails
                                   .RowHeadersVisible = False
                                   .Columns(0).HeaderCell.Value = "Premium Balance"
                                   .Columns(2).HeaderCell.Value = "Payout Date"
                               End With
                           Else
                               MsgBox("No Records Found", vbInformation, "Member Details")
                           End If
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
End Class