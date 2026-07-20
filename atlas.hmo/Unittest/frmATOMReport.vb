Imports System.ComponentModel
Imports System.IO
Imports atlas.hmo.DataService

Public Class frmATOMReport
    Dim schema As String = ""

    Sub addtables(tbl As List(Of String))

        tbl.Add("tblmsmoaphil")
        tbl.Add("tblmsalaphil")
        tbl.Add("tblmsclark2")
        tbl.Add("tblmsbgcmckinley")
        tbl.Add("tblmsclark2phil")
        tbl.Add("tblmsclark3")
        tbl.Add("tblmsbac1")
        tbl.Add("tblmsbac2")
        tbl.Add("tblmsbag2")
        tbl.Add("tblmsbag1")
        tbl.Add("tblmsbgc")
        tbl.Add("tblmscdo")
        tbl.Add("tblmsceb1phil")
        tbl.Add("tblmsceb2phil")
        tbl.Add("tblmsceb3phil")
        tbl.Add("tblmsceb5link")
        tbl.Add("tblmscebapas")
        tbl.Add("tblmscebarcenas")
        tbl.Add("tblmscebtgu")
        tbl.Add("tblmscebasiatown")
        tbl.Add("tblmscebi3")
        tbl.Add("tblmscebmac")
        tbl.Add("tblmscebnewtown")
        tbl.Add("tblmscebmontage")
        tbl.Add("tblmsdvoabreeza")
        tbl.Add("tblmsdvodamosa")
        tbl.Add("tblmslaguna")
        tbl.Add("tblmslibisecomm")
        tbl.Add("tblmslibisibm")
        tbl.Add("tblmsmakslc")
        tbl.Add("tblmsmakaya")
        tbl.Add("tblmsmakglo")
        tbl.Add("tblmsmoaphil")
        tbl.Add("tblmsmandamega")
        tbl.Add("tblmsmanilaslz")
        tbl.Add("tblmsmckinley")
        tbl.Add("tblmsala1")
        tbl.Add("tblmsala2")
        tbl.Add("tblmsala3")
        tbl.Add("tblmsnaga")
        tbl.Add("tblmspasig")
        tbl.Add("tblmsqcsmnorth")
        tbl.Add("tblmsqceton")
        tbl.Add("tblmsqcmdc")
        tbl.Add("tblmsqcupl")
        tbl.Add("tblmsqcup")
        tbl.Add("tblmsqcupa")
        tbl.Add("tblmsqcupa1")
        tbl.Add("tblmsqcupa2")
        tbl.Add("tblmsqcupa3")
        tbl.Add("tblmsqcyberone")
        tbl.Add("tblmsqcyberwest")
        tbl.Add("tblmsqcexxa")
        tbl.Add("tblmsqcspark")
        tbl.Add("tblmsqctechnolibis")
        tbl.Add("tblmsqcterra")
        tbl.Add("tblmsshawphil")
        tbl.Add("tblmsshawphil1")
        tbl.Add("tblmsshawphil2")
        tbl.Add("tblmsshawphil3")
        tbl.Add("tblmsshawphil4")
        tbl.Add("tblmsval")
        tbl.Add("tblmsqcgiga")
        tbl.Add("tblmsiloilo")
        tbl.Add("tblmswah")
        tbl.Add("tblmsdvoFinance")



    End Sub

    Sub ExportToCSV(data As Data.DataTable, fileName As String)

        Try
            Dim txt As String = ""
            Dim fileloc As String = My.Computer.FileSystem.SpecialDirectories.Desktop & $"\ATOM Report\{fileName}_{DateTime.Now.ToString("MMddyyyy_HHmmss")}.csv"


            If IO.Directory.Exists(My.Computer.FileSystem.SpecialDirectories.Desktop & "\ATOM Report") = True Then
            Else
                IO.Directory.CreateDirectory(My.Computer.FileSystem.SpecialDirectories.Desktop & "\ATOM Report")
            End If



            ' If File.Exists(fileloc) Then

            Using sw As StreamWriter = New StreamWriter(fileloc)

                Dim cols = data.Columns.Cast(Of DataColumn)().[Select](Function(c) c.ColumnName).ToList()

                sw.WriteLine("""" & String.Join(""",""", cols) & """")

                For Each row As DataRow In data.Rows


                    sw.WriteLine("""" & String.Join(""",""", row.ItemArray) & """")
                Next

            End Using
        Catch ex As Exception
            MsgBox(ex.Message, vbObjectError)
        End Try


    End Sub

    Private Sub frmATOMReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Guna2ComboBox1.Items.Add("atlas_star_atom_january_2022")
        Guna2ComboBox1.Items.Add("atlas_star_atom_february_2022")
        Guna2ComboBox1.Items.Add("atlas_star_atom_march_2022")
        Guna2ComboBox1.Items.Add("atlas_star_atom_april_2022")

    End Sub


    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        If Guna2ComboBox1.SelectedItem = Nothing Then
            Throw New Exception("Please select Schema")
        End If

        Guna2Button1.Text = "Generating..."
        Guna2Button1.Enabled = False
        schema = Guna2ComboBox1.SelectedItem


        BackgroundWorker1.RunWorkerAsync()
    End Sub


    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Try


            Dim month As String = ""
            Dim tables As List(Of String) = New List(Of String)
            Dim counter = 0
            addtables(tables)

            Invoke(Sub()
                       Guna2HtmlLabel1.Text = $"0/{tables.Count}"
                   End Sub)


            Dim mainTable As New Data.DataTable

            Select Case schema
                Case "atlas_star_atom_january_2022"
                    month = "January"
                Case "atlas_star_atom_february_2022"
                    month = "February"
                Case "atlas_star_atom_march_2022"
                    month = "March"
                Case "atlas_star_atom_april_2022"
                    month = "April"
            End Select


            For Each t As String In tables
                Try
                    Dim data As DataSet = ExecuteQuery($"select dd.*,tt.dEmployeeType from (select 
                                        msc.dEmployeeID as  `Employee ID`, 
                                        msc.dEmployeeName as `Employee Name`, 
                                        msc.dClient as `Program`, 
                                        msc.dTLID as `TL ID`,
                                        msc.dTLName as `TL Name`,
                                        msc.dOMID as `OM 1 - ID`,
                                        msc.dOMName as `OM 1 - Name`,
                                        msc.dOM2ID as `OM 2 - ID`, 
                                        msc.dOM2Name as `OM 2 - Name`,
                                        msc.dProgramStartdt as `Hire Date` ,
                                        msc.dSite,
                                        msc.dClient,
                                        msc.dYear,
                                        msc.dMonth as `Month`
                                        ,sum(`Unplanned Absent Hours`) as`Unplanned Absent Hours`
                                        ,sum(`Tardy Hours`) as `Tardy Hours`
                                        ,sum(`Undertime Hours`) as `Undertime Hours`
                                        ,sum(`Scheduled Hours`) as `Scheduled Hours`
                                        from
                                        (select distinct ms.dMonth, ms.dYear, ms.dClient, ms.dLob, ms.dHG, ms.dSite,ms.dEmployeeID, ms.dEmployeeName,
                                            ms.dTLID, ms.dTLName, ms.dOMID,ms.dOMName, ms.dOM2ID, ms.dOM2Name, ms.dProgramStartdt
                                            ,(case when dmetric = 'Undertime Hours' then CAST(dScore as CHAR(50)) else '0' end) as `Undertime Hours`
                                            ,(case when dmetric = 'Scheduled Hours' then CAST(dScore as CHAR(50)) else '0' end) as `Scheduled Hours`
                                            ,(case when dmetric = 'Tardy Hours' then CAST(dScore as CHAR(50)) else '0' end)  as `Tardy Hours`
                                            ,(case when dmetric = 'Unplanned Absent Hours' then CAST(dScore as CHAR(50)) else '0' end) as `Unplanned Absent Hours`
                                            from `{schema}`.`{t}` ms
                                            where ms.dYear='2022' and ms.dMonth='{month}'
                                        ) msc 
                                        group by msc.dMonth, msc.dYear, msc.dClient, msc.dLob, msc.dHG,
                                        msc.dSite, msc.dEmployeeID, msc.dEmployeeName
                                        order by msc.dSite,
                                        msc.dClient,
                                        msc.dLob,
                                        msc.dHG,
                                        msc.dEmployeeID) dd 
                                        left join (select * from `{schema}`.tblemployeetype where dMonth='{month}' and dYear = '2022') tt on tt.dEmployeeID = dd.`Employee ID` and tt.dSite = dd.dSite and tt.dClient = dd.dClient")

                    mainTable.Merge(data.Tables(0))


                    Invoke(Sub()

                               ListBox2.Items.Add($"{t} - done")
                               counter += 1
                               Guna2HtmlLabel1.Text = $"{counter}/{tables.Count}"
                           End Sub)

                Catch ex As Exception
                    If Not ex.Message.Contains("doesn't exist") Then
                        Throw ex
                    Else
                        Invoke(Sub()
                                   ListBox1.Items.Add($"Invalid table - {t}")
                               End Sub)

                    End If
                End Try

            Next
            ExportToCSV(mainTable, schema)

        Catch ex As Exception
            MsgBox(ex.Message, vbObjectError)
            Guna2Button1.Text = "Generating"
            Guna2Button1.Enabled = True
        End Try

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Guna2Button1.Text = "Generating"
        Guna2Button1.Enabled = True

        MsgBox("Done", vbInformation, "Generate report")
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged

    End Sub

    Private Sub Guna2ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Guna2ComboBox1.SelectedIndexChanged
        ListBox1.Items.Clear()
    End Sub
End Class