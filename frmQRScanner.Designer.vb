<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmQRScanner
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmQRScanner))
        Label1 = New Label()
        picQRScanner = New PictureBox()
        PictureBox2 = New PictureBox()
        lblCameraStatus = New Label()
        btnExit = New Button()
        btnAdminDash = New Button()
        cboCamera = New ComboBox()
        Label2 = New Label()
        btnStartCamera = New Button()
        btnStopCamera = New Button()
        txtStudentID = New TextBox()
        btnVerifyID = New Button()
        Label5 = New Label()
        lblStudentIDVerify = New Label()
        lblStudentGrade = New Label()
        lblStudentName = New Label()
        Label6 = New Label()
        btnViewStats = New Button()
        picCamera = New PictureBox()
        PictureBox1 = New PictureBox()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        lblElectionStatus = New Label()
        CType(picQRScanner, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(picCamera, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.ForestGreen
        Label1.Location = New Point(364, 77)
        Label1.Name = "Label1"
        Label1.Size = New Size(474, 19)
        Label1.TabIndex = 0
        Label1.Text = "MICRO ASIA COLLEGE OF SCIENCE AND TECHNOLOGY, INC."
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picQRScanner
        ' 
        picQRScanner.BackColor = Color.Transparent
        picQRScanner.BorderStyle = BorderStyle.Fixed3D
        picQRScanner.Location = New Point(61, 47)
        picQRScanner.Name = "picQRScanner"
        picQRScanner.Size = New Size(452, 366)
        picQRScanner.TabIndex = 1
        picQRScanner.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.BackgroundImageLayout = ImageLayout.None
        PictureBox2.Enabled = False
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(569, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(77, 62)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' lblCameraStatus
        ' 
        lblCameraStatus.AutoSize = True
        lblCameraStatus.BackColor = Color.Transparent
        lblCameraStatus.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCameraStatus.ForeColor = Color.Black
        lblCameraStatus.Location = New Point(26, 543)
        lblCameraStatus.Name = "lblCameraStatus"
        lblCameraStatus.Size = New Size(226, 19)
        lblCameraStatus.TabIndex = 5
        lblCameraStatus.Text = "Status: SELECTING DEVICE"
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Red
        btnExit.BackgroundImageLayout = ImageLayout.Stretch
        btnExit.FlatAppearance.BorderSize = 0
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = SystemColors.ButtonHighlight
        btnExit.Location = New Point(1101, 12)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(85, 38)
        btnExit.TabIndex = 6
        btnExit.Text = "EXIT" & vbCrLf
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnAdminDash
        ' 
        btnAdminDash.BackColor = Color.LimeGreen
        btnAdminDash.BackgroundImageLayout = ImageLayout.Stretch
        btnAdminDash.FlatAppearance.BorderSize = 0
        btnAdminDash.FlatStyle = FlatStyle.Flat
        btnAdminDash.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdminDash.ForeColor = SystemColors.ButtonHighlight
        btnAdminDash.Location = New Point(12, 12)
        btnAdminDash.Name = "btnAdminDash"
        btnAdminDash.Size = New Size(85, 38)
        btnAdminDash.TabIndex = 8
        btnAdminDash.Text = "ADMIN"
        btnAdminDash.UseVisualStyleBackColor = False
        ' 
        ' cboCamera
        ' 
        cboCamera.BackColor = Color.White
        cboCamera.FlatStyle = FlatStyle.Popup
        cboCamera.Font = New Font("Arial Rounded MT Bold", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cboCamera.FormattingEnabled = True
        cboCamera.Location = New Point(277, 419)
        cboCamera.Name = "cboCamera"
        cboCamera.Size = New Size(146, 22)
        cboCamera.TabIndex = 9
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.ForestGreen
        Label2.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(109, 421)
        Label2.Name = "Label2"
        Label2.Size = New Size(167, 17)
        Label2.TabIndex = 10
        Label2.Text = "SELECTED CAMERA: "
        ' 
        ' btnStartCamera
        ' 
        btnStartCamera.BackColor = Color.Gray
        btnStartCamera.BackgroundImageLayout = ImageLayout.Stretch
        btnStartCamera.FlatAppearance.BorderSize = 0
        btnStartCamera.FlatStyle = FlatStyle.Flat
        btnStartCamera.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnStartCamera.ForeColor = SystemColors.ButtonHighlight
        btnStartCamera.Location = New Point(79, 454)
        btnStartCamera.Name = "btnStartCamera"
        btnStartCamera.Size = New Size(90, 66)
        btnStartCamera.TabIndex = 11
        btnStartCamera.Text = "START CAMERA"
        btnStartCamera.UseVisualStyleBackColor = False
        ' 
        ' btnStopCamera
        ' 
        btnStopCamera.BackColor = Color.Gray
        btnStopCamera.BackgroundImageLayout = ImageLayout.Stretch
        btnStopCamera.FlatAppearance.BorderSize = 0
        btnStopCamera.FlatStyle = FlatStyle.Flat
        btnStopCamera.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnStopCamera.ForeColor = SystemColors.ButtonHighlight
        btnStopCamera.Location = New Point(237, 454)
        btnStopCamera.Name = "btnStopCamera"
        btnStopCamera.Size = New Size(90, 66)
        btnStopCamera.TabIndex = 12
        btnStopCamera.Text = "STOP CAMERA"
        btnStopCamera.UseVisualStyleBackColor = False
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtStudentID.Location = New Point(68, 77)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(160, 25)
        txtStudentID.TabIndex = 13
        ' 
        ' btnVerifyID
        ' 
        btnVerifyID.BackColor = Color.ForestGreen
        btnVerifyID.BackgroundImageLayout = ImageLayout.Stretch
        btnVerifyID.FlatAppearance.BorderSize = 0
        btnVerifyID.FlatStyle = FlatStyle.Flat
        btnVerifyID.Font = New Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnVerifyID.ForeColor = SystemColors.ButtonHighlight
        btnVerifyID.Location = New Point(243, 77)
        btnVerifyID.Name = "btnVerifyID"
        btnVerifyID.Size = New Size(86, 25)
        btnVerifyID.TabIndex = 15
        btnVerifyID.Text = "VERIFY"
        btnVerifyID.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(65, 56)
        Label5.Name = "Label5"
        Label5.Size = New Size(112, 18)
        Label5.TabIndex = 18
        Label5.Text = "STUDENT ID:"
        ' 
        ' lblStudentIDVerify
        ' 
        lblStudentIDVerify.AutoSize = True
        lblStudentIDVerify.BackColor = Color.Transparent
        lblStudentIDVerify.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblStudentIDVerify.Location = New Point(68, 224)
        lblStudentIDVerify.Name = "lblStudentIDVerify"
        lblStudentIDVerify.Size = New Size(160, 20)
        lblStudentIDVerify.TabIndex = 24
        lblStudentIDVerify.Text = "Shows if ID is registered"
        ' 
        ' lblStudentGrade
        ' 
        lblStudentGrade.AutoSize = True
        lblStudentGrade.BackColor = Color.Transparent
        lblStudentGrade.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblStudentGrade.Location = New Point(68, 193)
        lblStudentGrade.Name = "lblStudentGrade"
        lblStudentGrade.Size = New Size(77, 20)
        lblStudentGrade.TabIndex = 23
        lblStudentGrade.Text = "Grade\Year"
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.BackColor = Color.Transparent
        lblStudentName.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblStudentName.Location = New Point(68, 162)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(44, 20)
        lblStudentName.TabIndex = 22
        lblStudentName.Text = "Name"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        Label6.Location = New Point(65, 128)
        Label6.Name = "Label6"
        Label6.Size = New Size(109, 20)
        Label6.TabIndex = 21
        Label6.Text = "STUDENT INFO:"
        ' 
        ' btnViewStats
        ' 
        btnViewStats.BackColor = Color.Gray
        btnViewStats.BackgroundImageLayout = ImageLayout.Stretch
        btnViewStats.FlatAppearance.BorderSize = 0
        btnViewStats.FlatStyle = FlatStyle.Flat
        btnViewStats.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnViewStats.ForeColor = SystemColors.ButtonHighlight
        btnViewStats.Location = New Point(403, 454)
        btnViewStats.Name = "btnViewStats"
        btnViewStats.Size = New Size(90, 66)
        btnViewStats.TabIndex = 21
        btnViewStats.Text = "VIEW TALLY"
        btnViewStats.UseVisualStyleBackColor = False
        ' 
        ' picCamera
        ' 
        picCamera.BackColor = Color.ForestGreen
        picCamera.Location = New Point(26, 21)
        picCamera.Name = "picCamera"
        picCamera.Size = New Size(523, 519)
        picCamera.TabIndex = 22
        picCamera.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.BackgroundImage = My.Resources.Resources.white_statistics
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(625, 416)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(573, 334)
        PictureBox1.TabIndex = 23
        PictureBox1.TabStop = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(lblStudentIDVerify)
        GroupBox1.Controls.Add(lblStudentGrade)
        GroupBox1.Controls.Add(lblStudentName)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(btnVerifyID)
        GroupBox1.Controls.Add(txtStudentID)
        GroupBox1.FlatStyle = FlatStyle.Popup
        GroupBox1.Font = New Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.ForestGreen
        GroupBox1.ImeMode = ImeMode.NoControl
        GroupBox1.Location = New Point(744, 131)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(442, 279)
        GroupBox1.TabIndex = 25
        GroupBox1.TabStop = False
        GroupBox1.Text = "*IF NO QR CODE, PLEASE PROVIDE BELOW:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Transparent
        GroupBox2.Controls.Add(lblElectionStatus)
        GroupBox2.Controls.Add(lblCameraStatus)
        GroupBox2.Controls.Add(btnViewStats)
        GroupBox2.Controls.Add(picQRScanner)
        GroupBox2.Controls.Add(btnStopCamera)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(btnStartCamera)
        GroupBox2.Controls.Add(cboCamera)
        GroupBox2.Controls.Add(picCamera)
        GroupBox2.Font = New Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.ForestGreen
        GroupBox2.Location = New Point(41, 108)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(581, 607)
        GroupBox2.TabIndex = 26
        GroupBox2.TabStop = False
        GroupBox2.Text = "QR SCANNER"
        ' 
        ' lblElectionStatus
        ' 
        lblElectionStatus.AutoSize = True
        lblElectionStatus.BackColor = Color.Transparent
        lblElectionStatus.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblElectionStatus.ForeColor = Color.Black
        lblElectionStatus.Location = New Point(26, 568)
        lblElectionStatus.Name = "lblElectionStatus"
        lblElectionStatus.Size = New Size(256, 19)
        lblElectionStatus.TabIndex = 23
        lblElectionStatus.Text = "Status: if election is active or not"
        ' 
        ' frmQRScanner
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(1198, 748)
        ControlBox = False
        Controls.Add(GroupBox1)
        Controls.Add(btnExit)
        Controls.Add(btnAdminDash)
        Controls.Add(PictureBox2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox2)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmQRScanner"
        StartPosition = FormStartPosition.CenterScreen
        CType(picQRScanner, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(picCamera, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents picQRScanner As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblCameraStatus As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAdminDash As Button
    Friend WithEvents cboCamera As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnStartCamera As Button
    Friend WithEvents btnStopCamera As Button
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents btnVerifyID As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents lblStudentIDVerify As Label
    Friend WithEvents lblStudentGrade As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents btnViewStats As Button
    Friend WithEvents picCamera As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblElectionStatus As Label

End Class
