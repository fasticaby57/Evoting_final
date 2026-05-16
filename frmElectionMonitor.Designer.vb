<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmElectionMonitor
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmElectionMonitor))
        tabMain = New TabControl()
        tabVoterTracking = New TabPage()
        GroupBox1 = New GroupBox()
        btnApplyFilter = New Button()
        Label11 = New Label()
        txtSearchVoters = New TextBox()
        btnResetVotes = New Button()
        btnImportStudents = New Button()
        cboFilterStatus = New ComboBox()
        btnExportVoters = New Button()
        Label3 = New Label()
        Label2 = New Label()
        cboFilterDepartment = New ComboBox()
        dgvVoterTracking = New DataGridView()
        lblTrackingStats = New Label()
        tabResults = New TabPage()
        dgvResults = New DataGridView()
        btnExportResults = New Button()
        btnLoadResults = New Button()
        cboResultsDepartment = New ComboBox()
        Label5 = New Label()
        tabSystemLogs = New TabPage()
        dgvLogs = New DataGridView()
        btnClearLogs = New Button()
        btnSearchLogs = New Button()
        txtLogSearch = New TextBox()
        Label9 = New Label()
        dtpLogTo = New DateTimePicker()
        Label8 = New Label()
        dtpLogFrom = New DateTimePicker()
        Label7 = New Label()
        LinkLabel1 = New LinkLabel()
        Label10 = New Label()
        Label12 = New Label()
        PictureBox2 = New PictureBox()
        GroupBox2 = New GroupBox()
        tabMain.SuspendLayout()
        tabVoterTracking.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(dgvVoterTracking, ComponentModel.ISupportInitialize).BeginInit()
        tabResults.SuspendLayout()
        CType(dgvResults, ComponentModel.ISupportInitialize).BeginInit()
        tabSystemLogs.SuspendLayout()
        CType(dgvLogs, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' tabMain
        ' 
        tabMain.Controls.Add(tabVoterTracking)
        tabMain.Controls.Add(tabResults)
        tabMain.Controls.Add(tabSystemLogs)
        tabMain.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tabMain.Location = New Point(28, 111)
        tabMain.Name = "tabMain"
        tabMain.SelectedIndex = 0
        tabMain.Size = New Size(1143, 627)
        tabMain.TabIndex = 0
        ' 
        ' tabVoterTracking
        ' 
        tabVoterTracking.BackColor = Color.White
        tabVoterTracking.Controls.Add(GroupBox2)
        tabVoterTracking.Controls.Add(GroupBox1)
        tabVoterTracking.Controls.Add(lblTrackingStats)
        tabVoterTracking.Font = New Font("Roboto", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tabVoterTracking.ForeColor = Color.Black
        tabVoterTracking.Location = New Point(4, 28)
        tabVoterTracking.Name = "tabVoterTracking"
        tabVoterTracking.Padding = New Padding(3)
        tabVoterTracking.Size = New Size(1135, 595)
        tabVoterTracking.TabIndex = 0
        tabVoterTracking.Text = "VOTER TRACKER"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnApplyFilter)
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(txtSearchVoters)
        GroupBox1.Controls.Add(btnResetVotes)
        GroupBox1.Controls.Add(btnImportStudents)
        GroupBox1.Controls.Add(cboFilterStatus)
        GroupBox1.Controls.Add(btnExportVoters)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(cboFilterDepartment)
        GroupBox1.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.ForestGreen
        GroupBox1.Location = New Point(743, 113)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(363, 354)
        GroupBox1.TabIndex = 13
        GroupBox1.TabStop = False
        GroupBox1.Text = "TAB CONTROLS"
        ' 
        ' btnApplyFilter
        ' 
        btnApplyFilter.BackColor = Color.ForestGreen
        btnApplyFilter.BackgroundImageLayout = ImageLayout.Stretch
        btnApplyFilter.FlatAppearance.BorderSize = 0
        btnApplyFilter.FlatStyle = FlatStyle.Flat
        btnApplyFilter.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnApplyFilter.ForeColor = SystemColors.ButtonHighlight
        btnApplyFilter.Location = New Point(36, 207)
        btnApplyFilter.Name = "btnApplyFilter"
        btnApplyFilter.Size = New Size(110, 26)
        btnApplyFilter.TabIndex = 6
        btnApplyFilter.Text = "APPLY FILTER"
        btnApplyFilter.TextAlign = ContentAlignment.MiddleRight
        btnApplyFilter.UseVisualStyleBackColor = False
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Roboto", 11.25F)
        Label11.Location = New Point(12, 56)
        Label11.Name = "Label11"
        Label11.Size = New Size(141, 18)
        Label11.TabIndex = 10
        Label11.Text = "SEARCH STUDENT:"
        ' 
        ' txtSearchVoters
        ' 
        txtSearchVoters.Font = New Font("Arial Rounded MT Bold", 9.75F)
        txtSearchVoters.Location = New Point(12, 78)
        txtSearchVoters.Name = "txtSearchVoters"
        txtSearchVoters.Size = New Size(342, 23)
        txtSearchVoters.TabIndex = 9
        ' 
        ' btnResetVotes
        ' 
        btnResetVotes.BackColor = Color.ForestGreen
        btnResetVotes.BackgroundImageLayout = ImageLayout.Stretch
        btnResetVotes.FlatAppearance.BorderSize = 0
        btnResetVotes.FlatStyle = FlatStyle.Flat
        btnResetVotes.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnResetVotes.ForeColor = SystemColors.ButtonHighlight
        btnResetVotes.Location = New Point(221, 282)
        btnResetVotes.Name = "btnResetVotes"
        btnResetVotes.Size = New Size(110, 26)
        btnResetVotes.TabIndex = 12
        btnResetVotes.Text = "RESET VOTES"
        btnResetVotes.UseVisualStyleBackColor = False
        ' 
        ' btnImportStudents
        ' 
        btnImportStudents.BackColor = Color.ForestGreen
        btnImportStudents.BackgroundImageLayout = ImageLayout.Stretch
        btnImportStudents.FlatAppearance.BorderSize = 0
        btnImportStudents.FlatStyle = FlatStyle.Flat
        btnImportStudents.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnImportStudents.ForeColor = SystemColors.ButtonHighlight
        btnImportStudents.Location = New Point(221, 207)
        btnImportStudents.Name = "btnImportStudents"
        btnImportStudents.Size = New Size(110, 26)
        btnImportStudents.TabIndex = 11
        btnImportStudents.Text = "IMPORT LIST"
        btnImportStudents.UseVisualStyleBackColor = False
        ' 
        ' cboFilterStatus
        ' 
        cboFilterStatus.Font = New Font("Arial Rounded MT Bold", 9.75F)
        cboFilterStatus.FormattingEnabled = True
        cboFilterStatus.Location = New Point(233, 127)
        cboFilterStatus.Name = "cboFilterStatus"
        cboFilterStatus.Size = New Size(121, 23)
        cboFilterStatus.TabIndex = 5
        ' 
        ' btnExportVoters
        ' 
        btnExportVoters.BackColor = Color.ForestGreen
        btnExportVoters.BackgroundImageLayout = ImageLayout.Stretch
        btnExportVoters.FlatAppearance.BorderSize = 0
        btnExportVoters.FlatStyle = FlatStyle.Flat
        btnExportVoters.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExportVoters.ForeColor = SystemColors.ButtonHighlight
        btnExportVoters.Location = New Point(36, 282)
        btnExportVoters.Name = "btnExportVoters"
        btnExportVoters.Size = New Size(110, 26)
        btnExportVoters.TabIndex = 7
        btnExportVoters.Text = "EXPORT LIST"
        btnExportVoters.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Roboto", 11.25F)
        Label3.Location = New Point(233, 105)
        Label3.Name = "Label3"
        Label3.Size = New Size(66, 18)
        Label3.TabIndex = 4
        Label3.Text = "STATUS:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Roboto", 11.25F)
        Label2.Location = New Point(12, 105)
        Label2.Name = "Label2"
        Label2.Size = New Size(108, 18)
        Label2.TabIndex = 2
        Label2.Text = "DEPARTMENT:"
        ' 
        ' cboFilterDepartment
        ' 
        cboFilterDepartment.Font = New Font("Arial Rounded MT Bold", 9.75F)
        cboFilterDepartment.FormattingEnabled = True
        cboFilterDepartment.Location = New Point(12, 127)
        cboFilterDepartment.Name = "cboFilterDepartment"
        cboFilterDepartment.Size = New Size(196, 23)
        cboFilterDepartment.TabIndex = 3
        ' 
        ' dgvVoterTracking
        ' 
        dgvVoterTracking.AllowUserToAddRows = False
        dgvVoterTracking.AllowUserToDeleteRows = False
        dgvVoterTracking.AllowUserToResizeColumns = False
        dgvVoterTracking.AllowUserToResizeRows = False
        dgvVoterTracking.BackgroundColor = Color.White
        dgvVoterTracking.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.White
        DataGridViewCellStyle1.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.DarkGreen
        DataGridViewCellStyle1.SelectionBackColor = Color.LimeGreen
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvVoterTracking.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvVoterTracking.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = Color.ForestGreen
        DataGridViewCellStyle2.SelectionBackColor = Color.ForestGreen
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvVoterTracking.DefaultCellStyle = DataGridViewCellStyle2
        dgvVoterTracking.EnableHeadersVisualStyles = False
        dgvVoterTracking.GridColor = Color.White
        dgvVoterTracking.Location = New Point(10, 25)
        dgvVoterTracking.Name = "dgvVoterTracking"
        dgvVoterTracking.ReadOnly = True
        dgvVoterTracking.RowHeadersVisible = False
        dgvVoterTracking.Size = New Size(693, 539)
        dgvVoterTracking.TabIndex = 8
        ' 
        ' lblTrackingStats
        ' 
        lblTrackingStats.AutoSize = True
        lblTrackingStats.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTrackingStats.Location = New Point(834, 20)
        lblTrackingStats.Name = "lblTrackingStats"
        lblTrackingStats.Size = New Size(231, 16)
        lblTrackingStats.TabIndex = 1
        lblTrackingStats.Text = "Total: 0 | Voted: 0 (0%) | Not Voted: 0"
        ' 
        ' tabResults
        ' 
        tabResults.BackColor = Color.White
        tabResults.Controls.Add(dgvResults)
        tabResults.Controls.Add(btnExportResults)
        tabResults.Controls.Add(btnLoadResults)
        tabResults.Controls.Add(cboResultsDepartment)
        tabResults.Controls.Add(Label5)
        tabResults.Location = New Point(4, 28)
        tabResults.Name = "tabResults"
        tabResults.Padding = New Padding(3)
        tabResults.Size = New Size(1135, 595)
        tabResults.TabIndex = 1
        tabResults.Text = "ELECTION RESULTS"
        ' 
        ' dgvResults
        ' 
        dgvResults.AllowUserToAddRows = False
        dgvResults.AllowUserToDeleteRows = False
        dgvResults.AllowUserToResizeColumns = False
        dgvResults.AllowUserToResizeRows = False
        dgvResults.BackgroundColor = Color.White
        dgvResults.BorderStyle = BorderStyle.None
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        DataGridViewCellStyle3.SelectionBackColor = Color.LimeGreen
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvResults.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = Color.White
        DataGridViewCellStyle4.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle4.ForeColor = Color.DarkGreen
        DataGridViewCellStyle4.SelectionBackColor = Color.ForestGreen
        DataGridViewCellStyle4.SelectionForeColor = Color.White
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.False
        dgvResults.DefaultCellStyle = DataGridViewCellStyle4
        dgvResults.EnableHeadersVisualStyles = False
        dgvResults.GridColor = Color.White
        dgvResults.Location = New Point(142, 83)
        dgvResults.Name = "dgvResults"
        dgvResults.ReadOnly = True
        dgvResults.Size = New Size(828, 472)
        dgvResults.TabIndex = 5
        ' 
        ' btnExportResults
        ' 
        btnExportResults.BackColor = Color.ForestGreen
        btnExportResults.BackgroundImageLayout = ImageLayout.Stretch
        btnExportResults.FlatAppearance.BorderSize = 0
        btnExportResults.FlatStyle = FlatStyle.Flat
        btnExportResults.ForeColor = SystemColors.ButtonHighlight
        btnExportResults.Location = New Point(824, 37)
        btnExportResults.Name = "btnExportResults"
        btnExportResults.Size = New Size(124, 27)
        btnExportResults.TabIndex = 4
        btnExportResults.Text = "EXPORT RESULTS"
        btnExportResults.UseVisualStyleBackColor = False
        ' 
        ' btnLoadResults
        ' 
        btnLoadResults.BackColor = Color.ForestGreen
        btnLoadResults.BackgroundImageLayout = ImageLayout.Stretch
        btnLoadResults.FlatAppearance.BorderSize = 0
        btnLoadResults.FlatStyle = FlatStyle.Flat
        btnLoadResults.ForeColor = SystemColors.ButtonHighlight
        btnLoadResults.Location = New Point(673, 37)
        btnLoadResults.Name = "btnLoadResults"
        btnLoadResults.Size = New Size(124, 27)
        btnLoadResults.TabIndex = 3
        btnLoadResults.Text = "LOAD RESULTS"
        btnLoadResults.UseVisualStyleBackColor = False
        ' 
        ' cboResultsDepartment
        ' 
        cboResultsDepartment.FormattingEnabled = True
        cboResultsDepartment.Location = New Point(278, 37)
        cboResultsDepartment.Name = "cboResultsDepartment"
        cboResultsDepartment.Size = New Size(368, 27)
        cboResultsDepartment.TabIndex = 2
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(145, 41)
        Label5.Name = "Label5"
        Label5.Size = New Size(108, 18)
        Label5.TabIndex = 1
        Label5.Text = "DEPARTMENT:"
        ' 
        ' tabSystemLogs
        ' 
        tabSystemLogs.BackColor = Color.White
        tabSystemLogs.Controls.Add(dgvLogs)
        tabSystemLogs.Controls.Add(btnClearLogs)
        tabSystemLogs.Controls.Add(btnSearchLogs)
        tabSystemLogs.Controls.Add(txtLogSearch)
        tabSystemLogs.Controls.Add(Label9)
        tabSystemLogs.Controls.Add(dtpLogTo)
        tabSystemLogs.Controls.Add(Label8)
        tabSystemLogs.Controls.Add(dtpLogFrom)
        tabSystemLogs.Controls.Add(Label7)
        tabSystemLogs.Location = New Point(4, 28)
        tabSystemLogs.Name = "tabSystemLogs"
        tabSystemLogs.Padding = New Padding(3)
        tabSystemLogs.Size = New Size(1135, 595)
        tabSystemLogs.TabIndex = 2
        tabSystemLogs.Text = "SYSTEM LOGS"
        ' 
        ' dgvLogs
        ' 
        dgvLogs.AllowUserToResizeColumns = False
        dgvLogs.AllowUserToResizeRows = False
        dgvLogs.BackgroundColor = Color.White
        dgvLogs.BorderStyle = BorderStyle.None
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle5.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle5.ForeColor = Color.Black
        DataGridViewCellStyle5.SelectionBackColor = Color.LimeGreen
        DataGridViewCellStyle5.SelectionForeColor = Color.WhiteSmoke
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.True
        dgvLogs.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.White
        DataGridViewCellStyle6.Font = New Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle6.ForeColor = Color.DarkGreen
        DataGridViewCellStyle6.SelectionBackColor = Color.ForestGreen
        DataGridViewCellStyle6.SelectionForeColor = Color.White
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.False
        dgvLogs.DefaultCellStyle = DataGridViewCellStyle6
        dgvLogs.EnableHeadersVisualStyles = False
        dgvLogs.GridColor = Color.White
        dgvLogs.Location = New Point(153, 128)
        dgvLogs.Name = "dgvLogs"
        dgvLogs.Size = New Size(825, 433)
        dgvLogs.TabIndex = 9
        ' 
        ' btnClearLogs
        ' 
        btnClearLogs.BackColor = Color.ForestGreen
        btnClearLogs.FlatStyle = FlatStyle.Popup
        btnClearLogs.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnClearLogs.ForeColor = SystemColors.ButtonHighlight
        btnClearLogs.Location = New Point(847, 74)
        btnClearLogs.Name = "btnClearLogs"
        btnClearLogs.Size = New Size(89, 25)
        btnClearLogs.TabIndex = 8
        btnClearLogs.Text = "CLEAR LOG"
        btnClearLogs.UseVisualStyleBackColor = False
        ' 
        ' btnSearchLogs
        ' 
        btnSearchLogs.BackColor = Color.ForestGreen
        btnSearchLogs.FlatStyle = FlatStyle.Popup
        btnSearchLogs.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnSearchLogs.ForeColor = SystemColors.ButtonHighlight
        btnSearchLogs.Location = New Point(724, 74)
        btnSearchLogs.Name = "btnSearchLogs"
        btnSearchLogs.Size = New Size(89, 25)
        btnSearchLogs.TabIndex = 7
        btnSearchLogs.Text = "SEARCH LOG"
        btnSearchLogs.UseVisualStyleBackColor = False
        ' 
        ' txtLogSearch
        ' 
        txtLogSearch.Font = New Font("Roboto", 9.75F)
        txtLogSearch.Location = New Point(245, 74)
        txtLogSearch.Name = "txtLogSearch"
        txtLogSearch.Size = New Size(466, 23)
        txtLogSearch.TabIndex = 6
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Roboto", 11.25F)
        Label9.Location = New Point(156, 76)
        Label9.Name = "Label9"
        Label9.Size = New Size(70, 18)
        Label9.TabIndex = 5
        Label9.Text = "SEARCH:"
        ' 
        ' dtpLogTo
        ' 
        dtpLogTo.Font = New Font("Roboto", 9.75F)
        dtpLogTo.Location = New Point(563, 39)
        dtpLogTo.Name = "dtpLogTo"
        dtpLogTo.Size = New Size(250, 23)
        dtpLogTo.TabIndex = 4
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Roboto", 9.75F)
        Label8.Location = New Point(523, 43)
        Label8.Name = "Label8"
        Label8.Size = New Size(27, 15)
        Label8.TabIndex = 3
        Label8.Text = "TO:"
        ' 
        ' dtpLogFrom
        ' 
        dtpLogFrom.Font = New Font("Roboto", 9.75F)
        dtpLogFrom.Location = New Point(245, 40)
        dtpLogFrom.Name = "dtpLogFrom"
        dtpLogFrom.Size = New Size(252, 23)
        dtpLogFrom.TabIndex = 2
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Roboto", 11.25F)
        Label7.Location = New Point(160, 43)
        Label7.Name = "Label7"
        Label7.Size = New Size(52, 18)
        Label7.TabIndex = 1
        Label7.Text = "FROM:"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.ActiveLinkColor = Color.LightCoral
        LinkLabel1.AutoSize = True
        LinkLabel1.BackColor = Color.Transparent
        LinkLabel1.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LinkLabel1.ForeColor = Color.IndianRed
        LinkLabel1.ImeMode = ImeMode.NoControl
        LinkLabel1.LinkColor = Color.IndianRed
        LinkLabel1.Location = New Point(958, 48)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(213, 19)
        LinkLabel1.TabIndex = 10
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "<< BACK TO DASHBOARD"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.ForestGreen
        Label10.ImeMode = ImeMode.NoControl
        Label10.Location = New Point(28, 48)
        Label10.Name = "Label10"
        Label10.Size = New Size(215, 18)
        Label10.TabIndex = 11
        Label10.Text = "ELECTION MANAGEMENT"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.DarkGreen
        Label12.ImeMode = ImeMode.NoControl
        Label12.Location = New Point(389, 69)
        Label12.Name = "Label12"
        Label12.Size = New Size(474, 19)
        Label12.TabIndex = 12
        Label12.Text = "MICRO ASIA COLLEGE OF SCIENCE AND TECHNOLOGY, INC."
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.BackgroundImageLayout = ImageLayout.None
        PictureBox2.Enabled = False
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.ImeMode = ImeMode.NoControl
        PictureBox2.Location = New Point(595, 4)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(77, 62)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 13
        PictureBox2.TabStop = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(dgvVoterTracking)
        GroupBox2.Font = New Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.ForestGreen
        GroupBox2.Location = New Point(9, 19)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(716, 570)
        GroupBox2.TabIndex = 14
        GroupBox2.TabStop = False
        GroupBox2.Text = "LIST OF VOTERS/STUDENTS"
        ' 
        ' frmElectionMonitor
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1198, 748)
        ControlBox = False
        Controls.Add(PictureBox2)
        Controls.Add(Label12)
        Controls.Add(Label10)
        Controls.Add(LinkLabel1)
        Controls.Add(tabMain)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmElectionMonitor"
        StartPosition = FormStartPosition.CenterScreen
        tabMain.ResumeLayout(False)
        tabVoterTracking.ResumeLayout(False)
        tabVoterTracking.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(dgvVoterTracking, ComponentModel.ISupportInitialize).EndInit()
        tabResults.ResumeLayout(False)
        tabResults.PerformLayout()
        CType(dgvResults, ComponentModel.ISupportInitialize).EndInit()
        tabSystemLogs.ResumeLayout(False)
        tabSystemLogs.PerformLayout()
        CType(dgvLogs, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tabMain As TabControl
    Friend WithEvents tabVoterTracking As TabPage
    Friend WithEvents tabResults As TabPage
    Friend WithEvents tabSystemLogs As TabPage
    Friend WithEvents lblTrackingStats As Label
    Friend WithEvents btnApplyFilter As Button
    Friend WithEvents cboFilterStatus As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cboFilterDepartment As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnExportVoters As Button
    Friend WithEvents dgvVoterTracking As DataGridView
    Friend WithEvents btnExportResults As Button
    Friend WithEvents btnLoadResults As Button
    Friend WithEvents cboResultsDepartment As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents dgvResults As DataGridView
    Friend WithEvents dgvLogs As DataGridView
    Friend WithEvents btnClearLogs As Button
    Friend WithEvents btnSearchLogs As Button
    Friend WithEvents txtLogSearch As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents dtpLogTo As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents dtpLogFrom As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtSearchVoters As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnImportStudents As Button
    Friend WithEvents btnResetVotes As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
End Class
