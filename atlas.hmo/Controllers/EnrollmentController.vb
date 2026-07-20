Imports System.IO
Imports System.Text
Imports atlas.hmo.UtilityService
Imports atlas.hmo.MemberTypeModel
Imports atlas.hmo.DataService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.EnrollmentService
Imports Microsoft.Office.Interop.Excel
Imports System.Guid
Imports System.Runtime.ExceptionServices
Imports System.Threading
Imports System.Configuration
Imports Microsoft.Office.Interop
Imports MySql.Data.MySqlClient

Public Class EnrollmentController

    'Move to utility servie
    'Shared Function ExportProcessedAsync(processedTable As Data.DataTable, fileName As String, sheetName As String) As String
    '    Try



    '        Dim exTempPath = GetTemplate(fileName)


    '        Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
    '        Dim templatePath As String = $"{GetLocalTemplatePath()}{newFileName}"
    '        Dim temporaryPath As String = $"{GetLocalTemplatePath()}{fileName}.xlsx"



    '        Dim _excel As Object = CreateExcelObject()
    '        Dim Wrkbk As Excel.Workbook = _excel.workbooks.open(exTempPath, [ReadOnly]:=True)
    '        Dim wSheet As Microsoft.Office.Interop.Excel.Worksheet


    '        Wrkbk.Unprotect(ConfigurationManager.AppSettings("template_password"))
    '        Wrkbk.Worksheets(sheetName).Unprotect(ConfigurationManager.AppSettings("template_password"))


    '        wSheet = Wrkbk.ActiveSheet()

    '        Dim dt As System.Data.DataTable = processedTable
    '        Dim colIndex As Integer = 0
    '        Dim rowIndex As Integer = 0

    '        For Each dr As DataRow In dt.Rows

    '            rowIndex = rowIndex + 1
    '            colIndex = 0

    '            For Each dc In dt.Columns

    '                If dc.ToString = "UniqueId" Or dc.ToString = "PolicyNo" Or dc.ToString = "EmployeeNo" Or dc.ToString = "FirstName" Or dc.ToString = "LastName" Or dc.ToString = "MiddleName" Or dc.ToString = "Extension" Then
    '                    colIndex = colIndex + 1
    '                    _excel.Cells(rowIndex + 1, colIndex) = $"'{dr(dc).ToString.Replace(vbLf, "").Replace("'", "")}"
    '                End If

    '            Next
    '            frmMain.ReportStatus($"Exporting payroll input template...{rowIndex}/{dt.Rows.Count}")
    '        Next

    '        wSheet.Columns.AutoFit()
    '        wSheet.Rows.AutoFit()
    '        wSheet.Activate()

    '        Wrkbk.Protect(ConfigurationManager.AppSettings("template_password"))
    '        'Wrkbk.Worksheets(sheetName).Protect(ConfigurationManager.AppSettings("template_password"), True, True, True, True, True, True, False)
    '        Wrkbk.SaveAs(templatePath)
    '        Wrkbk.Close()
    '        _excel.Quit()

    '        IO.File.SetLastWriteTime(templatePath, Date.Now)
    '        IO.File.SetCreationTime(templatePath, Date.Now)
    '        IO.File.SetLastAccessTime(templatePath, Date.Now)

    '        If Not IO.Directory.Exists(exTempPath) Then
    '            IO.File.Delete(exTempPath)
    '        End If

    '        Return newFileName
    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try
    'End Function


    Shared Async Function ManualInsert(data As Data.DataTable) As Task
        Try
            Dim insert As StringBuilder = New StringBuilder

            insert.Append("insert into tenrollment(
                                     `UniqueId`,
                                     `PolicyNo`,
                                     `CardNo`,
                                     `EmployeeNo`, 
                                    `LastName`,
                                    `FirstName`,
                                    `MiddleName`, 
                                    `Extension`,
                                    `Gender`,
                                    `MemberType`,
                                    `BirthDate`,
                                    `Relationship`,
                                    `CivilStatus`,
                                    `Rank`,
                                    `AssignmentCategory`,
                                    `DateHired`,
                                    `RegDate`,
                                    `PlanDesignGroup`,
                                    `BranchCode`,
                                    `CurrentEntity`,
                                    `DateEndorsedToMaxicare`,
                                    `DateReceivedFromMaxicare`,
                                    `UEFRemarksEndorsment`,
                                    `Location`,
                                    `EmployeeEmail`,
                                    `SupervisorEmail`,
                                    `PlanDesignGroupId`,
                                    `Action`,
                                    `DateReported`,
                                    `EnrolledBy`,
                                    `Status`)")

            For Each d As DataRow In data.Rows
                Dim val As String = ""
                If data.Rows.IndexOf(d) = 0 Then
                    val = "values"
                Else
                    val = ","
                End If

                insert.Append($"
                                {val}('{d.Field(Of String)("UniqueId").Param}','{d.Field(Of String)("PolicyNo").Param}',
                                '{d.Field(Of String)("CardNo").Param}',
                                '{d.Field(Of String)("EmployeeNo").Param}',
                                '{d.Field(Of String)("LastName").Param}',
                                '{d.Field(Of String)("FirstName").Param}',
                                '{d.Field(Of String)("MiddleName").Param}',
                                '{d.Field(Of String)("Extension").Param}',
                                '{d.Field(Of String)("Gender").Param}',
                                '{d.Field(Of String)("MemberType").Param}',
                                '{d.Field(Of String)("Birthdate").Param}',
                                '{d.Field(Of String)("Relationship").Param}',
                                '{d.Field(Of String)("CivilStatus").Param}',
                                '{d.Field(Of String)("Rank").Param}',
                                '{d.Field(Of String)("AssignmentCategory").Param}',
                                '{d.Field(Of String)("Datehired").Param}',
                                '{d.Field(Of String)("RegDate").Param}',
                                '{d.Field(Of String)("PlanDesignGroup").Param}',
                                '{d.Field(Of String)("BranchCode").Param}',
                                '{d.Field(Of String)("CurrentEntity").Param}',
                                '{d.Field(Of String)("DateEndorsedtoMaxicare").Param}',
                                '{d.Field(Of String)("DateReceivedFromMaxicare").Param}',
                                '{d.Field(Of String)("UEFRemarksEndorsment").Param}',
                                '{d.Field(Of String)("Location").Param}',
                                '{d.Field(Of String)("EmployeeEmail").Param}',
                                '{d.Field(Of String)("SupervisorEmail").Param}',
                                '{d.Field(Of String)("PlanDesignGroupId").Param}',
                                '{d.Field(Of String)("Action").Param}',
                                '{d.Field(Of String)("DateReported").Param}',
                                '{d.Field(Of String)("EnrolledBy").Param}',
                                '{d.Field(Of String)("Status").Param}')")

            Next

            Await ExecuteNonQueryAsync(insert.ToString)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try


    End Function

    Shared Sub RemoveGeneratedColumns(data As Data.DataTable)
        Try

            ''''----Remove exception rows extra columns that does not in the template
            data.Columns.Remove("TempId")
            'data.Columns.Remove("RowNo")
            data.Columns.Remove("Status") ''Status
            data.Columns.Remove("EnrolledBy") ''EnrolledBy
            data.Columns.Remove("DateReported") ''DateReported
            data.Columns.Remove("Action") ''Action
            data.Columns.Remove("UniqueID")  ''UniqueID.
            data.Columns.Remove("OriginalExpiryDate")  ''UniqueID.


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Public Shared Async Function SaveEnrollment(data As Data.DataTable, exData As Data.DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)

        Try


            Using emaildata As New Data.DataTable ''Email

                emaildata.Columns.Add("Sender")
                emaildata.Columns.Add("Receiver")
                emaildata.Columns.Add("CC")
                emaildata.Columns.Add("Title")
                emaildata.Columns.Add("Body")
                emaildata.Columns.Add("CreatedDate")
                emaildata.Columns.Add("UniqueId")
                emaildata.Columns.Add("PolicyNo")
                emaildata.Columns.Add("CardNo")

                Using validatedData As DataSet = Await EnrollmentValidateExisting(data, exData, tempId, fileName, emaildata)

                    frmMain.ReportStatus("Saving to data base...")
                    Dim toInsert As Boolean = False

                    If bulk Then


                        validatedData.Tables(0).Columns.Remove("TempId")
                        validatedData.Tables(0).Columns.Remove("RowNo")

                        Dim valid = validatedData.Tables(0).Rows.Count
                        Dim invalid = GetExceptionCount(validatedData.Tables(1))

                        If valid >= 1 And invalid >= 1 Then

                            If MsgBox($"Your Enrollment template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Enrollment") = MsgBoxResult.Yes Then
                                toInsert = True
                            Else
                                validatedData.Tables(0).Rows.Clear()
                            End If

                        ElseIf valid >= 1 And invalid = 0 Then

                            toInsert = True
                        Else

                            MsgBox($"Your Enrollment template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Enrollment")

                        End If


                        If toInsert Then
                            frmMain.ReportStatus($"Saving to database...")
                            Await ExecuteBulkLoaderAsync(fileName, "tenrollment", validatedData.Tables(0))

                            Await ExecuteBulkLoaderAsync("emaildata", "temailqueues", emaildata)

                            MsgBox($"Your Enrollment Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} have been enrolled{vbNewLine}{invalid} not enrolled. Please refer to the Exception tab.", vbInformation, "Save Enrollment")

                        End If
                    Else
                        Await ManualInsert(validatedData.Tables(0))
                    End If


                    'Audit Trail
                    Await LoggerService.AuditTrailLogs(fileName)

                    RemoveGeneratedColumns(validatedData.Tables(2))

                    Return validatedData

                End Using

            End Using
            '' -- validate existing and create UniqueId

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Shared Sub EnrollmentValidateData(row As List(Of String), rowcount As Integer, data As Data.DataTable, dataExeption As Data.DataTable, rs As DataSet, exceptionRows As Data.DataTable, Optional isAmend As Boolean = False)

        Try
            Dim emptyCol As StringBuilder = New StringBuilder


            Dim columnNames = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList

            Dim rCount = rowcount + 1
            Dim dCount = rowcount - 1

            columnNames.RemoveAt(columnNames.IndexOf("UniqueId"))


            Dim hasException As Boolean = False

            Dim name As Object = $"{data.Rows(dCount)("LastName")}, {data.Rows(dCount)("FirstName")}" ''$"{row(3)}, {row(4)}"


            Dim rank As String = ""
            Dim ac As String = ""
            For colCount As Int32 = 0 To row.Count - 1

                Dim cellValue As String = data.Rows(dCount)(columnNames(colCount)).ToString ''row(colCount)
                Dim columnName As String = columnNames(colCount)

                If String.IsNullOrEmpty(cellValue) Or String.IsNullOrWhiteSpace(cellValue) Then

                    If Not isAmend Then
                        If Not columnName = "Extension" And Not columnName = "MiddleName" Then
                            emptyCol.Append($"{columnName},")
                        End If
                    Else
                        If Not columnName = "Extension" And Not columnName = "MiddleName" Then

                            Dim enrollmentColumns = columnNames.Take(27).ToList ''Enrollment columns

                            If enrollmentColumns.Where(Function(x) x = columnName).Any Then

                                emptyCol.Append($"{columnName},")
                            End If

                        End If

                    End If

                Else

                    'If cellValue.Contains("'") Or cellValue.Contains("~") Or cellValue.Contains("""") Or cellValue.Contains(vbTab) Then
                    '    AddInvalidRow(dataExeption, rCount, $"", $"", "Contains invalid character. It maybe one of the following: ',"",TAB,~")
                    'End If

                    EnrollmentTemplateValidation(columnName, cellValue, colCount, rCount, hasException, name, data, dataExeption, rs, rank, ac, isAmend)

                End If
            Next

            If data.Rows(dCount)("MemberType") = "Dependent" Then

                Dim dupDependent = $"{data.Rows(dCount)("EmployeeNo")}-{data.Rows(dCount)("FirstName")}-{ data.Rows(dCount)("LastName") }-{ data.Rows(dCount)("MiddleName")}-{data.Rows(dCount)("BirthDate")}"

                If data.AsEnumerable.Where(Function(x) ($"{x("EmployeeNo")}-{x("FirstName")}-{x("LastName") }-{x("MiddleName")}-{x("BirthDate")}").Trim = dupDependent.Trim).ToList.Count >= 2 Then

                End If
            End If

            If Not isAmend Then
                If Not String.IsNullOrEmpty(rank) And Not String.IsNullOrEmpty(ac) Then

                    If validateRankAndAC(rank, ac) = "" Then
                        AddInvalidRow(dataExeption, rCount, name, $"{rank} -> {ac}", $"Invalid Rank and Assignment Category mapping, please see List of validations for details.")
                        hasException = True
                    End If
                End If
            End If


            If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                AddInvalidRow(dataExeption, rCount, name, "'empty value'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")

                hasException = True

            End If

            If hasException Then
                Dim exRow = New List(Of String)
                exRow.AddRange(row)
                exRow.Add(rCount)
                exceptionRows.Rows.Add(exRow.ToArray)
            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Shared Function BuildColumns(data As Data.DataTable, row() As String) As Boolean

        Try

            Dim hasExceptionMessage As Boolean
            data.Columns.Add("UniqueId")

            For Each c As String In row.ToList
                If c = "Exception Message" Then
                    hasExceptionMessage = True
                Else
                    If c = "EffectivityDate" Then
                        c = "RegDate"
                    End If

                    data.Columns.Add(c)
                End If
            Next

            data.Columns.Add("Action")
            data.Columns.Add("DateReported")
            data.Columns.Add("EnrolledBy")
            data.Columns.Add("Status")
            data.Columns.Add("TempId")
            data.Columns.Add("RowNo")
            data.Columns.Add("OriginalExpiryDate")

            Return hasExceptionMessage
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Shared Sub BuildRows(data As Data.DataTable, row As List(Of String), rowNo As Integer, ByVal tempId As String)

        Try
            Dim newRow As List(Of String) = New List(Of String)

            newRow.Add("--") 'new column for UniqueId

            'from template
            For Each r In row
                newRow.Add(r.Replace("~", " ").Replace("""", ""))
            Next

            'new columns
            newRow.Add("Enrollment") 'Action
            newRow.Add(Now.ToString("yyyy-MM-dd HH:mm:ss")) 'DateReported
            newRow.Add(frmLogin.LoginInfo.EmpEmail) 'EnrolledBy 
            newRow.Add("Active") 'Status
            newRow.Add(tempId) 'temp id
            newRow.Add(rowNo + 1) 'rowno
            newRow.Add("--") 'OriginalExpiryDate

            data.Rows.Add(newRow.ToArray)


            'Dim dRows = data.Rows.Count()

            'While (dRows - 1) <> (rowNo - 1)

            '    rowNo -= 1

            'End While


            Dim val = data.Rows(rowNo - 1)

            'remove PolicyNo and CardNo single qoute
            data.Rows(rowNo - 1)("PolicyNo") = val("PolicyNo").ToString.Replace("'", "")
            data.Rows(rowNo - 1)("CardNo") = val("CardNo").ToString.Replace("'", "")

            data.Rows(rowNo - 1)("RegDate") = val("RegDate").ToString.ToDate2

            data.Rows(rowNo - 1)("BirthDate") = val("BirthDate").ToString.ToDate2

            data.Rows(rowNo - 1)("DateHired") = val("DateHired").ToString.ToDate2

            data.Rows(rowNo - 1)("DateEndorsedToMaxicare") = val("DateEndorsedToMaxicare").ToString.ToDate2

            data.Rows(rowNo - 1)("DateReceivedFromMaxicare") = val("DateReceivedFromMaxicare").ToString.ToDate2


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub



    Public Shared Function LoadEnrollment(fileName As String, ByVal tempId As String, RAndAC As DataSet) As DataSet

        Try


            CopyExcelContents(fileName, "Enrollment")


            Using dataSet = New DataSet

                Using dataTable = New Data.DataTable

                    Using dataTableExceptions = New Data.DataTable

                        Using exceptionRows = New Data.DataTable

                            dataTableExceptions.Columns.Add("Row")
                            dataTableExceptions.Columns.Add("Full Name")
                            dataTableExceptions.Columns.Add("Invalid Value")
                            dataTableExceptions.Columns.Add("Message")

                            Dim rows As String() = Clipboard.GetText.Split(vbNewLine)


                            For i As Integer = 0 To rows.Count - 1

                                Try
                                    Dim row = rows(i).Split(vbTab)
                                    Dim hasExceptionMessage As Boolean

                                    If Not rows(i).Trim.ToString = "" Then

                                        If i = 0 Then

                                            hasExceptionMessage = BuildColumns(dataTable, rows(i).Split(vbTab))

                                            exceptionRows.Merge(dataTable)

                                            RemoveGeneratedColumns(exceptionRows)

                                        Else
                                            'Dim rowList = rows(i).Replace(vbLf, " ").Split(vbTab).ToList

                                            Dim xrowList = rows(i).Replace(vbLf, " ").Replace(vbTab, "~")

                                            Dim rowList As List(Of String) = ExtraSpaceRemover.Split(xrowList).ToList

                                            If hasExceptionMessage Then
                                                rowList.RemoveAt(rowList.Count - 1)
                                            End If

                                            BuildRows(dataTable, rowList, i, tempId)

                                            EnrollmentValidateData(rowList, i, dataTable, dataTableExceptions, RAndAC, exceptionRows)

                                        End If

                                    End If

                                Catch ex As Exception

                                    RowExceptionLog(ex, i + 1, rows.ToString).Wait()
                                    AddInvalidRow(dataTableExceptions, i + 1, "---", "---", "Invalid Row")
                                    Continue For
                                End Try

                                frmMain.ReportStatus($"Validating rows... {dataTable.Rows.Count}/{rows.Count - 2}")
                            Next

                            dataSet.Tables.Add(dataTable)
                            dataSet.Tables.Add(dataTableExceptions)
                            dataSet.Tables.Add(exceptionRows)
                        End Using
                    End Using
                End Using

                Clipboard.Clear()
                Return dataSet
            End Using


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function





End Class
