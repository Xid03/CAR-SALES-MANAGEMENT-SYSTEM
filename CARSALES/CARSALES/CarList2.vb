

Public Class CarList2




    Private Sub radHonda1_CheckedChanged(sender As Object, e As EventArgs) Handles radHonda1.CheckedChanged
        radHonda1.Visible = True
        picHonda1.Visible = True
        picHonda2.Visible = False
        picHonda3.Visible = False
    End Sub

    Private Sub radHonda2_CheckedChanged(sender As Object, e As EventArgs) Handles radHonda2.CheckedChanged
        picHonda1.Visible = False
        radHonda2.Visible = True
        picHonda2.Visible = True
        picHonda3.Visible = False
    End Sub

    Private Sub radHonda3_CheckedChanged(sender As Object, e As EventArgs) Handles radHonda3.CheckedChanged
        picHonda2.Visible = False
        radHonda3.Visible = True
        picHonda3.Visible = True
        picHonda1.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Dim back As New frmChoices
        back.Show()
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click

        Dim dblPrice As Double
        Dim transmission As String = ""
        Dim dblAdditionalPrice As Double = 0
        Dim dblTotalAdditional As Double = 0


        brand = "Honda"
        If radHonda1.Checked = True Then

            model = "Honda Accord 2.0 VTI-L"
            If cboTrans.SelectedItem = "Auto" Then
                transmission = "Automatic"
                dblPrice = 68000
            ElseIf cboTrans.SelectedItem = "Manual" Then
                transmission = "Manual"
                dblPrice = 58000
            End If

        ElseIf radHonda2.Checked = True Then

            model = "Honda Civic 2.0 S"
            If cboTrans.SelectedItem = "Auto" Then
                transmission = "Automatic"
                dblPrice = 52000
            ElseIf cboTrans.SelectedItem = "Manual" Then
                transmission = "Manual"
                dblPrice = 41000
            End If

        ElseIf radHonda3.Checked = True Then

            model = "Honda City 1.5 I-VTEC"
            If cboTrans.SelectedItem = "Auto" Then
                transmission = "Automatic"
                dblPrice = 44800
            ElseIf cboTrans.SelectedItem = "Manual" Then
                transmission = "Manual"
                dblPrice = 40100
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


        totalAdditional = dblTotalAdditional
        price = dblPrice



        lstInfo.Items.Add("Total price including addtional part: RM" & dblPrice)
        btnProceed.Visible = True


    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        radHonda1.Checked = True

        chTinted.Checked = False
        chSlippery.Checked = False
        chSpoiler.Checked = False
        chInCar.Checked = False

        cboTrans.SelectedIndex = -1
        cboTrans.Text = String.Empty

        lstInfo.Items.Clear()
    End Sub

    Private Sub btnProceed_Click(sender As Object, e As EventArgs) Handles btnProceed.Click
        Dim go As New Payment2
        go.Show()
        Me.Hide()

        Payment2.PaymentBindingSource.AddNew()
    End Sub

    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HomeToolStripMenuItem.Click
        Dim go As New frmCAR
        go.Show()
        Me.Hide()
    End Sub
End Class