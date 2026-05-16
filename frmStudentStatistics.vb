Public Class frmStudentStatistics
    Private WithEvents statsControl As New VoterStatisticsControl()

    Private Sub frmStudentStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Election - Live Statistics"
        Me.Size = New Size(1105, 545)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False

        ' Add title (compact)
        Dim lblTitle As New Label()
        lblTitle.Text = "MACSAT STUDENT ELECTIONS - LIVE VOTER TURNOUT (Auto-refresh every 3s)"
        lblTitle.Font = New Font("Times New Roman", 11, FontStyle.Bold)
        lblTitle.ForeColor = Color.DarkBlue
        lblTitle.AutoSize = False
        lblTitle.Size = New Size(1060, 30)
        lblTitle.Location = New Point(20, 10)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(lblTitle)

        ' Add statistics control (fills entire form below title)
        statsControl.Location = New Point(0, 0)  ' Starts at top-left corner
        statsControl.Size = New Size(Me.ClientSize.Width, Me.ClientSize.Height)  ' Fills entire client area
        statsControl.AutoRefresh = True
        statsControl.RefreshInterval = 3000  ' 3 seconds
        Me.Controls.Add(statsControl)
    End Sub

    Private Sub frmStudentStatistics_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        statsControl.AutoRefresh = False
    End Sub

End Class