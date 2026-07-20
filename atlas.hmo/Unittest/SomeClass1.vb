
Imports atlas.hmo.DataService
Public Class SomeClass1
    Public ReadOnly _logger As ILogger

    Public Sub New(logger As ILogger)
        _logger = logger
    End Sub


    Public Function GetUsers() As DataSet

        Try
            Dim getUser As DataSet = ExecuteQuery("Select * from tbluseraccess")


            For Each d As DataRow In getUser.Tables(0).Rows

                Dim test As String = d.Item("dSitexdd").ToString

            Next

            Return getUser
        Catch ex As Exception
            _logger.LogError(ex.Message)
            Throw ex
        End Try


    End Function






End Class
