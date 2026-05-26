<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRegister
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRegister))
        Me.pnlRegister = New System.Windows.Forms.Panel()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblGoSignIn = New System.Windows.Forms.LinkLabel()
        Me.lblHasAcc = New System.Windows.Forms.Label()
        Me.txtCoPass = New System.Windows.Forms.TextBox()
        Me.UserBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectDBDataSet = New CARSALES.ProjectDBDataSet()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblCoPass = New System.Windows.Forms.Label()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.txtL_Name = New System.Windows.Forms.TextBox()
        Me.txtFName = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.lblLName = New System.Windows.Forms.Label()
        Me.lblFName = New System.Windows.Forms.Label()
        Me.lblRegister = New System.Windows.Forms.Label()
        Me.lblCarSales = New System.Windows.Forms.Label()
        Me.pnlReg = New System.Windows.Forms.Panel()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnSignUp = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.UserTableAdapter = New CARSALES.ProjectDBDataSetTableAdapters.UserTableAdapter()
        Me.TableAdapterManager = New CARSALES.ProjectDBDataSetTableAdapters.TableAdapterManager()
        Me.pnlRegister.SuspendLayout()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectDBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlReg.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlRegister
        '
        Me.pnlRegister.BackgroundImage = CType(resources.GetObject("pnlRegister.BackgroundImage"), System.Drawing.Image)
        Me.pnlRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlRegister.Controls.Add(Me.btnBack)
        Me.pnlRegister.Controls.Add(Me.lblGoSignIn)
        Me.pnlRegister.Controls.Add(Me.lblHasAcc)
        Me.pnlRegister.Controls.Add(Me.txtCoPass)
        Me.pnlRegister.Controls.Add(Me.txtPassword)
        Me.pnlRegister.Controls.Add(Me.lblCoPass)
        Me.pnlRegister.Controls.Add(Me.lblPassword)
        Me.pnlRegister.Controls.Add(Me.txtEmail)
        Me.pnlRegister.Controls.Add(Me.txtUsername)
        Me.pnlRegister.Controls.Add(Me.txtL_Name)
        Me.pnlRegister.Controls.Add(Me.txtFName)
        Me.pnlRegister.Controls.Add(Me.lblEmail)
        Me.pnlRegister.Controls.Add(Me.lblUsername)
        Me.pnlRegister.Controls.Add(Me.lblLName)
        Me.pnlRegister.Controls.Add(Me.lblFName)
        Me.pnlRegister.Controls.Add(Me.lblRegister)
        Me.pnlRegister.Controls.Add(Me.lblCarSales)
        Me.pnlRegister.Controls.Add(Me.pnlReg)
        Me.pnlRegister.Controls.Add(Me.MenuStrip1)
        Me.pnlRegister.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRegister.Location = New System.Drawing.Point(0, 0)
        Me.pnlRegister.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlRegister.Name = "pnlRegister"
        Me.pnlRegister.Size = New System.Drawing.Size(1102, 731)
        Me.pnlRegister.TabIndex = 0
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnBack.FlatAppearance.BorderSize = 2
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(23, 627)
        Me.btnBack.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(114, 50)
        Me.btnBack.TabIndex = 19
        Me.btnBack.Text = "BACK"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'lblGoSignIn
        '
        Me.lblGoSignIn.AutoSize = True
        Me.lblGoSignIn.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblGoSignIn.Location = New System.Drawing.Point(621, 565)
        Me.lblGoSignIn.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGoSignIn.Name = "lblGoSignIn"
        Me.lblGoSignIn.Size = New System.Drawing.Size(59, 20)
        Me.lblGoSignIn.TabIndex = 18
        Me.lblGoSignIn.TabStop = True
        Me.lblGoSignIn.Text = "Sign In"
        '
        'lblHasAcc
        '
        Me.lblHasAcc.AutoSize = True
        Me.lblHasAcc.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblHasAcc.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblHasAcc.Location = New System.Drawing.Point(410, 565)
        Me.lblHasAcc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblHasAcc.Name = "lblHasAcc"
        Me.lblHasAcc.Size = New System.Drawing.Size(197, 20)
        Me.lblHasAcc.TabIndex = 17
        Me.lblHasAcc.Text = "Already Have an Account?"
        '
        'txtCoPass
        '
        Me.txtCoPass.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserBindingSource, "ConfirmPassword", True))
        Me.txtCoPass.Location = New System.Drawing.Point(594, 425)
        Me.txtCoPass.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtCoPass.Name = "txtCoPass"
        Me.txtCoPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtCoPass.Size = New System.Drawing.Size(282, 26)
        Me.txtCoPass.TabIndex = 15
        '
        'UserBindingSource
        '
        Me.UserBindingSource.DataMember = "User"
        Me.UserBindingSource.DataSource = Me.ProjectDBDataSet
        '
        'ProjectDBDataSet
        '
        Me.ProjectDBDataSet.DataSetName = "ProjectDBDataSet"
        Me.ProjectDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'txtPassword
        '
        Me.txtPassword.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserBindingSource, "Password", True))
        Me.txtPassword.Location = New System.Drawing.Point(234, 425)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(272, 26)
        Me.txtPassword.TabIndex = 14
        '
        'lblCoPass
        '
        Me.lblCoPass.AutoSize = True
        Me.lblCoPass.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblCoPass.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblCoPass.Location = New System.Drawing.Point(590, 400)
        Me.lblCoPass.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCoPass.Name = "lblCoPass"
        Me.lblCoPass.Size = New System.Drawing.Size(141, 20)
        Me.lblCoPass.TabIndex = 13
        Me.lblCoPass.Text = "Confirm Password:"
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblPassword.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblPassword.Location = New System.Drawing.Point(230, 400)
        Me.lblPassword.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(82, 20)
        Me.lblPassword.TabIndex = 12
        Me.lblPassword.Text = "Password:"
        '
        'txtEmail
        '
        Me.txtEmail.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserBindingSource, "Email", True))
        Me.txtEmail.Location = New System.Drawing.Point(231, 337)
        Me.txtEmail.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(420, 26)
        Me.txtEmail.TabIndex = 11
        '
        'txtUsername
        '
        Me.txtUsername.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserBindingSource, "Username", True))
        Me.txtUsername.Location = New System.Drawing.Point(231, 255)
        Me.txtUsername.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(420, 26)
        Me.txtUsername.TabIndex = 10
        '
        'txtL_Name
        '
        Me.txtL_Name.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserBindingSource, "LastName", True))
        Me.txtL_Name.Location = New System.Drawing.Point(594, 175)
        Me.txtL_Name.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtL_Name.Name = "txtL_Name"
        Me.txtL_Name.Size = New System.Drawing.Size(282, 26)
        Me.txtL_Name.TabIndex = 9
        '
        'txtFName
        '
        Me.txtFName.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserBindingSource, "FirstName", True))
        Me.txtFName.Location = New System.Drawing.Point(231, 177)
        Me.txtFName.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFName.Name = "txtFName"
        Me.txtFName.Size = New System.Drawing.Size(272, 26)
        Me.txtFName.TabIndex = 8
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblEmail.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblEmail.Location = New System.Drawing.Point(230, 312)
        Me.lblEmail.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(52, 20)
        Me.lblEmail.TabIndex = 7
        Me.lblEmail.Text = "Email:"
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblUsername.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblUsername.Location = New System.Drawing.Point(230, 231)
        Me.lblUsername.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(87, 20)
        Me.lblUsername.TabIndex = 6
        Me.lblUsername.Text = "Username:"
        '
        'lblLName
        '
        Me.lblLName.AutoSize = True
        Me.lblLName.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblLName.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblLName.Location = New System.Drawing.Point(590, 151)
        Me.lblLName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLName.Name = "lblLName"
        Me.lblLName.Size = New System.Drawing.Size(90, 20)
        Me.lblLName.TabIndex = 5
        Me.lblLName.Text = "Last Name:"
        '
        'lblFName
        '
        Me.lblFName.AutoSize = True
        Me.lblFName.BackColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblFName.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblFName.Location = New System.Drawing.Point(226, 151)
        Me.lblFName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFName.Name = "lblFName"
        Me.lblFName.Size = New System.Drawing.Size(90, 20)
        Me.lblFName.TabIndex = 4
        Me.lblFName.Text = "First Name:"
        '
        'lblRegister
        '
        Me.lblRegister.AutoSize = True
        Me.lblRegister.Font = New System.Drawing.Font("Perpetua Titling MT", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegister.Location = New System.Drawing.Point(484, 89)
        Me.lblRegister.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblRegister.Name = "lblRegister"
        Me.lblRegister.Size = New System.Drawing.Size(164, 34)
        Me.lblRegister.TabIndex = 3
        Me.lblRegister.Text = "REGISTER"
        '
        'lblCarSales
        '
        Me.lblCarSales.AutoSize = True
        Me.lblCarSales.BackColor = System.Drawing.Color.Transparent
        Me.lblCarSales.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarSales.ForeColor = System.Drawing.Color.Tomato
        Me.lblCarSales.Location = New System.Drawing.Point(136, 14)
        Me.lblCarSales.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCarSales.Name = "lblCarSales"
        Me.lblCarSales.Size = New System.Drawing.Size(888, 55)
        Me.lblCarSales.TabIndex = 2
        Me.lblCarSales.Text = "CAR SALES MANAGEMENT SYSTEM"
        '
        'pnlReg
        '
        Me.pnlReg.BackColor = System.Drawing.SystemColors.WindowFrame
        Me.pnlReg.Controls.Add(Me.btnClear)
        Me.pnlReg.Controls.Add(Me.btnSave)
        Me.pnlReg.Controls.Add(Me.btnSignUp)
        Me.pnlReg.Location = New System.Drawing.Point(189, 151)
        Me.pnlReg.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlReg.Name = "pnlReg"
        Me.pnlReg.Size = New System.Drawing.Size(723, 526)
        Me.pnlReg.TabIndex = 20
        '
        'btnClear
        '
        Me.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnClear.FlatAppearance.BorderSize = 2
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(561, 406)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(108, 42)
        Me.btnClear.TabIndex = 24
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnSave.FlatAppearance.BorderSize = 2
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(561, 458)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(108, 42)
        Me.btnSave.TabIndex = 23
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnSignUp
        '
        Me.btnSignUp.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnSignUp.FlatAppearance.BorderSize = 2
        Me.btnSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSignUp.Font = New System.Drawing.Font("Perpetua Titling MT", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSignUp.ForeColor = System.Drawing.Color.White
        Me.btnSignUp.Location = New System.Drawing.Point(281, 329)
        Me.btnSignUp.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnSignUp.Name = "btnSignUp"
        Me.btnSignUp.Size = New System.Drawing.Size(160, 60)
        Me.btnSignUp.TabIndex = 16
        Me.btnSignUp.Text = "SIGN UP"
        Me.btnSignUp.UseVisualStyleBackColor = True
        Me.btnSignUp.Visible = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HomeToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(6, 0)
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
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'UserTableAdapter
        '
        Me.UserTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.StaffTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = CARSALES.ProjectDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTableAdapter = Me.UserTableAdapter
        '
        'frmRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1102, 731)
        Me.Controls.Add(Me.pnlRegister)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Register"
        Me.pnlRegister.ResumeLayout(False)
        Me.pnlRegister.PerformLayout()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectDBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlReg.ResumeLayout(False)
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlRegister As Panel
    Friend WithEvents lblRegister As Label
    Friend WithEvents lblCarSales As Label
    Friend WithEvents txtFName As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblLName As Label
    Friend WithEvents lblFName As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtL_Name As TextBox
    Friend WithEvents txtCoPass As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblCoPass As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnSignUp As Button
    Friend WithEvents lblGoSignIn As LinkLabel
    Friend WithEvents lblHasAcc As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents pnlReg As Panel
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents HomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ProjectDBDataSet As ProjectDBDataSet
    Friend WithEvents UserBindingSource As BindingSource
    Friend WithEvents UserTableAdapter As ProjectDBDataSetTableAdapters.UserTableAdapter
    Friend WithEvents TableAdapterManager As ProjectDBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
End Class
