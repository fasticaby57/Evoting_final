<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVotingBallot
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVotingBallot))
        pnlBallotContainer = New Panel()
        Label6 = New Label()
        lblGradeLevel = New Label()
        lblStudentID = New Label()
        lblVoterName = New Label()
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        btnReviewVotes = New Button()
        btnClearAll = New Button()
        btnCancel = New Button()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlBallotContainer
        ' 
        pnlBallotContainer.AutoScroll = True
        pnlBallotContainer.BackColor = Color.Transparent
        pnlBallotContainer.BackgroundImageLayout = ImageLayout.Zoom
        pnlBallotContainer.Font = New Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        pnlBallotContainer.ForeColor = SystemColors.ActiveCaptionText
        pnlBallotContainer.Location = New Point(12, 139)
        pnlBallotContainer.Name = "pnlBallotContainer"
        pnlBallotContainer.Size = New Size(1174, 466)
        pnlBallotContainer.TabIndex = 0
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.ForestGreen
        Label6.Location = New Point(705, 117)
        Label6.Name = "Label6"
        Label6.Size = New Size(481, 19)
        Label6.TabIndex = 12
        Label6.Text = "This is the OFFICIAL BALLOT for the school's electoral period."
        ' 
        ' lblGradeLevel
        ' 
        lblGradeLevel.AutoSize = True
        lblGradeLevel.BackColor = Color.Transparent
        lblGradeLevel.Font = New Font("Arial", 12F)
        lblGradeLevel.ForeColor = Color.ForestGreen
        lblGradeLevel.Location = New Point(16, 52)
        lblGradeLevel.Name = "lblGradeLevel"
        lblGradeLevel.Size = New Size(149, 18)
        lblGradeLevel.TabIndex = 11
        lblGradeLevel.Text = "GRADE / COURSE:"
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.BackColor = Color.Transparent
        lblStudentID.Font = New Font("Arial", 12F)
        lblStudentID.ForeColor = Color.ForestGreen
        lblStudentID.Location = New Point(16, 75)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(105, 18)
        lblStudentID.TabIndex = 10
        lblStudentID.Text = "STUDENT ID:"
        ' 
        ' lblVoterName
        ' 
        lblVoterName.AutoSize = True
        lblVoterName.BackColor = Color.Transparent
        lblVoterName.Font = New Font("Arial", 12F)
        lblVoterName.ForeColor = Color.ForestGreen
        lblVoterName.Location = New Point(16, 29)
        lblVoterName.Name = "lblVoterName"
        lblVoterName.Size = New Size(136, 18)
        lblVoterName.TabIndex = 9
        lblVoterName.Text = "STUDENT NAME:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.DarkGreen
        Label1.Location = New Point(364, 83)
        Label1.Name = "Label1"
        Label1.Size = New Size(470, 19)
        Label1.TabIndex = 1
        Label1.Text = "MIRCO ASIA COLLEGE OF SCIENCE AND TECHNOLOGY, INC"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(558, 11)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(74, 69)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 4
        PictureBox2.TabStop = False
        ' 
        ' btnReviewVotes
        ' 
        btnReviewVotes.BackColor = Color.ForestGreen
        btnReviewVotes.BackgroundImageLayout = ImageLayout.Stretch
        btnReviewVotes.FlatStyle = FlatStyle.Flat
        btnReviewVotes.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnReviewVotes.ForeColor = SystemColors.ButtonHighlight
        btnReviewVotes.Location = New Point(17, 24)
        btnReviewVotes.Name = "btnReviewVotes"
        btnReviewVotes.Size = New Size(124, 25)
        btnReviewVotes.TabIndex = 13
        btnReviewVotes.Text = "SUBMIT VOTE"
        btnReviewVotes.UseVisualStyleBackColor = False
        ' 
        ' btnClearAll
        ' 
        btnClearAll.BackColor = Color.ForestGreen
        btnClearAll.BackgroundImageLayout = ImageLayout.Stretch
        btnClearAll.FlatAppearance.BorderSize = 0
        btnClearAll.FlatStyle = FlatStyle.Flat
        btnClearAll.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClearAll.ForeColor = SystemColors.ButtonHighlight
        btnClearAll.Location = New Point(17, 67)
        btnClearAll.Name = "btnClearAll"
        btnClearAll.Size = New Size(124, 25)
        btnClearAll.TabIndex = 14
        btnClearAll.Text = "CLEAR ALL"
        btnClearAll.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.ForestGreen
        btnCancel.BackgroundImageLayout = ImageLayout.Stretch
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.ForeColor = SystemColors.ButtonHighlight
        btnCancel.Location = New Point(174, 45)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(124, 23)
        btnCancel.TabIndex = 15
        btnCancel.Text = "CANCEL"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(lblGradeLevel)
        GroupBox1.Controls.Add(lblVoterName)
        GroupBox1.Controls.Add(lblStudentID)
        GroupBox1.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.ForestGreen
        GroupBox1.Location = New Point(36, 611)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(596, 106)
        GroupBox1.TabIndex = 16
        GroupBox1.TabStop = False
        GroupBox1.Text = "ACCOUNT DETAILS:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Transparent
        GroupBox2.Controls.Add(btnCancel)
        GroupBox2.Controls.Add(btnClearAll)
        GroupBox2.Controls.Add(btnReviewVotes)
        GroupBox2.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.ForestGreen
        GroupBox2.Location = New Point(765, 611)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(318, 106)
        GroupBox2.TabIndex = 17
        GroupBox2.TabStop = False
        GroupBox2.Text = "VOTER CONTROLS"
        ' 
        ' frmVotingBallot
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(1198, 748)
        ControlBox = False
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(Label6)
        Controls.Add(pnlBallotContainer)
        Controls.Add(PictureBox2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmVotingBallot"
        StartPosition = FormStartPosition.CenterScreen
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlBallotContainer As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblVoterName As Label
    Friend WithEvents lblStudentID As Label
    Friend WithEvents lblGradeLevel As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents btnReviewVotes As Button
    Friend WithEvents btnClearAll As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
End Class
