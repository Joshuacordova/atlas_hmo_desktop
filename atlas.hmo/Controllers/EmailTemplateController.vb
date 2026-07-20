Imports System.Runtime.ExceptionServices
Imports Microsoft.VisualBasic.ApplicationServices

Public Class EmailTemplateController
	Public Shared Sub SaveEmailTemplate(Id As String, templateName As String, subject As String, body As String, Optional title As String = "")
		Try
			If Id <> 0 Then
				DataService.ExecuteNonQuery($"UPDATE temailtemplate SET TemplateName = '{templateName.Param}', Body = '{body.Param}', CreatedDate = '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}', CreatedBy = '{frmLogin.LoginInfo.EmpName}',Subject = '{subject.Param}' WHERE ID = '{Id}'")
			Else
				DataService.ExecuteNonQuery($"INSERT INTO temailtemplate(Name, TemplateName, Subject, Body, CreatedDate, CreatedBy) VALUES('{title.Param}', '{templateName.Param}', '{subject.Param}','{body.Param}', '{Date.Now.ToString("yyyy-MM-dd HH:mm:ss")}', '{frmLogin.LoginInfo.EmpName}')")
			End If
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
		End Try
	End Sub

	Public Shared Function GetTemplateLastId() As String
		Try
			Dim ID As String = String.Empty
			Using dSet As DataSet = DataService.ExecuteQuery("SELECT MAX(ID) AS 'Last_ID' FROM temailtemplate")
				If dSet.Tables(0).Rows.Count <> 0 Then
					Dim dt = dSet.Tables(0).AsEnumerable.FirstOrDefault
					ID = dt("Last_ID").ToString()
				End If
				Return ID
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
		End Try

		Return Nothing
	End Function
	Public Shared Async Function LoadAllTitleName(cboTitle As ComboBox) As Task
		Try
			cboTitle.Items.Clear()
			Using dSet As DataSet = Await DataService.ExecuteQueryAsync($"SELECT Name FROM temailtemplate")
				cboTitle.Items.Add("")
				If dSet.Tables(0).Rows.Count <> 0 Then
					Dim items = dSet.Tables(0).AsEnumerable().Select(Function(d) DirectCast(d(0).ToString(), Object)).ToArray

					cboTitle.Items.AddRange(items)
				End If
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Async Function LoadHtmlSet(title As String) As Task(Of DataSet)
		Try
			Using dEmails As DataSet = Await DataService.ExecuteQueryAsync($"SELECT * FROM temailtemplate WHERE TRIM(Name) = '{title}'")
				Return dEmails
			End Using
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try
	End Function

	Public Shared Function LoadAllTemplates() As DataSet
		Try
			Try
				Using dTemplates As DataSet = DataService.ExecuteQuery("SELECT * FROM temailtemplate")
					Return dTemplates
				End Using
			Catch ex As Exception

			End Try
		Catch ex As Exception
			ExceptionDispatchInfo.Capture(ex).Throw()
			Throw
		End Try

		Return Nothing
	End Function
End Class
