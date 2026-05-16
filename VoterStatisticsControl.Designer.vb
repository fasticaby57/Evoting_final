<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VoterStatisticsControl
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        lblLastUpdated = New Label()
        lblGrade7Percent = New Label()
        lblGrade8Percent = New Label()
        prgGrade8 = New ProgressBar()
        prgGrade7 = New ProgressBar()
        prgYear1 = New ProgressBar()
        prgYear2 = New ProgressBar()
        lblYear2Percent = New Label()
        lblYear1Percent = New Label()
        prgYear3 = New ProgressBar()
        prgYear4 = New ProgressBar()
        lblYear4Percent = New Label()
        lblYear3Percent = New Label()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        prgGrade9 = New ProgressBar()
        prgGrade10 = New ProgressBar()
        lblGrade10Percent = New Label()
        lblGrade9Percent = New Label()
        Label13 = New Label()
        Label14 = New Label()
        prgGrade11 = New ProgressBar()
        prgGrade12 = New ProgressBar()
        lblGrade12Percent = New Label()
        lblGrade11Percent = New Label()
        lblHSTotalVoters = New Label()
        prgHSOverall = New ProgressBar()
        lblHSVotesCast = New Label()
        lblHSRemaining = New Label()
        lblCollegeRemaining = New Label()
        prgCollegeOverall = New ProgressBar()
        lblCollegeVotesCast = New Label()
        lblCollegeTotalVoters = New Label()
        Label7 = New Label()
        Label8 = New Label()
        SuspendLayout()
        ' 
        ' lblLastUpdated
        ' 
        lblLastUpdated.AutoSize = True
        lblLastUpdated.BackColor = Color.Transparent
        lblLastUpdated.Font = New Font("Arial", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblLastUpdated.ForeColor = SystemColors.ActiveCaptionText
        lblLastUpdated.Location = New Point(23, 480)
        lblLastUpdated.Name = "lblLastUpdated"
        lblLastUpdated.Size = New Size(139, 18)
        lblLastUpdated.TabIndex = 0
        lblLastUpdated.Text = "LAST UPDATED:"
        ' 
        ' lblGrade7Percent
        ' 
        lblGrade7Percent.AutoSize = True
        lblGrade7Percent.BackColor = Color.Transparent
        lblGrade7Percent.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblGrade7Percent.ForeColor = SystemColors.ActiveCaptionText
        lblGrade7Percent.Location = New Point(163, 197)
        lblGrade7Percent.Name = "lblGrade7Percent"
        lblGrade7Percent.Size = New Size(24, 20)
        lblGrade7Percent.TabIndex = 4
        lblGrade7Percent.Text = "g7"
        ' 
        ' lblGrade8Percent
        ' 
        lblGrade8Percent.AutoSize = True
        lblGrade8Percent.BackColor = Color.Transparent
        lblGrade8Percent.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblGrade8Percent.ForeColor = SystemColors.ActiveCaptionText
        lblGrade8Percent.Location = New Point(163, 228)
        lblGrade8Percent.Name = "lblGrade8Percent"
        lblGrade8Percent.Size = New Size(24, 20)
        lblGrade8Percent.TabIndex = 5
        lblGrade8Percent.Text = "g8"
        ' 
        ' prgGrade8
        ' 
        prgGrade8.Location = New Point(350, 228)
        prgGrade8.Name = "prgGrade8"
        prgGrade8.Size = New Size(120, 20)
        prgGrade8.TabIndex = 6
        ' 
        ' prgGrade7
        ' 
        prgGrade7.Location = New Point(350, 197)
        prgGrade7.Name = "prgGrade7"
        prgGrade7.Size = New Size(120, 20)
        prgGrade7.TabIndex = 7
        ' 
        ' prgYear1
        ' 
        prgYear1.Location = New Point(929, 206)
        prgYear1.Name = "prgYear1"
        prgYear1.Size = New Size(117, 20)
        prgYear1.TabIndex = 11
        ' 
        ' prgYear2
        ' 
        prgYear2.Location = New Point(929, 237)
        prgYear2.Name = "prgYear2"
        prgYear2.Size = New Size(117, 18)
        prgYear2.TabIndex = 10
        ' 
        ' lblYear2Percent
        ' 
        lblYear2Percent.AutoSize = True
        lblYear2Percent.BackColor = Color.Transparent
        lblYear2Percent.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblYear2Percent.ForeColor = SystemColors.ActiveCaptionText
        lblYear2Percent.Location = New Point(738, 235)
        lblYear2Percent.Name = "lblYear2Percent"
        lblYear2Percent.Size = New Size(40, 20)
        lblYear2Percent.TabIndex = 9
        lblYear2Percent.Text = "2ndY"
        ' 
        ' lblYear1Percent
        ' 
        lblYear1Percent.AutoSize = True
        lblYear1Percent.BackColor = Color.Transparent
        lblYear1Percent.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblYear1Percent.ForeColor = SystemColors.ActiveCaptionText
        lblYear1Percent.Location = New Point(739, 206)
        lblYear1Percent.Name = "lblYear1Percent"
        lblYear1Percent.Size = New Size(35, 20)
        lblYear1Percent.TabIndex = 8
        lblYear1Percent.Text = "1stY"
        ' 
        ' prgYear3
        ' 
        prgYear3.Location = New Point(929, 266)
        prgYear3.Name = "prgYear3"
        prgYear3.Size = New Size(117, 20)
        prgYear3.TabIndex = 15
        ' 
        ' prgYear4
        ' 
        prgYear4.Location = New Point(930, 299)
        prgYear4.Name = "prgYear4"
        prgYear4.Size = New Size(117, 17)
        prgYear4.TabIndex = 14
        ' 
        ' lblYear4Percent
        ' 
        lblYear4Percent.AutoSize = True
        lblYear4Percent.BackColor = Color.Transparent
        lblYear4Percent.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblYear4Percent.ForeColor = SystemColors.ActiveCaptionText
        lblYear4Percent.Location = New Point(740, 296)
        lblYear4Percent.Name = "lblYear4Percent"
        lblYear4Percent.Size = New Size(36, 20)
        lblYear4Percent.TabIndex = 13
        lblYear4Percent.Text = "4thY"
        ' 
        ' lblYear3Percent
        ' 
        lblYear3Percent.AutoSize = True
        lblYear3Percent.BackColor = Color.Transparent
        lblYear3Percent.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblYear3Percent.ForeColor = SystemColors.ActiveCaptionText
        lblYear3Percent.Location = New Point(740, 266)
        lblYear3Percent.Name = "lblYear3Percent"
        lblYear3Percent.Size = New Size(37, 20)
        lblYear3Percent.TabIndex = 12
        lblYear3Percent.Text = "3rdY"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ActiveCaptionText
        Label1.Location = New Point(72, 197)
        Label1.Name = "Label1"
        Label1.Size = New Size(68, 20)
        Label1.TabIndex = 17
        Label1.Text = "GRADE 7:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(72, 228)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 20)
        Label2.TabIndex = 18
        Label2.Text = "GRADE 8:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.ActiveCaptionText
        Label3.Location = New Point(649, 206)
        Label3.Name = "Label3"
        Label3.Size = New Size(76, 20)
        Label3.TabIndex = 19
        Label3.Text = "1ST YEAR:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        Label4.ForeColor = SystemColors.ActiveCaptionText
        Label4.Location = New Point(648, 235)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 20)
        Label4.TabIndex = 20
        Label4.Text = "2ND YEAR:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        Label5.ForeColor = SystemColors.ActiveCaptionText
        Label5.Location = New Point(649, 266)
        Label5.Name = "Label5"
        Label5.Size = New Size(77, 20)
        Label5.TabIndex = 21
        Label5.Text = "3RD YEAR:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        Label6.ForeColor = SystemColors.ActiveCaptionText
        Label6.Location = New Point(649, 296)
        Label6.Name = "Label6"
        Label6.Size = New Size(76, 20)
        Label6.TabIndex = 22
        Label6.Text = "4TH YEAR:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        Label9.ForeColor = SystemColors.ActiveCaptionText
        Label9.Location = New Point(72, 287)
        Label9.Name = "Label9"
        Label9.Size = New Size(75, 20)
        Label9.TabIndex = 30
        Label9.Text = "GRADE 10:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        Label10.ForeColor = SystemColors.ActiveCaptionText
        Label10.Location = New Point(72, 258)
        Label10.Name = "Label10"
        Label10.Size = New Size(68, 20)
        Label10.TabIndex = 29
        Label10.Text = "GRADE 9:"
        ' 
        ' prgGrade9
        ' 
        prgGrade9.Location = New Point(350, 258)
        prgGrade9.Name = "prgGrade9"
        prgGrade9.Size = New Size(120, 20)
        prgGrade9.TabIndex = 28
        ' 
        ' prgGrade10
        ' 
        prgGrade10.Location = New Point(350, 287)
        prgGrade10.Name = "prgGrade10"
        prgGrade10.Size = New Size(120, 20)
        prgGrade10.TabIndex = 27
        ' 
        ' lblGrade10Percent
        ' 
        lblGrade10Percent.AutoSize = True
        lblGrade10Percent.BackColor = Color.Transparent
        lblGrade10Percent.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblGrade10Percent.ForeColor = SystemColors.ActiveCaptionText
        lblGrade10Percent.Location = New Point(163, 287)
        lblGrade10Percent.Name = "lblGrade10Percent"
        lblGrade10Percent.Size = New Size(31, 20)
        lblGrade10Percent.TabIndex = 26
        lblGrade10Percent.Text = "g10"
        ' 
        ' lblGrade9Percent
        ' 
        lblGrade9Percent.AutoSize = True
        lblGrade9Percent.BackColor = Color.Transparent
        lblGrade9Percent.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblGrade9Percent.ForeColor = SystemColors.ActiveCaptionText
        lblGrade9Percent.Location = New Point(163, 258)
        lblGrade9Percent.Name = "lblGrade9Percent"
        lblGrade9Percent.Size = New Size(24, 20)
        lblGrade9Percent.TabIndex = 25
        lblGrade9Percent.Text = "g9"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        Label13.ForeColor = SystemColors.ActiveCaptionText
        Label13.Location = New Point(72, 347)
        Label13.Name = "Label13"
        Label13.Size = New Size(75, 20)
        Label13.TabIndex = 36
        Label13.Text = "GRADE 12:"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        Label14.ForeColor = SystemColors.ActiveCaptionText
        Label14.Location = New Point(72, 317)
        Label14.Name = "Label14"
        Label14.Size = New Size(75, 20)
        Label14.TabIndex = 35
        Label14.Text = "GRADE 11:"
        ' 
        ' prgGrade11
        ' 
        prgGrade11.Location = New Point(350, 317)
        prgGrade11.Name = "prgGrade11"
        prgGrade11.Size = New Size(120, 20)
        prgGrade11.TabIndex = 34
        ' 
        ' prgGrade12
        ' 
        prgGrade12.Location = New Point(350, 347)
        prgGrade12.Name = "prgGrade12"
        prgGrade12.Size = New Size(120, 20)
        prgGrade12.TabIndex = 33
        ' 
        ' lblGrade12Percent
        ' 
        lblGrade12Percent.AutoSize = True
        lblGrade12Percent.BackColor = Color.Transparent
        lblGrade12Percent.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblGrade12Percent.ForeColor = SystemColors.ActiveCaptionText
        lblGrade12Percent.Location = New Point(163, 347)
        lblGrade12Percent.Name = "lblGrade12Percent"
        lblGrade12Percent.Size = New Size(31, 20)
        lblGrade12Percent.TabIndex = 32
        lblGrade12Percent.Text = "g12"
        ' 
        ' lblGrade11Percent
        ' 
        lblGrade11Percent.AutoSize = True
        lblGrade11Percent.BackColor = Color.Transparent
        lblGrade11Percent.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblGrade11Percent.ForeColor = SystemColors.ActiveCaptionText
        lblGrade11Percent.Location = New Point(163, 317)
        lblGrade11Percent.Name = "lblGrade11Percent"
        lblGrade11Percent.Size = New Size(31, 20)
        lblGrade11Percent.TabIndex = 31
        lblGrade11Percent.Text = "g11"
        ' 
        ' lblHSTotalVoters
        ' 
        lblHSTotalVoters.AutoSize = True
        lblHSTotalVoters.BackColor = Color.Transparent
        lblHSTotalVoters.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblHSTotalVoters.ForeColor = SystemColors.ActiveCaptionText
        lblHSTotalVoters.Location = New Point(18, 68)
        lblHSTotalVoters.Name = "lblHSTotalVoters"
        lblHSTotalVoters.Size = New Size(101, 20)
        lblHSTotalVoters.TabIndex = 37
        lblHSTotalVoters.Text = "Eligible Voters:"
        ' 
        ' prgHSOverall
        ' 
        prgHSOverall.Location = New Point(350, 64)
        prgHSOverall.Name = "prgHSOverall"
        prgHSOverall.Size = New Size(120, 24)
        prgHSOverall.TabIndex = 40
        ' 
        ' lblHSVotesCast
        ' 
        lblHSVotesCast.AutoSize = True
        lblHSVotesCast.BackColor = Color.Transparent
        lblHSVotesCast.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblHSVotesCast.ForeColor = SystemColors.ActiveCaptionText
        lblHSVotesCast.Location = New Point(18, 103)
        lblHSVotesCast.Name = "lblHSVotesCast"
        lblHSVotesCast.Size = New Size(121, 20)
        lblHSVotesCast.TabIndex = 39
        lblHSVotesCast.Text = "Total Votes Casted"
        ' 
        ' lblHSRemaining
        ' 
        lblHSRemaining.AutoSize = True
        lblHSRemaining.BackColor = Color.Transparent
        lblHSRemaining.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold)
        lblHSRemaining.ForeColor = SystemColors.ActiveCaptionText
        lblHSRemaining.Location = New Point(18, 140)
        lblHSRemaining.Name = "lblHSRemaining"
        lblHSRemaining.Size = New Size(132, 20)
        lblHSRemaining.TabIndex = 41
        lblHSRemaining.Text = "Remaining Students"
        ' 
        ' lblCollegeRemaining
        ' 
        lblCollegeRemaining.AutoSize = True
        lblCollegeRemaining.BackColor = Color.Transparent
        lblCollegeRemaining.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblCollegeRemaining.ForeColor = SystemColors.ActiveCaptionText
        lblCollegeRemaining.Location = New Point(592, 140)
        lblCollegeRemaining.Name = "lblCollegeRemaining"
        lblCollegeRemaining.Size = New Size(135, 20)
        lblCollegeRemaining.TabIndex = 45
        lblCollegeRemaining.Text = "Remaining Students"
        ' 
        ' prgCollegeOverall
        ' 
        prgCollegeOverall.Location = New Point(929, 68)
        prgCollegeOverall.Name = "prgCollegeOverall"
        prgCollegeOverall.Size = New Size(118, 24)
        prgCollegeOverall.TabIndex = 44
        ' 
        ' lblCollegeVotesCast
        ' 
        lblCollegeVotesCast.AutoSize = True
        lblCollegeVotesCast.BackColor = Color.Transparent
        lblCollegeVotesCast.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblCollegeVotesCast.ForeColor = SystemColors.ActiveCaptionText
        lblCollegeVotesCast.Location = New Point(592, 103)
        lblCollegeVotesCast.Name = "lblCollegeVotesCast"
        lblCollegeVotesCast.Size = New Size(125, 20)
        lblCollegeVotesCast.TabIndex = 43
        lblCollegeVotesCast.Text = "Total Votes Casted"
        ' 
        ' lblCollegeTotalVoters
        ' 
        lblCollegeTotalVoters.AutoSize = True
        lblCollegeTotalVoters.BackColor = Color.Transparent
        lblCollegeTotalVoters.Font = New Font("Arial Narrow", 12F, FontStyle.Bold)
        lblCollegeTotalVoters.ForeColor = SystemColors.ActiveCaptionText
        lblCollegeTotalVoters.Location = New Point(592, 68)
        lblCollegeTotalVoters.Name = "lblCollegeTotalVoters"
        lblCollegeTotalVoters.Size = New Size(105, 20)
        lblCollegeTotalVoters.TabIndex = 42
        lblCollegeTotalVoters.Text = "Eligible Voters:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.White
        Label7.Font = New Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(163, 25)
        Label7.Name = "Label7"
        Label7.Size = New Size(184, 19)
        Label7.TabIndex = 46
        Label7.Text = "HIGH SCHOOL (SSLG)"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(762, 25)
        Label8.Name = "Label8"
        Label8.Size = New Size(150, 19)
        Label8.TabIndex = 47
        Label8.Text = "COLLEGE (MSBC)"
        ' 
        ' VoterStatisticsControl
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = My.Resources.Resources.white_statistics
        BackgroundImageLayout = ImageLayout.Zoom
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(lblCollegeRemaining)
        Controls.Add(prgCollegeOverall)
        Controls.Add(lblCollegeVotesCast)
        Controls.Add(lblCollegeTotalVoters)
        Controls.Add(lblHSRemaining)
        Controls.Add(prgHSOverall)
        Controls.Add(lblHSVotesCast)
        Controls.Add(lblHSTotalVoters)
        Controls.Add(Label13)
        Controls.Add(Label14)
        Controls.Add(prgGrade11)
        Controls.Add(prgGrade12)
        Controls.Add(lblGrade12Percent)
        Controls.Add(lblGrade11Percent)
        Controls.Add(Label9)
        Controls.Add(Label10)
        Controls.Add(prgGrade9)
        Controls.Add(prgGrade10)
        Controls.Add(lblGrade10Percent)
        Controls.Add(lblGrade9Percent)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(prgYear3)
        Controls.Add(prgYear4)
        Controls.Add(lblYear4Percent)
        Controls.Add(lblYear3Percent)
        Controls.Add(prgYear1)
        Controls.Add(prgYear2)
        Controls.Add(lblYear2Percent)
        Controls.Add(lblYear1Percent)
        Controls.Add(prgGrade7)
        Controls.Add(prgGrade8)
        Controls.Add(lblGrade8Percent)
        Controls.Add(lblGrade7Percent)
        Controls.Add(lblLastUpdated)
        Name = "VoterStatisticsControl"
        Size = New Size(1102, 542)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblLastUpdated As Label
    Friend WithEvents lblGrade7Percent As Label
    Friend WithEvents lblGrade8Percent As Label
    Friend WithEvents prgGrade8 As ProgressBar
    Friend WithEvents prgGrade7 As ProgressBar
    Friend WithEvents prgYear1 As ProgressBar
    Friend WithEvents prgYear2 As ProgressBar
    Friend WithEvents lblYear2Percent As Label
    Friend WithEvents lblYear1Percent As Label
    Friend WithEvents prgYear3 As ProgressBar
    Friend WithEvents prgYear4 As ProgressBar
    Friend WithEvents lblYear4Percent As Label
    Friend WithEvents lblYear3Percent As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents prgGrade9 As ProgressBar
    Friend WithEvents prgGrade10 As ProgressBar
    Friend WithEvents lblGrade10Percent As Label
    Friend WithEvents lblGrade9Percent As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents prgGrade11 As ProgressBar
    Friend WithEvents prgGrade12 As ProgressBar
    Friend WithEvents lblGrade12Percent As Label
    Friend WithEvents lblGrade11Percent As Label
    Friend WithEvents lblHSTotalVoters As Label
    Friend WithEvents prgHSOverall As ProgressBar
    Friend WithEvents lblHSVotesCast As Label
    Friend WithEvents lblHSRemaining As Label
    Friend WithEvents lblCollegeRemaining As Label
    Friend WithEvents prgCollegeOverall As ProgressBar
    Friend WithEvents lblCollegeVotesCast As Label
    Friend WithEvents lblCollegeTotalVoters As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label

End Class
