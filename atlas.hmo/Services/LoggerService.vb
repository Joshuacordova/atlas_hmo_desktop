Imports System.Runtime.ExceptionServices
Imports atlas.hmo.DataService
Imports atlas.hmo.UtilityService

Public Class LoggerService

    Public Shared Async Function RowExceptionLog(ex As Exception, row As Integer, rowData As String) As Task
        Try
            Dim innerException As String = ""
            Dim stactTrace As String = ""
            Try

                innerException = ex?.InnerException?.Message
                If ex.StackTrace.ToString() = Nothing Then
                    stactTrace = ex.StackTrace.ToString()
                End If

            Catch exx As Exception

            End Try

            If frmLogin.LoginInfo.EmpID = Nothing Then

                Await ExecuteNonQueryAsync($"insert into texception_logs 
                        (`message`,`innermessage`,`stacktrace`,`timestamp`)     
                        values ('{$"RowNo:{row} - {ex.Message.Param} ------- Row Data: {rowData}"}','{innerException.Param}','{stactTrace.Param}',{TimeStampAsEST})")
            Else

                Await ExecuteNonQueryAsync($"insert into texception_logs 
                        (`userid`,`username`,`useremail`,`message`,`innermessage`,`stacktrace`,`timestamp`)    
                        values ('{frmLogin.LoginInfo.EmpID.Param}','{frmLogin.LoginInfo.EmpName.Param}','{frmLogin.LoginInfo.EmpEmail.Param}','{$"RowNo:{row} - {ex.Message.Param} ------- Row Data: {rowData}"}','{innerException.Param}','{stactTrace.Param}',{TimeStampAsEST})")
            End If
        Catch exx As Exception
            MsgBox($"Connection error - {exx.Message}, Error log:{ex.Message}")
        End Try


    End Function

    Public Shared Async Sub ExceptionLog(ex As Exception)
        Try
            Dim innerException As String = ""
            Dim sTrace As String = ""
            Dim insertedId As Integer
            Try

                innerException = ex?.InnerException?.Message
                sTrace = ex.StackTrace.ToString()


            Catch exx As Exception

            End Try

            If frmLogin.LoginInfo.EmpID = Nothing Then

                insertedId = Await ExecuteScalar($"insert into texception_logs 
                        (`message`,`innermessage`,`stacktrace`,`timestamp`)     
                        values ('{ex.Message.Param}','{innerException.Param}','{sTrace.Param}',{TimeStampAsEST}); SELECT LAST_INSERT_ID();")
            Else

                insertedId = Await ExecuteScalar($"insert into texception_logs 
                        (`userid`,`username`,`useremail`,`message`,`innermessage`,`stacktrace`,`timestamp`)    
                        values ('{frmLogin.LoginInfo.EmpID.Param}','{frmLogin.LoginInfo.EmpName.Param}','{frmLogin.LoginInfo.EmpEmail.Param}','{ex.Message.Param}','{innerException.Param}','{sTrace.Param}',{TimeStampAsEST}); SELECT LAST_INSERT_ID();")
            End If

            MsgBox(ex.Message, vbCritical, $"[{insertedId}] Oops! Something went wrong")
            'MsgBox($"Help us improve your experience by sending an error report", vbCritical, $"[{insertedId}] - Oops! Something went wrong")
        Catch exx As Exception
            MsgBox($"Connection error - {exx.Message}, Error log:{ex.Message}")
        End Try

    End Sub

    Public Shared Async Function AuditTrailLogs(fileName As String) As Task
        Try
            Await ExecuteNonQueryAsync($"INSERT INTO taudit_trail(employeeId, employeeName, dIP, dWS, dFileName, DateCreated) 
                                VALUES('{frmLogin.LoginInfo.EmpID}', '{frmLogin.LoginInfo.EmpName}','{frmLogin.LoginInfo.IP}', '{frmLogin.LoginInfo.WS}', '{fileName}', '{Date.Now.ToString("MM/dd/yyyy HH:mm:ss")}')")
        Catch ex As Exception

            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Function

    Public Shared Async Function LoginLogs() As Task
        Try
            Await ExecuteNonQueryAsync($"INSERT INTO tlogin_logs(dEmployeeEmail, dEmployeeId, dIP, dWorkStation, dDatetimeLogin, TempId)
                                VALUES('{frmLogin.LoginInfo.EmpEmail}', '{frmLogin.LoginInfo.EmpID}', '{frmLogin.LoginInfo.IP}', '{frmLogin.LoginInfo.WS}', CURRENT_TIMESTAMP, '{frmLogin.LoginInfo.TempId}')")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Function
    Public Shared Async Function UpdateLogs() As Task
        Try
            Await ExecuteNonQueryAsync($"UPDATE tlogin_logs SET dDatetimeLastLogin = CURRENT_TIMESTAMP, dLoginDuration = TIME_TO_SEC(TIMEDIFF(CURRENT_TIMESTAMP,dDatetimeLogin)) WHERE TempId = '{frmLogin.LoginInfo.TempId}'")
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
        End Try
    End Function
End Class
