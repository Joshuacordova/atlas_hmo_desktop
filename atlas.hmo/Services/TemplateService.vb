Imports System.Runtime.ExceptionServices
Imports System.Runtime.InteropServices.WindowsRuntime

Public Class TemplateService
    Public Shared Function LoadEmailBody(templateName As String, dRow As DataRow) As List(Of String)
        Try
            Using dSet As DataSet = DataService.ExecuteQuery($"SELECT * from temailtemplate WHERE REPLACE(TemplateName,' ', '') = '{templateName.ToString().RemoveWhiteSpace}'")
                Dim newDataTable As New List(Of String)
                If dSet.Tables(0).Rows.Count <> 0 Then

                    Dim templateData = dSet.Tables(0).AsEnumerable().FirstOrDefault
                    Dim htmlBody As String = String.Empty

                    Select Case templateName
                        Case "Annual Benefit Limit"
                            htmlBody = MaximumBenefitLimitTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Annual Benefit Limit")
                        Case "Maximum Benefit Limit"
                            htmlBody = AnnualBenefitLimitTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Maximum Benefit Limit")
                        Case "Fifth Month Regular"
                            htmlBody = FifthMonthRegularTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Fifth Month Notification")
                        Case "Day 1 Notif CL9 Up"
                            htmlBody = Day1NotifCL9UpTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Day 1 Notif CL9 Up")
                        Case "Day 1 Notif Rank File"
                            htmlBody = Day1NotifRankFileTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Day 1 Notif Rank File")
                        Case "Fix Term Hire Notification Rank and File"
                            htmlBody = FixTermHireTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Fix Term Hire Notification Rank and File")
                        Case "HMO Coverage"
                            htmlBody = HMOCoverageTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("HMO Coverage")
                        Case "Activation Update"
                            htmlBody = HMOActivationTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Activation Update")
                        Case "Other Benefit Limit"
                            htmlBody = OtherBenefitLimitTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Other Benefit Limit")
                        Case "Fix Term Hire Notification CL9A and Up"
                            htmlBody = FixedTermHireNotificationCL9AandUpTemplate(templateData("Body").ToString, dRow)
                            newDataTable.Add("Fix Term Hire Notification CL9A and Up")
                            'Case "Sixth Month Notification"
                            '    htmlBody = SixthMonthNotificationTemplate(templateData("Body").ToString, dRow)
                            '    newDataTable.Add("Maximum Benefit Limit")
                    End Select

                    newDataTable.Add(dRow("EmployeeEmail").ToString.Trim)
                    newDataTable.Add(dRow("SupervisorEmail").ToString.Trim)
                    newDataTable.Add(templateData("Subject").ToString.Trim)
                    newDataTable.Add(htmlBody.Param)
                    newDataTable.Add(Date.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                    'newDataTable.Add(dRow("UniqueId").ToString.Trim)
                End If

                Return newDataTable
            End Using
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


#Region "Plan Upgrade"
    Public Shared Function MaximumBenefitLimitTemplate(htmlBody As String, dRow As DataRow) As String
        Try

            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName%", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%NewMBLAfterPromotion%") Then
                htmlBody = htmlBody.Replace("%NewMBLAfterPromotion%", dRow("NewMBLAfterPromotion").ToString)

            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function AnnualBenefitLimitTemplate(htmlBody As String, dRow As DataRow) As String
        Try

            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName%", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%NewMBLAfterPromotion%") Then
                htmlBody = htmlBody.Replace("%NewMBLAfterPromotion%", dRow("NewMBLAfterPromotion").ToString)

            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function OtherBenefitLimitTemplate(htmlBody As String, dRow As DataRow) As String
        Try

            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName%", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%NewMBLAfterPromotion%") Then
                htmlBody = htmlBody.Replace("%NewMBLAfterPromotion%", dRow("NewMBLAfterPromotion").ToString)
            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region

#Region "Enrollment Template"
    Public Shared Function FifthMonthRegularTemplate(htmlBody As String, dRow As DataRow) As String
        Try

            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            If htmlBody.Contains("%ActivationDate%") Then
                htmlBody = htmlBody.Replace("%ActivationDate%", dRow("RegDate").ToString)
            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function Day1NotifCL9UpTemplate(htmlBody As String, dRow As DataRow) As String
        Try

            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function Day1NotifRankFileTemplate(htmlBody As String, dRow As DataRow) As String
        Try
            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function FixTermHireTemplate(htmlBody As String, dRow As DataRow) As String
        Try
            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            If htmlBody.Contains("%ActivationDate%") Then
                htmlBody = htmlBody.Replace("%ActivationDate%", dRow("RegDate").ToString)
            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function HMOCoverageTemplate(htmlBody As String, dRow As DataRow) As String
        Try
            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            If htmlBody.Contains("%ActivationDate%") Then
                htmlBody = htmlBody.Replace("%ActivationDate%", dRow("RegDate").ToString)
            End If
            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function HMOActivationTemplate(htmlBody As String, dRow As DataRow) As String
        Try
            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            Return htmlBody
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function FixedTermHireNotificationCL9AandUpTemplate(htmlBody As String, dRow As DataRow) As String
        Try
            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            If htmlBody.Contains("%ActivationDate%") Then
                htmlBody = htmlBody.Replace("%ActivationDate%", dRow("RegDate").ToString)
            End If

            Return htmlBody

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function SixthMonthNotificationTemplate(htmlBody As String, dRow As DataRow) As String
        Try
            If htmlBody.Contains("%LastName%") Then
                htmlBody = htmlBody.Replace("%LastName", dRow("LastName").ToString)
            End If

            If htmlBody.Contains("%FirstName%") Then
                htmlBody = htmlBody.Replace("%FirstName%", dRow("FirstName").ToString)
            End If

            If htmlBody.Contains("%MiddleName%") Then
                htmlBody = htmlBody.Replace("%MiddleName%", dRow("MiddleName").ToString)
            End If

            If htmlBody.Contains("%EmployeeNo%") Then
                htmlBody = htmlBody.Replace("%EmployeeNo%", dRow("EmployeeNo").ToString)
            End If

            If htmlBody.Contains("%EmployeeName%") Then
                Dim EmployeeName = $"{dRow("LastName").ToString}, {dRow("FirstName").ToString} {dRow("MiddleName")}"
                htmlBody = htmlBody.Replace("%EmployeeName%", EmployeeName)
            End If

            If htmlBody.Contains("%HMOCardNo%") Then
                Dim hmoCardNo = $"{dRow("CardNo").ToString}"
                htmlBody = htmlBody.Replace("%HMOCardNo%", hmoCardNo)
            End If

            If htmlBody.Contains("%ActivationDate%") Then
                htmlBody = htmlBody.Replace("%ActivationDate%", dRow("RegDate").ToString)
            End If

            Return htmlBody

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
#End Region
End Class
