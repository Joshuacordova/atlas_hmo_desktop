Imports System.Configuration
Imports System.Data.OleDb
Imports System.IO
Imports System.Linq.Expressions
Imports System.Threading
Imports atlas.hmo.UtilityService
Imports Microsoft.VisualBasic.FileIO

Public Class frmHtmlEditor
    Public Shared Current_HtmlBody As String = String.Empty
    Public Shared tempCategory As String = String.Empty

    Private Sub frmHtmlEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            HtmlEditor1.SetFullscreen()
            HtmlEditor1.CreateEditor()


            'clear item first
            cboCategory.Items.Clear()
            cboCategory.Items.Add("")
            cboCategory.Items.Add("Enrollment")
            cboCategory.Items.Add("Payroll Input")
            cboCategory.Items.Add("Actual Deduction")
            cboCategory.Items.Add("Plan Upgrade")
            cboCategory.Items.Add("Attrition")

            cboCategory.SelectedItem = tempCategory
            If txtID.Text = 0 Then
                btnSave.Enabled = True
                'btnUpdate.Enabled = False
                btnDelete.Enabled = False
                'Timer1.Start()
                HtmlEditor1.HtmlContent = Nothing
            Else
                btnUpdate.Enabled = True
                btnDelete.Enabled = True
                txtName.Enabled = False
                Timer1.Start()
            End If
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try

    End Sub

    Sub SaveTemplate()
        Try
            Invoke(Sub()
                       EmailTemplateController.SaveEmailTemplate(txtID.Text, txtName.Text, txtSubject.Text, HtmlEditor1.HtmlContent, tempCategory)
                       MsgBox("Succesfully saved", MsgBoxStyle.Information, "Custom email")
                       txtName.Enabled = False
                       btnUpdate.Enabled = True
                       btnDelete.Enabled = True

                       txtID.Text = EmailTemplateController.GetTemplateLastId()
                   End Sub)
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If MsgBox("Create new template?", MsgBoxStyle.YesNo, "Custom emails") = MsgBoxResult.Yes Then
                txtID.Text = 0
                txtName.Enabled = True
                txtName.Clear()
                txtSubject.Clear()
                cboCategory.SelectedItem = ""
                HtmlEditor1.HtmlContent = String.Empty
                btnDelete.Enabled = False
            End If
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try

    End Sub

    Sub UpdateHtml()
        Try
            Invoke(Sub()
                       EmailTemplateController.SaveEmailTemplate(txtID.Text, txtName.Text, txtSubject.Text, HtmlEditor1.HtmlContent, tempCategory)
                       MsgBox("Succesfully saved", MsgBoxStyle.Information, "Custom email")

                       'txtID.Text = 0
                       'HtmlEditor1.HtmlContent = Nothing
                       'txtSubject.Clear()
                       'txtName.Clear()
                       txtName.Enabled = False
                       btnUpdate.Enabled = True
                       btnDelete.Enabled = True
                   End Sub)
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If HtmlEditor1.HtmlContent = Nothing Or String.IsNullOrEmpty(HtmlEditor1.HtmlContent) Then
                MsgBox("HMTL Body is empty", vbExclamation, "Custom email")
                Exit Sub
            End If

            If cboCategory.Text = "" Then
                MsgBox("Category is required", vbExclamation, "Custom email")
                Exit Sub
            End If

            If String.IsNullOrEmpty(txtName.Text) Then
                MsgBox("Template name is required", vbExclamation, "Custom email")
                Exit Sub
            End If

            If String.IsNullOrEmpty(txtSubject.Text) Then
                MsgBox("Subject name is required", vbExclamation, "Custom email")
                Exit Sub
            End If

            tempCategory = cboCategory.Text
            If txtID.Text <> 0 Then
                frmMain.ShowStatus("Saving...")
                RunInAsync(New Thread(AddressOf UpdateHtml))
            End If

            If txtID.Text = 0 Then
                frmMain.ShowStatus("Saving...")
                RunInAsync(New Thread(AddressOf SaveTemplate))
            End If

            cboCategory.SelectedText = ""
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try
    End Sub

    Private Sub frmHtmlEditor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        txtID.Text = 0
        txtName.Clear()
        txtName.Enabled = True
        txtSubject.Clear()
        HtmlEditor1.HtmlContent = String.Empty
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Using dSet As DataSet = DataService.ExecuteQuery($"SELECT Body FROM temailtemplate WHERE ID = '{txtID.Text}'")
                Dim dt = dSet.Tables(0).AsEnumerable.FirstOrDefault
                HtmlEditor1.HtmlContent = dt("Body").ToString
            End Using
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        HtmlEditor1.HtmlContent = Current_HtmlBody
        Timer1.Stop()
    End Sub

    Private Sub cboCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCategory.SelectedIndexChanged
        Try

        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try
    End Sub
End Class