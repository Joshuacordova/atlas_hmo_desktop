Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.DataService
Imports atlas.hmo.UserController
Imports Microsoft.VisualBasic.ApplicationServices
Imports System.Threading

Public Class frmUserMaintenance
    Dim empNo, uType As String
    Dim userData As New DataSet

    Private Sub frmUserMaintenance_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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

        dgManageUser.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgManageUser.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgManageUser.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgManageUser.ThemeStyle.HeaderStyle.ForeColor = Color.White

        'load usertype
        DefaultUserClassication(cboSearchUtype)
        DefaultUserClassication(cboClassfication)
    End Sub

    Private Sub subMainPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Guna2ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
    Private Sub PrepareUserData()
        UserModel.ID = Convert.ToInt32(txtId.Text)
        UserModel.EmpNo = txtEmpNo.Text
        UserModel.LastName = txtLastName.Text
        UserModel.FirstName = txtFirstName.Text
        UserModel.Designation = txtDesignation.Text
        UserModel.UserType = cboClassfication.Text

    End Sub

    Private Sub ClearModel()
        UserModel.ID = 0
        UserModel.EmpNo = String.Empty
        UserModel.LastName = String.Empty
        UserModel.FirstName = String.Empty
        UserModel.Designation = String.Empty
        UserModel.UserType = String.Empty
    End Sub

    Private Sub btnAddUser_Click(sender As Object, e As EventArgs) Handles btnAddUser.Click
        Try

            SavingUserAccount()
            ClearField() 'Remove current data from textfield
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
    Private Sub ClearField()
        txtId.Text = 0
        txtEmpNo.Clear()
        txtLastName.Clear()
        txtFirstName.Clear()
        txtDesignation.Clear()
        cboClassfication.Text = ""

        btnAddUser.Enabled = True
        btnUpdateUser.Enabled = False
        btnRemoveUser.Enabled = False
    End Sub

    Sub SavingUserAccount()
        Try
            PrepareUserData()
            frmMain.ShowStatus("Saving to database...")

            RunInAsync(New Thread(AddressOf SaveUserAccountAsync))

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Async Sub SaveUserAccountAsync()
        Try
            Invoke(Sub()
                       If String.IsNullOrEmpty(UserModel.EmpNo) Then
                           MsgBox("Employee No is required.", MsgBoxStyle.Information, "User Management")
                           Return
                       End If

                       If String.IsNullOrEmpty(UserModel.LastName) Then
                           MsgBox("Last Name is required.", MsgBoxStyle.Information, "User Management")
                           Return
                       End If

                       If String.IsNullOrEmpty(UserModel.FirstName) Then
                           MsgBox("First Name is required.", MsgBoxStyle.Information, "User Management")
                           Return
                       End If

                       'If String.IsNullOrEmpty(user.Designation) Then
                       '    MsgBox("Designation is required.", MsgBoxStyle.Information, "User Management")
                       '    Return
                       'End If

                       If String.IsNullOrEmpty(UserModel.UserType) Then
                           MsgBox("User Classification is required.", MsgBoxStyle.Information, "User Management")
                           Return
                       End If

                   End Sub)
            UserModel.SSO = GetUserSSOInfo(UserModel.EmpNo)
            If String.IsNullOrEmpty(UserModel.SSO) Then
                MsgBox("Invalid Employee ID", MsgBoxStyle.Information, "User Management")
                Return
            End If

            If UserModel.ID = 0 Then

                Dim isExisting As Boolean = Await CheckExistingAccount(UserModel.EmpNo)
                If isExisting Then
                    MsgBox("Account already exists", MsgBoxStyle.Information, "User Management")
                    Return
                End If
            End If

            Await SaveUserAccountInfo()
            MsgBox("Successfully saved", vbInformation, "User Management")


        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)

            ClearModel()

            'ReloadUserAccount()
            ReloadUserAccount()
        End Try
    End Sub

    Private Sub btnUpdateUser_Click(sender As Object, e As EventArgs) Handles btnUpdateUser.Click
        Try
            SavingUserAccount()

            ClearField() 'Remove current data from textfield
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            empNo = txtSearchEmpNo.Text
            uType = cboSearchUtype.Text

            frmMain.ShowStatus("Loading...")
            RunInAsync(New Thread(AddressOf ReloadUserAccount))
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Async Sub ReloadUserAccount()
        Try
            userData = Await LoadUserAccount(empNo, uType)
            Invoke(Sub()
                       dgManageUser.DataSource = userData.Tables(0)
                       CustomColumns() 'Rename all columns
                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)

        End Try
    End Sub

    Private Sub CustomColumns()
        Try
            With dgManageUser
                .RowHeadersVisible = False
                .Columns("id").Visible = False
                .Columns("empid").HeaderCell.Value = "Employee No"
                .Columns("lastname").HeaderCell.Value = "Last Name"
                .Columns("firstname").HeaderCell.Value = "First Name"
                .Columns("designation").HeaderCell.Value = "Designation"
                .Columns("user_type").HeaderCell.Value = "User Type"
                .Columns("sso").HeaderCell.Value = "Employee Email"
            End With
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub dgManageUser_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgManageUser.CellDoubleClick
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgManageUser.Rows(e.RowIndex)
                txtId.Text = row.Cells("id").Value.ToString
                txtEmpNo.Text = row.Cells("empid").Value.ToString
                txtLastName.Text = row.Cells("lastname").Value.ToString
                txtFirstName.Text = row.Cells("firstname").Value.ToString
                txtDesignation.Text = row.Cells("designation").Value.ToString
                cboClassfication.Text = row.Cells("user_type").Value.ToString
            End If

            btnAddUser.Enabled = False
            btnUpdateUser.Enabled = True
            btnRemoveUser.Enabled = True
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Sub RemoveUserAccount()
        Try
            PrepareUserData()
            frmMain.ShowStatus("Removing to database...")
            RunInAsync(New Thread(AddressOf RemoveUser))

        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub RemoveUser()
        Try
            Invoke(Async Sub()
                       Select Case MsgBox($"Are you sure you want to remove this user account?", MsgBoxStyle.YesNo, "Warning!")
                           Case MsgBoxResult.Yes
                               Invoke(Sub()

                                      End Sub)

                               If UserModel.UserType = "Administrator" Then
                                   Dim count = Await CountAdministrator(UserModel.UserType)
                                   If count = 1 Then
                                       MsgBox("Application must have at least 1 admin", MsgBoxStyle.Information, "User Management")
                                       Exit Sub
                                   End If
                               End If

                               Await ExecuteNonQueryAsync($"DELETE FROM tuser WHERE id ={UserModel.ID}")
                               MsgBox("Successfully Removed", vbInformation, "User Maintenance")

                           Case MsgBoxResult.No
                               Return
                       End Select
                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)

            ReloadUserAccount()
        End Try
    End Sub

    Private Sub bwUserMaintenance_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUserMaintenance.DoWork
        RemoveUserAccount()
        SaveUserAccountAsync()
    End Sub

    Private Sub btnRemoveUser_Click(sender As Object, e As EventArgs) Handles btnRemoveUser.Click
        Try
            RemoveUserAccount()

            btnAddUser.Enabled = True
            btnUpdateUser.Enabled = False
            btnRemoveUser.Enabled = False
            ClearField()
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
End Class