Imports System.IO

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAdminLogin))
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lnkBackToVoting = New LinkLabel()
        lblStatus = New Label()
        btnShowPassword = New Button()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.ForestGreen
        Label1.Location = New Point(82, 174)
        Label1.Name = "Label1"
        Label1.Size = New Size(324, 22)
        Label1.TabIndex = 0
        Label1.Text = "SYSTEM ADMINISTRATOR LOGIN"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.BackgroundImageLayout = ImageLayout.None
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(190, 79)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(111, 79)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 4
        PictureBox2.TabStop = False
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Roboto", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(6, 22)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(258, 33)
        txtUsername.TabIndex = 7
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Roboto", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(6, 22)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(259, 33)
        txtPassword.TabIndex = 8
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.ForestGreen
        btnLogin.BackgroundImageLayout = ImageLayout.Stretch
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = SystemColors.ButtonHighlight
        btnLogin.Location = New Point(158, 408)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(165, 35)
        btnLogin.TabIndex = 9
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lnkBackToVoting
        ' 
        lnkBackToVoting.ActiveLinkColor = Color.RosyBrown
        lnkBackToVoting.AutoSize = True
        lnkBackToVoting.BackColor = Color.Transparent
        lnkBackToVoting.Font = New Font("Arial Black", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lnkBackToVoting.LinkColor = Color.IndianRed
        lnkBackToVoting.Location = New Point(12, 32)
        lnkBackToVoting.Name = "lnkBackToVoting"
        lnkBackToVoting.Size = New Size(194, 18)
        lnkBackToVoting.TabIndex = 10
        lnkBackToVoting.TabStop = True
        lnkBackToVoting.Text = "<< BACK TO QR SCANNER"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = SystemColors.ButtonHighlight
        lblStatus.Location = New Point(12, 460)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(128, 18)
        lblStatus.TabIndex = 11
        lblStatus.Text = "Status: Ready  "
        ' 
        ' btnShowPassword
        ' 
        btnShowPassword.Location = New Point(381, 339)
        btnShowPassword.Name = "btnShowPassword"
        btnShowPassword.Size = New Size(39, 35)
        btnShowPassword.TabIndex = 12
        btnShowPassword.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(txtUsername)
        GroupBox1.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.ForestGreen
        GroupBox1.Location = New Point(104, 247)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(271, 66)
        GroupBox1.TabIndex = 13
        GroupBox1.TabStop = False
        GroupBox1.Text = "USERNAME"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Transparent
        GroupBox2.Controls.Add(txtPassword)
        GroupBox2.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.ForestGreen
        GroupBox2.Location = New Point(104, 319)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(271, 66)
        GroupBox2.TabIndex = 14
        GroupBox2.TabStop = False
        GroupBox2.Text = "PASSWORD"
        ' 
        ' frmAdminLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkGreen
        BackgroundImage = My.Resources.Resources.white_login
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(485, 685)
        ControlBox = False
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(btnShowPassword)
        Controls.Add(lblStatus)
        Controls.Add(lnkBackToVoting)
        Controls.Add(btnLogin)
        Controls.Add(Label1)
        Controls.Add(PictureBox2)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmAdminLogin"
        StartPosition = FormStartPosition.CenterScreen
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lnkBackToVoting As LinkLabel
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnShowPassword As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
End Class
