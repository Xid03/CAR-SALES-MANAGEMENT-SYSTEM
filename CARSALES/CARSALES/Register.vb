

Public Class frmRegister

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim bk As New frmCustomer
        bk.Show()
    End Sub

    Private Sub lblGoSignIn_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblGoSignIn.LinkClicked
        Dim Sign As New frmCustomer
        Sign.Show()
        Me.Hide()
    End Sub



    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles pnlReg.Paint
        pnlReg.BackColor = Color.FromArgb(140, 15, 15, 15)
    End Sub

    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        MessageBox.Show("Data has been register successfully")
        Dim go As New frmCustomer
        go.Show()
        Me.Close()




    End Sub

    Private Sub LoginBindingSource_CurrentChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub

    Private Sub frmRegister_Load(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtFName_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub frmRegister_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load

        'TODO: This line of code loads data into the 'ProjectDBDataSet.User' table. You can move, or remove it, as needed.
        Me.UserTableAdapter.Fill(Me.ProjectDBDataSet.User)

    End Sub


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        btnSignUp.Show()
        Me.Validate()
        Me.UserBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.ProjectDBDataSet)

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Me.UserBindingSource.AddNew()
    End Sub

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub
End Class