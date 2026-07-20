Imports System.Runtime.ExceptionServices
Imports System.Text
Imports System.Windows.Documents
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar
Imports atlas.hmo.DataService
Imports Guna.UI2.WinForms.Enums
Imports Mysqlx.XDevAPI.Relational

Public Class ReportController
	Public Shared Async Function LoadCustomColumns() As Task(Of List(Of String))
		Try
			Using dSet As DataSet = Await ExecuteQueryAsync("SELECT * FROM tcustom_report_columns")
				Dim cols As New List(Of String)
				For Each dd As DataRow In dSet.Tables(0).Rows
					cols.Add(dd("ColNames").ToString.Trim)
				Next

				Return cols.ToList()
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Function GenerateReports(list As ListBox, year As String, status As String, memberType As String) As DataSet
		Try

			Dim cols = GenerateColumns(list)

			Dim reportGenearated As DataSet = LoadCustomQuery(cols, year, status, memberType)

			Return reportGenearated
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Private Shared Function GenerateColumns(list As ListBox) As String
		Try
			Dim colBuilder As New StringBuilder()
			Dim count As Integer = 0
			For itm As Integer = 0 To list.Items.Count - 1
				count = count + 1
				Dim cols As String = list.Items(itm.ToString)

				Dim newColName = ReportService.RenameReportColumns(cols)

				If list.Items.Count <> count Then
					colBuilder.Append($"a.{newColName.Replace("/", "").Replace("#", "").RemoveWhiteSpace},")
				Else
					colBuilder.Append($"a.{newColName.Replace("/", "").Replace("#", "").RemoveWhiteSpace}")
				End If

			Next

			Return colBuilder.ToString()
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Private Shared Function LoadCustomQuery(colNames As String, year As String, status As String, memberType As String) As DataSet
		Try
			Dim strQuery As New StringBuilder()

			If Not String.IsNullOrEmpty(status) And Not status = "All" Then
				strQuery.AppendLine($"AND en.`Status` = '{status}'")
			End If
			If Not String.IsNullOrEmpty(memberType) And Not memberType = "All" Then
				strQuery.AppendFormat($"AND en.`MemberType` = '{memberType}'")
			End If
			Using dSet As DataSet = ExecuteQuery($"
SET SESSION TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

		SELECT
			{colNames}
		FROM
			(
		SELECT
				en.UniqueId,
				en.PolicyNo,
				en.CardNo,
				en.EmployeeNo,
				en.LastName,
				en.FirstName,
				en.MiddleName,
				en.Extension,
				en.Gender,
				en.MemberType,
				en.BirthDate,
				en.Relationship,
				en.CivilStatus,
				en.Rank,
				en.AssignmentCategory,
				en.DateHired,
				en.RegDate,
				en.PlanDesignGroup,
				pi.MaxicarePlanDescription,
				en.CurrentEntity AS 'OriginalEntity',
				en.CurrentEntity,
				en.DateReported,
				en.DateEndorsedToMaxicare,
				en.DateReceivedFromMaxicare,
				en.UEFRemarksEndorsment,
				pi.EECPSharing,
				en.RegDate AS 'EffectivityDate',
				en.OriginalExpiryDate,
				IF(pu.CancellationDate IS NOT NULL AND pu.CancellationDate <> '', pu.CancellationDate, ac.CancellationDate) AS 'Cancellationdate',
				ac.Offboardingdate,
				ac.DatereportedToMaxicare,
				ac.DateReceivedFromMaxicareoffboardingcancellation,
				ac.UEFRemarksendorsmentofoffboardingorcancellation,
				DATE_FORMAT(IF(DATE(FinalEndDateFFP) IS NULL, STR_TO_DATE(FinalEndDateFFP,'%m/%d/%Y'), DATE(FinalEndDateFFP)), '%m/%d/%Y') AS 'FinalEndDateFFP',
				pi.NoOfMonths,
				FORMAT(COALESCE(TRIM(REPLACE(pi.AnnualPremium,',','')),0), 2) AS AnnualPremium,
				pi.PremiumPerMonth,
				FORMAT(COALESCE(pi.ProratedPremiumperannumbeforepromotion,0),2) AS ProratedPremiumperannumbeforepromotion,
				pi.PercentageSharingEmployeepaidbeforepromotion,
				FORMAT(COALESCE(pi.Premiumfordeductionbeforepromotion,0),2) AS Premiumfordeductionbeforepromotion,
				FORMAT(COALESCE(pi.MonthlyPremiumbeforepromotion,0),2) AS 'Deductionperpayout',
				pi.EarningsIDbeforePromotion AS	 'TransactionIDbeforepromotion',
				pi.Terms,
				pi.StartDatebeforepromotion,
				pi.EndDatebeforepromotion,
				pi.Percentagesharingcompanypaidbeforepromotion,
				pi.CompanyPaidamountbeforepromotion,
				pu.PromotedToLevel,
				pu.PromotionDate,
				pu.DateEndorsedToMaxicare AS 'DateEndorsedToMaxicarepromotion',
				pu.DateReceivedFromMaxicare AS 'DateReceivedFromMaxicarepromotion',
				pu.UEFRemarksForPromotrion AS 'UEFRemarksForPromotion',
				pu.OriginalExpiryDateAfterPromotion,
				ac.Cancellationdateafterpromotion,
				ac.Offboardingdateafterpromotion,
				ac.Datereportedafterpromotion,
				DATE_FORMAT(IF(DATE(pi.FinalenddateFFPpromotion) IS NULL, STR_TO_DATE(pi.FinalenddateFFPpromotion,'%m/%d/%Y'), DATE(pi.FinalenddateFFPpromotion)), '%m/%d/%Y') 'FinalenddateFFPpromotion',
				pi.NoOfMonthsAfterPromotion,
				pi.ANNUALPREMIUMafterpromotion,
				pi.PremiumPerMonthafterPromotion,
				pi.ProratedPremiumPerAnnumAfterPromotion,
				pi.Percentagesharingafterpromotion,
				pi.PremiumforDeductionafterpromotion,
				pi.MONTHLYPREMIUMafterpromotion,
				pi.EarningsIDafterPromotion AS 'TransactionIDafterpromotion',
				pi.Percentagesharingcompanypaidafterpromotion,
				pi.Companypaidamountafterpromotion,
				FORMAT(COALESCE(pi.Totalamountpaid,0), 2) 'Totalamountpaid',
				FORMAT(COALESCE(pi.TotalPremiumforDeductions,0), 2) 'TotalPremiumforDeductions',
				FORMAT(COALESCE(pi.TotalProratedPremiumperAnnum,0), 2) 'TotalProratedPremiumperAnnum',
				pi.StopDeductionInstruction,
				pi.RefundinstructionEarningsID1 AS 'RefundTransactionID1',
				pi.RefundAmount1,
				pi.RefundPayoutDate1,
				pi.RefundinstructionEarningsID2 AS 'RefundTransactionID2',
				pi.RefundAmount2,
				pi.RefundPayoutDate2,
				pi.RefundinstructionEarningsID3 AS 'RefundTransactionID3',
				pi.RefundAmount3,
				pi.RefundPayoutDate3,
				pi.RefundinstructionEarningsID4 AS 'RefundTransactionID4',
				pi.RefundAmount4,
				pi.RefundPayoutDate4,
				pi.RefundinstructionEarningsID5 AS 'RefundTransactionID5',
				pi.RefundAmount5,
				pi.RefundPayoutDate5,
				pi.ReintsructionID1 AS 'ReinstructionTransactionID1',
				pi.Reintsructedamount1,
				pi.Reintsructedamountperpayout1,
				pi.TermsforReinstruction1,
				pi.StartdateforReinstruction1,
				pi.EnddateforReinstruction1,
				pi.ReintsructionID2 AS 'ReinstructionTransactionID2',
				pi.Reintsructedamount2,
				pi.Reintsructedamountperpayout2,
				pi.TermsforReinstruction2,
				pi.StartdateforReinstruction2,
				pi.EnddateforReinstruction2,
				pi.ReintsructionID3 AS 'ReinstructionTransactionID3',
				pi.Reintsructedamount3,
				pi.Reintsructedamountperpayout3,
				pi.TermsforReinstruction3,
				pi.StartdateforReinstruction3,
				pi.EnddateforReinstruction3,
				pi.ReintsructionID4 AS 'ReinstructionTransactionID4',
				pi.Reintsructedamount4,
				pi.Reintsructedamountperpayout4,
				pi.TermsforReinstruction4,
				pi.StartdateforReinstruction4,
				pi.EnddateforReinstruction4,
				pi.ReintsructionID5 AS 'ReinstructionTransactionID5',
				pi.Reintsructedamount5,
				pi.Reintsructedamountperpayout5,
				pi.TermsforReinstruction5,
				pi.StartdateforReinstruction5,
				pi.EnddateforReinstruction5,
				FORMAT(COALESCE(pi.TotalReinstructionAmount,0), 2) AS TotalReinstructionAmount,
				FORMAT(COALESCE(pi.BalanceAmount,0), 2) AS 'TotalPremiumBalance',
				FORMAT(COALESCE(pi.TotalCompanyPaidAmount,0), 2) AS TotalCompanyPaidAmount,
				pu.Remarks AS 'Remarksforpromotion',
				ac.Remarksforoffboardingcancellation,
				pi.Remarksfordeduction,
				en.Location,
				en.EmployeeEmail,
				en.SupervisorEmail,
				en.EnrolledBy,
				en.EnrolledBy AS 'CreatedBy',
				en.`Status`,
				en.PlanDesignGroupId,
				pu.NewMBLAfterPromotion
			FROM tenrollment en
			LEFT JOIN tpayroll_input pi ON TRIM(pi.UniqueID) = TRIM(en.UniqueId) AND TRIM(pi.PolicyNo) = TRIM(en.PolicyNo)
			LEFT JOIN tplan_upgrade pu ON TRIM(pu.UniqueId) = TRIM(en.UniqueId) AND TRIM(pu.PolicyNo) = TRIM(en.PolicyNo)
			LEFT JOIN tattrition_and_cancelation ac ON TRIM(ac.UniqueID) = TRIM(en.UniqueId) AND TRIM(ac.PolicyNo) = TRIM(en.PolicyNo)
			WHERE YEAR(en.DateReported) = '{year}' {strQuery}
			)a;
			
			COMMIT;")

				Return dSet
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function CheckExisting(reportName As String) As Task(Of Boolean)
		Try
			Dim reportSet = Await ExecuteQueryAsync($"SELECT * FROM tcustom_report WHERE ReportName = '{reportName}'")
			If reportSet.Tables(0).Rows.Count() <> 0 Then
				Return True
			End If

			Return False
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function SaveReport(reportName As String, listItem As List(Of String)) As Task
		Try
			Dim insert As New StringBuilder
			Dim count As Integer = 0
			If listItem.Count <> 0 Then

				Dim reportId = Await ExecuteScalar($"INSERT INTO tcustom_report(ReportName, CreatedBy) VALUES ('{reportName}', '{frmLogin.LoginInfo.EmpName}'); SELECT LAST_INSERT_ID();")

				For Each itm In listItem.ToList()
					count += 1
					Dim cols As String = itm

					insert.AppendLine($"INSERT INTO tcustom_report_items(ID_Custom_Report, Names) VALUES('{reportId}', '{cols}');")
				Next

				Await ExecuteNonQueryAsync($"{insert.ToString}")
				insert.Clear()
			End If

		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function UpdateReport(reportName As String, listItem As List(Of String)) As Task
		Try
			Dim insert As New StringBuilder
			Dim count As Integer = 0

			If listItem.Count <> 0 Then
				Dim reportSet = Await ExecuteQueryAsync($"SELECT * FROM tcustom_report WHERE TRIM(ReportName) = '{reportName}'")
				Dim reportId = String.Empty

				For Each dd As DataRow In reportSet.Tables(0).Rows
					reportId = dd.Item("ID").ToString.Trim
				Next

				'Remove Existing Items
				Await ExecuteNonQueryAsync($"DELETE FROM tcustom_report_items WHERE ID_Custom_Report = {reportId}")

				'Re insert items
				For Each itm In listItem.ToList()
					count += 1
					Dim cols As String = itm

					insert.AppendLine($"INSERT INTO tcustom_report_items(ID_Custom_Report, Names) VALUES('{reportId}', '{cols}');")
				Next

				Await ExecuteNonQueryAsync($"{insert.ToString()}")
				insert.Clear()
			End If
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function RemoveReport(reportName As String) As Task
		Try
			Dim reportSet = Await ExecuteQueryAsync($"SELECT * FROM tcustom_report WHERE TRIM(ReportName) = '{reportName}'")
			Dim reportId = String.Empty

			For Each dd As DataRow In reportSet.Tables(0).Rows
				reportId = dd.Item("ID").ToString.Trim
			Next

			Await ExecuteNonQueryAsync($"DELETE FROM tcustom_report WHERE ID = {reportId}")
			'Removing items
			Await ExecuteNonQueryAsync($"DELETE FROM tcustom_report_items WHERE ID_Custom_Report = {reportId}")

		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function LoadCustomReportName(cboItem As ComboBox) As Task
		Try
			cboItem.Items.Clear()
			Using dSet As DataSet = Await ExecuteQueryAsync($"SELECT ReportName FROM tcustom_report")
				cboItem.Items.Add("")
				If dSet.Tables(0).Rows.Count <> 0 Then
					Dim items = dSet.Tables(0).AsEnumerable().Select(Function(d) DirectCast(d(0).ToString(), Object)).ToArray

					cboItem.Items.AddRange(items)
				End If
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function LoadListItem(reportName As String, listItem As ListBox) As Task
		Try
			Using dReport As DataSet = Await ExecuteQueryAsync($"SELECT ID FROM tcustom_report WHERE TRIM(ReportName) = '{reportName}'")
				Dim reportsId = dReport.Tables(0).AsEnumerable().FirstOrDefault

				Using dColItems As DataSet = Await ExecuteQueryAsync($"SELECT Names from tcustom_report_items WHERE ID_Custom_Report = {reportsId("ID")}")

					Dim items = dColItems.Tables(0).AsEnumerable().Select(Function(d) DirectCast(d(0).ToString(), Object)).ToArray
					Dim newCol As New List(Of String)

					For Each col In items
						Dim newColumns = ReportService.RenameReportColumns(col)
						newCol.Add(newColumns)
					Next

					listItem.Items.AddRange(newCol.ToArray())
				End Using
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

#Region "Email Report"
	Public Shared Async Function LoadEmail(cbortype As String, startDate As DateTime, endDate As DateTime) As Task(Of DataTable)
		Dim dEmailPolicyNotNullSet As New DataSet
		Dim dEmailPolicyNullSet As New DataSet

		Dim dEmailAmendmentPolicyNotNullSet As New DataSet
		Dim dEmailAmendmentPolicyNullSet As New DataSet

		Dim dEmailFilterSet As New DataSet
		Dim dEmailAmendment As New DataSet

		Dim dEmailPayrollInput As New DataSet
		Dim dEmailPayrollInputModified As New DataSet
		Try
			Dim dEmailAmendFilterSet As New DataSet

			Dim reportTable As New DataTable
			'Add columns
			If reportTable.Columns.Count = 0 Then
				reportTable.Columns.Add("UniqueID")
				reportTable.Columns.Add("PolicyNo")
				reportTable.Columns.Add("CardNo")
				reportTable.Columns.Add("EID")
				reportTable.Columns.Add("LastName")
				reportTable.Columns.Add("FirstName")
				reportTable.Columns.Add("MemberType")
				reportTable.Columns.Add("Title")
				reportTable.Columns.Add("EmailType")
				reportTable.Columns.Add("UploadedDate")
				reportTable.Columns.Add("UploadedBy")
				'reportTable.Columns.Add("ModifiedDate")
				'reportTable.Columns.Add("ModifiedBy")
				reportTable.Columns.Add("EmailCreatedDate")
				reportTable.Columns.Add("EmailSendDate")
				reportTable.Columns.Add("Receiver")
				reportTable.Columns.Add("CC")
			End If

			'Clear columns and row first
			'reportTable.Columns.Clear()
			reportTable.Rows.Clear()

			Dim curDate As DateTime = startDate

			Dim daysCount As Integer = 0

			If cbortype = "Enrollment" Then



				dEmailFilterSet = Await ExecuteQueryAsync($"SELECT DATE(DateReported) AS 'CreatedDate' FROM tenrollment 
WHERE DATE(DateReported) BETWEEN '{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}' AND '{Convert.ToDateTime(endDate).Date.ToString("yyyy-MM-dd")}' GROUP BY DATE(DateReported)")

				dEmailAmendFilterSet = Await ExecuteQueryAsync($"SELECT DATE(DateReported) AS 'CreatedDate' FROM tamendment WHERE DATE(DateReported) BETWEEN '{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}' AND '{Convert.ToDateTime(endDate).Date.ToString("yyyy-MM-dd")}'
GROUP BY DATE(DateReported)")


			End If

			If cbortype = "Payroll Input" Then
				'dEmailFilterSet = Await ExecuteQueryAsync($"SELECT DATE(CreatedDate) AS 'CreatedDate' FROM temailqueues 
				'WHERE DATE(CreatedDate) >= '{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}' AND DATE(CreatedDate) <= '{Convert.ToDateTime(endDate).Date.ToString("yyyy-MM-dd")}' GROUP BY DATE(CreatedDate)")

				dEmailPayrollInput = Await ExecuteQueryAsync(PayrollInputEmailQuery(Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd"), Convert.ToDateTime(endDate).ToString("yyyy-MM-dd")))

				If dEmailPayrollInput.Tables(0).Rows.Count <> 0 Then

					For Each dd As DataRow In dEmailPayrollInput.Tables(0).Rows
						reportTable.Rows.Add(dd.ItemArray)
					Next

				End If

				'If dEmailPayrollInput.Tables(0).Rows.Count = 0 Then
				'	dEmailPayrollInputModified = Await ExecuteQueryAsync(PayrollInputEmailQueryModified(Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd"), Convert.ToDateTime(endDate).ToString("yyyy-MM-dd")))

				'	If dEmailPayrollInputModified.Tables(0).Rows.Count <> 0 Then
				'		For Each dd As DataRow In dEmailPayrollInputModified.Tables(0).Rows
				'			reportTable.Rows.Add(dd.ItemArray)
				'		Next
				'	End If
				'End If

				Return reportTable
			End If

			If cbortype = "Plan Upgrade" Then

				Dim puEmail = Await ExecuteQueryAsync(PlanupgradeEmailReportQuery(Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd"), Convert.ToDateTime(endDate).ToString("yyyy-MM-dd")))

				If puEmail.Tables(0).Rows.Count <> 0 Then

					For Each dd As DataRow In puEmail.Tables(0).Rows
						reportTable.Rows.Add(dd.ItemArray)
					Next

				End If

				Return reportTable

			End If

			While (startDate <= endDate)
				Dim dates As Date
				dates = curDate.AddDays(daysCount).Date.ToString("yyyy-MM-dd")

				Select Case cbortype
					Case "Enrollment"
						If dEmailFilterSet.Tables(0).Rows.Count <> 0 Then
							Dim hasDateSet = dEmailFilterSet.Tables(0).AsEnumerable.Where(Function(x) x("CreatedDate") = Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")).FirstOrDefault
							Dim hasAmendSet = dEmailAmendFilterSet.Tables(0).AsEnumerable.Where(Function(x) x("CreatedDate") = Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")).FirstOrDefault

							If Not hasDateSet Is Nothing Or Not hasAmendSet Is Nothing Then

								dEmailPolicyNotNullSet = Await ExecuteQueryAsync(EnrollmentPolicyNoNotNullEmailQuery(Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")))
								dEmailPolicyNullSet = Await ExecuteQueryAsync(EnrollmentPolicyNoNullEmailQuery(Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")))

								dEmailAmendmentPolicyNotNullSet = Await ExecuteQueryAsync(AmendmentPolicyNotNullEmailQuery(Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")))
								dEmailAmendmentPolicyNullSet = Await ExecuteQueryAsync(AmendmentPolicyNullEmailQuery(Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")))

								If dEmailPolicyNotNullSet.Tables(0).Rows.Count <> 0 Then
									For Each dd As DataRow In dEmailPolicyNotNullSet.Tables(0).Rows
										reportTable.Rows.Add(dd.ItemArray)
									Next
								End If

								If dEmailPolicyNullSet.Tables(0).Rows.Count <> 0 Then
									For Each dd As DataRow In dEmailPolicyNullSet.Tables(0).Rows
										reportTable.Rows.Add(dd.ItemArray)
									Next
								End If

								'for amendments
								If dEmailAmendmentPolicyNotNullSet.Tables(0).Rows.Count <> 0 Then
									For Each dd As DataRow In dEmailAmendmentPolicyNotNullSet.Tables(0).Rows
										reportTable.Rows.Add(dd.ItemArray)
									Next
								End If

								If dEmailAmendmentPolicyNullSet.Tables(0).Rows.Count <> 0 Then
									For Each dd As DataRow In dEmailAmendmentPolicyNullSet.Tables(0).Rows
										reportTable.Rows.Add(dd.ItemArray)
									Next
								End If

							End If

						End If

						'Case "Payroll Input"

						'	If dEmailFilterSet.Tables(0).Rows.Count <> 0 Then

						'		Dim hasDateSet = dEmailFilterSet.Tables(0).AsEnumerable.Where(Function(x) x("CreatedDate") = Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")).FirstOrDefault

						'		If Not hasDateSet Is Nothing Then
						'			dEmailPayrollInput = Await ExecuteQueryAsync(PayrollInputEmailQuery(Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")))

						'			If dEmailPayrollInput.Tables(0).Rows.Count <> 0 Then

						'				For Each dd As DataRow In dEmailPayrollInput.Tables(0).Rows
						'					reportTable.Rows.Add(dd.ItemArray)
						'				Next

						'			End If
						'		End If

						'	End If
				End Select

				If dates = endDate.Date.ToString("yyyy-MM-dd") Then
					Exit While
				Else
					daysCount += 1 'generate count for dates variables
				End If

			End While

			Return reportTable
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		Finally
			dEmailPolicyNotNullSet.Tables().Clear()
			dEmailPolicyNullSet.Tables().Clear()
			dEmailAmendmentPolicyNotNullSet.Tables().Clear()
			dEmailAmendmentPolicyNullSet.Tables().Clear()
			dEmailFilterSet.Tables().Clear()
			dEmailAmendment.Tables().Clear()
			dEmailPayrollInput.Tables().Clear()
		End Try
	End Function

	Private Shared Function EnrollmentPolicyNoNotNullEmailQuery(startDate As String) As String
		Return $"
SET @DateFrom = DATE('{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}');

select 
en.UniqueID, 
en.PolicyNo, 
en.CardNo,  
en.EmployeeNo, 
en.LastName, 
en.FirstName, 
en.MemberType, 
eq.Title,
eq.Sender AS 'EmailType',
DATE_FORMAT(en.DateReported, '%m-%d-%Y %h:%i %p') AS 'UploadedDate', 
en.EnrolledBy AS 'UploadedBy', 
DATE_FORMAT(eq.CreatedDate, '%m-%d-%Y %h:%i %p') AS 'EmailCreatedDate', 
DATE_FORMAT(eq.DateSend, '%m-%d-%Y %h:%i %p') AS 'EmailSendDate', 
eq.Receiver, 
eq.CC
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci AND
CAST( TRIM( eq.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci AND
CAST( TRIM( REPLACE(eq.CardNo,' ', '' )) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( REPLACE(en.CardNo,' ', '')) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE 
en.Action <> 'Amendment Add' 
and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment  <> 'Regular Employee RF'
AND eq.Sender <> 'Sixth Month Notification'
AND eq.PolicyNo IS NOT NULL"
	End Function

	Private Shared Function EnrollmentPolicyNoNullEmailQuery(startDate As String) As String
		Return $"
SET @DateFrom = DATE('{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}');

SELECT 
a.UniqueID, 
a.PolicyNo, 
a.CardNo,  
a.EmployeeNo, 
a.LastName, 
a.FirstName, 
a.MemberType, 
a.Title,
a.Sender AS 'EmailType',
DATE_FORMAT(en.DateReported, '%m-%d-%Y %h:%i %p') AS 'UploadedDate', 
a.EnrolledBy AS 'UploadedBy', 
DATE_FORMAT(a.CreatedDate, '%m-%d-%Y %h:%i %p') AS 'EmailCreatedDate', 
DATE_FORMAT(a.DateSend, '%m-%d-%Y %h:%i %p') AS 'EmailSendDate', 
a.Receiver, 
a.CC
FROM (
select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'active' 
and en.Action <> 'Amendment Add' 
and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment  <> 'Regular Employee RF'
AND eq.Sender <> 'Sixth Month Notification'
AND eq.PolicyNo IS NULL

UNION ALL

select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC ,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'inactive' 
and en.Action <> 'Amendment Add' 
and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment  <> 'Regular Employee RF'
AND eq.Sender <> 'Sixth Month Notification'
AND eq.PolicyNo IS NULL

UNION ALL

select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC ,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'attrited' 
and en.Action <> 'Amendment Add' 
and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment  <> 'Regular Employee RF'
AND eq.Sender <> 'Sixth Month Notification'
AND eq.PolicyNo IS NULL

UNION ALL

select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC ,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'cancelled' 
and en.Action <> 'Amendment Add' 
and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment  <> 'Regular Employee RF'
AND eq.Sender <> 'Sixth Month Notification'
AND eq.PolicyNo IS NULL

) a INNER JOIN tenrollment en on TRIM(en.UniqueId) = TRIM(a.UniqueID) and TRIM(en.PolicyNo) = TRIM(a.PolicyNo) and TRIM(en.CardNo) = TRIM(a.CardNo) and DATE(en.DateReported) = DATE(a.CreatedDate)
where en.Action <> 'Amendment Add' AND a.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE', '>') 
AND en.UEFRemarksEndorsment <> 'Regular Employee RF'"
	End Function

	Private Shared Function AmendmentPolicyNotNullEmailQuery(startDate As String) As String
		Return $"
SET @DateFrom = DATE('{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}');

SELECT 
en.UniqueID, 
en.PolicyNo, 
en.CardNo,  
en.EmployeeNo, 
en.LastName, 
en.FirstName, 
en.MemberType, 
eq.Title,
eq.Sender AS 'EmailType',
-- en.DateModified AS 'UploadedDate', 
-- en.ModifiedBy AS 'UploadedBy', 
am.DateReported AS 'UploadedDate',
am.ReportedBy  AS 'UploadedBy',
eq.CreatedDate AS 'EmailCreatedDate', 
eq.DateSend AS 'EmailSendDate', 
eq.Receiver, 
eq.CC
FROM temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci AND
CAST( TRIM( eq.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci AND
CAST( TRIM( eq.CardNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.CardNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
INNER JOIN(
SELECT UniqueId, `PolicyNo(Current)`, PolicyNo,  `CardNo(Current)`, CardNo, MAX(DateReported) AS 'DateReported', ReportedBy FROM tamendment am
WHERE UEFRemarksEndorsment = 'Regular Employee RF' 
AND `PolicyNo(Current)` IS NOT NULL
AND Action = 'Amendment Update'
AND DATE(DateReported) = @DateFrom
GROUP BY UniqueId, `PolicyNo(Current)`, PolicyNo,  `CardNo(Current)`, CardNo, ReportedBy) am 
ON CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( am.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
 AND
 CASE WHEN am.PolicyNo <> '' THEN
 		-- TRIM(eq.PolicyNo) = TRIM(am.PolicyNo)
 		CAST( TRIM( eq.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( am.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
 	ELSE
 		-- TRIM(eq.PolicyNo) = TRIM(am.`PolicyNo(Current)`)
 				CAST( TRIM( eq.PolicyNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( am.`PolicyNo(Current)` ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
 
 END AND
 CASE WHEN am.CardNo <> '' THEN
 		-- TRIM(eq.CardNo) = TRIM(am.CardNo)
 		
 		CAST( TRIM( eq.CardNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( am.CardNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
 	ELSE
 		-- TRIM(eq.CardNo) = TRIM(am.`CardNo(Current)`)
 				CAST( TRIM( eq.CardNo ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( am.`CardNo(Current)` ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
 END
WHERE eq.PolicyNo IS NOT NULL AND
eq.CardNo IS NOT NULL AND
eq.FileName = 'Amendment_Update_Template' AND
en.UEFRemarksEndorsment = 'Regular Employee RF' AND

eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE', '>') AND
DATE(eq.CreatedDate) = @DateFrom"
	End Function

	Private Shared Function AmendmentPolicyNullEmailQuery(startDate As String) As String
		Return $"
SET @DateFrom = DATE('{Convert.ToDateTime(startDate).Date.ToString("yyyy-MM-dd")}');

SELECT 
a.UniqueID, 
a.PolicyNo, 
a.CardNo,  
a.EmployeeNo, 
a.LastName, 
a.FirstName, 
a.MemberType, 
a.Title,
a.Sender AS 'EmailType',
-- en.DateModified AS 'UploadedDate', 
-- en.ModifiedBy AS 'UploadedBy', 
am.DateReported AS 'UploadedDate',
am.ReportedBy  AS 'UploadedBy',
a.CreatedDate AS 'EmailCreatedDate', 
a.DateSend AS 'EmailSendDate', 
a.Receiver, 
a.CC
FROM (
select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.DateModified, en.ModifiedBy, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'active' 
and eq.FileName = 'Amendment_Update_Template'
-- and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment = 'Regular Employee RF'
AND eq.PolicyNo IS NULL
AND eq.CardNo IS NULL

UNION ALL

select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.DateModified, en.ModifiedBy, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'inactive' 
and eq.FileName = 'Amendment_Update_Template'
-- and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom  
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment = 'Regular Employee RF'
AND eq.PolicyNo IS NULL
AND eq.CardNo IS NULL

UNION ALL

select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.DateModified, en.ModifiedBy, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC ,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'attrited' 
and eq.FileName = 'Amendment_Update_Template'
-- and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment = 'Regular Employee RF'
AND eq.PolicyNo IS NULL
AND eq.CardNo IS NULL

UNION ALL

select en.UniqueID, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName, en.MemberType, eq.Title, en.DateReported, en.DateModified, en.ModifiedBy, en.EnrolledBy, eq.CreatedDate, eq.DateSend, eq.Receiver, eq.CC ,
eq.Sender
from temailqueues eq
INNER JOIN tenrollment en on CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci
WHERE LOWER(en.`Status`) = 'cancelled' 
and eq.FileName = 'Amendment_Update_Template'
-- and DATE(en.DateReported) <= (eq.CreatedDate) 
and DATE(eq.CreatedDate) =  @DateFrom 
AND eq.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE')
AND en.UEFRemarksEndorsment = 'Regular Employee RF'
AND eq.PolicyNo IS NULL
AND eq.CardNo IS NULL

) a INNER JOIN tenrollment en on TRIM(en.UniqueId) = TRIM(a.UniqueID) and TRIM(en.PolicyNo) = TRIM(a.PolicyNo) and TRIM(en.CardNo) = TRIM(a.CardNo)
INNER JOIN
(
	SELECT 
	c.UniqueId, 
	c.PolicyNo, 
	c.CardNo,
	c.DateReported,
	c.ReportedBy
	FROM 
	(
	SELECT en.UniqueId, 
	en.PolicyNo, 
	en.CardNo,
	am.DateReported,
	am.ReportedBy
	FROM tamendment am
	INNER JOIN tenrollment en ON TRIM(am.UniqueId) = TRIM(en.UniqueId)
	WHERE LOWER(en.`Status`) = 'active' AND
	en.UEFRemarksEndorsment = 'Regular Employee RF' AND 
	CASE WHEN am.`PolicyNo` IS NOT NULL OR am.`PolicyNo` <> '' THEN
	TRIM(am.PolicyNo) IS NULL OR TRIM(am.PolicyNo)  = ''
	ELSE
	TRIM(am.`PolicyNo(Current)`) IS NOT NULL
	END AND
	
	DATE(am.DateReported) = @DateFrom AND
	am.Action = 'Amendment Update'
	
	UNION ALL
	
	SELECT en.UniqueId, 
	en.PolicyNo, 
	en.CardNo,
	am.DateReported,
	am.ReportedBy
	FROM tamendment am
	INNER JOIN tenrollment en ON TRIM(am.UniqueId) = TRIM(en.UniqueId)
	WHERE LOWER(en.`Status`) = 'attrited' AND
	en.UEFRemarksEndorsment = 'Regular Employee RF' AND
	CASE WHEN am.`PolicyNo` IS NOT NULL OR am.`PolicyNo` <> '' THEN
	TRIM(am.PolicyNo) IS NULL OR TRIM(am.PolicyNo)  = ''
	ELSE
	TRIM(am.`PolicyNo(Current)`) IS NOT NULL
	END AND
	
	DATE(am.DateReported) = @DateFrom AND
	am.Action = 'Amendment Update'
	
	UNION ALL
	
	SELECT en.UniqueId, 
	en.PolicyNo, 
	en.CardNo,
	am.DateReported,
	am.ReportedBy
	FROM tamendment am
	INNER JOIN tenrollment en ON TRIM(am.UniqueId) = TRIM(en.UniqueId)
	WHERE LOWER(en.`Status`) = 'inactive' AND
	en.UEFRemarksEndorsment = 'Regular Employee RF' AND
	CASE WHEN am.`PolicyNo` IS NOT NULL OR am.`PolicyNo` <> '' THEN
	TRIM(am.PolicyNo) IS NULL OR TRIM(am.PolicyNo)  = ''
	ELSE
	TRIM(am.`PolicyNo(Current)`) IS NOT NULL
	END AND
	
	DATE(am.DateReported) = @DateFrom AND
	am.Action = 'Amendment Update'
	UNION ALL
	
	SELECT en.UniqueId, 
	en.PolicyNo, 
	en.CardNo,
	am.DateReported,
	am.ReportedBy
	FROM tamendment am
	INNER JOIN tenrollment en ON TRIM(am.UniqueId) = TRIM(en.UniqueId)
	WHERE LOWER(en.`Status`) = 'cancelled' AND
	en.UEFRemarksEndorsment = 'Regular Employee RF' AND
	CASE WHEN am.`PolicyNo` IS NOT NULL OR am.`PolicyNo` <> '' THEN
	TRIM(am.PolicyNo) IS NULL OR TRIM(am.PolicyNo)  = ''
	ELSE
	TRIM(am.`PolicyNo(Current)`) IS NOT NULL
	END AND
	
	DATE(am.DateReported) = @DateFrom AND
	am.Action = 'Amendment Update'
	
	) c
) am ON TRIM(am.UniqueID) = TRIM(a.UniqueID) AND TRIM(am.PolicyNo) = TRIM(a.PolicyNo)
WHERE 
-- en.Action <> 'Amendment Add' AND 
a.Title NOT IN('HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE', '>')"
	End Function

	Private Shared Function PayrollInputEmailQuery(startDate As String, endDate As String) As String
		Return $"

SET @DateFrom = '{startDate}';
SET @DateTo = '{endDate}';

SELECT
		d.UniqueID,
		ee.PolicyNo,
		ee.CardNo,
		ee.EmployeeNo AS 'EID',
		ee.LastName,
		ee.FirstName,
		ee.MemberType,
		d.Title,
		d.Sender AS 'EmailType',
		DATE_FORMAT(d.CreatedDate, '%m-%d-%Y %h:%i %p')  AS 'UploadedDate',  
		d.UploadedBy,
		DATE_FORMAT(d.EmailCreated,'%m-%d-%Y %h:%i %p') as EmailCreated,
		DATE_FORMAT(d.EmailSendDate,'%m-%d-%Y %h:%i %p') as EmailSendDate,
		d.Receiver,
		d.CC
FROM
    (
    SELECT
        MAX( b.ID ) AS 'ID',
        b.UniqueID,
        b.MemberType,
        b.Title,
				b.Sender,
        b.CreatedDate,
        b.UploadedBy,
        b.EmailCreated,
        b.EmailSendDate,
        b.Receiver,
        b.CC 
    FROM
        (
        SELECT
            a.ID,
            a.UniqueId AS 'UniqueID',
            en.MemberType,
            eq.Title,
						eq.Sender,
            a.CreatedDate,
            a.CreatedBy AS 'UploadedBy',
            eq.CreatedDate AS 'EmailCreated',
            eq.DateSend AS 'EmailSendDate',
            eq.Receiver,
            eq.CC 
        FROM
            (
            SELECT
                e.ID,
                e.UniqueID,
                p.CreatedBy,
                MAX(CONVERT ( p.CreatedDate, datetime )) AS 'CreatedDate'
            FROM
                tpayroll_input p
                INNER JOIN tenrollment e ON TRIM( e.EmployeeNo ) = TRIM( p.EmployeeNo ) 
            WHERE
								p.SubAction IS NOT NULL 
                AND e.MemberType = 'Principal' 
            GROUP BY
                e.ID,
                e.UniqueId,
                p.CreatedBy
            ) a
            INNER JOIN tenrollment en ON TRIM( en.UniqueId ) = TRIM( a.UniqueID )
            INNER JOIN temailqueues eq ON CAST( TRIM( eq.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( en.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci 
        WHERE
            eq.Title IN ( 'HMO DEDUCTION', 'HMO REFUND', 'HMO DEDUCTION UPDATE' ) 
            AND DATE( eq.CreatedDate ) BETWEEN @DateFrom AND @DateTo
        ) b 
    GROUP BY
        b.UniqueID,
        b.MemberType,
        b.Title,
				b.Sender,
        b.CreatedDate,
        b.UploadedBy,
        b.EmailCreated,
        b.EmailSendDate,
        b.Receiver,
        b.CC 
    ) d
    INNER JOIN tenrollment ee ON d.ID = ee.ID ORDER BY d.EmailCreated"
	End Function


	Private Shared Function PlanupgradeEmailReportQuery(startDate As String, endDate As String) As String


		Return $"

SET @DateFrom = '{startDate}';
SET @DateTo = '{endDate}';

select 
em.UniqueId,
em.PolicyNo,
em.CardNo,
p.EmployeeNo,
p.LastName,
p.FirstName,
'Principal' as MemberType,
em.Title,
em.Sender as EmailType,
DATE_FORMAT(p.DateReported,'%m-%d-%Y %h:%i %p') as UploadedDate,
p.UploadedBy,
DATE_FORMAT(em.CreatedDate,'%m-%d-%Y %h:%i %p') as DateEmailCreated,
DATE_FORMAT(em.DateSend,'%m-%d-%Y %h:%i %p') as DateEmailSent,
em.Receiver,
em.CC
from temailqueues em
INNER JOIN tplan_upgrade p on CAST( TRIM( p.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci = CAST( TRIM( em.UniqueId ) AS CHAR ( 50 ) CHARACTER SET utf8 ) COLLATE utf8_general_ci  

where 1=1 
AND Title <> 'Update Amount' 
AND (TRIM(Title) = 'HMO Maximum Benefit Limit' or TRIM(Title) = 'HMO Annual Benefit Limit' )
AND DATE(p.DateReported) between @DateFrom and @DateTo
 order by em.DateSend desc;"
	End Function
#End Region

#Region "Actual Report"
	Public Shared Async Function LoadActualReport(startDate As DateTime, endDate As DateTime, employeeNo As String) As Task(Of DataTable)
		Try
			Dim dActualReportTable As New DataTable
			dActualReportTable.Columns.Clear()
			dActualReportTable.Clear()

			Dim employeeFilter As String = String.Empty
			If Not String.IsNullOrEmpty(employeeNo) Then
				employeeFilter = $"AND en.EmployeeNo = '{employeeNo}'"
			End If

			'Group all payoutdate
			Dim dGroupDateSet = Await ExecuteQueryAsync($"
SELECT DATE(STR_TO_DATE(REPLACE(ad.PayoutDate, '/','-'), '%c-%e-%Y')) AS 'PayoutDate' 
FROM `tactual_deduction` ad
WHERE DATE(STR_TO_DATE(REPLACE(ad.PayoutDate, '/','-'), '%c-%e-%Y')) BETWEEN '{startDate.Date.ToString("yyyy-MM-dd")}' AND '{endDate.Date.ToString("yyyy-MM-dd")}'
GROUP BY DATE(STR_TO_DATE(REPLACE(ad.PayoutDate, '/','-'), '%c-%e-%Y'))")

			'Get all name base from date filter
			Dim dRowDataSet = Await ExecuteQueryAsync($"
SELECT
en.UniqueID,
en.PolicyNo,
en.CardNo,
en.EmployeeNo,
en.LastName,
en.FirstName,
en.MiddleName,
en.Extension
FROM `tactual_deduction` ad
INNER JOIN tenrollment en ON TRIM(en.UniqueID) = TRIM(ad.UniqueID) 
AND IF(TRIM(ad.PolicyNo) IS NOT NULL, TRIM(en.PolicyNo) = TRIM(ad.PolicyNo), TRIM(ad.PolicyNo) IS NULL)
AND IF(TRIM(ad.CardNo) IS NOT NULL, TRIM(en.CardNo) = TRIM(ad.CardNo), TRIM(ad.CardNo) IS NULL)
WHERE DATE(STR_TO_DATE(REPLACE(ad.PayoutDate, '/','-'), '%c-%e-%Y')) BETWEEN '{startDate.Date.ToString("yyyy-MM-dd")}' AND '{endDate.Date.ToString("yyyy-MM-dd")}'
{employeeFilter}
GROUP BY en.UniqueId, en.PolicyNo, en.CardNo, en.EmployeeNo, en.LastName, en.FirstName,
en.MiddleName, en.Extension")

			Dim dActualReportSet = Await ExecuteQueryAsync($"Select 
							en.UniqueId,
							en.PolicyNo,
							en.CardNo,
							en.EmployeeNo,
							en.LastName,
							en.FirstName,
							en.MiddleName,
							en.Extension,
							ad.Amount,
							Date(STR_TO_DATE(Replace(ad.PayoutDate, '/','-'), '%c-%e-%Y')) AS 'PayoutDate'
							From tenrollment en
							INNER JOIN tactual_deduction ad ON TRIM(en.UniqueId) = TRIM(ad.UniqueId) 
							AND IF(TRIM(ad.PolicyNo) IS NOT NULL, TRIM(en.PolicyNo) = TRIM(ad.PolicyNo), TRIM(ad.PolicyNo) IS NULL)
							AND IF(TRIM(ad.CardNo) IS NOT NULL, TRIM(en.CardNo) = TRIM(ad.CardNo), TRIM(ad.CardNo) IS NULL)
							WHERE Date(STR_TO_DATE(Replace(ad.PayoutDate, '/','-'), '%c-%e-%Y')) 
							BETWEEN '{startDate.Date.ToString("yyyy-MM-dd")}' AND '{endDate.Date.ToString("yyyy-MM-dd")}' {employeeFilter}")

			If dGroupDateSet.Tables(0).Rows.Count <> 0 Then
				Dim curDate As DateTime = startDate
				Dim daysCount As Integer = 0

				dActualReportTable.Merge(dRowDataSet.Tables(0))

				'Generate columns by date filter
				While (startDate <= endDate)
					Dim dates As Date

					dates = curDate.AddDays(daysCount).Date.ToString("yyyy-MM-dd")
					Dim hasDateSet = dGroupDateSet.Tables(0).AsEnumerable.Where(Function(x) x("PayoutDate") = Convert.ToDateTime(dates).Date.ToString("yyyy-MM-dd")).FirstOrDefault
					If Not hasDateSet Is Nothing Then
						dActualReportTable.Columns.Add($"{dates.Date.ToString("MMM-dd-yyyy")}", GetType(String))

						'dActualReportTable = BuildPivotRows(dGenerateColTable, dActualReportSet.Tables(0), dates)

						Dim rowcount As Integer = 0

						'Arrange row by date columns
						For Each dd As DataRow In dActualReportTable.Rows
							rowcount += 1
							Dim details = dActualReportSet.Tables(0).AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = dd("UniqueId").ToString.Trim And
																x("PolicyNo").ToString.Trim = dd("PolicyNo").ToString.Trim And
																x("CardNo").ToString.Trim = dd("CardNo").ToString.Trim And
																Convert.ToDateTime(x("PayoutDate").ToString.Trim).ToString("yyyy-MM-dd") = dates.Date.ToString("yyyy-MM-dd")).FirstOrDefault

							If Not details Is Nothing Then
								dActualReportTable.Rows(rowcount - 1)($"{dates.Date.ToString("MMM-dd-yyyy")}") = details("Amount").ToString
							End If

							frmMain.ReportStatus($"Loading... {dActualReportTable.Rows.IndexOf(dd) + 1}/{dActualReportTable.Rows.Count}")
						Next

					End If

					If dates = endDate.Date.ToString("yyyy-MM-dd") Then
						Exit While
					Else
						daysCount += 1
					End If
				End While

			End If

			Return dActualReportTable
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function
#End Region

#Region "FFP Report"
	Public Shared Async Function LoadFFPReport(empNo As String, startDate As DateTime, endDate As DateTime) As Task(Of DataTable)
		Try
			Dim ffpReportTable As New DataTable
			ffpReportTable.Clear()
			Dim stringBuild = String.Empty
			If Not String.IsNullOrEmpty(empNo) Then
				stringBuild = $"AND TRIM(ac.EmployeeNo) = '{empNo.Trim}'"
			End If

			Dim ffpReportSet = Await ExecuteQueryAsync($"SELECT
pi.EarningsIDbeforePromotion, 
pi.Paycodebeforepromotion,
pi.StartDatebeforepromotion,
pi.EndDatebeforepromotion,
pi.Premiumfordeductionbeforepromotion,
pi.MonthlyPremiumbeforepromotion,

pi.RefundinstructionEarningsID1,
pi.RefundPaycode1,
pi.RefundPayoutDate1,
pi.RefundPayoutDate1 AS 'RefundPayoutEndDate1',
pi.RefundAmount1,
pi.RefundAmount1 AS 'RefundAmountAmortization1',

pi.RefundinstructionEarningsID2,
pi.RefundPaycode2,
pi.RefundPayoutDate2,
pi.RefundPayoutDate2 AS 'RefundPayoutEndDate2',
pi.RefundAmount2,
pi.RefundAmount2 AS 'RefundAmountAmortization2',

pi.RefundinstructionEarningsID3,
pi.RefundPaycode3,
pi.RefundPayoutDate3,
pi.RefundPayoutDate3 AS 'RefundPayoutEndDate3',
pi.RefundAmount3,
pi.RefundAmount3 AS 'RefundAmountAmortization3',

pi.RefundinstructionEarningsID4,
pi.RefundPaycode4,
pi.RefundPayoutDate4,
pi.RefundPayoutDate4 AS 'RefundPayoutEndDate4',
pi.RefundAmount4,
pi.RefundAmount4 AS 'RefundAmountAmortization4',

pi.RefundinstructionEarningsID5,
pi.RefundPaycode5,
pi.RefundPayoutDate5,
pi.RefundPayoutDate5 AS 'RefundPayoutEndDate5',
pi.RefundAmount5,
pi.RefundAmount5 AS 'RefundAmountAmortization5',

pi.ReintsructionID1,
pi.ReinstructionPaycode1,
pi.StartdateforReinstruction1,
pi.EnddateforReinstruction1,
pi.Reintsructedamount1,
pi.Reintsructedamountperpayout1,

pi.ReintsructionID2,
pi.ReinstructionPaycode2,
pi.StartdateforReinstruction2,
pi.EnddateforReinstruction2,
pi.Reintsructedamount2,
pi.Reintsructedamountperpayout2,

pi.ReintsructionID3,
pi.ReinstructionPaycode3,
pi.StartdateforReinstruction3,
pi.EnddateforReinstruction3,
pi.Reintsructedamount3,
pi.Reintsructedamountperpayout3,

pi.ReintsructionID4,
pi.ReinstructionPaycode4,
pi.StartdateforReinstruction4,
pi.EnddateforReinstruction4,
pi.Reintsructedamount4,
pi.Reintsructedamountperpayout4,

pi.ReintsructionID5,
pi.ReinstructionPaycode5,
pi.StartdateforReinstruction5,
pi.EnddateforReinstruction5,
pi.Reintsructedamount5,
pi.Reintsructedamountperpayout5,

pi.UniqueID,
pi.PolicyNo,
pi.EmployeeNo,
pi.LastName,
pi.FirstName,
pi.MiddleName,
pi.Extension

FROM tpayroll_input pi 
INNER JOIN tattrition_and_cancelation ac ON TRIM(ac.UniqueID) = TRIM(pi.UniqueID) AND TRIM(ac.PolicyNo) = TRIM(pi.PolicyNo)
WHERE DATE(ac.CreatedDate) BETWEEN '{startDate.Date.ToString("yyyy-MM-dd")}' AND '{endDate.Date.ToString("yyyy-MM-dd")}' {stringBuild}")

			ffpReportTable.Columns.Add("TransactionID")
			ffpReportTable.Columns.Add("UniqueID")
			ffpReportTable.Columns.Add("PolicyNo")
			ffpReportTable.Columns.Add("WDID")
			ffpReportTable.Columns.Add("LastName")
			ffpReportTable.Columns.Add("FirstName")
			ffpReportTable.Columns.Add("MiddleName")
			ffpReportTable.Columns.Add("Extension")
			ffpReportTable.Columns.Add("Paycode")
			ffpReportTable.Columns.Add("PayoutDateFrom")
			ffpReportTable.Columns.Add("PayoutDateTo")
			ffpReportTable.Columns.Add("PrincipalAmount")
			ffpReportTable.Columns.Add("Amortization")

			If ffpReportSet.Tables(0).Rows.Count Then
				Dim rowCount As Integer = 0

				For Each dr As DataRow In ffpReportSet.Tables(0).Rows
					Dim d As DataRow = ffpReportTable.NewRow

					d("TransactionID") = dr("EarningsIDbeforePromotion").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("Paycodebeforepromotion")
					d("PayoutDateFrom") = dr("StartDatebeforepromotion")
					d("PayoutDateTo") = dr("EndDatebeforepromotion")
					d("PrincipalAmount") = dr("Premiumfordeductionbeforepromotion")
					d("Amortization") = dr("MonthlyPremiumbeforepromotion")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("RefundinstructionEarningsID1").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("RefundPaycode1")
					d("PayoutDateFrom") = dr("RefundPayoutDate1")
					d("PayoutDateTo") = dr("RefundPayoutEndDate1")
					d("PrincipalAmount") = dr("RefundAmount1")
					d("Amortization") = dr("RefundAmountAmortization1")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("RefundinstructionEarningsID2").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("RefundPaycode2")
					d("PayoutDateFrom") = dr("RefundPayoutDate2")
					d("PayoutDateTo") = dr("RefundPayoutEndDate2")
					d("PrincipalAmount") = dr("RefundAmount2")
					d("Amortization") = dr("RefundAmountAmortization2")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("RefundinstructionEarningsID3").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("RefundPaycode3")
					d("PayoutDateFrom") = dr("RefundPayoutDate3")
					d("PayoutDateTo") = dr("RefundPayoutEndDate3")
					d("PrincipalAmount") = dr("RefundAmount3")
					d("Amortization") = dr("RefundAmountAmortization3")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("RefundinstructionEarningsID4").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("RefundPaycode4")
					d("PayoutDateFrom") = dr("RefundPayoutDate4")
					d("PayoutDateTo") = dr("RefundPayoutEndDate4")
					d("PrincipalAmount") = dr("RefundAmount4")
					d("Amortization") = dr("RefundAmountAmortization4")

					ffpReportTable.Rows.Add(d.ItemArray)


					d("TransactionID") = dr("RefundinstructionEarningsID5").ToString
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("RefundPaycode5")
					d("PayoutDateFrom") = dr("RefundPayoutDate5")
					d("PayoutDateTo") = dr("RefundPayoutEndDate5")
					d("PrincipalAmount") = dr("RefundAmount5")
					d("Amortization") = dr("RefundAmountAmortization5")


					d("TransactionID") = dr("ReintsructionID1").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("ReinstructionPaycode1")
					d("PayoutDateFrom") = dr("StartdateforReinstruction1")
					d("PayoutDateTo") = dr("EnddateforReinstruction1")
					d("PrincipalAmount") = dr("Reintsructedamount1")
					d("Amortization") = dr("Reintsructedamountperpayout1")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("ReintsructionID2").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("ReinstructionPaycode2")
					d("PayoutDateFrom") = dr("StartdateforReinstruction2")
					d("PayoutDateTo") = dr("EnddateforReinstruction2")
					d("PrincipalAmount") = dr("Reintsructedamount2")
					d("Amortization") = dr("Reintsructedamountperpayout2")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("ReintsructionID3").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("ReinstructionPaycode3")
					d("PayoutDateFrom") = dr("StartdateforReinstruction3")
					d("PayoutDateTo") = dr("EnddateforReinstruction3")
					d("PrincipalAmount") = dr("Reintsructedamount3")
					d("Amortization") = dr("Reintsructedamountperpayout3")

					ffpReportTable.Rows.Add(d.ItemArray)

					d("TransactionID") = dr("ReintsructionID4").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("ReinstructionPaycode4")
					d("PayoutDateFrom") = dr("StartdateforReinstruction4")
					d("PayoutDateTo") = dr("EnddateforReinstruction4")
					d("PrincipalAmount") = dr("Reintsructedamount4")
					d("Amortization") = dr("Reintsructedamountperpayout4")

					ffpReportTable.Rows.Add(d.ItemArray)


					d("TransactionID") = dr("ReintsructionID5").ToString
					d("UniqueId") = dr("UniqueID")
					d("PolicyNo") = dr("PolicyNo")
					d("WDID") = dr("EmployeeNo")
					d("LastName") = dr("LastName")
					d("FirstName") = dr("FirstName")
					d("MiddleName") = dr("MiddleName")
					d("Extension") = dr("Extension")
					d("Paycode") = dr("ReinstructionPaycode5")
					d("PayoutDateFrom") = dr("StartdateforReinstruction5")
					d("PayoutDateTo") = dr("EnddateforReinstruction5")
					d("PrincipalAmount") = dr("Reintsructedamount5")
					d("Amortization") = dr("Reintsructedamountperpayout5")

					ffpReportTable.Rows.Add(d.ItemArray)

				Next

			End If
			Return ffpReportTable
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Function BuildFfpReportTable(data As DataRow) As DataTable
		Try
			Dim newDataTable As DataTable

			Return newDataTable
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function
#End Region
End Class
