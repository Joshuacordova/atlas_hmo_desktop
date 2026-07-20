Imports atlas.hmo.UtilityService
Imports atlas.hmo.LoggerService
Imports atlas.hmo.MemberRecordController
Imports System.Threading

Public Class frmMemberRecord
    Dim memberRecord As DataSet
    Dim EmpNo, StartDate, EndDate, Status As String
    Private Sub frmMemberRecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Size = SubFormSize

        subFormBodyPanel.Anchor = AnchorStyles.Right + AnchorStyles.Left + AnchorStyles.Bottom + AnchorStyles.Top
        subFormHeaderPanel.Anchor = AnchorStyles.Right + AnchorStyles.Left + AnchorStyles.Top

        subFormBodyPanel.Location = SubFormBodyPanelLocation
        subFormHeaderPanel.Location = SubFormHeaderPanelLocation

        subFormBodyPanel.Size = SubFormBodyPanelSize
        subFormHeaderPanel.Size = SubFormHeaderPanelSize

        Dim header As frmHeader = New frmHeader
        header.Anchor = AnchorStyles.Right + AnchorStyles.Left
        header.TopLevel = False
        header.lblHeaderTitle.Text = Me.Text
        subFormHeaderPanel.Controls.Add(header)

        MemberTab.ItemSize = New Size(150, 30)
        header.Show()
        dgMemberRecord.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light

        dgMemberRecord.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgMemberRecord.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
        dgMemberRecord.ThemeStyle.HeaderStyle.ForeColor = Color.White

        cboStatus.Items.Add("")
        cboStatus.Items.Add("Active")
        cboStatus.Items.Add("Inactive")
        cboStatus.Items.Add("Attrited")

    End Sub

    Private Sub LoadMemberRecordAsync()
        Try
            memberRecord = LoadMemberRecord(EmpNo, StartDate, EndDate, Status)
            Invoke(Sub()
                       dgMemberRecord.DataSource = memberRecord.Tables(0)
                       HideColumns()
                       If dgMemberRecord.Rows.Count = 0 Then
                           MsgBox("No Records Found", vbInformation, "Member Records")
                       End If
                       MemberTab.TabPages(0).Text = $"Member Records({dgMemberRecord.Rows.Count})"
                   End Sub)

        Catch ex As Exception
            ExceptionLog(ex)
        Finally
            Invoke(Sub()
                       frmMain.CloseStatus()
                   End Sub)
        End Try
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            EmpNo = txtEmpNo.Text
            StartDate = txtStartDate.Value.ToString
            EndDate = txtEndDate.Value.ToString
            Status = cboStatus.Text

            frmMain.ShowStatus("Loading...")
            RunInAsync(New Thread(AddressOf LoadMemberRecordAsync))
        Catch ex As Exception

            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub HideColumns()
        Try
            With dgMemberRecord
                .RowHeadersVisible = False
                .Columns(0).HeaderCell.Value = "Unique ID"
                .Columns(1).HeaderCell.Value = "Employee No"
                .Columns(2).HeaderCell.Value = "Policy No"
                .Columns(3).HeaderCell.Value = "Card No"
                .Columns(4).HeaderCell.Value = "Last Name"
                .Columns(5).HeaderCell.Value = "First Name"
                .Columns(6).HeaderCell.Value = "Middle Name"
                .Columns(25).HeaderCell.Value = "Extension"
                .Columns(26).HeaderCell.Value = "Relationship"
                .Columns(27).HeaderCell.Value = "Member Type"
                .Columns(28).HeaderCell.Value = "Status"
                .Columns(29).HeaderCell.Value = "Total premium for deductions"
                .Columns(30).HeaderCell.Value = "Total prorated premium per annum"
                .Columns(31).HeaderCell.Value = "Total company paid amount"
            End With

            With dgMemberRecord
                .RowHeadersVisible = False
                .Columns(29).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                .Columns(30).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                .Columns(31).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With

            dgMemberRecord.Columns("Gender").Visible = False
            dgMemberRecord.Columns("BirthDate").Visible = False
            dgMemberRecord.Columns("CivilStatus").Visible = False
            dgMemberRecord.Columns("EmployeeEmail").Visible = False
            dgMemberRecord.Columns("SupervisorEmail").Visible = False
            dgMemberRecord.Columns("Rank").Visible = False
            dgMemberRecord.Columns("AssignmentCategory").Visible = False
            dgMemberRecord.Columns("DateHired").Visible = False
            dgMemberRecord.Columns("RegDate").Visible = False
            dgMemberRecord.Columns("PlanDesignGroupId").Visible = False
            dgMemberRecord.Columns("DateReported").Visible = False
            dgMemberRecord.Columns("EnrolledBy").Visible = False
            dgMemberRecord.Columns("BranchCode").Visible = False
            dgMemberRecord.Columns("CurrentEntity").Visible = False
            dgMemberRecord.Columns("DateEndorsedToMaxicare").Visible = False
            dgMemberRecord.Columns("DateReceivedFromMaxicare").Visible = False
            dgMemberRecord.Columns("UEFRemarksEndorsment").Visible = False
            dgMemberRecord.Columns("Location").Visible = False

            dgMemberRecord.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml(GridThemeColor)
            dgMemberRecord.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml(GridThemeColor)
            dgMemberRecord.ThemeStyle.HeaderStyle.ForeColor = Color.White
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs)

        Me.txtStartDate.CustomFormat = String.Empty
        Me.txtStartDate.Format = DateTimePickerFormat.Custom
    End Sub

    Private Sub txtStartDate_ValueChanged(sender As Object, e As EventArgs)
        Me.txtStartDate.CustomFormat = ""
        Me.txtStartDate.Format = DateTimePickerFormat.Custom
    End Sub

    Private Sub dgMemberRecord_CellDoubleClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles dgMemberRecord.CellDoubleClick
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgMemberRecord.Rows(e.RowIndex)
                frmMemberDetails.txtlname.Text = row.Cells("LastName").Value.ToString
                frmMemberDetails.txtfname.Text = row.Cells("FirstName").Value.ToString
                frmMemberDetails.txtmname.Text = row.Cells("MiddleName").Value.ToString
                frmMemberDetails.txtgender.Text = row.Cells("Gender").Value.ToString
                frmMemberDetails.txtmembertype.Text = row.Cells("MemberType").Value.ToString
                frmMemberDetails.txtbday.Text = row.Cells("BirthDate").Value.ToString
                frmMemberDetails.txtrelationship.Text = row.Cells("Relationship").Value.ToString
                frmMemberDetails.txtcstatus.Text = row.Cells("CivilStatus").Value.ToString
                frmMemberDetails.txtuniqueid.Text = row.Cells("UniqueId").Value.ToString
                frmMemberDetails.txtpolicyno.Text = row.Cells("PolicyNo").Value.ToString
                frmMemberDetails.txtcardno.Text = row.Cells("CardNo").Value.ToString
                frmMemberDetails.txtemployno.Text = row.Cells("EmployeeNo").Value.ToString
                frmMemberDetails.txtemployeeemail.Text = row.Cells("EmployeeEmail").Value.ToString
                frmMemberDetails.txtsupervisoremail.Text = row.Cells("SupervisorEmail").Value.ToString
                frmMemberDetails.txtrank.Text = row.Cells("Rank").Value.ToString
                frmMemberDetails.txtassignmentcategory.Text = row.Cells("AssignmentCategory").Value.ToString
                frmMemberDetails.txtdatehired.Text = row.Cells("DateHired").Value.ToString
                frmMemberDetails.txtdateregular.Text = row.Cells("RegDate").Value.ToString
                frmMemberDetails.txtplandesigngroupid.Text = row.Cells("PlanDesignGroupId").Value.ToString
                frmMemberDetails.txtdatereported.Text = row.Cells("DateReported").Value.ToString
                frmMemberDetails.txtenrolledby.Text = row.Cells("EnrolledBy").Value.ToString
                frmMemberDetails.txtStatus.Text = row.Cells("Status").Value.ToString
                frmMemberDetails.txtbranchcode.Text = row.Cells("BranchCode").Value.ToString
                frmMemberDetails.txtcurrententity.Text = row.Cells("CurrentEntity").Value.ToString
                frmMemberDetails.txtdateendorsedtomaxicare.Text = row.Cells("DateEndorsedToMaxicare").Value.ToString
                frmMemberDetails.txtdatereceivedfrommaxicare.Text = row.Cells("DateReceivedFromMaxicare").Value.ToString
                frmMemberDetails.txtuefremarksendorsement.Text = row.Cells("UEFRemarksEndorsment").Value.ToString
                frmMemberDetails.txtlocation.Text = row.Cells("Location").Value.ToString
            End If

            frmMemberDetails.ShowDialog()
        Catch ex As Exception
            ExceptionLog(ex)
        End Try
    End Sub
End Class