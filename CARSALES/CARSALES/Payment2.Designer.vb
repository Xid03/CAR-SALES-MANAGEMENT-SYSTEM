<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Payment2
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Payment2))
        Me.btnAdd2 = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtTax2 = New System.Windows.Forms.TextBox()
        Me.PaymentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectDBDataSet = New CARSALES.ProjectDBDataSet()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtAdditional2 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtTotalPayment2 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnConfirm2 = New System.Windows.Forms.Button()
        Me.txtPhoneNum2 = New System.Windows.Forms.TextBox()
        Me.txtAddress2 = New System.Windows.Forms.TextBox()
        Me.txtVehiclePrice2 = New System.Windows.Forms.TextBox()
        Me.txtFullName2 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PaymentTableAdapter = New CARSALES.ProjectDBDataSetTableAdapters.PaymentTableAdapter()
        Me.TableAdapterManager = New CARSALES.ProjectDBDataSetTableAdapters.TableAdapterManager()
        Me.btnBack = New System.Windows.Forms.Button()
        CType(Me.PaymentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectDBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAdd2
        '
        Me.btnAdd2.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnAdd2.ForeColor = System.Drawing.Color.White
        Me.btnAdd2.Location = New System.Drawing.Point(505, 472)
        Me.btnAdd2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnAdd2.Name = "btnAdd2"
        Me.btnAdd2.Size = New System.Drawing.Size(112, 43)
        Me.btnAdd2.TabIndex = 22
        Me.btnAdd2.Text = "Reset"
        Me.btnAdd2.UseVisualStyleBackColor = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(10, 495)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(188, 20)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "Note: 10% charged of tax"
        '
        'txtTax2
        '
        Me.txtTax2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "Tax", True))
        Me.txtTax2.Location = New System.Drawing.Point(234, 332)
        Me.txtTax2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtTax2.Name = "txtTax2"
        Me.txtTax2.ReadOnly = True
        Me.txtTax2.Size = New System.Drawing.Size(516, 26)
        Me.txtTax2.TabIndex = 20
        '
        'PaymentBindingSource
        '
        Me.PaymentBindingSource.DataMember = "Payment"
        Me.PaymentBindingSource.DataSource = Me.ProjectDBDataSet
        '
        'ProjectDBDataSet
        '
        Me.ProjectDBDataSet.DataSetName = "ProjectDBDataSet"
        Me.ProjectDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(183, 337)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(38, 20)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Tax:"
        '
        'txtAdditional2
        '
        Me.txtAdditional2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "AdditionalPrice", True))
        Me.txtAdditional2.Location = New System.Drawing.Point(236, 177)
        Me.txtAdditional2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtAdditional2.Name = "txtAdditional2"
        Me.txtAdditional2.ReadOnly = True
        Me.txtAdditional2.Size = New System.Drawing.Size(516, 26)
        Me.txtAdditional2.TabIndex = 18
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(59, 182)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(161, 20)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "Additional Price (RM):"
        '
        'txtTotalPayment2
        '
        Me.txtTotalPayment2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "TotalPayment", True))
        Me.txtTotalPayment2.Location = New System.Drawing.Point(232, 385)
        Me.txtTotalPayment2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtTotalPayment2.Name = "txtTotalPayment2"
        Me.txtTotalPayment2.ReadOnly = True
        Me.txtTotalPayment2.Size = New System.Drawing.Size(516, 26)
        Me.txtTotalPayment2.TabIndex = 16
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(108, 389)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(114, 20)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Total Payment:"
        '
        'btnConfirm2
        '
        Me.btnConfirm2.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnConfirm2.ForeColor = System.Drawing.Color.White
        Me.btnConfirm2.Location = New System.Drawing.Point(640, 472)
        Me.btnConfirm2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnConfirm2.Name = "btnConfirm2"
        Me.btnConfirm2.Size = New System.Drawing.Size(112, 43)
        Me.btnConfirm2.TabIndex = 13
        Me.btnConfirm2.Text = "Confirm"
        Me.btnConfirm2.UseVisualStyleBackColor = False
        Me.btnConfirm2.Visible = False
        '
        'txtPhoneNum2
        '
        Me.txtPhoneNum2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "PhoneNumber", True))
        Me.txtPhoneNum2.Location = New System.Drawing.Point(234, 278)
        Me.txtPhoneNum2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtPhoneNum2.Name = "txtPhoneNum2"
        Me.txtPhoneNum2.Size = New System.Drawing.Size(516, 26)
        Me.txtPhoneNum2.TabIndex = 12
        '
        'txtAddress2
        '
        Me.txtAddress2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "Address", True))
        Me.txtAddress2.Location = New System.Drawing.Point(236, 231)
        Me.txtAddress2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Size = New System.Drawing.Size(516, 26)
        Me.txtAddress2.TabIndex = 9
        '
        'txtVehiclePrice2
        '
        Me.txtVehiclePrice2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "VehiclePrice", True))
        Me.txtVehiclePrice2.Location = New System.Drawing.Point(236, 126)
        Me.txtVehiclePrice2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtVehiclePrice2.Name = "txtVehiclePrice2"
        Me.txtVehiclePrice2.ReadOnly = True
        Me.txtVehiclePrice2.Size = New System.Drawing.Size(516, 26)
        Me.txtVehiclePrice2.TabIndex = 8
        '
        'txtFullName2
        '
        Me.txtFullName2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "FullName", True))
        Me.txtFullName2.Location = New System.Drawing.Point(236, 78)
        Me.txtFullName2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFullName2.Name = "txtFullName2"
        Me.txtFullName2.Size = New System.Drawing.Size(516, 26)
        Me.txtFullName2.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(104, 283)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(119, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Phone Number:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(153, 235)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Address:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(78, 131)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(143, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Vehicle Price (RM):"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(140, 83)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(84, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Full Name:"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.GroupBox1.Controls.Add(Me.btnAdd2)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.txtTax2)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtAdditional2)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtTotalPayment2)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.btnConfirm2)
        Me.GroupBox1.Controls.Add(Me.txtPhoneNum2)
        Me.GroupBox1.Controls.Add(Me.txtAddress2)
        Me.GroupBox1.Controls.Add(Me.txtVehiclePrice2)
        Me.GroupBox1.Controls.Add(Me.txtFullName2)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Location = New System.Drawing.Point(208, 79)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(784, 535)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift Condensed", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(13, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(9, 25)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(165, 53)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "CHECKOUT"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HomeToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1200, 33)
        Me.MenuStrip1.TabIndex = 3
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'HomeToolStripMenuItem
        '
        Me.HomeToolStripMenuItem.Name = "HomeToolStripMenuItem"
        Me.HomeToolStripMenuItem.Size = New System.Drawing.Size(73, 29)
        Me.HomeToolStripMenuItem.Text = "&Home"
        '
        'PaymentTableAdapter
        '
        Me.PaymentTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PaymentTableAdapter = Me.PaymentTableAdapter
        Me.TableAdapterManager.StaffTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = CARSALES.ProjectDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTableAdapter = Nothing
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(31, 618)
        Me.btnBack.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(112, 43)
        Me.btnBack.TabIndex = 23
        Me.btnBack.Text = "BACK"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'Payment2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1200, 692)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Name = "Payment2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payment2"
        CType(Me.PaymentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectDBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAdd2 As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents txtTax2 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtAdditional2 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtTotalPayment2 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnConfirm2 As Button
    Friend WithEvents txtPhoneNum2 As TextBox
    Friend WithEvents txtAddress2 As TextBox
    Friend WithEvents txtVehiclePrice2 As TextBox
    Friend WithEvents txtFullName2 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents HomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProjectDBDataSet As ProjectDBDataSet
    Friend WithEvents PaymentBindingSource As BindingSource
    Friend WithEvents PaymentTableAdapter As ProjectDBDataSetTableAdapters.PaymentTableAdapter
    Friend WithEvents TableAdapterManager As ProjectDBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents btnBack As Button
End Class
