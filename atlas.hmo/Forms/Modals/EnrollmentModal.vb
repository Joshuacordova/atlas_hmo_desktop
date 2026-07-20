Imports System.Windows.Forms


Public Class EnrollmentModal

    Public Shared Yes, No As Boolean
    Public Shared Message As Label
    Public Shared YesButton, NoButton As Guna.UI2.WinForms.Guna2Button
    Public Shared pPanel As Guna.UI2.WinForms.Guna2Panel


    Public Sub New(message As String)

        ' This call is required by the designer.
        InitializeComponent()

        lblMessage.Text = message

        ' Add any initialization after the InitializeComponent() call.

    End Sub


    Private Sub StatusNotif_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Yes = False
        No = False
        YesButton = Guna2Button1
        NoButton = Guna2Button2
        pPanel = footerPanel
        Message = lblMessage
    End Sub

    Private Sub Guna2ShadowPanel1_Paint(sender As Object, e As PaintEventArgs) Handles Guna2ShadowPanel1.Paint

    End Sub

    Private Sub Guna2Button1_Click_1(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Yes = True
        frmMain.ModalStatus.Visible = False
    End Sub

    Private Sub Guna2Button2_Click_1(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        No = True
        frmMain.ModalStatus.Visible = False
    End Sub




End Class