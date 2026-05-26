Public Class frmChoices

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim back As New frmCustomer
        back.Show()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        Panel1.BackColor = Color.FromArgb(140, 39, 52, 68)
    End Sub

    Private Sub btnToyota_Click(sender As Object, e As EventArgs) Handles btnToyota.Click
        Dim cl As New CarList
        cl.Show()
        Me.Hide()
    End Sub

    Private Sub btnHonda_Click(sender As Object, e As EventArgs) Handles btnHonda.Click
        Dim cl As New CarList2
        cl.Show()
        Me.Hide()
    End Sub

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub
End Class