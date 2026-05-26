Public Class Receipt
    Dim g, mg As Graphics
    Dim bmp As Bitmap

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)
        Timer1.Enabled = True

    End Sub

    Private Sub Label14_Click(sender As Object, e As EventArgs) Handles lblDate.Click
        lblDate.Visible = False
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        lblName.Visible = True
        lblName.Text = fullname

        lblBrands.Visible = True
        lblBrands.Text = brand

        lblModels.Visible = True
        lblModels.Text = model

        lblTaxs.Visible = True
        lblTaxs.Text = tax.ToString("C2")

        lblTotalPayments.Visible = True
        lblTotalPayments.Text = totalAmount.ToString("C2")

        lblDate.Visible = True
        lblDate.Text = Date.Now.ToString("dd MMM yyyy")

        grbReceipt.Visible = True
    End Sub

    Private Sub Receipt_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PrintToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintToolStripMenuItem.Click
        g = CreateGraphics()
        bmp = New Bitmap(Size.Width, Size.Height, g)
        mg = Graphics.FromImage(bmp)
        mg.CopyFromScreen(Location.X, Location.Y, -300, -100, Size)
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        e.Graphics.DrawImage(bmp, 0, 0)
    End Sub
End Class