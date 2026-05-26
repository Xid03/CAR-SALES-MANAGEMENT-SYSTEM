Public Class Payment2
    Private Sub btnAdd_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Payment2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'ProjectDBDataSet.Payment' table. You can move, or remove it, as needed.
        Me.PaymentTableAdapter.Fill(Me.ProjectDBDataSet.Payment)

    End Sub

    Private Sub txtAdditional2_TextChanged(sender As Object, e As EventArgs) Handles txtAdditional2.TextChanged

    End Sub

    Private Sub btnAdd2_Click(sender As Object, e As EventArgs) Handles btnAdd2.Click
        Me.PaymentBindingSource.AddNew()

        Dim dblTotalAdditional As Double
        Dim dblTotalTax As Double
        Dim dblTotalPrice As Double
        Dim dblTotalPayment As Double

        dblTotalPrice = dblTotalAdditional + price

        dblTotalTax = (dblTotalPrice * 0.1)
        txtTax2.Text = dblTotalTax

        'call funtion
        dblTotalPayment = calcPayment(dblTotalPrice, dblTotalTax)
        txtTotalPayment2.Text = dblTotalPayment

        'call sub procedure
        DisplayPrice(dblTotalPrice)


        tax = dblTotalTax
        totalAmount = dblTotalPayment
        btnConfirm2.Visible = True
        btnAdd2.Visible = False
    End Sub

    'sub procedure
    Private Sub DisplayPrice(ByVal dblPrice As Double)
        txtVehiclePrice2.Text = dblPrice
        txtAdditional2.Text = totalAdditional
    End Sub

    'sub function
    Private Function calcPayment(ByVal dblTotalPrice As Double, ByVal dblTotalTax As Double)

        Dim dblTotalPayment As Double

        dblTotalPayment = dblTotalPrice + dblTotalTax

        Return dblTotalPayment

    End Function

    Private Sub btnConfirm2_Click(sender As Object, e As EventArgs) Handles btnConfirm2.Click
        Me.Validate()
        Me.PaymentBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.ProjectDBDataSet)
        MessageBox.Show("Data has been insert successfully")
        Dim go As New Receipt
        go.Show()
        Me.Hide()

        fullname = txtFullName2.Text
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
        GroupBox1.BackColor = Color.FromArgb(100, 25, 18, 19)
    End Sub

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim go As New CarList2
        go.Show()
    End Sub
End Class