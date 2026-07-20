Imports System.ComponentModel
Imports atlas.hmo.LoginService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.UtilityService
Imports System.Globalization
Imports System.Threading

Public Class frmLogin


    Public Shared LoginInfo As LoginInfoModel = New LoginInfoModel
    Dim hasAccess As Boolean
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPass.PasswordChar = "•"
        If Not CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy" Then 'English(United States) format

            If Not CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern = "M/d/yyyy" Then

                MsgBox("Please change your Regional format to English(United States)", vbExclamation, "Invalid Regional Format")
                Me.WindowState = FormWindowState.Minimized
                Me.ShowInTaskbar = False
                frmRegionalFormatGuide.Show()
                Return
            End If

        End If


    End Sub


    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            If String.IsNullOrWhiteSpace(txtUser.Text) Or String.IsNullOrWhiteSpace(txtPass.Text) Then
                MsgBox("Please input CNX SSO ID or password", vbExclamation, "Invalid input")
                Return
            End If

            pbLoading2.Visible = True
            btnLogin.Enabled = False
            btnLogin.Text = "Signing In..."


            BackgroundWorker1.RunWorkerAsync()

        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub



    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim sso As String = $"{LCase(txtUser.Text.Replace("@concentrix.com", ""))}@concentrix.com"
            If SearchFromLDAP(sso, txtPass.Text) Then

                Invoke(Sub()
                           btnLogin.Text = "Validating user access..."
                       End Sub)

                SharedFolderConnection(sso, txtPass.Text)

                hasAccess = True

            Else
                hasAccess = False
            End If

            'hasAccess = True

        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            If hasAccess Then
                Dim sso As String = $"{LCase(txtUser.Text.Replace("@concentrix.com", ""))}@concentrix.com"
                Dim access = GetUserAccess(sso)

                If access.SSO Is Nothing Then
                    MsgBox("You do not have access to the application, Please notify your Supervisor", vbExclamation, "Login")
                    btnLogin.Text = "Sign in"
                    pbLoading2.Visible = False
                    btnLogin.Enabled = True
                Else

                    LoginInfo = GetLoginInfo($"{txtUser.Text.Replace("@concentrix.com", "")}@concentrix.com")
                    ''Log User Login

                    LoginInfo.UserType = access.UserType

                    If LoginInfo.EmpID IsNot Nothing Then

                        frmLoginInfo.Show()
                        btnLogin.Text = "Sign in"
                        pbLoading2.Visible = False
                        btnLogin.Enabled = True
                        txtUser.Clear()
                        txtPass.Clear()


                        Me.Hide()

                        'Security Logs
                        LoginLogs().Wait()
                    Else
                        MsgBox("No Login Info, please contact administrator", vbExclamation)
                        btnLogin.Text = "Sign in"
                        pbLoading2.Visible = False
                        btnLogin.Enabled = True
                        Exit Sub
                    End If

                End If

            Else
                MsgBox("Invalid SSO ID or Password.", vbOKOnly, "Incorrect Credentials")
                btnLogin.Text = "Sign in"
                pbLoading2.Visible = False
                btnLogin.Enabled = True
            End If
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub



    Private Sub IconButton1_Click(sender As Object, e As EventArgs) Handles IconButton1.Click
        If Not String.IsNullOrEmpty(txtPass.Text) Then
            txtPass.PasswordChar = ""
            IconButton2.Visible = True
            IconButton1.Visible = False
        End If
    End Sub

    Private Sub IconButton2_Click(sender As Object, e As EventArgs) Handles IconButton2.Click
        If Not String.IsNullOrEmpty(txtPass.Text) Then
            txtPass.PasswordChar = "•"
            IconButton2.Visible = False
            IconButton1.Visible = True
        End If
    End Sub

    Private Sub Guna2Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel3.Paint

    End Sub

    Private Sub txtPass_TextChanged(sender As Object, e As EventArgs) Handles txtPass.TextChanged

    End Sub
End Class