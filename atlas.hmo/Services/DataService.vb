
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Text
Imports MySql.Data.MySqlClient
Imports atlas.hmo.UtilityService
Imports System.Runtime.ExceptionServices
Imports System.IO

Public Class DataService


    Shared Async Function CreateBulkFile(data As DataTable, fileName As String) As Task(Of String)
        Try
            Dim fileloc As String = $"{GetLocalTemplatePath()}{fileName}_ToInsert.txt"

            If File.Exists(fileloc) Then
                File.Delete(fileloc)
            End If


            Using sw As StreamWriter = New StreamWriter(fileloc)

                For Each row As DataRow In data.Rows

                    Dim newRow = String.Join("^`", row.ItemArray)
                    Await sw.WriteLineAsync(newRow.Replace(vbLf, "").Replace(vbCr, "").Replace(vbNewLine, ""))
                Next

            End Using

            File.SetAttributes(fileloc, FileAttributes.Hidden)
            Return fileloc
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Public Shared Async Function ExecuteBulkLoaderAsync(fileName As String, tablename As String, data As DataTable) As Task(Of Integer)

        Try

            Using conn = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                conn.Open()

                Dim bl As New MySqlBulkLoader(conn) With {
                    .Local = True,
                    .TableName = tablename,
                    .FieldTerminator = "^`",
                    .LineTerminator = "\r\n",
                    .FileName = Await CreateBulkFile(data, fileName)
                }

                bl.Columns.AddRange(data.Columns.Cast(Of DataColumn)().[Select](Function(c) $"`{c.ColumnName}`").ToList())

                Dim dd = Await bl.LoadAsync()

                Return dd
            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Async Function ExecuteQueryAsync(query As String) As Task(Of DataSet)

        Try

            Using conn = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                conn.Open()

                Using cmd = New MySqlCommand(query, conn)

                    Using adapter = New MySqlDataAdapter

                        adapter.SelectCommand = cmd

                        Using dataSet = New DataSet

                            Await adapter.FillAsync(dataSet)
                            conn.Close()
                            Return dataSet
                        End Using
                    End Using
                End Using
            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Function ExecuteQuery(query As String) As DataSet

        Try

            Using conn = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                conn.Open()

                Using cmd = New MySqlCommand(query, conn)

                    Using adapter = New MySqlDataAdapter

                        adapter.SelectCommand = cmd

                        Using dataSet = New DataSet

                            adapter.Fill(dataSet)
                            conn.Close()
                            Return dataSet
                        End Using
                    End Using
                End Using
            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Async Function ExecuteNonQueryAsync(query As String) As Task

        Try
            Using conn = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                conn.Open()

                Using cmd = New MySqlCommand(query, conn)
                    Await cmd.ExecuteNonQueryAsync()
                End Using

            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Sub ExecuteNonQuery(query As String)

        Try
            Using conn = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                conn.Open()

                Using cmd = New MySqlCommand(query, conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Public Shared Async Function ExecuteScalar(query As String) As Task(Of Integer)

        Try
            Using conn = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                conn.Open()

                Using cmd = New MySqlCommand(query, conn)
                    Return Await cmd.ExecuteScalarAsync()
                End Using

            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Function LoadDataQuery(query As String)
        Dim da As New MySqlDataAdapter
        Dim ds As New DataSet
        Dim dt As DataTable
        Try
            Using con = New MySqlConnection(ConfigurationManager.ConnectionStrings("MySQLConnectionString").ConnectionString)
                con.Open()
                Dim cmd = New MySqlCommand(query, con)
                da.SelectCommand = cmd
                da.Fill(ds, "roots")

                dt = ds.Tables(0)
                Return dt
            End Using
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Shared Function MSSQLExecuteQuery(query As String) As DataSet

        Try

            Using conn = New SqlConnection(ConfigurationManager.ConnectionStrings("EDWMSSQLConnectionString").ConnectionString)
                conn.Open()

                Using cmd = New SqlCommand(query, conn)
                    Using adapter = New SqlDataAdapter
                        adapter.SelectCommand = cmd
                        Using dataSet = New DataSet

                            adapter.Fill(dataSet)
                            conn.Close()
                            Return dataSet
                        End Using
                    End Using
                End Using
            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

End Class
