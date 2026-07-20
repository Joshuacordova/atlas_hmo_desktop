Imports atlas.hmo.LoggerService
Imports atlas.hmo.ReportController

Public Class frmCustomMessage
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        txtCustomName.Clear()
        Me.Close()
    End Sub

    Private Async Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Try


            If String.IsNullOrEmpty(txtCustomName.Text) Then
                MsgBox("Report name is required", MsgBoxStyle.Exclamation, "Custom report")
                Exit Sub
            End If

            If Await CheckExisting(txtCustomName.Text) Then
                MsgBox($"{txtCustomName.Text} already exists.", MsgBoxStyle.Exclamation, "Custom report")
                Exit Sub
            End If

            Guna2Button1.Enabled = False
            Guna2Button5.Enabled = False
            lbl3.Text = "Saving ..."

            Await SaveReport(txtCustomName.Text, frmCustomReport.customItem)
            MsgBox("Successfully saved", MsgBoxStyle.Information, "Custom report")
            txtCustomName.Clear()

            Guna2Button1.Enabled = True
            Guna2Button5.Enabled = True
            lbl3.Text = ""

            Me.Close()
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub Guna2Button5_Click(sender As Object, e As EventArgs) Handles Guna2Button5.Click
        txtCustomName.Clear()
        Me.Close()
    End Sub
End Class