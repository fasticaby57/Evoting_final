<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDatabaseConnection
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDatabaseConnection))
        txtServer = New TextBox()
        txtPort = New TextBox()
        txtDatabase = New TextBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        lblStatus = New Label()
        btnTestConnection = New Button()
        btnConnect = New Button()
        btnShowPassword = New Button()
        chkSaveConnection = New CheckBox()
        btnExit = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        PictureBox2 = New PictureBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtServer
        ' 
        txtServer.Font = New Font("Arial Narrow", 9.75F, FontStyle.Bold)
        txtServer.Location = New Point(141, 153)
        txtServer.Name = "txtServer"
        txtServer.Size = New Size(233, 22)
        txtServer.TabIndex = 0
        ' 
        ' txtPort
        ' 
        txtPort.Font = New Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtPort.Location = New Point(190, 185)
        txtPort.Name = "txtPort"
        txtPort.Size = New Size(66, 22)
        txtPort.TabIndex = 1
        ' 
        ' txtDatabase
        ' 
        txtDatabase.Font = New Font("Arial Narrow", 9.75F, FontStyle.Bold)
        txtDatabase.Location = New Point(140, 216)
        txtDatabase.Name = "txtDatabase"
        txtDatabase.Size = New Size(233, 22)
        txtDatabase.TabIndex = 2
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Arial Narrow", 9.75F, FontStyle.Bold)
        txtUsername.Location = New Point(140, 256)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(233, 22)
        txtUsername.TabIndex = 3
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Arial Narrow", 9.75F, FontStyle.Bold)
        txtPassword.Location = New Point(140, 297)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(233, 22)
        txtPassword.TabIndex = 4
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = SystemColors.ActiveCaptionText
        lblStatus.Location = New Point(7, 522)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(263, 18)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Status: Waiting for connection..."
        ' 
        ' btnTestConnection
        ' 
        btnTestConnection.BackColor = Color.ForestGreen
        btnTestConnection.BackgroundImageLayout = ImageLayout.Stretch
        btnTestConnection.FlatAppearance.BorderSize = 0
        btnTestConnection.FlatStyle = FlatStyle.Flat
        btnTestConnection.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTestConnection.ForeColor = SystemColors.ButtonHighlight
        btnTestConnection.Location = New Point(99, 413)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(122, 48)
        btnTestConnection.TabIndex = 6
        btnTestConnection.Text = "TEST CONNECTION"
        btnTestConnection.UseVisualStyleBackColor = False
        ' 
        ' btnConnect
        ' 
        btnConnect.BackColor = Color.ForestGreen
        btnConnect.BackgroundImageLayout = ImageLayout.Stretch
        btnConnect.FlatAppearance.BorderSize = 0
        btnConnect.FlatStyle = FlatStyle.Flat
        btnConnect.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnConnect.ForeColor = SystemColors.ButtonHighlight
        btnConnect.Location = New Point(251, 413)
        btnConnect.Name = "btnConnect"
        btnConnect.Size = New Size(122, 48)
        btnConnect.TabIndex = 7
        btnConnect.Text = "CONNECT TO" & vbCrLf & "DATABASE"
        btnConnect.UseVisualStyleBackColor = False
        ' 
        ' btnShowPassword
        ' 
        btnShowPassword.BackColor = Color.ForestGreen
        btnShowPassword.FlatAppearance.BorderSize = 0
        btnShowPassword.FlatStyle = FlatStyle.Flat
        btnShowPassword.Font = New Font("Arial Rounded MT Bold", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnShowPassword.ForeColor = SystemColors.ButtonHighlight
        btnShowPassword.Location = New Point(383, 298)
        btnShowPassword.Name = "btnShowPassword"
        btnShowPassword.Size = New Size(50, 23)
        btnShowPassword.TabIndex = 8
        btnShowPassword.Text = "SHOW"
        btnShowPassword.UseVisualStyleBackColor = False
        ' 
        ' chkSaveConnection
        ' 
        chkSaveConnection.AutoSize = True
        chkSaveConnection.BackColor = Color.Transparent
        chkSaveConnection.Font = New Font("Arial Rounded MT Bold", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkSaveConnection.ForeColor = Color.ForestGreen
        chkSaveConnection.Location = New Point(162, 337)
        chkSaveConnection.Name = "chkSaveConnection"
        chkSaveConnection.Size = New Size(132, 16)
        chkSaveConnection.TabIndex = 9
        chkSaveConnection.Text = "SAVE CONNECTION"
        chkSaveConnection.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Red
        btnExit.FlatStyle = FlatStyle.Popup
        btnExit.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = SystemColors.ButtonHighlight
        btnExit.Location = New Point(7, 12)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(65, 32)
        btnExit.TabIndex = 10
        btnExit.Text = "EXIT"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Roboto", 11.25F)
        Label1.ForeColor = Color.ForestGreen
        Label1.Location = New Point(28, 154)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 18)
        Label1.TabIndex = 11
        Label1.Text = "SERVER:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Roboto", 11.25F)
        Label2.ForeColor = Color.ForestGreen
        Label2.Location = New Point(77, 217)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 18)
        Label2.TabIndex = 12
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Roboto", 11.25F)
        Label3.ForeColor = Color.ForestGreen
        Label3.Location = New Point(27, 217)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 18)
        Label3.TabIndex = 13
        Label3.Text = "DATABASE:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Roboto", 11.25F)
        Label4.ForeColor = Color.ForestGreen
        Label4.Location = New Point(27, 257)
        Label4.Name = "Label4"
        Label4.Size = New Size(92, 18)
        Label4.TabIndex = 14
        Label4.Text = "USERNAME:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Roboto", 11.25F)
        Label5.ForeColor = Color.ForestGreen
        Label5.Location = New Point(27, 298)
        Label5.Name = "Label5"
        Label5.Size = New Size(90, 18)
        Label5.TabIndex = 15
        Label5.Text = "PASSWORD:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.ForestGreen
        Label6.Location = New Point(139, 188)
        Label6.Name = "Label6"
        Label6.Size = New Size(42, 15)
        Label6.TabIndex = 16
        Label6.Text = "PORT:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Roboto", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.ForestGreen
        Label7.Location = New Point(113, 105)
        Label7.Name = "Label7"
        Label7.Size = New Size(280, 18)
        Label7.TabIndex = 17
        Label7.Text = "E-VOTING DATABASE CONNECTION"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.BackgroundImageLayout = ImageLayout.None
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(199, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(111, 79)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 18
        PictureBox2.TabStop = False
        ' 
        ' frmDatabaseConnection
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = My.Resources.Resources.white_login
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(483, 683)
        ControlBox = False
        Controls.Add(PictureBox2)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Controls.Add(chkSaveConnection)
        Controls.Add(btnShowPassword)
        Controls.Add(btnConnect)
        Controls.Add(btnTestConnection)
        Controls.Add(lblStatus)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(txtDatabase)
        Controls.Add(txtPort)
        Controls.Add(txtServer)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmDatabaseConnection"
        StartPosition = FormStartPosition.CenterScreen
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtServer As TextBox
    Friend WithEvents txtPort As TextBox
    Friend WithEvents txtDatabase As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnTestConnection As Button
    Friend WithEvents btnConnect As Button
    Friend WithEvents btnShowPassword As Button
    Friend WithEvents chkSaveConnection As CheckBox
    Friend WithEvents btnExit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox2 As PictureBox
End Class
