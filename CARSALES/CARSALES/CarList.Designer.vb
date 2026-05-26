<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CarList
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CarList))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.btnProceed = New System.Windows.Forms.Button()
        Me.lstInfo = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlChoice = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.chInCar = New System.Windows.Forms.CheckBox()
        Me.chSpoiler = New System.Windows.Forms.CheckBox()
        Me.chSlippery = New System.Windows.Forms.CheckBox()
        Me.chTinted = New System.Windows.Forms.CheckBox()
        Me.cboTrans = New System.Windows.Forms.ComboBox()
        Me.radToyota3 = New System.Windows.Forms.RadioButton()
        Me.radToyota2 = New System.Windows.Forms.RadioButton()
        Me.radToyota1 = New System.Windows.Forms.RadioButton()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblTrans = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.picToyota3 = New System.Windows.Forms.PictureBox()
        Me.picToyota2 = New System.Windows.Forms.PictureBox()
        Me.picToyota1 = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        Me.pnlChoice.SuspendLayout()
        CType(Me.picToyota3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picToyota2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picToyota1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TextBox2)
        Me.Panel1.Controls.Add(Me.TextBox1)
        Me.Panel1.Controls.Add(Me.btnProceed)
        Me.Panel1.Controls.Add(Me.lstInfo)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.pnlChoice)
        Me.Panel1.Controls.Add(Me.btnBack)
        Me.Panel1.Controls.Add(Me.picToyota3)
        Me.Panel1.Controls.Add(Me.picToyota2)
        Me.Panel1.Controls.Add(Me.picToyota1)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.MenuStrip1)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1102, 717)
        Me.Panel1.TabIndex = 0
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(895, 754)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(100, 26)
        Me.TextBox2.TabIndex = 18
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(969, 758)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(100, 26)
        Me.TextBox1.TabIndex = 17
        '
        'btnProceed
        '
        Me.btnProceed.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnProceed.ForeColor = System.Drawing.Color.White
        Me.btnProceed.Location = New System.Drawing.Point(929, 571)
        Me.btnProceed.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnProceed.Name = "btnProceed"
        Me.btnProceed.Size = New System.Drawing.Size(98, 43)
        Me.btnProceed.TabIndex = 15
        Me.btnProceed.Text = "Proceed"
        Me.btnProceed.UseVisualStyleBackColor = False
        Me.btnProceed.Visible = False
        '
        'lstInfo
        '
        Me.lstInfo.FormattingEnabled = True
        Me.lstInfo.ItemHeight = 20
        Me.lstInfo.Location = New System.Drawing.Point(678, 405)
        Me.lstInfo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.lstInfo.Name = "lstInfo"
        Me.lstInfo.Size = New System.Drawing.Size(349, 144)
        Me.lstInfo.TabIndex = 16
        Me.lstInfo.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Black
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift Condensed", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(13, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(446, 32)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(231, 58)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "List Of Model"
        '
        'pnlChoice
        '
        Me.pnlChoice.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.pnlChoice.Controls.Add(Me.Label9)
        Me.pnlChoice.Controls.Add(Me.Label8)
        Me.pnlChoice.Controls.Add(Me.Label7)
        Me.pnlChoice.Controls.Add(Me.Label5)
        Me.pnlChoice.Controls.Add(Me.btnReset)
        Me.pnlChoice.Controls.Add(Me.chInCar)
        Me.pnlChoice.Controls.Add(Me.chSpoiler)
        Me.pnlChoice.Controls.Add(Me.chSlippery)
        Me.pnlChoice.Controls.Add(Me.chTinted)
        Me.pnlChoice.Controls.Add(Me.cboTrans)
        Me.pnlChoice.Controls.Add(Me.radToyota3)
        Me.pnlChoice.Controls.Add(Me.radToyota2)
        Me.pnlChoice.Controls.Add(Me.radToyota1)
        Me.pnlChoice.Controls.Add(Me.btnNext)
        Me.pnlChoice.Controls.Add(Me.Label6)
        Me.pnlChoice.Controls.Add(Me.lblTrans)
        Me.pnlChoice.Controls.Add(Me.Label4)
        Me.pnlChoice.Controls.Add(Me.Label2)
        Me.pnlChoice.Location = New System.Drawing.Point(63, 106)
        Me.pnlChoice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlChoice.Name = "pnlChoice"
        Me.pnlChoice.Size = New System.Drawing.Size(446, 535)
        Me.pnlChoice.TabIndex = 4
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Location = New System.Drawing.Point(321, 430)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(65, 20)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "RM 200"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Location = New System.Drawing.Point(321, 400)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(56, 20)
        Me.Label8.TabIndex = 20
        Me.Label8.Text = "RM 50"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Location = New System.Drawing.Point(321, 370)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(74, 20)
        Me.Label7.TabIndex = 19
        Me.Label7.Text = "RM 1200"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Location = New System.Drawing.Point(321, 340)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 20)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "RM 120"
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnReset.ForeColor = System.Drawing.Color.White
        Me.btnReset.Location = New System.Drawing.Point(283, 473)
        Me.btnReset.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(112, 51)
        Me.btnReset.TabIndex = 17
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'chInCar
        '
        Me.chInCar.AutoSize = True
        Me.chInCar.BackColor = System.Drawing.Color.Transparent
        Me.chInCar.Location = New System.Drawing.Point(49, 429)
        Me.chInCar.Name = "chInCar"
        Me.chInCar.Size = New System.Drawing.Size(184, 24)
        Me.chInCar.TabIndex = 16
        Me.chInCar.Text = "In-Car Entertainment"
        Me.chInCar.UseVisualStyleBackColor = False
        '
        'chSpoiler
        '
        Me.chSpoiler.AutoSize = True
        Me.chSpoiler.BackColor = System.Drawing.Color.Transparent
        Me.chSpoiler.Location = New System.Drawing.Point(49, 399)
        Me.chSpoiler.Name = "chSpoiler"
        Me.chSpoiler.Size = New System.Drawing.Size(84, 24)
        Me.chSpoiler.TabIndex = 15
        Me.chSpoiler.Text = "Spoiler"
        Me.chSpoiler.UseVisualStyleBackColor = False
        '
        'chSlippery
        '
        Me.chSlippery.AutoSize = True
        Me.chSlippery.BackColor = System.Drawing.Color.Transparent
        Me.chSlippery.Location = New System.Drawing.Point(49, 369)
        Me.chSlippery.Name = "chSlippery"
        Me.chSlippery.Size = New System.Drawing.Size(129, 24)
        Me.chSlippery.TabIndex = 14
        Me.chSlippery.Text = "Slippery Tires"
        Me.chSlippery.UseVisualStyleBackColor = False
        '
        'chTinted
        '
        Me.chTinted.AutoSize = True
        Me.chTinted.BackColor = System.Drawing.Color.Transparent
        Me.chTinted.Location = New System.Drawing.Point(50, 339)
        Me.chTinted.Name = "chTinted"
        Me.chTinted.Size = New System.Drawing.Size(139, 24)
        Me.chTinted.TabIndex = 13
        Me.chTinted.Text = "Tinted Window"
        Me.chTinted.UseVisualStyleBackColor = False
        '
        'cboTrans
        '
        Me.cboTrans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTrans.FormattingEnabled = True
        Me.cboTrans.Items.AddRange(New Object() {"Manual", "Auto"})
        Me.cboTrans.Location = New System.Drawing.Point(50, 235)
        Me.cboTrans.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cboTrans.Name = "cboTrans"
        Me.cboTrans.Size = New System.Drawing.Size(270, 28)
        Me.cboTrans.TabIndex = 12
        '
        'radToyota3
        '
        Me.radToyota3.AutoSize = True
        Me.radToyota3.BackColor = System.Drawing.Color.Transparent
        Me.radToyota3.Location = New System.Drawing.Point(50, 112)
        Me.radToyota3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radToyota3.Name = "radToyota3"
        Me.radToyota3.Size = New System.Drawing.Size(210, 24)
        Me.radToyota3.TabIndex = 11
        Me.radToyota3.Text = "Toyota Harrier 2.0 Luxury"
        Me.radToyota3.UseVisualStyleBackColor = False
        '
        'radToyota2
        '
        Me.radToyota2.AutoSize = True
        Me.radToyota2.BackColor = System.Drawing.Color.Transparent
        Me.radToyota2.Location = New System.Drawing.Point(50, 77)
        Me.radToyota2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radToyota2.Name = "radToyota2"
        Me.radToyota2.Size = New System.Drawing.Size(158, 24)
        Me.radToyota2.TabIndex = 10
        Me.radToyota2.Text = "Toyota Vios 1.5 E"
        Me.radToyota2.UseVisualStyleBackColor = False
        '
        'radToyota1
        '
        Me.radToyota1.AutoSize = True
        Me.radToyota1.BackColor = System.Drawing.Color.Transparent
        Me.radToyota1.Checked = True
        Me.radToyota1.Location = New System.Drawing.Point(50, 42)
        Me.radToyota1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radToyota1.Name = "radToyota1"
        Me.radToyota1.Size = New System.Drawing.Size(212, 24)
        Me.radToyota1.TabIndex = 9
        Me.radToyota1.TabStop = True
        Me.radToyota1.Text = "Toyota Corolla Altis 1.8 G"
        Me.radToyota1.UseVisualStyleBackColor = False
        '
        'btnNext
        '
        Me.btnNext.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnNext.ForeColor = System.Drawing.Color.White
        Me.btnNext.Location = New System.Drawing.Point(50, 473)
        Me.btnNext.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(112, 51)
        Me.btnNext.TabIndex = 8
        Me.btnNext.Text = "Next"
        Me.btnNext.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Location = New System.Drawing.Point(45, 17)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(60, 20)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Model :"
        '
        'lblTrans
        '
        Me.lblTrans.AutoSize = True
        Me.lblTrans.BackColor = System.Drawing.Color.Transparent
        Me.lblTrans.Location = New System.Drawing.Point(45, 209)
        Me.lblTrans.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTrans.Name = "lblTrans"
        Me.lblTrans.Size = New System.Drawing.Size(110, 20)
        Me.lblTrans.TabIndex = 6
        Me.lblTrans.Text = "Transmission :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(45, 166)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 25)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Optional :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(45, 298)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(166, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Additional Part :"
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(18, 656)
        Me.btnBack.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(87, 35)
        Me.btnBack.TabIndex = 12
        Me.btnBack.Text = "BACK"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'picToyota3
        '
        Me.picToyota3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picToyota3.Image = CType(resources.GetObject("picToyota3.Image"), System.Drawing.Image)
        Me.picToyota3.Location = New System.Drawing.Point(700, 112)
        Me.picToyota3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picToyota3.Name = "picToyota3"
        Me.picToyota3.Size = New System.Drawing.Size(288, 173)
        Me.picToyota3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picToyota3.TabIndex = 9
        Me.picToyota3.TabStop = False
        Me.picToyota3.Visible = False
        '
        'picToyota2
        '
        Me.picToyota2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picToyota2.Image = CType(resources.GetObject("picToyota2.Image"), System.Drawing.Image)
        Me.picToyota2.Location = New System.Drawing.Point(700, 112)
        Me.picToyota2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picToyota2.Name = "picToyota2"
        Me.picToyota2.Size = New System.Drawing.Size(288, 173)
        Me.picToyota2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picToyota2.TabIndex = 8
        Me.picToyota2.TabStop = False
        Me.picToyota2.Visible = False
        '
        'picToyota1
        '
        Me.picToyota1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picToyota1.Image = CType(resources.GetObject("picToyota1.Image"), System.Drawing.Image)
        Me.picToyota1.Location = New System.Drawing.Point(700, 112)
        Me.picToyota1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picToyota1.Name = "picToyota1"
        Me.picToyota1.Size = New System.Drawing.Size(288, 173)
        Me.picToyota1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picToyota1.TabIndex = 7
        Me.picToyota1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(673, 350)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(132, 25)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Information :"
        Me.Label3.Visible = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HomeToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(9, 3, 0, 3)
        Me.MenuStrip1.Size = New System.Drawing.Size(84, 35)
        Me.MenuStrip1.TabIndex = 13
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'HomeToolStripMenuItem
        '
        Me.HomeToolStripMenuItem.Name = "HomeToolStripMenuItem"
        Me.HomeToolStripMenuItem.Size = New System.Drawing.Size(73, 29)
        Me.HomeToolStripMenuItem.Text = "&Home"
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1102, 717)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 14
        Me.PictureBox1.TabStop = False
        '
        'CarList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1102, 717)
        Me.Controls.Add(Me.Panel1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CarList"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CarList"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlChoice.ResumeLayout(False)
        Me.pnlChoice.PerformLayout()
        CType(Me.picToyota3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picToyota2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picToyota1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pnlChoice As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblTrans As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents btnNext As Button
    Friend WithEvents picToyota1 As PictureBox
    Friend WithEvents radToyota1 As RadioButton
    Friend WithEvents radToyota3 As RadioButton
    Friend WithEvents radToyota2 As RadioButton
    Friend WithEvents picToyota2 As PictureBox
    Friend WithEvents picToyota3 As PictureBox
    Friend WithEvents btnBack As Button
    Friend WithEvents cboTrans As ComboBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents HomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnProceed As Button
    Friend WithEvents lstInfo As ListBox
    Friend WithEvents chInCar As CheckBox
    Friend WithEvents chSpoiler As CheckBox
    Friend WithEvents chSlippery As CheckBox
    Friend WithEvents chTinted As CheckBox
    Friend WithEvents btnReset As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label5 As Label
End Class
