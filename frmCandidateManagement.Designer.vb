<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCandidateManagement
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCandidateManagement))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        tabMain = New TabControl()
        tabCandidates = New TabPage()
        GroupBox1 = New GroupBox()
        lstHonors = New ListBox()
        btnRemoveHonor = New Button()
        btnAddHonor = New Button()
        Label13 = New Label()
        Label12 = New Label()
        txtNewHonor = New TextBox()
        txtMotto = New TextBox()
        lblNoPhoto = New Label()
        btnClearPhoto = New Button()
        picCandidatePhoto = New PictureBox()
        btnUploadPhoto = New Button()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        cboGradeLevel = New ComboBox()
        cboPosition = New ComboBox()
        txtPartyList = New TextBox()
        Label1 = New Label()
        txtCandidateName = New TextBox()
        GroupBox2 = New GroupBox()
        txtSearchCandidates = New TextBox()
        dgvCandidates = New DataGridView()
        Label10 = New Label()
        GroupBox3 = New GroupBox()
        btnBulkDelete = New Button()
        btnDeleteCandidate = New Button()
        btnImportCSV = New Button()
        btnRefreshCandidates = New Button()
        btnEditCandidate = New Button()
        btnAddCandidate = New Button()
        tabPositions = New TabPage()
        GroupBox6 = New GroupBox()
        btnRefreshPositions = New Button()
        btnDeletePosition = New Button()
        dgvPositions = New DataGridView()
        GroupBox4 = New GroupBox()
        Label5 = New Label()
        Label7 = New Label()
        numDisplayOrder = New NumericUpDown()
        btnEditPosition = New Button()
        Label6 = New Label()
        btnAddPosition = New Button()
        txtPositionName = New TextBox()
        cboDepartment = New ComboBox()
        Label8 = New Label()
        GroupBox5 = New GroupBox()
        Label9 = New Label()
        LinkLabel1 = New LinkLabel()
        PictureBox2 = New PictureBox()
        Label11 = New Label()
        Label14 = New Label()
        numMaxVotes = New NumericUpDown()
        chkIsOptional = New CheckBox()
        tabMain.SuspendLayout()
        tabCandidates.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(picCandidatePhoto, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        CType(dgvCandidates, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        tabPositions.SuspendLayout()
        GroupBox6.SuspendLayout()
        CType(dgvPositions, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox4.SuspendLayout()
        CType(numDisplayOrder, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numMaxVotes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tabMain
        ' 
        tabMain.Controls.Add(tabCandidates)
        tabMain.Controls.Add(tabPositions)
        resources.ApplyResources(tabMain, "tabMain")
        tabMain.Name = "tabMain"
        tabMain.SelectedIndex = 0
        ' 
        ' tabCandidates
        ' 
        tabCandidates.BackColor = Color.White
        tabCandidates.BorderStyle = BorderStyle.FixedSingle
        tabCandidates.Controls.Add(GroupBox1)
        tabCandidates.Controls.Add(GroupBox2)
        tabCandidates.Controls.Add(GroupBox3)
        resources.ApplyResources(tabCandidates, "tabCandidates")
        tabCandidates.Name = "tabCandidates"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(lstHonors)
        GroupBox1.Controls.Add(btnRemoveHonor)
        GroupBox1.Controls.Add(btnAddHonor)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label12)
        GroupBox1.Controls.Add(txtNewHonor)
        GroupBox1.Controls.Add(txtMotto)
        GroupBox1.Controls.Add(lblNoPhoto)
        GroupBox1.Controls.Add(btnClearPhoto)
        GroupBox1.Controls.Add(picCandidatePhoto)
        GroupBox1.Controls.Add(btnUploadPhoto)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(cboGradeLevel)
        GroupBox1.Controls.Add(cboPosition)
        GroupBox1.Controls.Add(txtPartyList)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(txtCandidateName)
        GroupBox1.FlatStyle = FlatStyle.Flat
        resources.ApplyResources(GroupBox1, "GroupBox1")
        GroupBox1.Name = "GroupBox1"
        GroupBox1.TabStop = False
        ' 
        ' lstHonors
        ' 
        lstHonors.FormattingEnabled = True
        resources.ApplyResources(lstHonors, "lstHonors")
        lstHonors.Name = "lstHonors"
        ' 
        ' btnRemoveHonor
        ' 
        btnRemoveHonor.BackColor = Color.ForestGreen
        resources.ApplyResources(btnRemoveHonor, "btnRemoveHonor")
        btnRemoveHonor.ForeColor = SystemColors.ButtonHighlight
        btnRemoveHonor.Name = "btnRemoveHonor"
        btnRemoveHonor.UseVisualStyleBackColor = False
        ' 
        ' btnAddHonor
        ' 
        btnAddHonor.BackColor = Color.ForestGreen
        resources.ApplyResources(btnAddHonor, "btnAddHonor")
        btnAddHonor.ForeColor = SystemColors.ButtonHighlight
        btnAddHonor.Name = "btnAddHonor"
        btnAddHonor.UseVisualStyleBackColor = False
        ' 
        ' Label13
        ' 
        resources.ApplyResources(Label13, "Label13")
        Label13.Name = "Label13"
        ' 
        ' Label12
        ' 
        resources.ApplyResources(Label12, "Label12")
        Label12.Name = "Label12"
        ' 
        ' txtNewHonor
        ' 
        resources.ApplyResources(txtNewHonor, "txtNewHonor")
        txtNewHonor.Name = "txtNewHonor"
        ' 
        ' txtMotto
        ' 
        resources.ApplyResources(txtMotto, "txtMotto")
        txtMotto.Name = "txtMotto"
        ' 
        ' lblNoPhoto
        ' 
        resources.ApplyResources(lblNoPhoto, "lblNoPhoto")
        lblNoPhoto.Name = "lblNoPhoto"
        ' 
        ' btnClearPhoto
        ' 
        btnClearPhoto.BackColor = Color.ForestGreen
        resources.ApplyResources(btnClearPhoto, "btnClearPhoto")
        btnClearPhoto.FlatAppearance.BorderSize = 0
        btnClearPhoto.ForeColor = SystemColors.ButtonHighlight
        btnClearPhoto.Name = "btnClearPhoto"
        btnClearPhoto.UseVisualStyleBackColor = False
        ' 
        ' picCandidatePhoto
        ' 
        picCandidatePhoto.BackColor = Color.DarkGray
        resources.ApplyResources(picCandidatePhoto, "picCandidatePhoto")
        picCandidatePhoto.Name = "picCandidatePhoto"
        picCandidatePhoto.TabStop = False
        ' 
        ' btnUploadPhoto
        ' 
        btnUploadPhoto.BackColor = Color.ForestGreen
        resources.ApplyResources(btnUploadPhoto, "btnUploadPhoto")
        btnUploadPhoto.FlatAppearance.BorderSize = 0
        btnUploadPhoto.ForeColor = SystemColors.ButtonHighlight
        btnUploadPhoto.Name = "btnUploadPhoto"
        btnUploadPhoto.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        resources.ApplyResources(Label4, "Label4")
        Label4.Name = "Label4"
        ' 
        ' Label3
        ' 
        resources.ApplyResources(Label3, "Label3")
        Label3.Name = "Label3"
        ' 
        ' Label2
        ' 
        resources.ApplyResources(Label2, "Label2")
        Label2.Name = "Label2"
        ' 
        ' cboGradeLevel
        ' 
        resources.ApplyResources(cboGradeLevel, "cboGradeLevel")
        cboGradeLevel.FormattingEnabled = True
        cboGradeLevel.Name = "cboGradeLevel"
        ' 
        ' cboPosition
        ' 
        resources.ApplyResources(cboPosition, "cboPosition")
        cboPosition.FormattingEnabled = True
        cboPosition.Name = "cboPosition"
        ' 
        ' txtPartyList
        ' 
        resources.ApplyResources(txtPartyList, "txtPartyList")
        txtPartyList.Name = "txtPartyList"
        ' 
        ' Label1
        ' 
        resources.ApplyResources(Label1, "Label1")
        Label1.Name = "Label1"
        ' 
        ' txtCandidateName
        ' 
        resources.ApplyResources(txtCandidateName, "txtCandidateName")
        txtCandidateName.Name = "txtCandidateName"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtSearchCandidates)
        GroupBox2.Controls.Add(dgvCandidates)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.FlatStyle = FlatStyle.Popup
        resources.ApplyResources(GroupBox2, "GroupBox2")
        GroupBox2.Name = "GroupBox2"
        GroupBox2.TabStop = False
        ' 
        ' txtSearchCandidates
        ' 
        resources.ApplyResources(txtSearchCandidates, "txtSearchCandidates")
        txtSearchCandidates.Name = "txtSearchCandidates"
        ' 
        ' dgvCandidates
        ' 
        dgvCandidates.AllowUserToAddRows = False
        dgvCandidates.AllowUserToDeleteRows = False
        dgvCandidates.AllowUserToResizeColumns = False
        dgvCandidates.AllowUserToResizeRows = False
        dgvCandidates.BackgroundColor = Color.White
        dgvCandidates.BorderStyle = BorderStyle.None
        dgvCandidates.CellBorderStyle = DataGridViewCellBorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.White
        DataGridViewCellStyle1.Font = New Font("Roboto", 11.25F)
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridViewCellStyle1.SelectionBackColor = Color.LimeGreen
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvCandidates.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Roboto", 11.25F)
        DataGridViewCellStyle2.ForeColor = Color.DarkGreen
        DataGridViewCellStyle2.SelectionBackColor = Color.ForestGreen
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvCandidates.DefaultCellStyle = DataGridViewCellStyle2
        dgvCandidates.EnableHeadersVisualStyles = False
        dgvCandidates.GridColor = Color.WhiteSmoke
        resources.ApplyResources(dgvCandidates, "dgvCandidates")
        dgvCandidates.Name = "dgvCandidates"
        dgvCandidates.ReadOnly = True
        ' 
        ' Label10
        ' 
        resources.ApplyResources(Label10, "Label10")
        Label10.Name = "Label10"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(btnBulkDelete)
        GroupBox3.Controls.Add(btnDeleteCandidate)
        GroupBox3.Controls.Add(btnImportCSV)
        GroupBox3.Controls.Add(btnRefreshCandidates)
        GroupBox3.Controls.Add(btnEditCandidate)
        GroupBox3.Controls.Add(btnAddCandidate)
        GroupBox3.FlatStyle = FlatStyle.Popup
        resources.ApplyResources(GroupBox3, "GroupBox3")
        GroupBox3.Name = "GroupBox3"
        GroupBox3.TabStop = False
        ' 
        ' btnBulkDelete
        ' 
        btnBulkDelete.BackColor = Color.ForestGreen
        resources.ApplyResources(btnBulkDelete, "btnBulkDelete")
        btnBulkDelete.FlatAppearance.BorderSize = 0
        btnBulkDelete.ForeColor = SystemColors.ButtonHighlight
        btnBulkDelete.Name = "btnBulkDelete"
        btnBulkDelete.UseVisualStyleBackColor = False
        ' 
        ' btnDeleteCandidate
        ' 
        btnDeleteCandidate.BackColor = Color.ForestGreen
        resources.ApplyResources(btnDeleteCandidate, "btnDeleteCandidate")
        btnDeleteCandidate.FlatAppearance.BorderSize = 0
        btnDeleteCandidate.ForeColor = SystemColors.ButtonHighlight
        btnDeleteCandidate.Name = "btnDeleteCandidate"
        btnDeleteCandidate.UseVisualStyleBackColor = False
        ' 
        ' btnImportCSV
        ' 
        btnImportCSV.BackColor = Color.ForestGreen
        resources.ApplyResources(btnImportCSV, "btnImportCSV")
        btnImportCSV.FlatAppearance.BorderSize = 0
        btnImportCSV.ForeColor = SystemColors.ButtonHighlight
        btnImportCSV.Name = "btnImportCSV"
        btnImportCSV.UseVisualStyleBackColor = False
        ' 
        ' btnRefreshCandidates
        ' 
        btnRefreshCandidates.BackColor = Color.ForestGreen
        resources.ApplyResources(btnRefreshCandidates, "btnRefreshCandidates")
        btnRefreshCandidates.FlatAppearance.BorderSize = 0
        btnRefreshCandidates.ForeColor = SystemColors.ButtonHighlight
        btnRefreshCandidates.Name = "btnRefreshCandidates"
        btnRefreshCandidates.UseVisualStyleBackColor = False
        ' 
        ' btnEditCandidate
        ' 
        btnEditCandidate.BackColor = Color.ForestGreen
        resources.ApplyResources(btnEditCandidate, "btnEditCandidate")
        btnEditCandidate.ForeColor = SystemColors.ButtonHighlight
        btnEditCandidate.Name = "btnEditCandidate"
        btnEditCandidate.UseVisualStyleBackColor = False
        ' 
        ' btnAddCandidate
        ' 
        btnAddCandidate.BackColor = Color.ForestGreen
        resources.ApplyResources(btnAddCandidate, "btnAddCandidate")
        btnAddCandidate.ForeColor = SystemColors.ButtonHighlight
        btnAddCandidate.Name = "btnAddCandidate"
        btnAddCandidate.UseVisualStyleBackColor = False
        ' 
        ' tabPositions
        ' 
        tabPositions.BackColor = Color.White
        tabPositions.BorderStyle = BorderStyle.FixedSingle
        tabPositions.Controls.Add(GroupBox6)
        tabPositions.Controls.Add(dgvPositions)
        tabPositions.Controls.Add(GroupBox4)
        tabPositions.Controls.Add(GroupBox5)
        resources.ApplyResources(tabPositions, "tabPositions")
        tabPositions.Name = "tabPositions"
        ' 
        ' GroupBox6
        ' 
        GroupBox6.Controls.Add(btnRefreshPositions)
        GroupBox6.Controls.Add(btnDeletePosition)
        GroupBox6.ForeColor = Color.DarkGreen
        resources.ApplyResources(GroupBox6, "GroupBox6")
        GroupBox6.Name = "GroupBox6"
        GroupBox6.TabStop = False
        ' 
        ' btnRefreshPositions
        ' 
        btnRefreshPositions.BackColor = Color.DarkGray
        resources.ApplyResources(btnRefreshPositions, "btnRefreshPositions")
        btnRefreshPositions.ForeColor = SystemColors.ButtonHighlight
        btnRefreshPositions.Name = "btnRefreshPositions"
        btnRefreshPositions.UseVisualStyleBackColor = False
        ' 
        ' btnDeletePosition
        ' 
        btnDeletePosition.BackColor = Color.DarkGray
        resources.ApplyResources(btnDeletePosition, "btnDeletePosition")
        btnDeletePosition.ForeColor = SystemColors.ButtonHighlight
        btnDeletePosition.Name = "btnDeletePosition"
        btnDeletePosition.UseVisualStyleBackColor = False
        ' 
        ' dgvPositions
        ' 
        dgvPositions.AllowUserToAddRows = False
        dgvPositions.AllowUserToDeleteRows = False
        dgvPositions.AllowUserToResizeColumns = False
        dgvPositions.AllowUserToResizeRows = False
        dgvPositions.BackgroundColor = Color.White
        dgvPositions.BorderStyle = BorderStyle.None
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle3.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        DataGridViewCellStyle3.SelectionBackColor = Color.LimeGreen
        DataGridViewCellStyle3.SelectionForeColor = Color.WhiteSmoke
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvPositions.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvPositions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = Color.WhiteSmoke
        DataGridViewCellStyle4.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle4.ForeColor = Color.DarkGreen
        DataGridViewCellStyle4.SelectionBackColor = Color.ForestGreen
        DataGridViewCellStyle4.SelectionForeColor = Color.WhiteSmoke
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.False
        dgvPositions.DefaultCellStyle = DataGridViewCellStyle4
        dgvPositions.EnableHeadersVisualStyles = False
        dgvPositions.GridColor = Color.White
        resources.ApplyResources(dgvPositions, "dgvPositions")
        dgvPositions.Name = "dgvPositions"
        dgvPositions.ReadOnly = True
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(chkIsOptional)
        GroupBox4.Controls.Add(numMaxVotes)
        GroupBox4.Controls.Add(Label14)
        GroupBox4.Controls.Add(Label5)
        GroupBox4.Controls.Add(Label7)
        GroupBox4.Controls.Add(numDisplayOrder)
        GroupBox4.Controls.Add(btnEditPosition)
        GroupBox4.Controls.Add(Label6)
        GroupBox4.Controls.Add(btnAddPosition)
        GroupBox4.Controls.Add(txtPositionName)
        GroupBox4.Controls.Add(cboDepartment)
        GroupBox4.Controls.Add(Label8)
        GroupBox4.ForeColor = Color.DarkGreen
        resources.ApplyResources(GroupBox4, "GroupBox4")
        GroupBox4.Name = "GroupBox4"
        GroupBox4.TabStop = False
        ' 
        ' Label5
        ' 
        resources.ApplyResources(Label5, "Label5")
        Label5.Name = "Label5"
        ' 
        ' Label7
        ' 
        resources.ApplyResources(Label7, "Label7")
        Label7.Name = "Label7"
        ' 
        ' numDisplayOrder
        ' 
        resources.ApplyResources(numDisplayOrder, "numDisplayOrder")
        numDisplayOrder.Name = "numDisplayOrder"
        ' 
        ' btnEditPosition
        ' 
        btnEditPosition.BackColor = Color.ForestGreen
        resources.ApplyResources(btnEditPosition, "btnEditPosition")
        btnEditPosition.ForeColor = SystemColors.ButtonHighlight
        btnEditPosition.Name = "btnEditPosition"
        btnEditPosition.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        resources.ApplyResources(Label6, "Label6")
        Label6.Name = "Label6"
        ' 
        ' btnAddPosition
        ' 
        btnAddPosition.BackColor = Color.ForestGreen
        resources.ApplyResources(btnAddPosition, "btnAddPosition")
        btnAddPosition.ForeColor = SystemColors.ButtonHighlight
        btnAddPosition.Name = "btnAddPosition"
        btnAddPosition.UseVisualStyleBackColor = False
        ' 
        ' txtPositionName
        ' 
        resources.ApplyResources(txtPositionName, "txtPositionName")
        txtPositionName.Name = "txtPositionName"
        ' 
        ' cboDepartment
        ' 
        resources.ApplyResources(cboDepartment, "cboDepartment")
        cboDepartment.FormattingEnabled = True
        cboDepartment.Name = "cboDepartment"
        ' 
        ' Label8
        ' 
        resources.ApplyResources(Label8, "Label8")
        Label8.Name = "Label8"
        ' 
        ' GroupBox5
        ' 
        GroupBox5.ForeColor = Color.DarkGreen
        resources.ApplyResources(GroupBox5, "GroupBox5")
        GroupBox5.Name = "GroupBox5"
        GroupBox5.TabStop = False
        ' 
        ' Label9
        ' 
        resources.ApplyResources(Label9, "Label9")
        Label9.BackColor = Color.Transparent
        Label9.ForeColor = Color.DarkGreen
        Label9.Name = "Label9"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.ActiveLinkColor = Color.White
        resources.ApplyResources(LinkLabel1, "LinkLabel1")
        LinkLabel1.BackColor = Color.Transparent
        LinkLabel1.LinkColor = Color.IndianRed
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.TabStop = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        resources.ApplyResources(PictureBox2, "PictureBox2")
        PictureBox2.Name = "PictureBox2"
        PictureBox2.TabStop = False
        ' 
        ' Label11
        ' 
        resources.ApplyResources(Label11, "Label11")
        Label11.BackColor = Color.Transparent
        Label11.ForeColor = Color.ForestGreen
        Label11.Name = "Label11"
        ' 
        ' Label14
        ' 
        resources.ApplyResources(Label14, "Label14")
        Label14.Name = "Label14"
        ' 
        ' numMaxVotes
        ' 
        resources.ApplyResources(numMaxVotes, "numMaxVotes")
        numMaxVotes.Name = "numMaxVotes"
        ' 
        ' chkIsOptional
        ' 
        resources.ApplyResources(chkIsOptional, "chkIsOptional")
        chkIsOptional.Name = "chkIsOptional"
        chkIsOptional.UseVisualStyleBackColor = True
        ' 
        ' frmCandidateManagement
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ControlBox = False
        Controls.Add(Label11)
        Controls.Add(PictureBox2)
        Controls.Add(LinkLabel1)
        Controls.Add(Label9)
        Controls.Add(tabMain)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmCandidateManagement"
        tabMain.ResumeLayout(False)
        tabCandidates.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(picCandidatePhoto, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(dgvCandidates, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        tabPositions.ResumeLayout(False)
        GroupBox6.ResumeLayout(False)
        CType(dgvPositions, ComponentModel.ISupportInitialize).EndInit()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        CType(numDisplayOrder, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(numMaxVotes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tabMain As TabControl
    Friend WithEvents tabCandidates As TabPage
    Friend WithEvents tabPositions As TabPage
    Friend WithEvents dgvCandidates As DataGridView
    Friend WithEvents txtCandidateName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cboGradeLevel As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPartyList As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboPosition As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnRefreshCandidates As Button
    Friend WithEvents btnDeleteCandidate As Button
    Friend WithEvents btnEditCandidate As Button
    Friend WithEvents btnAddCandidate As Button
    Friend WithEvents dgvPositions As DataGridView
    Friend WithEvents Label6 As Label
    Friend WithEvents txtPositionName As TextBox
    Friend WithEvents btnRefreshPositions As Button
    Friend WithEvents btnDeletePosition As Button
    Friend WithEvents btnEditPosition As Button
    Friend WithEvents btnAddPosition As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents cboDepartment As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents numDisplayOrder As NumericUpDown
    Friend WithEvents Label9 As Label
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents txtSearchCandidates As TextBox
    Friend WithEvents btnBulkDelete As Button
    Friend WithEvents btnImportCSV As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents btnUploadPhoto As Button
    Friend WithEvents picCandidatePhoto As PictureBox
    Friend WithEvents btnClearPhoto As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblNoPhoto As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtNewHonor As TextBox
    Friend WithEvents txtMotto As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents btnAddHonor As Button
    Friend WithEvents btnRemoveHonor As Button
    Friend WithEvents lstHonors As ListBox
    Friend WithEvents chkIsOptional As CheckBox
    Friend WithEvents numMaxVotes As NumericUpDown
    Friend WithEvents Label14 As Label
End Class
