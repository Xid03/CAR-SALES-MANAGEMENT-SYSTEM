Public Class CarList


    Private Sub radToyotaCo_CheckedChanged(sender As Object, e As EventArgs) Handles radToyota1.CheckedChanged
        radToyota1.Visible = True
        picToyota1.Visible = True
        picToyota2.Visible = False
        picToyota3.Visible = False

    End Sub

    Private Sub radToyota2_CheckedChanged(sender As Object, e As EventArgs) Handles radToyota2.CheckedChanged
        picToyota1.Visible = False
        radToyota2.Visible = True
        picToyota2.Visible = True
        picToyota3.Visible = False
    End Sub

    Private Sub radToyota3_CheckedChanged(sender As Object, e As EventArgs) Handles radToyota3.CheckedChanged

        picToyota2.Visible = False
        radToyota3.Visible = True
        picToyota3.Visible = True
        picToyota1.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
        Dim back As New frmChoices
        back.Show()
    End Sub

    Private Sub pnlChoice_Paint(sender As Object, e As PaintEventArgs) Handles pnlChoice.Paint
        pnlChoice.BackColor = Color.FromArgb(140, 15, 15, 15)
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click


        Dim dblPrice As Double
        Dim transmission As String = ""
        Dim dblAdditionalPrice As Double = 0
        Dim dblTotalAdditional As Double = 0

        ' Dim frmPayment As New Payment
        brand = "Toyota"

        If radToyota1.Checked = True Then

            model = "Toyota Corolla Altis 1.8 G"
            If cboTrans.SelectedItem = "Auto" Then
                transmission = "Automatic"
                dblPrice = 91400
            ElseIf cboTrans.SelectedItem = "Manual" Then
                transmission = "Manual"
                dblPrice = 85000
            End If

        ElseIf radToyota2.Checked = True Then

            model = "Toyota Vios 1.5 E"
            If cboTrans.SelectedItem = "Auto" Then
                transmission = "Automatic"
                dblPrice = 69400
            ElseIf cboTrans.SelectedItem = "Manual" Then
                transmission = "Manual"
                dblPrice = 62100
            End If

        ElseIf radToyota3.Checked = True Then

            model = "Toyota Harrier 2.0 Luxury"
            If cboTrans.SelectedItem = "Auto" Then
                transmission = "Automatic"
                dblPrice = 196400
            ElseIf cboTrans.SelectedItem = "Manual" Then
                transmission = "Manual"
                dblPrice = 185000
            End If

        End If

        lstInfo.Visible = True
        lstInfo.Items.Add("Model: " & model)
        lstInfo.Items.Add("Transmission type: " & transmission)
        lstInfo.Items.Add("Original Price: RM" & dblPrice)


        If chTinted.Checked = True Then
            dblAdditionalPrice = 120
            dblPrice = dblPrice + 120
            dblTotalAdditional = dblTotalAdditional + dblAdditionalPrice
        End If



        If chSlippery.Checked = True Then
            dblAdditionalPrice = 1200
            dblPrice = dblPrice + 1200
            dblTotalAdditional = dblTotalAdditional + dblAdditionalPrice
        End If


        If chSpoiler.Checked = True Then
            dblAdditionalPrice = 50
            dblPrice = dblPrice + 50
            dblTotalAdditional = dblTotalAdditional + dblAdditionalPrice
        End If



        If chInCar.Checked = True Then
            dblAdditionalPrice = 200
            dblPrice = dblPrice + 200
            dblTotalAdditional = dblTotalAdditional + dblAdditionalPrice
        End If




        price = dblPrice
        totalAdditional = dblTotalAdditional


        lstInfo.Items.Add("Total price including additional part: RM" & dblPrice)
        btnProceed.Visible = True




    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        radToyota1.Checked = True

        chTinted.Checked = False
        chSlippery.Checked = False
        chSpoiler.Checked = False
        chInCar.Checked = False

        cboTrans.SelectedIndex = -1
        cboTrans.Text = String.Empty

        lstInfo.Items.Clear()

    End Sub

    Private Sub btnProceed_Click(sender As Object, e As EventArgs) Handles btnProceed.Click
        Dim go As New Payment
        go.Show()
        Me.Hide()
    End Sub


    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub
End Class