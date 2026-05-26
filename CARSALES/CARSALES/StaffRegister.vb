Public Class StaffRegister
    Private Sub StaffRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'ProjectDBDataSet.Staff' table. You can move, or remove it, as needed.
        Me.StaffTableAdapter.Fill(Me.ProjectDBDataSet.Staff)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Me.StaffBindingSource.AddNew()
        btnVerifyPosition.Visible = True
        btnAdd.Visible = False
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Me.Validate()
        Me.StaffBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.ProjectDBDataSet)
        MessageBox.Show("Register successfully")

        staffName = txtStaffName.Text
        staffPhoneNum = txtPhoneNum.Text
        staffGender = cboGender.Text
        staffEmail = txtEmail.Text


    End Sub

    Private Sub btnVerifyPosition_Click(sender As Object, e As EventArgs) Handles btnVerifyPosition.Click

        staffPosition = txtPosition.Text

        If staffPosition.ToUpper() = "ADMIN" Then
            txtUsername.Visible = True
            txtPassword.Visible = True
            lblPassword.Visible = True
            lblUsername.Visible = True
        End If

        btnSave.Visible = True
        btnVerifyPosition.Visible = False
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim BACK As New Admin
        BACK.Show()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        Dim go As New Report
        go.Show()
        Me.Hide()
    End Sub

    Private Sub grb_Enter(sender As Object, e As EventArgs) Handles grbStaffReg.Enter
        grbStaffReg.BackColor = Color.FromArgb(250, 39, 52, 68)
    End Sub

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub
End Class