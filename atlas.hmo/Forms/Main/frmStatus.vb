Public Class frmStatus

    Public _statusMessage As String

    Public Sub New(message As String)

        ' This call is required by the designer.
        InitializeComponent()


        lblMessage.Text = message


    End Sub

    Private Sub frmStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class