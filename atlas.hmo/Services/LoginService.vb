Imports System.Configuration
Imports System.Deployment.Application
Imports System.DirectoryServices
Imports System.Net
Imports System.Runtime.ExceptionServices
Imports atlas.hmo.DataService
Imports atlas.hmo.LoggerService

Public Class LoginService

    Public Shared Function GetLoginInfo(nt As String) As LoginInfoModel

        Try
            Control.CheckForIllegalCrossThreadCalls = False

            Dim info As New LoginInfoModel With {
                .IP = CType(Dns.GetHostByName(Dns.GetHostName()).AddressList.GetValue(0), IPAddress).ToString,
                .WS = Environ("computername")
            }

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
      ,sup.[Supervisor_PSHRID] as 'xSupervisor_PSHRID'
      ,sup.[Supervisor_Name]   as 'xSupervisor_Name'
      ,sup.[Supervisor_Email]  as 'xSupervisor_Email'
      ,a.[HR_Effective_Date]
      ,a.[hR_Dept_ID]
      ,a.[CVGUPN]
 ,[Project_Name]
  FROM [EmployeeCentral].[dbo].[EDW_Master_CVG] a
left join (
            SELECT [PSHRID]
            ,[Supervisor_PSHRID]
            ,[Supervisor_Name]
            ,[Supervisor_Email]
            ,[HR_Effective_Date]
        FROM [EmployeeCentral].[dbo].[EDW_Master_CVG]) sup on sup.[PSHRID] = a.[Supervisor_PSHRID]
WHERE a.[CNX_LAN_ID] = '{LCase(nt)}'")

            If fromEDW.Tables(0).Rows.Count >= 1 Then
                For Each d As DataRow In fromEDW.Tables(0).Rows

                    info.EmpID = d.Item("PSHRID").ToString
                    info.EmpName = $"{d.Item("First_Name")} {d.Item("Last_Name")}"
                    info.EmpEmail = d.Item("CVG_Email").ToString
                    info.EmpSite = d.Item("Location").ToString
                    info.Role = d.Item("Job_Title").ToString
                    info.SupID = d.Item("Supervisor_PSHRID").ToString
                    info.SupName = d.Item("supervisor_name").ToString
                    info.SupEmail = d.Item("Supervisor_Email").ToString
                    info.Program = d.Item("Project_Name").ToString
                    info.OMID = d.Item("xSupervisor_PSHRID").ToString
                    info.OMName = d.Item("xSupervisor_Name").ToString
                    info.OMEmail = d.Item("xSupervisor_Email").ToString

                    info.AgentFlag = d.Item("Agent_Flag").ToString

                Next

                fromEDW.Dispose()
                fromEDW.Clear()

                Return info
            Else
                Return New LoginInfoModel
            End If


        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function

    Public Shared Function GetUserAccess(sso As String) As UserType

        Try
            Dim access = ExecuteQuery($"Select * from tuser where TRIM(sso) = '{sso.Trim}'")
            If access.Tables(0).Rows.Count = 0 Then
                Return New UserType
            Else
                Dim userType As UserType = New UserType
                For Each c In access.Tables(0).Rows
                    userType.SSO = c("sso").ToString
                    userType.UserType = c("user_type").ToString
                    Exit For
                Next

                Return userType
            End If

        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try

    End Function


    Public Shared Function SearchFromLDAP(sso As String, pass As String) As Boolean

        Try
            Dim Searcher As New DirectorySearcher(New DirectoryEntry("LDAP://concentrix.com", sso, pass, AuthenticationTypes.Secure)) With {
                .SearchScope = SearchScope.OneLevel
            }

            Return Not (Searcher.FindOne Is Nothing)

        Catch ex As Exception
            If ex.Message = "The user name or password is incorrect." & vbCrLf Then
                Return False
            Else
                ExceptionDispatchInfo.Capture(ex).Throw()
                Throw
            End If
        End Try


    End Function

    Public Shared Sub SharedFolderConnection(sso As String, pass As String)

        Dim procInfo As New ProcessStartInfo
        Dim proc As New Process
        Try


            procInfo.FileName = "net"
            procInfo.Arguments = $"use {ConfigurationManager.AppSettings("atlas_shared_folder".ToString())} /USER:" & sso & " " & pass
            procInfo.WindowStyle = ProcessWindowStyle.Hidden
            procInfo.CreateNoWindow = True
            proc.StartInfo = procInfo
            proc.Start()
            proc.WaitForExit(15000)

        Catch ex As Exception

            If ex.Message.ToString = "" Then

                procInfo.FileName = "net"
                procInfo.Arguments = $"use {ConfigurationManager.AppSettings("atlas_shared_folder_ipbase".ToString())} /USER:" & sso & " " & pass
                procInfo.WindowStyle = ProcessWindowStyle.Hidden
                procInfo.CreateNoWindow = True
                proc.StartInfo = procInfo
                proc.Start()
                proc.WaitForExit(15000)

            Else
                ExceptionDispatchInfo.Capture(ex).Throw()
                Throw
            End If

        End Try

    End Sub

    Public Shared Function AppVersion() As String

        If Debugger.IsAttached = False Then
            Return ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString
        Else
            Return "Debug Mode"
        End If


    End Function


    Public Shared Function EmailCount() As String
        Try
            Dim count As String = "0"

            Dim email = ExecuteQuery("SELECT COUNT(*) AS 'EmailCount' FROM temailqueues WHERE IsSend = 0 AND ScheduledDate IS NULL")
            Dim info = email.Tables(0).AsEnumerable.FirstOrDefault
            count = $"{info("EmailCount").ToString.Trim}"
            Return count
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

    Public Shared Function SchedEmailCount() As String
        Try
            Dim count As String = "0"

            Dim email = ExecuteQuery("SELECT COUNT(*) AS 'EmailCount' FROM temailqueues WHERE IsSend = 0 AND ScheduledDate IS NOT NULL")
            Dim info = email.Tables(0).AsEnumerable.FirstOrDefault
            count = $"{info("EmailCount").ToString.Trim}"
            Return count
        Catch ex As Exception
            ExceptionDispatchInfo.Capture(ex).Throw()
            Throw
        End Try
    End Function

End Class
