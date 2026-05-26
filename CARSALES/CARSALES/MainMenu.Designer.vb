<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCAR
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCAR))
        Me.pnlCar = New System.Windows.Forms.Panel()
        Me.btnAdmin = New System.Windows.Forms.Button()
        Me.btnCust = New System.Windows.Forms.Button()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.lblCarSales = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlCar.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlCar
        '
        Me.pnlCar.BackgroundImage = CType(resources.GetObject("pnlCar.BackgroundImage"), System.Drawing.Image)
        Me.pnlCar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlCar.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlCar.Controls.Add(Me.btnAdmin)
        Me.pnlCar.Controls.Add(Me.btnCust)
        Me.pnlCar.Controls.Add(Me.lblWelcome)
        Me.pnlCar.Controls.Add(Me.lblCarSales)
        Me.pnlCar.Controls.Add(Me.MenuStrip1)
        Me.pnlCar.Location = New System.Drawing.Point(0, 0)
        Me.pnlCar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlCar.Name = "pnlCar"
        Me.pnlCar.Size = New System.Drawing.Size(1141, 729)
        Me.pnlCar.TabIndex = 0
        '
        'btnAdmin
        '
        Me.btnAdmin.BackColor = System.Drawing.Color.Azure
        Me.btnAdmin.FlatAppearance.BorderColor = System.Drawing.Color.Blue
        Me.btnAdmin.FlatAppearance.BorderSize = 3
        Me.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdmin.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdmin.ForeColor = System.Drawing.Color.DarkBlue
        Me.btnAdmin.Location = New System.Drawing.Point(682, 291)
        Me.btnAdmin.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnAdmin.Name = "btnAdmin"
        Me.btnAdmin.Size = New System.Drawing.Size(183, 82)
        Me.btnAdmin.TabIndex = 3
        Me.btnAdmin.Text = "ADMIN"
        Me.btnAdmin.UseVisualStyleBackColor = False
        '
        'btnCust
        '
        Me.btnCust.BackColor = System.Drawing.Color.Azure
        Me.btnCust.FlatAppearance.BorderColor = System.Drawing.Color.Blue
        Me.btnCust.FlatAppearance.BorderSize = 3
        Me.btnCust.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCust.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCust.ForeColor = System.Drawing.Color.DarkBlue
        Me.btnCust.Location = New System.Drawing.Point(276, 291)
        Me.btnCust.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCust.Name = "btnCust"
        Me.btnCust.Size = New System.Drawing.Size(177, 82)
        Me.btnCust.TabIndex = 2
        Me.btnCust.Text = "CUSTOMER"
        Me.btnCust.UseVisualStyleBackColor = False
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.BackColor = System.Drawing.Color.Maroon
        Me.lblWelcome.Font = New System.Drawing.Font("Perpetua Titling MT", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.ForeColor = System.Drawing.Color.Thistle
        Me.lblWelcome.Location = New System.Drawing.Point(330, 135)
        Me.lblWelcome.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(486, 38)
        Me.lblWelcome.TabIndex = 1
        Me.lblWelcome.Text = "WELCOME ! PLEASE CHOOSE"
        '
        'lblCarSales
        '
        Me.lblCarSales.AutoSize = True
        Me.lblCarSales.BackColor = System.Drawing.Color.MidnightBlue
        Me.lblCarSales.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarSales.ForeColor = System.Drawing.Color.Yellow
        Me.lblCarSales.Location = New System.Drawing.Point(56, 42)
        Me.lblCarSales.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCarSales.Name = "lblCarSales"
        Me.lblCarSales.Size = New System.Drawing.Size(1025, 64)
        Me.lblCarSales.TabIndex = 0
        Me.lblCarSales.Text = "CAR SALES MANAGEMENT SYSTEM"
        '
        'Timer1
        '
        Me.Timer1.Interval = 500
        '
        'Timer2
        '
        Me.Timer2.Interval = 500
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(238, 33)
        Me.MenuStrip1.TabIndex = 4
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(50, 29)
        Me.FileToolStripMenuItem.Text = "&File"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(252, 30)
        Me.ExitToolStripMenuItem.Text = "&Exit"
        '
        'frmCAR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1143, 731)
        Me.Controls.Add(Me.pnlCar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCAR"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Main Menu"
        Me.pnlCar.ResumeLayout(False)
        Me.pnlCar.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlCar As Panel
    Friend WithEvents lblCarSales As Label
    Friend WithEvents btnAdmin As Button
    Friend WithEvents btnCust As Button
    Friend WithEvents lblWelcome As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Timer2 As Timer
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
End Class
