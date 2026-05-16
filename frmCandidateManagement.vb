Imports MySql.Data.MySqlClient
Imports System.IO
Imports ClosedXML.Excel
Imports Microsoft.VisualBasic.FileIO

Public Class frmCandidateManagement
    Private _selectedCandidateID As Integer = 0
    Private _selectedPositionID As Integer = 0
    Private _currentPhotoPath As String = ""
    Private _originalPhotoPath As String = ""

    Private Sub frmCandidateManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupCandidatesTab()
        SetupPositionsTab()
        LoadPositions()
        LoadGradeLevels()
        LoadCandidates()
        LoadPositionsData()
    End Sub

    ' ===== CANDIDATES TAB =====

    Private Sub SetupCandidatesTab()
        dgvCandidates.AutoGenerateColumns = False
        dgvCandidates.Columns.Clear()

        ' Checkbox column
        Dim chkCol As New DataGridViewCheckBoxColumn With {
            .Name = "Select",
            .HeaderText = "✓",
            .Width = 40,
            .ReadOnly = False,
            .FalseValue = False,
            .TrueValue = True,
            .DefaultCellStyle = New DataGridViewCellStyle With {.NullValue = False}
        }
        dgvCandidates.Columns.Add(chkCol)

        ' Data columns (all readonly)
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "candidate_id", .HeaderText = "ID", .DataPropertyName = "candidate_id", .Width = 50, .ReadOnly = True
        })
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "position_name", .HeaderText = "Position", .DataPropertyName = "position_name", .Width = 150, .ReadOnly = True
        })
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "candidate_name", .HeaderText = "Candidate", .DataPropertyName = "candidate_name", .Width = 200, .ReadOnly = True
        })
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "party_list", .HeaderText = "Party", .DataPropertyName = "party_list", .Width = 150, .ReadOnly = True
        })
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "grade_level", .HeaderText = "Grade/Year", .DataPropertyName = "grade_level", .Width = 100, .ReadOnly = True
        })
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "motto", .HeaderText = "Motto", .DataPropertyName = "motto", .Width = 200,
            .DefaultCellStyle = New DataGridViewCellStyle With {.WrapMode = DataGridViewTriState.True}, .ReadOnly = True
        })
        dgvCandidates.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "honors", .HeaderText = "Honors", .DataPropertyName = "honors", .Visible = False
        })

        dgvCandidates.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCandidates.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvCandidates.EditMode = DataGridViewEditMode.EditOnEnter
        dgvCandidates.ReadOnly = False

        ' ✅ CRITICAL FIX: Add CurrentCellDirtyStateChanged handler for instant toggle
        AddHandler dgvCandidates.CurrentCellDirtyStateChanged, AddressOf dgvCandidates_CurrentCellDirtyStateChanged
        AddHandler dgvCandidates.CellContentClick, AddressOf dgvCandidates_CellContentClick
    End Sub
    ' Make checkboxes responsive to single click
    Private Sub dgvCandidates_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCandidates.CellContentClick
        If e.RowIndex < 0 Then Return

        If dgvCandidates.Columns(e.ColumnIndex).Name = "Select" Then
            ' ✅ Commit the edit immediately
            dgvCandidates.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    ' ✅ NEW: Immediately commit checkbox changes
    Private Sub dgvCandidates_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvCandidates.IsCurrentCellDirty AndAlso
           dgvCandidates.CurrentCell IsNot Nothing AndAlso
           dgvCandidates.CurrentCell.ColumnIndex = dgvCandidates.Columns("Select").Index Then

            ' ✅ Commit checkbox change immediately (enables single-click toggle)
            dgvCandidates.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Class PositionComboItem
        Public Property ID As Integer
        Public Property DisplayText As String

        Public Overrides Function ToString() As String
            Return DisplayText
        End Function
    End Class

    Private Sub LoadPositions()
        Try
            cboPosition.Items.Clear()
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT position_id, position_name, department FROM positions ORDER BY department, display_order"
                Using cmd As New MySqlCommand(query, conn)
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            cboPosition.Items.Add(New PositionComboItem With {
                            .ID = reader.GetInt32("position_id"),
                            .DisplayText = $"{reader.GetString("position_name")} ({reader.GetString("department")})"
                        })
                        End While
                    End Using
                End Using
            End Using

            cboPosition.DisplayMember = "DisplayText"
            cboPosition.ValueMember = "ID"
            cboPosition.SelectedIndex = -1  ' force no selection initially

        Catch ex As Exception
            MessageBox.Show("Error loading positions: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadGradeLevels()
        cboGradeLevel.Items.Clear()
        cboGradeLevel.Items.AddRange({"Grade 11", "Grade 12", "1st Year", "2nd Year", "3rd Year", "4th Year"})
    End Sub

    Private Sub LoadCandidates(Optional searchText As String = "")
        Try
            SetCandidateUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            ' ✅ FIXED: Include motto and honors for display (photo_blob too large for grid)
            Dim query = "SELECT c.candidate_id, p.position_name, c.candidate_name, c.party_list, " &
                   "c.grade_level, c.motto, c.honors " &
                   "FROM candidates c " &
                   "INNER JOIN positions p ON c.position_id = p.position_id " &
                   "WHERE 1=1 "

            If Not String.IsNullOrWhiteSpace(searchText) Then
                query &= "AND (c.candidate_name LIKE @search OR p.position_name LIKE @search " &
                    "OR c.party_list LIKE @search OR c.grade_level LIKE @search " &
                    "OR c.motto LIKE @search OR c.honors LIKE @search) "
            End If

            query &= "ORDER BY p.display_order, c.candidate_name"

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Using cmd As New MySqlCommand(query, conn)
                    If Not String.IsNullOrWhiteSpace(searchText) Then
                        cmd.Parameters.AddWithValue("@search", "%" & searchText.Trim() & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        dgvCandidates.DataSource = dt
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(Me, "Error loading candidates: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetCandidateUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub txtSearchCandidates_TextChanged(sender As Object, e As EventArgs) Handles txtSearchCandidates.TextChanged
        LoadCandidates(txtSearchCandidates.Text.Trim())
    End Sub

    Private Sub btnUploadPhoto_Click(sender As Object, e As EventArgs) Handles btnUploadPhoto.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            ofd.Title = "Select Candidate Photo"

            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    ' ✅ NEW: Load image into memory (for DB storage)
                    Dim imgBytes = File.ReadAllBytes(ofd.FileName)

                    ' Display preview
                    Using ms As New MemoryStream(imgBytes)
                        If picCandidatePhoto.Image IsNot Nothing Then
                            picCandidatePhoto.Image.Dispose()
                        End If
                        picCandidatePhoto.Image = Image.FromStream(ms)
                        picCandidatePhoto.SizeMode = PictureBoxSizeMode.Zoom
                    End Using

                    If lblNoPhoto IsNot Nothing Then lblNoPhoto.Visible = False

                    ' Store bytes for later DB insert
                    _currentPhotoPath = ofd.FileName  ' Temp storage until save

                    MessageBox.Show("Photo ready to save!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Photo upload failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    Private Sub btnBulkDelete_Click(sender As Object, e As EventArgs) Handles btnBulkDelete.Click
        Dim selectedIDs As New List(Of Integer)

        For Each row As DataGridViewRow In dgvCandidates.Rows
            If row.IsNewRow Then Continue For

            Dim selCell = row.Cells("Select")
            Dim isChecked As Boolean = False
            If selCell.Value IsNot Nothing AndAlso Not IsDBNull(selCell.Value) Then
                Boolean.TryParse(selCell.Value.ToString(), isChecked)
            End If

            If isChecked Then
                Dim idObj = row.Cells("candidate_id").Value
                If idObj IsNot Nothing AndAlso Not IsDBNull(idObj) Then
                    selectedIDs.Add(Convert.ToInt32(idObj))
                End If
            End If
        Next

        If selectedIDs.Count = 0 Then
            MessageBox.Show("No candidates selected.", "Nothing Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' ✅ FIX 5: Build parameters once and reuse
        Dim totalVotes As Integer = 0
        Try
            ' Build parameterized query components once
            Dim placeholders As New List(Of String)
            Dim parameters As New List(Of MySqlParameter)
            For i = 0 To selectedIDs.Count - 1
                Dim pname = "@id" & i.ToString()
                placeholders.Add(pname)
                parameters.Add(New MySqlParameter(pname, selectedIDs(i)))
            Next

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                ' Check vote count
                Dim voteQuery = "SELECT COUNT(*) FROM votes WHERE candidate_id IN (" & String.Join(",", placeholders) & ")"
                Using cmdVotes As New MySqlCommand(voteQuery, conn)
                    cmdVotes.Parameters.AddRange(parameters.ToArray())
                    totalVotes = Convert.ToInt32(cmdVotes.ExecuteScalar())
                End Using
            End Using

            ' Warn user about vote data loss
            Dim confirmMsg As String
            If totalVotes > 0 Then
                confirmMsg = $"This will delete {selectedIDs.Count} candidate(s) and {totalVotes} associated vote(s).{vbCrLf}{vbCrLf}Are you sure?"
            Else
                confirmMsg = $"This will delete {selectedIDs.Count} candidate(s). Are you sure?"
            End If

            If MessageBox.Show(confirmMsg, "Confirm Bulk Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If

            SetCandidateUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        ' Delete votes first (foreign key constraint)
                        If totalVotes > 0 Then
                            Dim deleteVotesQuery = "DELETE FROM votes WHERE candidate_id IN (" & String.Join(",", placeholders) & ")"
                            Using cmdVotes As New MySqlCommand(deleteVotesQuery, conn, trans)
                                ' ✅ FIX 5: Create fresh parameters for this transaction
                                For i = 0 To selectedIDs.Count - 1
                                    cmdVotes.Parameters.AddWithValue("@id" & i.ToString(), selectedIDs(i))
                                Next
                                cmdVotes.ExecuteNonQuery()
                            End Using
                        End If

                        ' Delete candidates
                        Dim deleteCandQuery = "DELETE FROM candidates WHERE candidate_id IN (" & String.Join(",", placeholders) & ")"
                        Using cmdCand As New MySqlCommand(deleteCandQuery, conn, trans)
                            ' Create fresh parameters for this command
                            For i = 0 To selectedIDs.Count - 1
                                cmdCand.Parameters.AddWithValue("@id" & i.ToString(), selectedIDs(i))
                            Next
                            cmdCand.ExecuteNonQuery()
                        End Using

                        trans.Commit()
                        MessageBox.Show("Selected candidates deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadCandidates(txtSearchCandidates.Text.Trim())
                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error bulk deleting: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetCandidateUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub btnImportCSV_Click(sender As Object, e As EventArgs) Handles btnImportCSV.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv"
            ofd.Title = "Select candidate import file"

            If ofd.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim ext = Path.GetExtension(ofd.FileName).ToLowerInvariant()
                Dim importRows As List(Of CandidateImportRow)

                If ext = ".xlsx" Then
                    importRows = ReadCandidateRowsFromXlsx(ofd.FileName)
                ElseIf ext = ".csv" Then
                    importRows = ReadCandidateRowsFromCsv(ofd.FileName)
                Else
                    MessageBox.Show("Unsupported file type.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                If importRows.Count = 0 Then
                    MessageBox.Show("No valid data rows found.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim addedCount As Integer = 0
                Dim skippedCount As Integer = 0
                Dim duplicateCount As Integer = 0
                Dim skippedNames As New List(Of String)

                Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                    conn.Open()

                    ' Build position lookup keyed by "positionname|department" for unambiguous matching
                    ' Also keep a name-only fallback for rows without department column
                    Dim positionMapFull As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                    Dim positionMapNameOnly As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                    Dim positionNameAmbiguous As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

                    Using cmdPosMap As New MySqlCommand("SELECT position_id, position_name, department FROM positions", conn)
                        Using reader = cmdPosMap.ExecuteReader()
                            While reader.Read()
                                Dim pname = reader.GetString("position_name").Trim()
                                Dim pdept = reader.GetString("department").Trim()
                                Dim fullKey = $"{pname}|{pdept}"

                                If Not positionMapFull.ContainsKey(fullKey) Then
                                    positionMapFull.Add(fullKey, reader.GetInt32("position_id"))
                                End If

                                ' Track ambiguous name-only keys (same name in multiple departments)
                                If positionMapNameOnly.ContainsKey(pname) Then
                                    positionNameAmbiguous.Add(pname)
                                Else
                                    positionMapNameOnly.Add(pname, reader.GetInt32("position_id"))
                                End If
                            End While
                        End Using
                    End Using

                    ' Build existing candidate set to detect duplicates: "positionid|candidatename"
                    Dim existingCandidates As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    Using cmdExisting As New MySqlCommand("SELECT position_id, candidate_name FROM candidates", conn)
                        Using reader = cmdExisting.ExecuteReader()
                            While reader.Read()
                                existingCandidates.Add($"{reader.GetInt32("position_id")}|{reader.GetString("candidate_name").Trim()}")
                            End While
                        End Using
                    End Using

                    Using trans = conn.BeginTransaction()
                        Using cmdInsert As New MySqlCommand(
                            "INSERT INTO candidates (position_id, candidate_name, party_list, grade_level, motto, department) " &
                            "VALUES (@pos, @name, @party, @grade, @motto, @dept)", conn, trans)

                            cmdInsert.Parameters.Add("@pos", MySqlDbType.Int32)
                            cmdInsert.Parameters.Add("@name", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@party", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@grade", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@motto", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@dept", MySqlDbType.VarChar)

                            For Each row In importRows
                                ' Skip blank required fields
                                If String.IsNullOrWhiteSpace(row.PositionName) OrElse String.IsNullOrWhiteSpace(row.CandidateName) Then
                                    skippedCount += 1
                                    Continue For
                                End If

                                ' Resolve position ID — prefer "name|department" key if department provided
                                Dim posId As Integer = 0
                                Dim resolvedDept As String = If(row.Department, "").Trim()
                                Dim fullKey = $"{row.PositionName.Trim()}|{resolvedDept}"

                                If Not String.IsNullOrWhiteSpace(resolvedDept) AndAlso positionMapFull.ContainsKey(fullKey) Then
                                    posId = positionMapFull(fullKey)
                                ElseIf positionNameAmbiguous.Contains(row.PositionName.Trim()) Then
                                    ' Ambiguous — same position name in multiple departments, department column required
                                    skippedCount += 1
                                    skippedNames.Add($"{row.CandidateName} (ambiguous position: '{row.PositionName}' — specify department)")
                                    Continue For
                                ElseIf positionMapNameOnly.ContainsKey(row.PositionName.Trim()) Then
                                    posId = positionMapNameOnly(row.PositionName.Trim())
                                    ' Infer department from position map
                                    Dim inferredKey = positionMapFull.FirstOrDefault(Function(kvp) kvp.Value = posId).Key
                                    If Not String.IsNullOrEmpty(inferredKey) Then
                                        resolvedDept = inferredKey.Split("|"c).LastOrDefault()
                                    End If
                                Else
                                    skippedCount += 1
                                    skippedNames.Add($"{row.CandidateName} (unknown position: '{row.PositionName}')")
                                    Continue For
                                End If

                                ' Skip duplicate candidates in same position
                                Dim dupKey = $"{posId}|{row.CandidateName.Trim()}"
                                If existingCandidates.Contains(dupKey) Then
                                    duplicateCount += 1
                                    Continue For
                                End If

                                ' Validate grade level is not blank
                                If String.IsNullOrWhiteSpace(row.GradeLevel) Then
                                    skippedCount += 1
                                    skippedNames.Add($"{row.CandidateName} (missing grade/year level)")
                                    Continue For
                                End If

                                cmdInsert.Parameters("@pos").Value = posId
                                cmdInsert.Parameters("@name").Value = row.CandidateName.Trim()
                                cmdInsert.Parameters("@party").Value = If(String.IsNullOrWhiteSpace(row.PartyList), "", row.PartyList.Trim())
                                cmdInsert.Parameters("@grade").Value = row.GradeLevel.Trim()
                                cmdInsert.Parameters("@motto").Value = If(String.IsNullOrWhiteSpace(row.Motto), "", row.Motto.Trim())
                                cmdInsert.Parameters("@dept").Value = resolvedDept
                                cmdInsert.ExecuteNonQuery()

                                existingCandidates.Add(dupKey) ' prevent in-batch duplicates too
                                addedCount += 1
                            Next
                        End Using

                        trans.Commit()
                    End Using
                End Using

                ' Summary report
                Dim summary As New System.Text.StringBuilder()
                summary.AppendLine($"Import complete!")
                summary.AppendLine($"  Added:      {addedCount} candidate(s)")
                summary.AppendLine($"  Duplicates: {duplicateCount} skipped (already exist)")
                summary.AppendLine($"  Skipped:    {skippedCount} row(s) with issues")

                If skippedNames.Count > 0 Then
                    summary.AppendLine()
                    summary.AppendLine("Skipped rows:")
                    For Each s In skippedNames.Take(10)
                        summary.AppendLine($"  • {s}")
                    Next
                    If skippedNames.Count > 10 Then
                        summary.AppendLine($"  ... and {skippedNames.Count - 10} more.")
                    End If
                End If

                MessageBox.Show(summary.ToString(), "Import Complete", MessageBoxButtons.OK,
                    If(skippedCount > 0 OrElse duplicateCount > 0, MessageBoxIcon.Warning, MessageBoxIcon.Information))

                LoadCandidates(txtSearchCandidates.Text.Trim())

            Catch ex As Exception
                MessageBox.Show("Error importing file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btnAddCandidate_Click(sender As Object, e As EventArgs) Handles btnAddCandidate.Click
        If Not ValidateCandidateInputs() Then Return

        Try
            SetCandidateUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Dim posId As Integer = 0
            Dim selItem = TryCast(cboPosition.SelectedItem, PositionComboItem)
            If selItem IsNot Nothing Then
                posId = selItem.ID
            ElseIf cboPosition.SelectedValue IsNot Nothing Then
                Integer.TryParse(Convert.ToString(cboPosition.SelectedValue), posId)
            End If

            If posId <= 0 Then
                MessageBox.Show("Please select a valid position.", "Invalid Position", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Determine department from selected position text, e.g. "President (College)"
            Dim department As String = String.Empty
            Dim selectedItem = TryCast(cboPosition.SelectedItem, PositionComboItem)
            If selectedItem IsNot Nothing Then
                Dim openIdx = selectedItem.DisplayText.LastIndexOf("("c)
                Dim closeIdx = selectedItem.DisplayText.LastIndexOf(")"c)
                If openIdx >= 0 AndAlso closeIdx > openIdx Then
                    department = selectedItem.DisplayText.Substring(openIdx + 1, closeIdx - openIdx - 1).Trim()
                End If
            End If

            If String.IsNullOrEmpty(department) Then
                MessageBox.Show("Could not determine department from position.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                ' NOTE: requires candidates.department column to exist
                Dim query = "INSERT INTO candidates (position_id, candidate_name, party_list, motto, honors, grade_level, photo_blob, department) " &
                            "VALUES (@posid, @name, @party, @motto, @honors, @grade, @photo, @dept)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@posid", posId)
                    cmd.Parameters.AddWithValue("@name", txtCandidateName.Text.Trim())
                    cmd.Parameters.AddWithValue("@party", txtPartyList.Text.Trim())
                    cmd.Parameters.AddWithValue("@motto", If(String.IsNullOrWhiteSpace(txtMotto.Text), DBNull.Value, txtMotto.Text.Trim()))
                    cmd.Parameters.AddWithValue("@honors", If(lstHonors.Items.Count = 0, DBNull.Value, GetHonorsText()))
                    cmd.Parameters.AddWithValue("@grade", cboGradeLevel.Text)
                    cmd.Parameters.AddWithValue("@dept", department)

                    If Not String.IsNullOrEmpty(_currentPhotoPath) AndAlso File.Exists(_currentPhotoPath) Then
                        Dim photoBytes = File.ReadAllBytes(_currentPhotoPath)
                        cmd.Parameters.AddWithValue("@photo", photoBytes)
                    Else
                        cmd.Parameters.AddWithValue("@photo", DBNull.Value)
                    End If

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Candidate added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearCandidateFields()
            LoadCandidates()
            txtCandidateName.Focus()

        Catch ex As Exception
            MessageBox.Show("Error adding candidate: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetCandidateUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub btnEditCandidate_Click(sender As Object, e As EventArgs) Handles btnEditCandidate.Click
        If _selectedCandidateID = 0 Then
            MessageBox.Show("Please select a candidate to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateCandidateInputs() Then Return

        Try
            SetCandidateUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Dim posId As Integer = 0
            Dim selItem = TryCast(cboPosition.SelectedItem, PositionComboItem)
            If selItem IsNot Nothing Then
                posId = selItem.ID
            ElseIf cboPosition.SelectedValue IsNot Nothing Then
                Integer.TryParse(Convert.ToString(cboPosition.SelectedValue), posId)
            End If

            If posId <= 0 Then
                MessageBox.Show("Please select a valid position.", "Invalid Position", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                Dim updatePhoto As Boolean = (Not String.IsNullOrEmpty(_currentPhotoPath) AndAlso File.Exists(_currentPhotoPath))

                Dim query As String
                If updatePhoto Then
                    query = "UPDATE candidates SET position_id = @posid, candidate_name = @name, " &
                           "party_list = @party, motto = @motto, honors = @honors, grade_level = @grade, " &
                           "photo_blob = @photo WHERE candidate_id = @id"
                Else
                    query = "UPDATE candidates SET position_id = @posid, candidate_name = @name, " &
                           "party_list = @party, motto = @motto, honors = @honors, grade_level = @grade " &
                           "WHERE candidate_id = @id"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", _selectedCandidateID)
                    cmd.Parameters.AddWithValue("@posid", posId)
                    cmd.Parameters.AddWithValue("@name", txtCandidateName.Text.Trim())
                    cmd.Parameters.AddWithValue("@party", txtPartyList.Text.Trim())
                    cmd.Parameters.AddWithValue("@motto", If(String.IsNullOrWhiteSpace(txtMotto.Text), DBNull.Value, txtMotto.Text.Trim()))
                    ' ✅ FIX: Use GetHonorsText() instead of txtNewHonor
                    cmd.Parameters.AddWithValue("@honors", If(lstHonors.Items.Count = 0, DBNull.Value, GetHonorsText()))
                    cmd.Parameters.AddWithValue("@grade", cboGradeLevel.Text)

                    If updatePhoto Then
                        Dim photoBytes = File.ReadAllBytes(_currentPhotoPath)
                        cmd.Parameters.AddWithValue("@photo", photoBytes)
                    End If

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Candidate updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearCandidateFields()
            LoadCandidates()

        Catch ex As Exception
            MessageBox.Show("Error updating candidate: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetCandidateUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    ' ===== Single Candidate Delete with Vote Warning =====
    Private Sub btnDeleteCandidate_Click(sender As Object, e As EventArgs) Handles btnDeleteCandidate.Click
        If _selectedCandidateID = 0 Then
            MessageBox.Show(Me, "Please select a candidate to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '  Check for votes before deletion
        Dim voteCount As Integer = 0
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM votes WHERE candidate_id = @id", conn)
                    cmd.Parameters.AddWithValue("@id", _selectedCandidateID)
                    voteCount = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using

            ' : Add type declaration
            Dim confirmMsg As String
            If voteCount > 0 Then
                confirmMsg = $"This candidate has {voteCount} vote(s). Deleting will remove all associated votes.{vbCrLf}{vbCrLf}Are you sure?"
            Else
                confirmMsg = "Are you sure you want to delete this candidate?"
            End If

            If MessageBox.Show(Me, confirmMsg, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If

            SetCandidateUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        ' Delete votes first if they exist
                        If voteCount > 0 Then
                            Using cmdVotes As New MySqlCommand("DELETE FROM votes WHERE candidate_id = @id", conn, trans)
                                cmdVotes.Parameters.AddWithValue("@id", _selectedCandidateID)
                                cmdVotes.ExecuteNonQuery()
                            End Using
                        End If

                        ' Delete candidate
                        Using cmdCand As New MySqlCommand("DELETE FROM candidates WHERE candidate_id = @id", conn, trans)
                            cmdCand.Parameters.AddWithValue("@id", _selectedCandidateID)
                            cmdCand.ExecuteNonQuery()
                        End Using

                        trans.Commit()
                        MessageBox.Show(Me, "Candidate deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearCandidateFields()
                        LoadCandidates()
                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(Me, "Error deleting candidate: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetCandidateUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub dgvCandidates_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCandidates.SelectionChanged
        If dgvCandidates.SelectedRows.Count > 0 Then
            Dim row = dgvCandidates.SelectedRows(0)

            _selectedCandidateID = Convert.ToInt32(row.Cells("candidate_id").Value)

            ' Existing fields
            txtCandidateName.Text = If(row.Cells("candidate_name").Value, "").ToString()
            txtPartyList.Text = If(row.Cells("party_list").Value, "").ToString()
            cboGradeLevel.Text = If(row.Cells("grade_level").Value, "").ToString()

            ' ✅ NEW: Load motto and honors from database
            LoadCandidateDetails(_selectedCandidateID)

            ' Position combo loading...
            Dim posName = If(row.Cells("position_name").Value, "").ToString()
            For i = 0 To cboPosition.Items.Count - 1
                Dim item = TryCast(cboPosition.Items(i), PositionComboItem)
                If item IsNot Nothing AndAlso item.DisplayText.Contains(posName) Then
                    cboPosition.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ClearCandidateFields()
        End If
    End Sub

    ' ✅ NEW: Load full candidate details including motto, honors, and photo BLOB
    Private Sub LoadCandidateDetails(candidateId As Integer)
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Dim query = "SELECT motto, honors, photo_blob FROM candidates WHERE candidate_id = @id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", candidateId)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Load motto
                            txtMotto.Text = If(reader.IsDBNull(0), "", reader.GetString(0))

                            ' ✅ FIX: Use LoadHonorsList() instead of txtNewHonor
                            LoadHonorsList(If(reader.IsDBNull(1), "", reader.GetString(1)))

                            ' Load photo from BLOB
                            If Not reader.IsDBNull(2) Then
                                Dim photoBytes = CType(reader("photo_blob"), Byte())
                                Using ms As New MemoryStream(photoBytes)
                                    If picCandidatePhoto.Image IsNot Nothing Then
                                        picCandidatePhoto.Image.Dispose()
                                    End If
                                    picCandidatePhoto.Image = Image.FromStream(ms)
                                    picCandidatePhoto.SizeMode = PictureBoxSizeMode.Zoom
                                    If lblNoPhoto IsNot Nothing Then lblNoPhoto.Visible = False
                                End Using
                            Else
                                picCandidatePhoto.Image = Nothing
                                If lblNoPhoto IsNot Nothing Then lblNoPhoto.Visible = True
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("Error loading candidate details: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRefreshCandidates_Click(sender As Object, e As EventArgs) Handles btnRefreshCandidates.Click
        LoadCandidates()
    End Sub

    Private Function ValidateCandidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtCandidateName.Text) Then
            MessageBox.Show(Me, "Please enter candidate name.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCandidateName.Focus()
            Return False
        End If

        ' Try to resolve position if user typed matching text but SelectedItem is Nothing
        If cboPosition.SelectedItem Is Nothing AndAlso Not String.IsNullOrWhiteSpace(cboPosition.Text) Then
            For i = 0 To cboPosition.Items.Count - 1
                Dim item = TryCast(cboPosition.Items(i), PositionComboItem)
                If item IsNot Nothing AndAlso String.Equals(item.DisplayText, cboPosition.Text, StringComparison.OrdinalIgnoreCase) Then
                    cboPosition.SelectedIndex = i
                    Exit For
                End If
            Next
        End If

        If cboPosition.SelectedItem Is Nothing Then
            MessageBox.Show(Me, "Please select a position.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboPosition.Focus()
            Return False
        End If

        If cboGradeLevel.SelectedIndex = -1 Then
            MessageBox.Show(Me, "Please select a grade/year level.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboGradeLevel.Focus()
            Return False
        End If

        ' NOTE: Department/grade consistency check removed for testing.
        Return True
    End Function



    Private Sub btnClearPhoto_Click(sender As Object, e As EventArgs) Handles btnClearPhoto.Click
        If picCandidatePhoto.Image IsNot Nothing Then
            picCandidatePhoto.Image.Dispose()
            picCandidatePhoto.Image = Nothing
        End If
        _currentPhotoPath = ""
        lblNoPhoto.Visible = True
    End Sub

    Private Sub ClearCandidateFields()
        txtCandidateName.Clear()
        txtPartyList.Clear()
        cboPosition.SelectedIndex = -1
        cboGradeLevel.SelectedIndex = -1

        ' Clear motto and honors
        If txtMotto IsNot Nothing Then txtMotto.Clear()
        If txtNewHonor IsNot Nothing Then txtNewHonor.Clear()
        ' ✅ FIX: Clear honors list
        If lstHonors IsNot Nothing Then lstHonors.Items.Clear()

        _selectedCandidateID = 0
        _currentPhotoPath = ""

        If picCandidatePhoto.Image IsNot Nothing Then
            picCandidatePhoto.Image.Dispose()
            picCandidatePhoto.Image = Nothing
        End If

        If lblNoPhoto IsNot Nothing Then lblNoPhoto.Visible = True
    End Sub
    Private Class CandidateImportRow
        Public Property PositionName As String
        Public Property CandidateName As String
        Public Property PartyList As String
        Public Property GradeLevel As String
        Public Property Motto As String
        Public Property Department As String ' NEW: Department property
    End Class
    Private Function ReadCandidateRowsFromCsv(filePath As String) As List(Of CandidateImportRow)
        Dim rows As New List(Of CandidateImportRow)

        Using parser As New TextFieldParser(filePath)
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(",")
            parser.HasFieldsEnclosedInQuotes = True
            parser.TrimWhiteSpace = True

            If parser.EndOfData Then Return rows

            Dim headers = parser.ReadFields()
            If headers Is Nothing OrElse headers.Length = 0 Then
                Throw New Exception("CSV file has no headers.")
            End If

            Dim colPos = FindColumnIndex(headers, {"position", "position_name"})
            Dim colName = FindColumnIndex(headers, {"candidate", "candidate_name", "name"})
            Dim colParty = FindColumnIndex(headers, {"party", "party_list", "partylist"})
            Dim colGrade = FindColumnIndex(headers, {"grade", "grade_level", "year", "year_level"})
            Dim colDept = FindColumnIndex(headers, {"department", "dept"})

            If colPos = -1 OrElse colName = -1 Then
                Throw New Exception("CSV must have at least 'position' and 'candidate' columns.")
            End If

            While Not parser.EndOfData
                Dim fields = parser.ReadFields()
                If fields Is Nothing OrElse fields.Length = 0 Then Continue While

                rows.Add(New CandidateImportRow With {
                    .PositionName = GetFieldSafe(fields, colPos),
                    .CandidateName = GetFieldSafe(fields, colName),
                    .PartyList = GetFieldSafe(fields, colParty),
                    .GradeLevel = GetFieldSafe(fields, colGrade),
                    .Department = GetFieldSafe(fields, colDept)
                })
            End While
        End Using

        Return rows
    End Function

    Private Function ReadCandidateRowsFromXlsx(filePath As String) As List(Of CandidateImportRow)
        Dim rows As New List(Of CandidateImportRow)

        Using wb As New XLWorkbook(filePath)
            Dim ws = wb.Worksheet(1)
            Dim used = ws.RangeUsed()

            If used Is Nothing OrElse used.RowCount() < 2 Then
                Return rows
            End If

            Dim headers As New List(Of String)
            For c As Integer = 1 To used.ColumnCount()
                headers.Add(used.Cell(1, c).GetString().Trim())
            Next

            Dim colPos = FindColumnIndex(headers.ToArray(), {"position", "position_name"})
            Dim colName = FindColumnIndex(headers.ToArray(), {"candidate", "candidate_name", "name"})
            Dim colParty = FindColumnIndex(headers.ToArray(), {"party", "party_list", "partylist"})
            Dim colGrade = FindColumnIndex(headers.ToArray(), {"grade", "grade_level", "year", "year_level"})
            Dim colDept = FindColumnIndex(headers.ToArray(), {"department", "dept"})

            If colPos = -1 OrElse colName = -1 Then
                Throw New Exception("Excel must have at least 'position' and 'candidate' columns.")
            End If

            For r As Integer = 2 To used.RowCount()
                Dim posName = If(colPos >= 0 AndAlso colPos < headers.Count, used.Cell(r, colPos + 1).GetString().Trim(), "")
                Dim candName = If(colName >= 0 AndAlso colName < headers.Count, used.Cell(r, colName + 1).GetString().Trim(), "")
                Dim party = If(colParty >= 0 AndAlso colParty < headers.Count, used.Cell(r, colParty + 1).GetString().Trim(), "")
                Dim grade = If(colGrade >= 0 AndAlso colGrade < headers.Count, used.Cell(r, colGrade + 1).GetString().Trim(), "")
                Dim dept = If(colDept >= 0 AndAlso colDept < headers.Count, used.Cell(r, colDept + 1).GetString().Trim(), "")

                If String.IsNullOrWhiteSpace(posName) AndAlso String.IsNullOrWhiteSpace(candName) Then
                    Continue For
                End If

                rows.Add(New CandidateImportRow With {
                    .PositionName = posName,
                    .CandidateName = candName,
                    .PartyList = party,
                    .GradeLevel = grade,
                    .Department = dept
                })
            Next
        End Using

        Return rows
    End Function

    ''' <summary>
    ''' Finds the index of a header matching any of the given names (case-insensitive).
    ''' Returns -1 if not found.
    ''' </summary>
    Private Function FindColumnIndex(headers As String(), possibleNames As String()) As Integer
        For i As Integer = 0 To headers.Length - 1
            For Each pname In possibleNames
                If String.Equals(headers(i), pname, StringComparison.OrdinalIgnoreCase) Then
                    Return i
                End If
            Next
        Next
        Return -1
    End Function

    ''' <summary>
    ''' Safely gets a field from an array by index. Returns empty string if out of bounds.
    ''' </summary>
    Private Function GetFieldSafe(fields As String(), index As Integer) As String
        If index >= 0 AndAlso index < fields.Length Then
            Return fields(index).Trim()
        End If
        Return ""
    End Function

    Private Sub btnAddHonor_Click(sender As Object, e As EventArgs) Handles btnAddHonor.Click
        Dim honor = txtNewHonor.Text.Trim()

        If String.IsNullOrWhiteSpace(honor) Then
            MessageBox.Show("Please enter an honor/award.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Avoid duplicates
        If lstHonors.Items.Contains(honor) Then
            MessageBox.Show("This honor is already in the list.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        lstHonors.Items.Add(honor)
        txtNewHonor.Clear()
        txtNewHonor.Focus()
    End Sub

    Private Sub btnRemoveHonor_Click(sender As Object, e As EventArgs) Handles btnRemoveHonor.Click
        If lstHonors.SelectedIndex = -1 Then
            MessageBox.Show("Please select an honor to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        lstHonors.Items.RemoveAt(lstHonors.SelectedIndex)
    End Sub

    ' When saving, convert list to newline-separated string
    Private Function GetHonorsText() As String
        Dim honors As New List(Of String)
        For Each item In lstHonors.Items
            honors.Add(item.ToString())
        Next
        Return String.Join(vbCrLf, honors)
    End Function

    ' When loading, split string back into list
    Private Sub LoadHonorsList(honorsText As String)
        lstHonors.Items.Clear()
        If Not String.IsNullOrWhiteSpace(honorsText) Then
            For Each honor In honorsText.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
                lstHonors.Items.Add(honor.Trim())
            Next
        End If
    End Sub

    ' ===== POSITIONS TAB =====

    Private Sub SetupPositionsTab()
        dgvPositions.AutoGenerateColumns = False
        dgvPositions.Columns.Clear()
        dgvPositions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "position_id", .HeaderText = "ID", .DataPropertyName = "position_id", .Width = 50})
        dgvPositions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "position_name", .HeaderText = "Position Name", .DataPropertyName = "position_name", .Width = 200})
        dgvPositions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "department", .HeaderText = "Department", .DataPropertyName = "department", .Width = 120})
        dgvPositions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "display_order", .HeaderText = "Order", .DataPropertyName = "display_order", .Width = 60})
        dgvPositions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "max_votes", .HeaderText = "Max Votes", .DataPropertyName = "max_votes", .Width = 80})
        dgvPositions.Columns.Add(New DataGridViewCheckBoxColumn With {.Name = "is_optional", .HeaderText = "Optional?", .DataPropertyName = "is_optional", .Width = 70})
        dgvPositions.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        cboDepartment.Items.Clear()
        cboDepartment.Items.AddRange({"High School", "College"})
    End Sub

    Private Sub LoadPositionsData()
        Try
            SetPositionUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT position_id, position_name, department, display_order FROM positions ORDER BY department, display_order"

                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvPositions.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(Me, "Error loading positions: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetPositionUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub btnAddPosition_Click(sender As Object, e As EventArgs) Handles btnAddPosition.Click
        If Not ValidatePositionInputs() Then Return

        Try
            SetPositionUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "INSERT INTO positions (position_name, display_order, department, max_votes, is_optional) " &
                            "VALUES (@name, @order, @dept, @maxvotes, @optional)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@name", txtPositionName.Text.Trim())
                    cmd.Parameters.AddWithValue("@order", numDisplayOrder.Value)
                    cmd.Parameters.AddWithValue("@dept", cboDepartment.Text)
                    cmd.Parameters.AddWithValue("@maxvotes", numMaxVotes.Value)
                    cmd.Parameters.AddWithValue("@optional", chkIsOptional.Checked)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show(Me, "Position added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPositionFields()
            LoadPositionsData()
            LoadPositions()
            txtPositionName.Focus()
        Catch ex As Exception
            MessageBox.Show(Me, "Error adding position: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetPositionUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub btnEditPosition_Click(sender As Object, e As EventArgs) Handles btnEditPosition.Click
        If _selectedPositionID = 0 Then
            MessageBox.Show(Me, "Please select a position to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidatePositionInputs() Then Return

        Try
            SetPositionUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "UPDATE positions SET position_name = @name, display_order = @order, " &
                            "department = @dept, max_votes = @maxvotes, is_optional = @optional " &
                            "WHERE position_id = @id"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", _selectedPositionID)
                    cmd.Parameters.AddWithValue("@name", txtPositionName.Text.Trim())
                    cmd.Parameters.AddWithValue("@order", numDisplayOrder.Value)
                    cmd.Parameters.AddWithValue("@dept", cboDepartment.Text)
                    cmd.Parameters.AddWithValue("@maxvotes", numMaxVotes.Value)
                    cmd.Parameters.AddWithValue("@optional", chkIsOptional.Checked)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show(Me, "Position updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPositionFields()
            LoadPositionsData()
            LoadPositions()
            txtPositionName.Focus()
        Catch ex As Exception
            MessageBox.Show(Me, "Error updating position: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetPositionUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub btnDeletePosition_Click(sender As Object, e As EventArgs) Handles btnDeletePosition.Click
        If _selectedPositionID = 0 Then
            MessageBox.Show(Me, "Please select a position to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show(Me, "Are you sure you want to delete this position? All candidates for this position will also be deleted!",
                          "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
            Return
        End If

        Try
            SetPositionUiEnabled(False)
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        ' First delete related candidates, then delete the position.
                        Using cmdDelCandidates As New MySqlCommand("DELETE FROM candidates WHERE position_id = @id", conn, trans)
                            cmdDelCandidates.Parameters.AddWithValue("@id", _selectedPositionID)
                            cmdDelCandidates.ExecuteNonQuery()
                        End Using

                        Using cmdDelPos As New MySqlCommand("DELETE FROM positions WHERE position_id = @id", conn, trans)
                            cmdDelPos.Parameters.AddWithValue("@id", _selectedPositionID)
                            Dim rows = cmdDelPos.ExecuteNonQuery()
                            If rows = 0 Then
                                Throw New Exception("No position record found to delete.")
                            End If
                        End Using

                        trans.Commit()
                    Catch ex As Exception
                        Try
                            trans.Rollback()
                        Catch
                            ' swallow rollback errors
                        End Try
                        Throw
                    End Try
                End Using
            End Using

            MessageBox.Show(Me, "Position and related candidates deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPositionFields()
            LoadPositionsData()
            LoadPositions()
            LoadCandidates() ' Refresh candidates since related ones were deleted
        Catch ex As Exception
            MessageBox.Show(Me, "Error deleting position: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetPositionUiEnabled(True)
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    Private Sub dgvPositions_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPositions.SelectionChanged
        If dgvPositions.SelectedRows.Count > 0 Then
            Dim row = dgvPositions.SelectedRows(0)
            Try
                _selectedPositionID = If(row.Cells("position_id").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("position_id").Value),
                                          Convert.ToInt32(row.Cells("position_id").Value), 0)
            Catch
                _selectedPositionID = 0
            End Try

            txtPositionName.Text = If(row.Cells("position_name").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("position_name").Value),
                                      row.Cells("position_name").Value.ToString(), String.Empty)
            numDisplayOrder.Value = If(row.Cells("display_order").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("display_order").Value),
                                       Convert.ToDecimal(row.Cells("display_order").Value), 1D)
            cboDepartment.Text = If(row.Cells("department").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("department").Value),
                                    row.Cells("department").Value.ToString(), String.Empty)
            numMaxVotes.Value = If(row.Cells("max_votes").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("max_votes").Value),
                                   Convert.ToDecimal(row.Cells("max_votes").Value), 1D)
            chkIsOptional.Checked = If(row.Cells("is_optional").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("is_optional").Value),
                                       Convert.ToBoolean(row.Cells("is_optional").Value), False)
        End If
    End Sub

    Private Sub btnRefreshPositions_Click(sender As Object, e As EventArgs) Handles btnRefreshPositions.Click
        LoadPositionsData()
    End Sub

    Private Function ValidatePositionInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtPositionName.Text) Then
            MessageBox.Show(Me, "Please enter position name.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPositionName.Focus()
            Return False
        End If

        If cboDepartment.SelectedIndex = -1 Then
            MessageBox.Show(Me, "Please select a department.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboDepartment.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearPositionFields()
        txtPositionName.Clear()
        numDisplayOrder.Value = 1
        numMaxVotes.Value = 1
        chkIsOptional.Checked = False
        cboDepartment.SelectedIndex = -1
        _selectedPositionID = 0
    End Sub

    ' ===== UI helpers =====

    Private Sub SetCandidateUiEnabled(enabled As Boolean)
        btnAddCandidate.Enabled = enabled
        btnEditCandidate.Enabled = enabled
        btnDeleteCandidate.Enabled = enabled
        btnRefreshCandidates.Enabled = enabled
        cboPosition.Enabled = enabled
        txtCandidateName.Enabled = enabled
        txtPartyList.Enabled = enabled
        cboGradeLevel.Enabled = enabled
    End Sub

    Private Sub SetPositionUiEnabled(enabled As Boolean)
        btnAddPosition.Enabled = enabled
        btnEditPosition.Enabled = enabled
        btnDeletePosition.Enabled = enabled
        btnRefreshPositions.Enabled = enabled
        txtPositionName.Enabled = enabled
        numDisplayOrder.Enabled = enabled
        cboDepartment.Enabled = enabled
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Me.Close()
    End Sub


End Class