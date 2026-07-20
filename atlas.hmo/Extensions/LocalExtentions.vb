Imports System.Runtime.CompilerServices
Imports System.Runtime.ExceptionServices

Module LocalExtentions

    <Extension()>
    Public Function Partition(Of T)(source As IEnumerable(Of T), size As Integer) As List(Of List(Of T))
        Dim result = New List(Of List(Of T))
        Dim batch As List(Of T) = Nothing
        For index = 0 To source.Count - 1
            If index Mod size = 0 Then
                batch = New List(Of T)
                result.Add(batch)
            End If
            batch.Add(source(index))
        Next
        Return result
    End Function


    <Extension()>
    Public Function Search(ByVal table As DataTable, ByVal keyword As String) As DataTable

        Dim comparison As StringComparison = StringComparison.OrdinalIgnoreCase

        If keyword.Equals("") Then
            Return table
        End If

        Dim filteredRows As DataRow() = table.Rows.Cast(Of DataRow)().Where(Function(r) r.ItemArray.Any(Function(c) c.ToString().IndexOf(keyword, comparison) >= 0)).ToArray()

        If filteredRows.Length = 0 Then
            Dim dtTemp As DataTable = table.Clone()
            dtTemp.Clear()
            Return dtTemp
        Else
            Return filteredRows.CopyToDataTable()
        End If
    End Function

    <Extension()>
    Public Function Param(ByVal q As String) As String

        If String.IsNullOrWhiteSpace(q) Then
            Return ""
        Else

            Return q.Replace("'", "''")
        End If
    End Function

    <Extension()>
    Public Function RemoveWhiteSpace(ByVal q As String) As String

        If String.IsNullOrWhiteSpace(q) Then
            Return ""
        Else
            Return New String(q.Where(Function(x) Not Char.IsWhiteSpace(x)).ToArray())
        End If
    End Function



    'Concert string date to Datetime
    <Extension()>
    Public Function ToDate(ByVal q As String) As String
        Try
            If Not IsDate(q) Then
                Throw New Exception("Invalid Date")
            Else
                Return Convert.ToDateTime(q).ToString("MM/dd/yyyy")
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    'Concert string date to Datetime
    <Extension()>
    Public Function ToDate2(ByVal q As String) As String
        If Not IsDate(q) Then
            Return q
        Else
            Return Convert.ToDateTime(q).ToString("MM/dd/yyyy")
        End If

    End Function

    <Extension()>
    Public Function d(ByVal q As DataRow, colName As String) As String
        Try
            Return q.Field(Of String)(colName).ToLower.Trim
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

End Module
