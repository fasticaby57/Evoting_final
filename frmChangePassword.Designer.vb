<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangePassword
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangePassword))
        Label1 = New Label()
        txtNewUsername = New TextBox()
        txtNewPassword = New TextBox()
        txtConfirmPassword = New TextBox()
        btnSaveChanges = New Button()
        btnCancel = New Button()
        btnShowNew = New Button()
        btnShowConfirm = New Button()
        PictureBox2 = New PictureBox()
        Label5 = New Label()
        GroupBox3 = New GroupBox()
        GroupBox4 = New GroupBox()
        GroupBox5 = New GroupBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox5.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.ForestGreen
        Label1.Location = New Point(96, 97)
        Label1.Name = "Label1"
        Label1.Size = New Size(277, 22)
        Label1.TabIndex = 0
        Label1.Text = "CHANGE ACCOUNT DETAILS"
        ' 
        ' txtNewUsername
        ' 
        txtNewUsername.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNewUsername.Location = New Point(6, 22)
        txtNewUsername.Name = "txtNewUsername"
        txtNewUsername.Size = New Size(247, 26)
        txtNewUsername.TabIndex = 4
        ' 
        ' txtNewPassword
        ' 
        txtNewPassword.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNewPassword.Location = New Point(6, 22)
        txtNewPassword.Name = "txtNewPassword"
        txtNewPassword.PasswordChar = "*"c
        txtNewPassword.Size = New Size(247, 26)
        txtNewPassword.TabIndex = 5
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtConfirmPassword.Location = New Point(6, 22)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.PasswordChar = "*"c
        txtConfirmPassword.Size = New Size(249, 26)
        txtConfirmPassword.TabIndex = 7
        ' 
        ' btnSaveChanges
        ' 
        btnSaveChanges.BackColor = Color.ForestGreen
        btnSaveChanges.BackgroundImageLayout = ImageLayout.Stretch
        btnSaveChanges.FlatAppearance.BorderSize = 0
        btnSaveChanges.FlatStyle = FlatStyle.Flat
        btnSaveChanges.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSaveChanges.ForeColor = SystemColors.ButtonHighlight
        btnSaveChanges.Location = New Point(106, 387)
        btnSaveChanges.Name = "btnSaveChanges"
        btnSaveChanges.Size = New Size(104, 43)
        btnSaveChanges.TabIndex = 12
        btnSaveChanges.Text = "SAVE CHANGES"
        btnSaveChanges.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.ForestGreen
        btnCancel.BackgroundImageLayout = ImageLayout.Stretch
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.ForeColor = SystemColors.ButtonHighlight
        btnCancel.Location = New Point(249, 387)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(104, 43)
        btnCancel.TabIndex = 13
        btnCancel.Text = "CANCEL CHANGES"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' btnShowNew
        ' 
        btnShowNew.BackColor = Color.DarkGreen
        btnShowNew.FlatAppearance.BorderSize = 0
        btnShowNew.FlatStyle = FlatStyle.Flat
        btnShowNew.ForeColor = SystemColors.ButtonHighlight
        btnShowNew.Location = New Point(367, 265)
        btnShowNew.Name = "btnShowNew"
        btnShowNew.Size = New Size(50, 23)
        btnShowNew.TabIndex = 15
        btnShowNew.Text = "SHOW"
        btnShowNew.UseVisualStyleBackColor = False
        ' 
        ' btnShowConfirm
        ' 
        btnShowConfirm.BackColor = Color.DarkGreen
        btnShowConfirm.FlatAppearance.BorderSize = 0
        btnShowConfirm.FlatStyle = FlatStyle.Flat
        btnShowConfirm.ForeColor = SystemColors.ButtonHighlight
        btnShowConfirm.Location = New Point(367, 335)
        btnShowConfirm.Name = "btnShowConfirm"
        btnShowConfirm.Size = New Size(50, 23)
        btnShowConfirm.TabIndex = 16
        btnShowConfirm.Text = "SHOW"
        btnShowConfirm.UseVisualStyleBackColor = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(203, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(74, 69)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 18
        PictureBox2.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(104, 287)
        Label5.Name = "Label5"
        Label5.Size = New Size(121, 16)
        Label5.TabIndex = 10
        Label5.Text = "NEW PASSWORD:"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.Transparent
        GroupBox3.Controls.Add(txtNewUsername)
        GroupBox3.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox3.ForeColor = Color.ForestGreen
        GroupBox3.Location = New Point(100, 173)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(261, 58)
        GroupBox3.TabIndex = 21
        GroupBox3.TabStop = False
        GroupBox3.Text = "NEW USERNAME"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.Transparent
        GroupBox4.Controls.Add(txtNewPassword)
        GroupBox4.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox4.ForeColor = Color.ForestGreen
        GroupBox4.Location = New Point(100, 242)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(261, 58)
        GroupBox4.TabIndex = 22
        GroupBox4.TabStop = False
        GroupBox4.Text = "NEW PASSWORD"
        ' 
        ' GroupBox5
        ' 
        GroupBox5.BackColor = Color.Transparent
        GroupBox5.Controls.Add(txtConfirmPassword)
        GroupBox5.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox5.ForeColor = Color.ForestGreen
        GroupBox5.Location = New Point(100, 313)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Size = New Size(261, 58)
        GroupBox5.TabIndex = 23
        GroupBox5.TabStop = False
        GroupBox5.Text = "CONFIRM PASSWORD"
        ' 
        ' frmChangePassword
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.DarkGreen
        BackgroundImage = My.Resources.Resources.white_login
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(483, 683)
        ControlBox = False
        Controls.Add(GroupBox5)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox3)
        Controls.Add(PictureBox2)
        Controls.Add(btnShowConfirm)
        Controls.Add(btnShowNew)
        Controls.Add(btnCancel)
        Controls.Add(btnSaveChanges)
        Controls.Add(Label5)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmChangePassword"
        StartPosition = FormStartPosition.CenterScreen
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox5.ResumeLayout(False)
        GroupBox5.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtNewUsername As TextBox
    Friend WithEvents txtNewPassword As TextBox
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents btnSaveChanges As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnShowNew As Button
    Friend WithEvents btnShowConfirm As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents GroupBox5 As GroupBox
End Class
