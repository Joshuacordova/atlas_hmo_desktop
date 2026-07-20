Imports atlas.hmo.LoginService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.UtilityService
Imports System.Threading

Public Class frmLoginInfo

    Dim byPass As Boolean = False
    Private Sub frmLoginInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadInfo(frmLogin.LoginInfo)
    End Sub

    Public Sub LoadInfo(loginIndfo As LoginInfoModel)
        Try

            txtIP.Text = loginIndfo.IP
            txtWS.Text = loginIndfo.WS
            txtEmpID.Text = loginIndfo.EmpID
            txtEmpName.Text = loginIndfo.EmpName
            txtRole.Text = loginIndfo.Role
            txtSupID.Text = loginIndfo.SupID
            txtSupName.Text = loginIndfo.SupName
            txtSite.Text = loginIndfo.EmpSite
            txtSupEmail.Text = loginIndfo.SupEmail
            txtemail.Text = loginIndfo.EmpEmail
            txtNT.Text = loginIndfo.EmpEmail
            loginIndfo.TempId = Date.Now.ToString("MMddyyyyHHmmssfff")

            If loginIndfo.AgentFlag = "Y" Then
                lblFamily.Text = "AGENT"
            Else
                lblFamily.Text = "COPS"
            End If
            txtProg.Text = loginIndfo.Program

            txtOMID.Text = loginIndfo.OMID
            txtMemail.Text = loginIndfo.OMEmail
            txtOMName.Text = loginIndfo.OMName
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.CheckState = CheckState.Checked Then
            CheckBox2.Enabled = True
        Else
            CheckBox2.Enabled = False
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            cmdSubmit.Enabled = True
        Else
            cmdSubmit.Enabled = False
        End If
    End Sub

    Private Sub cmdSubmit_Click(sender As Object, e As EventArgs) Handles cmdSubmit.Click
        Me.Size = New Drawing.Size(642, 287)

        Me.Hide()
        frmMain.Show()
    End Sub


    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

        Try
            Dim byPassInfo = GetLoginInfo(txtNT.Text)

            Dim userAccess = GetUserAccess(txtNT.Text)

            If userAccess.SSO Is Nothing Then
                MsgBox("No Access", vbExclamation, "Login")
                CheckBox1.Enabled = False
                CheckBox1.Checked = False
                cmdSubmit.Enabled = False
                CheckBox2.Enabled = False
                CheckBox2.Checked = False
                Return
            Else
                byPassInfo.UserType = userAccess.UserType
                CheckBox1.Enabled = True

            End If

            LoadInfo(byPassInfo)

        Catch ex As Exception
            ExceptionLog(ex)
        End Try

    End Sub

    Private Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click
        Me.Hide()
        frmLogin.Show()

        'if user doesn't click the proceed button
        UpdateLogs().Wait()
    End Sub

    Private Sub Guna2Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel2.Paint

    End Sub
End Class