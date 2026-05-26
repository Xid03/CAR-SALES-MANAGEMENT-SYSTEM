Public Class Payment

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
        GroupBox1.BackColor = Color.FromArgb(100, 25, 18, 19)



    End Sub

    Private Sub Payment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'ProjectDBDataSet.Payment' table. You can move, or remove it, as needed.
        Me.PaymentTableAdapter.Fill(Me.ProjectDBDataSet.Payment)




    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs)

        btnConfirm.Visible = True
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        Me.Validate()
        Me.PaymentBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.ProjectDBDataSet)
        MessageBox.Show("Data has been insert successfully")
        Dim go As New Receipt
        go.Show()
        Me.Hide()

        fullname = txtFullName.Text
    End Sub

    Private Sub btnAdd_Click_1(sender As Object, e As EventArgs) Handles btnAdd.Click
        Me.PaymentBindingSource.AddNew()

        Dim dblTotalAdditional As Double
        Dim dblTotalTax As Double
        Dim dblTotalPrice As Double
        Dim dblTotalPayment As Double

        dblTotalPrice = dblTotalAdditional + price

        dblTotalTax = (dblTotalPrice * 0.1)
        txtTax.Text = dblTotalTax

        'call function
        dblTotalPayment = calcPayment(dblTotalPrice, dblTotalTax)
        txtTotalPayment.Text = dblTotalPayment

        'call sub procedure
        DisplayPrice(dblTotalPrice)


        tax = dblTotalTax
        totalAmount = dblTotalPayment
        btnConfirm.Visible = True
        btnAdd.Visible = False

    End Sub

    'sun procedure
    Private Sub DisplayPrice(ByVal dblPrice As Double)
        txtVehiclePrice.Text = dblPrice
        txtAdditional.Text = totalAdditional
    End Sub

    'sub function
    Private Function calcPayment(ByVal dblTotalPrice As Double, ByVal dblTotalTax As Double)

        Dim dblTotalPayment As Double

        dblTotalPayment = dblTotalPrice + dblTotalTax

        Return dblTotalPayment

    End Function

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim go As New CarList
        go.Show()
    End Sub
End Class