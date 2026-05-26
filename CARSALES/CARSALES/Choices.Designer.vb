<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChoices
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChoices))
        Me.pnlChoices = New System.Windows.Forms.Panel()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblNote = New System.Windows.Forms.Label()
        Me.btnToyota = New System.Windows.Forms.Button()
        Me.btnHonda = New System.Windows.Forms.Button()
        Me.picToyota = New System.Windows.Forms.PictureBox()
        Me.picHonda = New System.Windows.Forms.PictureBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlChoices.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.picToyota, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlChoices
        '
        Me.pnlChoices.BackgroundImage = CType(resources.GetObject("pnlChoices.BackgroundImage"), System.Drawing.Image)
        Me.pnlChoices.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlChoices.Controls.Add(Me.btnBack)
        Me.pnlChoices.Controls.Add(Me.Label1)
        Me.pnlChoices.Controls.Add(Me.Panel1)
        Me.pnlChoices.Controls.Add(Me.MenuStrip1)
        Me.pnlChoices.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlChoices.Location = New System.Drawing.Point(0, 0)
        Me.pnlChoices.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlChoices.Name = "pnlChoices"
        Me.pnlChoices.Size = New System.Drawing.Size(1102, 704)
        Me.pnlChoices.TabIndex = 0
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnBack.FlatAppearance.BorderSize = 2
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(13, 650)
        Me.btnBack.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(110, 48)
        Me.btnBack.TabIndex = 20
        Me.btnBack.Text = "BACK"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift Condensed", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(13, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(316, 43)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(471, 48)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Please select the brand you want."
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(Me.lblNote)
        Me.Panel1.Controls.Add(Me.btnToyota)
        Me.Panel1.Controls.Add(Me.btnHonda)
        Me.Panel1.Controls.Add(Me.picToyota)
        Me.Panel1.Controls.Add(Me.picHonda)
        Me.Panel1.Location = New System.Drawing.Point(87, 122)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(928, 496)
        Me.Panel1.TabIndex = 2
        '
        'lblNote
        '
        Me.lblNote.AutoSize = True
        Me.lblNote.BackColor = System.Drawing.Color.Transparent
        Me.lblNote.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNote.ForeColor = System.Drawing.Color.Red
        Me.lblNote.Location = New System.Drawing.Point(22, 458)
        Me.lblNote.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNote.Name = "lblNote"
        Me.lblNote.Size = New System.Drawing.Size(355, 25)
        Me.lblNote.TabIndex = 8
        Me.lblNote.Text = "Note: The type of car sold is a used car."
        '
        'btnToyota
        '
        Me.btnToyota.BackColor = System.Drawing.Color.Maroon
        Me.btnToyota.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToyota.ForeColor = System.Drawing.Color.Gold
        Me.btnToyota.Location = New System.Drawing.Point(579, 272)
        Me.btnToyota.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnToyota.Name = "btnToyota"
        Me.btnToyota.Size = New System.Drawing.Size(132, 49)
        Me.btnToyota.TabIndex = 6
        Me.btnToyota.Text = "TOYOTA"
        Me.btnToyota.UseVisualStyleBackColor = False
        '
        'btnHonda
        '
        Me.btnHonda.BackColor = System.Drawing.Color.Maroon
        Me.btnHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHonda.ForeColor = System.Drawing.Color.Gold
        Me.btnHonda.Location = New System.Drawing.Point(226, 272)
        Me.btnHonda.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnHonda.Name = "btnHonda"
        Me.btnHonda.Size = New System.Drawing.Size(132, 49)
        Me.btnHonda.TabIndex = 3
        Me.btnHonda.Text = "HONDA"
        Me.btnHonda.UseVisualStyleBackColor = False
        '
        'picToyota
        '
        Me.picToyota.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.picToyota.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picToyota.Image = CType(resources.GetObject("picToyota.Image"), System.Drawing.Image)
        Me.picToyota.Location = New System.Drawing.Point(540, 50)
        Me.picToyota.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picToyota.Name = "picToyota"
        Me.picToyota.Size = New System.Drawing.Size(216, 182)
        Me.picToyota.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picToyota.TabIndex = 1
        Me.picToyota.TabStop = False
        '
        'picHonda
        '
        Me.picHonda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picHonda.Image = CType(resources.GetObject("picHonda.Image"), System.Drawing.Image)
        Me.picHonda.Location = New System.Drawing.Point(189, 50)
        Me.picHonda.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picHonda.Name = "picHonda"
        Me.picHonda.Size = New System.Drawing.Size(216, 182)
        Me.picHonda.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picHonda.TabIndex = 0
        Me.picHonda.TabStop = False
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
        Me.MenuStrip1.TabIndex = 21
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'HomeToolStripMenuItem
        '
        Me.HomeToolStripMenuItem.Name = "HomeToolStripMenuItem"
        Me.HomeToolStripMenuItem.Size = New System.Drawing.Size(73, 29)
        Me.HomeToolStripMenuItem.Text = "&Home"
        '
        'frmChoices
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1102, 704)
        Me.Controls.Add(Me.pnlChoices)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmChoices"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Choices"
        Me.pnlChoices.ResumeLayout(False)
        Me.pnlChoices.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.picToyota, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picHonda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlChoices As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnToyota As Button
    Friend WithEvents btnHonda As Button
    Friend WithEvents picHonda As PictureBox
    Friend WithEvents picToyota As PictureBox
    Friend WithEvents btnBack As Button
    Friend WithEvents lblNote As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents HomeToolStripMenuItem As ToolStripMenuItem
End Class
