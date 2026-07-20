Imports System.Text
Imports atlas.hmo.UtilityService
Imports atlas.hmo.DataService
Imports atlas.hmo.LoggerService
Imports System.Runtime.ExceptionServices
Imports System.Threading


Public Class PlanUpgradeController


    Public Shared _isAmend As Boolean = False



#Region "Save"
    'Public Shared Function CreatePlanUpgradeEmailBody(data As DataRow, emailNotif As String) As List(Of String)

    '    Try



    '        Dim htmlBody As New StringBuilder()
    '        Dim footer As New StringBuilder()

    '        If emailNotif.RemoveWhiteSpace = "MaximumBenefitLimit" Then
    '            'htmlBody.AppendLine($"<p><strong>Dear Employee,</p>")
    '            'htmlBody.AppendLine($"<tbody>")
    '            'htmlBody.AppendLine($"<p>Congratulations on your promotion! 
    '            '                                                 This is to inform you and your dependents' (if any) Maximum Benefit Limit has been upgraded to { data("NewMBLAfterPromotion") } per illness per year.</p>")

    '            Return TemplateService.LoadEmailBody("Maximum Benefit Limit", data)
    '        ElseIf emailNotif.RemoveWhiteSpace = "AnnualBenefitLimit" Then
    '            Return TemplateService.LoadEmailBody("Annual Benefit Limit", data)
    '            'htmlBody.AppendLine($"<p><strong>Dear Employee,</p>")
    '            'htmlBody.AppendLine($"<tbody>")
    '            'htmlBody.AppendLine($"<p>Congratulations on your promotion! 
    '            '                                                 This is to inform you and your dependents' (if any) Annual Benefit Limit has been upgraded to { data("NewMBLAfterPromotion") } per year.</p>")
    '        Else

    '            'htmlBody.AppendLine($"<p><strong>Dear Employee,</p>")
    '            'htmlBody.AppendLine($"<tbody>")
    '            'htmlBody.AppendLine($"<p>Congratulations on your promotion! 
    '            '                                                 This is to inform you and your dependents' (if any) Annual Benefit Limit has been upgraded to { data("NewMBLAfterPromotion") } per illness per year.</p>")

    '            Return TemplateService.LoadEmailBody("Other Benefit Limit", data)
    '        End If

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try
    'End Function



    Shared Function DBValidations(exDetail As DataTable, existing As DataTable, row As DataRow) As Boolean

        Try

            Dim valid As Boolean = True
            Dim member = existing.AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = row("UniqueId").ToString.Trim).FirstOrDefault

            If member Is Nothing Then
                AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueId").ToString.Trim, "Unique Id is not enrolled.")
                valid = False
            Else


                'If member("Status").ToString.ToLower.RemoveWhiteSpace <> "active" Then
                '    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueId").ToString.Trim, "Member status is not active.")
                '    valid = False
                'End If

                'Implemented'
                '08/22/2023 if enhancement both ffp and plan upgrade if cancellation columns is exists in both uploader
                If Not String.IsNullOrEmpty(member("IsCancelled").ToString()) Then
                    If member("IsCancelled").ToString() = "1" And Not String.IsNullOrEmpty(row("CancellationDate").ToString()) Then
                        AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("CancellationDate").ToString, $"{String.Format(MessageDictionary.Cancellation_validation_message, "Full and Final pay")}")
                        valid = False
                    End If

                End If

                If member("Status").ToString = "Cancelled" Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueId").ToString, "Status already cancelled.")
                    valid = False
                End If

                If member("Status").ToString = "Inactive" Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("UniqueId").ToString, "Status already Inactive.")
                    valid = False
                End If

                If member("EmployeeNo").ToString.ToLower.RemoveWhiteSpace <> row("EmployeeNo").ToString.ToLower.RemoveWhiteSpace Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("EmployeeNo").ToString, "EmployeeNo do not match in the database.")
                    valid = False
                End If

                If member("FirstName").ToString.ToLower.RemoveWhiteSpace <> row("FirstName").ToString.ToLower.RemoveWhiteSpace Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("FirstName").ToString, "Member FirstName do not match in the database.")
                    valid = False
                End If

                If member("LastName").ToString.ToLower.RemoveWhiteSpace <> row("LastName").ToString.ToLower.RemoveWhiteSpace Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("LastName").ToString, "Member LastName do not match in the database.")
                    valid = False
                End If

                If member("IsDuplicate").ToString.ToLower.RemoveWhiteSpace = "1" Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("LastName").ToString, "Duplicate Plan upgrade with same UniqueId,Promoted To Level and Promotion Date.")
                    valid = False
                End If


                'If member("PolicyNo").ToString.ToLower.RemoveWhiteSpace <> row("PolicyNo").ToString.ToLower.RemoveWhiteSpace Then
                '    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("PolicyNo").ToString, "Policy No. does not exist.")
                '    valid = False
                'End If

                'If member("CardNo").ToString.ToLower.RemoveWhiteSpace <> row("CardNo").ToString.ToLower.RemoveWhiteSpace Then
                '    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim}, {row("LastName")}", row("CardNo").ToString, "Card No. does not exist.")
                '    valid = False
                'End If
            End If

            Return valid

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Shared Async Function InsertTemp(data As DataTable, fileName As String) As Task
        Try
            '' ---- insert temp data for validation

            Using tempData As New DataTable
                tempData.Merge(data)

                Dim columns = tempData.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName.ToLower()).ToList()

                For Each c As String In columns

                    If c = "uniqueid" Or
                        c = "tempid" Or
                        c = "rowno" Or
                        c = "newplandesigngroupafterpromotion" Or
                        c = "promotedtolevel" Or
                        c = "promotiondate" Or
                        c = "policyno" Or
                        c = "cardno" Then
                    Else
                        tempData.Columns.Remove(c)
                    End If

                Next

                Await ExecuteBulkLoaderAsync(fileName, "tplan_upgrade_temp", tempData)

            End Using


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Public Shared Async Function ValidatePlanUpgradeExisting(ByVal data As DataTable, exData As DataTable, ByVal tempId As String, fileName As String, emailData As DataTable) As Task(Of DataSet)

        Try
            frmMain.ReportStatus("Validating rows..")
            Await InsertTemp(data, fileName)

            Using dSet As New DataSet
                Using exceptionDetails As New DataTable

                    exceptionDetails.Merge(exData)
                    exceptionDetails.Rows.Clear()

                    Using validRows As New DataTable
                        validRows.Merge(data)
                        validRows.Rows.Clear()

                        'depent that will be updated to cancel
                        Dim dependentTable As New DataTable
                        dependentTable.Merge(data)
                        dependentTable.Rows.Clear()

                        Using exceptionRows As New DataTable
                            exceptionRows.Merge(data)
                            exceptionRows.Rows.Clear()


                            ''--- Avalidate Existing 
                            Using getMemberInfo As DataSet = Await ExecuteQueryAsync($"SELECT 
t.UniqueId, 
p.EmployeeEmail, 
p.SupervisorEmail, 
p.EmployeeNo, 
p.FirstName,
p.LastName, 
p.MiddleName,
p.Extension, 
CONCAT(p.LastName,', ',p.FirstName,' ',p.MiddleName) as 'FullName', 
p.Status, 
p.MemberType, 
CASE WHEN pe.EmailNotif is null THEN '' ELSE pe.EmailNotif END as 'EmailNotif', 
CASE WHEN pu.UniqueId is null then '0' ELSE '1' END as 'IsDuplicate', 
TRIM(p.PolicyNo) 'PolicyNo', 
TRIM(p.CardNo) 'CardNo',
(SELECT IF(CancellationDate IS NOT NULL, IF(CancellationDate <> '',TRUE,FALSE), FALSE) FROM tattrition_and_cancelation WHERE TRIM(UniqueId) = TRIM(t.UniqueId) AND TRIM(PolicyNo) = TRIM(t.PolicyNo) AND TRIM(CardNo) = TRIM(t.CardNo)) AS IsCancelled
FROM `tplan_upgrade_temp` t
inner join `tenrollment` p on TRIM(p.UniqueId) = TRIM(t.UniqueId) and TRIM(p.PolicyNo) = TRIM(t.PolicyNo) and TRIM(p.CardNo) = TRIM(t.CardNo)
left join `tplan_upgrade_email_mapping` pe on pe.PlanDesignGroup = (CASE WHEN p.PlanDesignGroup is not null and (t.NewPlanDesignGroupAfterPromotion is null or t.NewPlanDesignGroupAfterPromotion = '') then p.PlanDesignGroup 
WHEN p.PlanDesignGroup is null and t.NewPlanDesignGroupAfterPromotion is not null then t.NewPlanDesignGroupAfterPromotion 
WHEN p.PlanDesignGroup is not null and t.NewPlanDesignGroupAfterPromotion is not null then t.NewPlanDesignGroupAfterPromotion ELSE 'na' END ) 
left join tplan_upgrade pu on TRIM(pu.UniqueId) = TRIM(t.UniqueId) and TRIM(pu.PromotedToLevel) = TRIM(t.PromotedToLevel) and TRIM(pu.PromotionDate) = TRIM(t.PromotionDate) and TRIM(pu.PolicyNo) = TRIM(t.PolicyNo) and TRIM(pu.CardNo) = TRIM(t.CardNo) where TRIM(p.Status) = 'Active' and  TRIM(t.TempId) = '{tempId}';")

                                For Each dd As DataRow In data.Rows

                                    If DBValidations(exceptionDetails, getMemberInfo.Tables(0), dd) Then

                                        Dim rowExisting = getMemberInfo.Tables(0).AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = dd("UniqueId").ToString.Trim And
                                             x("PolicyNo") = dd("PolicyNo").ToString.Trim And x("CardNo").ToString.Trim = dd("CardNo").ToString.Trim).FirstOrDefault

                                        If Not rowExisting Is Nothing Then

                                            validRows.Rows.Add(dd.ItemArray)

                                            If Not String.IsNullOrEmpty(dd("CancellationDate").ToString) Then
                                                dd("MemberType") = rowExisting("MemberType").ToString.Trim

                                                dependentTable.Rows.Add(dd.ItemArray)

                                            End If

                                            ''------- Create email
                                            Dim emailRow As New List(Of String)
                                            If rowExisting("MemberType").ToString.Trim = "Principal" Then
                                                'Dim body As String = CreatePlanUpgradeEmailBody(dd, rowExisting("EmailNotif"))

                                                'emailRow.Add(rowExisting("EmployeeEmail").ToString.Param)
                                                'emailRow.Add(rowExisting("SupervisorEmail").ToString.Param)
                                                'emailRow.Add("HMO Plan Upgrade")
                                                'emailRow.Add(body)
                                                'emailRow.Add(Date.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                                                dd("EmployeeEmail") = rowExisting("EmployeeEmail").ToString
                                                dd("SupervisorEmail") = rowExisting("SupervisorEmail").ToString

                                                emailRow = TemplateService.LoadEmailBody(rowExisting("EmailNotif").ToString, dd)
                                                If emailRow.Count <> 0 Then

                                                    emailRow.Add(rowExisting("UniqueId").ToString)
                                                    emailRow.Add(rowExisting("PolicyNo").ToString)
                                                    emailRow.Add(rowExisting("CardNo").ToString)
                                                    emailData.Rows.Add(emailRow.ToArray)
                                                End If



                                            End If

                                        Else
                                            exceptionRows.Rows.Add(dd.ItemArray)
                                        End If

                                    Else
                                        exceptionRows.Rows.Add(dd.ItemArray)
                                    End If

                                Next


                                dSet.Tables.Add(validRows)
                                dSet.Tables.Add(exceptionDetails)
                                dSet.Tables.Add(exceptionRows)
                                dSet.Tables.Add(dependentTable)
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
            '---- Delete temp data
            ExecuteNonQueryAsync($"delete from tplan_upgrade_temp where TRIM(TempId) = '{tempId}'").Wait()

        End Try

    End Function


    Public Shared Async Function SavePlanUpgrade(data As DataTable, exData As DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)

        Try


            Using emaildata As New DataTable ''Email

                emaildata.Columns.Add("Sender")
                emaildata.Columns.Add("Receiver")
                emaildata.Columns.Add("CC")
                emaildata.Columns.Add("Title")
                emaildata.Columns.Add("Body")
                emaildata.Columns.Add("CreatedDate")
                emaildata.Columns.Add("UniqueId")
                emaildata.Columns.Add("PolicyNo")
                emaildata.Columns.Add("CardNo")

                Using validatedData As DataSet = Await ValidatePlanUpgradeExisting(data, exData, tempId, fileName, emaildata)

                    frmMain.ReportStatus("Saving to data base...")
                    Dim toInsert As Boolean = False

                    validatedData.Tables(0).Columns.Remove("TempId")
                    validatedData.Tables(0).Columns.Remove("RowNo")
                    validatedData.Tables(0).Columns.Remove("EmployeeEmail")
                    validatedData.Tables(0).Columns.Remove("SupervisorEmail")
                    validatedData.Tables(0).Columns.Remove("MemberType")

                    Dim valid = validatedData.Tables(0).Rows.Count
                    Dim invalid = validatedData.Tables(1).Rows.Count

                    If valid >= 1 And invalid >= 1 Then

                        If MsgBox($"Your Plan Upgrade template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Plan Upgrade") = MsgBoxResult.Yes Then
                            toInsert = True
                        Else
                            validatedData.Tables(0).Rows.Clear()
                        End If

                    ElseIf valid >= 1 And invalid = 0 Then
                        toInsert = True
                    Else
                        MsgBox($"Your Plan Upgrade template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Plan Upgrade")

                    End If


                    If toInsert Then
                        frmMain.ReportStatus($"Saving to database...")
                        Await ExecuteBulkLoaderAsync(fileName, "tplan_upgrade", validatedData.Tables(0))

                        '' --- send Email
                        If emaildata.Rows.Count <> 0 Then
                            ExecuteBulkLoaderAsync("emaildata", "temailqueues", emaildata).Wait()
                        End If


                        'Await UpdatePlaUpgradeStatus(validatedData.Tables(3))
                        Await AddUpdateAmountTask(validatedData.Tables(0), fileName, False)


                        MsgBox($"Your Plan Upgrade Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} valid rows{vbNewLine}{invalid} invalid rows. Please refer to the Exception tab.", vbInformation, "Save Plan Upgrade")

                    End If


                    'Audit Trail
                    Await LoggerService.AuditTrailLogs(fileName)

                    RemoveGeneratedColumns(validatedData.Tables(2), True)

                    Return validatedData

                End Using

            End Using
            '' -- validate existing and create UniqueId

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    'Public Shared Async Function UpdatePlaUpgradeStatus(data As DataTable) As Task
    '    Try
    '        Dim sb As New StringBuilder

    '        For Each dd In data.Rows
    '            If Not String.IsNullOrEmpty(dd("CancellationDate").ToString) Then
    '                sb.AppendLine($"UPDATE tenrollment SET 
    '                    status = 'Cancelled', 
    '                    DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
    '                    ModifiedBy = '{frmLogin.LoginInfo.EmpName}'
    '                    WHERE TRIM(UniqueId) = '{dd("UniqueID").ToString.Trim}'
    '                    AND TRIM(PolicyNo) = '{dd("PolicyNo").ToString.Trim}' 
    '                    AND TRIM(MemberType) = 'Dependent'
    '                    AND `Status` = 'Active'
    '                    AND TRIM(CardNo) = '{dd("CardNo").ToString.Trim}';")
    '            End If
    '        Next

    '        Await ExecuteNonQueryAsync($"{sb.ToString()}")
    '        sb.Clear()
    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try
    'End Function

#End Region



#Region "Upload"

    Shared Function IsDuplicate(value As String, col As Integer, colName As String, data As DataTable) As Boolean

        Try

            If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).RemoveWhiteSpace.ToLower) = Trim(value.RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Shared Sub AddInvalidRow(exTable As DataTable, row As String, name As String, invalidValue As String, message As String)
        Try
            If _isAmend Then
                message = $"[Plan upgrade] - {message}"
            End If
            exTable.Rows.Add(row, name, invalidValue, message)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Public Shared Sub PlanUpgradeValidateData(row As List(Of String), rowcount As Integer, data As DataTable, dataExeption As DataTable, exceptionRows As DataTable, Optional isAmend As Boolean = False)

        Try
            _isAmend = isAmend
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim columnNames = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList
            Dim hasException As Boolean = False
            Dim rCount = rowcount + 1
            Dim dCount = rowcount - 1

            Dim name As Object = $"{data.Rows(dCount)("LastName")}, {data.Rows(dCount)("FirstName")}" ''$"{row(3)}, {row(4)}"

            For colCount As Int32 = 0 To row.Count - 1
                Dim cellValue As String = data.Rows(dCount)(columnNames(colCount)).ToString() ''row(colCount)
                Dim columnName As String = columnNames(colCount)

                If String.IsNullOrEmpty(cellValue) Or String.IsNullOrWhiteSpace(cellValue) Then
                    If Not isAmend Then
                        If Not columnName = "CancellationDate" And Not columnName = "Extension" And Not columnName = "MiddleName" And Not columnName = "NewPlanDesignGroupAfterPromotion" Then
                            emptyCol.Append($"{columnName},")
                        End If

                    Else
                        If Not columnName = "CancellationDate" And Not columnName = "Extension" And Not columnName = "MiddleName" And Not columnName = "NewPlanDesignGroupAfterPromotion" Then

                            Dim enrollmentColumns = columnNames.Take(98).Skip(90).ToList ''Plan upgrade columns

                            If enrollmentColumns.Where(Function(x) x = columnName).Any Then

                                emptyCol.Append($"{columnName},")
                            End If


                        End If

                    End If

                Else

                    Select Case columnName
                        Case "UniqueId"
                            If Not isAmend Then
                                If IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                                    AddInvalidRow(dataExeption, rCount, name, cellValue.ToString, $"Duplicate {columnName}")
                                    hasException = True
                                End If
                            End If

                        Case "NewMBLAfterPromotion"
                            If IsNumeric(cellValue.ToString.Trim) = False Then
                                AddInvalidRow(dataExeption, rCount, name, cellValue.ToString, $"Invalid {columnName}, must be numeric value")
                                hasException = True
                            End If

                        Case "PromotionDate", "DateEndorsedToMaxicare(Promotion)", "DateReceivedFromMaxicare(Promotion)"
                            If Not IsDate(cellValue.ToString) Then
                                AddInvalidRow(dataExeption, rCount, name, cellValue.ToString, $"Invalid Date {columnName}")
                                hasException = True
                            Else
                                If Not ValidateDateFormat(cellValue.ToString) Then
                                    AddInvalidRow(dataExeption, rCount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                    hasException = True
                                End If
                            End If
                        Case "CancellationDate"
                            If Not IsDate(cellValue.ToString) Then
                                AddInvalidRow(dataExeption, rCount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                    End Select
                End If
            Next

            If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                AddInvalidRow(dataExeption, rCount, name, "'empty value'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
                'dataExeption.Rows.Add(rCount, name, "'empty value'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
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

    Shared Sub RemoveGeneratedColumns(data As DataTable, hasRowNo As Boolean)
        Try

            ''''----Remove exception rows extra columns that does not in the template


            data.Columns.Remove("Action")
            data.Columns.Remove("TempId")

            data.Columns.Remove("UploadedBy")
            data.Columns.Remove("DateReported")

            If Not hasRowNo Then
                data.Columns.Remove("RowNo")
            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Shared Sub BuildRows(data As DataTable, row As List(Of String), rowNo As Integer, ByVal tempId As String)

        Try
            Dim newRow As List(Of String) = New List(Of String)

            'from template


            For Each r In row

                newRow.Add(r.Replace("~", " ").Replace("""", ""))

            Next

            'new columns
            newRow.Add("Plan Upgrade") 'Action
            newRow.Add(frmLogin.LoginInfo.EmpEmail) 'UploadedBy
            newRow.Add(Now.ToString("yyyy-MM-dd HH:mm:ss")) ' DateReported
            newRow.Add(tempId) 'temp id
            newRow.Add(rowNo + 1) 'rowno

            data.Rows.Add(newRow.ToArray)

            Dim val = data.Rows(rowNo - 1)
            data.Rows(rowNo - 1)("PolicyNo") = val("PolicyNo").ToString.Replace("'", "")
            data.Rows(rowNo - 1)("CardNo") = val("CardNo").ToString.Replace("'", "")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Public Shared Function RenameColumns(colName As String) As String
        Try
            Dim newCol As String = String.Empty

            If colName = "CancellationDate" Then
                newCol = "PlanUpgradeCancellationDate"
            Else
                newCol = colName
            End If

            Return newCol
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Shared Function BuildColumns(data As DataTable, row() As String) As Boolean

        Try
            Dim hasExceptionMessage As Boolean

            For Each c As String In row.ToList
                If c = "Exception Message" Then
                    hasExceptionMessage = True
                Else

                    data.Columns.Add(c.RemoveWhiteSpace)
                End If
            Next

            data.Columns.Add("Action")
            data.Columns.Add("UploadedBy")
            data.Columns.Add("DateReported")
            data.Columns.Add("TempId")
            data.Columns.Add("RowNo")
            data.Columns.Add("EmployeeEmail")
            data.Columns.Add("SupervisorEmail")
            data.Columns.Add("MemberType")

            Return hasExceptionMessage
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Function LoadPlanUpgrade(fileName As String, ByVal tempId As String) As DataSet

        Try

            CopyExcelContents(fileName, "Plan_Upgrade")

            Using dataSet = New DataSet

                Using dataTable = New DataTable

                    Using dataTableExceptions = New DataTable

                        Using exceptionRows = New DataTable


                            dataTableExceptions.Columns.Add("Row")
                            dataTableExceptions.Columns.Add("Full Name")
                            dataTableExceptions.Columns.Add("Value")
                            dataTableExceptions.Columns.Add("Message")

                            Dim rows As String() = Clipboard.GetText.Split(vbNewLine)


                            For i As Integer = 0 To rows.Count - 1

                                Try
                                    Dim row = rows(i).Split(vbTab)
                                    Dim hasExceptionMessage As Boolean

                                    If Not rows(i).Trim.ToString = "" Then

                                        If i = 0 Then
                                            hasExceptionMessage = BuildColumns(dataTable, row)

                                            exceptionRows.Merge(dataTable)

                                            RemoveGeneratedColumns(exceptionRows, True)

                                        Else
                                            'Dim rowList = rows(i).Replace(vbLf, " ").Split(vbTab).ToList
                                            Dim xrowList = rows(i).Replace(vbLf, " ").Replace(vbTab, "~")

                                            Dim rowList As List(Of String) = ExtraSpaceRemover.Split(xrowList).ToList

                                            If hasExceptionMessage Then
                                                rowList.RemoveAt(rowList.Count - 1)
                                            End If

                                            BuildRows(dataTable, rowList, i, tempId)

                                            PlanUpgradeValidateData(rowList, i, dataTable, dataTableExceptions, exceptionRows)

                                        End If

                                    End If
                                Catch ex As Exception
                                    RowExceptionLog(ex, i + 1, rows.ToString).Wait()

                                    AddInvalidRow(dataTableExceptions, i + 1, "---", "---", "Invalid Row")
                                    Continue For
                                End Try
                                frmMain.ReportStatus($"Validating rows... {dataTable.Rows.Count}/{rows.Count - 2 }")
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

#End Region

End Class
