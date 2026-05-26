Public Class Admin

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim back As New frmCAR
        back.Show()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles chShowPass.CheckedChanged
        If chShowPass.Checked = False Then
            txtAdminPass.PasswordChar = "*"
        Else
            txtAdminPass.PasswordChar = ""
        End If
    End Sub



    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
        Panel2.BackColor = Color.FromArgb(150, 25, 18, 19)
    End Sub

    Private Sub Admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'ProjectDBDataSet.Staff' table. You can move, or remove it, as needed.
        Me.StaffTableAdapter.Fill(Me.ProjectDBDataSet.Staff)


    End Sub

    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        Me.StaffBindingSource.MoveFirst()
        Dim intFalse As Integer = 0

        If txtAdminName.Text = txtU_Name.Text And txtAdminPass.Text = txtPassword.Text Then
            If txtAdminName.Text = "" And txtAdminPass.Text = "" Then
                MsgBox("Wrong Username or Password or need to Sign Up First.", 16, "Sign In")
                txtAdminName.Clear()
                txtAdminPass.Clear()
                txtAdminName.Focus()

            Else
                MsgBox("Sign in Successful", 64, "SIgn In")
                Dim go As New StaffRegister
                go.Show()
                Me.Hide()


            End If
        Else
            Do While txtAdminName.Text <> txtU_Name.Text And txtAdminPass.Text <> txtPassword.Text And intFalse < 1000
                Me.StaffBindingSource.MoveNext()
                intFalse += 1
            Loop

            If txtAdminName.Text = txtU_Name.Text And txtAdminPass.Text = txtPassword.Text Then
                If txtAdminName.Text = "" And txtAdminPass.Text = "" Then
                    MsgBox("Wrong Username or Password or need to Sign Up First.", 16, "Sign In")
                    txtAdminName.Clear()
                    txtAdminPass.Clear()
                    txtAdminName.Focus()

                Else
                    MsgBox("Sign In Successful", 64, "Sign In")
                    Dim go As New StaffRegister
                    go.Show()
                    Me.Hide()


                End If
            Else
                MsgBox("Wrong username or password!", 16, "Sign In")

            End If
        End If
    End Sub

End Class