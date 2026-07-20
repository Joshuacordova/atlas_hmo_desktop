Imports System.Configuration
Imports System.IO
Imports System.Security.Policy
Imports System.Windows.Interop

Public Class htmlEditor
    Inherits UserControl
    Public Property HtmlContent As String
        Get
            Dim content As String = String.Empty

            If webBrowser.Document IsNot Nothing Then
                Dim html As Object = webBrowser.Document.InvokeScript("GetContent")
                content = TryCast(html, String)
            End If

            Return content
        End Get
        Set(ByVal value As String)
            webBrowser.Document?.InvokeScript("SetContent", (New Object() {value}))
        End Set
    End Property

    Public Sub SetFullscreen()
        webBrowser.Document?.InvokeScript("tinyMCE.execCommand('mceFullScreen')")
    End Sub

    Public Sub CreateEditor()
        Try
            webBrowser.ScriptErrorsSuppressed = True

            If File.Exists(Path.Combine($"{My.Computer.FileSystem.SpecialDirectories.Desktop}\ATLAS HMO\", "HTML Contents\js\tinymce\tinymce.min.js")) Then
                webBrowser.Url = New Uri("file:" + Path.Combine($"{My.Computer.FileSystem.SpecialDirectories.Desktop}\ATLAS HMO\", "HTML Contents/Editor.htm").Replace("\"c, "/"c))
                webBrowser.Refresh()
            Else
                MsgBox("Could not find the tinyMCE script directory. Please ensure the directory is in the same location as tinymce.htm", MsgBoxStyle.Critical, "Custom Emails")
            End If
        Catch ex As Exception
            Throw ex
        End Try

        'If File.Exists(Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory).Parent.FullName, "tinymce\js\tinymce\tinymce.min.js")) Then
        '    'webBrowser.Url = New Uri("file:///" & Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tinymce/tinymce.htm").Replace("\"c, "/"c))
        '    Dim ur = New Uri(Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory).Parent.FullName, "tinymce/tinymce.htm").Replace("\"c, "/"c))
        '    webBrowser.Url = New Uri($"{ur}")
        '    webBrowser.Refresh()
        'Else
        '    MessageBox.Show("Could not find the tinyMCE script directory. Please ensure the directory is in the same location as tinymce.htm", "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        'End If
    End Sub
End Class
