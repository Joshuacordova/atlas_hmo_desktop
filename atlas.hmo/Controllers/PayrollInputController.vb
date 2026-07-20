Imports System.Runtime.ExceptionServices
Imports System.Text
Imports System.Windows
Imports atlas.hmo.DataService
Imports atlas.hmo.UtilityService

Public Class PayrollInputController

    Public Shared _isAmend As Boolean = False
    Public Shared IsExits As Boolean
    Public Shared tempIteration As New List(Of Integer) From {1, 2, 3, 4, 5}
    Public Shared Async Function SavePayrollInput(data As DataTable, exData As DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)
        Try
            If bulk Then
                Dim validatedData As DataSet = Await ValidatePayrollInput(data, exData, fileName, tempId)

                validatedData.Tables(0).Columns.Remove("FullName")
                validatedData.Tables(0).Columns.Remove("AmountForDeduction")

                validatedData.Tables(0).Columns.Remove("EmployeeEmail")
                validatedData.Tables(0).Columns.Remove("RegDate")
                validatedData.Tables(0).Columns.Remove("MemberType")
                validatedData.Tables(0).Columns.Remove("SupervisorEmail")
                'validatedData.Tables(0).Columns.Remove("ScheduledDate")
                validatedData.Tables(0).Columns.Remove("TempID")
                validatedData.Tables(0).Columns.Remove("RowNo")
                validatedData.Tables(0).Columns.Remove("CurAction")

                Dim toInsertAndUpdate As Boolean = False
                Dim valid = validatedData.Tables(0).Rows.Count
                Dim invalid = validatedData.Tables(1).Rows.Count

                Dim forInsert = From dd In validatedData.Tables(0).AsEnumerable
                                Where dd.Field(Of String)("ForUpdate") = "0"
                                Select dd

                Dim forUpdate = From dd In validatedData.Tables(0).AsEnumerable
                                Where dd.Field(Of String)("ForUpdate") = "1"

                If valid >= 1 And invalid >= 1 Then
                    If MsgBox($"Your Payroll Input template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Payroll Input") = MsgBoxResult.Yes Then
                        If forInsert.Any Then
                            frmMain.ReportStatus($"Saving to database...")
                            Await ExecuteBulkLoaderAsync(fileName, "tpayroll_input", forInsert.CopyToDataTable)
                        End If

                        'Update Data
                        If forUpdate.Any Then
                            Await UpdatePayrollInputInfo(forUpdate.CopyToDataTable)
                        End If

                        toInsertAndUpdate = True
                    Else
                        validatedData.Tables(0).Rows.Clear()
                    End If

                ElseIf valid >= 1 And invalid = 0 Then

                    If forInsert.Any Then
                        frmMain.ReportStatus($"Saving to database...")
                        Await ExecuteBulkLoaderAsync(fileName, "tpayroll_input", forInsert.CopyToDataTable)
                    End If

                    'Update Data
                    If forUpdate.Any Then
                        Await UpdatePayrollInputInfo(forUpdate.CopyToDataTable)
                    End If

                    toInsertAndUpdate = True
                Else

                    MsgBox($"Your Payroll Input template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Payroll Input")
                End If

                If toInsertAndUpdate = True Then
                    'ComputeBalanceAmount(validatedData.Tables(0))
                    'Await InsertEmail(validatedData.Tables(3))

                    Await AddUpdateAmountTask(validatedData.Tables(0), fileName, False)

                    MsgBox($"Your Payroll Input Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} valid Inital,Refund,Reinstructure{vbNewLine}{invalid} invalid rows. Please refer to the Exception tab.{vbNewLine}{vbNewLine}The Amount calculation is currently running in background, we will send an email notification once finish.", vbInformation, "Save Enrollment")

                End If

                validatedData.Tables(0).Columns.Remove("ForUpdate")
                validatedData.Tables(0).Columns.Remove("IsSchedEmail")
                validatedData.Tables(0).Columns.Remove("SubAction")
                validatedData.Tables(2).Columns.Remove("IsFromAmendment")

                RemoveGeneratedColumns(validatedData.Tables(0))
                RemoveGeneratedExceptionColumns(validatedData.Tables(3))

                'Audit trail 
                Await LoggerService.AuditTrailLogs(fileName)
                Return validatedData
            Else
                SaveManualPayrollInput(data)
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try

        Return Nothing
    End Function

    Public Shared Async Function UpdatePayrollInputInfo(dr As DataTable) As Task

        Try
            Dim sb, query As New StringBuilder

            For Each dd As DataRow In dr.Rows
                If dd("Action").ToString.Trim.Contains("Initial") Then
                    sb.Append($"MiddleName = '{dd("MiddleName")}',")
                    sb.Append($"Extension = '{dd("Extension")}',")
                    sb.Append($"MaxicarePlanDescription = '{dd("MaxicarePlanDescription")}',")
                    sb.Append($"EECPSharing = '{dd("EECPSharing")}',")
                    sb.Append($"AnnualPremium = '{dd("AnnualPremium")}',")
                    sb.Append($"PercentageSharingEmployeepaidbeforepromotion = '{dd("PercentageSharingEmployeepaidbeforepromotion")}',")
                    sb.Append($"MonthlyPremiumbeforepromotion = '{dd("MonthlyPremiumbeforepromotion")}',")
                    sb.Append($"Paycodebeforepromotion = '{dd("Paycodebeforepromotion")}',")
                    sb.Append($"EarningsIDbeforePromotion = '{dd("EarningsIDbeforePromotion")}',")
                    sb.Append($"Terms = '{dd("Terms")}',")
                    sb.Append($"StartDatebeforepromotion = '{dd("StartDatebeforepromotion")}',")
                    sb.Append($"EndDatebeforepromotion = '{dd("EndDatebeforepromotion")}',")
                End If

                If Not String.IsNullOrEmpty(dd("PayrollInputPlanDesignGroup").ToString) Then
                    sb.Append($"PayrollInputPlanDesignGroup = '{dd("PayrollInputPlanDesignGroup").ToString.Trim}',")
                End If

                'For promotion
                If Not String.IsNullOrEmpty(dd("ANNUALPREMIUMafterpromotion").ToString.Trim) Then
                    sb.Append($"ANNUALPREMIUMafterpromotion = '{dd("ANNUALPREMIUMafterpromotion")}',")
                End If

                If Not String.IsNullOrEmpty(dd("Percentagesharingafterpromotion").ToString.Trim) Then
                    sb.Append($"Percentagesharingafterpromotion = '{dd("Percentagesharingafterpromotion")}',")
                End If

                If Not String.IsNullOrEmpty(dd("MONTHLYPREMIUMafterpromotion").ToString.Trim) Then
                    sb.Append($"MONTHLYPREMIUMafterpromotion = '{dd("MONTHLYPREMIUMafterpromotion")}',")
                End If

                If Not String.IsNullOrEmpty(dd("EarningsIDafterPromotion").ToString.Trim) Then
                    sb.Append($"EarningsIDafterPromotion = '{dd("EarningsIDafterPromotion")}',")
                End If

                If Not String.IsNullOrEmpty(dd("StopDeductionInstruction").ToString.Trim) Then
                    sb.Append($"StopDeductionInstruction = '{dd("StopDeductionInstruction")}',")
                End If

                If dd("Action").ToString.Trim.Contains("Refund") Then
                    If Not String.IsNullOrEmpty(dd("Refundpaycode1").ToString) And Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID1").ToString) And Not String.IsNullOrEmpty(dd("RefundAmount1").ToString) And Not String.IsNullOrEmpty(dd("RefundPayoutDate1").ToString) Then
                        sb.Append($"Refundpaycode1 = '{dd("Refundpaycode1")}',")
                        sb.Append($"RefundinstructionEarningsID1 = '{dd("RefundinstructionEarningsID1")}',")
                        sb.Append($"RefundAmount1 = '{dd("RefundAmount1")}',")
                        sb.Append($"RefundPayoutDate1 = '{dd("RefundPayoutDate1")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Refundpaycode2").ToString) And Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID2").ToString) And Not String.IsNullOrEmpty(dd("RefundAmount2").ToString) And Not String.IsNullOrEmpty(dd("RefundPayoutDate2").ToString) Then
                        sb.Append($"Refundpaycode2 = '{dd("Refundpaycode2")}',")
                        sb.Append($"RefundinstructionEarningsID2 = '{dd("RefundinstructionEarningsID2")}',")
                        sb.Append($"RefundAmount2 = '{dd("RefundAmount2")}',")
                        sb.Append($"RefundPayoutDate2 = '{dd("RefundPayoutDate2")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Refundpaycode3").ToString) And Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID3").ToString) And Not String.IsNullOrEmpty(dd("RefundAmount3").ToString) And Not String.IsNullOrEmpty(dd("RefundPayoutDate3").ToString) Then
                        sb.Append($"Refundpaycode3 = '{dd("Refundpaycode3")}',")
                        sb.Append($"RefundinstructionEarningsID3 = '{dd("RefundinstructionEarningsID3")}',")
                        sb.Append($"RefundAmount3 = '{dd("RefundAmount3")}',")
                        sb.Append($"RefundPayoutDate3 = '{dd("RefundPayoutDate3")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Refundpaycode4").ToString) And Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID4").ToString) And Not String.IsNullOrEmpty(dd("RefundAmount4").ToString) And Not String.IsNullOrEmpty(dd("RefundPayoutDate4").ToString) Then
                        sb.Append($"Refundpaycode4 = '{dd("Refundpaycode4")}',")
                        sb.Append($"RefundinstructionEarningsID4 = '{dd("RefundinstructionEarningsID4")}',")
                        sb.Append($"RefundAmount4 = '{dd("RefundAmount4")}',")
                        sb.Append($"RefundPayoutDate4 = '{dd("RefundPayoutDate4")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Refundpaycode5").ToString) And Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID5").ToString) And Not String.IsNullOrEmpty(dd("RefundAmount5").ToString) And Not String.IsNullOrEmpty(dd("RefundPayoutDate5").ToString) Then
                        sb.Append($"Refundpaycode5 = '{dd("Refundpaycode5")}',")
                        sb.Append($"RefundinstructionEarningsID5 = '{dd("RefundinstructionEarningsID5")}',")
                        sb.Append($"RefundAmount5 = '{dd("RefundAmount5")}',")
                        sb.Append($"RefundPayoutDate5 = '{dd("RefundPayoutDate5")}',")
                    End If
                End If

                If dd("Action").ToString.Trim.Contains("Reinstructure") Then
                    If Not String.IsNullOrEmpty(dd("Reinstructionpaycode1").ToString) And Not String.IsNullOrEmpty(dd("ReintsructionID1").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamount1").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout1").ToString) And
               Not String.IsNullOrEmpty(dd("TermsforReinstruction1").ToString.Trim) And Not String.IsNullOrEmpty(dd("StartdateforReinstruction1").ToString.Trim) And Not String.IsNullOrEmpty(dd("EnddateforReinstruction1").ToString.Trim) Then
                        sb.Append($"Reinstructionpaycode1 = '{dd("Reinstructionpaycode1")}',")
                        sb.Append($"ReintsructionID1 = '{dd("ReintsructionID1")}',")
                        sb.Append($"Reintsructedamount1 = '{dd("Reintsructedamount1")}',")
                        sb.Append($"Reintsructedamountperpayout1 = '{dd("Reintsructedamountperpayout1")}',")
                        sb.Append($"TermsforReinstruction1 = '{dd("TermsforReinstruction1")}',")
                        sb.Append($"StartdateforReinstruction1 = '{dd("StartdateforReinstruction1")}',")
                        sb.Append($"EnddateforReinstruction1 = '{dd("EnddateforReinstruction1")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Reinstructionpaycode2").ToString) And Not String.IsNullOrEmpty(dd("ReintsructionID2").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamount2").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout2").ToString) And
                Not String.IsNullOrEmpty(dd("TermsForReinstruction2").ToString.Trim) And Not String.IsNullOrEmpty(dd("StartdateforReinstruction2").ToString.Trim) And Not String.IsNullOrEmpty(dd("EnddateforReinstruction2").ToString.Trim) Then
                        sb.Append($"Reinstructionpaycode2 = '{dd("Reinstructionpaycode2")}',")
                        sb.Append($"ReintsructionID2 = '{dd("ReintsructionID2")}',")
                        sb.Append($"Reintsructedamount2 = '{dd("Reintsructedamount2")}',")
                        sb.Append($"Reintsructedamountperpayout2 = '{dd("Reintsructedamountperpayout2")}',")
                        sb.Append($"TermsForReinstruction2 = '{dd("TermsForReinstruction2")}',")
                        sb.Append($"StartdateforReinstruction2 = '{dd("StartdateforReinstruction2")}',")
                        sb.Append($"EnddateforReinstruction2 = '{dd("EnddateforReinstruction2")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Reinstructionpaycode3").ToString) And Not String.IsNullOrEmpty(dd("ReintsructionID3").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamount3").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout3").ToString) And
                Not String.IsNullOrEmpty(dd("TermsForReinstruction3").ToString.Trim) And Not String.IsNullOrEmpty(dd("StartdateforReinstruction3").ToString.Trim) And Not String.IsNullOrEmpty(dd("EnddateforReinstruction3").ToString.Trim) Then
                        sb.Append($"Reinstructionpaycode3 = '{dd("Reinstructionpaycode3")}',")
                        sb.Append($"ReintsructionID3 = '{dd("ReintsructionID3")}',")
                        sb.Append($"Reintsructedamount3 = '{dd("Reintsructedamount3")}',")
                        sb.Append($"Reintsructedamountperpayout3 = '{dd("Reintsructedamountperpayout3")}',")
                        sb.Append($"TermsForReinstruction3 = '{dd("TermsForReinstruction3")}',")
                        sb.Append($"StartdateforReinstruction3 = '{dd("StartdateforReinstruction3")}',")
                        sb.Append($"EnddateforReinstruction3 = '{dd("EnddateforReinstruction3")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Reinstructionpaycode4").ToString) And Not String.IsNullOrEmpty(dd("ReintsructionID4").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamount4").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout4").ToString) And
                Not String.IsNullOrEmpty(dd("TermsForReinstruction4").ToString.Trim) And Not String.IsNullOrEmpty(dd("StartdateforReinstruction4").ToString.Trim) And Not String.IsNullOrEmpty(dd("EnddateforReinstruction4").ToString.Trim) Then
                        sb.Append($"Reinstructionpaycode4 = '{dd("Reinstructionpaycode4")}',")
                        sb.Append($"ReintsructionID4 = '{dd("ReintsructionID4")}',")
                        sb.Append($"Reintsructedamount4 = '{dd("Reintsructedamount4")}',")
                        sb.Append($"Reintsructedamountperpayout4 = '{dd("Reintsructedamountperpayout4")}',")
                        sb.Append($"TermsForReinstruction4 = '{dd("TermsForReinstruction4")}',")
                        sb.Append($"StartdateforReinstruction4 = '{dd("StartdateforReinstruction4")}',")
                        sb.Append($"EnddateforReinstruction4 = '{dd("EnddateforReinstruction4")}',")
                    End If

                    If Not String.IsNullOrEmpty(dd("Reinstructionpaycode5").ToString) And Not String.IsNullOrEmpty(dd("ReintsructionID5").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamount5").ToString) And Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout5").ToString) And
                Not String.IsNullOrEmpty(dd("TermsForReinstruction5").ToString.Trim) And Not String.IsNullOrEmpty(dd("StartdateforReinstruction5").ToString.Trim) And Not String.IsNullOrEmpty(dd("EnddateforReinstruction5").ToString.Trim) Then
                        sb.Append($"Reinstructionpaycode5 = '{dd("Reinstructionpaycode5")}',")
                        sb.Append($"ReintsructionID5 = '{dd("ReintsructionID5")}',")
                        sb.Append($"Reintsructedamount5 = '{dd("Reintsructedamount5")}',")
                        sb.Append($"Reintsructedamountperpayout5 = '{dd("Reintsructedamountperpayout5")}',")
                        sb.Append($"TermsForReinstruction5 = '{dd("TermsForReinstruction5")}',")
                        sb.Append($"StartdateforReinstruction5 = '{dd("StartdateforReinstruction5")}',")
                        sb.Append($"EnddateforReinstruction5 = '{dd("EnddateforReinstruction5")}',")
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("Remarksforoffboardingcancellation").ToString) Then
                    sb.Append($"Remarksforoffboardingcancellation = '{dd("Remarksforoffboardingcancellation")}',")
                End If

                If Not String.IsNullOrEmpty(dd("Remarksfordeduction").ToString) Then
                    sb.Append($"Remarksfordeduction = '{dd("Remarksfordeduction")}',")
                End If

                If Not String.IsNullOrEmpty(dd("CardNo").ToString.Trim) Then
                    sb.Append($"CardNo = '{dd("CardNo").ToString.Trim}',")
                End If

                sb.Append($"ForUpdate = '{dd("ForUpdate").ToString.Trim}',")
                sb.Append($"IsSchedEmail = '{dd("IsSchedEmail").ToString.Trim}',")
                sb.Append($"SubAction = '{dd("SubAction").ToString.Trim}',")
                sb.Append($"IsFromAmendment = 0,")
                sb.Append($"DateModified = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}',")
                sb.Append($"ModifiedBy = '{frmLogin.LoginInfo.EmpName}'")

                'update query
                query.AppendLine($"UPDATE tpayroll_input SET {sb.ToString()} WHERE TRIM(UniqueID) = '{dd("UniqueID").ToString.Trim}' 
AND TRIM(PolicyNo) = '{dd("PolicyNo").ToString.Trim}' 
AND IF(TRIM(CardNo) IS NOT NULL, TRIM(CardNo) = '{dd("CardNo").ToString.Trim}', TRIM(CardNo) IS NULL);")
                sb.Clear()

            Next

            Await ExecuteNonQueryAsync($"{query.ToString()}")

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Function

    Shared Async Function InsertTemp(data As DataTable, fileName As String, isAmend As Boolean) As Task
        Try
            '' ---- insert temp data for validation
            Using tempData As New DataTable
                tempData.Merge(data)

                Dim columns = tempData.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName.ToLower()).ToList()

                If isAmend Then

                    For Each c As String In columns

                        If c = "uniqueid" Or
                        c = "policyno" Or
                        c = "cardno" Or
                        c = "employeeno" Or
                        c = "lastname" Or
                        c = "firstname" Or
                        c = "middlename" Or
                        c = "payrollinputaction" Or
                        c = "tempid" Or
                        c = "rowno" Or
                        c = "annualpremium" Or
                        c = "startdatebeforepromotion" Or
                        c = "refundpayoutdate1" Or c = "refundpayoutdate2" Or c = "refundpayoutdate3" Or c = "refundpayoutdate4" Or c = "refundpayoutdate5" Or
                        c = "startdateforreinstruction1" Or c = "startdateforreinstruction2" Or c = "startdateforreinstruction3" Or c = "startdateforreinstruction4" Or
                        c = "startdateforreinstruction5" Or c = "isfromamendment" Then

                        Else
                            tempData.Columns.Remove(c)
                        End If
                    Next

                    tempData.Columns("PayrollInputAction").ColumnName = "Action"
                    tempData.AcceptChanges()

                Else

                    For Each c As String In columns

                        If c = "uniqueid" Or
                        c = "policyno" Or
                        c = "cardno" Or
                        c = "employeeno" Or
                        c = "lastname" Or
                        c = "firstname" Or
                        c = "middlename" Or
                        c = "action" Or
                        c = "tempid" Or
                        c = "rowno" Or
                        c = "annualpremium" Or
                        c = "startdatebeforepromotion" Or
                        c = "refundpayoutdate1" Or c = "refundpayoutdate2" Or c = "refundpayoutdate3" Or c = "refundpayoutdate4" Or c = "refundpayoutdate5" Or
                        c = "startdateforreinstruction1" Or c = "startdateforreinstruction2" Or c = "startdateforreinstruction3" Or c = "startdateforreinstruction4" Or
                        c = "startdateforreinstruction5" Or c = "isfromamendment" Then

                        Else
                            tempData.Columns.Remove(c)
                        End If
                    Next

                End If

                Await ExecuteBulkLoaderAsync(fileName, "tpayroll_input_temp", tempData)

            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Private Shared Sub AddRowNoCol(data As DataTable)
        Try
            If Not data.Columns().Contains("RowNo") Then
                data.Columns.Add("RowNo")
                Dim rowIndex = 1
                For Each dd As DataRow In data.Rows
                    rowIndex += 1
                    dd("RowNo") = rowIndex
                Next
            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Public Shared Async Function ValidatePayrollInput(data As DataTable, exData As DataTable, fileName As String, ByVal tempId As String, Optional isAmend As Boolean = False) As Task(Of DataSet)
        Try
            _isAmend = isAmend
            Dim whereStatus As String = ""
            If Not isAmend Then
                whereStatus = "TRIM(e.Status) = 'Active' and"
            End If

            If isAmend Then
                'Dim colRow As Integer = 0
                AddRowNoCol(data)
            End If



            Await InsertTemp(data, fileName, isAmend)

            Using dSet As New DataSet
                Using exDataNew As New DataTable
                    exDataNew.Merge(exData)
                    exDataNew.Rows.Clear()

                    Using toSave As New DataTable
                        AddGeneratedColumns(data, isAmend)

                        toSave.Merge(data)
                        toSave.Rows.Clear()

                        'emails requirements
                        'Dim eTable As New DataTable
                        'eTable.Merge(data)
                        'eTable.Rows.Clear()

                        Dim exceptionRow As New DataTable
                        exceptionRow.Merge(data)
                        exceptionRow.Clear()

                        Using notToSave As New DataTable
                            notToSave.Merge(data)

                            RemoveGeneTemplateColumns(notToSave, isAmend)

                            'get all in data temporary table
                            'implented as of 01/24/2024
                            Dim payrollInputTemp = Await ExecuteQueryAsync($"SELECT * FROM tpayroll_input_temp WHERE TRIM(TempId) = TRIM('{tempId}')")
                            Return Await DbValidateTempTableByPartition(payrollInputTemp, data, dSet, toSave, exDataNew, notToSave, exceptionRow, isAmend)

                            '-joshua cordova
                            'old logic is not partition by batch 100
                            '01/24/2024
#Region "old logic for validation"
                            'Using getExisting As DataSet = Await ExecuteQueryAsync($"SELECT
                            '	pt.UniqueID,
                            '	pt.PolicyNo,
                            '	e.CardNo,
                            '    pt.EmployeeNo,
                            '	pt.LastName,
                            '	pt.FirstName,
                            '	pt.MiddleName,
                            '    e.`Status`,
                            '	IF(TRIM(pt.UniqueID) = TRIM(e.UniqueId) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND TRIM(e.LastName) = TRIM(pt.LastName) AND TRIM(e.FirstName) = TRIM(pt.FirstName), 1, 0) AS 'hasdetails',
                            '	e.EmployeeEmail,
                            '	e.SupervisorEmail,
                            '	e.RegDate,
                            '	IF(TRIM(p.UniqueID) = TRIM(pt.UniqueID) AND TRIM(p.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(p.CardNo) = TRIM(pt.CardNo), 1, 0) AS 'isexists',
                            '	IF(TRIM(e.UniqueId) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo), 1, 0) AS 'isenrolled',
                            '	e.MemberType,
                            '	pt.Action,
                            '	p.Action AS 'CurAction',
                            '    IF(p.isfromamendment = 0,0,1) AS 'isfromamendment',
                            '	(SELECT COUNT(*) FROM tenrollment WHERE TRIM(EmployeeNo) =  TRIM(pt.EmployeeNo) AND MemberType = 'Principal' AND TRIM(LOWER(`Status`)) = 'active') AS 'IsPrincipalActive',
                            '	(SELECT `Status` FROM tenrollment WHERE TRIM(EmployeeNo) =  TRIM(pt.EmployeeNo) AND MemberType = 'Principal' ORDER BY ID DESC LIMIT 1) AS 'PrincipalStatus',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.Startdatebeforepromotion,'%m/%d/%Y') = 1), 1, 0) AS 'StartDatebeforepromotion',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.RefundPayoutDate1,'%m/%d/%Y') = 1), 1, 0) AS 'RefundPayoutDate1',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.RefundPayoutDate2,'%m/%d/%Y') = 1), 1, 0) AS 'RefundPayoutDate2',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.RefundPayoutDate3,'%m/%d/%Y') = 1), 1, 0) AS 'RefundPayoutDate3',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.RefundPayoutDate4,'%m/%d/%Y') = 1), 1, 0) AS 'RefundPayoutDate4',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.RefundPayoutDate5,'%m/%d/%Y') = 1), 1, 0) AS 'RefundPayoutDate5',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.StartdateforReinstruction1,'%m/%d/%Y') = 1), 1, 0) AS 'StartdateforReinstruction1',		
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.StartdateforReinstruction2,'%m/%d/%Y') = 1), 1, 0) AS 'StartdateforReinstruction2',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.StartdateforReinstruction3,'%m/%d/%Y') = 1), 1, 0) AS 'StartdateforReinstruction3',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.StartdateforReinstruction4,'%m/%d/%Y') = 1), 1, 0) AS 'StartdateforReinstruction4',		
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND (SELECT COUNT(*) FROM tpayout_maintenance WHERE str_to_date(Payout, '%m/%d/%Y') = STR_TO_DATE(pt.StartdateforReinstruction5,'%m/%d/%Y') = 1), 1, 0) AS 'StartdateforReinstruction5',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.MaxicarePlanDescription <> '' AND p.EECPSharing <> '' AND p.AnnualPremium <> '' AND p.MonthlyPremiumbeforepromotion <> '' AND p.EarningsIDbeforePromotion <> '' AND p.Terms <> '' AND p.StartDatebeforepromotion <> '' AND p.EndDatebeforepromotion <> '',1,0) AS 'Initial',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.RefundinstructionEarningsID1 <> '' AND p.RefundAmount1 <> '' AND p.RefundPayoutDate1 <> '', 1, 0) AS 'Refund1',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.RefundinstructionEarningsID2 <> '' AND p.RefundAmount2 <> '' AND p.RefundPayoutDate2 <> '', 1, 0) AS 'Refund2',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.RefundinstructionEarningsID3 <> '' AND p.RefundAmount3 <> '' AND p.RefundPayoutDate3 <> '', 1, 0) AS 'Refund3',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.RefundinstructionEarningsID4 <> '' AND p.RefundAmount4 <> '' AND p.RefundPayoutDate4 <> '', 1, 0) AS 'Refund4',
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.RefundinstructionEarningsID5 <> '' AND p.RefundAmount5 <> '' AND p.RefundPayoutDate5 <> '', 1, 0) AS 'Refund5',
                            '	IF(TRIM(p.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.ReintsructionID1 <> '' AND p.Reintsructedamount1 <> '' AND p.Reintsructedamountperpayout1 <> '' AND p.TermsForReinstruction1 <> '' AND p.StartdateforReinstruction1 <> '' AND p.EnddateforReinstruction1 <> '', 1, 0) AS 'Reinstructure1',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.ReintsructionID2 <> '' AND p.Reintsructedamount2 <> '' AND p.Reintsructedamountperpayout2 <> '' AND p.TermsForReinstruction2 <> '' AND p.StartdateforReinstruction2 <> '' AND p.EnddateforReinstruction2 <> '', 1, 0) AS 'Reinstructure2',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.ReintsructionID3 <> '' AND p.Reintsructedamount3 <> '' AND p.Reintsructedamountperpayout3 <> '' AND p.TermsForReinstruction3 <> '' AND p.StartdateforReinstruction3 <> '' AND p.EnddateforReinstruction3 <> '', 1, 0) AS 'Reinstructure3',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.ReintsructionID4 <> '' AND p.Reintsructedamount4 <> '' AND p.Reintsructedamountperpayout4 <> '' AND p.TermsForReinstruction4 <> '' AND p.StartdateforReinstruction4 <> '' AND p.EnddateforReinstruction4 <> '', 1, 0) AS 'Reinstructure4',	
                            '	IF(TRIM(e.UniqueID) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo) AND p.ReintsructionID5 <> '' AND p.Reintsructedamount5 <> '' AND p.Reintsructedamountperpayout5 <> '' AND p.TermsForReinstruction5 <> '' AND p.StartdateforReinstruction5 <> '' AND p.EnddateforReinstruction5 <> '', 1, 0) AS 'Reinstructure5'
                            'FROM
                            '	tpayroll_input_temp pt
                            '	LEFT JOIN tenrollment e ON TRIM( e.UniqueId ) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) 
                            '	AND IF(TRIM(pt.CardNo) IS NOT NULL, TRIM(e.CardNo) = TRIM(pt.CardNo), TRIM(pt.CardNo) IS NULL)
                            '	LEFT JOIN tpayroll_input p ON TRIM(p.UniqueID) = TRIM(pt.UniqueID) AND TRIM(p.PolicyNo) = TRIM(pt.PolicyNo)  
                            '	AND IF(TRIM(p.CardNo) IS NOT NULL, TRIM(p.CardNo) = TRIM(pt.CardNo), p.CardNo IS NULL)
                            '	WHERE TRIM(pt.TempId) = TRIM('{tempId}')")

                            '    For Each dd As DataRow In data.Rows

                            '        If Not isAmend Then
                            '            dd("FullName") = $"{dd("LastName").ToString}, {dd("FirstName").ToString}"

                            '            dd("CreatedDate") = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}"
                            '            dd("CreatedBy") = $"{frmLogin.LoginInfo.EmpName}"

                            '            dd("IsSchedEmail") = "1"
                            '        End If

                            '        dd("SubAction") = dd("Action").ToString.Trim

                            '        If DbValidation(exDataNew, getExisting.Tables(0), dd, dd("RowNo").ToString.Trim, isAmend) Then

                            '            If IsExits = True Then
                            '                dd("ForUpdate") = "1"
                            '            Else
                            '                dd("ForUpdate") = "0"
                            '            End If

                            '            toSave.Rows.Add(dd.ItemArray)

                            '            'If Not isAmend Then
                            '            '    'for Email requirements
                            '            '    eTable.Rows.Add(dd.ItemArray)
                            '            'End If

                            '        Else
                            '            exceptionRow.Rows.Add(dd.ItemArray)
                            '        End If

                            '        If Not isAmend Then
                            '            frmMain.ReportStatus($"Validating rows...{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                            '        Else

                            '            frmMain.ReportStatus($"Validating Payroll Input rows...{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                            '        End If

                            '    Next

                            '    dSet.Tables.Add(toSave)
                            '    dSet.Tables.Add(exDataNew)
                            '    dSet.Tables.Add(notToSave)
                            '    'dSet.Tables.Add(eTable)
                            '    dSet.Tables.Add(exceptionRow)

                            '    getExisting.Tables(0).Dispose() 'Dispose current table data
                            '    Return dSet
                            'End Using
#End Region


                        End Using
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        Finally
            ExecuteNonQueryAsync($"delete from tpayroll_input_temp where TempId = '{tempId}'").Wait()

        End Try
    End Function
    Private Shared Async Function DbValidateTempTableByPartition(payrollInputTemp As DataSet, tempData As DataTable, newDataSet As DataSet, saveToTable As DataTable, exToTable As DataTable,
                                                                 notSaveTable As DataTable, exceprowTable As DataTable, Optional isAmend As Boolean = False) As Task(Of DataSet)
        Try
            'Payout date maintenance
            Dim payoutDateList = Await ExecuteQueryAsync("SELECT STR_TO_DATE(Payout, '%m/%d/%Y') AS 'Payout' FROM tpayout_maintenance")

            'partition to small rows by batch 100
            Dim partitionPayrollInput = payrollInputTemp.Tables(0).AsEnumerable().Partition(100)

            For Each batchItem In partitionPayrollInput

                Dim employeeIDs = batchItem.AsEnumerable().Select(Function(x) $"'{x("EmployeeNo").ToString.Trim}'").ToArray

                'Principal by employeeId
                Dim principalByEmployeeId = Await ExecuteQueryAsync($"SELECT IF(TRIM(LOWER(`Status`)) = 'active', 1, 0) AS 'IsPrincipalActive', `Status`, EmployeeNo FROM tenrollment WHERE MemberType = 'Principal'
AND TRIM(EmployeeNo) IN({String.Join(",", employeeIDs)})")

                Dim concatUIds = batchItem.AsEnumerable().Select(Function(x) $"'{x("UniqueID").ToString.Trim}{x("PolicyNo").ToString().Trim}{x("CardNo").ToString().Trim}'").ToArray

                Using validateFromTempData As DataSet = Await ExecuteQueryAsync($"
SELECT
    DISTINCT
	pt.UniqueID,
	pt.PolicyNo,
	pt.CardNo,
    pt.EmployeeNo,
	pt.LastName,
	pt.FirstName,
	pt.MiddleName,
  e.`Status`,
	IF(TRIM(e.LastName) = TRIM(pt.LastName) AND TRIM(e.FirstName) = TRIM(pt.FirstName), 1, 0) AS 'hasdetails',
	e.EmployeeEmail,
	e.SupervisorEmail,
	e.RegDate,
	IF(TRIM(p.UniqueID) = TRIM(pt.UniqueID) AND TRIM(p.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(p.CardNo) = TRIM(pt.CardNo), 1, 0) AS 'isexists',
	IF(TRIM(e.UniqueId) = TRIM(pt.UniqueID) AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo) AND TRIM(e.CardNo) = TRIM(pt.CardNo), 1, 0) AS 'isenrolled',
	e.MemberType,
	pt.Action,
	p.Action AS 'CurAction',
    IF(p.isfromamendment = 0,0,1) AS 'isfromamendment',
	IF(p.MaxicarePlanDescription <> '' AND p.EECPSharing <> '' AND p.AnnualPremium <> '' AND p.MonthlyPremiumbeforepromotion <> '' AND p.EarningsIDbeforePromotion <> '' AND p.Terms <> '' AND p.StartDatebeforepromotion <> '' AND p.EndDatebeforepromotion <> '',1,0) AS 'Initial',
	IF(p.RefundinstructionEarningsID1 <> '' AND p.RefundAmount1 <> '' AND p.RefundPayoutDate1 <> '', 1, 0) AS 'Refund1',
	IF(p.RefundinstructionEarningsID2 <> '' AND p.RefundAmount2 <> '' AND p.RefundPayoutDate2 <> '', 1, 0) AS 'Refund2',
	IF(p.RefundinstructionEarningsID3 <> '' AND p.RefundAmount3 <> '' AND p.RefundPayoutDate3 <> '', 1, 0) AS 'Refund3',
	IF(p.RefundinstructionEarningsID4 <> '' AND p.RefundAmount4 <> '' AND p.RefundPayoutDate4 <> '', 1, 0) AS 'Refund4',
	IF(p.RefundinstructionEarningsID5 <> '' AND p.RefundAmount5 <> '' AND p.RefundPayoutDate5 <> '', 1, 0) AS 'Refund5',
	IF(p.ReintsructionID1 <> '' AND p.Reintsructedamount1 <> '' AND p.Reintsructedamountperpayout1 <> '' AND p.TermsForReinstruction1 <> '' AND p.StartdateforReinstruction1 <> '' AND p.EnddateforReinstruction1 <> '', 1, 0) AS 'Reinstructure1',	
	IF(p.ReintsructionID2 <> '' AND p.Reintsructedamount2 <> '' AND p.Reintsructedamountperpayout2 <> '' AND p.TermsForReinstruction2 <> '' AND p.StartdateforReinstruction2 <> '' AND p.EnddateforReinstruction2 <> '', 1, 0) AS 'Reinstructure2',	
	IF(p.ReintsructionID3 <> '' AND p.Reintsructedamount3 <> '' AND p.Reintsructedamountperpayout3 <> '' AND p.TermsForReinstruction3 <> '' AND p.StartdateforReinstruction3 <> '' AND p.EnddateforReinstruction3 <> '', 1, 0) AS 'Reinstructure3',	
	IF(p.ReintsructionID4 <> '' AND p.Reintsructedamount4 <> '' AND p.Reintsructedamountperpayout4 <> '' AND p.TermsForReinstruction4 <> '' AND p.StartdateforReinstruction4 <> '' AND p.EnddateforReinstruction4 <> '', 1, 0) AS 'Reinstructure4',	
	IF(p.ReintsructionID5 <> '' AND p.Reintsructedamount5 <> '' AND p.Reintsructedamountperpayout5 <> '' AND p.TermsForReinstruction5 <> '' AND p.StartdateforReinstruction5 <> '' AND p.EnddateforReinstruction5 <> '', 1, 0) AS 'Reinstructure5'
    FROM
	tpayroll_input_temp pt
	LEFT JOIN (
	SELECT en.* FROM tenrollment en
LEFT JOIN tpayroll_input_temp pp ON TRIM(en.UniqueID) = TRIM(pp.UniqueID) AND TRIM(en.PolicyNo) = TRIM(pp.PolicyNo)
AND TRIM(en.CardNo) = IF(TRIM(pp.CardNo) IS NOT NULL, TRIM(pp.CardNo), NULL)
AND TRIM(en.CardNo) = TRIM(pp.CardNo)) e ON TRIM(e.UniqueID) = TRIM(pt.UniqueID) 
AND TRIM(e.PolicyNo) = TRIM(pt.PolicyNo)
AND TRIM(e.CardNo) = IF(TRIM(pt.CardNo) IS NOT NULL, TRIM(pt.CardNo), NULL)
LEFT JOIN tpayroll_input p ON TRIM(p.UniqueID) = TRIM(pt.UniqueID) 
AND TRIM(p.PolicyNo) = TRIM(pt.PolicyNo)  
AND IF(TRIM(p.CardNo) IS NOT NULL, TRIM(p.CardNo) = TRIM(pt.CardNo), p.CardNo IS NULL) 
WHERE TRIM(CONCAT(TRIM(pt.UniqueID), TRIM(pt.PolicyNo), TRIM(pt.CardNo))) IN ({String.Join(",", concatUIds)})") '' TRIM(CONCAT(pt.UniqueID, pt.PolicyNo, pt.CardNo)) BUG --Added TRIM  @Leo 09122024 FIXED

                    For Each tempdr As DataRow In validateFromTempData.Tables(0).Rows
                        'getTempTable.Rows.Add(dr.ItemArray)
                        Dim dDataRow = tempData.AsEnumerable().Where(Function(x) x("UniqueID").ToString.Trim = tempdr("UniqueID").ToString.Trim And
                                                                         x("PolicyNo").ToString.Trim = tempdr("PolicyNo").ToString.Trim And
                                                                         x("CardNo").ToString.Trim = tempdr("CardNo").ToString.Trim).FirstOrDefault()

                        If dDataRow IsNot Nothing Then

                            'If Not isAmend Then
                            'End If

                            If Not isAmend Then
                                dDataRow("FullName") = $"{dDataRow("LastName").ToString}, {dDataRow("FirstName").ToString}"

                                dDataRow("CreatedDate") = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}"
                                dDataRow("CreatedBy") = $"{frmLogin.LoginInfo.EmpName}"

                                dDataRow("IsSchedEmail") = "1"
                            End If

                            dDataRow("SubAction") = dDataRow("Action").ToString.Trim

                            If DbValidateByRow(exToTable, tempdr, payoutDateList.Tables(0), principalByEmployeeId.Tables(0), dDataRow, dDataRow("RowNo"), isAmend) Then
                                If IsExits = True Then
                                    dDataRow("ForUpdate") = "1"
                                Else
                                    dDataRow("ForUpdate") = "0"
                                End If

                                saveToTable.Rows.Add(dDataRow.ItemArray)
                            Else
                                exceprowTable.Rows.Add(dDataRow.ItemArray)
                            End If

                            If Not isAmend Then
                                frmMain.ReportStatus($"Validating rows...{tempData.Rows.IndexOf(dDataRow) + 1}/{tempData.Rows.Count}")
                            Else

                                frmMain.ReportStatus($"Validating Payroll Input rows...{tempData.Rows.IndexOf(dDataRow) + 1}/{tempData.Rows.Count}")
                            End If
                        End If
                    Next
                End Using
            Next


            newDataSet.Tables.Add(saveToTable)
            newDataSet.Tables.Add(exToTable)
            newDataSet.Tables.Add(notSaveTable)
            'dSet.Tables.Add(eTable)
            newDataSet.Tables.Add(exceprowTable)

            payrollInputTemp.Dispose()

            Return newDataSet
        Catch ex As Exception
            Throw
        End Try
    End Function
    Private Shared Function DbValidateByRow(exDataNew As DataTable, tempdr As DataRow, payoutDate As DataTable, principalsEmpId As DataTable, row As DataRow, rowCount As String, Optional isAmend As Boolean = False) As Boolean
        Try
            Dim IsValid As Boolean = True

            If isAmend Then

                If tempdr("IsExists") = "1" Then
                    AddInvalidRow(exDataNew, rowCount, $"{row("LastName").ToString.Trim}, {row("FirstName").ToString.Trim}", row("UniqueID").ToString.Trim, "Existing Unique ID")
                    IsValid = False
                End If
            Else
                If tempdr("IsExists") = "1" Then
                    IsExits = True
                Else
                    IsExits = False
                End If

                'Terminate other condition if the data not found in tenrollment table
                If tempdr("IsEnrolled") = "0" Then
                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Not Enrolled")
                    Return False
                End If

                If tempdr("hasdetails") = "0" Then
                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("FullName").ToString.Trim, "Member details doesn't match in enrollment")
                    Return False
                End If

                'Enchanment request  10292024
                'Joshua

                'Checking if principal is activ before saving to database.
                'Dim payrollInputTemp = getExisting.AsEnumerable.Where(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim).FirstOrDefault

                '
                'Select Case tempdr("Status").ToString.Trim.ToLower
                '    Case "attrited"
                '        AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"The status of dependent is {tempdr("Status").ToString.Trim}")
                '        IsValid = False
                '    Case "inactive"
                '        AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"The status of dependent is {tempdr("Status").ToString.Trim}")
                '        IsValid = False
                'End Select

                'Principal checker
                Dim principalEmployee = principalsEmpId.AsEnumerable().Where(Function(x) x("EmployeeNo").ToString.Trim = tempdr("EmployeeNo").ToString.Trim).AsEnumerable().ToArray()
                'Enchanment request  10292024
                'Joshua
                If Not principalEmployee.Any() Then
                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"No principal is enrolled.")
                    Return False
                End If

                'No Principal found
                'If principalEmployee.Count() <> 0 Then

                '    Dim IsPrincipalActive = principalEmployee.Where(Function(x) x("Status").ToString.Trim.ToLower() = "active").Any()
                '    Dim principalStatus = principalEmployee.AsEnumerable().OrderByDescending(Function(y) y("EmployeeNo").ToString.Trim).Take(1).FirstOrDefault()

                '    If IsPrincipalActive = False And tempdr("MemberType") = "Dependent" And principalStatus("Status").ToString.Trim <> "active" Then
                '        AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"The status of Principal is {principalStatus("Status").ToString.Trim}")
                '        Return False
                '    End If

                'Else
                '    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"No principal is enrolled.")
                '    Return False
                'End If

                ' ----------------------------------------------------------

                'checking if action has already initial action
                If String.IsNullOrEmpty(tempdr("CurAction").ToString.Trim) Then
                    If Not tempdr("Action").ToString.Trim.Contains("Initial") Then
                        AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, $"No Initial found, use Initial before {tempdr("Action").ToString.Trim}.")
                        IsValid = False
                    End If

                ElseIf Not String.IsNullOrEmpty(tempdr("CurAction").ToString.Trim) Then
                    If Not tempdr("CurAction").ToString.Trim.Contains("Initial") Then
                        AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, $"No Initial found, use Initial before {tempdr("Action").ToString.Trim}.")
                        IsValid = False
                    End If
                End If

                'Payout date validation base on action'
                If Not ValidatePayoutDateByRow(exDataNew, payoutDate, rowCount, row) Then
                    IsValid = False
                End If

                If tempdr("IsExists") = "1" And tempdr("IsFromAmendment") = "0" Then

                    'Check Action and Existing Action
                    If ExistingActionByRow(exDataNew, rowCount, row, tempdr) Then
                        'IsValid = False
                        IsExits = True
                    End If

                End If

            End If
            Return IsValid
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
    Private Shared Function ValidatePayoutDateByRow(exDataNew As DataTable, payoutList As DataTable, rowCount As String, row As DataRow) As Boolean
        Try
            Dim isValid = True
            If row("Action").ToString.Trim.Contains("Initial") Then
                If Not String.IsNullOrEmpty(row("Startdatebeforepromotion").ToString.Trim) Then
                    Dim startDateBeforePromotion = payoutList.AsEnumerable().Where(Function(x) Convert.ToDateTime(x("Payout").ToString.Trim).Date = Convert.ToDateTime(row("StartDatebeforepromotion").ToString.Trim).Date).Any()

                    If startDateBeforePromotion = False Then
                        AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("Startdatebeforepromotion").ToString.Trim, "Startdate before promotion value doesn't exists in payout date")
                        isValid = False
                    End If
                End If
            End If

            'need iteration refund
            If row("Action").ToString.Trim.Contains("Refund") Then

                For Each i As Integer In tempIteration
                    If Not String.IsNullOrEmpty(row($"RefundPayoutDate{i}").ToString.Trim) Then
                        Dim refundPayoutDate = payoutList.AsEnumerable().Where(Function(x) Convert.ToDateTime(x("Payout").ToString.Trim).Date = Convert.ToDateTime(row($"RefundPayoutDate{i}").ToString.Trim).Date).Any()
                        If refundPayoutDate = False Then
                            AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row($"RefundPayoutDate{i}").ToString.Trim, $"Refund Payout Date #{i} value doesn't exists in payout date")
                            isValid = False
                        End If
                    End If

                Next
            End If

            If row("Action").ToString.Trim.Contains("Reinstructure") Then

                For Each i As Integer In tempIteration
                    If Not String.IsNullOrEmpty(row($"StartdateforReinstruction{i}").ToString.Trim) Then
                        Dim reinstructurePayoutDate = payoutList.AsEnumerable().Where(Function(x) Convert.ToDateTime(x("Payout").ToString.Trim).Date = Convert.ToDateTime(row($"StartdateforReinstruction{i}").ToString.Trim).Date).Any()
                        If reinstructurePayoutDate = False Then
                            AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row($"StartdateforReinstruction{i}").ToString.Trim, $"Start date for Reinstruction #{i} value doesn't exists in payout date")
                            isValid = False
                        End If
                    End If
                Next
            End If

            Return isValid
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
        Return Nothing
    End Function

    Private Shared Function ExistingActionByRow(exDatanew As DataTable, rowCount As String, dr As DataRow, tempdr As DataRow) As Boolean
        Try
            Dim result As Boolean = False
            If dr("Action").ToString.Trim.Contains("Initial") Then
                'has already initial
                If Not String.IsNullOrEmpty(dr("MaxicarePlanDescription").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("EECPSharing").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("AnnualPremium").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("MonthlyPremiumbeforepromotion").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("EarningsIDbeforePromotion").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("Terms").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("StartDatebeforepromotion").ToString.Trim) And
                    Not String.IsNullOrEmpty(dr("EndDatebeforepromotion").ToString.Trim) Then

                    If tempdr("Initial").ToString.Trim = "1" Then
                        'AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Initial already exists")
                        result = True
                    End If
                End If
            End If

            If dr("Action").ToString.Trim.Contains("Refund") Then
                'Has already Refund 1,2,3,4,5
                For Each i As Integer In tempIteration
                    If Not String.IsNullOrEmpty(dr($"RefundinstructionEarningsID{i}").ToString.Trim) And Not String.IsNullOrEmpty(dr($"RefundAmount{i}").ToString.Trim) And Not String.IsNullOrEmpty(dr($"RefundPayoutDate{i}").ToString.Trim) Then
                        If tempdr($"Refund{i}").ToString.Trim = "1" Then
                            'AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", $"Refund Transaction #{i} alredy exists")
                            result = True
                        End If
                    End If
                Next
            End If

            If dr("Action").ToString.Trim.Contains("Reinstructure") Then
                'Has already Reinstructure 1,2,3,4,5
                For Each i As Integer In tempIteration
                    If Not String.IsNullOrEmpty(dr($"ReintsructionID{i}").ToString.Trim) And Not String.IsNullOrEmpty(dr($"Reintsructedamount{i}").ToString.Trim) And
                        Not String.IsNullOrEmpty(dr($"Reintsructedamountperpayout{i}").ToString.Trim) And
                        Not String.IsNullOrEmpty(dr($"StartdateforReinstruction{i}").ToString.Trim) And
                        Not String.IsNullOrEmpty(dr($"EnddateforReinstruction{i}").ToString.Trim) Then

                        If tempdr($"Reinstructure{i}").ToString.Trim = "1" Then
                            'AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", $"Reinstructure Transaction #{i} already exists")
                            result = True
                        End If
                    End If
                Next
            End If

            Return result
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#Region "Old logic"
    'Private Shared Function DbValidation(exDataNew As DataTable, getExisting As DataTable, row As DataRow, rowCount As String, Optional isAmend As Boolean = False) As Boolean
    '    Try
    '        Dim IsValid As Boolean = True

    '        If isAmend Then

    '            If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("IsExists") = "1") Then
    '                AddInvalidRow(exDataNew, rowCount, $"{row("LastName").ToString.Trim}, {row("FirstName").ToString.Trim}", row("UniqueID").ToString.Trim, "Existing Unique ID")
    '                IsValid = False
    '            End If
    '        Else
    '            If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("IsExists") = "1") Then
    '                IsExits = True
    '            Else
    '                IsExits = False
    '            End If

    '            'Terminate other condition if the data not found in tenrollment table
    '            If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("IsEnrolled") = "0") Then
    '                AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, "Not Enrolled")
    '                Return False
    '            End If

    '            If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("hasdetails") = "0") Then
    '                AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("FullName").ToString.Trim, "Member details doesn't match in enrollment")
    '                Return False
    '            End If

    '            'Checking if principal is activ before saving to database.
    '            Dim payrollInputTemp = getExisting.AsEnumerable.Where(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim).FirstOrDefault
    '            Select Case payrollInputTemp("Status").ToString.Trim.ToLower
    '                Case "attrited"
    '                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"The status of dependent is {payrollInputTemp("Status").ToString.Trim}")
    '                    IsValid = False
    '                Case "inactive"
    '                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"The status of dependent is {payrollInputTemp("Status").ToString.Trim}")
    '                    IsValid = False
    '            End Select

    '            'Principal checker
    '            If payrollInputTemp("IsPrincipalActive") = "0" And payrollInputTemp("MemberType") = "Dependent" Then
    '                If Not String.IsNullOrEmpty(payrollInputTemp("PrincipalStatus").ToString.Trim) Then
    '                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"The status of Principal is {payrollInputTemp("PrincipalStatus").ToString.Trim}")
    '                    IsValid = False

    '                End If
    '            End If

    '            If payrollInputTemp("IsPrincipalActive") = "0" And payrollInputTemp("MemberType") = "Dependent" And String.IsNullOrEmpty(payrollInputTemp("PrincipalStatus").ToString.Trim) Then
    '                AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, "", $"No principal is enrolled.")
    '                IsValid = False
    '            End If
    '            ' ----------------------------------------------------------

    '            'checking if action has already initial action
    '            If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And String.IsNullOrEmpty(x("CurAction").ToString.Trim)) Then
    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And Not x("Action").ToString.Trim.Contains("Initial")) Then
    '                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, $"No Initial found, use Initial before {row("Action").ToString.Trim}.")
    '                    IsValid = False
    '                End If

    '            ElseIf getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And Not String.IsNullOrEmpty(x("CurAction").ToString.Trim)) Then
    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And Not x("CurAction").ToString.Trim.Contains("Initial")) Then
    '                    AddInvalidRow(exDataNew, rowCount, row("FullName").ToString.Trim, row("UniqueID").ToString.Trim, $"No Initial found, use Initial before {row("Action").ToString.Trim}.")
    '                    IsValid = False
    '                End If
    '            End If

    '            'Payout date validation base on action'
    '            If Not ValidatePayoutDate(exDataNew, getExisting, rowCount, row) Then
    '                IsValid = False
    '            End If

    '            If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("IsExists") = "1" And x("IsFromAmendment") = "0") Then

    '                'Check Action and Existing Action
    '                If ExistingAction(exDataNew, rowCount, row, getExisting) Then
    '                    IsValid = False
    '                End If

    '            End If

    '        End If
    '        Return IsValid
    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try
    'End Function

    'Private Shared Function ValidatePayoutDate(exDataNew As DataTable, getExisting As DataTable, rowCount As String, row As DataRow) As Boolean
    '    Try
    '        Dim isValid = True
    '        If row("Action").ToString.Trim.Contains("Initial") Then
    '            If Not String.IsNullOrEmpty(row("Startdatebeforepromotion").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("StartDatebeforepromotion").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("Startdatebeforepromotion").ToString.Trim, "Startdate before promotion value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If
    '        End If

    '        If row("Action").ToString.Trim.Contains("Refund") Then

    '            If Not String.IsNullOrEmpty(row("RefundPayoutDate1").ToString.Trim) Then
    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("RefundPayoutDate1").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("RefundPayoutDate1").ToString.Trim, "Refund Payout Date #1 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("RefundPayoutDate2").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("RefundPayoutDate2").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("RefundPayoutDate2").ToString.Trim, "Refund Payout Date #2 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("RefundPayoutDate3").ToString.Trim) Then
    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("RefundPayoutDate3").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("RefundPayoutDate3").ToString.Trim, "Refund Payout Date #3 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("RefundPayoutDate4").ToString.Trim) Then
    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("RefundPayoutDate4").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("RefundPayoutDate4").ToString.Trim, "Refund Payout Date #4 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("RefundPayoutDate5").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("RefundPayoutDate5").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("RefundPayoutDate5").ToString.Trim, "Refund Payout Date #5 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If
    '        End If

    '        If row("Action").ToString.Trim.Contains("Reinstructure") Then
    '            If Not String.IsNullOrEmpty(row("StartdateforReinstruction1").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("StartdateforReinstruction1").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("StartdateforReinstruction1").ToString.Trim, "Start date for Reinstruction #1 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("StartdateforReinstruction2").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("StartdateforReinstruction2").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("StartdateforReinstruction2").ToString.Trim, "Start date for Reinstruction #2 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("StartdateforReinstruction3").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("StartdateforReinstruction3").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("StartdateforReinstruction3").ToString.Trim, "Start date for Reinstruction #3 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("StartdateforReinstruction4").ToString.Trim) Then
    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("StartdateforReinstruction4").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("StartdateforReinstruction4").ToString.Trim, "Start date for Reinstruction #4 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(row("StartdateforReinstruction5").ToString.Trim) Then

    '                If getExisting.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = row("UniqueID").ToString.Trim And x("StartdateforReinstruction5").ToString.Trim = "0") Then
    '                    AddInvalidRow(exDataNew, rowCount, $"{row("FullName").ToString.Trim}", row("StartdateforReinstruction5").ToString.Trim, "Start date for Reinstruction #5 value doesn't exists in payout date")
    '                    isValid = False
    '                End If
    '            End If
    '        End If

    '        Return isValid
    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try
    '    Return Nothing
    'End Function

    'Private Shared Function ExistingAction(exDatanew As DataTable, rowCount As String, dr As DataRow, temp As DataTable) As Boolean
    '    Try
    '        Dim result As Boolean = False
    '        If dr("Action").ToString.Trim.Contains("Initial") Then
    '            'has already initial
    '            If Not String.IsNullOrEmpty(dr("MaxicarePlanDescription").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("EECPSharing").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("AnnualPremium").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("MonthlyPremiumbeforepromotion").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("EarningsIDbeforePromotion").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("Terms").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("StartDatebeforepromotion").ToString.Trim) And
    '                Not String.IsNullOrEmpty(dr("EndDatebeforepromotion").ToString.Trim) Then

    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Initial").ToString.Trim = "1") Then
    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Initial already exists")
    '                    result = True
    '                End If
    '            End If
    '        End If

    '        If dr("Action").ToString.Trim.Contains("Refund") Then
    '            'Has already Refund 1,2,3,4,5
    '            If Not String.IsNullOrEmpty(dr("RefundinstructionEarningsID1").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundAmount1").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundPayoutDate1").ToString.Trim) Then
    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Refund1").ToString.Trim = "1") Then
    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Refund Transaction #1 alredy exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("RefundinstructionEarningsID2").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundAmount2").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundPayoutDate2").ToString.Trim) Then
    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Refund2").ToString.Trim = "1") Then
    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Refund Transaction #2 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("RefundinstructionEarningsID3").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundAmount3").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundPayoutDate3").ToString.Trim) Then
    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Refund3").ToString.Trim = "1") Then
    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Refund Transaction #3 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("RefundinstructionEarningsID4").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundAmount4").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundPayoutDate4").ToString.Trim) Then
    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Refund4").ToString.Trim = "1") Then
    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Refund Transaction #4 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("RefundinstructionEarningsID5").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundAmount5").ToString.Trim) And Not String.IsNullOrEmpty(dr("RefundPayoutDate5").ToString.Trim) Then
    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Refund5").ToString.Trim = "1") Then
    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Refund Transaction #5 already exists")
    '                    result = True
    '                End If
    '            End If
    '        End If

    '        If dr("Action").ToString.Trim.Contains("Reinstructure") Then
    '            'Has already Reinstructure 1,2,3,4,5
    '            If Not String.IsNullOrEmpty(dr("ReintsructionID1").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamount1").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamountperpayout1").ToString.Trim) And
    '                    Not String.IsNullOrEmpty(dr("StartdateforReinstruction1").ToString.Trim) And Not String.IsNullOrEmpty(dr("EnddateforReinstruction1").ToString.Trim) Then
    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Reinstructure1").ToString.Trim = "1") Then

    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Reinstructure Transaction #1 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("ReintsructionID2").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamount2").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamountperpayout2").ToString.Trim) And
    '                   Not String.IsNullOrEmpty(dr("StartdateforReinstruction2").ToString.Trim) And Not String.IsNullOrEmpty(dr("EnddateforReinstruction2").ToString.Trim) Then

    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Reinstructure2").ToString.Trim = "1") Then

    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Reinstructure Transaction #2 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("ReintsructionID3").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamount3").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamountperpayout3").ToString.Trim) And
    '                   Not String.IsNullOrEmpty(dr("StartdateforReinstruction3").ToString.Trim) And Not String.IsNullOrEmpty(dr("EnddateforReinstruction3").ToString.Trim) Then

    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Reinstructure3").ToString.Trim = "1") Then

    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Reinstructure Transaction #3 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("ReintsructionID4").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamount4").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamountperpayout4").ToString.Trim) And
    '                   Not String.IsNullOrEmpty(dr("StartdateforReinstruction4").ToString.Trim) And Not String.IsNullOrEmpty(dr("EnddateforReinstruction4").ToString.Trim) Then

    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Reinstructure4").ToString.Trim = "1") Then

    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Reinstructure Transaction #4 already exists")
    '                    result = True
    '                End If
    '            End If

    '            If Not String.IsNullOrEmpty(dr("ReintsructionID5").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamount5").ToString.Trim) And Not String.IsNullOrEmpty(dr("Reintsructedamountperpayout5").ToString.Trim) And
    '                   Not String.IsNullOrEmpty(dr("StartdateforReinstruction5").ToString.Trim) And Not String.IsNullOrEmpty(dr("EnddateforReinstruction5").ToString.Trim) Then

    '                If temp.AsEnumerable.Any(Function(x) x("UniqueID").ToString.Trim = $"{dr("UniqueID").ToString.Trim}" And x("Reinstructure5").ToString.Trim = "1") Then

    '                    AddInvalidRow(exDatanew, rowCount, $"{dr("FullName").ToString.Trim}", "", "Reinstructure Transaction #5 already exists")
    '                    result = True
    '                End If
    '            End If

    '        End If

    '        Return result
    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try
    'End Function
#End Region
    Shared Sub AddInvalidRow(exTable As DataTable, row As String, name As String, invalidValue As String, message As String)
        Try
            If _isAmend Then
                message = $"[Payroll Input] - {message}"
            End If

            exTable.Rows.Add(row, name, invalidValue, message)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Public Shared Sub SaveManualPayrollInput(data As DataTable)
        Try
            Dim insert As StringBuilder = New StringBuilder
            insert.Append("INSERT INTO tpayroll_input (
        UniqueID,
    	PolicyNo,
        EmployeeNo,
        LastName,
        FirstName,
        MiddleName,
        Extension,
    	MaxicarePlanDescription,
    	EECPSharing,
    	AnnualPremium,
    	PercentageSharingEmployeepaidbeforepromotion,
    	MonthlyPremiumbeforepromotion,
    	EarningsIDbeforePromotion,
    	Terms,
    	StartDatebeforepromotion,
    	EndDatebeforepromotion,
    	ANNUALPREMIUMafterpromotion,
    	Percentagesharingafterpromotion,
    	MONTHLYPREMIUMafterpromotion,
    	EarningsIDafterPromotion,
    	StopDeductionInstruction,
    	RefundinstructionEarningsID1,
    	RefundAmount1,
    	RefundPayoutDate1,
        RefundinstructionEarningsID2,
    	RefundAmount2,
    	RefundPayoutDate2,
        RefundinstructionEarningsID3,
    	RefundAmount3,
    	RefundPayoutDate3,
        RefundinstructionEarningsID4,
    	RefundAmount4,
    	RefundPayoutDate4,
        RefundinstructionEarningsID5,
    	RefundAmount5,
    	RefundPayoutDate5,
    	ReintsructionID1,
    	Reintsructedamount1,
    	Reintsructedamountperpayout1,
    	TermsforReinstruction1,
    	StartdateforReinstruction1,
    	EnddateforReinstruction1,
    	ReintsructionID2,
    	Reintsructedamount2,
    	Reintsructedamountperpayout2,
    	TermsforReinstruction2,
    	StartdateforReinstruction2,
    	EnddateforReinstruction2,
        ReintsructionID3,
    	Reintsructedamount3,
    	Reintsructedamountperpayout3,
    	TermsforReinstruction3,
    	StartdateforReinstruction3,
    	EnddateforReinstruction3,
        ReintsructionID4,
    	Reintsructedamount4,
    	Reintsructedamountperpayout4,
    	TermsforReinstruction4,
    	StartdateforReinstruction4,
    	EnddateforReinstruction4,
        ReintsructionID5,
    	Reintsructedamount5,
    	Reintsructedamountperpayout5,
    	TermsforReinstruction5,
    	StartdateforReinstruction5,
    	EnddateforReinstruction5,
    	Remarksforoffboardingcancellation, 
    	Remarksfordeduction,
    	SupervisorEmail
    )")
            For Each d As DataRow In data.Rows
                Dim val As String = ""

                If data.Rows.IndexOf(d) = 0 Then
                    val = "VALUES"
                Else
                    val = ","
                End If

                insert.Append(
                    $"{val}('{d.Field(Of String)("UniqueID").Param}',
                        '{d.Field(Of String)("PolicyNo").Param}',
                        '{d.Field(Of String)("EmployeeNo").Param}',
                        '{d.Field(Of String)("LastName").Param}',
                        '{d.Field(Of String)("FirstName").Param}',
                        '{d.Field(Of String)("MiddleName").Param}',
                        '{d.Field(Of String)("Extension").Param}',
                        '{d.Field(Of String)("MaxicarePlanDescription").Param}',
                        '{d.Field(Of String)("EECPSharing").Param}',
                        '{d.Field(Of String)("AnnualPremium").Param}',
                        '{d.Field(Of String)("PercentageSharingEmployeepaidbeforepromotion").Param}',
                        '{d.Field(Of String)("MonthlyPremiumbeforepromotion").Param}',
                        '{d.Field(Of String)("EarningsIDbeforePromotion").Param}',
                        '{d.Field(Of String)("Terms").Param}',
                        '{d.Field(Of String)("StartDatebeforepromotion").Param}',
                        '{d.Field(Of String)("EndDatebeforepromotion").Param}',
                        '{d.Field(Of String)("ANNUALPREMIUMafterpromotion").Param}',
                        '{d.Field(Of String)("Percentagesharingafterpromotion").Param}',
                        '{d.Field(Of String)("MONTHLYPREMIUMafterpromotion").Param}',
                        '{d.Field(Of String)("EarningsIDafterPromotion").Param}',
                        '{d.Field(Of String)("StopDeductionInstruction").Param}',
                        '{d.Field(Of String)("RefundinstructionEarningsID1").Param}',
                        '{d.Field(Of String)("RefundAmount1").Param}',
                        '{d.Field(Of String)("RefundPayoutDate1").Param}',
                        '{d.Field(Of String)("RefundinstructionEarningsID2").Param}',
                        '{d.Field(Of String)("RefundAmount2").Param}',
                        '{d.Field(Of String)("RefundPayoutDate2").Param}',
                        '{d.Field(Of String)("RefundinstructionEarningsID3").Param}',
                        '{d.Field(Of String)("RefundAmount3").Param}',
                        '{d.Field(Of String)("RefundPayoutDate3").Param}',
                        '{d.Field(Of String)("RefundinstructionEarningsID4").Param}',
                        '{d.Field(Of String)("RefundAmount4").Param}',
                        '{d.Field(Of String)("RefundPayoutDate4").Param}',
                        '{d.Field(Of String)("RefundinstructionEarningsID5").Param}',
                        '{d.Field(Of String)("RefundAmount5").Param}',
                        '{d.Field(Of String)("RefundPayoutDate5").Param}',
                        '{d.Field(Of String)("ReintsructionID1").Param}',
                        '{d.Field(Of String)("Reintsructedamount1").Param}',
                        '{d.Field(Of String)("Reintsructedamountperpayout1").Param}',
                        '{d.Field(Of String)("TermsforReinstruction1").Param}',
                        '{d.Field(Of String)("StartdateforReinstruction1").Param}',
                        '{d.Field(Of String)("EnddateforReinstruction1").Param}',
                        '{d.Field(Of String)("ReintsructionID2").Param}',
                        '{d.Field(Of String)("Reintsructedamount2").Param}',
                        '{d.Field(Of String)("Reintsructedamountperpayou2").Param}',
                        '{d.Field(Of String)("TermsforReinstruction2").Param}',
                        '{d.Field(Of String)("StartdateforReinstruction2").Param}',
                        '{d.Field(Of String)("EnddateforReinstruction2").Param}',
                        '{d.Field(Of String)("ReintsructionID3").Param}',
                        '{d.Field(Of String)("Reintsructedamount3").Param}',
                        '{d.Field(Of String)("Reintsructedamountperpayout3").Param}',
                        '{d.Field(Of String)("TermsforReinstruction3").Param}',
                        '{d.Field(Of String)("StartdateforReinstruction3").Param}',
                        '{d.Field(Of String)("EnddateforReinstruction3").Param}',
                        '{d.Field(Of String)("ReintsructionID4").Param}',
                        '{d.Field(Of String)("Reintsructedamount4").Param}',
                        '{d.Field(Of String)("Reintsructedamountperpayout4").Param}',
                        '{d.Field(Of String)("TermsforReinstruction4").Param}',
                        '{d.Field(Of String)("StartdateforReinstruction4").Param}',
                        '{d.Field(Of String)("EnddateforReinstruction4").Param}',
                        '{d.Field(Of String)("Reintsructedamount5").Param}',
                        '{d.Field(Of String)("Reintsructedamountperpayout5").Param}',
                        '{d.Field(Of String)("TermsforReinstruction5").Param}',
                        '{d.Field(Of String)("StartdateforReinstruction5").Param}',
                        '{d.Field(Of String)("EnddateforReinstruction5").Param}',
                        '{d.Field(Of String)("Remarksforoffboardingcancellation").Param}',
                        '{d.Field(Of String)("Remarksfordeduction").Param}',
                        '{d.Field(Of String)("SupervisorEmail").Param}'
                        )")
            Next

            'Insert Data
            ExecuteNonQuery(insert.ToString())

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Public Shared Function LoadPayrollInput(fileName As String, ByVal tempId As String) As DataSet
        Try
            CopyExcelContents(fileName, "Payroll-Input")

            Using dataSet = New DataSet
                Using dTable = New DataTable
                    Using dTException = New DataTable
                        Using exceptRows = New DataTable
                            dTException.Columns.Add("Row")
                            dTException.Columns.Add("Full Name")
                            dTException.Columns.Add("Invalid Value")
                            dTException.Columns.Add("Message")

                            Dim rows As String() = Clipboard.GetText.Split(vbNewLine)

                            For i As Integer = 0 To rows.Count - 1
                                Try
                                    Dim row = rows(i).Split(vbTab)

                                    If Not rows(i).Trim.ToString = "" Then
                                        If i = 0 Then
                                            BuildColumns(dTable, rows(i).Split(vbTab))

                                            exceptRows.Merge(dTable)
                                            'RemoveGeneratedTemplateColumns(exceptRows)
                                        Else


                                            Dim xrowList = rows(i).Replace(vbLf, " ").Replace(vbTab, "~")

                                            Dim rowList As List(Of String) = ExtraSpaceRemover.Split(xrowList).ToList

                                            BuildRows(dTable, rowList, i, tempId)
                                            PayrollInputValidateData(dTable, i, dTException, exceptRows)

                                        End If
                                    End If
                                Catch ex As Exception
                                    LoggerService.RowExceptionLog(ex, i + 1, rows.ToString).Wait()

                                    AddInvalidRow(dTException, i + 1, "---", "---", "Invalid Row")
                                End Try
                                frmMain.ReportStatus($"Validating rows... {dTable.Rows.Count}/{rows.Count - 2}")
                            Next

                            If dTException.Rows.Count > 1 Then
                                RemoveGeneratedTemplateColumns(exceptRows)
                            End If

                            If dTable.Rows.Count > 1 Then
                                ComputeDeductCalculation(dTable, False)
                                dTable.Columns.Remove("NoOfMonths")
                            End If


                            dataSet.Tables.Add(dTable)
                            dataSet.Tables.Add(dTException)
                            dataSet.Tables.Add(exceptRows)

                        End Using

                    End Using
                End Using

                Return dataSet
            End Using
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Shared Sub AddGeneratedColumns(data As DataTable, Optional isAmend As Boolean = False)
        Try

            If Not isAmend Then
                'Added Extra Columns
                Dim fullName As DataColumn = data.Columns.Add("FullName")
                fullName.SetOrdinal(3)

                data.Columns.Add("EmployeeEmail")
                data.Columns.Add("SupervisorEmail")
                data.Columns.Add("IsSchedEmail")

            End If


            data.Columns.Add("ForUpdate")
            data.Columns.Add("BalanceAmount")
            data.Columns.Add("AmountForDeduction")
            data.Columns.Add("CurAction")
            data.Columns.Add("SubAction")

            If Not isAmend Then
                data.Columns.Add("RegDate")
                data.Columns.Add("MemberType")
            End If


            'data.Columns.Add("ScheduledDate")

            If Not isAmend Then

                data.Columns.Add("CreatedDate")
                data.Columns.Add("CreatedBy")

            End If



        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub
    Shared Sub RemoveGeneratedTemplateColumns(data As DataTable)
        Try
            'data.Columns.Remove("Action")
            data.Columns.Remove("Action")
            data.Columns.Remove("TempID")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try

    End Sub

    Shared Sub RemoveGeneratedColumns(data As DataTable)
        Try
            'data.Columns.Remove("Action")
            data.Columns.Remove("CreatedDate")
            data.Columns.Remove("CreatedBy")
            data.Columns.Remove("BalanceAmount")
            data.Columns.Remove("IsFromAmendment")

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try

    End Sub

    Shared Sub RemoveGeneTemplateColumns(data As DataTable, Optional isAmend As Boolean = False)
        Try

            If Not isAmend Then
                data.Columns.Remove("Fullname")
                data.Columns.Remove("EmployeeEmail")
                data.Columns.Remove("SupervisorEmail")
                data.Columns.Remove("RegDate")
                data.Columns.Remove("MemberType")
                data.Columns.Remove("CreatedDate")
                data.Columns.Remove("CreatedBy")
                data.Columns.Remove("IsSchedEmail")
            End If

            data.Columns.Remove("ForUpdate")
            data.Columns.Remove("BalanceAmount")
            data.Columns.Remove("AmountForDeduction")
            data.Columns.Remove("CurAction")
            data.Columns.Remove("SubAction")

            'data.Columns.Remove("ScheduledDate")

            data.Columns.Remove("RowNo")
            data.Columns.Remove("TempID")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub
    Shared Sub RemoveGeneratedExceptionColumns(data As DataTable)
        Try

            'Exceptions
            data.Columns.Remove("Fullname")
            data.Columns.Remove("Action")
            data.Columns.Remove("CardNo")
            data.Columns.Remove("EmployeeEmail")
            data.Columns.Remove("SupervisorEmail")
            data.Columns.Remove("BalanceAmount")
            data.Columns.Remove("AmountForDeduction")
            data.Columns.Remove("RegDate")
            data.Columns.Remove("MemberType")
            'data.Columns.Remove("ScheduledDate")
            data.Columns.Remove("CreatedDate")
            data.Columns.Remove("CreatedBy")
            data.Columns.Remove("TempID")

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Sub

    Shared Sub BuildColumns(data As DataTable, row() As String)

        Try
            For Each c As String In row.ToList
                'rename columns
                c = PayrollInputService.RenameColumns(c, False)

                data.Columns.Add(c.RemoveWhiteSpace)
            Next
            data.Columns.Add("Action")
            data.Columns.Add("TempID")
            data.Columns.Add("RowNo")
            data.Columns.Add("IsFromAmendment")
            data.Columns.Add("NoOfMonths") ' system generated to fullfil the auto calculation in deduction per payout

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
                'newRow.Add(r)

                newRow.Add(r.Replace("~", " ").Replace("""", ""))
            Next

            data.Rows.Add(newRow.ToArray)

            Dim val = data.Rows(rowNo - 1)

            data.Rows(rowNo - 1)("TempID") = tempId
            data.Rows(rowNo - 1)("RowNo") = rowNo
            data.Rows(rowNo - 1)("IsFromAmendment") = 0
            data.Rows(rowNo - 1)("Action") = InitialAction(data.Rows(rowNo - 1))
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Public Shared Sub ComputeDeductCalculation(tempData As DataTable, Optional isAmend As Boolean = False)
        Dim UniqueIdError = String.Empty

        Try
            Dim extendFilter As String = String.Empty

            If isAmend = False Then
                extendFilter = "AND en.Status = 'Active'"
            End If

            Dim UniqueIds() As String

            If isAmend = True Then
                UniqueIds = tempData.AsEnumerable().Select(Function(x) $"'{x("UniqueId").ToString.Trim}{x("PolicyNo(Current)").ToString.Trim}'").ToArray
            Else
                UniqueIds = tempData.AsEnumerable().Select(Function(x) $"'{x("UniqueId").ToString.Trim}{x("PolicyNo").ToString.Trim}'").ToArray
            End If

            Dim dSet = DataService.ExecuteQuery($"SELECT
a.UniqueID,
a.PolicyNo,
a.CardNo,
a.NoOfMonths
FROM(
	SELECT
				TRIM(en.UniqueID) AS 'UniqueID',
				TRIM(en.PolicyNo) AS 'PolicyNo',
				TRIM(en.CardNo) AS 'CardNo',
                  (TIMESTAMPDIFF(MONTH, STR_TO_DATE( en.RegDate, '%m/%d/%Y' ), 
		                (
		                CASE WHEN  (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NOT NULL) or
		                (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF( ac.OffboardingDate, '' ) IS NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NOT NULL) or
		                (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NULL AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NOT NULL) or
		                (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NULL AND NULLIF( ac.OffboardingDate, '' ) IS NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NOT NULL)
		                THEN
		                STR_TO_DATE( pu.CancellationDate, '%m/%d/%Y' ) 

		                WHEN (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF( ac.OffboardingDate, '' ) IS NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NULL) or
		                (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NULL) 
		                THEN
		                STR_TO_DATE( ac.CancellationDate, '%m/%d/%Y' )
		                WHEN (NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NULL AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL 
		                AND NULLIF(pu.CancellationDate, '') IS NULL)
		                THEN
		                STR_TO_DATE( ac.OffboardingDate, '%m/%d/%Y' ) 
		                ELSE
		                STR_TO_DATE( en.OriginalExpiryDate, '%m/%d/%Y') END
		                )
	 
                -- CASE WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL 
                -- AND NULLIF(pu.CancellationDate, '') IS NOT NULL THEN 
                -- STR_TO_DATE( pu.CancellationDate, '%m/%d/%Y' ) 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF( ac.OffboardingDate, '' ) IS NULL 
                -- AND NULLIF(pu.CancellationDate, '') IS NOT NULL  THEN 
                -- STR_TO_DATE( pu.CancellationDate, '%m/%d/%Y' ) 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NULL AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL 
                -- AND NULLIF(pu.CancellationDate, '') IS NOT NULL THEN 
                -- STR_TO_DATE( pu.CancellationDate, '%m/%d/%Y' ) 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NULL AND NULLIF( ac.OffboardingDate, '' ) IS NULL 
                -- AND NULLIF(pu.CancellationDate, '') IS NOT NULL THEN 
                -- STR_TO_DATE( pu.CancellationDate, '%m/%d/%Y' ) 
                -- 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF(pu.CancellationDate, '') IS NULL 
                -- AND NULLIF( ac.OffboardingDate, '' ) IS NULL THEN 
                -- STR_TO_DATE( ac.CancellationDate, '%m/%d/%Y' ) 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF(pu.CancellationDate, '') IS NULL 
                -- AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL THEN 
                -- STR_TO_DATE( ac.CancellationDate, '%m/%d/%Y' ) 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NOT NULL AND NULLIF(pu.CancellationDate, '') IS NULL 
                -- AND NULLIF( ac.OffboardingDate, '' ) IS NULL THEN 
                -- STR_TO_DATE( ac.CancellationDate, '%m/%d/%Y' ) 
                -- 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL AND NULLIF( ac.CancellationDate, '' ) IS NULL AND NULLIF(pu.CancellationDate, '') IS NULL 
                -- AND NULLIF( ac.OffboardingDate, '' ) IS NOT NULL THEN 
                -- STR_TO_DATE( ac.OffboardingDate, '%m/%d/%Y' ) 
                -- WHEN NULLIF( en.OriginalExpiryDate, '' ) IS NOT NULL THEN 
                -- STR_TO_DATE( en.OriginalExpiryDate, '%m/%d/%Y') END
                )+ 1)  AS 'NoOfMonths'
			                FROM tenrollment en
				                LEFT JOIN tplan_upgrade pu ON TRIM(pu.UniqueId) = TRIM(en.UniqueID) and TRIM(pu.PolicyNo) = TRIM(en.PolicyNo)
				                LEFT JOIN tattrition_and_cancelation ac ON TRIM(ac.UniqueID) = TRIM(en.UniqueID) and TRIM(ac.PolicyNo) = TRIM(en.PolicyNo)
				                WHERE CONCAT(TRIM(en.UniqueId),TRIM(en.PolicyNo)) IN ({String.Join(",", UniqueIds)}) {extendFilter}
		)a;")

            Dim rowCount As Integer = 0
            'Since Deduction per payout / MonthlyPremiumbeforepromotion columns will get to the PremiumforDeductionbeforepromotion
            'which is generated columns.
            '02-08-2023

            For Each dd In tempData.Rows
                rowCount += 1

                If Not String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then

                    Dim existing As DataRow = Nothing

                    If isAmend = True Then
                        existing = dSet.Tables(0).AsEnumerable().Where(Function(x) x("UniqueId").ToString.RemoveWhiteSpace = dd("UniqueId").ToString.RemoveWhiteSpace And
                                                       x("PolicyNo").ToString.RemoveWhiteSpace = dd("PolicyNo(Current)").ToString.RemoveWhiteSpace).FirstOrDefault
                    Else

                        existing = dSet.Tables(0).AsEnumerable().Where(Function(x) x("UniqueId").ToString.RemoveWhiteSpace = dd("UniqueId").ToString.RemoveWhiteSpace And
                                             x("PolicyNo").ToString.RemoveWhiteSpace = dd("PolicyNo").ToString.RemoveWhiteSpace).FirstOrDefault
                    End If

                    If existing IsNot Nothing Then
                        UniqueIdError = existing("UniqueID").ToString()

                        tempData.Rows(rowCount - 1)("NoOfMonths") = existing("NoOfMonths").ToString.Trim
                        tempData.Rows(rowCount - 1)("MonthlyPremiumbeforepromotion") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), 0)
                    End If

                End If

                If dd("Action").ToString.Trim.Contains("Reinstructure") Then
                    For Each reinsId As Integer In tempIteration
                        tempData.Rows(rowCount - 1)($"Reintsructedamountperpayout{reinsId}") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), reinsId)
                    Next
                    'tempData.Rows(rowCount - 1)("Reintsructedamountperpayout1") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), 1)
                    'tempData.Rows(rowCount - 1)("Reintsructedamountperpayout2") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), 2)
                    'tempData.Rows(rowCount - 1)("Reintsructedamountperpayout3") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), 3)
                    'tempData.Rows(rowCount - 1)("Reintsructedamountperpayout4") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), 4)
                    'tempData.Rows(rowCount - 1)("Reintsructedamountperpayout5") = AutoCalcaluteDeduction(tempData.Rows(rowCount - 1), 5)
                End If
            Next

        Catch ex As Exception
            MsgBox(UniqueIdError)
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub


    Public Shared Function AutoCalcaluteDeduction(dr As DataRow, reinstructionID As Integer) As String
        Try
            Dim valAmount As String = String.Empty
            Select Case reinstructionID
                Case 0
                    If Not String.IsNullOrEmpty(dr("NoOfMonths").ToString.Trim) And Not String.IsNullOrEmpty(dr("Terms").ToString.Trim) Then
                        If Convert.ToDecimal(dr("NoOfMonths").ToString.Trim) > 0 And IsNumeric(CInt(dr("Terms").ToString.Trim)) = True And Convert.ToDecimal(dr("AnnualPremium").ToString.Trim) Then

                            '06/26/2023'
                            'causing of NaN value computation
                            If CInt(dr("Terms").ToString().Trim()) <> 0 Then
                                Dim noOfmonth = CInt(dr("NoOfMonths").ToString.Trim)
                                Dim premiumPerMonths = Convert.ToDouble(dr("AnnualPremium").ToString.Trim) / 12
                                Dim percentageSharing = Convert.ToDecimal(dr("PercentageSharingEmployeepaidbeforepromotion").ToString.Replace("%", "")) / 100

                                Dim premiumForDeduction = (noOfmonth * premiumPerMonths * percentageSharing)

                                valAmount = Math.Round(premiumForDeduction / Convert.ToDecimal(CInt(dr("Terms").ToString.Trim)), 2)
                            Else
                                valAmount = 0
                            End If

                        Else
                            valAmount = 0
                        End If
                    End If
                Case 1
                    If Not String.IsNullOrEmpty(dr("ReintsructedAmount1").ToString.Trim) And Not String.IsNullOrEmpty(dr("TermsforReinstruction1")) Then
                        If Convert.ToDecimal(dr("ReintsructedAmount1").ToString.Trim) > 0 And Convert.ToDecimal(dr("TermsforReinstruction1").ToString.Trim) > 0 Then
                            valAmount = Math.Round(Convert.ToDecimal(dr("ReintsructedAmount1").ToString.Trim) / Convert.ToDecimal(dr("TermsforReinstruction1").ToString.Trim), 2)
                        Else
                            valAmount = 0
                        End If
                    End If
                Case 2
                    If Not String.IsNullOrEmpty(dr("ReintsructedAmount2").ToString.Trim) And Not String.IsNullOrEmpty(dr("TermsforReinstruction2")) Then
                        If Convert.ToDecimal(dr("ReintsructedAmount2").ToString.Trim) > 0 And Convert.ToDecimal(dr("TermsforReinstruction2").ToString.Trim) > 0 Then
                            valAmount = Math.Round(Convert.ToDecimal(dr("ReintsructedAmount2").ToString.Trim) / Convert.ToDecimal(dr("TermsforReinstruction2").ToString.Trim), 2)
                        Else
                            valAmount = 0
                        End If

                    End If
                Case 3
                    If Not String.IsNullOrEmpty(dr("ReintsructedAmount3").ToString.Trim) And Not String.IsNullOrEmpty(dr("TermsforReinstruction3")) Then
                        If Convert.ToDecimal(dr("ReintsructedAmount3").ToString.Trim) > 0 And Convert.ToDecimal(dr("TermsforReinstruction3").ToString.Trim) > 0 Then
                            valAmount = Math.Round(Convert.ToDecimal(dr("ReintsructedAmount3").ToString.Trim) / Convert.ToDecimal(dr("TermsforReinstruction3").ToString.Trim), 2)
                        Else
                            valAmount = 0
                        End If

                    End If
                Case 4
                    If Not String.IsNullOrEmpty(dr("ReintsructedAmount4").ToString.Trim) And Not String.IsNullOrEmpty(dr("TermsforReinstruction4")) Then
                        If Convert.ToDecimal(dr("ReintsructedAmount4").ToString.Trim) > 0 And Convert.ToDecimal(dr("TermsforReinstruction4").ToString.Trim) > 0 Then
                            valAmount = Math.Round(Convert.ToDecimal(dr("ReintsructedAmount4").ToString.Trim) / Convert.ToDecimal(dr("TermsforReinstruction4").ToString.Trim), 2)
                        Else
                            valAmount = 0
                        End If

                    End If
                Case 5
                    If Not String.IsNullOrEmpty(dr("ReintsructedAmount5").ToString.Trim) And Not String.IsNullOrEmpty(dr("TermsforReinstruction5")) Then
                        If Convert.ToDecimal(dr("ReintsructedAmount5").ToString.Trim) > 0 And Convert.ToDecimal(dr("TermsforReinstruction5").ToString.Trim) > 0 Then
                            valAmount = Math.Round(Convert.ToDecimal(dr("ReintsructedAmount5").ToString.Trim) / Convert.ToDecimal(dr("TermsforReinstruction5").ToString.Trim), 2)
                        Else
                            valAmount = 0
                        End If
                    End If
            End Select

            Return valAmount
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function IsDuplicate(value As String, col As Integer, colName As String, data As DataTable) As Boolean
        Try
            If colName = "UniqueID" Then
                If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(value.Replace("'", "").RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function InitialAction(dd As DataRow) As String
        Try
            Dim action As StringBuilder = New StringBuilder
            Dim actionList As New List(Of String)
            'Initial
            If Not String.IsNullOrEmpty(dd("UniqueID").ToString.Trim) And Not String.IsNullOrEmpty(dd("EmployeeNo").ToString.Trim) And Not String.IsNullOrEmpty(dd("PolicyNo").ToString.Trim) And Not String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) And
                       Not String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) And Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) And Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) And
                       Not String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) And Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) And
                       Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) And Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then

                actionList.Add("Initial")
            End If

            'Refund
            For Each refId As Integer In tempIteration
                If Not String.IsNullOrEmpty(dd($"RefundinstructionEarningsID{refId}").ToString.Trim) And Not String.IsNullOrEmpty(dd($"RefundAmount{refId}").ToString.Trim) And
                    Not String.IsNullOrEmpty(dd($"RefundPayoutDate{refId}").ToString.Trim) And Not String.IsNullOrEmpty(dd($"Refundpaycode{refId}").ToString.Trim) Then
                    actionList.Add("Refund")
                    Exit For
                End If
            Next

            For Each reinsId As Integer In tempIteration
                If Not String.IsNullOrEmpty(dd($"ReintsructionID{reinsId}").ToString.Trim) And Not String.IsNullOrEmpty(dd($"Reintsructedamount{reinsId}").ToString.Trim) And
                    Not String.IsNullOrEmpty(dd($"TermsforReinstruction{reinsId}").ToString.Trim) And Not String.IsNullOrEmpty(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) And
                    Not String.IsNullOrEmpty(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) And Not String.IsNullOrEmpty(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                    actionList.Add("Reinstructure")
                    Exit For
                End If
            Next

            Dim count As Integer = 0
            For Each a As String In actionList
                count = count + 1

                If actionList.Count <> count Then
                    action.Append($"{a}, ")
                Else
                    action.Append($"{a}")
                End If

            Next

            Return action.ToString
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Shared Sub PayrollInputValidateData(data As DataTable, rowCount As String, dataException As DataTable, exceptionRows As DataTable, Optional isAmend As Boolean = False, Optional rowList As List(Of String) = Nothing)
        Try

            _isAmend = isAmend
            Dim val = data.Rows(rowCount - 1)
            Dim row = rowCount + 1
            Dim fullname = $"{val("Lastname").ToString.Trim}, {val("Firstname").ToString.Trim}"

            If String.IsNullOrEmpty(val("Action").ToString.Trim) Then
                AddInvalidRow(dataException, row, $"{fullname}", "", $"Unidentified action.")
            End If

            Dim hasInitialException As Boolean = False
            Dim hasRefundException As Boolean = False

            Dim hasReintructureException As Boolean = False

            'Initial' 
            hasInitialException = ValidDateInitial(val, row, data, dataException, isAmend, fullname)

            'Validating Refund
            hasRefundException = ValidDateRefund(val, rowCount, dataException, fullname)

            'Validating Restructure
            hasReintructureException = ValidateReinstructure(val, rowCount, dataException, fullname)

            If hasInitialException Or hasRefundException Or hasReintructureException Then

                If isAmend Then
                    Dim exRow = New List(Of String)
                    exRow.AddRange(rowList)
                    exRow.Add(rowCount)
                    exceptionRows.Rows.Add(exRow.ToArray)
                Else

                    exceptionRows.Rows.Add(val.ItemArray)
                End If


            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub
#Region "Initial Validation"
    Public Shared Function ValidDateInitial(dd As DataRow, rowCount As Integer, data As DataTable, dataException As DataTable, Optional isAmend As Boolean = False, Optional fullName As String = "", Optional isAmendUpdate As Boolean = False) As Boolean
        Try
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim hasExceptions As Boolean = False

            If Not isAmend Then

                If String.IsNullOrEmpty(dd("UniqueID").ToString.Trim) Then
                    emptyCol.Append("Unique ID, ")
                End If

                If IsDuplicate(dd("UniqueID").ToString.Trim, rowCount, "UniqueID", data) Then
                    AddInvalidRow(dataException, rowCount, "", dd("UniqueID").ToString.Trim, $"Duplicate UniqueID")
                End If

                If String.IsNullOrEmpty(dd("PolicyNo").ToString.Trim) Then
                    emptyCol.Append($"Policy No, ")
                End If

                If String.IsNullOrEmpty(dd("CardNo").ToString.Trim) Then
                    emptyCol.Append($"Card No, ")
                End If

                If String.IsNullOrEmpty(dd("EmployeeNo").ToString.Trim) Then
                    emptyCol.Append("Employee No, ")
                End If

                If String.IsNullOrEmpty(dd("LastName").ToString.Trim) Then
                    emptyCol.Append("Last name, ")
                End If

                If String.IsNullOrEmpty(dd("FirstName").ToString.Trim) Then
                    emptyCol.Append("First Name, ")
                End If
            End If

            If Not String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then

                If Not isAmendUpdate Then

                    If String.IsNullOrEmpty(dd("PayrollInputPlanDesignGroup").ToString.Trim) Then
                        emptyCol.Append("Plan Design Group, ")
                    End If

                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If

                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                    If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then

                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) Then
                        emptyCol.Append($"Earning ID before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If

                End If

                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

            ElseIf Not String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then


                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                    If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then

                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If

                End If


                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) Then
                        emptyCol.Append($"Earning ID before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If


                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If
            ElseIf Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then


                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If
                End If



                If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                    AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                    hasExceptions = True
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If

                End If



                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) Then
                        emptyCol.Append($"Earning ID before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If

                End If



                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If


                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If
            ElseIf Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then



                If Not isAmendUpdate Then

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If

                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If


                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) Then
                        emptyCol.Append($"Earning ID before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If


                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If
            ElseIf Not String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString.Trim) Then

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                    If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

            ElseIf Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then

                If Not isAmendUpdate Then
                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                    If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                        hasExceptions = True
                    End If
                End If
                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If

                End If

                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If
            ElseIf Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                    If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If
                End If


                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If
                If Not isAmendUpdate Then

                    If String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"End date before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

            ElseIf Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString.Trim) Then
                        emptyCol.Append($"MaxicarePlanDescription, ")
                    End If

                    If String.IsNullOrEmpty(dd("EECPSharing").ToString.Trim) Then
                        emptyCol.Append($"EE/CP Sharing, ")
                    End If

                    If String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                        emptyCol.Append($"ANNUAL PREMIUM, ")
                    End If
                End If



                If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) Then
                    If IsNumeric(dd("AnnualPremium").ToString.Trim) = False Or ValidateAmoutValue(dd("AnnualPremium").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("AnnualPremium").ToString.Trim, $"Invalid value in Annual Premium")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then

                    If String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        emptyCol.Append($"Terms, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If IsNumeric(dd("Terms").ToString.Trim) = False Or ValidateAmoutValue(dd("Terms").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Terms").ToString.Trim, $"{MessageDictionary.termsOfInitial}")
                            hasExceptions = True
                        End If
                    End If

                    If String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Percentage Sharing Employee Paid before promotion, ")
                    End If

                    If Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                        If Not ValidPercentage(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim, $"{MessageDictionary.percentageSharing_message}")
                        End If
                    End If
                    If String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Deduction per payout, ")
                    End If

                End If


                If Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                    If IsNumeric(dd("MonthlyPremiumbeforepromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("MonthlyPremiumbeforepromotion").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("MonthlyPremiumbeforepromotion").ToString.Trim, $"Invalid value in Deduction per payout")
                        hasExceptions = True
                    End If
                End If

                If Not isAmendUpdate Then
                    If String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                        emptyCol.Append($"Start date before promotion, ")
                    End If

                    If String.IsNullOrEmpty(dd("Paycodebeforepromotion").ToString.Trim) Then
                        emptyCol.Append("Paycode before promotion, ")
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("StartDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If

                If Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString.Trim) Then
                    If IsDate(dd("EndDatebeforepromotion").ToString.Trim) = False Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EndDatebeforepromotion").ToString.Trim, $"Invalid Start date before promotion Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(dd("ANNUALPREMIUMafterpromotion").ToString.Trim) Then
                If IsNumeric(dd("ANNUALPREMIUMafterpromotion").ToString.Trim) = False Or ValidateAmoutValue(dd("ANNUALPREMIUMafterpromotion").ToString.Trim) Then
                    AddInvalidRow(dataException, rowCount, $"{fullName}", dd("ANNUALPREMIUMafterpromotion").ToString.Trim, $"Invalid value in ANNUAL PREMIUM after promotion")
                    hasExceptions = True
                End If
            End If

            If Not isAmendUpdate Then
                If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                    AddInvalidRow(dataException, rowCount, $"{fullName}", "'empty value'", $"column/s cannot be empty, {emptyCol.ToString().Substring(0, emptyCol.Length - 1)}")

                    emptyCol.Clear()
                    hasExceptions = True
                End If
            End If

            Return hasExceptions
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region

#Region "Refund Validation"
    Public Shared Function ValidDateRefund(dd As DataRow, rowCount As Integer, dataException As DataTable, fullName As String, Optional isAmendUpdate As Boolean = False) As Boolean
        Try
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim hasExceptions As Boolean = False

            'Validating Refund
            For Each refId As Integer In tempIteration
                If Not String.IsNullOrEmpty(dd($"RefundinstructionEarningsID{refId}").ToString.Trim) Then
                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"Refundpaycode{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund paycode #{refId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"RefundAmount{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund Amount #{refId}, ")
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd($"RefundAmount{refId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"RefundAmount{refId}").ToString.Trim) Or ValidateAmoutValue(dd($"RefundAmount{refId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"RefundAmount{refId}").ToString.Trim, $"Incomplete Refund Transaction Details #{refId}: Invalid value in Refund Amount #{refId}")
                            hasExceptions = True
                        End If
                    End If


                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund Payout Date #{refId}, ")
                        End If

                    End If

                    If Not String.IsNullOrEmpty(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"RefundPayoutDate{refId}").ToString.Trim, $"Incomplete Refund Transaction Details #{refId}: Invalid Refund Payout Date #{refId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If
                ElseIf Not String.IsNullOrEmpty(dd($"RefundAmount{refId}").ToString.Trim) Then
                    If Not IsNumeric(dd($"RefundAmount{refId}").ToString.Trim) Or ValidateAmoutValue(dd($"RefundAmount{refId}").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"RefundAmount{refId}").ToString.Trim, $"Incomplete Refund Transaction Details #{refId}: Invalid value in Refund Amount #{refId}")
                        hasExceptions = True
                    End If

                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"Refundpaycode{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund paycode #{refId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"RefundinstructionEarningsID{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund Transaction ID #{refId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund Payout Date #{refId}, ")
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"RefundPayoutDate{refId}").ToString.Trim, $"Incomplete Refund Transaction Details #{refId}: Invalid Refund Payout Date #{refId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If

                ElseIf Not String.IsNullOrEmpty(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                    If Not ValidateDateFormat(dd($"RefundPayoutDate{refId}").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"RefundPayoutDate{refId}").ToString.Trim, $"Incomplete Refund Transaction Details #{refId}: Invalid Refund Payout Date #{refId} Date format, correct format: MM/dd/yyyy")
                        hasExceptions = True
                    End If

                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"Refundpaycode{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund paycode #{refId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"RefundinstructionEarningsID{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund Refund Transaction ID #{refId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"RefundAmount{refId}").ToString.Trim) Then
                            emptyCol.Append($"Refund Amount #{refId}, ")
                        End If
                    End If



                    If Not String.IsNullOrEmpty(dd($"RefundAmount{refId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"RefundAmount{refId}").ToString.Trim) Or ValidateAmoutValue(dd($"RefundAmount{refId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"RefundAmount{refId}").ToString.Trim, $"Incomplete Refund Transaction Details #{refId}: Invalid value in Refund Amount #{refId}")
                            hasExceptions = True
                        End If
                    End If
                End If

                If Not isAmendUpdate Then
                    If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                        dataException.Rows.Add(rowCount, $"{fullName}", "empty value", $"Incomplete Refund Transaction Details #{refId}: {emptyCol}")
                        emptyCol.Clear()
                        hasExceptions = True
                    End If

                End If

            Next

            Return hasExceptions
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region

#Region "Reinstruction Validation"
    Public Shared Function ValidateReinstructure(dd As DataRow, rowCount As Integer, dataException As DataTable, fullName As String, Optional isAmendUpdate As Boolean = False) As Boolean
        Try
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim hasExceptions As Boolean = False

            For Each reinsId As Integer In tempIteration
                If Not String.IsNullOrEmpty(dd($"ReintsructionID{reinsId}").ToString.Trim) Then

                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"Reinstructionpaycode{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reinstruction paycode #{reinsId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reintsructed amount #{reinsId}, ")
                        End If

                    End If


                    If Not String.IsNullOrEmpty(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"Reintsructedamount{reinsId}").ToString.Trim) Or ValidateAmoutValue(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"Reintsructedamount{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid value in Reintsructed amount #{reinsId}")
                            hasExceptions = True
                        End If
                    End If

                    'If Not isAmendUpdate Then
                    '    If String.IsNullOrEmpty(dd("Reintsructedamountperpayout1").ToString.Trim) Then
                    '        emptyCol.Append($"Reintsructed amount per payout #1, ")
                    '    End If
                    'End If



                    If Not String.IsNullOrEmpty(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Or ValidateAmoutValue(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid value in Reintsructed amount per payout #{reinsId}")
                            hasExceptions = True
                        End If
                    End If



                    If Not isAmendUpdate Then

                        If String.IsNullOrEmpty(dd($"TermsforReinstruction{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Terms for Reinstruction #{reinsId}, ")
                        End If
                    End If


                    If Not String.IsNullOrEmpty(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"StartdateforReinstruction{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid Startdate for Reinstruction #{reinsId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd($"EnddateforReinstruction{reinsId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"EnddateforReinstruction{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"EnddateforReinstruction{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid Enddate for Reinstruction #{reinsId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If

                ElseIf Not String.IsNullOrEmpty(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"Reinstructionpaycode{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reinstruction paycode #{reinsId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"ReintsructionID{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reintsruction Transaction #{reinsId}, ")
                        End If

                    End If

                    If Not IsNumeric(dd($"Reintsructedamount{reinsId}").ToString.Trim) Or ValidateAmoutValue(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                        AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"Reintsructedamount{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid value in Reintsructed amount #{reinsId}")
                        hasExceptions = True
                    End If

                    'If Not isAmendUpdate Then

                    '    If String.IsNullOrEmpty(dd("Reintsructedamountperpayout1").ToString.Trim) Then
                    '        emptyCol.Append($"Reintsructed amount per payout #1, ")
                    '    End If
                    'End If


                    If Not String.IsNullOrEmpty(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Or ValidateAmoutValue(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid value in Reintsructed amount per payout #{reinsId}")
                            hasExceptions = True
                        End If
                    End If



                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"TermsforReinstruction{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Terms for Reinstruction #{reinsId}, ")
                        End If
                    End If



                    If Not String.IsNullOrEmpty(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"StartdateforReinstruction{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid Startdate for Reinstruction #{reinsId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd($"EnddateforReinstruction{reinsId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"EnddateforReinstruction{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"EnddateforReinstruction{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid Enddate for Reinstruction #{reinsId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If

                    'ElseIf Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout1").ToString.Trim) Then


                    '    If Not isAmendUpdate Then
                    '        If String.IsNullOrEmpty(dd("Reinstructionpaycode1").ToString.Trim) Then
                    '            emptyCol.Append("Reinstruction paycode #1, ")
                    '        End If

                    '        If String.IsNullOrEmpty(dd("Reintsructedamount1").ToString.Trim) Then
                    '            emptyCol.Append($"Reintsructed amount #1, ")
                    '        End If
                    '    End If


                    '    If Not String.IsNullOrEmpty(dd("").ToString.Trim) Then
                    '        If Not IsNumeric(dd("Reintsructedamount1").ToString.Trim) Or ValidateAmoutValue(dd("Reintsructedamount1").ToString.Trim) Then
                    '            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Reintsructedamount1").ToString.Trim, "Incomplete Reinstructure Transaction #1 Details: Invalid value in Reintsructed amount #1")
                    '            hasExceptions = True
                    '        End If

                    '    End If

                    '    If Not IsNumeric(dd("Reintsructedamountperpayout1").ToString.Trim) Or ValidateAmoutValue(dd("Reintsructedamountperpayout1").ToString.Trim) Then
                    '        AddInvalidRow(dataException, rowCount, $"{fullName}", dd("Reintsructedamountperpayout1").ToString.Trim, "Incomplete Reinstructure Transaction #1 Details: Invalid value in Reintsructed amount per payout #1")
                    '        hasExceptions = True
                    '    End If


                    '    If Not isAmendUpdate Then
                    '        If String.IsNullOrEmpty(dd("TermsforReinstruction1").ToString.Trim) Then
                    '            emptyCol.Append($"Terms for Reinstruction #1, ")
                    '        End If
                    '    End If


                    '    If Not String.IsNullOrEmpty(dd("StartdateforReinstruction1").ToString.Trim) Then
                    '        If Not ValidateDateFormat(dd("StartdateforReinstruction1").ToString.Trim) Then
                    '            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("StartdateforReinstruction1").ToString.Trim, "Incomplete Reinstructure Transaction #1 Details: Invalid Startdate for Reinstruction #1 Date format, correct format: MM/dd/yyyy")
                    '            hasExceptions = True
                    '        End If
                    '    End If

                    '    If Not String.IsNullOrEmpty(dd("EnddateforReinstruction1").ToString.Trim) Then
                    '        If Not ValidateDateFormat(dd("EnddateforReinstruction1").ToString.Trim) Then
                    '            AddInvalidRow(dataException, rowCount, $"{fullName}", dd("EnddateforReinstruction1").ToString.Trim, "Incomplete Reinstructure Transaction #1 Details: Invalid Enddate for Reinstruction #1 Date format, correct format: MM/dd/yyyy")
                    '            hasExceptions = True
                    '        End If
                    '    End If

                ElseIf Not String.IsNullOrEmpty(dd($"TermsforReinstruction{reinsId}").ToString.Trim) Then
                    If Not isAmendUpdate Then
                        If String.IsNullOrEmpty(dd($"Reinstructionpaycode{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reinstruction paycode #{reinsId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"ReintsructionID{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reintsruction Transaction ID #{reinsId}, ")
                        End If

                        If String.IsNullOrEmpty(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                            emptyCol.Append($"Reintsructed amount #{reinsId}, ")
                        End If
                    End If


                    If Not String.IsNullOrEmpty(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"Reintsructedamount{reinsId}").ToString.Trim) Or ValidateAmoutValue(dd($"Reintsructedamount{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"Reintsructedamount{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid value in Reintsructed amount #{reinsId}")
                            hasExceptions = True
                        End If

                    End If

                    'If Not isAmendUpdate Then
                    '    If String.IsNullOrEmpty(dd("Reintsructedamountperpayout1").ToString.Trim) Then
                    '        emptyCol.Append($"Reintsructed amount per payout #1,")
                    '    End If
                    'End If


                    If Not String.IsNullOrEmpty(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Then
                        If Not IsNumeric(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Or ValidateAmoutValue(dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"Reintsructedamountperpayout{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid value in Reintsructed amount per payout #{reinsId}")
                            hasExceptions = True
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"StartdateforReinstruction{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"StartdateforReinstruction{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid Startdate for Reinstruction #{reinsId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd($"EnddateforReinstruction{reinsId}").ToString.Trim) Then
                        If Not ValidateDateFormat(dd($"EnddateforReinstruction{reinsId}").ToString.Trim) Then
                            AddInvalidRow(dataException, rowCount, $"{fullName}", dd($"EnddateforReinstruction{reinsId}").ToString.Trim, $"Incomplete Reinstructure Transaction #{reinsId} Details: Invalid Enddate for Reinstruction #{reinsId} Date format, correct format: MM/dd/yyyy")
                            hasExceptions = True
                        End If
                    End If
                End If
                If Not isAmendUpdate Then
                    If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                        dataException.Rows.Add(rowCount, $"{fullName}", "empty value", $"Incomplete Reinstructure Transaction #{reinsId} Details: {emptyCol}")
                        emptyCol.Clear()
                        hasExceptions = True
                    End If
                End If
            Next

            Return hasExceptions
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region

End Class
