Imports System.Text
Imports atlas.hmo.UtilityService
Imports atlas.hmo.DataService
Imports atlas.hmo.LoggerService
Imports Microsoft.Office.Interop.Excel
Imports System.Runtime.ExceptionServices
Imports atlas.hmo.EnrollmentService
Imports atlas.hmo.PayrollInputController
Imports atlas.hmo.PlanUpgradeController
Imports atlas.hmo.EnrollmentController
Imports atlas.hmo.ActualDeductionController
Imports atlas.hmo.FullAndFinaPayController
Imports atlas.hmo.MessageDictionary
Imports atlas.hmo.MemberTypeModel
Imports System.Xml
Imports System.EnterpriseServices

Public Class AmendmentController


    Public Shared valids As List(Of String) = New List(Of String)
    Public Shared isUpdate As Boolean = False

    Shared Async Function UpdateTransactionTables_Update(ByVal tempId As String) As Task
        Try
            Dim queryString As New StringBuilder

            'Update
            If valids.Contains("FinalPay") Then
                'full and final pay
                Dim finalpayTable = Await ExecuteQueryAsync($"SELECT
            TRIM(a.UniqueId) AS 'UniqueID',
            TRIM(a.`PolicyNo(Current)`) AS 'PolicyNoCurrent',
            TRIM(a.`CardNo(Current)`) AS 'CardNoCurrent',
            (CASE WHEN a.Cancellationdate = '' or a.Cancellationdate is null THEN p.Cancellationdate WHEN a.Cancellationdate = 'blank' THEN '' ELSE a.Cancellationdate END) Cancellationdate,
            (CASE WHEN a.Offboardingdate = '' or a.Offboardingdate is null THEN p.Offboardingdate WHEN a.Offboardingdate = 'blank' THEN '' ELSE a.Offboardingdate END) Offboardingdate,
            (CASE WHEN a.DatereportedToMaxicare = '' or a.DatereportedToMaxicare is null THEN p.DatereportedToMaxicare WHEN a.DatereportedToMaxicare = 'blank' THEN '' ELSE a.DatereportedToMaxicare END) DatereportedToMaxicare,
            (CASE WHEN a.DateReceivedFromMaxicareoffboardingcancellation = '' or a.DateReceivedFromMaxicareoffboardingcancellation is null THEN p.DateReceivedFromMaxicareoffboardingcancellation WHEN a.DateReceivedFromMaxicareoffboardingcancellation = 'blank' THEN '' ELSE a.DateReceivedFromMaxicareoffboardingcancellation END) DateReceivedFromMaxicareoffboardingcancellation,
            (CASE WHEN a.UEFRemarksendorsmentofoffboardingorcancellation = '' or a.UEFRemarksendorsmentofoffboardingorcancellation is null THEN p.UEFRemarksendorsmentofoffboardingorcancellation WHEN a.UEFRemarksendorsmentofoffboardingorcancellation = 'blank' THEN '' ELSE a.UEFRemarksendorsmentofoffboardingorcancellation END) UEFRemarksendorsmentofoffboardingorcancellation,
            (CASE WHEN a.PromotedtoLEVEL = '' or a.PromotedtoLEVEL is null THEN p.PromotedtoLEVEL WHEN a.PromotedtoLEVEL = 'blank' THEN '' ELSE a.PromotedtoLEVEL END) PromotedtoLEVEL,
            (CASE WHEN a.Cancellationdateafterpromotion = '' or a.Cancellationdateafterpromotion is null THEN p.Cancellationdateafterpromotion WHEN a.Cancellationdateafterpromotion = 'blank' THEN '' ELSE a.Cancellationdateafterpromotion END) Cancellationdateafterpromotion,
            (CASE WHEN a.Offboardingdateafterpromotion = '' or a.Offboardingdateafterpromotion is null THEN p.Offboardingdateafterpromotion WHEN a.Offboardingdateafterpromotion = 'blank' THEN '' ELSE a.Offboardingdateafterpromotion END) Offboardingdateafterpromotion,
            (CASE WHEN a.Datereportedafterpromotion = '' or a.Datereportedafterpromotion is null THEN p.Datereportedafterpromotion WHEN a.Datereportedafterpromotion = 'blank' THEN '' ELSE a.Datereportedafterpromotion END) Datereportedafterpromotion,
            (CASE WHEN a.Remarksforoffboardingcancellation = '' or a.Remarksforoffboardingcancellation is null THEN p.Remarksforoffboardingcancellation WHEN a.Remarksforoffboardingcancellation = 'blank' THEN '' ELSE a.Remarksforoffboardingcancellation END) Remarksforoffboardingcancellation
            FROM `tattrition_and_cancelation` p
            INNER JOIN tamendment a ON TRIM(a.UniqueId) = TRIM(p.UniqueID) AND TRIM(a.`PolicyNo(Current)`) = TRIM(p.PolicyNo) 
            AND IF(p.CardNo IS NOT NULL, TRIM(a.`CardNo(Current)`) = TRIM(p.CardNo), p.CardNo IS NULL)
            WHERE TRIM(a.ToInsertFinalPay) = '0' and TRIM(a.TempId) = '{tempId}';")

                If finalpayTable.Tables(0).Rows.Count <> 0 Then
                    Dim finalPayPartition = finalpayTable.Tables(0).AsEnumerable().Partition(100)
                    For finalPay As Integer = 0 To finalPayPartition.Count() - 1
                        For Each dd In finalPayPartition(finalPay)
                            queryString.Append($"UPDATE tattrition_and_cancelation SET  
                                                         Cancellationdate = '{dd("Cancellationdate").ToString}',
                                                         Offboardingdate = '{dd("Offboardingdate").ToString}',
                                                         DatereportedToMaxicare = '{dd("DatereportedToMaxicare").ToString}',
                                                         DateReceivedFromMaxicareoffboardingcancellation = '{dd("DateReceivedFromMaxicareoffboardingcancellation").ToString}',
                                                         UEFRemarksendorsmentofoffboardingorcancellation = '{dd("UEFRemarksendorsmentofoffboardingorcancellation").ToString}',
                                                         PromotedtoLEVEL = '{dd("PromotedtoLEVEL").ToString}',
                                                         Cancellationdateafterpromotion = '{dd("Cancellationdateafterpromotion").ToString}',
                                                         Offboardingdateafterpromotion = '{dd("Offboardingdateafterpromotion").ToString}',
                                                         Datereportedafterpromotion = '{dd("Datereportedafterpromotion").ToString}',
                                                         Remarksforoffboardingcancellation = '{dd("Remarksforoffboardingcancellation")}',
                                                         DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
                                                         ModifiedBy = '{frmLogin.LoginInfo.EmpEmail}'
                                                         WHERE TRIM(UniqueId) = TRIM('{dd("UniqueID").ToString.Trim}') 
                                                         AND TRIM(PolicyNo) = TRIM('{dd("PolicyNoCurrent").ToString.Trim}') 
                                                         AND IF(TRIM(CardNo) IS NOT NULL, TRIM(CardNo) = TRIM('{dd("CardNoCurrent").ToString.Trim}'), TRIM(CardNo) IS NULL);")
                        Next

                        Await ExecuteNonQueryAsync($"{queryString.ToString}")
                        queryString.Clear()
                    Next

                End If


                ''Final Pay
                Await ExecuteNonQueryAsync($"INSERT INTO `tattrition_and_cancelation`
                                                    (`UniqueID`,
                                                    `PolicyNo`,
                                                    `CardNo`,
                                                    `EmployeeNo`,
                                                    `LastName`,
                                                    `FirstName`,
                                                    `MiddleName`,
                                                    `Cancellationdate`,
                                                    `Offboardingdate`,
                                                    `DatereportedToMaxicare`,
                                                    `DateReceivedFromMaxicareoffboardingcancellation`,
                                                    `UEFRemarksendorsmentofoffboardingorcancellation`,
                                                    `PromotedtoLEVEL`,
                                                    `Cancellationdateafterpromotion`,
                                                    `Offboardingdateafterpromotion`,
                                                    `Datereportedafterpromotion`,
                                                    `Remarksforoffboardingcancellation`,
                                                    `Status`,
                                                    `CreatedDate`,
                                                    `CreatedBy`,
                                                    `Extension`)
                                                    (Select 
                                                    a.`UniqueId`,
                                                    a.`PolicyNo(Current)`,
                                                    a.`CardNo(Current)`,
                                                    e.`EmployeeNo`,
                                                    e.`LastName`,
                                                    e.`FirstName`,
                                                    e.`MiddleName`,
                                                    a.`Cancellationdate`,
                                                    a.`Offboardingdate`,
                                                    a.`DatereportedToMaxicare`,
                                                    a.`DateReceivedFromMaxicareoffboardingcancellation`,
                                                    a.`UEFRemarksendorsmentofoffboardingorcancellation`,
                                                    a.`PromotedtoLEVEL`,
                                                    a.`Cancellationdateafterpromotion`,
                                                    a.`Offboardingdateafterpromotion`,
                                                    a.`Datereportedafterpromotion`,
                                                    a.`Remarksforoffboardingcancellation(FullAndFinalPay)`,
                                                    a.`FinalPayStatus`,
                                                    a.`DateReported`,
                                                    a.`ReportedBy`,
                                                    e.`Extension`
                                                    From tamendment a
                                                    inner join tenrollment e on TRIM(e.UniqueId) = TRIM(a.UniqueId) AND TRIM(e.PolicyNo) = TRIM(a.`PolicyNo(Current)`) 
                                                    where TRIM(a.ToInsertFinalPay) = '1' and TRIM(a.TempId) = '{tempId}');")


            End If

            If valids.Contains("Deduction") Then
                Dim actualDeductionTable = Await ExecuteQueryAsync($"SELECT 
TRIM(a.UniqueId) AS 'UniqueID',
TRIM(a.`PolicyNo(Current)`) AS 'PolicyNoCurrent',
TRIM(a.`CardNo(Current)`) AS 'CardNoCurrent',
(CASE WHEN a.PayoutDate = '' or a.PayoutDate is null THEN p.PayoutDate WHEN a.PayoutDate = 'blank' THEN '' ELSE a.PayoutDate END) PayoutDate,
(CASE WHEN a.Amount = '' or a.Amount is null THEN p.Amount WHEN a.Amount = 'blank' THEN '' ELSE a.Amount END) Amount
FROM `tactual_deduction` p
INNER JOIN tamendment a ON TRIM(a.UniqueId) = TRIM(p.UniqueId) AND TRIM(a.`PolicyNo(Current)`) = TRIM(p.PolicyNo) 
AND IF(p.CardNo IS NOT NULL, TRIM(a.`CardNo(Current)`) = TRIM(p.CardNo), p.CardNo IS NULL)
WHERE p.PayoutDate = a.PayoutDate AND TRIM(a.ToInsertActualDeduction) = '0'  and TRIM(a.TempId) = '{tempId}';")
                ''Actual deduction

                If actualDeductionTable.Tables(0).Rows.Count <> 0 Then
                    Dim actualDeductPartition = actualDeductionTable.Tables(0).AsEnumerable().Partition(100)

                    For actualDeduct As Integer = 0 To actualDeductPartition.Count() - 1

                        For Each dd In actualDeductPartition(actualDeduct)
                            queryString.AppendLine($"UPDATE tactual_deduction SET 
                                                            PayoutDate = '{dd("PayoutDate").ToString}',
                                                            Amount = '{dd("Amount").ToString}',
                                                            DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
                                                            ModifiedBy = '{frmLogin.LoginInfo.EmpEmail}'
                                                            WHERE TRIM(UniqueId) = TRIM('{dd("UniqueId").ToString}') 
                                                            AND TRIM(PolicyNo) = TRIM('{dd("PolicyNoCurrent").ToString}') 
                                                            AND IF(TRIM(CardNo) IS NOT NULL, TRIM(CardNo) = TRIM('{dd("CardNoCurrent").ToString}'), TRIM(CardNo) IS NULL);")
                        Next

                        Await ExecuteNonQueryAsync($"{queryString.ToString}")
                        queryString.Clear()

                    Next

                End If


                ''Actual deduction
                Await ExecuteNonQueryAsync($"INSERT INTO `tactual_deduction`
                                        (`UniqueId`,
                                        `PolicyNo`,
                                        `CardNo`,
                                        `LastName`,
                                        `FirstName`,
                                        `MiddleName`,
                                        `Extension`,
                                        `PayoutDate`,
                                        `Amount`,
                                        `CreatedDate`,
                                        `CreatedBy`,
                                        `Action`)
                                        (Select 
                                        a.`UniqueId`,
                                        a.`PolicyNo(Current)`,
                                        a.`CardNo(Current)`,
                                        e.`LastName`,
                                        e.`FirstName`,
                                        e.`MiddleName`,
                                        e.`Extension`,
                                        a.`PayoutDate`,
                                        a.`Amount`,
                                        a.`DateReported`,
                                        a.`ReportedBy`,
                                        a.`Action`
                                        From tamendment a
                                        inner join tenrollment e on TRIM(e.UniqueId) = TRIM(a.UniqueId) AND TRIM(e.PolicyNo) = TRIM(a.`PolicyNo(Current)`) AND TRIM(e.CardNo) = TRIM(a.`CardNo(Current)`)
                                        where TRIM(a.ToInsertActualDeduction) = '1' and TRIM(a.TempId) = '{tempId}');")
            End If
            'for testing purposes only
            'Await LoggerService.RowExceptionLog(New Exception("-1. Insert PLan upgrade"), 0, $"tempid: {tempId},valids: {String.Join(",", valids)}")
            If valids.Contains("PlanUpgrade") Then

                Dim planUpgradeTable = Await ExecuteQueryAsync($"SELECT
            TRIM(a.UniqueId) AS 'UniqueID',
            TRIM(a.`PolicyNo(Current)`) AS 'PolicyNoCurrent',
            TRIM(a.`CardNo(Current)`) AS 'CardNoCurrent',
            (CASE WHEN a.`PromotedToLevel(Promotion)` = '' or a.`PromotedToLevel(Promotion)` is null THEN p.PromotedToLevel WHEN a.`PromotedToLevel(Promotion)` = 'blank' THEN '' ELSE a.`PromotedToLevel(Promotion)` END) PromotedToLevel,
            (CASE WHEN a.PromotionDate = '' or a.PromotionDate is null THEN p.PromotionDate WHEN a.PromotionDate = 'blank' THEN '' ELSE a.PromotionDate END) PromotionDate,
            (CASE WHEN a.`DateEndorsedToMaxicare(Promotion)` = '' or a.`DateEndorsedToMaxicare(Promotion)` is null THEN p.DateEndorsedToMaxicare WHEN a.`DateEndorsedToMaxicare(Promotion)` = 'blank' THEN '' ELSE a.`DateEndorsedToMaxicare(Promotion)` END) DateEndorsedToMaxicare,
            (CASE WHEN a.`DateReceivedFromMaxicare(Promotion)` = '' or a.`DateReceivedFromMaxicare(Promotion)` is null THEN p.DateReceivedFromMaxicare WHEN a.`DateReceivedFromMaxicare(Promotion)` = 'blank' THEN '' ELSE a.`DateReceivedFromMaxicare(Promotion)` END) DateReceivedFromMaxicare,
            (CASE WHEN a.UEFRemarksForPromotrion = '' or a.UEFRemarksForPromotrion is null THEN p.UEFRemarksForPromotrion WHEN a.UEFRemarksForPromotrion = 'blank' THEN '' ELSE a.UEFRemarksForPromotrion END) UEFRemarksForPromotrion,
            (CASE WHEN a.NewMBLAfterPromotion = '' or a.NewMBLAfterPromotion is null THEN p.NewMBLAfterPromotion WHEN a.NewMBLAfterPromotion = 'blank' THEN '' ELSE a.NewMBLAfterPromotion END) NewMBLAfterPromotion,
            (CASE WHEN a.NewPlanDesignGroupAfterPromotion = '' or a.NewPlanDesignGroupAfterPromotion is null THEN p.NewPlanDesignGroupAfterPromotion WHEN a.NewPlanDesignGroupAfterPromotion = 'blank' THEN '' ELSE a.NewPlanDesignGroupAfterPromotion END) NewPlanDesignGroupAfterPromotion,
            (CASE WHEN a.`CancellationDate(PlanUpgrade)` = '' or a.`CancellationDate(PlanUpgrade)` is null THEN p.`CancellationDate` WHEN a.`CancellationDate(PlanUpgrade)` = 'blank' THEN '' ELSE a.`CancellationDate(PlanUpgrade)` END) CancellationDatePlanUpgrade
            FROM `tplan_upgrade` p
            INNER JOIN tamendment a ON TRIM(p.UniqueId) = TRIM(a.UniqueId) AND TRIM(p.PolicyNo) = TRIM(a.`PolicyNo(Current)`) AND TRIM(a.`CardNo(Current)`) = TRIM(p.CardNo)
            WHERE TRIM(a.ToInsertPlanUpgrade) = '0'  and TRIM(a.TempId) = '{tempId}';")
                ''Planupgrade

                If planUpgradeTable.Tables(0).Rows.Count <> 0 Then

                    Dim planUpgradePartition = planUpgradeTable.Tables(0).AsEnumerable().Partition(100)

                    For plan As Integer = 0 To planUpgradePartition.Count() - 1

                        For Each dd In planUpgradePartition(plan)
                            queryString.AppendLine($"UPDATE tplan_upgrade SET 
                                                           PromotedToLevel = '{dd("PromotedToLevel").ToString}',
                                                           PromotionDate =  '{dd("PromotionDate").ToString}',
                                                           DateEndorsedToMaxicare =  '{dd("DateEndorsedToMaxicare").ToString}',
                                                           DateReceivedFromMaxicare =  '{dd("DateReceivedFromMaxicare").ToString}',
                                                           UEFRemarksForPromotrion =  '{dd("UEFRemarksForPromotrion").ToString}',
                                                           NewMBLAfterPromotion =  '{dd("NewMBLAfterPromotion").ToString}',
                                                           NewPlanDesignGroupAfterPromotion = '{dd("NewPlanDesignGroupAfterPromotion").ToString}',
                                                           CancellationDate = '{dd("CancellationDatePlanUpgrade").ToString.Trim}',
                                                           DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
                                                           ModifiedBy = '{frmLogin.LoginInfo.EmpEmail}'
                                                           WHERE TRIM(UniqueId) = TRIM('{dd("UniqueID").ToString}') 
                                                           AND TRIM(PolicyNo) = TRIM('{dd("PolicyNoCurrent").ToString}') 
                                                           AND TRIM(CardNo) = TRIM('{dd("CardNoCurrent").ToString}');")
                        Next

                        Await ExecuteNonQueryAsync($"{queryString.ToString}")
                        queryString.Clear()
                    Next

                End If

                ''Plan upgrade
                Await ExecuteNonQueryAsync($"INSERT INTO `tplan_upgrade`
                                                    (`UniqueId`,
                                                    `PolicyNo`,
                                                    `CardNo`,
                                                    `EmployeeNo`,
                                                    `FirstName`,
                                                    `LastName`,
                                                    `Extension`,
                                                    `MiddleName`,
                                                    `PromotedToLevel`,
                                                    `PromotionDate`,
                                                    `DateEndorsedToMaxicare`,
                                                    `DateReceivedFromMaxicare`,
                                                    `UEFRemarksForPromotrion`,
                                                    `NewMBLAfterPromotion`,
                                                    `NewPlanDesignGroupAfterPromotion`,
                                                    `CancellationDate`,
                                                    `Action`,
                                                    `UploadedBy`,
                                                    `DateReported`)
                                                    (Select 
                                                    a.`UniqueId`,
                                                    a.`PolicyNo(Current)`,
                                                    a.`CardNo(Current)`,
                                                    e.`EmployeeNo`,
                                                    e.`FirstName`,
                                                    e.`LastName`,
                                                    e.`Extension`,
                                                    e.`MiddleName`,
                                                    a.`PromotedToLevel(Promotion)`,
                                                    a.`PromotionDate`,
                                                    a.`DateEndorsedToMaxicare(Promotion)`,
                                                    a.`DateReceivedFromMaxicare(Promotion)`,
                                                    a.`UEFRemarksForPromotrion`,
                                                    a.`NewMBLAfterPromotion`,
                                                    a.`NewPlanDesignGroupAfterPromotion`,
                                                    a.`CancellationDate(PlanUpgrade)`,
                                                    a.`Action`,
                                                    a.`ReportedBy`,
                                                    a.`DateReported`
                                                    From tamendment a
                                                    inner join tenrollment e on TRIM(e.UniqueId) = TRIM(a.UniqueId) AND TRIM(e.PolicyNo) = TRIM(a.`PolicyNo(Current)`) AND TRIM(a.`CardNo(Current)`) = TRIM(e.CardNo)
                                                    where TRIM(a.ToInsertPlanUpgrade) = '1' and TRIM(a.TempId) = '{tempId}');")


            End If

            If valids.Contains("PayrollInput") Then

                Dim amendmentPayrollInputUpdate = Await ExecuteQueryAsync($"SELECT
            TRIM(p.UniqueID) AS 'UniqueID',
            TRIM(a.`PolicyNo(Current)`) AS 'PolicyNoCurrent',
            TRIM(a.`CardNo(Current)`) AS 'CardNoCurrent',
            IF(a.MaxicarePlanDescription = '' OR a.MaxicarePlanDescription IS NULL, p.MaxicarePlanDescription, IF(a.MaxicarePlanDescription, '',a.MaxicarePlanDescription)) MaxicarePlanDescription,
            IF(a.EECPSharing = '' OR a.EECPSharing IS NULL, p.EECPSharing, IF(a.EECPSharing = 'blank', '' ,a.EECPSharing)) EECPSharing,
            IF(a.AnnualPremium = '' or a.AnnualPremium is null, p.AnnualPremium, IF(a.AnnualPremium = 'blank', '', a.AnnualPremium)) AnnualPremium,
            IF(a.PercentageSharingEmployeepaidbeforepromotion = '' or a.PercentageSharingEmployeepaidbeforepromotion is null, p.PercentageSharingEmployeepaidbeforepromotion,
            IF(a.PercentageSharingEmployeepaidbeforepromotion = 'blank', '', a.PercentageSharingEmployeepaidbeforepromotion)) PercentageSharingEmployeepaidbeforepromotion,
            IF(a.MonthlyPremiumbeforepromotion = '' or a.MonthlyPremiumbeforepromotion is null, p.MonthlyPremiumbeforepromotion, IF(a.MonthlyPremiumbeforepromotion = 'blank', '',a.MonthlyPremiumbeforepromotion)) MonthlyPremiumbeforepromotion,
            IF(a.EarningsIDbeforePromotion = '' or a.EarningsIDbeforePromotion is null, p.EarningsIDbeforePromotion, IF(a.EarningsIDbeforePromotion = 'blank', '' ,a.EarningsIDbeforePromotion)) EarningsIDbeforePromotion,
            IF(a.Terms = '' or a.Terms is null, p.Terms, IF(a.Terms = 'blank','' , a.Terms)) Terms,
            IF(a.StartDatebeforepromotion = '' or a.StartDatebeforepromotion is null, p.StartDatebeforepromotion, IF(a.StartDatebeforepromotion = 'blank','', a.StartDatebeforepromotion)) StartDatebeforepromotion,
            IF(a.EndDatebeforepromotion = '' or a.EndDatebeforepromotion is null, p.EndDatebeforepromotion, IF(a.EndDatebeforepromotion = 'blank', '', a.EndDatebeforepromotion)) EndDatebeforepromotion,
            IF(a.ANNUALPREMIUMafterpromotion = '' or a.ANNUALPREMIUMafterpromotion is null,p.ANNUALPREMIUMafterpromotion, IF(a.ANNUALPREMIUMafterpromotion = 'blank', '', a.ANNUALPREMIUMafterpromotion)) ANNUALPREMIUMafterpromotion,
            IF(a.Percentagesharingafterpromotion = '' or a.Percentagesharingafterpromotion is null, p.Percentagesharingafterpromotion, IF(a.Percentagesharingafterpromotion = 'blank', '',a.Percentagesharingafterpromotion)) Percentagesharingafterpromotion,
            IF(a.MONTHLYPREMIUMafterpromotion = '' or a.MONTHLYPREMIUMafterpromotion is null, p.MONTHLYPREMIUMafterpromotion, IF(a.MONTHLYPREMIUMafterpromotion = 'blank', '', a.MONTHLYPREMIUMafterpromotion)) MONTHLYPREMIUMafterpromotion,
            IF(a.EarningsIDafterPromotion = '' or a.EarningsIDafterPromotion is null, p.EarningsIDafterPromotion, IF(a.EarningsIDafterPromotion = 'blank', '', a.EarningsIDafterPromotion)) EarningsIDafterPromotion,
            IF(a.StopDeductionInstruction = '' or a.StopDeductionInstruction is null, p.StopDeductionInstruction, IF(a.StopDeductionInstruction = 'blank', '' , a.StopDeductionInstruction)) StopDeductionInstruction,
            IF(a.RefundinstructionEarningsID1 = '' or a.RefundinstructionEarningsID1 is null, p.RefundinstructionEarningsID1, IF(a.RefundinstructionEarningsID1 = 'blank', '', a.RefundinstructionEarningsID1)) RefundinstructionEarningsID1,
            IF(a.RefundAmount1 = '' or a.RefundAmount1 is null, p.RefundAmount1, IF(a.RefundAmount1 = 'blank', '', a.RefundAmount1)) RefundAmount1,
            IF(a.RefundPayoutDate1 = '' or a.RefundPayoutDate1 is null, p.RefundPayoutDate1, IF(a.RefundPayoutDate1 = 'blank', '', a.RefundPayoutDate1)) RefundPayoutDate1,
            IF(a.RefundinstructionEarningsID2 = '' or a.RefundinstructionEarningsID2 is null, p.RefundinstructionEarningsID2, IF(a.RefundinstructionEarningsID2 = 'blank', '', a.RefundinstructionEarningsID2)) RefundinstructionEarningsID2,
            IF(a.RefundAmount2 = '' or a.RefundAmount2 is null, p.RefundAmount2, IF(a.RefundAmount2 = 'blank', '', a.RefundAmount2)) RefundAmount2,
            IF(a.RefundPayoutDate2 = '' or a.RefundPayoutDate2 is null, p.RefundPayoutDate2, IF(a.RefundPayoutDate2 = 'blank', '', a.RefundPayoutDate2)) RefundPayoutDate2,
            IF(a.RefundinstructionEarningsID3 = '' or a.RefundinstructionEarningsID3 is null, p.RefundinstructionEarningsID3, IF(a.RefundinstructionEarningsID3 = 'blank', '', a.RefundinstructionEarningsID3)) RefundinstructionEarningsID3,
            IF(a.RefundAmount3 = '' or a.RefundAmount3 is null, p.RefundAmount3, IF(a.RefundAmount3 = 'blank', '', a.RefundAmount3)) RefundAmount3,
            IF(a.RefundPayoutDate3 = '' or a.RefundPayoutDate3 is null, p.RefundPayoutDate3, IF(a.RefundPayoutDate3 = 'blank', '', a.RefundPayoutDate3)) RefundPayoutDate3,
            IF(a.RefundinstructionEarningsID4 = '' or a.RefundinstructionEarningsID4 is null, p.RefundinstructionEarningsID4, IF(a.RefundinstructionEarningsID4 = 'blank', '', a.RefundinstructionEarningsID4)) RefundinstructionEarningsID4,
            IF(a.RefundAmount4 = '' or a.RefundAmount4 is null, p.RefundAmount4, IF(a.RefundAmount4 = 'blank', '', a.RefundAmount4)) RefundAmount4,
            IF(a.RefundPayoutDate4 = '' or a.RefundPayoutDate4 is null, p.RefundPayoutDate4, IF(a.RefundPayoutDate4 = 'blank', '', a.RefundPayoutDate4)) RefundPayoutDate4,
            IF(a.RefundinstructionEarningsID5 = '' or a.RefundinstructionEarningsID5 is null, p.RefundinstructionEarningsID5, IF(a.RefundinstructionEarningsID5 = 'blank', '', a.RefundinstructionEarningsID5)) RefundinstructionEarningsID5,
            IF(a.RefundAmount5 = '' or a.RefundAmount5 is null, p.RefundAmount5, IF(a.RefundAmount5 = 'blank', '', a.RefundAmount5)) RefundAmount5,
            IF(a.RefundPayoutDate5 = '' or a.RefundPayoutDate5 is null, p.RefundPayoutDate5, IF(a.RefundPayoutDate5 = 'blank', '', a.RefundPayoutDate5)) RefundPayoutDate5,
            IF(a.ReintsructionID1 = '' or a.ReintsructionID1 is null, p.ReintsructionID1, IF(a.ReintsructionID1 = 'blank', '', a.ReintsructionID1)) ReintsructionID1,
            IF(a.Reintsructedamount1 = '' or a.Reintsructedamount1 is null, p.Reintsructedamount1, IF(a.Reintsructedamount1 = 'blank', '' , a.Reintsructedamount1 )) Reintsructedamount1,
            IF(a.Reintsructedamountperpayout1 = '' or a.Reintsructedamountperpayout1 is null , p.Reintsructedamountperpayout1 , IF( a.Reintsructedamountperpayout1 = 'blank' , '' , a.Reintsructedamountperpayout1 )) Reintsructedamountperpayout1,
            IF(a.TermsforReinstruction1 = '' or a.TermsforReinstruction1 is null , p.TermsforReinstruction1 , IF(a.TermsforReinstruction1 = 'blank' , '' , a.TermsforReinstruction1 )) TermsforReinstruction1,
            IF(a.StartdateforReinstruction1 = '' or a.StartdateforReinstruction1 is null , p.StartdateforReinstruction1 , IF(a.StartdateforReinstruction1 = 'blank' , '' , a.StartdateforReinstruction1 )) StartdateforReinstruction1,
            IF(a.EnddateforReinstruction1 = '' or a.EnddateforReinstruction1 is null , p.EnddateforReinstruction1 , IF(a.EnddateforReinstruction1 = 'blank' , '' , a.EnddateforReinstruction1 )) EnddateforReinstruction1,
            IF(a.ReintsructionID2 = '' or a.ReintsructionID2 is null , p.ReintsructionID2 , IF(a.ReintsructionID2 = 'blank' , '', a.ReintsructionID2 )) ReintsructionID2,
            IF(a.Reintsructedamount2 = '' or a.Reintsructedamount2 is null , p.Reintsructedamount2 , IF(a.Reintsructedamount2 = 'blank' , '' , a.Reintsructedamount2 )) Reintsructedamount2,
            IF(a.Reintsructedamountperpayout2 = '' or a.Reintsructedamountperpayout2 is null , p.Reintsructedamountperpayout2 , IF(a.Reintsructedamountperpayout2 = 'blank' , '' , a.Reintsructedamountperpayout2 )) Reintsructedamountperpayout2,
            IF(a.TermsForReinstruction2 = '' or a.TermsForReinstruction2 is null , p.TermsForReinstruction2 , IF(a.TermsForReinstruction2 = 'blank' , '' , a.TermsForReinstruction2 )) TermsForReinstruction2,
            IF(a.StartdateforReinstruction2 = '' or a.StartdateforReinstruction2 is null , p.StartdateforReinstruction2 , IF(a.StartdateforReinstruction2 = 'blank' , '' , a.StartdateforReinstruction2)) StartdateforReinstruction2,
            IF(a.EnddateforReinstruction2 = '' or a.EnddateforReinstruction2 is null , p.EnddateforReinstruction2 , IF(a.EnddateforReinstruction2 = 'blank' , '' , a.EnddateforReinstruction2 )) EnddateforReinstruction2,
            IF(a.ReintsructionID3 = '' or a.ReintsructionID3 is null , p.ReintsructionID3 , IF(a.ReintsructionID3 = 'blank' , '', a.ReintsructionID3 )) ReintsructionID3,
            IF(a.Reintsructedamount3 = '' or a.Reintsructedamount3 is null , p.Reintsructedamount3 , IF(a.Reintsructedamount3 = 'blank' , '' , a.Reintsructedamount3)) Reintsructedamount3,
            IF(a.Reintsructedamountperpayout3 = '' or a.Reintsructedamountperpayout3 is null , p.Reintsructedamountperpayout3 , IF(a.Reintsructedamountperpayout3 = 'blank' , '' , a.Reintsructedamountperpayout3 )) Reintsructedamountperpayout3,
            IF(a.TermsForReinstruction3 = '' or a.TermsForReinstruction3 is null , p.TermsForReinstruction3 , IF(a.TermsForReinstruction3 = 'blank' , '' , a.TermsForReinstruction3)) TermsForReinstruction3,
            IF(a.StartdateforReinstruction3 = '' or a.StartdateforReinstruction3 is null , p.StartdateforReinstruction3, IF(a.StartdateforReinstruction3 = 'blank', '', a.StartdateforReinstruction3)) StartdateforReinstruction3,
            IF(a.EnddateforReinstruction3 = '' or a.EnddateforReinstruction3 is null , p.EnddateforReinstruction3 , IF(a.EnddateforReinstruction3 = 'blank' , '' , a.EnddateforReinstruction3 )) EnddateforReinstruction3,
            IF(a.ReintsructionID4 = '' or a.ReintsructionID4 is null, p.ReintsructionID4, IF(a.ReintsructionID4 = 'blank' , '' , a.ReintsructionID4 )) ReintsructionID4,
            IF(a.Reintsructedamount4 = '' or a.Reintsructedamount4 is null , p.Reintsructedamount4 , IF(a.Reintsructedamount4 = 'blank' , '' , a.Reintsructedamount4 )) Reintsructedamount4,
            IF(a.Reintsructedamountperpayout4 = '' or a.Reintsructedamountperpayout4 is null, p.Reintsructedamountperpayout4 , IF(a.Reintsructedamountperpayout4 = 'blank' , '' , a.Reintsructedamountperpayout4 )) Reintsructedamountperpayout4,
            IF(a.TermsForReinstruction4 = '' or a.TermsForReinstruction4 is null , p.TermsForReinstruction4 , IF( a.TermsForReinstruction4 = 'blank' , '' , a.TermsForReinstruction4 )) TermsForReinstruction4,
            IF(a.StartdateforReinstruction4 = '' or a.StartdateforReinstruction4 is null , p.StartdateforReinstruction4 , IF(a.StartdateforReinstruction4 = 'blank' , '' , a.StartdateforReinstruction4 )) StartdateforReinstruction4,
            IF(a.EnddateforReinstruction4 = '' or a.EnddateforReinstruction4 is null, p.EnddateforReinstruction4 , IF(a.EnddateforReinstruction4 = 'blank' , '' , a.EnddateforReinstruction4 )) EnddateforReinstruction4,
            IF(a.ReintsructionID5 = '' or a.ReintsructionID5 is null, p.ReintsructionID5 , IF(a.ReintsructionID5 = 'blank' , '' , a.ReintsructionID5 )) ReintsructionID5,
            IF(a.Reintsructedamount5 = '' or a.Reintsructedamount5 is null, p.Reintsructedamount5 , IF(a.Reintsructedamount5 = 'blank' , '' , a.Reintsructedamount5 )) Reintsructedamount5,
            IF(a.Reintsructedamountperpayout5 = '' or a.Reintsructedamountperpayout5 is null , p.Reintsructedamountperpayout5 , IF(a.Reintsructedamountperpayout5 = 'blank' , '' , a.Reintsructedamountperpayout5)) Reintsructedamountperpayout5,
            IF(a.TermsForReinstruction5 = '' or a.TermsForReinstruction5 is null , p.TermsForReinstruction5 , IF(a.TermsForReinstruction5 = 'blank' , '' , a.TermsForReinstruction5 )) TermsForReinstruction5,
            IF(a.StartdateforReinstruction5 = '' or a.StartdateforReinstruction5 is null, p.StartdateforReinstruction5, IF(a.StartdateforReinstruction5 = 'blank', '' , a.StartdateforReinstruction5 )) StartdateforReinstruction5,
            IF(a.EnddateforReinstruction5 = '' or a.EnddateforReinstruction5 is null , p.EnddateforReinstruction5 , IF(a.EnddateforReinstruction5 = 'blank' , '' , a.EnddateforReinstruction5 )) EnddateforReinstruction5,
            IF(a.Remarksforoffboardingcancellation = '' or a.Remarksforoffboardingcancellation is null , p.Remarksforoffboardingcancellation , IF(a.Remarksforoffboardingcancellation = 'blank' , '' , a.Remarksforoffboardingcancellation )) Remarksforoffboardingcancellation,
            IF(a.Remarksfordeduction = '' or a.Remarksfordeduction is null , p.Remarksfordeduction , IF(a.Remarksfordeduction = 'blank' , '' , a.Remarksfordeduction )) Remarksfordeduction,
            IF(a.PayrollInputPlanDesignGroup = '' or a.PayrollInputPlanDesignGroup is null , p.PayrollInputPlanDesignGroup , IF(a.PayrollInputPlanDesignGroup = 'blank' , '' , a.PayrollInputPlanDesignGroup )) PayrollInputPlanDesignGroup,
            IF(a.Paycodebeforepromotion = '' or a.Paycodebeforepromotion is null , p.Paycodebeforepromotion , IF(a.Paycodebeforepromotion = 'blank' , '' , a.Paycodebeforepromotion )) Paycodebeforepromotion,
            IF(a.Refundpaycode1 = '' or a.Refundpaycode1 is null , p.Refundpaycode1 , IF(a.Refundpaycode1 = 'blank' , '' , a.Refundpaycode1 )) Refundpaycode1,
            IF(a.Refundpaycode2 = '' or a.Refundpaycode2 is null , p.Refundpaycode2 , IF(a.Refundpaycode2 = 'blank' , '' , a.Refundpaycode2 )) Refundpaycode2,
            IF(a.Refundpaycode3 = '' or a.Refundpaycode3 is null , p.Refundpaycode3 , IF(a.Refundpaycode3 = 'blank' , '' , a.Refundpaycode3 )) Refundpaycode3,
            IF(a.Refundpaycode4 = '' or a.Refundpaycode4 is null , p.Refundpaycode4 , IF(a.Refundpaycode4 = 'blank' , '' , a.Refundpaycode4 )) Refundpaycode4,
            IF(a.Refundpaycode5 = '' or a.Refundpaycode5 is null , p.Refundpaycode5 , IF(a.Refundpaycode5 = 'blank' , '' , a.Refundpaycode5 )) Refundpaycode5,
            IF(a.Reinstructionpaycode1 = '' or a.Reinstructionpaycode1 is null , p.Reinstructionpaycode1 , IF(a.Reinstructionpaycode1 = 'blank' , '' , a.Reinstructionpaycode1 )) Reinstructionpaycode1,
            IF(a.Reinstructionpaycode2 = '' or a.Reinstructionpaycode2 is null , p.Reinstructionpaycode2 , IF(a.Reinstructionpaycode2 = 'blank' , '' , a.Reinstructionpaycode2 )) Reinstructionpaycode2,
            IF(a.Reinstructionpaycode3 = '' or a.Reinstructionpaycode3 is null , p.Reinstructionpaycode3 , IF(a.Reinstructionpaycode3 = 'blank' , '' , a.Reinstructionpaycode3 )) Reinstructionpaycode3,
            IF(a.Reinstructionpaycode4 = '' or a.Reinstructionpaycode4 is null , p.Reinstructionpaycode4 , IF(a.Reinstructionpaycode4 = 'blank' , '' , a.Reinstructionpaycode4 )) Reinstructionpaycode4,
            IF(a.Reinstructionpaycode5 = '' or a.Reinstructionpaycode5 is null , p.Reinstructionpaycode5 , IF(a.Reinstructionpaycode5 = 'blank' , '' , a.Reinstructionpaycode5 )) Reinstructionpaycode5

            FROM
            	tpayroll_input p
            	INNER JOIN tamendment a ON TRIM( a.UniqueID ) = TRIM( p.UniqueID ) AND TRIM(a.`PolicyNo(Current)`) = TRIM(p.PolicyNo) 
                AND IF(TRIM(p.CardNo) IS NOT NULL, TRIM(a.`CardNo(Current)`) = TRIM(p.CardNo), TRIM(p.CardNo) IS NULL) 
            WHERE
            	TRIM( a.TempId ) = '{tempId.Trim}' AND a.ToInsertPayrollInput = 0")



                If amendmentPayrollInputUpdate.Tables(0).Rows.Count <> 0 Then

                    Dim partitionPayrollInput = amendmentPayrollInputUpdate.Tables(0).AsEnumerable().Partition(100)

                    For payroll As Integer = 0 To partitionPayrollInput.Count() - 1

                        For Each dd As Data.DataRow In partitionPayrollInput(payroll)

                            queryString.AppendLine($"
            UPDATE tpayroll_input SET 
            MaxicarePlanDescription = '{dd("MaxicarePlanDescription").ToString}',
            EECPSharing = '{dd("EECPSharing").ToString}',
            AnnualPremium = '{dd("AnnualPremium").ToString}',
            PercentageSharingEmployeepaidbeforepromotion = '{dd("PercentageSharingEmployeepaidbeforepromotion").ToString}',
            MonthlyPremiumbeforepromotion = '{dd("MonthlyPremiumbeforepromotion").ToString}',
            EarningsIDbeforePromotion = '{dd("EarningsIDbeforePromotion").ToString}',
            Terms = '{dd("Terms").ToString}',
            StartDatebeforepromotion = '{dd("StartDatebeforepromotion").ToString}',
            EndDatebeforepromotion = '{dd("EndDatebeforepromotion").ToString}',
            ANNUALPREMIUMafterpromotion = '{dd("ANNUALPREMIUMafterpromotion").ToString}',
            Percentagesharingafterpromotion = '{dd("Percentagesharingafterpromotion").ToString}',
            EarningsIDafterPromotion = '{dd("EarningsIDafterPromotion").ToString}',
            StopDeductionInstruction = '{dd("StopDeductionInstruction").ToString}',
            RefundinstructionEarningsID1 = '{dd("RefundinstructionEarningsID1").ToString}',
            RefundAmount1 = '{dd("RefundAmount1").ToString}',
            RefundPayoutDate1 = '{dd("RefundPayoutDate1").ToString}',
            RefundinstructionEarningsID2 = '{dd("RefundinstructionEarningsID2").ToString}',
            RefundAmount2 = '{dd("RefundAmount2").ToString}',
            RefundPayoutDate2 = '{dd("RefundPayoutDate2").ToString}',
            RefundinstructionEarningsID3 = '{dd("RefundinstructionEarningsID3").ToString}',
            RefundAmount3 = '{dd("RefundAmount3").ToString}',
            RefundPayoutDate3 = '{dd("RefundPayoutDate3").ToString}',
            RefundinstructionEarningsID4 = '{dd("RefundinstructionEarningsID4").ToString}',
            RefundAmount4 = '{dd("RefundAmount4").ToString}',
            RefundPayoutDate4 = '{dd("RefundPayoutDate4").ToString}',
            RefundinstructionEarningsID5 = '{dd("RefundinstructionEarningsID5").ToString}',
            RefundAmount5 = '{dd("RefundAmount5").ToString}',
            RefundPayoutDate5 = '{dd("RefundPayoutDate5").ToString}',
            ReintsructionID1 = '{dd("ReintsructionID1").ToString}',
            Reintsructedamount1 = '{dd("Reintsructedamount1").ToString}',
            Reintsructedamountperpayout1 = '{dd("Reintsructedamountperpayout1").ToString}',
            TermsforReinstruction1 = '{dd("TermsforReinstruction1").ToString}',
            StartdateforReinstruction1 = '{dd("StartdateforReinstruction1").ToString}',
            EnddateforReinstruction1 = '{dd("EnddateforReinstruction1").ToString}',
            ReintsructionID2 = '{dd("ReintsructionID2").ToString}',
            Reintsructedamount2 = '{dd("Reintsructedamount2").ToString}',
            Reintsructedamountperpayout2 = '{dd("Reintsructedamountperpayout2").ToString}',
            TermsforReinstruction2 = '{dd("TermsforReinstruction2").ToString}',
            StartdateforReinstruction2 = '{dd("StartdateforReinstruction2").ToString}',
            EnddateforReinstruction2 = '{dd("EnddateforReinstruction2").ToString}',
            ReintsructionID3 = '{dd("ReintsructionID3").ToString}',
            Reintsructedamount3 = '{dd("Reintsructedamount3").ToString}',
            Reintsructedamountperpayout3 = '{dd("Reintsructedamountperpayout3").ToString}',
            TermsforReinstruction3 = '{dd("TermsforReinstruction3").ToString}',
            StartdateforReinstruction3 = '{dd("StartdateforReinstruction3").ToString}',
            EnddateforReinstruction3 = '{dd("EnddateforReinstruction3").ToString}',
            ReintsructionID4 = '{dd("ReintsructionID4").ToString}',
            Reintsructedamount4 = '{dd("Reintsructedamount4").ToString}',
            Reintsructedamountperpayout4 = '{dd("Reintsructedamountperpayout4").ToString}',
            TermsforReinstruction4 = '{dd("TermsforReinstruction4").ToString}',
            StartdateforReinstruction4 = '{dd("StartdateforReinstruction4").ToString}',
            EnddateforReinstruction4 = '{dd("EnddateforReinstruction4").ToString}',
            ReintsructionID5 = '{dd("ReintsructionID5").ToString}',
            Reintsructedamount5 = '{dd("Reintsructedamount5").ToString}',
            Reintsructedamountperpayout5 = '{dd("Reintsructedamountperpayout5").ToString}',
            TermsforReinstruction5 = '{dd("TermsforReinstruction5").ToString}',
            StartdateforReinstruction5 = '{dd("StartdateforReinstruction5").ToString}',
            EnddateforReinstruction5 = '{dd("EnddateforReinstruction5").ToString}',
            Remarksforoffboardingcancellation = '{dd("Remarksforoffboardingcancellation").ToString}',
            Remarksfordeduction = '{dd("Remarksfordeduction").ToString}',
            PayrollInputPlanDesignGroup = '{dd("PayrollInputPlanDesignGroup").ToString}',
            Paycodebeforepromotion = '{dd("Paycodebeforepromotion").ToString}',
            Refundpaycode1 = '{dd("Refundpaycode1").ToString}',
            Refundpaycode2 = '{dd("Refundpaycode2").ToString}',
            Refundpaycode3 = '{dd("Refundpaycode3").ToString}',
            Refundpaycode4 = '{dd("Refundpaycode4").ToString}',
            Refundpaycode5 = '{dd("Refundpaycode5").ToString}',
            Reinstructionpaycode1 = '{dd("Reinstructionpaycode1").ToString}',
            Reinstructionpaycode2 = '{dd("Reinstructionpaycode2").ToString}',
            Reinstructionpaycode3 = '{dd("Reinstructionpaycode3").ToString}',
            Reinstructionpaycode4 = '{dd("Reinstructionpaycode4").ToString}',
            Reinstructionpaycode5 = '{dd("Reinstructionpaycode5").ToString}',
            DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
            ModifiedBy = '{frmLogin.LoginInfo.EmpEmail}'

            WHERE TRIM(UniqueID) = '{dd("UniqueID")}' 
            AND TRIM(PolicyNo) = TRIM('{dd("PolicyNoCurrent").ToString.Trim}') 
            AND IF(TRIM(CardNo) IS NOT NULL, TRIM(CardNo) = TRIM('{dd("CardNoCurrent").ToString.Trim}'), TRIM(CardNo) IS NULL);")
                        Next

                        Await ExecuteNonQueryAsync($"{queryString.ToString()}")
                        queryString.Clear()
                    Next
                End If

                ''to insert

                ''payrollInput
                Await ExecuteNonQueryAsync($"INSERT INTO `tpayroll_input`
                                                    (`UniqueID`,
                                                    `PolicyNo`,
                                                    `CardNo`,
                                                    `EmployeeNo`,
                                                    `LastName`,
                                                    `FirstName`,
                                                    `MiddleName`,
                                                    `Extension`,
                                                    `MaxicarePlanDescription`,
                                                    `EECPSharing`,
                                                    `AnnualPremium`,
                                                    `PercentageSharingEmployeepaidbeforepromotion`,
                                                    `MonthlyPremiumbeforepromotion`,
                                                    `EarningsIDbeforePromotion`,
                                                    `Terms`,
                                                    `StartDatebeforepromotion`,
                                                    `EndDatebeforepromotion`,
                                                    `ANNUALPREMIUMafterpromotion`,
                                                    `Percentagesharingafterpromotion`,
                                                    `MONTHLYPREMIUMafterpromotion`,
                                                    `EarningsIDafterPromotion`,
                                                    `StopDeductionInstruction`,
                                                    `RefundinstructionEarningsID1`,
                                                    `RefundAmount1`,
                                                    `RefundPayoutDate1`,
                                                    `RefundinstructionEarningsID2`,
                                                    `RefundAmount2`,
                                                    `RefundPayoutDate2`,
                                                    `RefundinstructionEarningsID3`,
                                                    `RefundAmount3`,
                                                    `RefundPayoutDate3`,
                                                    `RefundinstructionEarningsID4`,
                                                    `RefundAmount4`,
                                                    `RefundPayoutDate4`,
                                                    `RefundinstructionEarningsID5`,
                                                    `RefundAmount5`,
                                                    `RefundPayoutDate5`,
                                                    `ReintsructionID1`,
                                                    `Reintsructedamount1`,
                                                    `Reintsructedamountperpayout1`,
                                                    `TermsforReinstruction1`,
                                                    `StartdateforReinstruction1`,
                                                    `EnddateforReinstruction1`,
                                                    `ReintsructionID2`,
                                                    `Reintsructedamount2`,
                                                    `Reintsructedamountperpayout2`,
                                                    `TermsForReinstruction2`,
                                                    `StartdateforReinstruction2`,
                                                    `EnddateforReinstruction2`,
                                                    `ReintsructionID3`,
                                                    `Reintsructedamount3`,
                                                    `Reintsructedamountperpayout3`,
                                                    `TermsForReinstruction3`,
                                                    `StartdateforReinstruction3`,
                                                    `EnddateforReinstruction3`,
                                                    `ReintsructionID4`,
                                                    `Reintsructedamount4`,
                                                    `Reintsructedamountperpayout4`,
                                                    `TermsForReinstruction4`,
                                                    `StartdateforReinstruction4`,
                                                    `EnddateforReinstruction4`,
                                                    `ReintsructionID5`,
                                                    `Reintsructedamount5`,
                                                    `Reintsructedamountperpayout5`,
                                                    `TermsForReinstruction5`,
                                                    `StartdateforReinstruction5`,
                                                    `EnddateforReinstruction5`,
                                                    `Remarksforoffboardingcancellation`,
                                                    `Remarksfordeduction`,
                                                    `PayrollInputPlanDesignGroup`,
                                                    `Paycodebeforepromotion`,
                                                    `Refundpaycode1`,
                                                    `Refundpaycode2`,
                                                    `Refundpaycode3`,
                                                    `Refundpaycode4`,
                                                    `Refundpaycode5`,
                                                    `Reinstructionpaycode1`,
                                                    `Reinstructionpaycode2`,
                                                    `Reinstructionpaycode3`,
                                                    `Reinstructionpaycode4`,
                                                    `Reinstructionpaycode5`,
                                                    `SupervisorEmail`,
                                                    `Action`,
                                                    `CreatedDate`,
                                                    `CreatedBy`)
                                                    (Select 
                                                    a.`UniqueId`,
                                                    a.`PolicyNo(Current)`,
                                                    a.`CardNo(Current)`,
                                                    e.`EmployeeNo`,
                                                    e.`LastName`,
                                                    e.`FirstName`,
                                                    e.`MiddleName`,
                                                    e.`Extension`,
                                                    a.`MaxicarePlanDescription`,
                                                    a.`EECPSharing`,
                                                    a.`AnnualPremium`,
                                                    a.`PercentageSharingEmployeepaidbeforepromotion`,
                                                    a.`MonthlyPremiumbeforepromotion`,
                                                    a.`EarningsIDbeforePromotion`,
                                                    a.`Terms`,
                                                    a.`StartDatebeforepromotion`,
                                                    a.`EndDatebeforepromotion`,
                                                    a.`ANNUALPREMIUMafterpromotion`,
                                                    a.`Percentagesharingafterpromotion`,
                                                    a.`MONTHLYPREMIUMafterpromotion`,
                                                    a.`EarningsIDafterPromotion`,
                                                    a.`StopDeductionInstruction`,
                                                    a.`RefundinstructionEarningsID1`,
                                                    a.`RefundAmount1`,
                                                    a.`RefundPayoutDate1`,
                                                    a.`RefundinstructionEarningsID2`,
                                                    a.`RefundAmount2`,
                                                    a.`RefundPayoutDate2`,
                                                    a.`RefundinstructionEarningsID3`,
                                                    a.`RefundAmount3`,
                                                    a.`RefundPayoutDate3`,
                                                    a.`RefundinstructionEarningsID4`,
                                                    a.`RefundAmount4`,
                                                    a.`RefundPayoutDate4`,
                                                    a.`RefundinstructionEarningsID5`,
                                                    a.`RefundAmount5`,
                                                    a.`RefundPayoutDate5`,
                                                    a.`ReintsructionID1`,
                                                    a.`Reintsructedamount1`,
                                                    a.`Reintsructedamountperpayout1`,
                                                    a.`TermsforReinstruction1`,
                                                    a.`StartdateforReinstruction1`,
                                                    a.`EnddateforReinstruction1`,
                                                    a.`ReintsructionID2`,
                                                    a.`Reintsructedamount2`,
                                                    a.`Reintsructedamountperpayout2`,
                                                    a.`TermsForReinstruction2`,
                                                    a.`StartdateforReinstruction2`,
                                                    a.`EnddateforReinstruction2`,
                                                    a.`ReintsructionID3`,
                                                    a.`Reintsructedamount3`,
                                                    a.`Reintsructedamountperpayout3`,
                                                    a.`TermsForReinstruction3`,
                                                    a.`StartdateforReinstruction3`,
                                                    a.`EnddateforReinstruction3`,
                                                    a.`ReintsructionID4`,
                                                    a.`Reintsructedamount4`,
                                                    a.`Reintsructedamountperpayout4`,
                                                    a.`TermsForReinstruction4`,
                                                    a.`StartdateforReinstruction4`,
                                                    a.`EnddateforReinstruction4`,
                                                    a.`ReintsructionID5`,
                                                    a.`Reintsructedamount5`,
                                                    a.`Reintsructedamountperpayout5`,
                                                    a.`TermsForReinstruction5`,
                                                    a.`StartdateforReinstruction5`,
                                                    a.`EnddateforReinstruction5`,
                                                    a.`Remarksforoffboardingcancellation`,
                                                    a.`Remarksfordeduction`,
                                                    a.`PayrollInputPlanDesignGroup`,
                                                    a.`Paycodebeforepromotion`,
                                                    a.`Refundpaycode1`,
                                                    a.`Refundpaycode2`,
                                                    a.`Refundpaycode3`,
                                                    a.`Refundpaycode4`,
                                                    a.`Refundpaycode5`,
                                                    a.`Reinstructionpaycode1`,
                                                    a.`Reinstructionpaycode2`,
                                                    a.`Reinstructionpaycode3`,
                                                    a.`Reinstructionpaycode4`,
                                                    a.`Reinstructionpaycode5`,
                                                    a.`SupervisorEmail`,
                                                    a.`PayrollInputAction`,
                                                    a.`DateReported`,
                                                    a.`ReportedBy`
                                                    From tamendment a
                                                    inner join tenrollment e on TRIM(e.UniqueId) = TRIM(a.UniqueId) AND TRIM(e.PolicyNo) = TRIM(a.`PolicyNo(Current)`)
                                                    where TRIM(a.ToInsertPayrollInput) = '1' and TRIM(a.TempId) = '{tempId}');")


            End If

            If valids.Contains("Enrollment") Then
                Dim enrollmentTable = Await ExecuteQueryAsync($"SELECT
            TRIM(a.UniqueId) AS 'UniqueID',
            TRIM(a.`PolicyNo(Current)`) AS 'PolicyNoCurrent',
            TRIM(a.`CardNo(Current)`) AS 'CardNoCurrent',
            (CASE WHEN a.PolicyNo = '' or a.PolicyNo is null THEN e.PolicyNo ELSE a.PolicyNo END) PolicyNo,
            (CASE WHEN a.NewUniqueId = '' or a.NewUniqueId is null THEN e.UniqueId ELSE a.NewUniqueId END) NewUniqueId,
            (CASE WHEN a.CardNo = '' or a.CardNo is null THEN e.CardNo ELSE a.CardNo END) CardNo,
            (CASE WHEN a.EmployeeNo = '' or a.EmployeeNo is null THEN e.EmployeeNo ELSE a.EmployeeNo END) EmployeeNo,
            (CASE WHEN a.LastName = '' or a.LastName is null THEN e.LastName ELSE a.LastName END) LastName,
            (CASE WHEN a.FirstName = '' or a.FirstName is null THEN e.FirstName ELSE a.FirstName END) FirstName,
            (CASE WHEN a.MiddleName = '' or a.MiddleName is null THEN e.MiddleName WHEN a.MiddleName = 'blank' THEN '' ELSE a.MiddleName END) MiddleName,
            (CASE WHEN a.Extension = '' or a.Extension is null THEN e.Extension WHEN a.Extension = 'blank' THEN '' ELSE a.Extension END) Extension,
            (CASE WHEN a.Gender = '' or a.Gender is null THEN e.Gender ELSE a.Gender END) Gender,
            (CASE WHEN a.MemberType = '' or a.MemberType is null THEN e.MemberType ELSE a.MemberType END) MemberType,
            (CASE WHEN a.BirthDate = '' or a.BirthDate is null THEN e.BirthDate ELSE a.BirthDate END) BirthDate,
            (CASE WHEN a.RelationShip = '' or a.RelationShip is null THEN e.RelationShip ELSE a.RelationShip END) RelationShip,
            (CASE WHEN a.CivilStatus = '' or a.CivilStatus is null THEN e.CivilStatus ELSE a.CivilStatus END) CivilStatus,
            (CASE WHEN a.`Rank` = '' or a.`Rank` is null THEN e.`Rank` ELSE a.`Rank` END) AS 'Rank',
            (CASE WHEN a.AssignmentCategory = '' or a.AssignmentCategory is null THEN e.AssignmentCategory ELSE a.AssignmentCategory END) AssignmentCategory,
            (CASE WHEN a.DateHired = '' or a.DateHired is null THEN e.DateHired ELSE a.DateHired END) DateHired,
            (CASE WHEN a.RegDate = '' or a.RegDate is null THEN e.RegDate ELSE a.RegDate END) RegDate,
            (CASE WHEN a.PlanDesignGroup = '' or a.PlanDesignGroup is null THEN e.PlanDesignGroup ELSE a.PlanDesignGroup END) PlanDesignGroup,
            (CASE WHEN a.BranchCode = '' or a.BranchCode is null THEN e.BranchCode ELSE a.BranchCode END) BranchCode,
            (CASE WHEN a.CurrentEntity = '' or a.CurrentEntity is null THEN e.CurrentEntity ELSE a.CurrentEntity END) CurrentEntity,
            (CASE WHEN a.DateEndorsedToMaxicare = '' or a.DateEndorsedToMaxicare is null THEN e.DateEndorsedToMaxicare ELSE a.DateEndorsedToMaxicare END) DateEndorsedToMaxicare,
            (CASE WHEN a.DateReceivedFromMaxicare = '' or a.DateReceivedFromMaxicare is null THEN e.DateReceivedFromMaxicare ELSE a.DateReceivedFromMaxicare END) DateReceivedFromMaxicare,
            (CASE WHEN a.UEFRemarksEndorsment = '' or a.UEFRemarksEndorsment is null THEN e.UEFRemarksEndorsment ELSE a.UEFRemarksEndorsment END) UEFRemarksEndorsment,
            (CASE WHEN a.Location = '' or a.Location is null THEN e.Location ELSE a.Location END) Location,
            (CASE WHEN a.EmployeeEmail = '' or a.EmployeeEmail is null THEN e.EmployeeEmail ELSE a.EmployeeEmail END) EmployeeEmail,
            (CASE WHEN a.SupervisorEmail = '' or a.SupervisorEmail is null THEN e.SupervisorEmail ELSE a.SupervisorEmail END) SupervisorEmail,
            (CASE WHEN a.PlanDesignGroupId = '' or a.PlanDesignGroupId is null THEN e.PlanDesignGroupId ELSE a.PlanDesignGroupId END) PlanDesignGroupId,
            (CASE WHEN a.`Status` = '' or a.`Status` is null THEN e.`Status` ELSE a.`Status` END) AS 'Status'
            FROM tenrollment e 
            INNER JOIN tamendment a on TRIM(e.UniqueId) = TRIM(a.UniqueId) AND TRIM(e.PolicyNo) = trim(a.`PolicyNo(Current)`) AND TRIM(e.CardNo) = trim(a.`CardNo(Current)`)
            WHERE TRIM(a.TempId) = '{tempId}';")

                ''Enrollment
                If enrollmentTable.Tables(0).Rows.Count <> 0 Then
                    Dim partitionEnrollement = enrollmentTable.Tables(0).AsEnumerable().Partition(100)

                    For enroll As Integer = 0 To partitionEnrollement.Count() - 1

                        For Each dd In partitionEnrollement(enroll)

                            queryString.AppendLine($"Update tenrollment SET
                                                            PolicyNo = '{dd("PolicyNo").ToString}',
                                                            UniqueId = '{dd("NewUniqueId").ToString}',
                                                            CardNo = '{dd("CardNo").ToString}',
                                                            EmployeeNo = '{dd("EmployeeNo").ToString}',
                                                            LastName = '{dd("LastName").ToString.Replace("'", "''").Trim()}',
                                                            FirstName = '{dd("FirstName").ToString.Replace("'", "''").Trim()}',
                                                            MiddleName = '{dd("MiddleName").ToString.Replace("'", "''").Trim()}',
                                                            Extension = '{dd("Extension")}',
                                                            Gender = '{dd("Gender").ToString}',
                                                            MemberType = '{dd("MemberType").ToString}',
                                                            BirthDate = '{dd("BirthDate").ToString}',
                                                            RelationShip = '{dd("RelationShip").ToString}',
                                                            CivilStatus = '{dd("CivilStatus").ToString}',
                                                            `Rank` = '{dd("Rank").ToString}',
                                                            AssignmentCategory = '{dd("AssignmentCategory").ToString}',
                                                            DateHired = '{dd("DateHired").ToString}',
                                                            RegDate = '{dd("RegDate").ToString}',
                                                            PlanDesignGroup = '{dd("PlanDesignGroup").ToString}',
                                                            BranchCode = '{dd("BranchCode").ToString}',
                                                            CurrentEntity = '{dd("CurrentEntity").ToString}',
                                                            DateEndorsedToMaxicare = '{dd("DateEndorsedToMaxicare").ToString}',
                                                            DateReceivedFromMaxicare = '{dd("DateReceivedFromMaxicare").ToString}',
                                                            UEFRemarksEndorsment = '{dd("UEFRemarksEndorsment").ToString}',
                                                            Location = '{dd("Location").ToString}',
                                                            EmployeeEmail = '{dd("EmployeeEmail").ToString}',
                                                            SupervisorEmail = '{dd("SupervisorEmail").ToString}',
                                                            PlanDesignGroupId = '{dd("PlanDesignGroupId").ToString}',
                                                            `Status` = '{dd("Status").ToString}',
                                                            DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
                                                            ModifiedBy = '{frmLogin.LoginInfo.EmpEmail}'
                                                            where TRIM(UniqueID) = '{dd("UniqueID").ToString.Trim}' 
                                                            AND trim(PolicyNo) = trim('{dd("PolicyNoCurrent").ToString.Trim}') 
                                                            AND trim(CardNo) = trim('{dd("CardNoCurrent").ToString}');")

                            'frmMain.ReportStatus($"Saving enrollment {enrollmentTable.Tables(0).Rows.IndexOf(dd)}/{enrollmentTable.Tables(0).Rows.Count()}")
                        Next

                        Await ExecuteNonQueryAsync($"{queryString.ToString()}")
                        queryString.Clear()
                    Next

                End If
            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Shared Async Function UpdateDependents(ByVal dt As Data.DataTable) As Task
        Try

            Dim updateCmd As StringBuilder = New StringBuilder


            For Each dd In dt.Rows

                updateCmd.Append($"update tenrollment set 
UniqueId = '{dd("NewUniqueId").ToString.Trim}',
EmployeeNo = '{dd("NewEmployeeNo")}',
RegDate = '{dd("NewRegDate")}' ,
DateModified = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}',
ModifiedBy = '{frmLogin.LoginInfo.EmpName}'
WHERE TRIM(UniqueId) = trim('{dd("DepUniqueId")}') 
AND TRIM(PolicyNo) = trim('{dd("PolicyNo(Current)")}') 
AND TRIM(CardNo) = trim('{dd("CardNo(Current)")}');")

            Next

            Await ExecuteNonQueryAsync(updateCmd.ToString())

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function CreateSixthMonthNotification(data As Data.DataRow) As StringBuilder

        Try
            Dim template As New StringBuilder
            Dim middleName = data("MiddleName").ToString
            If middleName.Trim.ToLower = "blank" Then
                middleName = ""
            End If

            template.AppendLine($"<p><strong>Dear Employee,</p>")
            template.AppendLine("<p>&nbsp;</p>")
            template.AppendLine($"<p>This is to inform that you may now enroll your eligible dependent/s within 10 calendar days upon receipt of this notification.</p>")
            template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/ETPMUwOdEOJHgQ36Rk_PzjgBZ34JkvmEedfNOKQlXavzFA?e=BoH1cn""> 6th Month Notification.</a> enrollment guidelines.</p>")

            template.AppendLine("<p>&nbsp;</p>")
            template.AppendLine($"<p>Enrollment is ONLINE through the MAXICARE Self-Service Enrollment tool: <a target=""_blank"" href=""https://enrollme.maxicare.com.ph/CNX2022/Activate""> https://enrollme.maxicare.com.ph/CNX2022/Activate.</a></p>")


            template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
            template.AppendLine($"<tbody>")
            template.AppendLine($"<tr>")
            template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
            template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
            template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
            template.AppendLine($"</tr>")

            template.AppendLine($"<tr>")
            template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
            template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {middleName}" }</td>")
            template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
            template.AppendLine($"</tr>")
            template.AppendLine($"</tbody>")
            template.AppendLine($"</table>")
            template.AppendLine("<p>&nbsp;</p>")
            template.AppendLine($"<p>Note: You need not enroll yourself as employees are automatically enrolled once eligible.</p>")
            template.AppendLine("<p>&nbsp;</p>")
            template.AppendLine($"<p>For more details, please see step by step guide for <a target=""_blank"" href=""{enrollMeLink}"">EnrollMe.</a></p>")
            template.AppendLine("<p>For any concern, please click ""Need Help?"" at EnrollMe tool.</p>")
            template.AppendLine("<p>For any technical issue, kindly send the screenshot of error to cnxsupport.enrollme@maxicare.com.ph.</p>")


            template.AppendLine($"<p>***For any other concern/s related to your HMO, please raise a non-IT Helpdesk ticket (https://helpdesk.concentrix.com/) or send an email to css.concentrix@maxicare.com.ph.</p>")
            template.AppendLine($"<p>&nbsp;</p>")
            template.AppendLine($"<p>*** This is a system generated email notification. Please do not reply.</p>")
            template.AppendLine($"<p>&nbsp;</p>")
            template.AppendLine("<p>&nbsp;</p>")

            Return template

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try


    End Function


    Shared Async Function AddSixthEmailMonthNotification(dt As Data.DataTable, fileName As String) As Task
        Try

            Dim insertCmd As StringBuilder = New StringBuilder

            Dim getWithSixMonthNotif = dt.AsEnumerable.Where(Function(x) x("UEFRemarksEndorsment").ToString.RemoveWhiteSpace = "RegularEmployeeRF").ToList()
            Dim sixMonthTemplate = New Data.DataTable()


            Using dSet As DataSet = DataService.ExecuteQuery($"SELECT * from temailtemplate WHERE REPLACE(TemplateName,' ', '') = 'SixthMonthNotification'")
                Dim newDataTable As New List(Of String)
                sixMonthTemplate = dSet.Tables(0)

            End Using
            For Each dd In getWithSixMonthNotif

                If dd("UEFRemarksEndorsment").ToString.Trim = "Regular Employee RF" Then



                    Dim emailBody = TemplateService.SixthMonthNotificationTemplate(sixMonthTemplate.AsEnumerable().FirstOrDefault()("Body"), dd) '' TemplateService.LoadEmailBody("Sixth Month Notification", dd)

                    Dim policyNo = dd("PolicyNo(Current)").ToString()
                    Dim cardNo = dd("CardNo(Current)").ToString()

                    If Not String.IsNullOrEmpty(dd("PolicyNo").ToString()) Then
                        policyNo = dd("PolicyNo").ToString()
                    End If


                    If Not String.IsNullOrEmpty(dd("CardNo").ToString()) Then
                        cardNo = dd("CardNo").ToString()
                    End If

                    insertCmd.Append($"INSERT INTO `temailqueues`
                                    (
                                    `Receiver`,
                                    `CC`,
                                    `Title`,
                                    `Body`,
                                    `IsSend`,
                                    `FileName`,
                                    `CreatedDate`,
                                    `UniqueId`,
                                    `PolicyNo`,
                                    `CardNo`,`Sender`)
                                    VALUES
                                    ('{dd("EmployeeEmail")}',
                                    '{dd("SupervisorEmail")}',
                                    '{sixMonthTemplate.AsEnumerable().FirstOrDefault()("Subject")}',
                                    '{emailBody}',
                                    '0',
                                    '{fileName}',
                                    '{DateTime.Now:yyyy-MM-dd HH:mm:ss}',
                                    '{dd("NewUniqueId")}',
                                    '{policyNo}',
                                    '{cardNo}',
                                    'Sixth Month Notification');
                                    ")

                    If Not frmAmendments.hasEmpNo Then
                        dd("EmployeeNo") = ""
                    End If

                    If Not frmAmendments.hasLastName Then
                        dd("LastName") = ""
                    End If

                    If Not frmAmendments.hasFirstName Then
                        dd("FirstName") = ""
                    End If

                    If Not frmAmendments.hasMiddleName Then
                        dd("MiddleName") = ""
                    End If

                    If Not frmAmendments.hasCardNo Then
                        dd("CardNo") = ""
                    End If
                End If
                frmMain.ReportStatus($"Creating Sixth Month Notification...{getWithSixMonthNotif.IndexOf(dd) + 1}/{getWithSixMonthNotif.Count}")
            Next

            If Not String.IsNullOrEmpty(insertCmd.ToString()) Then
                Await ExecuteNonQueryAsync(insertCmd.ToString())

            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Shared Async Function UpdateTransactionTables(ByVal tempId As String) As Task
        Try

            ''Enrollment
            Await ExecuteNonQueryAsync($"Insert Into tenrollment 
                                        (`tenrollment`.`UniqueId`,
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
                                            `OriginalExpiryDate`,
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
                                            `Status`)
                                            SELECT 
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
                                            `OriginalExpiryDate`,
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
                                           'Amendment Add',
                                           `DateReported`,
                                           `ReportedBy` as 'EnrolledBy',
                                           `Status`
                                        FROM `tamendment` where TRIM(TempId) = '{tempId}'
                                        ")

            If valids.Contains("PayrollInput") Then

                ''Payroll Input
                Await ExecuteNonQueryAsync($"Insert Into tpayroll_input 
(`UniqueID`,
    `PolicyNo`,
    `CardNo`,
    `EmployeeNo`,
    `LastName`,
    `FirstName`,
    `MiddleName`,
    `Extension`,
    `MaxicarePlanDescription`,
    `EECPSharing`,
    `AnnualPremium`,
    `PercentageSharingEmployeepaidbeforepromotion`,
    `MonthlyPremiumbeforepromotion`,
    `EarningsIDbeforePromotion`,
    `Terms`,
    `StartDatebeforepromotion`,
    `EndDatebeforepromotion`,
    `ANNUALPREMIUMafterpromotion`,
    `Percentagesharingafterpromotion`,
    `MONTHLYPREMIUMafterpromotion`,
    `EarningsIDafterPromotion`,
    `StopDeductionInstruction`,
    `RefundinstructionEarningsID1`,
    `RefundAmount1`,
    `RefundPayoutDate1`,
    `RefundinstructionEarningsID2`,
    `RefundAmount2`,
    `RefundPayoutDate2`,
    `RefundinstructionEarningsID3`,
    `RefundAmount3`,
    `RefundPayoutDate3`,
    `RefundinstructionEarningsID4`,
    `RefundAmount4`,
    `RefundPayoutDate4`,
    `RefundinstructionEarningsID5`,
    `RefundAmount5`,
    `RefundPayoutDate5`,
    `ReintsructionID1`,
    `Reintsructedamount1`,
    `Reintsructedamountperpayout1`,
    `TermsforReinstruction1`,
    `StartdateforReinstruction1`,
    `EnddateforReinstruction1`,
    `ReintsructionID2`,
    `Reintsructedamount2`,
    `Reintsructedamountperpayout2`,
    `TermsForReinstruction2`,
    `StartdateforReinstruction2`,
    `EnddateforReinstruction2`,
    `ReintsructionID3`,
    `Reintsructedamount3`,
    `Reintsructedamountperpayout3`,
    `TermsForReinstruction3`,
    `StartdateforReinstruction3`,
    `EnddateforReinstruction3`,
    `ReintsructionID4`,
    `Reintsructedamount4`,
    `Reintsructedamountperpayout4`,
    `TermsForReinstruction4`,
    `StartdateforReinstruction4`,
    `EnddateforReinstruction4`,
    `ReintsructionID5`,
    `Reintsructedamount5`,
    `Reintsructedamountperpayout5`,
    `TermsForReinstruction5`,
    `StartdateforReinstruction5`,
    `EnddateforReinstruction5`,
    `Remarksforoffboardingcancellation`,
    `Remarksfordeduction`,
    `PayrollInputPlanDesignGroup`,
    `IsFromAmendment`,
    `Paycodebeforepromotion`,
    `Refundpaycode1`,
    `Refundpaycode2`,
    `Refundpaycode3`,
    `Refundpaycode4`,
    `Refundpaycode5`,
    `Reinstructionpaycode1`,
    `Reinstructionpaycode2`,
    `Reinstructionpaycode3`,
    `Reinstructionpaycode4`,
    `Reinstructionpaycode5`,
    `SupervisorEmail`,
    `Action`,
    `FinalEndDateFFP`,
    `NoOfMonths`,
    `PremiumPerMonth`,
    `ProratedPremiumperannumbeforepromotion`,
    `Premiumfordeductionbeforepromotion`,
    `CompanyPaidamountbeforepromotion`,
    `PremiumforDeductionafterpromotion`,
    `FinalEndDateFFPPromotion`,
    `NoOfMonthsAfterPromotion`,
    `PremiumPerMonthafterPromotion`,
    `ProratedPremiumPerAnnumAfterPromotion`,
    `PremiumDeductionafterpromotion`,
    `Companypaidamountafterpromotion`,
    `TotalPremiumforDeductions`,
    `TotalProratedPremiumperAnnum`,
    `TotalRefundAmount`,
    `TotalReinstructionAmount`,
    `BalanceAmount`,
    `TotalCompanyPaidAmount`,
    `CreatedDate`,
    `CreatedBy`, 
    `ForUpdate`)
  SELECT `UniqueId`,
   `PolicyNo`,
   `CardNo`,
   `EmployeeNo`,
   `LastName`,
   `FirstName`,
   `MiddleName`,
   `Extension`,
   `MaxicarePlanDescription`,
   `EECPSharing`,
   `AnnualPremium`,
   `PercentageSharingEmployeepaidbeforepromotion`,
   `MonthlyPremiumbeforepromotion`,
   `EarningsIDbeforePromotion`,
   `Terms`,
   `StartDatebeforepromotion`,
   `EndDatebeforepromotion`,
   `ANNUALPREMIUMafterpromotion`,
   `Percentagesharingafterpromotion`,
   `MONTHLYPREMIUMafterpromotion`,
   `EarningsIDafterPromotion`,
   `StopDeductionInstruction`,
   `RefundinstructionEarningsID1`,
   `RefundAmount1`,
   `RefundPayoutDate1`,
   `RefundinstructionEarningsID2`,
   `RefundAmount2`,
   `RefundPayoutDate2`,
   `RefundinstructionEarningsID3`,
   `RefundAmount3`,
   `RefundPayoutDate3`,
   `RefundinstructionEarningsID4`,
   `RefundAmount4`,
   `RefundPayoutDate4`,
   `RefundinstructionEarningsID5`,
   `RefundAmount5`,
   `RefundPayoutDate5`,
   `ReintsructionID1`,
   `Reintsructedamount1`,
   `Reintsructedamountperpayout1`,
   `TermsforReinstruction1`,
   `StartdateforReinstruction1`,
   `EnddateforReinstruction1`,
   `ReintsructionID2`,
   `Reintsructedamount2`,
   `Reintsructedamountperpayout2`,
   `TermsForReinstruction2`,
   `StartdateforReinstruction2`,
   `EnddateforReinstruction2`,
   `ReintsructionID3`,
   `Reintsructedamount3`,
   `Reintsructedamountperpayout3`,
   `TermsForReinstruction3`,
   `StartdateforReinstruction3`,
   `EnddateforReinstruction3`,
   `ReintsructionID4`,
   `Reintsructedamount4`,
   `Reintsructedamountperpayout4`,
   `TermsForReinstruction4`,
   `StartdateforReinstruction4`,
   `EnddateforReinstruction4`,
   `ReintsructionID5`,
   `Reintsructedamount5`,
   `Reintsructedamountperpayout5`,
   `TermsForReinstruction5`,
   `StartdateforReinstruction5`,
   `EnddateforReinstruction5`,
   `Remarksforoffboardingcancellation`,
   `Remarksfordeduction`,
   `PayrollInputPlanDesignGroup`,
   '1' AS 'IsFromAmendment',
   `Paycodebeforepromotion`,
   `Refundpaycode1`,
   `Refundpaycode2`,
   `Refundpaycode3`,
   `Refundpaycode4`,
   `Refundpaycode5`,
   `Reinstructionpaycode1`,
   `Reinstructionpaycode2`,
   `Reinstructionpaycode3`,
   `Reinstructionpaycode4`,
   `Reinstructionpaycode5`,
   `SupervisorEmail`,
   `PayrollInputAction`,
   `FinalEndDateFFP`,
   `NoOfMonths`,
   `PremiumPerMonth`,
   `ProratedPremiumperannumbeforepromotion`,
   `Premiumfordeductionbeforepromotion`,
   `CompanyPaidamountbeforepromotion`,
   `PremiumforDeductionafterpromotion`,
   `FinalEndDateFFPPromotion`,
   `NoOfMonthsAfterPromotion`,
   `PremiumPerMonthafterPromotion`,
   `ProratedPremiumPerAnnumAfterPromotion`,
   `PremiumDeductionafterpromotion`,
   `Companypaidamountafterpromotion`,
   `TotalPremiumforDeductions`,
   `TotalProratedPremiumperAnnum`,
   `TotalRefundAmount`,
   `TotalReinstructionAmount`,
   `BalanceAmount`,
   `TotalCompanyPaidAmount`,
   `DateReported`,
   `ReportedBy`, `ForUpdate`
FROM `tamendment` where TRIM(TempId) = '{tempId}';
")

            End If

            If valids.Contains("PlanUpgrade") Then
                ''Plan upgrade 
                Await ExecuteNonQueryAsync($"Insert Into `tplan_upgrade` 
                                        (
                                            `UniqueId`,
                                            `EmployeeNo`,
                                            `FirstName`,
                                            `LastName`,
                                            `Extension`,
                                            `MiddleName`,
                                            `PromotedToLevel`,
                                            `PromotionDate`,
                                            `DateEndorsedToMaxicare`,
                                            `DateReceivedFromMaxicare`,
                                            `UEFRemarksForPromotrion`,
                                            `NewMBLAfterPromotion`,
                                            `NewPlanDesignGroupAfterPromotion`,
                                            `CancellationDate`,
                                            `Action`,
                                            `UploadedBy`,
                                            `DateReported`
                                        )
                                          SELECT `tamendment`.`UniqueId`,
                                            `EmployeeNo`,
                                            `FirstName`,
                                            `LastName`,
                                            `Extension`,
                                            `MiddleName`,
                                            `PromotedToLevel(Promotion)`,
                                            `PromotionDate`,
                                            `DateEndorsedToMaxicare(Promotion)`,
                                            `DateReceivedFromMaxicare(Promotion)`,
                                            `UEFRemarksForPromotrion`,
	                                        `NewMBLAfterPromotion`,
                                            `NewPlanDesignGroupAfterPromotion`,
                                            `CancellationDate(PlanUpgrade)`,
                                            'Amendment Add',
                                            `ReportedBy`,
                                            `DateReported`
                                        FROM `tamendment` where TRIM(TempId) = '{tempId}';
                                        ")
            End If

            If valids.Contains("Deduction") Then
                ''Actual Deduction
                Await ExecuteNonQueryAsync($"Insert Into `tactual_deduction` 
                                        (
                                            `UniqueId`,
                                            `PolicyNo`,
                                            `CardNo`,
                                            `Amount`,
                                            `PayoutDate`,
                                            `FirstName`,
                                            `LastName`,
                                            `Extension`,
                                            `MiddleName`,
                                            `CreatedDate`,
                                            `CreatedBy`,
                                            `Action`
                                        )
                                            SELECT 
                                            `UniqueId`,
                                            `PolicyNo`,
                                            `CardNo`,
                                            `Amount`,
                                            `PayoutDate`,
                                            `FirstName`,
                                            `LastName`,
                                            `Extension`,
                                            `MiddleName`,
                                            `DateReported`,
                                            `ReportedBy`,
                                            'Insert'
                                        FROM `tamendment` where TRIM(TempId) = '{tempId}';
                                        ")

            End If

            If valids.Contains("FinalPay") Then

                ''Full and Final Pay
                Await ExecuteNonQueryAsync($"Insert Into `tattrition_and_cancelation` 
                                        (
                                            `UniqueID`,
                                            `PolicyNo`,
                                            `CardNo`,
                                            `EmployeeNo`,
                                            `LastName`,
                                            `FirstName`,
                                            `MiddleName`,
                                            `Cancellationdate`,
                                            `Offboardingdate`,
                                            `DatereportedToMaxicare`,
                                            `DateReceivedFromMaxicareoffboardingcancellation`,
                                            `UEFRemarksendorsmentofoffboardingorcancellation`,
                                            `PromotedtoLEVEL`,
                                            `Cancellationdateafterpromotion`,
                                            `Offboardingdateafterpromotion`,
                                            `Datereportedafterpromotion`,
                                            `Remarksforoffboardingcancellation`,
                                            `TotalPremiumDeductions`,
                                            `Status`,
                                            `CreatedDate`,
                                            `CreatedBy`
                                        )
                                            SELECT `UniqueId`,
		                                    `PolicyNo`,
		                                    `CardNo`,
		                                    `EmployeeNo`,
		                                    `LastName`,
                                            `FirstName`,
                                            `MiddleName`,
                                            `Cancellationdate`,
                                            `Offboardingdate`,
                                            `DatereportedToMaxicare`,
                                            `DateReceivedFromMaxicareoffboardingcancellation`,
                                            `UEFRemarksendorsmentofoffboardingorcancellation`,
                                            `PromotedtoLEVEL`,
                                            `Cancellationdateafterpromotion`,
                                            `Offboardingdateafterpromotion`,
                                            `Datereportedafterpromotion`,
                                            `Remarksforoffboardingcancellation(FullAndFinalPay)`,
                                            `TotalPremiumDeductions`,
	                                        `FinalPayStatus`,
                                            `DateReported`,
	                                        `ReportedBy`
                                        FROM `tamendment` where TRIM(TempId) = '{tempId}';")


            End If




        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Public Shared Sub AddToUpdate_Dependent(ByVal dtSource As Data.DataTable, ByRef dependentUpdate As Data.DataTable, ByVal dd As Data.DataRow)
        Try

            If dtSource.Rows.Count >= 1 Then

                Dim depedentsForUpdate = dtSource.AsEnumerable.Where(Function(x) x("UniqueId").ToString.RemoveWhiteSpace = dd("UniqueId").ToString.RemoveWhiteSpace)

                If depedentsForUpdate IsNot Nothing Then
                    For Each du As DataRow In depedentsForUpdate.ToList

                        Dim newEmpNo = ""
                        Dim newRegDate = ""

                        Dim depUniqueIdMemberType = du("DepUniqueId").ToString.Split("_").ToArray

                        If Not String.IsNullOrEmpty(dd("EmployeeNo").ToString) Then
                            If dd("EmployeeNo").ToString.ToLower <> "blank" Then
                                newEmpNo = dd("EmployeeNo")

                            End If
                        Else
                            newEmpNo = depUniqueIdMemberType(0).ToString
                        End If

                        If Not String.IsNullOrEmpty(dd("RegDate").ToString) Then
                            If dd("RegDate").ToString.ToLower <> "blank" Then
                                newRegDate = Convert.ToDateTime(dd("RegDate")).Year
                            End If
                        Else
                            newRegDate = depUniqueIdMemberType(2).ToString
                        End If

                        dependentUpdate.Rows.Add(du("DepUniqueId").ToString, $"{newEmpNo}_{depUniqueIdMemberType(1)}_{newRegDate}", newEmpNo, dd("RegDate"), dd("PolicyNo(Current)"), dd("CardNo(Current)"))
                    Next
                End If
            End If




        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Shared Async Function AmendmentUpdate_Enrollment_ValidateExisting(data As Data.DataTable, exData As Data.DataTable, ByVal tempId As String, fileName As String, emailData As Data.DataTable) As Task(Of DataSet)

        Try

            frmMain.ReportStatus("Validating rows..")
            Dim tempTable As New System.Data.DataTable
            tempTable.Merge(data)

            'to replace policyno and cardno value to policyNo(Current) and cardNo(Current)
            Dim rowCount As Integer
            For Each dd As DataRow In data.Rows
                rowCount += 1
                Dim val = data.Rows(rowCount - 1)

                tempTable.Rows(rowCount - 1)("PolicyNo") = val("PolicyNo(Current)").ToString.Replace("'", "")
                tempTable.Rows(rowCount - 1)("CardNo") = val("CardNo(Current)").ToString.Replace("'", "")
            Next


            Await InsertTempEnrollment(tempTable, fileName, True)

            Using dSet As New DataSet
                Using exceptionDetails As New Data.DataTable

                    exceptionDetails.Merge(exData)
                    exceptionDetails.Rows.Clear()

                    Using validRows As New Data.DataTable
                        validRows.Merge(data)
                        'validRows.Columns.Add("NewUniqueId")
                        validRows.Rows.Clear()

                        Using exceptionRows As New Data.DataTable
                            exceptionRows.Merge(data)
                            'exceptionRows.Columns.Add("NewUniqueId")
                            exceptionRows.Rows.Clear()

                            ''--- Avalidate Existing 
                            Using getExisting As DataSet = Await ExecuteQueryAsync(ExistingValidationQuery(tempId, True))


                                Dim dependentUpdate = New Data.DataTable

                                dependentUpdate.Columns.Add("DepUniqueId")
                                dependentUpdate.Columns.Add("NewUniqueId")
                                dependentUpdate.Columns.Add("NewEmployeeNo")
                                dependentUpdate.Columns.Add("NewRegDate")
                                dependentUpdate.Columns.Add("PolicyNo(Current)")
                                dependentUpdate.Columns.Add("CardNo(Current)")


                                Dim getDependentCount As DataSet = Await ExecuteQueryAsync($"SELECT e.EmployeeNo,IFNULL(0,dd.DepCount) as 'DepCount'
                                                                                    FROM `tenrollment_temp` et
                                                                                    inner join tenrollment e on TRIM(et.EmployeeNo) = TRIM(e.EmployeeNo)
                                                                                    left join (select d.EmployeeNo, count(*) as 'DepCount' from tenrollment d where TRIM(d.MemberType) = 'Dependent' group by d.EmployeeNo) dd on TRIM(dd.EmployeeNo) = TRIM(et.EmployeeNo)
                                                                                    where TRIM(e.MemberType) = 'Principal' and TRIM(et.TempId) = '{tempId}'
                                                                                    group by e.EmployeeNo,dd.DepCount;
")

                                Dim dependentsUId As DataSet = Await ExecuteQueryAsync($"SELECT et.UniqueId,e.UniqueId as 'DepUniqueId',e.PolicyNo as 'PolicyNo(Current)',e.CardNo as 'CardNo(Current)' FROM tenrollment_temp et
                                                                                    inner join tenrollment e on TRIM(e.EmployeeNo) = TRIM(substring_index(et.UniqueId,'_',1))
                                                                                    where TRIM(e.MemberType) = 'Dependent' and TRIM(et.TempId) = '{tempId}';")

                                'data.Columns.Add("NewUniqueId")
                                For Each dd As DataRow In data.Rows

                                    Dim isNewId As Boolean = False

                                    If Not String.IsNullOrEmpty(dd("EmployeeNo").ToString) Or Not String.IsNullOrEmpty(dd("RegDate").ToString) Or Not String.IsNullOrEmpty(dd("MemberType").ToString) Then
                                        isNewId = True
                                    End If

                                    If valids.Contains("Enrollment") Then

                                        If EnrollmentDBValidations(exceptionDetails, getExisting.Tables(0), dd, getExisting.Tables(1), True) Then

                                            If dd("UEFRemarksEndorsment").ToString.Trim = "Regular Employee RF" Then

                                                Dim existingValues = getExisting.Tables(1).AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = dd("UniqueId").ToString.Trim).FirstOrDefault

                                                If String.IsNullOrEmpty(dd("EmployeeNo").ToString) Then
                                                    dd("EmployeeNo") = existingValues("EmployeeNo")
                                                Else
                                                    frmAmendments.hasEmpNo = True
                                                End If

                                                If String.IsNullOrEmpty(dd("LastName").ToString) Then
                                                    dd("LastName") = existingValues("LastName")
                                                Else
                                                    frmAmendments.hasLastName = True
                                                End If

                                                If String.IsNullOrEmpty(dd("FirstName").ToString) Then
                                                    dd("FirstName") = existingValues("FirstName")
                                                Else
                                                    frmAmendments.hasFirstName = True
                                                End If

                                                If String.IsNullOrEmpty(dd("MiddleName").ToString) Then
                                                    dd("MiddleName") = existingValues("MiddleName")
                                                Else
                                                    frmAmendments.hasMiddleName = True
                                                End If

                                                If String.IsNullOrEmpty(dd("CardNo").ToString) Then

                                                    dd("CardNo") = existingValues("CardNo")
                                                Else
                                                    frmAmendments.hasCardNo = True
                                                End If


                                                If String.IsNullOrEmpty(dd("SupervisorEmail").ToString) Then
                                                    dd("SupervisorEmail") = existingValues("SupervisorEmail")

                                                End If

                                                If String.IsNullOrEmpty(dd("EmployeeEmail").ToString) Then
                                                    dd("EmployeeEmail") = existingValues("EmployeeEmail")
                                                End If


                                            End If


                                            If isNewId Then
                                                ''-----Create Unique Id
                                                Dim uId = CreateUniqueId(dd, data, getDependentCount.Tables(0), getExisting.Tables(1))

                                                If uId = "No Principal" Then
                                                    AddInvalidRow(exceptionDetails, dd("RowNo").ToString, $"{dd("LastName").ToString.Trim},{dd("FirstName").ToString.Trim}", dd("EmployeeNo").ToString.Trim, "No Principal for this dependent")
                                                    exceptionRows.Rows.Add(dd.ItemArray)
                                                Else

                                                    dd("NewUniqueId") = uId
                                                    If Not String.IsNullOrEmpty(dd("RegDate").ToString) Then
                                                        dd("OriginalExpiryDate") = GetOriginalExpiryDate(dd("RegDate").ToString())
                                                    End If

                                                    AddToUpdate_Dependent(dependentsUId.Tables(0), dependentUpdate, dd)

                                                    validRows.Rows.Add(dd.ItemArray)
                                                End If
                                            Else

                                                dd("NewUniqueId") = dd("UniqueId")
                                                validRows.Rows.Add(dd.ItemArray)
                                            End If
                                        Else
                                            exceptionRows.Rows.Add(dd.ItemArray)
                                        End If
                                    Else
                                        validRows.Rows.Add(dd.ItemArray)
                                    End If

                                    frmMain.ReportStatus($"Validating Enrollment rows..{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")

                                Next

                                'data.Columns.Remove("NewUniqueId")

                                dSet.Tables.Add(validRows)
                                dSet.Tables.Add(exceptionDetails)
                                dSet.Tables.Add(exceptionRows)
                                dSet.Tables.Add(dependentUpdate)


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
            ExecuteNonQueryAsync($"delete from tenrollment_temp where TRIM(TempId) = '{tempId}'").Wait()

        End Try

    End Function

    Shared Sub RemoveWithException(exceptionRowsData As Data.DataTable, data As Data.DataTable)
        Try
            Dim index = 0
            For Each e As Data.DataRow In exceptionRowsData.Rows
                index = exceptionRowsData.Rows.IndexOf(e)

                data.Rows.RemoveAt(exceptionRowsData.Rows.IndexOf(e))

            Next

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub


    Public Shared Async Function SaveAmendmentUpdate(data As Data.DataTable, exData As Data.DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)

        Try


            frmMain.ReportStatus("Saving to data base...")
            Dim finalDataSet = New Data.DataSet
            Dim finalValidData = New Data.DataTable
            Dim finalExceptionRowsData = New Data.DataTable
            Dim finalExceptionDetailsData = New Data.DataTable
            Dim validatedEnrollmentData As DataSet = New DataSet


            validatedEnrollmentData = Await AmendmentUpdate_Enrollment_ValidateExisting(data, exData, tempId, "Enrollment_Template", New Data.DataTable)

            finalValidData = validatedEnrollmentData.Tables(0).Copy
            finalExceptionDetailsData = validatedEnrollmentData.Tables(1).Copy
            finalExceptionRowsData = validatedEnrollmentData.Tables(2).Copy


            If validatedEnrollmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertPayrollInput").ToString.Trim = "1").Any Then
                ''payroll input
                Dim validatedPayrollInputData As DataSet = Await ValidatePayrollInput(validatedEnrollmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertPayrollInput").ToString.Trim = "1").CopyToDataTable, exData, "PayrollInput_Template", tempId, True)

                'finalValidData.Merge(validatedPayrollInputData.Tables(0))

                'finalValidData.Columns.Remove("AmountForDeduction")
                'finalValidData.Columns.Remove("CurAction")
                'finalValidData.Columns.Remove("SubAction")

                finalExceptionDetailsData.Merge(validatedPayrollInputData.Tables(1))
                finalExceptionRowsData.Merge(validatedPayrollInputData.Tables(3))
                RemoveWithException(finalExceptionRowsData, finalValidData)
            End If

            If validatedEnrollmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertActualDeduction").ToString.Trim = "1").Any Then
                ''Actual deduction
                Dim validatedActualDeduction As DataSet = Await ValidateActualDeduction(validatedEnrollmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertActualDeduction").ToString.Trim = "1").CopyToDataTable, exData, "ActualDeduction_Template", tempId, True)

                'finalValidData.Merge(validatedActualDeduction.Tables(0))

                finalExceptionDetailsData.Merge(validatedActualDeduction.Tables(1))
                finalExceptionRowsData.Merge(validatedActualDeduction.Tables(3))
                RemoveWithException(finalExceptionRowsData, finalValidData)
            End If


            If validatedEnrollmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertFinalPay").ToString.Trim = "1").Any Then
                ''Final Pay
                Dim validatedFinalPay As DataSet = Await ValidateAttritionAndCancellation(validatedEnrollmentData.Tables(0).AsEnumerable.Where(Function(x) x("ToInsertFinalPay").ToString.Trim = "1").CopyToDataTable, exData, "Full_And_FinalPay_Template", tempId, True)

                'finalValidData.Merge(validatedFinalPay.Tables(0))

                'finalValidData.Columns.Remove("FullName")
                'finalValidData.Columns.Remove("CurStatus")
                'finalValidData.Columns.Remove("CreatedDate")
                'finalValidData.Columns.Remove("CreatedBy")

                finalExceptionDetailsData.Merge(validatedFinalPay.Tables(1))
                finalExceptionRowsData.Merge(validatedFinalPay.Tables(3))
                RemoveWithException(finalExceptionRowsData, finalValidData)

            End If

            'finalValidData.Columns.Remove("TempId")
            finalValidData.Columns.Remove("RowNo")

            If finalValidData.Columns.Contains("FullName") Then
                finalValidData.Columns.Remove("FullName")
            End If


            If finalValidData.Columns.Contains("ExceptionMessage") Then
                finalValidData.Columns.Remove("ExceptionMessage")
            End If

            Dim toInsert As Boolean = False

            Dim valid = finalValidData.Rows.Count
            Dim invalid = finalExceptionRowsData.Rows.Count

            If valid >= 1 And invalid >= 1 Then

                If MsgBox($"Your Amendment Update template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Amendment Update") = MsgBoxResult.Yes Then
                    toInsert = True
                Else
                    finalValidData.Rows.Clear()
                End If

            ElseIf valid >= 1 And invalid = 0 Then

                toInsert = True
            Else
                MsgBox($"Your Amendment Update template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Amendment Update")
            End If

            If toInsert Then
                frmMain.ReportStatus($"Saving to database...")
                Await ExecuteBulkLoaderAsync(fileName, "tamendment", finalValidData)


                Await UpdateTransactionTables_Update(tempId)

                Await AddSixthEmailMonthNotification(finalValidData, fileName)


                If valids.Contains("Enrollment") Then
                    If validatedEnrollmentData.Tables(3).Rows.Count >= 1 Then
                        Await UpdateDependents(validatedEnrollmentData.Tables(3))
                    End If
                End If

                If valids.Contains("FinalPay") Then
                    'update status amendment has value in FinalPayStatus column
                    Await UpdateFullAndFinalPay(finalValidData, True)
                End If

                If valids.Contains("FinalPay") Or valids.Contains("Deduction") Or valids.Contains("PlanUpgrade") Or valids.Contains("PayrollInput") Then
                    'add update amount task
                    Await AddUpdateAmountTask(finalValidData, fileName, True)

                End If


                MsgBox($"Your Amendment Update Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} valid rows{vbNewLine}{invalid} invalid rows. Please refer to the Exception tab.", vbInformation, "Save Amendment Add")


            End If

            'Audit Trail
            Await LoggerService.AuditTrailLogs(fileName)
            RemoveGeneratedColumns(finalExceptionRowsData)

            finalDataSet.Tables.Add(finalValidData)
            finalDataSet.Tables.Add(finalExceptionDetailsData)
            finalDataSet.Tables.Add(finalExceptionRowsData)


            Return finalDataSet


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Async Function SaveAmendment(data As Data.DataTable, exData As Data.DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)

        Try


            frmMain.ReportStatus("Saving to database...")
            Dim finalDataSet = New Data.DataSet
            Dim finalValidData = New Data.DataTable
            Dim finalExceptionRowsData = New Data.DataTable
            Dim finalExceptionDetailsData = New Data.DataTable
            Dim finalTemplateData = New Data.DataTable

            Dim toInsert As Boolean = False

            Dim valid = 0
            Dim invalid = 0

            ''Enrollment
            Dim validatedEnrollmentData As DataSet = Await EnrollmentValidateExisting(data, exData, tempId, "Enrollment_Template", New Data.DataTable, True)

            finalValidData = validatedEnrollmentData.Tables(0).Copy
            finalExceptionDetailsData = validatedEnrollmentData.Tables(1).Copy
            finalExceptionRowsData = validatedEnrollmentData.Tables(2).Copy

            If finalValidData.Rows.Count >= 1 Then
                ''Payroll Input
                If valids.Contains("PayrollInput") Then

                    Dim validatedPayrollInputData As DataSet = Await ValidatePayrollInput(finalValidData, exData, "PayrollInput_Template", tempId, True)

                    'validatedPayrollInputData.Tables(0).Columns.Remove("ReinstructionStartDate")
                    validatedPayrollInputData.Tables(0).Columns.Remove("AmountForDeduction")
                    validatedPayrollInputData.Tables(0).Columns.Remove("CurAction")
                    validatedPayrollInputData.Tables(0).Columns.Remove("SubAction")

                    finalValidData = validatedPayrollInputData.Tables(0).Copy

                    finalExceptionDetailsData.Merge(validatedPayrollInputData.Tables(1))
                    finalExceptionRowsData.Merge(validatedPayrollInputData.Tables(3))

                    validatedPayrollInputData.Dispose()

                End If

            End If

            If finalValidData.Rows.Count >= 1 Then

                ''Actual Deduction
                If valids.Contains("Deduction") Then
                    Dim validatedDeductionData As DataSet = Await ValidateActualDeduction(finalValidData, exData, "ActualDeduction_Template", tempId, True)


                    'validatedDeductionData.Tables(0).Columns.Remove("TempPayoutDate")


                    finalValidData = validatedDeductionData.Tables(0).Copy
                    finalExceptionDetailsData.Merge(validatedDeductionData.Tables(1))
                    finalExceptionRowsData.Merge(validatedDeductionData.Tables(3))

                    validatedDeductionData.Dispose()

                End If
            End If


            If finalValidData.Rows.Count >= 1 Then
                ''Final pay
                If valids.Contains("FinalPay") Then

                    Dim validatedFinalPayData As DataSet = Await ValidateAttritionAndCancellation(finalValidData, exData, "Full_And_FinalPay_Template", tempId, True)

                    validatedFinalPayData.Tables(0).Columns.Remove("Fullname")
                    validatedFinalPayData.Tables(0).Columns.Remove("CurStatus")
                    validatedFinalPayData.Tables(0).Columns.Remove("CreatedDate")
                    validatedFinalPayData.Tables(0).Columns.Remove("CreatedBy")

                    finalValidData = validatedFinalPayData.Tables(0).Copy

                    finalExceptionDetailsData.Merge(validatedFinalPayData.Tables(1))
                    finalExceptionRowsData.Merge(validatedFinalPayData.Tables(3))

                    validatedFinalPayData.Dispose()

                End If
            End If



            'finalValidData.Columns.Remove("TempId")

            valid = finalValidData.Rows.Count
            invalid = finalExceptionRowsData.Rows.Count

            finalValidData.Columns.Remove("RowNo")

            If valid >= 1 And invalid >= 1 Then

                If MsgBox($"Your Amendment Add template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Amendment Add") = MsgBoxResult.Yes Then
                    toInsert = True
                Else
                    finalValidData.Rows.Clear()
                End If

            ElseIf valid >= 1 And invalid = 0 Then

                toInsert = True
            Else
                MsgBox($"Your Amendment Add template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Amendment Add")
            End If

            If toInsert Then
                frmMain.ReportStatus($"Saving to database...")
                Await ExecuteBulkLoaderAsync(fileName, "tamendment", finalValidData)

                'Depending on template amendment action
                Await UpdateTransactionTables(tempId)

                If valids.Contains("FinalPay") Or valids.Contains("PayrollInput") Or valids.Contains("PayrollInput") Then
                    ''add update amount task
                    Await UpdateFullAndFinalPay(finalValidData, True)
                    Await AddUpdateAmountTask(finalValidData, fileName, False)

                End If

                'If valids.Contains("PlanUpgrade") Then
                '    Await UpdatePlaUpgradeStatus(finalValidData)
                'End If

                MsgBox($"Your Amendment Add Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows. Please refer to the Exception tab.", vbInformation, "Save Amendment Add")

            End If

            RemoveGeneratedColumns(finalExceptionRowsData)

            'Audit Trail
            Await LoggerService.AuditTrailLogs(fileName)

            finalDataSet.Tables.Add(finalValidData)
            finalDataSet.Tables.Add(finalExceptionDetailsData)
            finalDataSet.Tables.Add(finalExceptionRowsData)
            finalDataSet.Tables.Add(finalTemplateData)

            Return finalDataSet

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function



    Shared Sub RemoveGeneratedColumns(data As Data.DataTable)
        Try

            ''''----Remove exception rows extra columns that does not in the template
            data.Columns.Remove("TempId")
            data.Columns.Remove("ReportedBy")
            data.Columns.Remove("DateReported")
            data.Columns.Remove("Action")
            data.Columns.Remove("PayrollInputAction")

            If isUpdate Then

                If data.Columns.Contains("NewUniqueId") Then
                    data.Columns.Remove("NewUniqueId")
                End If


                data.Columns.Remove("ToInsertPayrollInput")
                data.Columns.Remove("ToInsertActualDeduction")
                data.Columns.Remove("ToInsertPlanUpgrade")
                data.Columns.Remove("ToInsertFinalPay")
            End If

            'data.Columns.Remove("UniqueID")
            data.Columns.Remove("OriginalExpiryDate")
            data.Columns.Remove("FinalPayStatus")


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Shared Function BuildColumns(data As Data.DataTable, row() As String, ByVal action As String) As Boolean

        Try

            Dim hasExceptionMessage As Boolean

            If action = "Add" Then
                data.Columns.Add("UniqueId")
            End If

            For Each c As String In row.ToList

                'If c = "*Deduction per payout" Or c = "Deduction per payout" Then
                '    c = "MonthlyPremiumbeforepromotion"
                'End If

                'Payroll Input
                c = PayrollInputService.RenameColumns(c, True)

                If c = "Exception Message" Then
                    hasExceptionMessage = True
                Else

                    c = c.Replace(vbLf, "").Replace("*", "").RemoveWhiteSpace

                    If c = "EffectivityDate" Then
                        c = "RegDate"
                    End If

                    data.Columns.Add(c)
                End If
            Next

            data.Columns.Add("Action")
            data.Columns.Add("DateReported")
            data.Columns.Add("ReportedBy")
            data.Columns.Add("PayrollInputAction")
            data.Columns.Add("OriginalExpiryDate")
            data.Columns.Add("TempId")
            data.Columns.Add("RowNo")

            data.Columns.Add("FinalPayStatus")

            If action = "Update" Then
                data.Columns.Add("NewUniqueId")

                data.Columns.Add("ToInsertPayrollInput")
                data.Columns.Add("ToInsertActualDeduction")
                data.Columns.Add("ToInsertPlanUpgrade")
                data.Columns.Add("ToInsertFinalPay")
                data.Columns.Add("NoOfMonths")
            End If

            Return hasExceptionMessage
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Shared Sub BuildRows(data As Data.DataTable, row As List(Of String), rowNo As Integer, ByVal tempId As String, fileName As String, actType As String)

        Try
            Dim newRow As List(Of String) = New List(Of String)
            If Not isUpdate Then

                newRow.Add("--") 'new column for UniqueId

            End If
            'from template
            For Each r In row

                Dim blank = ""

                If r.ToString.Replace("'", "").ToLower.RemoveWhiteSpace = "blank" Then
                    r = "blank"
                End If

                newRow.Add(r.Replace("~", " ").Replace("""", ""))

            Next


            'newRow.Add(Now.ToString("MM/dd/yyyy hh:mm:ss")) 'DateReported
            'newRow.Add(frmLogin.LoginInfo.EmpEmail) 'EnrolledBy 
            'newRow.Add(tempId) 'temp id
            'newRow.Add(rowNo + 1) 'rowno
            'newRow.Add("--") 'Original ExpiryDate
            'newRow.Add("--") 'Original ExpiryDate

            data.Rows.Add(newRow.ToArray)
            Dim val = data.Rows(rowNo - 1)

            'remove PolicyNo and CardNo single qoute
            data.Rows(rowNo - 1)("PolicyNo") = val("PolicyNo").ToString.Replace("'", "")
            data.Rows(rowNo - 1)("CardNo") = val("CardNo").ToString.Replace("'", "")


            data.Rows(rowNo - 1)("RegDate") = val("RegDate").ToString.ToDate2

            data.Rows(rowNo - 1)("BirthDate") = val("BirthDate").ToString.ToDate2

            data.Rows(rowNo - 1)("DateHired") = val("DateHired").ToString.ToDate2

            data.Rows(rowNo - 1)("DateEndorsedToMaxicare") = val("DateEndorsedToMaxicare").ToString.ToDate2

            data.Rows(rowNo - 1)("DateReceivedFromMaxicare") = val("DateReceivedFromMaxicare").ToString.ToDate2

            'new columns for action
            If fileName.Contains("Amendment_Add") Then
                data.Rows(rowNo - 1)("Action") = "Amendment Add"

            ElseIf fileName.Contains("Amendment_Update") Then
                data.Rows(rowNo - 1)("Action") = "Amendment Update"
            ElseIf fileName.Contains("Amendment_Delete") Then
                data.Rows(rowNo - 1)("Action") = "Amendment Delete"

            End If

            data.Rows(rowNo - 1)("DateReported") = Now.ToString("yyyy-MM-dd HH:mm:ss")
            data.Rows(rowNo - 1)("ReportedBy") = frmLogin.LoginInfo.EmpEmail
            data.Rows(rowNo - 1)("PayrollInputAction") = InitialAction(data.Rows(rowNo - 1))
            data.Rows(rowNo - 1)("OriginalExpiryDate") = "---"
            data.Rows(rowNo - 1)("TempId") = tempId
            data.Rows(rowNo - 1)("RowNo") = rowNo + 1
            data.Rows(rowNo - 1)("FinalPayStatus") = CheckStatus(data.Rows(rowNo - 1), True, actType)

            If isUpdate Then
                data.Rows(rowNo - 1)("NewUniqueId") = "---"
            End If



        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Shared Sub GetValidTransactions(dg As Data.DataTable)

        Try

            For Each dt In dg.Rows

                If isUpdate Then

                    ''Enrollement
                    If Not String.IsNullOrEmpty(dt("PolicyNo").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("CardNo").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("EmployeeNo").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("LastName").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("FirstName").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("MiddleName").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("Extension").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("Gender").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("MemberType").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("BirthDate").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("RelationShip").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("CivilStatus").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("Rank").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("AssignmentCategory").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("DateHired").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("RegDate").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("PlanDesignGroup").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("BranchCode").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("CurrentEntity").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("DateEndorsedToMaxicare").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("DateReceivedFromMaxicare").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("UEFRemarksEndorsment").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("Location").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("EmployeeEmail").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("SupervisorEmail").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("PlanDesignGroupId").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("Status").ToString.Trim) Then
                        If Not valids.Contains("Enrollment") Then
                            valids.Add("Enrollment")

                        End If

                    End If

                    If Not String.IsNullOrEmpty(dt("MaxicarePlanDescription").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EECPSharing").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("AnnualPremium").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("MonthlyPremiumbeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EarningsIDbeforePromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Terms").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StartDatebeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EndDatebeforepromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("ANNUALPREMIUMafterpromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Percentagesharingafterpromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("MONTHLYPREMIUMafterpromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EarningsIDafterPromotion").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StopDeductionInstruction").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundinstructionEarningsID1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundAmount1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundPayoutDate1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundinstructionEarningsID2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundAmount2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundPayoutDate2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundinstructionEarningsID3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundAmount3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundPayoutDate3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundinstructionEarningsID4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundAmount4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundPayoutDate4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundinstructionEarningsID5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundAmount5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("RefundPayoutDate5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("ReintsructionID1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamount1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamountperpayout1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("TermsforReinstruction1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StartdateforReinstruction1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EnddateforReinstruction1").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("ReintsructionID2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamount2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamountperpayout2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("TermsForReinstruction2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StartdateforReinstruction2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EnddateforReinstruction2").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("ReintsructionID3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamount3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamountperpayout3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("TermsForReinstruction3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StartdateforReinstruction3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EnddateforReinstruction3").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("ReintsructionID4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamount4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamountperpayout4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("TermsForReinstruction4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StartdateforReinstruction4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EnddateforReinstruction4").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("ReintsructionID5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamount5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Reintsructedamountperpayout5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("TermsForReinstruction5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("StartdateforReinstruction5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("EnddateforReinstruction5").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Remarksforoffboardingcancellation").ToString.Trim) Or
    Not String.IsNullOrEmpty(dt("Remarksfordeduction").ToString.Trim) Then

                        If Not valids.Contains("PayrollInput") Then
                            valids.Add("PayrollInput")

                        End If
                    End If


                    '' Planupgrade
                    If Not String.IsNullOrEmpty(dt("PromotedToLevel(Promotion)").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("PromotionDate").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("DateEndorsedToMaxicare(Promotion)").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("DateReceivedFromMaxicare(Promotion)").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("UEFRemarksForPromotrion").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("NewMBLAfterPromotion").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("NewPlanDesignGroupAfterPromotion").ToString.Trim) Then

                        If Not valids.Contains("PlanUpgrade") Then
                            valids.Add("PlanUpgrade")

                        End If
                    End If


                    ''Deduction
                    If Not String.IsNullOrEmpty(dt("Amount").ToString.Trim) Or Not String.IsNullOrEmpty(dt("PayoutDate").ToString.Trim) Then

                        If Not valids.Contains("Deduction") Then
                            valids.Add("Deduction")

                        End If
                    End If




                    If Not String.IsNullOrEmpty(dt("Cancellationdate").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("Offboardingdate").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("DatereportedToMaxicare").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("DateReceivedFromMaxicareoffboardingcancellation").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("UEFRemarksendorsmentofoffboardingorcancellation").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("PromotedtoLEVEL").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("Cancellationdateafterpromotion").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("Offboardingdateafterpromotion").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("Datereportedafterpromotion").ToString.Trim) Or
                Not String.IsNullOrEmpty(dt("Remarksforoffboardingcancellation(FullAndFinalPay)").ToString.Trim) Then

                        If Not valids.Contains("FinalPay") Then
                            valids.Add("FinalPay")

                        End If
                    End If


                Else

                    If Not valids.Contains("Enrollment") Then
                        valids.Add("Enrollment")

                    End If

                    ''PayrollInput
                    If Not String.IsNullOrEmpty(dt("MaxicarePlanDescription").ToString.Trim) Or Not String.IsNullOrEmpty(dt("EECPSharing").ToString.Trim) Or Not String.IsNullOrEmpty(dt("AnnualPremium").ToString.Trim) Or
                     Not String.IsNullOrEmpty(dt("PercentageSharingEmployeepaidbeforepromotion").ToString.Trim) Or Not String.IsNullOrEmpty(dt("MonthlyPremiumbeforepromotion").ToString.Trim) Or Not String.IsNullOrEmpty(dt("EarningsIDbeforePromotion").ToString.Trim) Or
                       Not String.IsNullOrEmpty(dt("Terms").ToString.Trim) Or Not String.IsNullOrEmpty(dt("StartDatebeforepromotion").ToString.Trim) Then

                        If Not valids.Contains("PayrollInput") Then
                            valids.Add("PayrollInput")

                        End If
                    End If

                    ''PlanUpgrade
                    If Not String.IsNullOrEmpty(dt("PromotedToLevel(Promotion)").ToString.Trim) Or Not String.IsNullOrEmpty(dt("PromotionDate").ToString.Trim) Or Not String.IsNullOrEmpty(dt("DateEndorsedToMaxicare(Promotion)").ToString.Trim) Or
                      Not String.IsNullOrEmpty(dt("DateReceivedFromMaxicare(Promotion)").ToString.Trim) Or Not String.IsNullOrEmpty(dt("UEFRemarksForPromotrion").ToString.Trim) Then

                        If Not valids.Contains("PlanUpgrade") Then
                            valids.Add("PlanUpgrade")

                        End If
                    End If

                    ''Deduction
                    If Not String.IsNullOrEmpty(dt("Amount").ToString.Trim) Or Not String.IsNullOrEmpty(dt("PayoutDate").ToString.Trim) Then

                        If Not valids.Contains("Deduction") Then
                            valids.Add("Deduction")

                        End If
                    End If

                    ''Final Pay
                    If Not String.IsNullOrEmpty(dt("DatereportedtoMaxicare").ToString.Trim) Or Not String.IsNullOrEmpty(dt("Datereceivedfrommaxicareoffboardingcancellation").ToString.Trim) Or
                    Not String.IsNullOrEmpty(dt("UEFRemarksendorsmentofoffboardingorcancellation").ToString.Trim) Then

                        If Not valids.Contains("FinalPay") Then
                            valids.Add("FinalPay")

                        End If
                    End If

                End If



            Next


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Public Shared Function LoadAmendment(fileName As String, ByVal tempId As String, RAndAC As DataSet, ByVal action As String) As DataSet

        Try
            If action = "Update" Then
                isUpdate = True
            Else
                isUpdate = False
            End If

            If fileName.Contains("Amendment_Add") Then
                CopyExcelContents(fileName, "Amendment_Add")
            ElseIf fileName.Contains("Amendment_Update") Then
                CopyExcelContents(fileName, "Amendment_Update")
            ElseIf fileName.Contains("Amendment_Delete") Then
                CopyExcelContents(fileName, "Amendment_Delete")
            End If


            Using dataSet = New DataSet

                Using dataTable = New Data.DataTable

                    Using dataTableExceptions = New Data.DataTable

                        Using exceptionRows = New Data.DataTable

                            dataTableExceptions.Columns.Add("Row")
                            dataTableExceptions.Columns.Add("Full Name")
                            dataTableExceptions.Columns.Add("Invalid Value")
                            dataTableExceptions.Columns.Add("Message")

                            Dim rows = Clipboard.GetText.Split(vbNewLine).Skip(1)


                            For i As Integer = 0 To rows.Count - 1

                                Try
                                    Dim row = rows(i).Split(vbTab)
                                    Dim hasExceptionMessage As Boolean

                                    If Not rows(i).Trim.ToString = "" Then

                                        If i = 0 Then

                                            hasExceptionMessage = BuildColumns(dataTable, rows(i).Split(vbTab), action)

                                            exceptionRows.Merge(dataTable)

                                            RemoveGeneratedColumns(exceptionRows)
                                            valids.Clear()
                                        Else

                                            Dim xrowList = rows(i).Replace(vbLf, " ").Replace(vbTab, "~")

                                            Dim rowList As List(Of String) = ExtraSpaceRemover.Split(xrowList).ToList


                                            If hasExceptionMessage Then
                                                rowList.RemoveAt(rowList.Count - 1)
                                            End If

                                            If fileName.Contains("Amendment_Delete") Then
                                                BuildAmendmentDeleteRows(dataTable, rowList, i, tempId, fileName)
                                                ValidateAmendTemplate(rowList, i, dataTable, dataTableExceptions, exceptionRows)

                                            Else 'for add or update amendment
                                                BuildRows(dataTable, rowList, i, tempId, fileName, action)

                                                'If valids.Count = 0 Then

                                                'End If

                                                GetValidTransactions(dataTable)

                                                If action = "Add" Then

                                                    EnrollmentValidateData(rowList, i, dataTable, dataTableExceptions, RAndAC, exceptionRows, True)

                                                    If valids.Contains("PayrollInput") Then
                                                        PayrollInputValidateData(dataTable, i, dataTableExceptions, exceptionRows, True, rowList)

                                                        Dim r = dataTable.Rows(i - 1)

                                                        If Not r("PayrollInputAction").ToString.Contains("Initial") Then
                                                            AddInvalidRow(dataTableExceptions, i + 1, $"{r("FirstName")} {r("LastName")}", $"Action: `{r("PayrollInputAction")}`", "[Payroll Input] - Invalid Action, please use Amendend Update for Refund or Reinstructure.")
                                                        End If

                                                    End If

                                                    If valids.Contains("PlanUpgrade") Then
                                                        PlanUpgradeValidateData(rowList, i, dataTable, dataTableExceptions, exceptionRows, True)

                                                    End If

                                                    If valids.Contains("Deduction") Then
                                                        DeductionValidateData(rowList, i, dataTable, dataTableExceptions, exceptionRows, True)

                                                    End If

                                                    If valids.Contains("FinalPay") Then
                                                        FinalPayValidateData(rowList, i, dataTable, dataTableExceptions, exceptionRows, True)
                                                    End If

                                                End If

                                                If action = "Update" Then

                                                    AmendmentUpdateValidateData(rowList, i, dataTable, dataTableExceptions, RAndAC, exceptionRows)

                                                End If

                                            End If

                                        End If
                                    End If

                                Catch ex As Exception

                                    RowExceptionLog(ex, i + 1, rows.ToString).Wait()

                                    AddInvalidRow(dataTableExceptions, i + 1, "---", "---", "Invalid Row")
                                    Continue For
                                End Try

                                frmMain.ReportStatus($"Validating rows... {dataTable.Rows.Count}/{rows.Count - 2}")
                            Next

                            If isUpdate Then
                                Get_ToInset(dataTable)
                                ValidateTo_Insert(dataTable, dataTableExceptions, exceptionRows)

                                ComputeDeductCalculation(dataTable, True) 'from payroll input
                                dataTable.Columns.Remove("NoOfMonths")
                            End If

                            If action = "Add" Then
                                PayrollInputCalculateDeductionAmount(dataTable)
                            End If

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

    'For Amendment Add Only
    Shared Sub PayrollInputCalculateDeductionAmount(data As System.Data.DataTable)
        Try

            Dim rowCount As Integer = 0
            For Each dd In data.Rows
                rowCount += 1

                Dim finalEndDate As String = String.Empty
                Dim noOfmonth As New Int32

                If dd("PayrollInputAction").ToString.Trim.Contains("Initial") Then

                    If Not String.IsNullOrEmpty(dd("AnnualPremium").ToString.Trim) And Not String.IsNullOrEmpty(dd("Terms").ToString.Trim) Then
                        If dd("AnnualPremium").ToString.Trim > 0 And IsNumeric(dd("Terms").ToString.Trim) > 0 Then

                            If Not String.IsNullOrEmpty(dd("RegDate").ToString.Trim) Then
                                data.Rows(rowCount - 1)("OriginalExpiryDate") = GetOriginalExpiryDate(dd("RegDate").ToString.Trim)
                            End If

                            If Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And Not String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And Not String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("CancellationDate(PlanUpgrade)").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And Not String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("CancellationDate(PlanUpgrade)").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And Not String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And Not String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("CancellationDate(PlanUpgrade)").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And Not String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("CancellationDate(PlanUpgrade)").ToString.Trim

                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Cancellationdate").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And Not String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Cancellationdate").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Cancellationdate").ToString.Trim

                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Cancellationdate").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And Not String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Cancellationdate").ToString.Trim
                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Cancellationdate").ToString.Trim) And String.IsNullOrEmpty(dd("CancellationDate(PlanUpgrade)").ToString.Trim) And String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Cancellationdate").ToString.Trim

                            ElseIf Not String.IsNullOrEmpty(dd("OriginalExpiryDate").ToString.Trim) And Not String.IsNullOrEmpty(dd("Offboardingdate").ToString.Trim) Then
                                finalEndDate = dd("Offboardingdate").ToString.Trim
                            Else
                                finalEndDate = dd("OriginalExpiryDate").ToString.Trim
                            End If

                            'Month difference
                            noOfmonth = DateDiff(DateInterval.Month, Convert.ToDateTime(dd("RegDate").ToString.Trim), Convert.ToDateTime(finalEndDate)) + 1

                            'Get days only
                            'Dim dateToday = Convert.ToDateTime(dd("RegDate").ToString.Trim).ToString("dd")
                            'If dateToday <> "01" Then
                            '    noOfmonth = noOfmonth + 1
                            'End If
                            Dim premiumPerMonths = Convert.ToDouble(dd("AnnualPremium").ToString.Trim) / 12
                            Dim percentageSharing = Convert.ToDecimal(dd("PercentageSharingEmployeepaidbeforepromotion").ToString.Replace("%", "")) / 100

                            Dim premiumForDeduction = (noOfmonth * premiumPerMonths * percentageSharing)

                            If premiumForDeduction <> 0 And Convert.ToDecimal(dd("Terms").ToString.Trim) <> 0 Then
                                data.Rows(rowCount - 1)("MonthlyPremiumbeforepromotion") = Math.Round(premiumForDeduction / Convert.ToDecimal(dd("Terms").ToString.Trim), 2)

                            End If

                        End If
                    End If
                End If

                If dd("PayrollInputAction").ToString.Trim.Contains("Reinstructure") Then

                    If Not String.IsNullOrEmpty(dd("ReintsructedAmount1").ToString.Trim) And Not String.IsNullOrEmpty(dd("TermsforReinstruction1")) Then
                        If Convert.ToDecimal(dd("ReintsructedAmount1").ToString.Trim) > 0 And Convert.ToDecimal(dd("TermsforReinstruction1").ToString.Trim) > 0 Then
                            data.Rows(rowCount - 1)("Reintsructedamountperpayout1") = Math.Round(Convert.ToDecimal(dd("ReintsructedAmount1").ToString.Trim) / Convert.ToDecimal(dd("TermsforReinstruction1").ToString.Trim), 2)
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd("ReintsructedAmount2").ToString.Trim) And Not String.IsNullOrEmpty(dd("TermsforReinstruction2")) Then
                        If Convert.ToDecimal(dd("ReintsructedAmount2").ToString.Trim) > 0 And Convert.ToDecimal(dd("TermsforReinstruction2").ToString.Trim) > 0 Then
                            data.Rows(rowCount - 1)("Reintsructedamountperpayout2") = Math.Round(Convert.ToDecimal(dd("ReintsructedAmount2").ToString.Trim) / Convert.ToDecimal(dd("TermsforReinstruction2").ToString.Trim), 2)
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd("ReintsructedAmount3").ToString.Trim) And Not String.IsNullOrEmpty(dd("TermsforReinstruction3")) Then
                        If Convert.ToDecimal(dd("ReintsructedAmount3").ToString.Trim) > 0 And Convert.ToDecimal(dd("TermsforReinstruction3").ToString.Trim) > 0 Then
                            data.Rows(rowCount - 1)("Reintsructedamountperpayout3") = Math.Round(Convert.ToDecimal(dd("ReintsructedAmount3").ToString.Trim) / Convert.ToDecimal(dd("TermsforReinstruction3").ToString.Trim), 2)
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd("ReintsructedAmount4").ToString.Trim) And Not String.IsNullOrEmpty(dd("TermsforReinstruction4")) Then
                        If Convert.ToDecimal(dd("ReintsructedAmount2").ToString.Trim) > 0 And Convert.ToDecimal(dd("TermsforReinstruction4").ToString.Trim) > 0 Then
                            data.Rows(rowCount - 1)("Reintsructedamountperpayout4") = Math.Round(Convert.ToDecimal(dd("ReintsructedAmount4").ToString.Trim) / Convert.ToDecimal(dd("TermsforReinstruction4").ToString.Trim), 2)
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dd("ReintsructedAmount5").ToString.Trim) And Not String.IsNullOrEmpty(dd("TermsforReinstruction5")) Then
                        If Convert.ToDecimal(dd("ReintsructedAmount5").ToString.Trim) > 0 And Convert.ToDecimal(dd("TermsforReinstruction5").ToString.Trim) > 0 Then
                            data.Rows(rowCount - 1)("Reintsructedamountperpayout5") = Math.Round(Convert.ToDecimal(dd("ReintsructedAmount5").ToString.Trim) / Convert.ToDecimal(dd("TermsforReinstruction5").ToString.Trim), 2)
                        End If
                    End If
                End If

            Next
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Shared Sub ValidateTo_Insert(data As Data.DataTable, dtExceptions As Data.DataTable, exceptionRows As Data.DataTable)

        Try


            Dim rowList = New Data.DataTable
            rowList = data.Copy

            rowList.Columns.Remove("TempId")
            rowList.Columns.Remove("ReportedBy")
            rowList.Columns.Remove("DateReported")
            rowList.Columns.Remove("Action")
            rowList.Columns.Remove("PayrollInputAction")
            rowList.Columns.Remove("NewUniqueId")
            rowList.Columns.Remove("ToInsertPayrollInput")
            rowList.Columns.Remove("ToInsertActualDeduction")
            rowList.Columns.Remove("ToInsertPlanUpgrade")
            rowList.Columns.Remove("ToInsertFinalPay")
            rowList.Columns.Remove("OriginalExpiryDate")
            rowList.Columns.Remove("FinalPayStatus")
            rowList.Columns.Remove("RowNo")

            ''payrollInput
            For Each dd As Data.DataRow In data.Rows
                Dim rows = rowList.AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = dd("UniqueId").ToString.Trim).FirstOrDefault

                Dim i = data.Rows.IndexOf(dd) + 1
                If dd("ToInsertPayrollInput").ToString = "1" Then

                    PayrollInputValidateData(data, i, dtExceptions, exceptionRows, True, rows.ItemArray.AsEnumerable.Select(Function(x) x.ToString).ToList)

                    'AddInvalidRow(dtExceptions, i + 1, "---", "---", "Invalid Row")

                End If
                frmMain.ReportStatus($"Validating for insert rows... {data.Rows.IndexOf(dd)}/{data.Rows.Count()}")
            Next


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub


    Private Shared Sub ValidateToInsert(dd As Data.DataRow, getExisting As Data.DataTable)
        Try

            Dim existing = getExisting.AsEnumerable().Where(Function(x) x("UniqueId").ToString.RemoveWhiteSpace = dd("UniqueId").ToString.RemoveWhiteSpace And
                                                                x("PolicyNo").ToString.RemoveWhiteSpace = dd("PolicyNo(Current)").ToString.RemoveWhiteSpace And
                                                                x("CardNo").ToString.RemoveWhiteSpace = dd("CardNo(Current)").ToString.RemoveWhiteSpace).FirstOrDefault

            If existing IsNot Nothing Then

                If Not String.IsNullOrEmpty(dd("MaxicarePlanDescription").ToString) Or
                       Not String.IsNullOrEmpty(dd("EECPSharing").ToString) Or
                       Not String.IsNullOrEmpty(dd("AnnualPremium").ToString) Or
                       Not String.IsNullOrEmpty(dd("PercentageSharingEmployeepaidbeforepromotion").ToString) Or
                       Not String.IsNullOrEmpty(dd("MonthlyPremiumbeforepromotion").ToString) Or
                       Not String.IsNullOrEmpty(dd("EarningsIDbeforePromotion").ToString) Or
                       Not String.IsNullOrEmpty(dd("Terms").ToString) Or
                       Not String.IsNullOrEmpty(dd("StartDatebeforepromotion").ToString) Or
                       Not String.IsNullOrEmpty(dd("EndDatebeforepromotion").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID1").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundAmount1").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundPayoutDate1").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID2").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundAmount2").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundPayoutDate2").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID3").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundAmount3").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundPayoutDate3").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID4").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundAmount4").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundPayoutDate4").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundinstructionEarningsID5").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundAmount5").ToString) Or
                       Not String.IsNullOrEmpty(dd("RefundPayoutDate5").ToString) Or
                       Not String.IsNullOrEmpty(dd("ReintsructionID1").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamount1").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout1").ToString) Or
                       Not String.IsNullOrEmpty(dd("TermsforReinstruction1").ToString) Or
                       Not String.IsNullOrEmpty(dd("StartdateforReinstruction1").ToString) Or
                       Not String.IsNullOrEmpty(dd("EnddateforReinstruction1").ToString) Or
                       Not String.IsNullOrEmpty(dd("ReintsructionID2").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamount2").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout2").ToString) Or
                       Not String.IsNullOrEmpty(dd("TermsforReinstruction2").ToString) Or
                       Not String.IsNullOrEmpty(dd("StartdateforReinstruction2").ToString) Or
                       Not String.IsNullOrEmpty(dd("EnddateforReinstruction2").ToString) Or
                       Not String.IsNullOrEmpty(dd("ReintsructionID3").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamount3").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout3").ToString) Or
                       Not String.IsNullOrEmpty(dd("TermsforReinstruction3").ToString) Or
                       Not String.IsNullOrEmpty(dd("StartdateforReinstruction3").ToString) Or
                       Not String.IsNullOrEmpty(dd("EnddateforReinstruction3").ToString) Or
                       Not String.IsNullOrEmpty(dd("ReintsructionID4").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamount4").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout4").ToString) Or
                       Not String.IsNullOrEmpty(dd("TermsforReinstruction4").ToString) Or
                       Not String.IsNullOrEmpty(dd("StartdateforReinstruction4").ToString) Or
                       Not String.IsNullOrEmpty(dd("EnddateforReinstruction4").ToString) Or
                       Not String.IsNullOrEmpty(dd("ReintsructionID5").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamount5").ToString) Or
                       Not String.IsNullOrEmpty(dd("Reintsructedamountperpayout5").ToString) Or
                       Not String.IsNullOrEmpty(dd("TermsforReinstruction5").ToString) Or
                       Not String.IsNullOrEmpty(dd("StartdateforReinstruction5").ToString) Or
                       Not String.IsNullOrEmpty(dd("EnddateforReinstruction5").ToString) Then


                    ''payrollInput
                    If existing("IsExistInPayrollInput").ToString.Trim = "0" Then
                        dd("ToInsertPayrollInput") = "1"
                    Else
                        dd("ToInsertPayrollInput") = "0"
                    End If

                Else
                    dd("ToInsertPayrollInput") = "0"
                End If



                If Not String.IsNullOrEmpty(dd("Amount").ToString) Or Not String.IsNullOrEmpty(dd("PayoutDate").ToString) Then

                    ''Deduction
                    If existing("IsExistInActualDeduction").ToString.Trim = "0" Then
                        dd("ToInsertActualDeduction") = "1"
                    Else

                        If existing("PayoutDate").ToString <> dd("PayoutDate").ToString Then

                            dd("ToInsertActualDeduction") = "1"
                        Else
                            dd("ToInsertActualDeduction") = "0"
                        End If
                    End If

                Else
                    dd("ToInsertActualDeduction") = "0"
                End If

                If Not String.IsNullOrEmpty(dd("PromotedToLevel(Promotion)").ToString) Or
                       Not String.IsNullOrEmpty(dd("PromotionDate").ToString) Or
                       Not String.IsNullOrEmpty(dd("DateEndorsedToMaxicare(Promotion)").ToString) Or
                       Not String.IsNullOrEmpty(dd("DateReceivedFromMaxicare(Promotion)").ToString) Or
                       Not String.IsNullOrEmpty(dd("UEFRemarksForPromotrion").ToString) Or
                       Not String.IsNullOrEmpty(dd("NewMBLAfterPromotion").ToString) Then
                    ''upgrade
                    If existing("IsExistInPlanUpgrade").ToString.Trim = "0" Then
                        dd("ToInsertPlanUpgrade") = "1"
                    Else
                        dd("ToInsertPlanUpgrade") = "0"
                    End If

                Else
                    dd("ToInsertPlanUpgrade") = "0"
                End If

                If Not String.IsNullOrEmpty(dd("DatereportedtoMaxicare").ToString) Or
                     Not String.IsNullOrEmpty(dd("Datereceivedfrommaxicareoffboardingcancellation").ToString) Or
                     Not String.IsNullOrEmpty(dd("UEFRemarksendorsmentofoffboardingorcancellation").ToString) Then

                    ''final
                    If existing("IsExistInFinalPay").ToString.Trim = "0" Then
                        dd("ToInsertFinalPay") = "1"
                    Else
                        dd("ToInsertFinalPay") = "0"
                    End If
                Else
                    dd("ToInsertFinalPay") = "0"
                End If


            Else
                dd("ToInsertPayrollInput") = "0"
                dd("ToInsertActualDeduction") = "0"
                dd("ToInsertPlanUpgrade") = "0"
                dd("ToInsertFinalPay") = "0"
            End If
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub
    Public Shared Sub Get_ToInset(data As Data.DataTable)
        Try
            Dim uIds = data.AsEnumerable().Select(Function(x) $"'{x("UniqueId").ToString.Trim}'").ToArray

            Dim getExisting = ExecuteQuery($"Select 
                                                e.UniqueId,
                                                e.FirstName,
                                                e.LastName,
                                                e.MiddleName,
                                                e.Extension,
                                                e.PolicyNo,
                                                e.CardNo,
                                                ad.PayoutDate,
                                                IF(TRIM(p.UniqueID) IS NULL AND TRIM(p.PolicyNo) IS NULL,'0','1') AS 'IsExistInPayrollInput',
                                                IF(TRIM(ad.UniqueId) IS NULL AND TRIM(ad.PolicyNo) IS NULL, '0', '1') AS 'IsExistInActualDeduction',
                                                IF(TRIM(pu.UniqueId) IS NULL AND TRIM(pu.PolicyNo) IS NULL, '0', '1') AS 'IsExistInPlanUpgrade',
                                                IF(TRIM(ac.UniqueId) IS NULL AND TRIM(ac.PolicyNo) IS NULL, '0', '1') AS 'IsExistInFinalPay'
                                                From tenrollment e
                                                left Join tpayroll_input p on TRIM(e.UniqueId) = TRIM(p.UniqueId) and TRIM(e.PolicyNo) = TRIM(p.PolicyNo)
                                                left Join tactual_deduction ad on TRIM(ad.UniqueId) = TRIM(e.UniqueId) and TRIM(e.PolicyNo) = TRIM(ad.PolicyNo)
                                                left Join tplan_upgrade pu on TRIM(pu.UniqueId) = TRIM(e.UniqueId) and TRIM(e.PolicyNo) = TRIM(pu.PolicyNo)
                                                left Join tattrition_and_cancelation ac on TRIM(ac.UniqueId) = TRIM(e.UniqueId) and TRIM(e.PolicyNo) = TRIM(ac.PolicyNo)
                                                WHERE TRIM(e.UniqueId) in ({String.Join(",", uIds)});")

            For Each dd In data.Rows
                ValidateToInsert(dd, getExisting.Tables(0))
                frmMain.ReportStatus($"Validating for updating rows... {data.Rows.IndexOf(dd)}/{data.Rows.Count()}")
            Next

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Shared Function GetRequiredField() As List(Of String)


        Dim rFields = New List(Of String)

        rFields.Add("Status")

        ''payroll input
        'rFields.Add("MaxicarePlanDescription")
        'rFields.Add("EECPSharing")
        'rFields.Add("AnnualPremium")
        'rFields.Add("PercentageSharingEmployeepaidbeforepromotion")
        'rFields.Add("MonthlyPremiumbeforepromotion")
        'rFields.Add("MonthlyPremiumbeforepromotion")
        'rFields.Add("EarningsIDbeforePromotion")
        'rFields.Add("Terms")
        'rFields.Add("StartDatebeforepromotion")
        'rFields.Add("EndDatebeforepromotion")
        'rFields.Add("PromotedToLevel")

        ''plan upgrade
        'rFields.Add("PromotedToLevel(Promotion)")
        'rFields.Add("PromotionDate")
        'rFields.Add("DateEndorsedToMaxicare(Promotion)")
        'rFields.Add("DateReceivedFromMaxicare(Promotion)")
        'rFields.Add("UEFRemarksForPromotrion")
        'rFields.Add("NewMBLAfterPromotion")

        ''Actual deduction
        rFields.Add("Amount")
        rFields.Add("PayoutDate")

        ''finalpay
        'rFields.Add("DatereportedtoMaxicare")
        'rFields.Add("Datereceivedfrommaxicareoffboardingcancellation")
        rFields.Add("UEFRemarksendorsmentofoffboardingorcancellation")


        Return rFields

    End Function

    Shared Sub AmendmentUpdateValidateData(row As List(Of String), rowcount As Integer, data As Data.DataTable, dataExeption As Data.DataTable, rs As DataSet, exceptionRows As Data.DataTable)

        Try
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim columnNames = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList
            Dim rCount = rowcount + 1
            Dim dCount = rowcount - 1


            Dim hasException As Boolean = False

            Dim name As Object = $"{data.Rows(dCount)("LastName")}, {data.Rows(dCount)("FirstName")}" ''$"{row(3)}, {row(4)}"


            Dim rank As String = ""
            Dim ac As String = ""
            For colCount As Int32 = 0 To row.Count - 1

                Dim cellValue As String = data.Rows(dCount)(columnNames(colCount)).ToString ''row(colCount)
                Dim columnName As String = columnNames(colCount)


                If Not String.IsNullOrEmpty(cellValue) Or Not String.IsNullOrWhiteSpace(cellValue) Then

                    AmendmentUpdate_TemplateValidation(columnName, cellValue, colCount, rCount, hasException, name, data, dataExeption, rs, rank, ac)
                    If columnName = "UniqueId" Then

                        If cellValue.Contains("_") Then
                            If cellValue.Split("_")(1).ToString.Contains("D") Then

                                If Not String.IsNullOrEmpty(data.Rows(dCount)("EmployeeNo")) Then
                                    AddInvalidRow(dataExeption, rCount, name, data.Rows(dCount)("EmployeeNo"), String.Format(uniqueId_validation_message, "EmployeeNo"))
                                    hasException = True
                                End If

                                If Not String.IsNullOrEmpty(data.Rows(dCount)("MemberType")) Then
                                    AddInvalidRow(dataExeption, rCount, name, data.Rows(dCount)("MemberType"), String.Format(uniqueId_validation_message, "MemberType"))
                                    hasException = True
                                End If

                                If Not String.IsNullOrEmpty(data.Rows(dCount)("RegDate")) Then
                                    AddInvalidRow(dataExeption, rCount, name, data.Rows(dCount)("RegDate"), String.Format(uniqueId_validation_message, "Effectivity Date"))
                                    hasException = True
                                End If

                            End If
                        End If

                    End If
                End If

                If columnName = "PolicyNo(Current)" Then
                    If cellValue = "" Or String.IsNullOrEmpty(cellValue) Then
                        AddInvalidRow(dataExeption, rCount, name, data.Rows(dCount)("PolicyNo(Current)"), String.Format(blank_validation_message, "PolicyNo(Current)"))
                        hasException = True

                    End If
                End If

                If columnName = "CardNo(Current)" Then
                    If cellValue = "" Or String.IsNullOrEmpty(cellValue) Then
                        AddInvalidRow(dataExeption, rCount, name, data.Rows(dCount)("CardNo(Current)"), String.Format(blank_validation_message, "CardNo(Current)"))
                        hasException = True
                    End If
                End If

                GC.Collect()
            Next

            '234968_P_2022',
            '100107194_P_2022',
            '100728860_P_2022',
            '102141116_P_2022',
            '102141215_P_2022',
            '102141231_P_2022',
            '102141845_P_2022',
            '102141999_P_2022',
            '100424646_P_2022',
            '982688_P_2022',
            '955208_P_2022',
            '101220247_P_2022',
            '101220247_D1_2022',
            '101220247_D2_2022',
            '101282205_P_2022',
            '101282205_D1_2022',
            '101282205_D2_2022',
            '101293139_P_2022',
            '101293139_D1_2022',
            '101297362_P_2022',
            '101297362_D1_2022',
            '100162658_P_2022',
            '100162658_D1_2022',
            '102133009_P_2022',
            '100162658_D2_2022'



            If Not String.IsNullOrEmpty(rank) And Not String.IsNullOrEmpty(ac) Then

                If validateRankAndAC(rank, ac) = "" Then
                    AddInvalidRow(dataExeption, rCount, name, $"{rank} -> {ac}", $"Invalid Rank And Assignment Category mapping, please see List of validations for details.")
                    hasException = True
                End If

            End If

            If data.Rows(dCount)("MemberType") = "Dependent" Then

                Dim dupDependent = $"{data.Rows(dCount)("EmployeeNo")}-{data.Rows(dCount)("FirstName")}-{ data.Rows(dCount)("LastName") }-{ data.Rows(dCount)("MiddleName")}-{data.Rows(dCount)("BirthDate")}"

                If data.AsEnumerable.Where(Function(x) ($"{x("EmployeeNo")}-{x("FirstName")}-{x("LastName") }-{x("MiddleName")}-{x("BirthDate")}").Trim = dupDependent.Trim).ToList.Count >= 2 Then
                    AddInvalidRow(dataExeption, rCount, name, name, $"Duplicate Dependent.")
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

    Public Shared Sub AmendmentUpdate_PayrollInputValidation(rowcount As Integer, ByRef hasException As Boolean, name As String, data As Data.DataTable, dataException As Data.DataTable)

        Try

            Dim ex As Boolean = False
            Dim val = data.Rows(rowcount - 2)

            Dim hasInitialException As Boolean = False
            Dim hasRefundException As Boolean = False
            Dim hasReintructureException As Boolean = False

            hasInitialException = ValidDateInitial(val, rowcount, data, dataException, True, name, True)

            'Validating Refund
            hasRefundException = ValidDateRefund(val, rowcount, dataException, name, True)

            'Validating Restructure
            hasReintructureException = ValidateReinstructure(val, rowcount, dataException, name, True)

            If hasInitialException Or hasRefundException Or hasReintructureException Then
                hasException = True
            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try


    End Sub


    Public Shared Sub AmendmentUpdate_TemplateValidation(columnName As String, cellValue As String, colCount As Integer, rowcount As Integer, ByRef hasException As Boolean, name As String, data As Data.DataTable, dataException As Data.DataTable, rs As DataSet, ByRef rank As String, ByRef assign As String, Optional isAmend As Boolean = False)

        Try

            Select Case columnName
#Region "Enrollment"
                Case "Status"

                    If cellValue.ToLower = "active" Or cellValue.ToLower = "inactive" Or cellValue.ToLower = "attrited" Or cellValue.ToLower = "cancelled" Then
                    Else
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, "Invalid Status.")
                        hasException = True
                    End If

                Case "UniqueId"
                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If EnrollmentService.IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(duplicate_validation_message, columnName))
                            hasException = True
                        End If
                    End If
                Case "EmployeeNo"
                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If EnrollmentService.IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Duplicate {Principal} {columnName}")
                            hasException = True
                        End If
                    End If

                Case "PolicyNo"
                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If EnrollmentService.IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(duplicate_validation_message, columnName))
                            hasException = True
                        End If
                    End If

                Case "CardNo"
                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If EnrollmentService.IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(duplicate_validation_message, columnName))
                            hasException = True
                        End If
                    End If


                Case "MemberType"
                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        Dim mType As New List(Of String)
                        mType.Add(Principal.Trim)
                        mType.Add(Dependent.Trim)

                        If Not mType.Contains(cellValue.ToString.Trim) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(memberType_validation_message, columnName))
                            hasException = True
                        End If
                    End If



                Case "AssignmentCategory"


                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If Not rs.Tables(0).AsEnumerable().Any(Function(x) x.Field(Of String)("name").ToLower.Trim = cellValue.ToString.ToLower.Trim) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}")
                            hasException = True
                        Else
                            assign = cellValue.ToString
                        End If
                    End If
                Case "Rank"
                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If Not rs.Tables(1).AsEnumerable().Any(Function(x) x.Field(Of String)("name").ToLower.Trim = cellValue.ToString.ToLower.Trim) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}")
                            hasException = True
                        Else
                            rank = cellValue.ToString

                        End If
                    End If


                Case "BirthDate", "DateHired", "DateHired", "RegDate", "DateEndorsedToMaxicare", "DateReceivedFromMaxicare"
                    If columnName = "RegDate" Then
                        columnName = "Effectivity Date"
                    End If

                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If Not IsDate(cellValue.ToString) Then

                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid Date {columnName}")
                            hasException = True
                        Else


                            If Not ValidateDateFormat(cellValue.ToString) Then
                                EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy.")
                                hasException = True
                            End If
                        End If
                    End If
                Case "FirstName", "LastName", "Gender", "Relationship", "CivilStatus", "PlanDesignGroup", "BranchCode", "CurrentEntity", "UEFRemarksEndorsment",
                    "Location", "Employee", "UEFRemarksEndorsment", "UEFRemarksEndorsment", "UEFRemarksEndorsment", "UEFRemarksEndorsment", "Status"

                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    End If
                Case "EmployeeEmail"

                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If Not IsValidEmail(cellValue.Trim) Then
                            EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(invalidEmail_validation_message, columnName))
                            hasException = True
                        End If
                    End If
                Case "SupervisorEmail"

                    If cellValue.ToLower.Trim.RemoveWhiteSpace = "blank" Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(blank_validation_message, columnName))
                        hasException = True
                    Else
                        If cellValue.Contains(",") Then
                            Dim supEmails = cellValue.Split(",").ToList

                            For Each e In supEmails
                                If Not IsValidEmail(e) Then
                                    EnrollmentService.AddInvalidRow(dataException, rowcount, name, e, String.Format(invalidEmail_validation_message, columnName))
                                    hasException = True
                                End If
                            Next
                        Else
                            If Not IsValidEmail(cellValue.Trim) Then
                                EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(invalidEmail_validation_message, columnName))
                                hasException = True

                            End If
                        End If
                    End If


#End Region

            End Select




            If cellValue.Trim = "blank" Then

                If GetRequiredField().Where(Function(x) x.ToLower.Trim = columnName.ToLower.Trim).Any Then

                    AddInvalidRow(dataException, rowcount, name, cellValue, String.Format(blank_validation_message, columnName))
                    hasException = True

                End If
            Else


#Region "PayrollINput"

                AmendmentUpdate_PayrollInputValidation(rowcount, hasException, name, data, dataException)

#End Region

#Region "Planupgrade"

                Select Case columnName

                    Case "NewMBLAfterPromotion"
                        If IsNumeric(cellValue.ToString.Trim) = False Then
                            AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}, must be numeric value")
                            hasException = True
                        End If

                    Case "PromotionDate", "DateEndorsedToMaxicare(Promotion)", "DateReceivedFromMaxicare(Promotion)"
                        If Not IsDate(cellValue.ToString) Then
                            AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid Date {columnName}")
                            hasException = True
                        Else
                            If Not ValidateDateFormat(cellValue.ToString) Then
                                AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If
                End Select




#End Region

#Region "ACtual deduction"


                Select Case columnName

                    Case "Amount"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If IsNumeric(cellValue.ToString().Replace(vbLf, "")) = False Or UtilityService.ValidateAmoutValue(cellValue) Then
                                AddInvalidRow(dataException, rowcount, name, cellValue.ToString, "Invalid amount")
                                hasException = True
                            End If
                        End If

                    Case "PayoutDate"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If
                End Select

#End Region

#Region "Full and final pay"

                Select Case columnName

                    Case "Cancellationdate"
                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If

                        End If

                    Case "Offboardingdate"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If


                        End If

                    Case "DatereportedtoMaxicare"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If


                    Case "Datereceivedfrommaxicareoffboardingcancellation"


                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                    Case "Cancellationdateafterpromotion"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                    Case "Offboardingdateafterpromotion"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                    Case "Datereportedafterpromotion"

                        If Not String.IsNullOrEmpty(cellValue) Then
                            If Not UtilityService.ValidateDateFormat(cellValue) Then
                                AddInvalidRow(dataException, rowcount, $"{name}", cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                                hasException = True
                            End If
                        End If

                End Select


#End Region

            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub





    Shared Sub AddInvalidRow(exTable As Data.DataTable, row As String, name As String, invalidValue As String, message As String)
        Try

            exTable.Rows.Add(row, name, invalidValue, message)
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub



#Region "Amendment Delete"

    Public Shared Async Function SaveAmendmentDelete(data As Data.DataTable, exData As Data.DataTable, fileName As String, bulk As Boolean, ByVal tempId As String) As Task(Of DataSet)
        Try
            Dim finalDataSet = New Data.DataSet
            Dim finalValidData = New Data.DataTable
            Dim finalExceptionRowsData = New Data.DataTable
            Dim finalExceptionDetailsData = New Data.DataTable
            Dim finalTemplateData = New Data.DataTable

            Dim toInsert As Boolean = False

            Dim valid = 0
            Dim invalid = 0

            Dim validateEnrollSet As DataSet = Await ValidateAmendDelete(data, exData, fileName, tempId)


            finalValidData = validateEnrollSet.Tables(0).Copy
            finalValidData.Columns.Remove("IsPrincipal")
            finalValidData.Columns.Remove("EmployeeNo")
            finalValidData.Columns.Remove("PayrollInputAction")
            finalValidData.Columns.Remove("OriginalExpiryDate")
            finalValidData.Columns.Remove("RowNo")

            finalExceptionDetailsData = validateEnrollSet.Tables(1).Copy
            finalExceptionRowsData = validateEnrollSet.Tables(2).Copy
            finalTemplateData = validateEnrollSet.Tables(3).Copy

            valid = finalValidData.Rows.Count
            invalid = finalExceptionRowsData.Rows.Count

            If valid >= 1 And invalid >= 1 Then

                If MsgBox($"Your Amendment Delete template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found{vbNewLine}{vbNewLine}Do you want to save valid rows?                         ", vbYesNo + vbExclamation, "Save Amendment Add") = MsgBoxResult.Yes Then
                    toInsert = True
                Else
                    finalValidData.Rows.Clear()
                End If

            ElseIf valid >= 1 And invalid = 0 Then

                toInsert = True
            Else
                MsgBox($"Your Amendment Delete template has been validated with following summary:{vbNewLine}{vbNewLine}{valid} valid rows found{vbNewLine}{invalid} invalid rows found.{vbNewLine}{vbNewLine}Please refer to the Exception tab.", MessageBoxIcon.Error, "Save Amendment Add")
            End If

            If toInsert Then
                frmMain.ReportStatus($"Saving to database...")
                Await ExecuteBulkLoaderAsync(fileName, "tamendment", finalValidData)

                'Removing Amendments to enrollment
                Await RemoveAmendments(validateEnrollSet.Tables(0))
                MsgBox($"Your Amendment Delete Template has been processed. You may refer to the following summary:{vbNewLine}{vbNewLine}{valid} valid rows{vbNewLine}{invalid} invalid rows. Please refer to the Exception tab.", vbInformation, "Save Amendment Add")

            End If


            'Audit Trail
            Await LoggerService.AuditTrailLogs(fileName)

            finalDataSet.Tables.Add(finalValidData)
            finalDataSet.Tables.Add(finalExceptionDetailsData)
            finalDataSet.Tables.Add(finalExceptionRowsData)
            finalDataSet.Tables.Add(finalTemplateData)

            Return finalDataSet
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

        Return Nothing
    End Function



    Private Shared Function IsDuplicate(value As String, col As Integer, colName As String, data As Data.DataTable) As Boolean
        Try
            If colName = "UniqueID" Then
                If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(value.Replace("'", "").RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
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


    Public Shared Async Function ValidateAmendDelete(data As Data.DataTable, exData As Data.DataTable, fileName As String, tempId As String) As Task(Of DataSet)
        Try

            Dim tempData As New System.Data.DataTable
            tempData.Columns.Add("PolicyNo")
            tempData.Columns.Add("CardNo")
            tempData.Columns.Add("TempId")
            tempData.Columns.Add("RowNo")

            tempData.Merge(data)

            Dim rowCount As Integer = 0
            For Each dd In tempData.Rows
                rowCount += 1
                Dim val = data.Rows(rowCount - 1)

                tempData.Rows(rowCount - 1)("PolicyNo") = val("PolicyNo(Current)").ToString.Replace("'", "")
                tempData.Rows(rowCount - 1)("CardNo") = val("CardNo(Current)").ToString.Replace("'", "")
                tempData.Rows(rowCount - 1)("TempId") = tempId
                tempData.Rows(rowCount - 1)("RowNo") = rowCount
            Next

            Await InsertTempEnrollment(tempData, fileName, True)

            Using dSet As New DataSet
                Dim exDataNew As New Data.DataTable
                exDataNew.Merge(exData)
                exDataNew.Rows.Clear()

                Dim toSave As New Data.DataTable
                data.Columns.Add("IsPrincipal")
                data.Columns.Add("EmployeeNo")

                toSave.Merge(data)
                toSave.Rows.Clear()

                Dim exceptionRow As New Data.DataTable
                exceptionRow.Merge(data)
                exceptionRow.Clear()

                Dim templateData As New Data.DataTable
                templateData.Merge(data)

                Using enrollmentTempSet As DataSet = Await ExecuteQueryAsync($"SELECT 
ent.UniqueId,
IF(TRIM(en.UniqueId) = TRIM(ent.UniqueId),1,0) AS 'IsUniqueIdExists',
ent.PolicyNo,
IF(TRIM(en.PolicyNo) = TRIM(ent.PolicyNo),1,0) AS 'IsPolicyNoExists',
ent.CardNo,
IF(TRIM(en.CardNo) = TRIM(ent.CardNo),1,0) AS 'IsCardNoExists',
en.EmployeeNo,
IF(en.LastName = ent.LastName,1,0) AS 'IsMatchLastName',
ent.LastName,
IF(en.FirstName = ent.FirstName,1,0) AS 'IsMatchFirstName',
ent.FirstName,
en.MiddleName,
en.Extension,
IF(en.MemberType = 'Principal',1, 0) AS 'IsPrincipal',
IF(TRIM(en.UniqueID) = TRIM(ent.UniqueID) AND TRIM(en.PolicyNo) = TRIM(ent.PolicyNo) AND TRIM(en.CardNo) = TRIM(ent.CardNo),1,0) AS 'IsExists'
FROM tenrollment_temp ent
LEFT JOIN tenrollment en ON TRIM(en.UniqueId) = TRIM(ent.UniqueId) 
AND TRIM(en.PolicyNo) = TRIM(ent.PolicyNo)
AND TRIM(en.CardNo) = TRIM(ent.CardNo)
WHERE TRIM(ent.TempId) = TRIM('{tempId}')")
                    For Each dd As DataRow In data.Rows

                        If DbAmendmentDeleteValidations(dd, enrollmentTempSet, data.Rows.IndexOf(dd) + 1, exDataNew) Then
                            Dim info = enrollmentTempSet.Tables(0).AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = dd("UniqueId").ToString.Trim And
                                                                                          x("PolicyNo").ToString.Trim = dd("PolicyNo(Current)").ToString.Trim And
                                                                                          x("CardNo").ToString.Trim = dd("CardNo(Current)")).FirstOrDefault()

                            dd("IsPrincipal") = info("IsPrincipal").ToString.Trim
                            dd("EmployeeNo") = info("EmployeeNo").ToString.Trim

                            toSave.Rows.Add(dd.ItemArray)
                        Else
                            exceptionRow.Rows.Add(dd.ItemArray)
                        End If
                    Next

                    dSet.Tables.Add(toSave)
                    dSet.Tables.Add(exDataNew)
                    dSet.Tables.Add(exceptionRow)
                    dSet.Tables.Add(templateData)

                    Return dSet
                End Using
            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        Finally
            ExecuteNonQueryAsync($"delete from tenrollment_temp where TRIM(TempId) = '{tempId}'").Wait()
        End Try
    End Function

    Private Shared Function DbAmendmentDeleteValidations(dd As DataRow, tempData As Data.DataSet, rowIndex As String, exDataNew As Data.DataTable) As Boolean
        Try
            Dim enrollmentInfo = tempData.Tables(0).AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = dd("UniqueId").ToString.Trim And
                x("PolicyNo").ToString.Trim = dd("PolicyNo(Current)").ToString.Trim And
                x("CardNo").ToString.Trim = dd("CardNo(Current)").ToString.Trim).FirstOrDefault
            'Dim fullName = $"{dd("LastName").ToString.Trim}, {dd("FirstName").ToString.Trim} {dd("MiddleName").ToString.Trim}"

            Dim result As Boolean = True

            If enrollmentInfo("IsUniqueIdExists").ToString.Trim = "0" Then
                AddInvalidRow(exDataNew, rowIndex, $"{enrollmentInfo("LastName").ToString}, {enrollmentInfo("FirstName")}", $"{dd("UniqueID").ToString.Trim}", "Unique ID is not enrolled.")
                result = False
            End If

            If enrollmentInfo("IsPolicyNoExists").ToString.Trim = "0" Then
                AddInvalidRow(exDataNew, rowIndex, $"{enrollmentInfo("LastName").ToString}, {enrollmentInfo("FirstName")}", $"{dd("PolicyNo(Current)").ToString.Trim}", "Policy No is not enrolled.")
                result = False
            End If

            If enrollmentInfo("IsCardNoExists").ToString.Trim = "0" Then
                AddInvalidRow(exDataNew, rowIndex, $"{enrollmentInfo("LastName").ToString}, {enrollmentInfo("FirstName")}", $"{dd("CardNo(Current)").ToString.Trim}", "Card No is not enrolled.")
                result = False
            End If

            If enrollmentInfo("IsMatchFirstName").ToString.Trim = "0" Then
                AddInvalidRow(exDataNew, rowIndex, $"{dd("LastName")}, {dd("FirstName").ToString.Trim}", dd("FirstName").ToString, "Member FirstName do not match in the database.")
                result = False
            End If

            If enrollmentInfo("IsMatchLastName").ToString().Trim() = "0" Then
                AddInvalidRow(exDataNew, rowIndex, $"{dd("LastName")}, {dd("FirstName").ToString.Trim}", dd("LastName").ToString, "Member LastName do not match in the database.")

                result = False
            End If

            Return result
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Shared Sub ValidateAmendTemplate(row As List(Of String), rowCount As Integer, data As Data.DataTable, dataException As Data.DataTable, exceptionRows As Data.DataTable)
        Try
            Dim emptyCol As StringBuilder = New StringBuilder
            Dim columnNames = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList()
            Dim hasException As Boolean = False
            Dim rCount = rowCount + 1
            Dim dCount = rowCount - 1

            Dim name As Object = $"{data.Rows(dCount)("LastName")}, {data.Rows(dCount)("FirstName")}" ''$"{row(3)}, {row(4)}"

            For colcount As Int32 = 0 To row.Count - 1
                Dim cellValue As String = data.Rows(dCount)(columnNames(colcount)).ToString
                Dim columnName As String = columnNames(colcount)

                Select Case columnName
                    Case "UniqueID"
                        If String.IsNullOrEmpty(cellValue) Then
                            emptyCol.Append("Unique ID,")
                        End If

                        If IsDuplicate(cellValue, colcount, columnName, data) Then
                            AddInvalidRow(dataException, rCount, name, cellValue.ToString, $"Duplicate {columnName}")
                            hasException = True
                        End If

                    Case "PolicyNo(Current)"
                        If String.IsNullOrEmpty(cellValue) Then
                            emptyCol.Append("Policy No(Current),")
                        End If

                    Case "CardNo(Current)"
                        If String.IsNullOrEmpty(cellValue) Then
                            emptyCol.Append("Card No(Current),")
                        End If
                End Select
            Next

            If Not String.IsNullOrEmpty(emptyCol.ToString()) Then
                AddInvalidRow(dataException, rCount, $"{name}", "'empty column'", $"column/s cannot be empty, ({emptyCol.ToString().Substring(0, emptyCol.Length - 1)}) ")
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

    Shared Sub BuildAmendmentDeleteRows(data As Data.DataTable, row As List(Of String), rowNo As Integer, ByVal tempId As String, fileName As String)

        Try
            Dim newRow As List(Of String) = New List(Of String)

            'newRow.Add("--") 'new column for UniqueId

            'from template
            For Each r In row
                newRow.Add(r.Replace("'", ""))
            Next

            'new columns for action
            newRow.Add("Amendment Delete") 'Action

            newRow.Add(Now.ToString("yyyy-MM-dd HH:mm:ss")) 'DateReported
            newRow.Add(frmLogin.LoginInfo.EmpEmail) 'EnrolledBy 
            newRow.Add("---")
            newRow.Add("---")
            newRow.Add(tempId) 'temp id
            newRow.Add(rowNo + 1) 'rowno
            newRow.Add("---") 'rowno

            data.Rows.Add(newRow.ToArray)
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub

    Shared Async Function RemoveAmendments(data As Data.DataTable) As Task
        Try
            Dim sb As New StringBuilder

            If data.Rows.Count <> 0 Then
                For Each d As DataRow In data.Rows
                    ' Enrollment
                    If d("IsPrincipal").ToString.Trim = "1" Then
                        sb.AppendLine($"DELETE FROM tenrollment WHERE TRIM(EmployeeNo) = '{d("EmployeeNo").ToString.Trim}';")
                    Else
                        'Not principal
                        sb.AppendLine($"DELETE FROM tenrollment WHERE TRIM(UniqueId) = '{d("UniqueId").ToString.Trim}';")

                    End If
                Next

                Await ExecuteNonQueryAsync($"{sb.ToString()}")
            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region

End Class
