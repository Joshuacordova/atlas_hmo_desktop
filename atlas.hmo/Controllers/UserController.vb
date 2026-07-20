Imports System.Runtime.ExceptionServices
Imports System.Text
Imports atlas.hmo.DataService

Public Class UserController
    Public Shared Async Function SaveUserAccountInfo() As Task
        Try
            Dim execQuery As New StringBuilder
            If UserModel.ID <> 0 Then
                execQuery.AppendLine($"UPDATE tuser SET empid='{UserModel.EmpNo}', lastname='{UserModel.LastName}', firstname='{UserModel.FirstName}', sso ='{UserModel.SSO}',
                    designation='{UserModel.Designation}', user_type='{UserModel.UserType}', added_by = '{frmLogin.LoginInfo.EmpName}', date_created = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}' WHERE ID = '{UserModel.ID}'")

            Else
                execQuery.AppendLine($"INSERT INTO tuser(empid, lastname, firstname, designation, user_type, sso, added_by, date_created) 
                    VALUES ('{UserModel.EmpNo}', '{UserModel.LastName}', '{UserModel.FirstName}', '{UserModel.Designation}', '{UserModel.UserType}', '{UserModel.SSO}', '{frmLogin.LoginInfo.EmpName}', '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}')")
            End If
            Await ExecuteNonQueryAsync(execQuery.ToString())
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
    Public Shared Function GetUserSSOInfo(empNo As String) As String
        Try
            Dim SSoEmail As String = String.Empty
            Dim fromEDW As DataSet = MSSQLExecuteQuery($"
              SELECT a.[PSHRID]
      ,a.[Last_Name]
      ,a.[First_Name]
      ,a.[Project_Name]
      ,a.[Client_Name]
      ,a.[Program_Name]
      ,a.[Agent_Flag]
      ,a.[Job_Title]
      ,a.[CVG_Email]
      ,a.[STR_Email]
      ,a.[Start_Date]
      ,a.[Location]
      ,a.[Supervisor_PSHRID]
      ,a.[Supervisor_Name]
      ,a.[Supervisor_Email]
      ,a.[HR_Effective_Date]
      ,a.[hR_Dept_ID]
      ,a.[CVGUPN]
      ,[Project_Name]
  FROM [EmployeeCentral].[dbo].[EDW_Master_CVG] a WHERE PSHRID = '{empNo}'")
            If fromEDW.Tables(0).Rows.Count >= 1 Then
                For Each d As DataRow In fromEDW.Tables(0).Rows
                    SSoEmail = d.Item("CVG_Email").ToString
                Next

                fromEDW.Dispose()
                fromEDW.Clear()
            End If

            Return SSoEmail
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
    Public Shared Async Function CheckExistingAccount(empNo As String) As Task(Of Boolean)
        Try
            Dim getExisting As DataSet = Await ExecuteQueryAsync($"SELECT * FROM tuser WHERE empid='{empNo}'")

            If getExisting.Tables(0).Rows.Count <> 0 Then
                Return True
            End If

            Return False
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Async Function LoadUserAccount(empNo As String, uType As String) As Task(Of DataSet)
        Try
            Dim loadAccount As DataSet = Await ExecuteQueryAsync($"
            SELECT 
            id,
			empid,
			lastname,
			firstname,
			designation,
			user_type,
			sso
			FROM tuser WHERE user_type = '{uType}' AND empid LIKE '%{empNo}%'")
            Return loadAccount
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Async Function CountAdministrator(uType) As Task(Of Integer)
        Try
            Dim countAdmin As Integer
            Dim getAdmin As DataSet = Await ExecuteQueryAsync($"SELECT COUNT(*) AS 'countAdmin' FROM tuser WHERE user_type LIKE '%{uType}%'")
            If getAdmin.Tables(0).Rows.Count <> 0 Then
                For Each d As DataRow In getAdmin.Tables(0).Rows
                    countAdmin = Convert.ToInt32(d.Item("countAdmin").ToString)
                Next
            End If

            Return countAdmin
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function
End Class
