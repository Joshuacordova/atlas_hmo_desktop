Imports System.Configuration
Imports System.IO
Imports System.Threading
Imports Microsoft.VisualBasic.FileIO
Imports atlas.hmo.UtilityService
Imports System.Windows.Shapes

Public Class frmEmailTemplate
    Public Shared customEmailBody As String
    Dim dSet As DataSet
    Dim path = $"{My.Computer.FileSystem.SpecialDirectories.Desktop}\ATLAS HMO\HTML Contents"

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

        'Load item on combobox
        Try
            frmMain.ShowStatus("Please wait...")
            RunInAsync(New Thread(AddressOf LoadAllTitle))
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try

    End Sub

    Private Sub subMainPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Guna2ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub SaveReport_Click(sender As Object, e As EventArgs) Handles SaveReport.Click
        Try
            frmHtmlEditor.txtID.Text = 0
            frmHtmlEditor.ShowDialog()

            frmMain.ShowStatus("Please wait...")
            LoadAllTitle()
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try

    End Sub

    Sub LoadAllTitle()
        Try
            dSet = EmailTemplateController.LoadAllTemplates()
            Invoke(Sub()
                       dgeTemplate.DataSource = dSet.Tables(0)
                       HideColums()
                   End Sub)
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub

    Private Sub dgeTemplate_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgeTemplate.CellDoubleClick
        Try
            If Not Directory.Exists(path) Then
                MsgBox("Email template viewer not found. Please download first the email template viewer", vbInformation, "Get email template viewer")
            Else

                If e.RowIndex >= 0 Then
                    Dim rw As DataGridViewRow
                    rw = Me.dgeTemplate.Rows(e.RowIndex)
                    frmHtmlEditor.txtID.Text = rw.Cells("ID").Value.ToString
                    frmHtmlEditor.tempCategory = rw.Cells("Name").Value.ToString
                    frmHtmlEditor.txtName.Text = rw.Cells("TemplateName").Value.ToString
                    frmHtmlEditor.txtSubject.Text = rw.Cells("Subject").Value.ToString
                    frmHtmlEditor.Current_HtmlBody = rw.Cells("Body").Value.ToString
                End If

                frmHtmlEditor.ShowDialog()
                frmMain.ShowStatus("Please wait...")
                RunInAsync(New Thread(AddressOf LoadAllTitle))
            End If

        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try
    End Sub

    Private Sub HideColums()
        Try
            With dgeTemplate
                .RowHeadersVisible = False
                .Columns(0).Visible = False
                .Columns(1).HeaderCell.Value = "Category"
                .Columns(2).HeaderCell.Value = "Template Name"
                .Columns(4).Visible = False 'Body'
                '.Columns(5).HeaderCell.Value = "Created Date"
                '.Columns(6).HeaderCell.Value = "Created By"
            End With
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Try
            dgeTemplate.DataSource = dSet.Tables(0).Search(txtSearch.Text)
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try
    End Sub

    'Copy the HTML Content'
    'this content load once onlty
    Sub DownloadHtmlContent()
        Try

            'frmMain.ShowStatus("Downloading html content...")
            If Directory.Exists(path) Then
                My.Computer.FileSystem.DeleteDirectory(path, DeleteDirectoryOption.DeleteAllContents)
            End If

            If Not IO.Directory.Exists(path) Then
                Directory.CreateDirectory(path)

                Dim netPath = String.Empty
                If Directory.Exists($"{ConfigurationManager.AppSettings("atlas_shared_folder")}\ATLAS_HMO\HTML Contents") Then
                    netPath = $"{ConfigurationManager.AppSettings("atlas_shared_folder")}\ATLAS_HMO\HTML Contents"
                ElseIf Directory.Exists($"{ConfigurationManager.AppSettings("atlas_shared_folder_ipbase")}\ATLAS_HMO\HTML Contents") Then
                    netPath = $"{ConfigurationManager.AppSettings("atlas_shared_folder_ipbase")}\ATLAS_HMO\HTML Contents"
                End If
                FileSystem.CopyDirectory(netPath, path)

                MsgBox("Successfully downloaded", vbInformation, "Get email template viewer")
            End If
        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
    Private Sub btnDownloadHtml_Click(sender As Object, e As EventArgs) Handles btnDownloadHtml.Click
        Try
            If MsgBox("Download updated email template viewer?", MsgBoxStyle.YesNo, "Get email template viewer") = MsgBoxResult.Yes Then
                frmMain.ShowStatus("Downloading email template viewer...")
                RunInAsync(New Thread(AddressOf DownloadHtmlContent))
            End If

        Catch ex As Exception
            LoggerService.ExceptionLog(ex)
        End Try
    End Sub
End Class