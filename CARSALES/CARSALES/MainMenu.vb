Public Class frmCAR
    Private Sub btnCust_Click(sender As Object, e As EventArgs) Handles btnCust.Click
        Dim go As New frmCustomer
        go.Show()
        Me.Hide()

    End Sub

    Private Sub frmCAR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Enabled = True
        Timer2.Enabled = False
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblWelcome.Visible = True
        Timer1.Enabled = False
        Timer2.Enabled = True

    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        lblWelcome.Visible = False
        Timer1.Enabled = True
        Timer2.Enabled = False
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub btnAdmin_Click(sender As Object, e As EventArgs) Handles btnAdmin.Click
        Dim go As New Admin
        go.Show()
        Me.Hide()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub
End Class
