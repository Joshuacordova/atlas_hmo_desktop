Imports Microsoft.Office.Interop
Imports System.Configuration
Imports System.Runtime.ExceptionServices
Imports atlas.hmo.UtilityService
Imports OfficeOpenXml
Imports OfficeOpenXml.Style
Imports System.IO


Public Class ReportService

    Public Shared Function RenameReportColumns(c As String) As String

        Dim newColName As String = String.Empty

        If c = "Monthly Premium before promotion" Then
            newColName = "Deduction per payout"

        ElseIf c = "Earnings ID before promotion" Then
            newColName = "Transaction ID before promotion"

        ElseIf c = "Earnings ID after promotion" Then
            newColName = "Transaction ID after promotion"

        ElseIf c = "Refund instruction earnings ID 1" Then
            newColName = "Refund Transaction ID 1"

        ElseIf c = "Refund instruction earnings ID 2" Then
            newColName = "Refund Transaction ID 2"

        ElseIf c = "Refund instruction earnings ID 3" Or c = "Refundinstructionearningsid3" Then
            newColName = "Refund Transaction ID 3"

        ElseIf c = "Refund instruction earnings ID 4" Then
            newColName = "Refund Transaction ID 4"

        ElseIf c = "Refund instruction earnings ID 5" Then
            newColName = "Refund Transaction ID 5"

        ElseIf c = "Reintsruction ID 1" Then
            newColName = "Reinstruction Transaction ID 1"

        ElseIf c = "Reintsruction ID 2" Then
            newColName = "Reinstruction Transaction ID 2"

        ElseIf c = "Reintsruction ID 3" Then
            newColName = "Reinstruction Transaction ID 3"

        ElseIf c = "Reintsruction ID 4" Then
            newColName = "Reinstruction Transaction ID 4"

        ElseIf c = "Reintsruction ID 5" Then
            newColName = "Reinstruction Transaction ID 5"
        Else
            newColName = c
        End If
        Return newColName

    End Function
    Public Shared Function ExportToExcelReport(customTable As Data.DataTable, fileName As String, sheetName As String) As String
        Try
            Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
            Dim templatePath As String = $"{GetLocalReportTemplatePath()}{newFileName}"
            Dim temporaryPath As String = $"{GetLocalReportTemplatePath()}{fileName}.xlsx"
            Dim file = New FileInfo(templatePath)


            ExcelPackage.LicenseContext = LicenseContext.Commercial

            Using excelPack As New ExcelPackage(file)
                Dim sheet = excelPack.Workbook.Worksheets.Add($"{sheetName}")

                Dim reportData = customTable.Columns.Cast(Of DataColumn).ToArray()

                sheet.Cells("A1").LoadFromDataTable(customTable, True)
                Dim cols = customTable.Columns.Count
                Dim range As ExcelRange

                Dim listOfCols = {
                "originalexpirydate", "finalenddateffp", "noofmonths", "premiumpermonth", "proratedpremiumperannumbeforepromotion",
                "premiumfordeductionbeforepromotion", "percentagesharingcompanypaidbeforepromotion", "companypaidamountbeforepromotion",
                "originalexpirydateafterpromotion", "finalenddateffppromotion", "noofmonthsafterpromotion",
                "premiumpermonthafterpromotion", "proratedpremiumperannumafterpromotion", "percentagesharingcompanypaidafterpromotion",
                "companypaidamountafterpromotion", "totalamountpaid", "totalpremiumfordeductions",
                "totalproratedpremiumperannum", "totalreinstructionamount", "totalpremiumbalance",
                "totalcompanypaidamount"
            }
                For i As Integer = 0 To cols - 1

                    Dim colName = reportData(i).ToString().ToLower()
                    If colName IsNot Nothing Then
                        Dim isColsExists = From dd In listOfCols.AsEnumerable Where dd = colName

                        If isColsExists.Any Then
                            range = sheet.Cells(1, i + 1, 1, cols)
                            range.Style.Font.Bold = True
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid
                            range.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBEE0F"))
                            range.Style.Font.Color.SetColor(Color.Red)
                            range.AutoFitColumns()
                        Else

                            range = sheet.Cells(1, i + 1, 1, cols)
                            range.Style.Font.Bold = True
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid
                            range.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#4E63A2"))
                            range.Style.Font.Color.SetColor(Color.White)
                            range.AutoFitColumns()
                        End If

                    End If


                Next

                excelPack.Save()
                excelPack.Dispose()

            End Using

            Return newFileName
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function ExportCustomReports(customTable As Data.DataTable, fileName As String, sheetName As String) As String

        Try

            Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
            Dim templatePath As String = $"{GetLocalReportTemplatePath()}{newFileName}"
            Dim temporaryPath As String = $"{GetLocalReportTemplatePath()}{fileName}.xlsx"

            Dim exTempPath = GetReportTemplate(fileName)

            Dim _excel As Object = CreateExcelObject()

            Dim Wrkbk As Excel.Workbook = _excel.workbooks.open(exTempPath, [ReadOnly]:=False)
            Dim wSheet As Microsoft.Office.Interop.Excel.Worksheet

            Wrkbk.Unprotect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.Worksheets(sheetName).Unprotect(ConfigurationManager.AppSettings("template_password"))

            wSheet = Wrkbk.ActiveSheet()

            Dim dt As DataTable = customTable
            Dim colIndex As Integer = 0
            Dim rowIndex As Integer = 0

            For Each dc In dt.Columns
                colIndex = colIndex + 1

                'Generated columns
                If dc.ToString.Trim.ToLower = "originalexpirydate" Or dc.ToString.Trim.ToLower = "finalenddateffp" Or dc.ToString.Trim.ToLower = "noofmonths" Or
                    dc.ToString.Trim.ToLower = "premiumpermonth" Or dc.ToString.Trim.ToLower = "proratedpremiumperannumbeforepromotion" Or dc.ToString.Trim.ToLower = "premiumfordeductionbeforepromotion" Or
                    dc.ToString.Trim.ToLower = "percentagesharingcompanypaidbeforepromotion" Or dc.ToString.Trim.ToLower = "companypaidamountbeforepromotion" Or dc.ToString.Trim.ToLower = "originalexpirydateafterpromotion" Or
                    dc.ToString.Trim.ToLower = "finalenddateffppromotion" Or dc.ToString.Trim.ToLower = "noofmonthsafterpromotion" Or dc.ToString.Trim.ToLower = "premiumpermonthafterpromotion" Or
                    dc.ToString.Trim.ToLower = "proratedpremiumperannumafterpromotion" Or dc.ToString.Trim.ToLower = "percentagesharingcompanypaidafterpromotion" Or dc.ToString.Trim.ToLower = "companypaidamountafterpromotion" Or
                    dc.ToString.Trim.ToLower = "totalamountpaid" Or dc.ToString.Trim.ToLower = "totalpremiumfordeductions" Or dc.ToString.Trim.ToLower = "totalproratedpremiumperannum" Or
                    dc.ToString.Trim.ToLower = "totalreinstructionamount" Or dc.ToString.Trim.ToLower = "totalpremiumbalance" Or dc.ToString.Trim.ToLower = "totalcompanypaidamount" Then

                    _excel.Cells(1, colIndex) = dc.ToString.Trim
                    _excel.Cells(1, colIndex).Font.Bold = True
                    _excel.cells(1, colIndex).Font.Color = ColorTranslator.ToOle(System.Drawing.Color.Red)
                    _excel.Cells(1, colIndex).Interior.Color = ColorTranslator.FromHtml("#FBEE0F")

                Else
                    _excel.Cells(1, colIndex) = dc.ToString.Trim
                    _excel.Cells(1, colIndex).Font.Bold = True
                    _excel.cells(1, colIndex).Font.Color = ColorTranslator.ToOle(System.Drawing.Color.White)
                    _excel.Cells(1, colIndex).Interior.Color = ColorTranslator.FromHtml("#4E63A2")
                End If

                _excel.Cells(1, colIndex) = $"{dc.ColumnName.ToString.Replace(vbLf, "").Replace("'", "").Trim}"
            Next

            Dim dColIndex As Integer
            For Each dr As DataRow In dt.Rows

                rowIndex = rowIndex + 1
                dColIndex = 0

                For Each dc In dt.Columns

                    dColIndex += 1
                    _excel.Cells(rowIndex + 1, dColIndex) = $"'{dr(dc.ColumnName).ToString.Replace(vbLf, "").Replace(" '", "").Trim}"
                Next

                frmMain.ReportStatus($"Exporting rows...{rowIndex}/{dt.Rows.Count}")
            Next

            wSheet.Columns.AutoFit()
            wSheet.Rows.AutoFit()
            wSheet.Activate()

            Wrkbk.Protect(ConfigurationManager.AppSettings("template_password"))
            'Wrkbk.Worksheets(sheetName).Protect(ConfigurationManager.AppSettings("template_password"), True, True, True, True, True, True, False)
            Wrkbk.SaveAs(templatePath)
            Wrkbk.Close()
            _excel.Quit()

            IO.File.SetLastWriteTime(templatePath, Date.Now)
            IO.File.SetCreationTime(templatePath, Date.Now)
            IO.File.SetLastAccessTime(templatePath, Date.Now)

            If Not IO.Directory.Exists(exTempPath) Then
                IO.File.Delete(exTempPath)
            End If

            Return newFileName
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Function ExportEmailReports(customTable As Data.DataTable, fileName As String, sheetName As String) As String
        Try
            Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
            Dim templatePath As String = $"{GetLocalReportTemplatePath()}{newFileName}"
            Dim temporaryPath As String = $"{GetLocalReportTemplatePath()}{fileName}.xlsx"

            Dim exTempPath = GetReportTemplate(fileName)

            Dim _excel As Object = CreateExcelObject()

            Dim Wrkbk As Excel.Workbook = _excel.workbooks.open(exTempPath, [ReadOnly]:=False)
            Dim wSheet As Microsoft.Office.Interop.Excel.Worksheet

            Wrkbk.Unprotect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.Worksheets(sheetName).Unprotect(ConfigurationManager.AppSettings("template_password"))

            wSheet = Wrkbk.ActiveSheet()

            Dim dt As DataTable = customTable
            Dim colIndex As Integer = 0
            Dim rowIndex As Integer = 0

            For Each dc In dt.Columns
                colIndex = colIndex + 1
                _excel.Cells(1, colIndex) = dc.ToString.Trim
                _excel.Cells(1, colIndex).Font.Bold = True
                _excel.cells(1, colIndex).Font.Color = ColorTranslator.ToOle(System.Drawing.Color.White)
                _excel.Cells(1, colIndex).Interior.Color = ColorTranslator.FromHtml("#4E63A2")
                _excel.Cells(1, colIndex) = $"{dc.ColumnName.ToString.Replace(vbLf, "").Replace("'", "").Trim}"
            Next

            Dim dColIndex As Integer
            For Each dr As DataRow In dt.Rows

                rowIndex = rowIndex + 1
                dColIndex = 0

                For Each dc In dt.Columns
                    dColIndex += 1
                    If dc.ColumnName = "UploadedDate" Or dc.ColumnName = "EmailCreatedDate" Or dc.ColumnName = "EmailSendDate" Then
                        If Not String.IsNullOrEmpty(dr(dc.ColumnName).ToString) Then
                            _excel.Cells(rowIndex + 1, dColIndex) = String.Concat("'", Convert.ToDateTime(dr(dc.ColumnName)).ToString("yyyy-MM-dd HH:mm:ss"))
                        Else
                            _excel.Cells(rowIndex + 1, dColIndex) = String.Concat("'", dr(dc.ColumnName))
                        End If
                    Else
                        _excel.Cells(rowIndex + 1, dColIndex) = String.Concat("'", $"{dr(dc.ColumnName).ToString.Replace(vbLf, "").Replace("'", "").Trim}")
                    End If
                Next

                frmMain.ReportStatus($"Exporting rows...{rowIndex}/{dt.Rows.Count}")
            Next

            wSheet.Columns.AutoFit()
            wSheet.Rows.AutoFit()
            wSheet.Activate()

            Wrkbk.Protect(ConfigurationManager.AppSettings("template_password"))
            'Wrkbk.Worksheets(sheetName).Protect(ConfigurationManager.AppSettings("template_password"), True, True, True, True, True, True, False)
            Wrkbk.SaveAs(templatePath)
            Wrkbk.Close()
            _excel.Quit()

            IO.File.SetLastWriteTime(templatePath, Date.Now)
            IO.File.SetCreationTime(templatePath, Date.Now)
            IO.File.SetLastAccessTime(templatePath, Date.Now)

            If Not IO.Directory.Exists(exTempPath) Then
                IO.File.Delete(exTempPath)
            End If

            Return newFileName
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function PayrollInputColumnsList(dc As Object) As Boolean
        Dim hasColumns = False

        Dim colList As New List(Of String)
        colList.Add("UniqueId")
        colList.Add("PolicyNo")
        colList.Add("CardNo")
        colList.Add("EmployeeNo")
        colList.Add("LastName")
        colList.Add("FirstName")
        colList.Add("MiddleName")
        colList.Add("Extension")
        colList.Add("MaxicarePlanDescription")
        colList.Add("EECPSharing")
        colList.Add("AnnualPremium")
        colList.Add("PercentageSharingEmployeepaidbeforepromotion")
        colList.Add("MonthlyPremiumbeforepromotion")
        colList.Add("EarningsIDbeforepromotion")
        colList.Add("Terms")
        colList.Add("StartDatebeforepromotion")
        colList.Add("EndDatebeforepromotion")
        colList.Add("ANNUALPREMIUMafterpromotion")
        colList.Add("Percentagesharingafterpromotion")
        colList.Add("MONTHLYPREMIUMafterpromotion")
        colList.Add("EarningsIDafterpromotion")
        colList.Add("StopDeductionInstruction")
        colList.Add("RefundinstructionEarningsID1")
        colList.Add("RefundAmount1")
        colList.Add("RefundPayoutDate1")
        colList.Add("RefundinstructionEarningsID2")
        colList.Add("RefundAmount2")
        colList.Add("RefundPayoutDate2")
        colList.Add("RefundinstructionEarningsID3")
        colList.Add("RefundAmount3")
        colList.Add("RefundPayoutDate3")
        colList.Add("RefundinstructionEarningsID4")
        colList.Add("RefundAmount4")
        colList.Add("RefundPayoutDate4")
        colList.Add("RefundinstructionEarningsID5")
        colList.Add("RefundAmount5")
        colList.Add("RefundPayoutDate5")
        colList.Add("ReintsructionID1")
        colList.Add("Reintsructedamount1")
        colList.Add("Reintsructedamountperpayout1")
        colList.Add("TermsforReinstruction1")
        colList.Add("StartdateforReinstruction1")
        colList.Add("EnddateforReinstruction1")
        colList.Add("ReintsructionID2")
        colList.Add("Reintsructedamount2")
        colList.Add("Reintsructedamountperpayout2")
        colList.Add("TermsforReinstruction2")
        colList.Add("StartdateforReinstruction2")
        colList.Add("EnddateforReinstruction2")
        colList.Add("ReintsructionID3")
        colList.Add("Reintsructedamount3")
        colList.Add("Reintsructedamountperpayout3")
        colList.Add("TermsforReinstruction3")
        colList.Add("StartdateforReinstruction3")
        colList.Add("EnddateforReinstruction3")
        colList.Add("ReintsructionID4")
        colList.Add("Reintsructedamount4")
        colList.Add("Reintsructedamountperpayout4")
        colList.Add("TermsforReinstruction4")
        colList.Add("StartdateforReinstruction4")
        colList.Add("EnddateforReinstruction4")
        colList.Add("ReintsructionID5")
        colList.Add("Reintsructedamount5")
        colList.Add("Reintsructedamountperpayout5")
        colList.Add("TermsforReinstruction5")
        colList.Add("StartdateforReinstruction5")
        colList.Add("EnddateforReinstruction5")
        colList.Add("Remarksforoffboardingcancellation")
        colList.Add("Remarksfordeduction")
        colList.Add("PayrollInputPlanDesignGroup")
        'colList.Add("SupervisorEmail")


        If colList.Where(Function(x) x.ToString = dc.ToString).Any Then
            hasColumns = True
            colList.Clear()
        End If

        Return hasColumns
    End Function

    Shared Function ExportAmendmentProcessedAsync(processedTable As Data.DataTable, fileName As String, sheetName As String) As String
        Try

            Dim exTempPath = GetTemplate(fileName)


            Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
            Dim templatePath As String = $"{GetLocalTemplatePath()}{newFileName}"
            Dim temporaryPath As String = $"{GetLocalTemplatePath()}{fileName}.xlsx"

            Dim _excel As Object = CreateExcelObject()
            Dim Wrkbk As Excel.Workbook = _excel.workbooks.open(exTempPath, [ReadOnly]:=True)
            Dim wSheet As Microsoft.Office.Interop.Excel.Worksheet


            Wrkbk.Unprotect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.Worksheets(sheetName).Unprotect(ConfigurationManager.AppSettings("template_password"))

            wSheet = Wrkbk.ActiveSheet()

            Dim dt As System.Data.DataTable = processedTable
            Dim colIndex As Integer = 0
            Dim rowIndex As Integer = 0

            Dim dcOlIndex As Integer
            For Each dr As DataRow In dt.Rows
                rowIndex = rowIndex + 1

                dcOlIndex = 0
                For Each dc In dt.Columns
                    If PayrollInputColumnsList(dc.ToString()) Then
                        dcOlIndex += 1
                        _excel.Cells(rowIndex + 1, dcOlIndex) = $"'{dr(dc.ColumnName).ToString.Replace(vbLf, "").Replace("'", "")}"
                    End If
                Next

                frmMain.ReportStatus($"Exporting Payroll Input template...{rowIndex}/{dt.Rows.Count}")
            Next

            wSheet.Columns.AutoFit()
            wSheet.Rows.AutoFit()
            wSheet.Activate()

            Wrkbk.Protect(ConfigurationManager.AppSettings("template_password"))
            'Wrkbk.Worksheets(sheetName).Protect(ConfigurationManager.AppSettings("template_password"), True, True, True, True, True, True, False)
            Wrkbk.SaveAs(templatePath)
            Wrkbk.Close()
            _excel.Quit()

            IO.File.SetLastWriteTime(templatePath, Date.Now)
            IO.File.SetCreationTime(templatePath, Date.Now)
            IO.File.SetLastAccessTime(templatePath, Date.Now)

            If Not IO.Directory.Exists(exTempPath) Then
                IO.File.Delete(exTempPath)
            End If

            Return newFileName
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function GenerateActualReport(actualTable As Data.DataTable, fileName As String, sheetName As String) As String
        Try
            Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
            Dim templatePath As String = $"{GetLocalReportTemplatePath()}{newFileName}"
            Dim temporaryPath As String = $"{GetLocalReportTemplatePath()}{fileName}.xlsx"

            Dim exTempPath = GetReportTemplate(fileName)

            Dim _excel As Object = CreateExcelObject()

            Dim Wrkbk As Excel.Workbook = _excel.workbooks.open(exTempPath, [ReadOnly]:=False)
            Dim wSheet As Microsoft.Office.Interop.Excel.Worksheet

            Wrkbk.Unprotect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.Worksheets(sheetName).Unprotect(ConfigurationManager.AppSettings("template_password"))

            wSheet = Wrkbk.ActiveSheet()

            Dim dt As DataTable = actualTable
            Dim colIndex As Integer = 0
            Dim rowIndex As Integer = 0

            'Creating Columns By Date

            For Each dc In dt.Columns
                colIndex = colIndex + 1
                _excel.Cells(1, colIndex) = dc.ToString.Trim
                _excel.Cells(1, colIndex).Font.Bold = True
                _excel.cells(1, colIndex).Font.Color = ColorTranslator.ToOle(System.Drawing.Color.White)
                _excel.Cells(1, colIndex).Interior.Color = ColorTranslator.FromHtml("#4E63A2")
                _excel.Cells(1, colIndex) = $"{dc.ColumnName.ToString.Replace(vbLf, "").Replace("'", "").Trim}"
            Next

            Dim dColIndex As Integer
            For Each dr As DataRow In dt.Rows

                rowIndex = rowIndex + 1
                dColIndex = 0

                For Each dc In dt.Columns
                    dColIndex += 1
                    _excel.Cells(rowIndex + 1, dColIndex) = $"'{dr(dc.ColumnName).ToString.Replace(vbLf, "").Replace(" '", "").Trim}"
                Next

                frmMain.ReportStatus($"Exporting actual deduction report...{rowIndex}/{dt.Rows.Count}")
            Next

            wSheet.Columns.AutoFit()
            wSheet.Rows.AutoFit()
            wSheet.Activate()

            Wrkbk.Protect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.SaveAs(templatePath)
            Wrkbk.Close()
            _excel.Quit()

            IO.File.SetLastWriteTime(templatePath, Date.Now)
            IO.File.SetCreationTime(templatePath, Date.Now)
            IO.File.SetLastAccessTime(templatePath, Date.Now)

            If Not IO.Directory.Exists(exTempPath) Then
                IO.File.Delete(exTempPath)
            End If

            Return newFileName
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function GenerateFFPReport(actualTable As Data.DataTable, fileName As String, sheetName As String) As String
        Try
            Dim newFileName As String = $"{fileName}_{Date.Now.ToString("ddMMyyyy HHmmss")}.xlsx"
            Dim templatePath As String = $"{GetLocalReportTemplatePath()}{newFileName}"
            Dim temporaryPath As String = $"{GetLocalReportTemplatePath()}{fileName}.xlsx"

            Dim exTempPath = GetReportTemplate(fileName)

            Dim _excel As Object = CreateExcelObject()

            Dim Wrkbk As Excel.Workbook = _excel.workbooks.open(exTempPath, [ReadOnly]:=False)
            Dim wSheet As Microsoft.Office.Interop.Excel.Worksheet

            Wrkbk.Unprotect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.Worksheets(sheetName).Unprotect(ConfigurationManager.AppSettings("template_password"))

            wSheet = Wrkbk.ActiveSheet()

            Dim dt As DataTable = actualTable
            Dim colIndex As Integer = 0
            Dim rowIndex As Integer = 0

            For Each dc In dt.Columns
                colIndex = colIndex + 1
                _excel.Cells(1, colIndex) = dc.ToString.Trim
                _excel.Cells(1, colIndex).Font.Bold = True
                _excel.cells(1, colIndex).Font.Color = ColorTranslator.ToOle(System.Drawing.Color.White)
                _excel.Cells(1, colIndex).Interior.Color = ColorTranslator.FromHtml("#4E63A2")
                _excel.Cells(1, colIndex) = $"{dc.ColumnName.ToString.Replace(vbLf, "").Replace("'", "").Trim}"
            Next

            Dim dColIndex As Integer
            For Each dr As DataRow In dt.Rows

                rowIndex = rowIndex + 1
                dColIndex = 0

                For Each dc In dt.Columns
                    dColIndex += 1
                    _excel.Cells(rowIndex + 1, dColIndex) = $"'{dr(dc.ColumnName).ToString.Replace(vbLf, "").Replace(" '", "").Trim}"
                Next

                frmMain.ReportStatus($"Exporting rows...{rowIndex}/{dt.Rows.Count}")
            Next

            wSheet.Columns.AutoFit()
            wSheet.Rows.AutoFit()
            wSheet.Activate()

            Wrkbk.Protect(ConfigurationManager.AppSettings("template_password"))
            Wrkbk.SaveAs(templatePath)
            Wrkbk.Close()
            _excel.Quit()

            IO.File.SetLastWriteTime(templatePath, Date.Now)
            IO.File.SetCreationTime(templatePath, Date.Now)
            IO.File.SetLastAccessTime(templatePath, Date.Now)

            If Not IO.Directory.Exists(exTempPath) Then
                IO.File.Delete(exTempPath)
            End If

            Return newFileName
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
End Class
