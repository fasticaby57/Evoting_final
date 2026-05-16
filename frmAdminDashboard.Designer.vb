<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAdminDashboard))
        PictureBox2 = New PictureBox()
        lblAdminName = New Label()
        pnlStatsContainer = New Panel()
        lblElectionDates = New Label()
        lblElectionStatus = New Label()
        btnExportResults = New Button()
        btnToggleElection = New Button()
        btnManageCandidates = New Button()
        btnElectionMonitor = New Button()
        cboAdminActions = New ComboBox()
        GroupBox1 = New GroupBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Enabled = False
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(92, 10)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(96, 89)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 11
        PictureBox2.TabStop = False
        ' 
        ' lblAdminName
        ' 
        lblAdminName.AutoSize = True
        lblAdminName.BackColor = Color.Transparent
        lblAdminName.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAdminName.ForeColor = Color.DarkGreen
        lblAdminName.Location = New Point(31, 111)
        lblAdminName.Name = "lblAdminName"
        lblAdminName.Size = New Size(73, 16)
        lblAdminName.TabIndex = 12
        lblAdminName.Text = "ACCOUNT:"
        lblAdminName.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlStatsContainer
        ' 
        pnlStatsContainer.BackColor = Color.Transparent
        pnlStatsContainer.Location = New Point(50, 174)
        pnlStatsContainer.Name = "pnlStatsContainer"
        pnlStatsContainer.Size = New Size(1102, 542)
        pnlStatsContainer.TabIndex = 13
        ' 
        ' lblElectionDates
        ' 
        lblElectionDates.AutoSize = True
        lblElectionDates.BackColor = Color.Transparent
        lblElectionDates.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblElectionDates.ForeColor = Color.ForestGreen
        lblElectionDates.Location = New Point(553, 10)
        lblElectionDates.Name = "lblElectionDates"
        lblElectionDates.Size = New Size(135, 17)
        lblElectionDates.TabIndex = 2
        lblElectionDates.Text = "ELECTION DATE:"
        ' 
        ' lblElectionStatus
        ' 
        lblElectionStatus.AutoSize = True
        lblElectionStatus.BackColor = Color.Transparent
        lblElectionStatus.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblElectionStatus.ForeColor = Color.ForestGreen
        lblElectionStatus.Location = New Point(553, 34)
        lblElectionStatus.Name = "lblElectionStatus"
        lblElectionStatus.Size = New Size(154, 17)
        lblElectionStatus.TabIndex = 1
        lblElectionStatus.Text = "ELECTION STATUS:"
        ' 
        ' btnExportResults
        ' 
        btnExportResults.BackColor = Color.ForestGreen
        btnExportResults.BackgroundImageLayout = ImageLayout.Stretch
        btnExportResults.FlatAppearance.BorderSize = 0
        btnExportResults.FlatStyle = FlatStyle.Flat
        btnExportResults.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExportResults.ForeColor = SystemColors.ButtonHighlight
        btnExportResults.Location = New Point(467, 29)
        btnExportResults.Name = "btnExportResults"
        btnExportResults.Size = New Size(116, 61)
        btnExportResults.TabIndex = 3
        btnExportResults.Text = "EXPORT RESULTS"
        btnExportResults.UseVisualStyleBackColor = False
        ' 
        ' btnToggleElection
        ' 
        btnToggleElection.BackColor = Color.ForestGreen
        btnToggleElection.BackgroundImageLayout = ImageLayout.Stretch
        btnToggleElection.FlatAppearance.BorderSize = 0
        btnToggleElection.FlatStyle = FlatStyle.Flat
        btnToggleElection.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnToggleElection.ForeColor = SystemColors.ButtonHighlight
        btnToggleElection.Location = New Point(24, 29)
        btnToggleElection.Name = "btnToggleElection"
        btnToggleElection.Size = New Size(116, 61)
        btnToggleElection.TabIndex = 0
        btnToggleElection.Text = "START ELECTION"
        btnToggleElection.UseVisualStyleBackColor = False
        ' 
        ' btnManageCandidates
        ' 
        btnManageCandidates.BackColor = Color.ForestGreen
        btnManageCandidates.BackgroundImageLayout = ImageLayout.Stretch
        btnManageCandidates.FlatAppearance.BorderSize = 0
        btnManageCandidates.FlatStyle = FlatStyle.Flat
        btnManageCandidates.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnManageCandidates.ForeColor = SystemColors.ButtonHighlight
        btnManageCandidates.Location = New Point(174, 29)
        btnManageCandidates.Name = "btnManageCandidates"
        btnManageCandidates.Size = New Size(116, 61)
        btnManageCandidates.TabIndex = 14
        btnManageCandidates.Text = "MANAGE CANDIDATES"
        btnManageCandidates.UseVisualStyleBackColor = False
        ' 
        ' btnElectionMonitor
        ' 
        btnElectionMonitor.BackColor = Color.ForestGreen
        btnElectionMonitor.BackgroundImageLayout = ImageLayout.Stretch
        btnElectionMonitor.FlatAppearance.BorderSize = 0
        btnElectionMonitor.FlatStyle = FlatStyle.Flat
        btnElectionMonitor.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnElectionMonitor.ForeColor = SystemColors.ButtonHighlight
        btnElectionMonitor.Location = New Point(324, 29)
        btnElectionMonitor.Name = "btnElectionMonitor"
        btnElectionMonitor.Size = New Size(116, 61)
        btnElectionMonitor.TabIndex = 15
        btnElectionMonitor.Text = "ELECTION MONITOR"
        btnElectionMonitor.UseVisualStyleBackColor = False
        ' 
        ' cboAdminActions
        ' 
        cboAdminActions.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        cboAdminActions.FlatStyle = FlatStyle.System
        cboAdminActions.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cboAdminActions.ForeColor = Color.ForestGreen
        cboAdminActions.FormattingEnabled = True
        cboAdminActions.Location = New Point(28, 133)
        cboAdminActions.Name = "cboAdminActions"
        cboAdminActions.Size = New Size(229, 27)
        cboAdminActions.TabIndex = 20
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(btnExportResults)
        GroupBox1.Controls.Add(btnManageCandidates)
        GroupBox1.Controls.Add(btnElectionMonitor)
        GroupBox1.Controls.Add(btnToggleElection)
        GroupBox1.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.ForestGreen
        GroupBox1.Location = New Point(545, 60)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(607, 110)
        GroupBox1.TabIndex = 21
        GroupBox1.TabStop = False
        GroupBox1.Text = "DASHBOARD CONTROLS"
        ' 
        ' frmAdminDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1198, 748)
        ControlBox = False
        Controls.Add(GroupBox1)
        Controls.Add(lblElectionDates)
        Controls.Add(lblElectionStatus)
        Controls.Add(cboAdminActions)
        Controls.Add(pnlStatsContainer)
        Controls.Add(lblAdminName)
        Controls.Add(PictureBox2)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmAdminDashboard"
        StartPosition = FormStartPosition.CenterScreen
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblAdminName As Label
    Friend WithEvents pnlStatsContainer As Panel
    Friend WithEvents btnManageCandidates As Button
    Friend WithEvents btnElectionMonitor As Button
    Friend WithEvents lblElectionDates As Label
    Friend WithEvents lblElectionStatus As Label
    Friend WithEvents btnToggleElection As Button
    Friend WithEvents btnExportResults As Button
    Friend WithEvents cboAdminActions As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
End Class
