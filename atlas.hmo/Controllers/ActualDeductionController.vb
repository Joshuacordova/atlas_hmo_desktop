Imports System.Runtime.ExceptionServices
Imports System.Text
Imports System.Xml
Imports atlas.hmo.DataService
Imports atlas.hmo.UtilityService

Public Class ActualDeductionController
    Public Shared _isAmend As Boolean = False

    Public Shared Async Function SaveActualDeduction(data As DataTable, exData As DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)
        Try
            Dim validatedData As DataSet = Await ValidateActualDeduction(data, exData, fileName, tempId)
            validatedData.Tables(0).Columns.Remove("TempPayoutDate")
            validatedData.Tables(0).Columns.Remove("TempID")
            validatedData.Tables(0).Columns.Remove("RowNo")

            Dim valid = validatedData.Tables(0).Rows.Count
            Dim invalid = GetExceptionCount(validatedData.Tables(1))

            If valid >= 1 And invalid >= 1 Then
                If MsgBox($"{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine} {vbNewLine}Do you want to save valid rows?                         ", vbYesNo + MsgBoxStyle.Exclamation, "Save Actual Deduction") = MsgBoxResult.Yes Then

                    Dim ii = From dd In validatedData.Tables(0).AsEnumerable
                             Where dd.Field(Of String)("Action") = "Insert"
                             Select dd

                    Dim ee = From dde In validatedData.Tables(0).AsEnumerable
                             Where dde.Field(Of String)("Action") = "Update"
                             Select dde


                    frmMain.ReportStatus($"Saving to database...")
                    If ii.Any Then
                        Await ExecuteBulkLoaderAsync(fileName, "tactual_deduction", ii.CopyToDataTable())
                    End If

                    If ee.Any Then

                        Await UpdateActualDeduction(ee.CopyToDataTable())
                    End If

                    MsgBox($"Your Actual Deduction Template has been processed.{vbNewLine}Please see the summary below: {vbNewLine}{vbNewLine}{ee.ToList.Count} Updated actual deductions{vbNewLine}{ii.ToList.Count} inserted actual deductions{vbNewLine}{invalid} invalid rows                                          ", vbInformation, "Save Actual Deduction")
                Else
                    validatedData.Tables(0).Rows.Clear()
                End If

            ElseIf valid >= 1 And invalid = 0 Then

                Dim ii = From dd In validatedData.Tables(0).AsEnumerable
                         Where dd.Field(Of String)("Action") = "Insert"
                         Select dd

                Dim ee = From dde In validatedData.Tables(0).AsEnumerable
                         Where dde.Field(Of String)("Action") = "Update"
                         Select dde

                frmMain.ReportStatus($"Saving to database...")

                If ii.Any Then
                    Await ExecuteBulkLoaderAsync(fileName, "tactual_deduction", ii.CopyToDataTable())

                    Await AddUpdateAmountTask(ii.CopyToDataTable(), fileName, False)
                End If

                If ee.Any Then
                    Await UpdateActualDeduction(ee.CopyToDataTable())
                End If

                MsgBox($"Your Actual Deduction Template has been processed.{vbNewLine}Please see the summary below: {vbNewLine}{vbNewLine}{ee.ToList.Count} Updated actual deductions{vbNewLine}{ii.ToList.Count} inserted actual deductions{vbNewLine}{invalid} invalid rows                                          ", vbInformation, "Save Actual Deduction")

            Else
                MsgBox($"Your Actual Deduction template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Actual Deduction")

            End If

            'If validToUpdate >= 1 Then
            '    Await UpdateActualDeduction(validatedData.Tables(4))
            'End If



            'RemoveGeneratedColumns(validatedData.Tables(2))
            validatedData.Tables(3).Columns.Remove("TempID")
            validatedData.Tables(0).Columns.Remove("CreatedDate")
            validatedData.Tables(0).Columns.Remove("CreatedBy")

            validatedData.Tables(2).Columns.Remove("TempID")
            validatedData.Tables(2).Columns.Remove("RowNo")

            'Insert audit trail logs'
            Await LoggerService.AuditTrailLogs(fileName)
            Return validatedData

            'If bulk Then

            'Else
            '    Await ManualSaveActualDeduction(data)
            'End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            'If ex.Message.Contains("Fatal error encountered during command execution.") Then
            '    ManualSaveActualDeduction(data).Wait()
            'Else

            'End If
        End Try
        Return Nothing
    End Function

    Shared Async Function InsertTemp(data As Data.DataTable, fileName As String) As Task
        Try
            '' ---- insert temp data for validation
            Using tempData As New Data.DataTable
                tempData.Merge(data)

                Dim columns = tempData.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName.ToLower()).ToList()

                For Each c As String In columns

                    If c = "uniqueid" Or
                            c = "policyno" Or
                            c = "cardno" Or
                        c = "amount" Or
                        c = "payoutdate" Or c = "tempid" Or c = "rowno" Then
                    Else
                        tempData.Columns.Remove(c)
                    End If

                Next

                Await ExecuteBulkLoaderAsync(fileName, "tactual_deduction_temp", tempData)

            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Public Shared Async Function ValidateActualDeduction(data As DataTable, ExData As DataTable, fileName As String, ByVal tempId As String, Optional isAmend As Boolean = False) As Task(Of DataSet)
        Try
            'Await ExecuteBulkLoaderAsync(fileName, "tactual_deduction_temp", data)
            'Dim whereStatus As String = ""
            'If Not isAmend Then
            '    whereStatus = "TRIM(en.Status) = 'Active' and"
            'End If

            Await InsertTemp(data, fileName)

            Using dSet As New DataSet
                Using exceptionRows As New DataTable
                    exceptionRows.Merge(ExData)
                    exceptionRows.Rows.Clear()

                    Using validRows As New DataTable
                        'If Not isAmend Then
                        '    data.Columns.Add("CreatedDate")
                        '    data.Columns.Add("CreatedBy")
                        '    data.Columns.Add("Action")
                        'End If

                        validRows.Merge(data)
                        validRows.Rows.Clear()

                        Dim invalidException As New DataTable
                        invalidException.Merge(data)
                        invalidException.Clear()

                        Using isValidToUpdate As New DataTable


                            isValidToUpdate.Merge(data)
                            isValidToUpdate.Rows.Clear()

                            Using templateRows As New DataTable
                                templateRows.Merge(data)
                                If Not isAmend Then

                                    templateRows.Columns.Remove("CreatedDate")
                                    templateRows.Columns.Remove("CreatedBy")
                                    templateRows.Columns.Remove("Action")

                                    templateRows.Columns.Remove("TempPayoutDate")

                                End If

                                'Using getExisting As DataSet = Await ExecuteQueryAsync("SELECT 
                                '                                    adt.tempID,
                                '                                    adt.RowNo,
                                '                                    adt.UniqueId AS 'UniqueID',
                                '                                    CONCAT(en.LastName, ',', en.FirstName) AS 'Fullname',
                                '                                    en.LastName,
                                '                                    en.FirstName,
                                '                                    en.MiddleName,
                                '                                    adt.Amount,
                                '                                    adt.Payoutdate AS 'TempPayoutDate',
                                '                                    (SELECT COUNT(UniqueId) from tenrollment WHERE UniqueId = adt.UniqueId) AS 'IsEnrolled',
                                '                                    (SELECT COUNT(case WHEN `Status` = 'Active' THEN 1 ELSE 0 END) from tenrollment WHERE UniqueId = adt.UniqueId AND Status = 'Active' LIMIT 1) AS 'IsActive',
                                '                                    (SELECT Payout from tpayout_maintenance WHERE STR_TO_DATE(Payout,'%m/%d/%Y') = STR_TO_DATE(adt.PayoutDate,'%m/%d/%Y')) AS 'PayoutDate',
                                '                                    (SELECT COUNT(*) from tactual_deduction WHERE UniqueId = adt.UniqueId LIMIT 1) AS 'IsExist'
                                '                                    from tactual_deduction_temp adt
                                '                                    LEFT JOIN tenrollment en ON en.UniqueId = adt.UniqueID")



                                Using getExisting As DataSet = Await ExecuteQueryAsync($"SELECT 
                                                                                    adt.UniqueId,
                                                                                    adt.tempID,
                                                                                    adt.RowNo,
                                                                                    CASE WHEN trim(en.UniqueId) is null THEN '1' ELSE '0' END as 'IsNotEnrolled',
                                                                                    CASE WHEN en.Status <> 'Active' and en.Status <> 'Attrited' THEN '1' ELSE '0' END as 'IsNotActive',
                                                                                    CONCAT(en.LastName, ',', en.FirstName) AS 'Fullname',
                                                                                    en.LastName,
                                                                                    en.FirstName,
                                                                                    en.MiddleName,
                                                                                    CASE WHEN trim(ad.UniqueID) is not null THEN '1' ELSE '0' END as 'IsExist',
                                                                                    CASE WHEN pm.Payout is null THEN '1' ELSE '0' END as 'IsNotValidPayout',
                                                                                    en.PolicyNo,
                                                                                    en.CardNo
                                                                                    from tactual_deduction_temp adt
                                                                                    LEFT JOIN tenrollment en ON trim(en.UniqueId) = trim(adt.UniqueID) 
                                                                                    and IF(TRIM(adt.PolicyNo) IS NOT NULL, trim(en.PolicyNo) = trim(adt.PolicyNo), trim(adt.PolicyNo) IS NULL) 
                                                                                    and IF(TRIM(adt.CardNo), trim(en.CardNo) = trim(adt.CardNo), trim(adt.CardNo) IS NULL)
                                                                                    LEFT JOIN tactual_deduction ad ON trim(ad.UniqueID) = trim(adt.UniqueID) 
                                                                                    and IF(TRIM(ad.PolicyNo) IS NOT NULL, trim(ad.PolicyNo) = trim(adt.PolicyNo), trim(ad.PolicyNo) IS NULL) 
                                                                                    and IF(TRIM(ad.CardNo) IS NOT NULL, trim(ad.CardNo) = trim(adt.CardNo), TRIM(ad.CardNo) IS NULL)  
                                                                                    and STR_TO_DATE(ad.PayoutDate,'%m/%d/%Y') = STR_TO_DATE(adt.PayoutDate,'%m/%d/%Y')
                                                                                    LEFT JOIN tpayout_maintenance pm ON STR_TO_DATE(pm.Payout,'%m/%d/%Y') = STR_TO_DATE(adt.PayoutDate,'%m/%d/%Y')
                                                                                    where TRIM(adt.tempID) = trim('{tempId}')")

                                    For Each dd As DataRow In data.Rows

                                        'dd("TempPayoutDate") = getExisting.Tables(0).AsEnumerable.Where(Function(x) x("UniqueID").ToString.Trim = dd("UniqueID")).FirstOrDefault()("TempPayoutDate").ToString.Trim

                                        Dim isValid = DbValidations(exceptionRows, getExisting.Tables(0), dd, dd("RowNo"), isAmend)

                                        If Not isAmend Then
                                            dd("CreatedDate") = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}"
                                            dd("CreatedBy") = $"{frmLogin.LoginInfo.EmpName}"
                                        End If

                                        If isValid = 0 Then

                                            If Not isAmend Then
                                                dd("Action") = $"Insert"
                                            End If

                                            validRows.Rows.Add(dd.ItemArray)

                                        ElseIf isValid = 1 Then
                                            If Not isAmend Then
                                                dd("Action") = $"Update"
                                            End If

                                            validRows.Rows.Add(dd.ItemArray)
                                        Else
                                            invalidException.Rows.Add(dd.ItemArray)
                                        End If



                                        If Not isAmend Then
                                            frmMain.ReportStatus($"Validation rows...{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                                        Else
                                            frmMain.ReportStatus($"Validation Actual Deduction rows...{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                                        End If
                                    Next

                                    dSet.Tables.Add(validRows)
                                    dSet.Tables.Add(exceptionRows)
                                    dSet.Tables.Add(templateRows)
                                    dSet.Tables.Add(invalidException)
                                    'dSet.Tables.Add(isValidToUpdate)

                                    Return dSet
                                End Using
                            End Using

                        End Using

                    End Using
                End Using
            End Using
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        Finally

            ExecuteNonQueryAsync($"delete from tactual_deduction_temp where TRIM(TempID) = '{tempId}'").Wait()

        End Try
    End Function

    Private Shared Function DbValidations(exceptionRows As DataTable, getExisting As DataTable, row As DataRow, rowCount As String, Optional isAmend As Boolean = False) As Integer
        Try
            Dim IsValid As Integer = 0

            Dim IsExists = getExisting.AsEnumerable.Any(Function(x) x("UniqueId").ToString.Trim = row("UniqueId").ToString.Trim)

            If IsExists Then
                Dim member = getExisting.AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = row("UniqueId").ToString.Trim).FirstOrDefault
                If Not isAmend Then

                    If member("IsNotEnrolled").ToString.RemoveWhiteSpace = "1" Then
                        AddInvalidRow(exceptionRows, rowCount, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueID").ToString.Trim, "Unique Id Not Enrolled")
                        IsValid = 3
                    Else
                        'If member("IsNotActive").ToString.RemoveWhiteSpace = "1" Then
                        '    AddInvalidRow(exceptionRows, rowCount, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueID").ToString.Trim, "Member status is not active.")
                        '    IsValid = 3
                        'End If

                        If member("LastName").ToString.ToLower.RemoveWhiteSpace <> row("LastName").ToString.ToLower.RemoveWhiteSpace Then
                            AddInvalidRow(exceptionRows, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("LastName").ToString, "Member LastName do not match in the database.")
                            IsValid = 3
                        End If

                        If member("FirstName").ToString.ToLower.RemoveWhiteSpace <> row("FirstName").ToString.ToLower.RemoveWhiteSpace Then
                            AddInvalidRow(exceptionRows, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("FirstName").ToString, "Member FirstName do not match in the database.")
                            IsValid = 3
                        End If

                    End If

                End If

                'If member("PolicyNo").ToString.ToLower.RemoveWhiteSpace <> row("PolicyNo").ToString.ToLower.RemoveWhiteSpace Then
                '    AddInvalidRow(exceptionRows, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("PolicyNo").ToString, "Policy No. does not exist.")
                '    IsValid = 3
                'End If

                'If member("CardNo").ToString.ToLower.RemoveWhiteSpace <> row("CardNo").ToString.ToLower.RemoveWhiteSpace Then
                '    AddInvalidRow(exceptionRows, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("CardNo").ToString, "Card No. does not exist.")
                '    IsValid = 3
                'End If


                If member("IsNotValidPayout").ToString.RemoveWhiteSpace = "1" Then
                    AddInvalidRow(exceptionRows, rowCount, $"{row("LastName").ToString.Trim}, {row("FirstName").ToString.Trim}", row("PayoutDate").ToString.Trim, "Invalid Payout Date")
                    IsValid = 3
                Else

                    If IsValid <> 3 Then
                        If member("IsExist").ToString.RemoveWhiteSpace = "1" Then
                            IsValid = 1
                        End If
                    End If

                End If
            Else
                AddInvalidRow(exceptionRows, rowCount, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueID").ToString.Trim, "Unique Id Not Enrolled")
                IsValid = 3
            End If

            Return IsValid

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
    Private Shared Function ChunkifyTable(ByVal table As DataTable, ByVal chunkSize As Integer) As List(Of List(Of DataRow))
        Dim chunks As List(Of List(Of DataRow)) = New List(Of List(Of DataRow))()



        For i As Integer = 0 To table.Rows.Count / chunkSize - 1
            chunks.Add(table.AsEnumerable().Skip(i * chunkSize).Take(chunkSize).ToList())
        Next

        Return chunks
    End Function
    Public Shared Async Function UpdateActualDeduction(data As DataTable) As Task
        Try
            Dim insert As StringBuilder = New StringBuilder

            Dim dTable = ChunkifyTable(data, 1000)

            For Each dr As List(Of DataRow) In dTable

                For Each d As DataRow In dr.ToList()

                    frmMain.ReportStatus($"Saving... ({dTable.IndexOf(dr) + 1}/{dTable.Count()}) {dr.IndexOf(d) + 1}/{dr.Count()}")
                    Dim selectRow As DataSet = ExecuteQuery($"Select ID FROM tactual_deduction where TRIM(UniqueId) = '{d("UniqueId").ToString.Trim.Param}' 

and TRIM(PayoutDate) = '{d("PayoutDate").ToString.Trim.Param}' 
and TRIM(PolicyNo) = '{d("PolicyNo").ToString.Trim.Param}' 
and IF(TRIM(CardNo) IS NOT NULL, TRIM(CardNo) = '{d("CardNo").ToString.Trim.Param}', TRIM(CardNo) IS NULL)")

                    If (selectRow IsNot Nothing) Then
                        Dim id = selectRow.Tables(0).Rows(0).Item("ID")

                        insert.Append($"update tactual_deduction
                            SET Amount = '{d("Amount").ToString.Param}' , 
                            PayoutDate = '{d("PayoutDate").ToString.Param}', 
                            Action = 'Update',
                            DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
                            ModifiedBy = '{frmLogin.LoginInfo.EmpName}'
                            where ID = {id};")
                    Else
                        LoggerService.ExceptionLog(New Exception("Cannot find Actual Deduction to update.", New Exception($"Details: UniqueID = {d("UniqueId").ToString().Trim.Param}, PayoutDate = '{d("PayoutDate").ToString.Trim.Param}', 
PolicyNo = '{d("PolicyNo").ToString.Trim.Param}', CardNo = '{d("CardNo").ToString.Trim.Param}'")))
                    End If

                Next

                Await ExecuteNonQueryAsync(insert.ToString())
                insert.Clear()
            Next

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Shared Sub AddInvalidRow(exTable As DataTable, row As String, name As String, invalidValue As String, message As String)
        Try
            If _isAmend Then
                message = $"[Actual Deduction] - {message}"
            End If

            exTable.Rows.Add(row, name, invalidValue, message)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub

    Public Shared Async Function ManualSaveActualDeduction(data As DataTable) As Task
        Try
            Dim insert As StringBuilder = New StringBuilder

            insert.Append("INSERT INTO tactual_deduction (UniqueID, EmployeeNo, Amount, PayoutDate, SupervisorEmail)")
            For Each d As DataRow In data.Rows
                Dim val As String = String.Empty
                If data.Rows.IndexOf(d) = 0 Then
                    val = "values"
                Else
                    val = ","
                End If

                insert.Append($"{val}('{d.Field(Of String)("Unique ID").Param}',
                '{d.Field(Of String)("Employee No").Param}',
                '{d.Field(Of String)("Amount").Param}',
                '{d.Field(Of String)("Payout Date").Param}',
                '{d.Field(Of String)("Supervisor Email").Param}')")
            Next

            Await ExecuteNonQueryAsync(insert.ToString())

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function LoadActualDeduction(fileName As String, ByVal tempId As String) As DataSet
        Try
            UtilityService.CopyExcelContents(fileName, "Actual-Deduction")

            Using ds = New DataSet
                Using dt = New DataTable
                    Using dtException = New DataTable
                        Using exceptionRows = New DataTable
                            dtException.Columns.Add("Row")
                            dtException.Columns.Add("Full Name")
                            dtException.Columns.Add("Invalid Value")
                            dtException.Columns.Add("Message")

                            Dim rows As String() = Clipboard.GetText.Split(vbNewLine)
                            For i As Integer = 0 To rows.Count - 1
                                Try
                                    Dim row = rows(i).Split(vbTab)
                                    Dim hasExceptionMessage As Boolean

                                    If Not rows(i).Trim.ToString = "" Then
                                        If i = 0 Then
                                            hasExceptionMessage = BuildColumns(dt, rows(i).Split(vbTab))

                                            exceptionRows.Merge(dt)

                                            exceptionRows.Columns.Remove("TempId")
                                        Else

                                            Dim xrowList = rows(i).Replace(vbLf, " ").Replace(vbTab, "~")

                                            Dim rowList As List(Of String) = ExtraSpaceRemover.Split(xrowList).ToList

                                            If hasExceptionMessage Then
                                                rowList.RemoveAt(rowList.Count - 1)

                                            End If

                                            BuildRows(dt, rowList, i, tempId)

                                            DeductionValidateData(rowList, i, dt, dtException, exceptionRows)

                                        End If
                                    End If
                                Catch ex As Exception
                                    LoggerService.RowExceptionLog(ex, i + 1, rows.ToString).Wait()
                                    AddInvalidRow(dtException, i + 1, "---", "---", "Invalid Row")
                                    Continue For

                                End Try
                                frmMain.ReportStatus($"Validating rows... {dt.Rows.Count}/{rows.Count - 2}")
                            Next

                            ds.Tables.Add(dt)
                            ds.Tables.Add(dtException)
                            ds.Tables.Add(exceptionRows)
                        End Using
                    End Using
                End Using

                Return ds
            End Using
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Private Shared Function BuildColumns(dt As DataTable, rows() As String) As Boolean
        Try

            Dim hasExceptionMessage As Boolean
            'dt.Columns.Add("UniqueId")
            For Each d As String In rows.ToList
                If d = "Exception Message" Then
                    hasExceptionMessage = True
                Else
                    dt.Columns.Add(d.RemoveWhiteSpace)
                End If
            Next


            dt.Columns.Add("CreatedDate")
            dt.Columns.Add("CreatedBy")
            dt.Columns.Add("Action")
            dt.Columns.Add("TempPayoutDate")

            dt.Columns.Add("TempID")
            dt.Columns.Add("RowNo")

            'dt.Columns.Add("SupervisorEmail")
            'dt.Columns.Add("PayoutDate")


            Return hasExceptionMessage
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Private Shared Sub BuildRows(data As DataTable, row As List(Of String), rowNo As Integer, ByVal tempId As String)

        Try
            Dim newRow As List(Of String) = New List(Of String)

            For Each r In row

                newRow.Add(r.Replace("~", " ").Replace("""", ""))
            Next


            data.Rows.Add(newRow.ToArray)

            'Dim val = data.Rows(rowNo - 1)
            Dim val = data.Rows(rowNo - 1)
            data.Rows(rowNo - 1)("PolicyNo") = val("PolicyNo").ToString.Replace("'", "")
            data.Rows(rowNo - 1)("CardNo") = val("CardNo").ToString.Replace("'", "")

            data.Rows(rowNo - 1)("TempID") = tempId
            data.Rows(rowNo - 1)("PayoutDate") = data.Rows(rowNo - 1)("PayoutDate").ToString.ToDate2()
            data.Rows(rowNo - 1)("RowNo") = rowNo + 1
            data.Rows(rowNo - 1)("Amount") = Amount_Rounding(data.Rows(rowNo - 1)("Amount"))



        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

        'Return Nothing
    End Sub

    Private Shared Function Amount_Rounding(value As String) As String
        Try
            If UtilityService.ValidateAmoutValue(value) Then
                Return value
            End If

            If IsNumeric(value) = True Then
                Return Math.Round(Convert.ToDecimal(value), 2)
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
        Return Nothing
    End Function
    Private Shared Function IsDuplicate(value As String, payoutDate As String, col As Integer, colName As String, data As DataTable) As Boolean
        Try
            If colName = "UniqueID" Then
                If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(value.Replace("'", "").RemoveWhiteSpace.ToLower) And Trim(x.Field(Of String)("PayoutDate").Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(payoutDate.Replace("'", "").RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                    Return True
                Else
                    Return False
                End If
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
        Return Nothing
    End Function

    Public Shared Sub DeductionValidateData(row As List(Of String), rowCount As Integer, data As DataTable, dataException As DataTable, exceptionRows As DataTable, Optional isAmend As Boolean = False)
        Try
            _isAmend = isAmend
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim columnNames = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList()
            Dim hasException As Boolean = False
            Dim rCount = rowCount + 1
            Dim dCount = rowCount - 1

            Dim name As Object = $"{data.Rows(dCount)("LastName")}, {data.Rows(dCount)("FirstName")}" ''$"{row(3)}, {row(4)}"


            For colCount As Int32 = 0 To row.Count - 1
                'Dim name As Object = $"{row(1)}, {row(2)}"
                Dim cellValue As String = data.Rows(dCount)(columnNames(colCount)).ToString ''row(colCount)
                Dim columnName As String = columnNames(colCount)

                If String.IsNullOrEmpty(cellValue) Or String.IsNullOrWhiteSpace(cellValue) Then

                    If Not columnName = "Extension" And Not columnName = "MiddleName" Then
                        If columnName = "Amount" Or columnName = "PayoutDate" Then
                            emptyCol.Append($"{columnName},")
                        End If
                    End If

                Else

                    Select Case columnName
                        Case "UniqueID"

                            If Not isAmend Then

                                If String.IsNullOrEmpty(cellValue) Then
                                    emptyCol.Append("Unique ID,")
                                End If

                                If IsDuplicate(cellValue.ToString, data.Rows(dCount)(8).ToString, colCount, columnName, data) Then
                                    AddInvalidRow(dataException, rCount, name, cellValue.ToString, $"Duplicate {columnName} and Payout Date")
                                    hasException = True
                                End If
                            End If


                        Case "Amount"
                            If String.IsNullOrEmpty(cellValue) Then
                                emptyCol.AppendLine("Amount,")

                            End If

                            'Joshua
                            '08/11/20223 enhancement
                            'remove validation amount
                            If Not String.IsNullOrEmpty(cellValue) Then
                                If IsNumeric(cellValue.ToString().Replace(vbLf, "")) = False Then
                                    AddInvalidRow(dataException, rCount, name, cellValue.ToString, "Invalid amount")
                                    hasException = True
                                End If
                            End If

                        Case "PayoutDate"
                            If String.IsNullOrEmpty(cellValue) Then
                                emptyCol.AppendLine("Payout Date,")
                            End If

                            If Not String.IsNullOrEmpty(cellValue) Then
                                If Not UtilityService.ValidateDateFormat(cellValue) Then
                                    AddInvalidRow(dataException, rCount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                    hasException = True
                                End If
                            End If
                    End Select
                End If

            Next



            If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                AddInvalidRow(dataException, rCount, name, "'empty value'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
                'dataException.Rows.Add(rCount, name, "'empty value'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
                emptyCol.Clear()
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
        End Try
    End Sub

#Region "Payout_Maintenance"
    Public Shared Async Function LoadPayoutMaintenance(payOut As String) As Task(Of DataSet)
        Try
            If String.IsNullOrEmpty(payOut) Or payOut = "" Then
                Return Await ExecuteQueryAsync("SELECT ID,Iteration, STR_TO_DATE(Payout,'%m/%d/%Y') AS 'PayoutDate' from tpayout_maintenance ORDER BY STR_TO_DATE(Payout, '%m/%d/%Y') ASC")
            Else
                Return Await ExecuteQueryAsync("SELECT ID,Iteration, STR_TO_DATE(Payout,'%m/%d/%Y') AS 'PayoutDate' from tpayout_maintenance WHERE YEAR(STR_TO_DATE(Payout, '%m/%d/%Y')) = '" + payOut + "' ORDER BY STR_TO_DATE(Payout, '%m/%d/%Y') ASC")
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Async Function HasExistingPayoutDate(payoutDate As DateTime) As Task(Of Boolean)
        Try
            Dim ddt As DataSet = Await ExecuteQueryAsync("SELECT COUNT(*) AS 'IsExists' FROM tpayout_maintenance WHERE STR_TO_DATE(Payout, '%m/%d/%Y') = '" + payoutDate.ToString("yyyy-MM-dd") + "'")
            Dim CountExist As String = 0
            Dim isExists As Boolean = False
            For Each dd As DataRow In ddt.Tables(0).Rows
                CountExist = dd.Item("IsExists").ToString
            Next

            If CountExist = "1" Then
                isExists = True
            End If

            Return isExists
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Public Shared Async Function SavePayoutMaintenance(model As PayoutMaintenanceModel) As Task
        Try
            Dim execQuery As New StringBuilder
            Dim iteration As Integer = 0

            Dim dt As DataSet = Await ExecuteQueryAsync($"SELECT MAX(CAST(Iteration AS UNSIGNED)) AS 'Iteration' FROM `tpayout_maintenance` WHERE YEAR(str_to_date(Payout, '%m/%d/%Y')) = {model.PayoutDate.ToString("yyyy")}")
            For Each d As DataRow In dt.Tables(0).Rows
                model.Iteration = d.Item("Iteration").ToString

                If String.IsNullOrEmpty(model.Iteration) Or model.Iteration = "0" Then
                    iteration = 1
                Else
                    iteration = model.Iteration + 1
                End If
            Next

            If model.ID <> 0 Then
                execQuery.AppendLine("UPDATE tpayout_maintenance SET Payout = '" + model.PayoutDate.ToString + "' WHERE ID = '" + model.ID + "'")
            Else
                execQuery.AppendLine("INSERT INTO tpayout_maintenance(iteration, Payout) VALUES('" + iteration.ToString + "', '" + model.PayoutDate.ToString + "')")

            End If

            Await ExecuteNonQueryAsync(execQuery.ToString())

            'Rearrange iteration
            'ReArrangedIteration()
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Function

    Public Shared Sub RemovePayoutMaintenance(ID As Integer)
        Try
            ExecuteNonQuery("DELETE FROM tpayout_maintenance WHERE ID = '" + ID.ToString + "'")

            ReArrangedIteration()
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub

    Shared Sub ReArrangedIteration()
        Dim iteration As Integer = 0
        Dim dt As DataSet = ExecuteQuery("SELECT * FROM tpayout_maintenance ORDER BY STR_TO_DATE(Payout, '%m/%d/%Y') ASC")
        For Each d As DataRow In dt.Tables(0).Rows
            iteration = iteration + 1
            ExecuteNonQuery($"UPDATE tpayout_maintenance SET iteration = '{iteration}' WHERE ID = '{d.Item("ID").ToString.Trim}'")
        Next
    End Sub


#End Region
End Class
