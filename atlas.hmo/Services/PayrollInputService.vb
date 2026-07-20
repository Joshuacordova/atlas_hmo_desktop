Imports System.Windows.Markup
Imports atlas.hmo.LoggerService

Public Class PayrollInputService

    Public Shared Function RenameDatagridHeader(data As DataGridView, transacName As String) As DataGridView
        Try
            If transacName = "Payroll_Input" Then

                data.Columns("MonthlyPremiumbeforepromotion").HeaderText = "Deductionperpayout"
                data.Columns("EarningsIDbeforepromotion").HeaderText = "TransactionIDbeforepromotion"
                data.Columns("EarningsIDafterpromotion").HeaderText = "TransactionIDafterpromotion"
                data.Columns("RefundinstructionEarningsID1").HeaderText = "RefundTransactionID1"
                data.Columns("RefundinstructionEarningsID2").HeaderText = "RefundTransactionID2"
                data.Columns("RefundinstructionEarningsID3").HeaderText = "RefundTransactionID3"
                data.Columns("RefundinstructionEarningsID4").HeaderText = "RefundTransactionID4"
                data.Columns("RefundinstructionEarningsID5").HeaderText = "RefundTransactionID5"
                data.Columns("ReintsructionID1").HeaderText = "ReinstructionTransactionID1"
                data.Columns("ReintsructionID2").HeaderText = "ReinstructionTransactionID2"
                data.Columns("ReintsructionID3").HeaderText = "ReinstructionTransactionID3"
                data.Columns("ReintsructionID4").HeaderText = "ReinstructionTransactionID4"
                data.Columns("ReintsructionID5").HeaderText = "ReinstructionTransactionID5"

                If data.Columns().Contains("PayrollInputPlanDesignGroup") Then
                    data.Columns("PayrollInputPlanDesignGroup").HeaderText = "PlanDesignGroup"
                End If

                'ElseIf transacName = "Plan_Upgrade" Then

                '    If data.Columns().Contains("PlanUpgradeCancellationDate") Then
                '        data.Columns("PlanUpgradeCancellationDate").HeaderText = "CancellationDate"
                '    End If

            ElseIf transacName = "Amendment" Then

                data.Columns("MonthlyPremiumbeforepromotion").HeaderText = "Deductionperpayout"
                data.Columns("EarningsIDbeforepromotion").HeaderText = "TransactionIDbeforepromotion"
                data.Columns("EarningsIDafterpromotion").HeaderText = "TransactionIDafterpromotion"
                data.Columns("RefundinstructionEarningsID1").HeaderText = "RefundTransactionID1"
                data.Columns("RefundinstructionEarningsID2").HeaderText = "RefundTransactionID2"
                data.Columns("RefundinstructionEarningsID3").HeaderText = "RefundTransactionID3"
                data.Columns("RefundinstructionEarningsID4").HeaderText = "RefundTransactionID4"
                data.Columns("RefundinstructionEarningsID5").HeaderText = "RefundTransactionID5"
                data.Columns("ReintsructionID1").HeaderText = "ReinstructionTransactionID1"
                data.Columns("ReintsructionID2").HeaderText = "ReinstructionTransactionID2"
                data.Columns("ReintsructionID3").HeaderText = "ReinstructionTransactionID3"
                data.Columns("ReintsructionID4").HeaderText = "ReinstructionTransactionID4"
                data.Columns("ReintsructionID5").HeaderText = "ReinstructionTransactionID5"

                'If data.Columns().Contains("PlanUpgradeCancellationDate") Then
                '    data.Columns("PlanUpgradeCancellationDate").HeaderText = "CancellationDate(PlanUpgrade)"
                'End If

                'If data.Columns().Contains("PayrollInputPlanDesignGroup") Then

                '    data.Columns("PayrollInputPlanDesignGroup").HeaderText = "PlanDesignGroup(PayrollInput)"
                'End If
            End If

            Return data
        Catch ex As Exception
            ExceptionLog(ex)
        End Try

        Return Nothing
    End Function

    Public Shared Function RenameColumns(c As String, Optional isAmend As Boolean = False) As String

        Dim newColName As String = String.Empty

        If isAmend = True Then

            If c = "Plan Design Group(Payroll Input)" Or c = "*Plan Design Group(Payroll Input)" Then
                newColName = "Payroll Input Plan Design Group"
                c = newColName

                Return c
            End If
        End If

        If isAmend = False Then
            'for payroll input template
            If c = "Plan Design Group" Or c = "*Plan Design Group" Then
                newColName = "Payroll Input Plan Design Group"
                c = newColName

                Return c
            End If
        End If

        If c = "Deduction per payout" Or c = "*Deduction per payout" Then
            newColName = "Monthly Premium before promotion"

        ElseIf c = "Transaction ID before promotion" Or c = "*Transaction ID before promotion" Then
            newColName = "Earnings ID before promotion"

        ElseIf c = "Transaction ID after promotion" Or c = "*Transaction ID after promotion" Then
            newColName = "Earnings ID after promotion"

        ElseIf c = "Refund Transaction ID 1" Or c = "*Refund Transaction ID 1" Then
            newColName = "Refund instruction Earnings ID 1"

        ElseIf c = "Refund Transaction ID 2" Or c = "*Refund Transaction ID 2" Then
            newColName = "Refund instruction Earnings ID 2"

        ElseIf c = "Refund Transaction ID 3" Or c = "*Refund Transaction ID 3" Then
            newColName = "Refund instruction Earnings ID 3"

        ElseIf c = "Refund Transaction ID 4" Or c = "*Refund Transaction ID 4" Then
            newColName = "Refund instruction Earnings ID 4"

        ElseIf c = "Refund Transaction ID 5" Or c = "*Refund Transaction ID 5" Then
            newColName = "Refund instruction Earnings ID 5"

        ElseIf c = "Reinstruction Transaction ID 1" Or c = "*Reinstruction Transaction ID 1" Or c = "Reintsruction Transaction ID 1" Then
            newColName = "Reintsruction ID 1"

        ElseIf c = "Reinstruction Transaction ID 2" Or c = "*Reinstruction Transaction ID 2" Or c = "Reintsruction Transaction ID 2" Then
            newColName = "Reintsruction ID 2"

        ElseIf c = "Reinstruction Transaction ID 3" Or c = "*Reinstruction Transaction ID 3" Or c = "Reintsruction Transaction ID 3" Then
            newColName = "Reintsruction ID 3"

        ElseIf c = "Reinstruction Transaction ID 4" Or c = "*Reinstruction Transaction ID 4" Or c = "Reintsruction Transaction ID 4" Then
            newColName = "Reintsruction ID 4"

        ElseIf c = "Reinstruction Transaction ID 5" Or c = "*Reinstruction Transaction ID 5" Or c = "Reintsruction Transaction ID 5" Then
            newColName = "Reintsruction ID 5"
        Else
            newColName = c.RemoveWhiteSpace()
        End If

        Return newColName

    End Function
End Class