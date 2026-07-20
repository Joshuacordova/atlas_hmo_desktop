

Imports atlas.hmo.UtilityService
Imports atlas.hmo.DataService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.MemberTypeModel
Imports atlas.hmo.MessageDictionary
Imports System.Runtime.ExceptionServices
Imports System.Text

Public Class EnrollmentService

    Public Shared enrollMeLink As String = "https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EU8QecDLj5FGjqY3i-lKF-kB2mRP_Fw_2WTz4ExHfRafPw?e=13umf9"
    Public Shared _isAmend As Boolean = False
    'Shared Function FifthMonthRegularEmail(data As Data.DataRow) As StringBuilder

    '    Try
    '        Dim template As New StringBuilder


    '        template.AppendLine($"<p><strong>Dear Employee,</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>This is to inform that you may now enroll your eligible dependent/s within 10 calendar days upon receipt of this notification.</p>")
    '        'template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EVPYMm4MTeNGhxFkjH1NMrIBem9GtsLYrJStyV2HfXBwLA?e=VM54eL""> 5th Month Notification.</a> enrollment guidelines.</p>")
    '        template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EVPYMm4MTeNGhxFkjH1NMrIBem9GtsLYrJStyV2HfXBwLA?e=HkjM3N""> 5th Month Notification.</a> enrollment guidelines.</p>")

    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Enrollment is ONLINE through the MAXICARE Self-Service Enrollment tool: <a target=""_blank"" href=""https://enrollme.maxicare.com.ph/CNX2022/Activate""> https://enrollme.maxicare.com.ph/CNX2022/Activate.</a></p>")


    '        template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
    '        template.AppendLine($"<tbody>")
    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Activation Date</strong></td>")
    '        template.AppendLine($"</tr>")

    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {data("MiddleName")}" }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("RegDate") }</td>")
    '        template.AppendLine($"</tr>")
    '        template.AppendLine($"</tbody>")
    '        template.AppendLine($"</table>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Note: You need not enroll yourself as employees are automatically enrolled once eligible.</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>For more details, please see step by step guide for <a target=""_blank"" href=""{enrollMeLink}"">EnrollMe.</a></p>")
    '        template.AppendLine("<p>For any concern, please click ""Need Help?"" at EnrollMe tool.</p>")
    '        template.AppendLine("<p>For any technical issue, kindly send the screenshot of error to cnxsupport.enrollme@maxicare.com.ph.</p>")
    '        template.AppendLine("<p>&nbsp;</p>")

    '        Return template

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try


    'End Function

    'Shared Function Day1NotifCL9Up(data As Data.DataRow) As StringBuilder

    '    Try
    '        Dim template As New StringBuilder


    '        template.AppendLine($"<p><strong>Dear Employee,</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>This is to inform that you may now enroll your eligible dependent/s within 10 calendar days upon receipt of this notification.</p>")
    '        'template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EU5sA08rIfFDvrtTxrM1w9gBfq9LRLkOtmW9gdtJIgyusg?e=npQABG""> Day 1 Notification (CL9A & Up).</a> enrollment guidelines.</p>")
    '        template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EU5sA08rIfFDvrtTxrM1w9gBfq9LRLkOtmW9gdtJIgyusg?e=DbZgys""> Day 1 Notification (CL9A & Up).</a> enrollment guidelines.</p>")

    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Enrollment is ONLINE through the MAXICARE Self-Service Enrollment tool: <a target=""_blank"" href=""https://enrollme.maxicare.com.ph/CNX2022/Activate""> https://enrollme.maxicare.com.ph/CNX2022/Activate.</a></p>")

    '        template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
    '        template.AppendLine($"<tbody>")
    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
    '        template.AppendLine($"</tr>")

    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {data("MiddleName")}" }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
    '        template.AppendLine($"</tr>")
    '        template.AppendLine($"</tbody>")
    '        template.AppendLine($"</table>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Note: You need not enroll yourself as employees are automatically enrolled once eligible.</p>")
    '        template.AppendLine($"<p>For more details, please see step by step guide for <a target=""_blank"" href=""{enrollMeLink}"">EnrollMe.</a></p>")

    '        template.AppendLine($"<footer>")
    '        template.AppendLine($"<p>For any concern, please click ""Need Help?"" at EnrollMe tool.</p>")
    '        template.AppendLine($"<p>For any technical issue, kindly send the screenshot of error to cnxsupport.enrollme@maxicare.com.ph.</p>")
    '        template.AppendLine($"<p>&nbsp;</p>")
    '        template.AppendLine($"</footer>")


    '        Return template

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try


    'End Function

    'Shared Function Day1NotifRankFile(data As Data.DataRow) As StringBuilder
    '    Try
    '        Dim template As New StringBuilder

    '        template.AppendLine($"<p><strong>Dear Employee,</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>This is to inform that you may now enroll your eligible dependent/s within 10 calendar days upon receipt of this notification.</p>")

    '        'template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EfAQIF3gN1VBn3L-f_ZaAK0BDMIwCdmrrQvooU-3bNa4wQ?e=8h8pck""> Day 1 Notification (Rank & File).</a> enrollment guidelines.</p>")
    '        template.AppendLine($"<p>Please see table below for your membership details and refer to <a target=""_blank"" href=""https://cnxmail.sharepoint.com/:u:/s/globalit/ITATLAS/EfAQIF3gN1VBn3L-f_ZaAK0BDMIwCdmrrQvooU-3bNa4wQ?e=n695jW""> Day 1 Notification (Rank & File).</a> enrollment guidelines.</p>")

    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Enrollment is ONLINE through the MAXICARE Self-Service Enrollment tool: <a target=""_blank"" href=""https://enrollme.maxicare.com.ph/CNX2022/Activate""> https://enrollme.maxicare.com.ph/CNX2022/Activate.</a></p>")

    '        template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
    '        template.AppendLine($"<tbody>")
    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
    '        template.AppendLine($"</tr>")

    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {data("MiddleName")}" }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
    '        template.AppendLine($"</tr>")
    '        template.AppendLine($"</tbody>")
    '        template.AppendLine($"</table>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Note: You need not enroll yourself as employees are automatically enrolled once eligible.</p>")

    '        template.AppendLine($"<footer>")
    '        template.AppendLine($"<p>For more details, please see step by step guide for <a target=""_blank"" href=""{enrollMeLink}"">EnrollMe.</a></p>")
    '        template.AppendLine($"<p>For any concern, please click ""Need Help?"" at EnrollMe tool.</p>")
    '        template.AppendLine($"<p>For any technical issue, kindly send the screenshot of error to cnxsupport.enrollme@maxicare.com.ph.</p>")
    '        template.AppendLine($"<p>&nbsp;</p>")
    '        template.AppendLine($"</footer>")

    '        Return template

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try


    'End Function

    'Shared Function FixTermHireNotif(data As Data.DataRow) As StringBuilder

    '    Try
    '        Dim template As New StringBuilder


    '        template.AppendLine($"<p><strong>Dear Employee,</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>This is to inform that you are now enrolled in Maxicare, and you will be covered upon reaching your 6th month.</p>")


    '        template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
    '        template.AppendLine($"<tbody>")
    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Activation Date</strong></td>")
    '        template.AppendLine($"</tr>")


    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {data("MiddleName")}" }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("RegDate") }</td>")
    '        template.AppendLine($"</tr>")
    '        template.AppendLine($"</tbody>")
    '        template.AppendLine($"</table>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine("<p>In case of availment, you may present the card number and a valid ID to any Maxicare accredited clinics:
    '                            </p>")

    '        template.AppendLine("<ul style=""list-style-type: disc;margin-left:0in;"">
    '            <li><span style='font-family:""Segoe UI"",sans-serif;font-size:11.0pt;color:#242424;'>For Outpatient consultations and laboratory procedures, you may also avail at any Maxicare’s Primary Care Center (PCC) which will not be charged against your Maximum Benefit Limit (MBL).</span></li>
    '        </ul>
    '        <ul style=""list-style-type: disc;"">
    '            <li><span style='font-family:""Segoe UI"",sans-serif;color:#242424;'>For Emergency cases and hospital confinement you may proceed to any Maxicare accredited facilities.</span></li>
    '        </ul>")


    '        template.AppendLine("<p>&nbsp;</p>")

    '        template.AppendLine($"<p>For any other concern/s related to your HMO, please raise a non-IT Helpdesk ticket (https://helpdesk.concentrix.com/) or send an email to css.concentrix@maxicare.com.ph.</p>")

    '        template.AppendLine($"<footer>")
    '        template.AppendLine($"<p><em>***</em><em>*** This is a system generated email notification. Please do not reply.</em></p>")
    '        template.AppendLine($"<p>&nbsp;</p>")
    '        template.AppendLine($"</footer>")


    '        Return template

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try


    'End Function

    'Shared Function HMOCoverage(data As Data.DataRow) As StringBuilder

    '    Try
    '        Dim template As New StringBuilder


    '        template.AppendLine($"<p><strong>Dear Employee,</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>This is to inform that you are now enrolled in Maxicare. You may avail health services from any Maxicare’ s Primary Care Center (PCC) Clinics, Hi-Precision Clinic in Mactan Cebu and Tru Lab Laboratory and Diagnostic Center in Naga.</p>")
    '        template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
    '        template.AppendLine($"<tbody>")
    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Activation Date</strong></td>")
    '        template.AppendLine($"</tr>")


    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {data("MiddleName")}" }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("RegDate") }</td>")
    '        template.AppendLine($"</tr>")
    '        template.AppendLine($"</tbody>")
    '        template.AppendLine($"</table>")
    '        template.AppendLine("<p>&nbsp;</p>")

    '        template.AppendLine("<p>Please present your card number and a valid ID upon availment.</p>")
    '        template.AppendLine("<p>&nbsp;</p>")

    '        template.AppendLine($"<footer>")
    '        template.AppendLine($"<p>For any other concern/s related to your HMO, please raise a non-IT Helpdesk ticket (https://helpdesk.concentrix.com/) or send an email to css.concentrix@maxicare.com.ph.</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p><em>**</em><em>*This is a system generated email notification. Please do not reply.</em></p>")
    '        template.AppendLine($"<p>&nbsp;</p>")
    '        template.AppendLine($"</footer>")

    '        Return template

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try

    'End Function


    'Shared Function HMOActicationUpdate(data As Data.DataRow) As StringBuilder

    '    Try
    '        Dim template As New StringBuilder


    '        template.AppendLine($"<p><strong>Dear Employee,</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<p>Pleased to inform you that you have been re-enrolled in Maxicare. If you have existing dependent/s you may access the member gateway at <a target=""_blank"" href=""https://membergateway.maxicare.com.ph/""> https://membergateway.maxicare.com.ph/</a> for your dependent’s updated membership details.</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine("<p>Below is your new card number.</p>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine($"<table style=""border-collapse: collapse; width: 100%;"" border=""1"">")
    '        template.AppendLine($"<tbody>")
    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee No</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>Employee Name</strong></td>")
    '        template.AppendLine($"<td style=""text-align: center;""><strong>HMO Card No</strong></td>")
    '        template.AppendLine($"</tr>")


    '        template.AppendLine($"<tr>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("EmployeeNo") }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ $"{data("LastName")}, {data("FirstName")} {data("MiddleName")}" }</td>")
    '        template.AppendLine($"<td style=""text-align: center;"">{ data("CardNo") }</td>")
    '        template.AppendLine($"</tr>")
    '        template.AppendLine($"</tbody>")
    '        template.AppendLine($"</table>")
    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine("<p>In case of availment, you may present the card number and a valid ID to any Maxicare accredited clinics:
    '                            </p>")

    '        template.AppendLine("<ul style=""list-style-type: disc;margin-left:0in;"">
    '            <li><span style='font-family:""Segoe UI"",sans-serif;font-size:11.0pt;color:#242424;'>For a Free Outpatient consultations and laboratory procedure/s you may avail it at any Maxicare&rsquo;s Primary Care Center (PCC). Cost will not be charged against your Maximum Benefit Limit (MBL).</span></li>
    '        </ul>
    '        <ul style=""list-style-type: disc;"">
    '            <li><span style='font-family:""Segoe UI"",sans-serif;color:#242424;'>For Emergency cases and hospital confinement you may proceed to any Maxicare accredited facilities.</span></li>
    '        </ul>")


    '        template.AppendLine("<p>&nbsp;</p>")
    '        template.AppendLine("<p>&nbsp;</p>")

    '        template.AppendLine($"<footer>")
    '        template.AppendLine($"<p><em>***</em><em>This is a system generated email notification. Please do not reply. For any other concern/s related to your HMO, please raise a non-IT Helpdesk ticket (https://helpdesk.concentrix.com/). </em></p>")
    '        template.AppendLine($"<p>&nbsp;</p>")
    '        template.AppendLine($"</footer>")


    '        Return template

    '    Catch ex As Exception
    '        ExceptionDispatchInfo.Capture(ex).Throw()
    '        Throw
    '    End Try


    'End Function


    Shared Function validateRankAndAC(rank As String, assignmentCategory As String) As String
        Try

            rank = rank.Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            assignmentCategory = assignmentCategory.Trim.ToString.Trim.ToLower.RemoveWhiteSpace

            Dim rankAndFile = "Rank and File".Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            Dim fullTimeRegular = "Fulltime - Regular".Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            Dim partTimeRegular = "Part time - Regular".Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            Dim manager = "Manager".Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            Dim director = "Director".Trim.ToString.Trim.ToLower.RemoveWhiteSpace



            Dim fulltimeBusinessPartner = "Full time - Business Partner".Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            Dim parttimeBusinessPartner = "Part time - Business Partner".Trim.ToString.Trim.ToLower.RemoveWhiteSpace

            Dim rankAndFileDay1 = "Rank and File Day 1".Trim.ToString.Trim.ToLower.RemoveWhiteSpace
            Dim fulltimeFixedTerm = "Fulltime - Fixed Term".Trim.ToString.Trim.ToLower.RemoveWhiteSpace

            Dim fulltimeSeasonal = "Fulltime - Seasonal".Trim.ToString.Trim.ToLower.RemoveWhiteSpace



            If (rank = rankAndFile And assignmentCategory = fullTimeRegular) Or
                (rank = rankAndFile And assignmentCategory = partTimeRegular) Then

                Return "a"

            ElseIf (rank = manager And assignmentCategory = fullTimeRegular) Or
                (rank = director And assignmentCategory = fullTimeRegular) Or
                (rank = manager And assignmentCategory = partTimeRegular) Or
                (rank = director And assignmentCategory = partTimeRegular) Or
                (rank = manager And assignmentCategory = fulltimeBusinessPartner) Or
                 (rank = director And assignmentCategory = fulltimeBusinessPartner) Or
                (rank = manager And assignmentCategory = fulltimeBusinessPartner) Or
                (rank = director And assignmentCategory = fulltimeBusinessPartner) Then


                Return "b"

            ElseIf (rank = rankAndFileDay1 And assignmentCategory = fullTimeRegular) Or
                 (rank = rankAndFileDay1 And assignmentCategory = partTimeRegular) Then

                Return "c"

            ElseIf (rank = rankAndFileDay1 And assignmentCategory = fulltimeFixedTerm) Or
                (rank = rankAndFileDay1 And assignmentCategory = fulltimeSeasonal) Or
                (rank = rankAndFile And assignmentCategory = fulltimeFixedTerm) Or
                (rank = rankAndFile And assignmentCategory = fulltimeSeasonal) Then

                Return "d"

            ElseIf (rank = manager And assignmentCategory = fulltimeFixedTerm) Or
                (rank = manager And assignmentCategory = fulltimeSeasonal) Or
                (rank = director And assignmentCategory = fulltimeFixedTerm) Or
                 (rank = director And assignmentCategory = fulltimeSeasonal) Then

                Return "e"
            Else
                Return ""
            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function


    Public Shared Function CreateEnrollmentEmailBody(data As Data.DataRow, ByRef subject As String) As List(Of String)

        Try

            Dim htmlBody As New StringBuilder()
            Dim footer As New StringBuilder()


            If data("UEFRemarksEndorsment").ToString.Trim = "RF Day1 – With No Dependent Coverage" Then

                Return TemplateService.LoadEmailBody("HMO Coverage", data)

            ElseIf data("UEFRemarksEndorsment").ToString.Trim = "Rescinded" Then

                Return TemplateService.LoadEmailBody("Activation Update", data)

            Else
                Dim emailTemplate As String = validateRankAndAC(data("Rank").ToString, data("AssignmentCategory").ToString)

                If emailTemplate = "a" Then

                    Return TemplateService.LoadEmailBody("Fifth Month Regular", data)

                ElseIf emailTemplate = "b" Then

                    Return TemplateService.LoadEmailBody("Day 1 Notif CL9 Up", data)

                ElseIf emailTemplate = "c" Then

                    Return TemplateService.LoadEmailBody("Day 1 Notif Rank File", data)

                ElseIf emailTemplate = "d" Then

                    Return TemplateService.LoadEmailBody("Fix Term Hire Notification Rank and File", data)
                ElseIf emailTemplate = "e" Then

                    Return TemplateService.LoadEmailBody("Fix Term Hire Notification CL9A and Up", data)
                Else
                    Return New List(Of String)
                End If

            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function CreateUniqueId(dr As DataRow, data As Data.DataTable, existDep As Data.DataTable, Optional existingUniqueId As Data.DataTable = Nothing) As String
        Try


            Dim empNo = dr("EmployeeNo").ToString.Trim
            Dim memberType = dr("memberType").ToString.Trim
            Dim regDate = dr("RegDate").ToString.Trim

            If existingUniqueId IsNot Nothing Then

                Dim existingUid = existingUniqueId.AsEnumerable.Where(Function(x) x("UniqueId").ToString.RemoveWhiteSpace = dr("UniqueId").ToString.RemoveWhiteSpace).FirstOrDefault
                If String.IsNullOrEmpty(empNo) Then
                    empNo = existingUid("EmployeeNo").ToString
                End If

                If String.IsNullOrEmpty(memberType) Then
                    memberType = existingUid("MemberType").ToString
                End If

                If String.IsNullOrEmpty(regDate) Then
                    regDate = existingUid("RegDate").ToString
                End If

            End If

            If IsDate(regDate) Then

                If memberType = Dependent Then

                    Dim depCount = 0

                    Dim getPrincipal = data.AsEnumerable.Where(Function(x) x("EmployeeNo").ToString.Trim = empNo And x("MemberType").ToString.Trim = Principal).ToList

                    Dim getDependents = data.AsEnumerable.Where(Function(x) x("EmployeeNo").ToString.Trim = empNo And x("MemberType").ToString.Trim = Dependent).ToList



                    Dim depNoFromTemplate = getDependents.IndexOf(getDependents.Where(Function(x) _
                                                            x.d("FirstName").ToLower.Trim = dr("FirstName").ToString.ToLower.Trim And
                                                            x.d("LastName").ToLower.Trim = dr("LastName").ToString.ToLower.Trim And
                                                            x.d("MiddleName").ToLower.Trim = dr("MiddleName").ToString.ToLower.Trim And
                                                            x.d("PolicyNo").ToLower.Trim = dr("PolicyNo").ToString.ToLower.Trim And
                                                            x.d("CardNo").ToLower.Trim = dr("CardNo").ToString.ToLower.Trim And
                                                            x.d("BirthDate").ToLower.Trim = dr("BirthDate").ToString.ToLower.Trim
                                                            ).FirstOrDefault)





                    Dim existingDepenentFromDB = existDep.AsEnumerable.Where(Function(x) x("EmployeeNo") = dr("EmployeeNo")).FirstOrDefault

                    Dim depNofromDB As Integer = 0


                    If getPrincipal.Count = 0 And existingDepenentFromDB Is Nothing Then
                        Return "No Principal"
                    End If

                    If existingDepenentFromDB IsNot Nothing Then
                        depNofromDB = existingDepenentFromDB("DepCount")
                    End If


                    If depNofromDB >= 1 Then

                        depCount = (depNofromDB + 1) + depNoFromTemplate

                    Else

                        If getDependents.Count >= 1 Then
                            depCount = (depNoFromTemplate + 1)
                        End If

                    End If



                    Return $"{empNo}_{memberType.Substring(0, 1)}{depCount}_{Convert.ToDateTime(regDate).Year}"

                Else


                    Return $"{empNo}_{memberType.Substring(0, 1)}_{Convert.ToDateTime(regDate).Year}"

                End If
            Else
                Return "Invalid Effectivity Date"
            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Function EnrollmentDBValidations(exDetail As Data.DataTable, existing As Data.DataTable, row As DataRow, Optional existingUnqiueId As Data.DataTable = Nothing, Optional isAmendUpdate As Boolean = False, Optional isAmend As Boolean = False) As Boolean

        Try

            Dim valid As Boolean = True


            If isAmendUpdate Then
                Dim isNotEnrolled = existingUnqiueId.AsEnumerable.Where(Function(x) x("UniqueId").ToString.Trim = row("UniqueId").ToString.Trim).FirstOrDefault

                If isNotEnrolled Is Nothing Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim},{row("LastName").ToString.Trim}", row("UniqueId").ToString.Trim, "UniqueId is not enrolled")
                    valid = False
                End If

                Dim policyNotEnrolled = existingUnqiueId.AsEnumerable.Where(Function(x) x("PolicyNo").ToString.Trim = row("PolicyNo(Current)").ToString.Trim).FirstOrDefault
                If policyNotEnrolled Is Nothing Then

                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim},{row("LastName").ToString.Trim}", row("PolicyNo(Current)").ToString.Trim, "Policy No is not enrolled")
                    valid = False
                End If

                Dim cardNoNotEnrolled = existingUnqiueId.AsEnumerable.Where(Function(x) x("CardNo").ToString.Trim = row("CardNo(Current)").ToString.Trim).FirstOrDefault
                If cardNoNotEnrolled Is Nothing Then
                    AddInvalidRow(exDetail, row("RowNo").ToString, $"{row("FirstName").ToString.Trim},{row("LastName").ToString.Trim}", row("CardNo(Current)").ToString.Trim, "Card No is not enrolled")
                    valid = False
                End If
            End If

            Dim rowExisting = existing.AsEnumerable.Where(Function(x) $"{x("PolicyNo").ToString.Trim}-{x("CardNo").ToString.Trim}-{x("EmployeeNo").ToString.Trim}" = $"{row("PolicyNo").ToString.Trim}-{row("CardNo").ToString.Trim}-{row("EmployeeNo").ToString.Trim}" And x("MemberType").ToString.Trim = row("MemberType").ToString.Trim).FirstOrDefault
            If rowExisting IsNot Nothing Then

                If isAmend Then

                    If row("Status").ToString.Trim.ToLower = "active" Then
                        If rowExisting("MemberType").ToString.Trim = "Principal" And rowExisting("IsDuplicatePrincipal").ToString.Trim = "1" Then

                            AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Existing Principal")
                            valid = False
                        End If

                        If rowExisting("MemberType").ToString.Trim = "Dependent" And rowExisting("IsDuplicateDependent").ToString.Trim = "1" Then

                            AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Existing Dependent")
                            valid = False
                        End If
                    End If


                Else

                    If rowExisting("MemberType").ToString.Trim = "Principal" And rowExisting("IsDuplicatePrincipal").ToString.Trim = "1" Then

                        AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Existing Principal")
                        valid = False
                    End If

                    If rowExisting("MemberType").ToString.Trim = "Dependent" And rowExisting("IsDuplicateDependent").ToString.Trim = "1" Then

                        AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Existing Dependent")
                        valid = False
                    End If

                End If



                If rowExisting("IsDuplicatePolicyNo").ToString.Trim = "1" Then

                    AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Existing Policy No")
                    valid = False
                End If

                If rowExisting("IsDuplicateCardNo").ToString.Trim = "1" Then

                    AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Existing Card No")
                    valid = False
                End If


                If isAmend Then

                    If rowExisting("IsPrincipalCurrentlyActive").ToString.Trim = "1" And row("Status").ToString.ToLower.Trim = "active" And rowExisting("Status").ToString.Trim = "active" Then

                        AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Cannot proceed for renewal,this principal is currently active")
                        valid = False
                    End If

                    If rowExisting("IsDependentCurrentlyActive").ToString.Trim = "1" And row("Status").ToString.ToLower.Trim = "active" And rowExisting("Status").ToString.Trim = "active" Then

                        AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Cannot proceed for renewal,this dependent is currently active")
                        valid = False
                    End If
                Else

                    If rowExisting("IsPrincipalCurrentlyActive").ToString.Trim = "1" Then

                        AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Cannot proceed for renewal,this principal is currently active")
                        valid = False
                    End If

                    If rowExisting("IsDependentCurrentlyActive").ToString.Trim = "1" Then

                        AddInvalidRow(exDetail, rowExisting("RowNo").ToString, rowExisting("Name").ToString.Trim, rowExisting("EmployeeNo").ToString.Trim, "Cannot proceed for renewal,this dependent is currently active")
                        valid = False
                    End If
                End If

            End If

            Return valid

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Public Shared Async Function InsertTempEnrollment(data As Data.DataTable, fileName As String, Optional isAmendUpdate As Boolean = False) As Task
        Try
            '' ---- insert temp data for validation
            Using tempData As New Data.DataTable
                tempData.Merge(data)
                Dim columns = tempData.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName.ToLower()).ToList()

                For Each c As String In columns

                    If isAmendUpdate Then

                        If c = "uniqueid" Or
                            c = "policyno" Or
                            c = "cardno" Or
                            c = "employeeno" Or
                            c = "lastname" Or
                            c = "firstname" Or
                            c = "membertype" Or
                            c = "regdate" Or
                            c = "tempid" Or
                            c = "rowno" Then
                        Else
                            tempData.Columns.Remove(c)
                        End If
                    Else

                        If c = "policyno" Or
                        c = "cardno" Or
                        c = "employeeno" Or
                        c = "lastname" Or
                        c = "firstname" Or
                        c = "membertype" Or
                        c = "regdate" Or
                        c = "tempid" Or
                        c = "rowno" Then
                        Else
                            tempData.Columns.Remove(c)
                        End If

                    End If

                Next

                Await ExecuteBulkLoaderAsync(fileName, "tenrollment_temp", tempData)

            End Using

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function ExistingValidationQuery(tempId As String, Optional isAmend As Boolean = False) As String

        Dim whereStatus As String = ""
        If Not isAmend Then
            whereStatus = "TRIM(e.Status) = 'Active' and"
        End If

        Return $"select a.RowNo,a.PolicyNo,a.CardNo,a.EmployeeNo,a.MemberType,a.Name,a.Status,SUM(IsDuplicatePrincipal)as 'IsDuplicatePrincipal',SUM(IsPrincipalCurrentlyActive) as 'IsPrincipalCurrentlyActive',SUM(IsDuplicateDependent) as 'IsDuplicateDependent',SUM(IsDependentCurrentlyActive) as 'IsDependentCurrentlyActive',SUM(IsDuplicatePolicyNo) as 'IsDuplicatePolicyNo',SUM(IsDuplicateCardNo) as 'IsDuplicateCardNo' from (Select
                                                                                    t.RowNo,
                                                                                    t.PolicyNo,
                                                                                    t.CardNo,
                                                                                    e.EmployeeNo,
                                                                                    e.MemberType,
                                                                                    CONCAT(t.LastName,', ',t.FirstName) as 'Name',
                                                                                    CASE WHEN YEAR(STR_TO_DATE(t.RegDate, '%m/%d/%Y')) = YEAR(STR_TO_DATE(e.RegDate, '%m/%d/%Y')) and TRIM(t.PolicyNo) = TRIM(e.PolicyNo) and TRIM(t.CardNo) = TRIM(e.CardNo) THEN 1 ELSE 0 END as 'IsDuplicatePrincipal',
                                                                                    CASE WHEN YEAR(STR_TO_DATE(t.RegDate, '%m/%d/%Y')) <> YEAR(STR_TO_DATE(e.RegDate, '%m/%d/%Y')) and TRIM(t.PolicyNo) = TRIM(e.PolicyNo) and TRIM(t.CardNo) = TRIM(e.CardNo) THEN 1 ELSE 0 END as 'IsPrincipalCurrentlyActive',
                                                                                    null as 'IsDuplicateDependent',
                                                                                    null as 'IsDependentCurrentlyActive',
                                                                                    null as 'IsDuplicatePolicyNo',
                                                                                    null as 'IsDuplicateCardNo',
                                                                                    e.Status
                                                                                    FROM `tenrollment_temp` t 
                                                                                    inner Join `tenrollment` e on e.EmployeeNo = t.EmployeeNo and Trim(e.MemberType) = Trim(t.MemberType)
                                                                                    where {whereStatus} TRIM(t.MemberType) = 'Principal' and TRIM(t.TempId) = '{tempId}'

                                                                                    UNION

                                                                                    Select
                                                                                    t.RowNo,    
                                                                                    t.PolicyNo,
                                                                                    t.CardNo,
                                                                                    e.EmployeeNo,
                                                                                    e.MemberType,
                                                                                    CONCAT(t.LastName,', ',t.FirstName) as 'Name',
                                                                                    null as 'IsDuplicatePrincipal',
                                                                                    null as 'IsPrincipalCurrentlyActive',
                                                                                    CASE WHEN (CONCAT(t.PolicyNo,'-',t.CardNo,'-', t.LastName,'-',t.FirstName,'-',CAST(e.Birthdate as CHAR(50)CHARACTER SET utf8))) COLLATE utf8_general_ci = 
                                                                                    (CONCAT(e.PolicyNo,'-',e.CardNo,'-',e.LastName,'-',e.FirstName,'-',CAST(e.Birthdate as CHAR(50)CHARACTER SET utf8))) COLLATE utf8_general_ci and YEAR(STR_TO_DATE(t.RegDate, '%m/%d/%Y')) = YEAR(STR_TO_DATE(e.RegDate, '%m/%d/%Y')) and TRIM(t.PolicyNo) = TRIM(e.PolicyNo) and TRIM(t.CardNo) = TRIM(e.CardNo) THEN 1 ELSE 0 END as 'IsDuplicateDependent',
                                                                                    CASE WHEN STR_TO_DATE(t.RegDate, '%m/%d/%Y') > STR_TO_DATE(e.RegDate, '%m/%d/%Y') and TRIM(t.PolicyNo) = TRIM(e.PolicyNo) and TRIM(t.CardNo) = TRIM(e.CardNo) THEN 1 ELSE 0 END as 'IsDependentCurrentlyActive',
                                                                                    null as 'IsDuplicatePolicyNo',
                                                                                    null as 'IsDuplicateCardNo',
                                                                                    e.Status
                                                                                    FROM `tenrollment_temp` t 
                                                                                    inner Join `tenrollment` e on Trim(e.EmployeeNo) = Trim(t.EmployeeNo) and
                                                                                    Trim(e.MemberType) = Trim(t.MemberType) and
                                                                                    Trim(e.FirstName) = Trim(t.FirstName) and
                                                                                    Trim(e.LastName) = Trim(t.LastName)
                                                                                    where {whereStatus} TRIM(t.MemberType) = 'Dependent' and TRIM(t.TempId) = '{tempId}'

                                                                                    UNION

                                                                                    Select
                                                                                    t.RowNo,
                                                                                    t.PolicyNo,
                                                                                    t.CardNo,
                                                                                    e.EmployeeNo,
                                                                                    e.MemberType,
                                                                                    CONCAT(t.LastName,', ',t.FirstName) as 'Name',
                                                                                    null as 'IsDuplicatePrincipal',
                                                                                    null as 'IsPrincipalCurrentlyActive',
                                                                                    null as 'IsDuplicateDependent',
                                                                                    null as 'IsDependentCurrentlyActive',
                                                                                    CASE WHEN TRIM(t.PolicyNo) = TRIM(e.PolicyNo) and YEAR(STR_TO_DATE(t.RegDate, '%m/%d/%Y')) = YEAR(STR_TO_DATE(e.RegDate, '%m/%d/%Y')) THEN 1 ELSE 0 END as 'IsDuplicatePolicyNo',
                                                                                    null as 'IsDuplicateCardNo',
                                                                                    e.Status
                                                                                    FROM `tenrollment_temp` t 
                                                                                    inner Join `tenrollment` e 
                                                                                    on e.EmployeeNo = TRIM(t.EmployeeNo) and Trim(e.MemberType) = Trim(t.MemberType) and
                                                                                    Trim(e.FirstName) = Trim(t.FirstName) and
                                                                                    Trim(e.LastName) = Trim(t.LastName)
                                                                                    where {whereStatus} TRIM(t.RegDate) = TRIM(e.RegDate) and TRIM(t.TempId) = '{tempId}'

                                                                                    UNION

                                                                                    Select
                                                                                    t.RowNo,
                                                                                    t.PolicyNo,
                                                                                    t.CardNo,
                                                                                    e.EmployeeNo,
                                                                                    e.MemberType,
                                                                                    CONCAT(t.LastName,', ',t.FirstName) as 'Name',
                                                                                    null as 'IsDuplicatePrincipal',
                                                                                    null as 'IsPrincipalCurrentlyActive',
                                                                                    null as 'IsDuplicateDependent',
                                                                                    null as 'IsDependentCurrentlyActive',
                                                                                    null as 'IsDuplicatePolicyNo',
                                                                                    CASE WHEN TRIM(t.CardNo) = e.CardNo and YEAR(STR_TO_DATE(t.RegDate, '%m/%d/%Y')) = YEAR(STR_TO_DATE(e.RegDate, '%m/%d/%Y')) THEN 1 ELSE 0 END as 'IsDuplicateCardNo',
                                                                                    e.Status
                                                                                    FROM `tenrollment_temp` t 
                                                                                    inner Join `tenrollment` e 
                                                                                    on TRIM(e.EmployeeNo) = TRIM(t.EmployeeNo) and Trim(e.MemberType) = Trim(t.MemberType) and 
                                                                                    Trim(e.FirstName) = Trim(t.FirstName) and
                                                                                    Trim(e.LastName) = Trim(t.LastName)
                                                                                    where {whereStatus} TRIM(t.RegDate) = e.RegDate and TRIM(t.TempId) = '{tempId}'
                                                                                    
                                                                                     )a group by a.RowNo, a.PolicyNo, a.CardNo, a.EmployeeNo, a.MemberType, a.Name,a.Status;

                                                                                    Select
                                                                                    t.RowNo,  
                                                                                    e.*
                                                                                    FROM `tenrollment_temp` t 
                                                                                    inner Join `tenrollment` e on Trim(e.UniqueId) = Trim(t.UniqueId) and TRIM(t.PolicyNo) = TRIM(e.PolicyNo) and TRIM(t.CardNo) = TRIM(e.CardNo)
                                                                                    where {whereStatus}  TRIM(t.TempId) = '{tempId}';"
    End Function


    Shared Async Function EnrollmentValidateExisting(ByVal data As Data.DataTable, exData As Data.DataTable, ByVal tempId As String, fileName As String, emailData As Data.DataTable, Optional isAmend As Boolean = False) As Task(Of DataSet)

        Try
            _isAmend = isAmend
            Dim whereStatus As String = ""
            If Not isAmend Then
                whereStatus = "TRIM(e.Status) = 'Active' and"
            End If
            frmMain.ReportStatus("Validating rows..")

            Using dSet As New DataSet
                Using exceptionDetails As New Data.DataTable

                    exceptionDetails.Merge(exData)
                    exceptionDetails.Rows.Clear()

                    Using validRows As New Data.DataTable
                        validRows.Merge(data)
                        validRows.Rows.Clear()

                        Using exceptionRows As New Data.DataTable
                            exceptionRows.Merge(data)
                            exceptionRows.Rows.Clear()

                            Dim partition = data.AsEnumerable.Partition(partitionCount)

                            For Each batch In partition

                                ExecuteNonQueryAsync($"delete from tenrollment_temp where TRIM(TempId) = '{tempId}'").Wait()
                                Await InsertTempEnrollment(batch.CopyToDataTable, fileName)


                                ''--- Avalidate Existing 
                                Using getExisting As DataSet = Await ExecuteQueryAsync(ExistingValidationQuery(tempId, isAmend))


                                    ''@leo - Change IFNULL(0,dd.DepCount) to IFNULL(dd.DepCount,0) 11242022
                                    ''the inner join is for dependents
                                    Dim getDependentCount As DataSet = Await ExecuteQueryAsync($"SELECT e.EmployeeNo,IFNULL(dd.DepCount,0) as 'DepCount'
                                                                                    FROM `tenrollment_temp` et
                                                                                    inner join tenrollment e on TRIM(et.EmployeeNo) = TRIM(e.EmployeeNo)
                                                                                    left join (select d.EmployeeNo, count(*) as 'DepCount' from tenrollment d where TRIM(d.MemberType) = 'Dependent' group by d.EmployeeNo) dd on TRIM(dd.EmployeeNo) = TRIM(et.EmployeeNo)
                                                                                    where {whereStatus} TRIM(e.MemberType) = 'Principal' and TRIM(et.TempId) = '{tempId}'
                                                                                    group by e.EmployeeNo,dd.DepCount;")

                                    For Each dd As DataRow In batch

                                        If EnrollmentDBValidations(exceptionDetails, getExisting.Tables(0), dd, Nothing, False, isAmend) Then

                                            ''-----Create Unique Id
                                            Dim uId = CreateUniqueId(dd, data, getDependentCount.Tables(0), getExisting.Tables(1))

                                            If uId = "No Principal" Then
                                                AddInvalidRow(exceptionDetails, dd("RowNo").ToString, $"{dd("lastName").ToString.Trim},{dd("FirstName").ToString.Trim}", dd("EmployeeNo").ToString.Trim, "No Principal for this dependent")
                                                exceptionRows.Rows.Add(dd.ItemArray)
                                            Else
                                                Dim body As String = ""
                                                Dim emailRow As New List(Of String)
                                                Dim subject As String = ""

                                                'If Not isAmend Then

                                                '    body = CreateEnrollmentEmailBody(dd, subject)
                                                'End If

                                                'If Not isAmend Then
                                                '    AddInvalidRow(exceptionDetails, dd("RowNo").ToString, $"{dd("lastName").ToString.Trim},{dd("FirstName").ToString.Trim}", $"{dd("Rank").ToString.Trim} -> {dd("AssignmentCategory").ToString.Trim}", $"Invalid Rank and Assignment Category mapping, please see List of  validations for details.")
                                                '    exceptionRows.Rows.Add(dd.ItemArray)
                                                'Else
                                                '    dd("UniqueId") = uId
                                                '    dd("OriginalExpiryDate") = GetOriginalExpiryDate(dd("RegDate").ToString())
                                                '    validRows.Rows.Add(dd.ItemArray)
                                                'End If

                                                If Not isAmend Then
                                                    'emailRow.Add(dd.Field(Of String)("EmployeeEmail").Param)
                                                    'emailRow.Add(dd.Field(Of String)("SupervisorEmail").Param)
                                                    'emailRow.Add(subject)
                                                    'emailRow.Add(body.Param)
                                                    'emailRow.Add(Date.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                                                    emailRow = CreateEnrollmentEmailBody(dd, subject)
                                                    emailRow.Add(uId)
                                                    emailRow.Add(dd("PolicyNo").ToString.Trim)
                                                    emailRow.Add(dd("CardNo").ToString.Trim)

                                                    If emailRow.Count <= 0 Then
                                                        AddInvalidRow(exceptionDetails, dd("RowNo").ToString, $"{dd("lastName").ToString.Trim},{dd("FirstName").ToString.Trim}", $"{dd("Rank").ToString.Trim} -> {dd("AssignmentCategory").ToString.Trim}", $"Invalid Rank and Assignment Category mapping, please see List of  validations for details.")
                                                        exceptionRows.Rows.Add(dd.ItemArray)
                                                    Else
                                                        If emailRow(3) = "" Then
                                                            AddInvalidRow(exceptionDetails, dd("RowNo").ToString, $"{dd("lastName").ToString.Trim},{dd("FirstName").ToString.Trim}", $"{dd("Rank").ToString.Trim} -> {dd("AssignmentCategory").ToString.Trim}", $"Invalid Rank and Assignment Category mapping, please see List of  validations for details.")
                                                            exceptionRows.Rows.Add(dd.ItemArray)
                                                        Else
                                                            emailData.Rows.Add(emailRow.ToArray)
                                                        End If

                                                    End If

                                                End If

                                                dd("UniqueId") = uId
                                                dd("OriginalExpiryDate") = GetOriginalExpiryDate(dd("RegDate").ToString())
                                                validRows.Rows.Add(dd.ItemArray)


                                                'If body = "" Then
                                                '    If Not isAmend Then
                                                '        AddInvalidRow(exceptionDetails, dd("RowNo").ToString, $"{dd("lastName").ToString.Trim},{dd("FirstName").ToString.Trim}", $"{dd("Rank").ToString.Trim} -> {dd("AssignmentCategory").ToString.Trim}", $"Invalid Rank and Assignment Category mapping, please see List of  validations for details.")
                                                '        exceptionRows.Rows.Add(dd.ItemArray)
                                                '    Else
                                                '        dd("UniqueId") = uId
                                                '        dd("OriginalExpiryDate") = GetOriginalExpiryDate(dd("RegDate").ToString())
                                                '        validRows.Rows.Add(dd.ItemArray)
                                                '    End If
                                                'Else

                                                '    If Not isAmend Then

                                                '        dd("UniqueId") = uId
                                                '        'emailRow.Add(dd.Field(Of String)("EmployeeEmail").Param)
                                                '        'emailRow.Add(dd.Field(Of String)("SupervisorEmail").Param)
                                                '        'emailRow.Add(subject)
                                                '        'emailRow.Add(body.Param)
                                                '        'emailRow.Add(Date.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                                                '        'emailRow.Add(uId)
                                                '        emailRow = CreateEnrollmentEmailBody(dd, subject)
                                                '        emailData.Rows.Add(emailRow.ToArray)

                                                '    End If

                                                '    dd("UniqueId") = uId
                                                '    dd("OriginalExpiryDate") = GetOriginalExpiryDate(dd("RegDate").ToString())
                                                '    validRows.Rows.Add(dd.ItemArray)

                                                'End If

                                            End If
                                        Else
                                            exceptionRows.Rows.Add(dd.ItemArray)
                                        End If

                                        If Not isAmend Then
                                            frmMain.ReportStatus($"Validating rows..{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                                        Else
                                            frmMain.ReportStatus($"Validating Enrollment rows..{data.Rows.IndexOf(dd) + 1}/{data.Rows.Count}")
                                        End If

                                    Next

                                End Using



                            Next

                            dSet.Tables.Add(validRows)
                            dSet.Tables.Add(exceptionDetails)
                            dSet.Tables.Add(exceptionRows)
                            Return dSet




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

    Shared Function GetOriginalExpiryDate(regDate As String) As String

        Try

            Return $"12/{DateTime.DaysInMonth(Convert.ToDateTime(regDate).Year, 12)}/{Convert.ToDateTime(regDate).Year} 00:00:00"


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Public Shared Function IsDuplicate(value As String, col As Integer, colName As String, data As Data.DataTable, Optional IsAmend As Boolean = False) As Boolean

        Try

            If colName.ToLower = "employeeno" Then

                If IsAmend Then

                    If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).RemoveWhiteSpace.ToLower) = Trim(value.RemoveWhiteSpace.ToLower) And Trim(x.Field(Of String)("MemberType")) = Trim(Principal) And
                                                    (Trim(x.Field(Of String)("Status")).ToLower = "active")).ToList.Count >= 2 Then
                        Return True
                    Else
                        Return False
                    End If
                Else

                    If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).RemoveWhiteSpace.ToLower) = Trim(value.RemoveWhiteSpace.ToLower) And Trim(x.Field(Of String)("MemberType")) = Trim(Principal)).ToList.Count >= 2 Then
                        Return True
                    Else
                        Return False
                    End If
                End If



            ElseIf colName.ToLower = "uniqueid" Then
                If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(value.Replace("'", "").RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                    Return True
                Else
                    Return False
                End If

            Else
                If colName = "CardNo" Or colName = "PolicyNo" Then
                    If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).Replace("'", "").RemoveWhiteSpace.ToLower) = Trim(value.Replace("'", "").RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    If data.AsEnumerable().Where(Function(x) Trim(x.Field(Of String)(colName).RemoveWhiteSpace.ToLower) = Trim(value.RemoveWhiteSpace.ToLower)).ToList.Count >= 2 Then
                        Return True
                    Else
                        Return False
                    End If
                End If

            End If



        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Sub AddInvalidRow(exTable As Data.DataTable, row As String, name As String, invalidValue As String, message As String, Optional isAmend As Boolean = False)
        Try

            If _isAmend Then
                message = $"[Enrollment] - {message}"
            End If

            exTable.Rows.Add(row, name, invalidValue, message)

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Sub

    Public Shared Sub EnrollmentTemplateValidation(columnName As String, cellValue As String, colCount As Integer, rowcount As Integer, ByRef hasException As Boolean, name As String, data As DataTable, dataException As DataTable, rs As DataSet, ByRef rank As String, ByRef assign As String, Optional isAmend As Boolean = False)

        Try
            _isAmend = isAmend

            Select Case columnName
                Case "EmployeeNo"

                    If IsDuplicate(cellValue.ToString, colCount, columnName, data, isAmend) Then
                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Duplicate {Principal} {columnName}")
                        hasException = True
                    End If

                Case "PolicyNo"
                    If IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Duplicate {columnName}")
                        hasException = True
                    End If
                Case "CardNo"
                    If IsDuplicate(cellValue.ToString, colCount, columnName, data) Then
                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Duplicate {columnName}")
                        hasException = True
                    End If
                Case "MemberType"

                    Dim mType As New List(Of String)
                    mType.Add(Principal.Trim)
                    mType.Add(Dependent.Trim)

                    If Not mType.Contains(cellValue.ToString.Trim) Then
                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}, should be 'Principal' or 'Dependent' only")
                        hasException = True
                    End If

                Case "AssignmentCategory"
                    If Not rs.Tables(0).AsEnumerable().Any(Function(x) x.Field(Of String)("name").ToLower.Trim = cellValue.ToString.ToLower.Trim) Then
                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}")
                        hasException = True
                    Else
                        assign = cellValue.ToString
                    End If

                Case "Rank"
                    If Not rs.Tables(1).AsEnumerable().Any(Function(x) x.Field(Of String)("name").ToLower.Trim = cellValue.ToString.ToLower.Trim) Then
                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}")
                        hasException = True
                    Else
                        rank = cellValue.ToString
                    End If
                Case "Status"

                    If isAmend Then
                        If cellValue.ToString.ToLower.Trim = "active" Or cellValue.ToString.ToLower.Trim = "inactive" Or cellValue.ToString.ToLower.Trim = "attrited" Or cellValue.ToString.ToLower.Trim = "pending hmo vendor feedback" Then
                        Else
                            AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName}")
                        End If
                    End If

                Case "BirthDate", "DateHired", "DateHired", "RegDate", "DateEndorsedToMaxicare", "DateReceivedFromMaxicare"
                    If columnName = "RegDate" Then
                        columnName = "Effectivity Date"
                    End If

                    If Not IsDate(cellValue.ToString) Then

                        AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid Date {columnName}")
                        hasException = True
                    Else
                        If Not ValidateDateFormat(cellValue.ToString) Then
                            AddInvalidRow(dataException, rowcount, name, cellValue.ToString, $"Invalid {columnName} Date format, correct format: MM/dd/yyyy")
                            hasException = True
                        End If
                    End If
                Case "EmployeeEmail"

                    If Not IsValidEmail(cellValue.Trim) Then
                        EnrollmentService.AddInvalidRow(dataException, rowcount, name, cellValue.ToString, String.Format(invalidEmail_validation_message, columnName))
                        hasException = True

                    End If

                Case "SupervisorEmail"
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


            End Select


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Sub


    Public Async Function LoadRankAndAssignmentCategory() As Task(Of DataSet)

        Try
            Return Await ExecuteQueryAsync("select name from tassignment_category; select name from trank")

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

End Class
