Imports System.Configuration
Imports System.Runtime.ExceptionServices
Imports System.Text
Imports System.Threading
Imports atlas.hmo.DataService
Imports atlas.hmo.UtilityService

Public Class FullAndFinaPayController

    Public Shared hasWarnings As Boolean = False
    Public Shared invalidRowCount As Integer = 0
    Public Shared _isAmend As Boolean = False

    Public Sub New()

    End Sub

    Public Shared Async Function SaveAttritionAndCancellation(data As DataTable, exData As DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)
        Try
            If bulk Then
                Dim validatedData As DataSet = Await ValidateAttritionAndCancellation(data, exData, fileName, tempId)

                'validating update status in enrollment
                Dim validForUpdateData = New DataTable()
                validForUpdateData.Merge(validatedData.Tables(0))

                validatedData.Tables(0).Columns.Remove("TempID")
                validatedData.Tables(0).Columns.Remove("RowNo")
                validatedData.Tables(0).Columns.Remove("Fullname")
                validatedData.Tables(0).Columns.Remove("CurStatus")
                validatedData.Tables(0).Columns.Remove("MemberType")

                Dim isProceed As Boolean = False
                Dim valid = validatedData.Tables(0).Rows.Count
                Dim invalid = validatedData.Tables(1).Rows.Count

                If valid >= 1 And invalid >= 1 Then
                    If MsgBox($"Your Full and Final pay template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Full and Final pay") = MsgBoxResult.Yes Then
                        frmMain.ReportStatus($"Saving to database...")
                        Await ExecuteBulkLoaderAsync(fileName, "tattrition_and_cancelation", validatedData.Tables(0))
                        isProceed = True
                    Else
                        validatedData.Tables(0).Rows.Clear()
                    End If

                ElseIf valid >= 1 And invalid = 0 Then
                    frmMain.ReportStatus($"Saving to database...")
                    Await ExecuteBulkLoaderAsync(fileName, "tattrition_and_cancelation", validatedData.Tables(0))
                    isProceed = True
                Else
                    MsgBox($"Your Full and Final pay template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Full and Final pay")

                End If

                If isProceed = True Then
                    Await UpdateFullAndFinalPay(validForUpdateData)
                    Await AddUpdateAmountTask(validatedData.Tables(0), fileName, False)

                    MsgBox($"Your Full and Final pay Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid. Please refer to the Exception tab.", vbInformation, "Save Full and Final pay")

                End If

                validatedData.Tables(3).Columns.Remove("TempID")
                validatedData.Tables(3).Columns.Remove("Status")
                validatedData.Tables(3).Columns.Remove("Fullname")
                validatedData.Tables(3).Columns.Remove("CreatedDate")
                validatedData.Tables(2).Columns.Remove("TempID")
                validatedData.Tables(2).Columns.Remove("Status")
                validatedData.Tables(2).Columns.Remove("RowNo")
                validatedData.Tables(2).Columns.Remove("CurStatus")
                validatedData.Tables(2).Columns.Remove("MemberType")
                validatedData.Tables(0).Columns.Remove("CreatedDate")
                validatedData.Tables(0).Columns.Remove("CreatedBy")
                validatedData.Tables(0).Columns.Remove("Status")


                'Audit Trail Logs
                Await LoggerService.AuditTrailLogs(fileName)




                Return validatedData
            Else
                Await ManualSaveActualDeduction(data)
            End If
        Catch ex As Exception
            If ex.Message.Contains("Fatal error encountered during command execution.") Then
                ManualSaveActualDeduction(data).Wait()
            Else
                ExceptionDispatchInfo.Capture(ex).Throw()
            End If
        End Try

        Return Nothing
    End Function

    Public Shared Async Function UpdateFullAndFinalPay(data As DataTable, Optional isAmend As Boolean = False) As Task
        Try
            Dim sb As New StringBuilder
            For Each dd As DataRow In data.Rows

                If isAmend Then
                    If Not String.IsNullOrEmpty(dd("FinalPayStatus").ToString.Trim) Then

                        sb.AppendLine($"UPDATE tenrollment SET 
status = '{dd("FinalPayStatus").ToString.Trim}', 
DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}', 
ModifiedBy = '{frmLogin.LoginInfo.EmpName}' 
WHERE TRIM(UniqueId) = '{dd("UniqueID").ToString.Trim}' 
AND TRIM(PolicyNo) = '{dd("PolicyNo").ToString.Trim}' 
AND TRIM(CardNo) = '{dd("CardNo").ToString.Trim}';")

                    End If
                Else
                    'Joshua enhancement
                    '08/11/2023
                    'if principal is uploaded then all dependent should automatically change status
                    If Not String.IsNullOrEmpty(dd("Status").ToString.Trim) Then

                        If dd("MemberType").ToString().Trim = "Principal" Then

                            sb.AppendLine($"UPDATE tenrollment SET 
status = '{dd("Status").ToString.Trim}', 
DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}', 
ModifiedBy = '{frmLogin.LoginInfo.EmpName}' 
WHERE TRIM(EmployeeNo) = '{dd("EmployeeNo").ToString.Trim}';")

                        End If

                        If dd("MemberType").ToString().Trim = "Dependent" Then

                            sb.AppendLine($"UPDATE tenrollment SET 
status = '{dd("Status").ToString.Trim}', 
DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}', 
ModifiedBy = '{frmLogin.LoginInfo.EmpName}' 
WHERE TRIM(UniqueId) = '{dd("UniqueID").ToString.Trim}' 
AND TRIM(PolicyNo) = '{dd("PolicyNo").ToString.Trim}' 
AND TRIM(CardNo) = '{dd("CardNo").ToString.Trim}';")

                        End If
                    End If

                End If

            Next

            If Not String.IsNullOrEmpty(sb.ToString()) Then
                Await ExecuteNonQueryAsync($"{sb.ToString()}")
                sb.Clear()
            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Function


    Private Shared Sub RemoveForTempColumns(data As DataTable)
        Try
            data.Columns.Remove("MiddleName")
            data.Columns.Remove("Extension")
            'data.Columns.Remove("Status")
            data.Columns.Remove("Cancellationdate")
            data.Columns.Remove("Offboardingdate")
            data.Columns.Remove("DatereportedtoMaxicare")
            data.Columns.Remove("Datereceivedfrommaxicareoffboardingcancellation")
            data.Columns.Remove("UEFRemarksendorsmentofoffboardingorcancellation")
            data.Columns.Remove("PromotedtoLEVEL")
            data.Columns.Remove("Cancellationdateafterpromotion")
            data.Columns.Remove("Offboardingdateafterpromotion")
            data.Columns.Remove("Datereportedafterpromotion")
            data.Columns.Remove("Remarksforoffboardingcancellation")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub


    Shared Async Function InsertTemp(data As Data.DataTable, fileName As String, Optional isAmend As Boolean = False) As Task
        Try
            '' ---- insert temp data for validation
            Using tempData As New Data.DataTable
                tempData.Merge(data)

                Dim columns = tempData.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName.ToLower()).ToList()

                For Each c As String In columns

                    If isAmend Then
                        If c = "finalpaystatus" Then
                            c = "status"
                        End If
                    End If

                    If c = "policyno" Or
                            c = "uniqueid" Or
                            c = "cardno" Or
                            c = "employeeno" Or
                            c = "lastname" Or
                            c = "firstname" Or
                            c = "status" Or
                            c = "tempid" Or
                            c = "rowno" Then
                    Else
                        tempData.Columns.Remove(c)
                    End If

                Next

                If isAmend Then
                    tempData.Columns.Remove("Status")
                    tempData.Columns("FinalPayStatus").ColumnName = "Status"
                End If

                Await ExecuteBulkLoaderAsync(fileName, "tattrition_and_cancelation_temp", tempData)

            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Public Shared Async Function ValidateAttritionAndCancellation(data As DataTable, ExData As DataTable, fileName As String, ByVal tempId As String, Optional isAmend As Boolean = False) As Task(Of DataSet)
        Try

            Dim whereStatus As String = ""
            If Not isAmend Then
                whereStatus = "AND TRIM(en.Status) = 'Active'"
            End If

            Using dSet As New DataSet
                Using tempData As New DataTable

                    'tempData.Merge(data)

                    'RemoveForTempColumns(tempData)
                    'Await ExecuteBulkLoaderAsync(fileName, "tattrition_and_cancelation_temp", tempData)

                    Using exceptionRows As New DataTable
                        exceptionRows.Merge(ExData)
                        exceptionRows.Rows.Clear()

                        Using validRows As New DataTable
                            Dim fullName As DataColumn = data.Columns.Add("Fullname")
                            fullName.SetOrdinal(3)

                            'data.Columns.Add("Status")
                            If Not data.Columns.Contains("MemberType") Then
                                data.Columns.Add("MemberType")
                            End If

                            data.Columns.Add("CurStatus")
                            data.Columns.Add("CreatedDate")
                            data.Columns.Add("CreatedBy")

                            validRows.Merge(data)
                            validRows.Rows.Clear()

                            Dim invalidException As New DataTable
                            invalidException.Merge(data)
                            invalidException.Clear()

                            Using templateRows As New DataTable
                                templateRows.Merge(data)

                                'tempData.Columns.Remove("CurStatus")
                                templateRows.Columns.Remove("FullName")
                                templateRows.Columns.Remove("CreatedDate")
                                templateRows.Columns.Remove("CreatedBy")

                                Dim partition = data.AsEnumerable.Partition(partitionCount)

                                For Each batch In partition

                                    ExecuteNonQueryAsync($"delete from tattrition_and_cancelation_temp where TRIM(TempID) = '{tempId}'").Wait()
                                    Await InsertTemp(batch.CopyToDataTable, fileName, isAmend)


                                    'Using getExisting As DataSet = Await ExecuteQueryAsync($"SELECT
                                    '                                                            aac.UniqueID,
                                    '                                                            aac.PolicyNo,
                                    '                                                            aac.EmployeeNo,
                                    '                                                            CONCAT(aac.LastName, ', ',aac.FirstName, ' ', aac.MiddleName) AS 'FullName',
                                    '                                                            (SELECT COUNT(*) FROM tenrollment WHERE trim(UniqueId) = trim(aac.UniqueID) limit 1) AS 'IsEnrolled',
                                    '                                                            (SELECT COUNT(*) FROM tattrition_and_cancelation WHERE trim(UniqueId) = trim(aac.UniqueID) limit 1) AS 'IsExists',
                                    '                                                            (SELECT  Status FROM tattrition_and_cancelation WHERE trim(UniqueId) = trim(aac.UniqueID) limit 1) AS 'CurStatus',
                                    '                                                            aac.`Status`,
                                    '                                                            (SELECT COUNT(*) FROM tenrollment WHERE trim(UniqueId) = trim(aac.UniqueID) AND `Status` = 'Cancelled' limit 1) AS 'IsCancelled',
                                    '                                                            (SELECT COUNT(*) FROM tenrollment WHERE trim(UniqueId) = trim(aac.UniqueID) AND `Status` = 'Inactive' limit 1) AS 'IsInactive',
                                    '                                                            (SELECT COUNT(*) FROM tenrollment WHERE trim(UniqueId) = trim(aac.UniqueID) AND `Status` = 'Attrited' limit 1) AS 'IsAttrited'
                                    '                                                            FROM tattrition_and_cancelation_temp aac WHERE trim(TempID) = trim('{tempId}')")


                                    Using getExisting As DataSet = Await ExecuteQueryAsync($"SELECT
                                                                                            DISTINCT
                                                                                            act.UniqueID,
                                                                                            act.PolicyNo,
                                                                                            act.EmployeeNo,
                                                                                            CONCAT(act.LastName,', ',act.FirstName,' ', IFNULL( act.MiddleName, '' )) AS 'FullName',
                                                                                            IF(TRIM(en.UniqueId) = TRIM(act.UniqueID),1,0) AS 'IsEnrolled',
                                                                                            IF(TRIM(ac.UniqueID) = TRIM(act.UniqueID),1,0) AS 'IsExists',
                                                                                            ac.`Status` AS 'CurStatus',
                                                                                            act.`Status`,
                                                                                            IF(en.`Status` = 'Active', 1, 0) AS 'IsActive',
                                                                                            IF(en.`Status` = 'Cancelled',1,0) AS 'IsCancelled',
                                                                                            IF(en.`Status` = 'Inactive',1,0) AS 'IsInactive',
                                                                                            IF(en.`Status` = 'Attrited',1,0) AS 'IsAttrited',
                                                                                            en.MemberType,
                                                                                            (SELECT IF(CancellationDate IS NOT NULL, IF(CancellationDate <> '',TRUE,FALSE), FALSE) FROM tplan_upgrade WHERE TRIM(UniqueID) = TRIM(act.UniqueId) AND TRIM(PolicyNo) = TRIM(act.PolicyNo) AND TRIM(CardNo) = TRIM(act.CardNo)) AS 'AlreayCancellationDate'
                                                                                        FROM
                                                                                            tattrition_and_cancelation_temp act
                                                                                            LEFT JOIN tenrollment en ON TRIM( en.UniqueId ) = TRIM(act.UniqueID) AND TRIM(en.PolicyNo) = TRIM(act.PolicyNo) 
                                                                                            AND IF(TRIM(act.CardNo) IS NOT NULL ,TRIM(en.CardNo) = TRIM(act.CardNo), TRIM(act.CardNo) IS NULL) {whereStatus}
                                                                                            LEFT JOIN tattrition_and_cancelation ac ON TRIM( ac.UniqueID ) = TRIM( act.UniqueID ) 
                                                                                            AND TRIM(ac.PolicyNo) = TRIM(act.PolicyNo) 
                                                                                            AND IF(TRIM(ac.CardNo) IS NOT NULL, TRIM(ac.CardNo) = TRIM(act.CardNo), TRIM(ac.CardNo) IS NULL)
                                                                                        WHERE trim(TempID) = trim('{tempId}')")

                                        Dim rowIndex = 0
                                        For Each dd As DataRow In batch

                                            rowIndex = rowIndex + 1

                                            dd("FullName") = $"{dd("LastName").ToString}, {dd("FirstName").ToString} {dd("MiddleName").ToString}"
                                            If Not isAmend Then
                                                'dd("Status") = finalPayTempInfo("Status").ToString.Trim()
                                                dd("CreatedDate") = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}"
                                                dd("CreatedBy") = $"{frmLogin.LoginInfo.EmpName}"
                                            End If


                                            If DbValidations(exceptionRows, getExisting.Tables(0), dd, dd("RowNo"), isAmend) Then
                                                validRows.Rows.Add(dd.ItemArray)
                                            Else
                                                'exceptionRows.Rows.Add(dd.ItemArray)
                                                invalidException.Rows.Add(dd.ItemArray)
                                            End If


                                            If Not isAmend Then
                                                frmMain.ReportStatus($"Validating rows...{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                                            Else

                                                frmMain.ReportStatus($"Validating Full and Final pay rows...{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                                            End If
                                        Next


                                    End Using

                                Next


                                dSet.Tables.Add(validRows)
                                dSet.Tables.Add(exceptionRows)
                                dSet.Tables.Add(templateRows)
                                dSet.Tables.Add(invalidException)

                                Return dSet


                            End Using
                        End Using
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        Finally
            ExecuteNonQueryAsync($"delete from tattrition_and_cancelation_temp where TRIM(TempID) = '{tempId}'").Wait()
        End Try
    End Function

    Private Shared Function DbValidations(exceptionRows As DataTable, getExisting As DataTable, row As DataRow, rowCount As String, Optional isAmend As Boolean = False) As Boolean
        Try
            Dim IsValid As Boolean = True
            Dim IsExists = getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim)

            If IsExists Then
                Dim member = getExisting.AsEnumerable.Where(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim).FirstOrDefault
                If Not isAmend Then

                    If Not String.IsNullOrEmpty(member("MemberType").ToString()) Then
                        row("MemberType") = member("MemberType").ToString()
                    End If

                    If member("IsEnrolled") = "0" Then

                        AddInvalidRow(exceptionRows, rowCount, row("FirstName").ToString.Trim, row("UniqueID").ToString.Trim, "Not Enrolled")
                        IsValid = False
                    End If

                    'Implemented'
                    '08/22/2023 if enhancement both ffp and plan upgrade if cancellation columns is exists in both uploader
                    If Not String.IsNullOrEmpty(member("AlreayCancellationDate").ToString()) Then
                        If member("AlreayCancellationDate").ToString() = "1" And Not String.IsNullOrEmpty(row("CancellationDate").ToString()) Then
                            AddInvalidRow(exceptionRows, rowCount, $"{row("FullName").ToString.Trim}", row("CancellationDate").ToString, $"{String.Format(MessageDictionary.Cancellation_validation_message, "Plan Upgrade")}")
                            IsValid = False

                        End If
                    End If
                End If

                If member("IsCancelled") = "1" Then
                    AddInvalidRow(exceptionRows, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Already Cancelled")
                    Return False
                End If

                If member("IsInactive") = "1" Then
                    AddInvalidRow(exceptionRows, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Already Inactive")
                    Return False
                End If

                If member("IsAttrited") = "1" Then
                    AddInvalidRow(exceptionRows, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Already Attrited")
                    Return False
                End If

                If member("IsExists") = "1" Then
                    AddInvalidRow(exceptionRows, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Already Exists")
                    Return False
                End If
            Else
                AddInvalidRow(exceptionRows, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Not Enrolled")
                IsValid = False
            End If

            Return IsValid
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Shared Sub AddInvalidRow(exTable As DataTable, row As String, name As String, invalidValue As String, message As String)
        Try
            If _isAmend Then
                message = $"[Full and Final pay] - {message}"
            End If
            exTable.Rows.Add(row, name, invalidValue, message)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub

    Public Shared Function ManualSaveActualDeduction(data As DataTable) As Task
        Try
            Dim insert As StringBuilder = New StringBuilder

            insert.Append("INSERT INTO tattrition_and_cancelation (UniqueID, EmployeeNo, Amount, PayoutDate, SupervisorEmail)")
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

            ExecuteNonQuery(insert.ToString())

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

        Return Nothing
    End Function

    Public Shared Function LoadAttritionAndCancellation(fileName As String, ByVal tempId As String) As DataSet
        Try
            UtilityService.CopyExcelContents(fileName, "Full_And_FinalPay")

            Using ds = New DataSet
                Using dt = New DataTable
                    Using dtException = New DataTable
                        Using exceptionRows = New DataTable
                            dtException.Columns.Add("Row")
                            dtException.Columns.Add("Full Name")
                            dtException.Columns.Add("Value")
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
                                            exceptionRows.Columns.Remove("Status")
                                        Else

                                            Dim xrowList = rows(i).Replace(vbLf, " ").Replace(vbTab, "~")

                                            Dim rowList As List(Of String) = ExtraSpaceRemover.Split(xrowList).ToList


                                            BuildRows(dt, rowList, i, tempId)

                                            FinalPayValidateData(rowList, i, dt, dtException, exceptionRows)

                                        End If
                                    End If
                                Catch ex As Exception
                                    LoggerService.RowExceptionLog(ex, i + 1, rows.ToString).Wait()
                                    AddInvalidRow(dtException, i + 1, "---", "---", "Invalid Row")
                                    Continue For

                                End Try
                                frmMain.ReportStatus($"Validating rows... {i + 1}/{rows.Count}")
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

            dt.Columns.Add("TempID")
            dt.Columns.Add("RowNo")
            dt.Columns.Add("Status")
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

            data.Rows(rowNo - 1)("TempID") = tempId
            data.Rows(rowNo - 1)("RowNo") = rowNo + 1
            data.Rows(rowNo - 1)("Status") = CheckStatus(data.Rows(rowNo - 1), False)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub

    Public Shared Function CheckStatus(dr As DataRow, Optional isAmend As Boolean = False, Optional actType As String = "") As String
        Try
            Dim status As String = String.Empty
            Dim policyNo As String = String.Empty

            If isAmend = True And actType = "Update" Then
                policyNo = dr("PolicyNo(Current)").ToString.Trim
            Else
                policyNo = dr("PolicyNo").ToString.Trim
            End If

            If Not String.IsNullOrEmpty(policyNo) And Not String.IsNullOrEmpty(dr("Cancellationdate").ToString.Trim) Then
                status = "Cancelled"
            End If

            If Not String.IsNullOrEmpty(policyNo) And Not String.IsNullOrEmpty(dr("Offboardingdate").ToString.Trim) Then
                status = "Inactive"
            End If

            If Not String.IsNullOrEmpty(policyNo) And Not String.IsNullOrEmpty(dr("Cancellationdate").ToString.Trim) And Not String.IsNullOrEmpty(dr("Offboardingdate").ToString.Trim) Then
                status = "Attrited"
            End If

            'July 7,2023
            'Joshua B. Cordova
            'Enhancement request
            If Not String.IsNullOrEmpty(policyNo) And Not String.IsNullOrEmpty(dr("Cancellationdateafterpromotion").ToString.Trim) And Not String.IsNullOrEmpty(dr("Offboardingdateafterpromotion").ToString.Trim) Then
                status = "Attrited"
            End If

            Return status
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Private Shared Function IsDuplicate(value As String, col As Integer, colName As String, data As DataTable) As Boolean
        Try
            If colName = "UniqueID" Or colName = "PolicyNo" Then
                If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(value.Replace("'", "").RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                    Return True
                End If
            End If

            Return False
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Sub FinalPayValidateData(row As List(Of String), rowCount As Integer, data As DataTable, dataException As DataTable, exceptionRows As DataTable, Optional isAmend As Boolean = False)
        Try
            _isAmend = isAmend
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim columnNames = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList()
            Dim hasException As Boolean = False

            Dim rCount = rowCount + 1
            Dim dCount = rowCount - 1
            Dim fullName As String = $"{data.Rows(dCount)("LastName")}, {data.Rows(dCount)("FirstName")}"


            For colCount As Int32 = 0 To row.Count - 1
                Dim cellValue As String = data.Rows(dCount)(columnNames(colCount)).ToString ''row(colCount)
                Dim columnName As String = columnNames(colCount)

                Select Case columnName
                    Case "UniqueID"
                        If Not isAmend Then
                            If String.IsNullOrEmpty(cellValue) Then
                                emptyCol.AppendLine("Unique ID ,")
                            End If

                            If Not String.IsNullOrEmpty(cellValue) Then
                                If IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                                    AddInvalidRow(dataException, rCount, "", cellValue.ToString, $"Duplicate {columnName}")
                                    hasException = True
                                End If
                            End If

                        End If


                    Case "PolicyNo"

                        If Not isAmend Then
                            If String.IsNullOrEmpty(cellValue) Then
                                emptyCol.AppendLine("Policy No ,")
                            End If

                            If Not String.IsNullOrEmpty(cellValue) Then

                                If IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                                    AddInvalidRow(dataException, rCount, "", cellValue.ToString, $"Duplicate {columnName}")
                                    hasException = True
                                End If

                            End If
                        End If

                    Case "Cancellationdate"
                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If

                        End If

                    Case "Offboardingdate"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If


                        End If

                    Case "DatereportedtoMaxicare"
                        If String.IsNullOrEmpty(cellValue) Then
                            emptyCol.AppendLine("Date reported to Maxicare ,")
                        End If


                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If


                    Case "Datereceivedfrommaxicareoffboardingcancellation"
                        If String.IsNullOrEmpty(cellValue) Then
                            emptyCol.AppendLine("Date received from maxicare offboarding cancellation ,")
                        End If

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If


                    Case "UEFRemarksendorsmentofoffboardingorcancellation"
                        If String.IsNullOrEmpty(cellValue) Then
                            emptyCol.AppendLine("UEF Remarks endorsment of offboarding or cancellation ,")
                        End If


                    Case "Cancellationdateafterpromotion"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                    Case "Offboardingdateafterpromotion"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                    Case "Datereportedafterpromotion"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rCount, $"{fullName}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                End Select
            Next

            If String.IsNullOrEmpty(data.Rows(dCount)("Status").ToString.Trim) Then
                AddInvalidRow(dataException, rCount, $"{fullName}", "", $"(Cancellation date or offboarding date or Cancellation date after promotion or offboarding date after promotion) column/s cannot be empty,")
                hasException = True
            End If

            If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                AddInvalidRow(dataException, rCount, $"{fullName}", "'empty column'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
                'dataException.Rows.Add(rCount, $"{fullName}", "", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
                emptyCol.Clear()
                hasException = True
            End If

            If hasException Then
                Dim exRow = New List(Of String)
                exRow.AddRange(row)
                exRow.Add(rCount)
                exceptionRows.Rows.Add(row.ToArray)
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub
End Class
