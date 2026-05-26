Imports System.Data.OleDb
Imports System.Data

Public Class frmCustomer

    Private Sub llReg_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim ob As New frmRegister
        ob.Show()
        Me.Hide()

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        Me.Close()
        Dim back As New frmCAR
        back.Show()

    End Sub


    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles pnlLogin.Paint
        pnlLogin.BackColor = Color.FromArgb(140, 39, 52, 68)

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim bck As New frmCAR
        bck.Show()
    End Sub


    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles chShowPass.CheckedChanged
        If chShowPass.Checked = False Then
            txtPassword.PasswordChar = "*"
        Else
            txtPassword.PasswordChar = ""
        End If
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked


        Dim go As New frmRegister
        go.Show()
        Me.Hide()



        frmRegister.UserBindingSource.AddNew()



    End Sub


    Private Sub frmCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'ProjectDBDataSet.User' table. You can move, or remove it, as needed.
        Me.UserTableAdapter.Fill(Me.ProjectDBDataSet.User)

    End Sub

    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        Dim intFalse As Integer = 0
        Me.UserBindingSource.MoveFirst()

        If txtUsername.Text = txtUserLogin.Text And txtPassword.Text = txtPassLogin.Text Then
            If txtUsername.Text = "" And txtPassword.Text = "" Then
                MsgBox("Wrong Username or Password or need to Sign Up First.", 16, "Sign In")
                txtUsername.Clear()
                txtPassword.Clear()
                txtUsername.Focus()

            Else
                MsgBox("Sign in Successful", MsgBoxStyle.Information, "Sign In")
                Dim go As New frmChoices
                go.Show()
                Me.Hide()

            End If
        Else
            Do While txtUsername.Text <> txtUserLogin.Text And txtPassword.Text <> txtPassLogin.Text And intFalse < 1000
                Me.UserBindingSource.MoveNext()
                frmRegister.UserBindingSource.MoveNext()
                intFalse += 1
            Loop


            If txtUsername.Text = txtUserLogin.Text And txtPassword.Text = txtPassLogin.Text Then
                If txtUsername.Text = "" And txtPassword.Text = "" Then
                    MsgBox("Wrong Username or Password or need to Sign Up First.", 16, "Sign In")
                    txtUsername.Clear()
                    txtPassword.Clear()
                    txtUsername.Focus()

                Else
                    MsgBox("Successfully Login", 64, "Login")
                    Dim go As New frmChoices
                    go.Show()
                    Me.Hide()

                End If

            Else
                MsgBox("Wrong username or password!", 16, "Sign In")
            End If
        End If

    End Sub
End Class