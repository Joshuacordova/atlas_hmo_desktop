Imports System.Runtime.ExceptionServices
Imports System.Text
Imports atlas.hmo.DataService

Public Class MemberRecordController
    Public Shared Function LoadMemberRecord(empNo As String, startDate As String, endDate As String, status As String) As DataSet
        Try
            Dim execQuery As New StringBuilder()

            If Not String.IsNullOrEmpty(empNo) Then
                execQuery.AppendLine($"AND en.EmployeeNo = '{empNo}'")
            End If

            If Not String.IsNullOrEmpty(status) Then
                execQuery.AppendLine($"AND en.`Status` = '{status}'")
            End If

            Dim dSet As DataSet = ExecuteQuery($"Select 
en.UniqueId,
en.EmployeeNo,
en.PolicyNo,
en.CardNo,
en.LastName,
en.FirstName,
en.MiddleName,
en.Gender,
en.BirthDate,
en.CivilStatus,
en.EmployeeEmail,
en.SupervisorEmail,
en.Rank,
en.AssignmentCategory,
en.DateHired,
en.RegDate,
en.PlanDesignGroupId,
DATE_FORMAT(en.DateReported,'%m/%d/%Y') AS 'DateReported',
en.EnrolledBy,
en.BranchCode,
en.CurrentEntity,
en.DateEndorsedToMaxicare,
en.DateReceivedFromMaxicare,
en.UEFRemarksEndorsment,
en.Location,
en.Extension,
en.Relationship,
en.MemberType,
en.`Status`,
pi.TotalPremiumfordeductions,
pi.TotalProratedPremiumperAnnum,
pi.TotalCompanypaidAmount
From tenrollment en
Left Join tpayroll_input pi ON TRIM(pi.UniqueID) = TRIM(en.UniqueId)  and TRIM(pi.PolicyNo) = TRIM(en.PolicyNo)
WHERE YEAR(DATE(en.DateReported)) BETWEEN YEAR(DATE('{Convert.ToDateTime(startDate).ToString("yyyy-MM-dd")}')) AND YEAR(DATE('{Convert.ToDateTime(endDate).ToString("yyyy-MM-dd")}')) {execQuery.ToString()}")
            Return dSet

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

#Region "Member Details Info"
    Public Shared Function LoadActualBalanceInfo(Uid As String, policyNo As String, cardNo As String, year As String)
        Try
            Return LoadDataQuery($"
SELECT
	pi.BalanceAmount AS 'PremiumBalance',
	SUM(ac.Amount) AS 'Deduction',
	ac.PayoutDate 
FROM
	tactual_deduction ac
	LEFT JOIN tpayroll_input pi ON TRIM(pi.UniqueID) = TRIM(ac.UniqueId) and TRIM(pi.PolicyNo) = TRIM(ac.PolicyNo)
WHERE
	TRIM(ac.UniqueId) = trim('{Uid}') and TRIM(ac.PolicyNo) = trim('{policyNo}') and TRIM(ac.CardNo) = trim('{cardNo}') 
	AND YEAR (
	STR_TO_DATE( ac.PayoutDate, '%m/%d/%Y' )) = trim('{year}') 
	GROUP BY ac.iteration, ac.UniqueId, ac.PayoutDate, pi.BalanceAmount
    ORDER BY ac.PayoutDate")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region

End Class
