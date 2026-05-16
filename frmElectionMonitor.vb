Imports System.IO
Imports System.Text
Imports MySql.Data.MySqlClient
Imports ClosedXML.Excel
Imports Microsoft.VisualBasic.FileIO


Public Class frmElectionMonitor
    Private tmrRefresh As New Timer() With {.Interval = 30000}  ' 30 seconds

    Private Sub frmElectionMonitor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupVoterTrackingTab()
        SetupResultsTab()
        SetupLogsTab()

        ' Default filters
        cboFilterDepartment.SelectedIndex = 0
        cboFilterStatus.SelectedIndex = 0
        cboResultsDepartment.SelectedIndex = 0

        LoadVoterTracking()
        LoadSystemLogs()
        LoadElectionResults(cboResultsDepartment.Text)

        AddHandler tmrRefresh.Tick, AddressOf tmrRefresh_Tick
        tmrRefresh.Start()
    End Sub

    Private Sub tmrRefresh_Tick(sender As Object, e As EventArgs)
        ' Only refresh if election is active (or always if you prefer)
        LoadVoterTracking(txtSearchVoters.Text.Trim(), cboFilterDepartment.Text, cboFilterStatus.Text)
        LoadElectionResults(cboResultsDepartment.Text)
        ' Logs can stay manual to avoid spam
    End Sub

    ' ===== TAB 1: VOTER TRACKING =====

    Private Sub SetupVoterTrackingTab()
        dgvVoterTracking.AutoGenerateColumns = False
        dgvVoterTracking.Columns.Clear()

        dgvVoterTracking.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "Select",
            .HeaderText = "✓",
            .Width = 40
        })

        dgvVoterTracking.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Student_LRN", .HeaderText = "LRN", .DataPropertyName = "Student_LRN", .Width = 120})
        dgvVoterTracking.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Student_Name", .HeaderText = "Name", .DataPropertyName = "Student_Name", .Width = 200})
        dgvVoterTracking.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Year_Level", .HeaderText = "Year", .DataPropertyName = "Year_Level", .Width = 100})
        dgvVoterTracking.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "department", .HeaderText = "Dept", .DataPropertyName = "department", .Width = 120})
        dgvVoterTracking.Columns.Add(New DataGridViewCheckBoxColumn With {.Name = "has_voted", .HeaderText = "Voted", .DataPropertyName = "has_voted", .Width = 80})

        dgvVoterTracking.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        cboFilterDepartment.Items.Clear()
        cboFilterDepartment.Items.AddRange(New Object() {"All", "High School", "College"})

        cboFilterStatus.Items.Clear()
        cboFilterStatus.Items.AddRange(New Object() {"All", "Voted", "Not Voted"})
    End Sub

    Private Sub LoadVoterTracking(Optional search As String = "", Optional department As String = "All", Optional status As String = "All")
        Try
            Dim query As New StringBuilder("SELECT Student_LRN, Student_Name, Year_Level, department, has_voted FROM students WHERE 1=1")

            If department <> "All" Then
                query.Append(" AND department = @dept")
            End If

            If status = "Voted" Then
                query.Append(" AND has_voted = 1")
            ElseIf status = "Not Voted" Then
                query.Append(" AND has_voted = 0")
            End If

            If Not String.IsNullOrWhiteSpace(search) Then
                query.Append(" AND (Student_LRN LIKE @search OR Student_Name LIKE @search OR Year_Level LIKE @search)")
            End If

            query.Append(" ORDER BY department, Year_Level, Student_Name")

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Using cmd As New MySqlCommand(query.ToString(), conn)
                    If department <> "All" Then cmd.Parameters.AddWithValue("@dept", department)
                    If Not String.IsNullOrWhiteSpace(search) Then cmd.Parameters.AddWithValue("@search", "%" & search.Trim() & "%")

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        dgvVoterTracking.DataSource = dt
                        UpdateTrackingStats(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading voters: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateTrackingStats(dt As DataTable)
        Dim total As Integer = dt.Rows.Count
        Dim voted As Integer = 0

        For Each row As DataRow In dt.Rows
            If row("has_voted") IsNot DBNull.Value AndAlso Convert.ToInt32(row("has_voted")) = 1 Then
                voted += 1
            End If
        Next

        Dim notVoted As Integer = total - voted
        Dim pctText As String = If(total > 0, ((voted / CDbl(total)) * 100).ToString("F1"), "0")

        lblTrackingStats.Text = $"Total: {total} | Voted: {voted} ({pctText}%) | Not Voted: {notVoted}"
    End Sub

    Private Sub txtSearchVoters_TextChanged(sender As Object, e As EventArgs) Handles txtSearchVoters.TextChanged
        LoadVoterTracking(txtSearchVoters.Text.Trim(), cboFilterDepartment.Text, cboFilterStatus.Text)
    End Sub

    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        LoadVoterTracking(txtSearchVoters.Text.Trim(), cboFilterDepartment.Text, cboFilterStatus.Text)
    End Sub

    Private Sub btnExportVoters_Click(sender As Object, e As EventArgs) Handles btnExportVoters.Click
        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|PDF Files (*.pdf)|*.pdf"
            saveDialog.FileName = $"Voter_Tracking_{Date.Now:yyyyMMdd_HHmmss}.xlsx"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim ext = Path.GetExtension(saveDialog.FileName).ToLowerInvariant()

                Select Case ext
                    Case ".xlsx"
                        ExportDataGridViewToXlsx(dgvVoterTracking, saveDialog.FileName, "VoterTracking")
                    Case ".csv"
                        ExportDataGridViewToCSV(dgvVoterTracking, saveDialog.FileName)
                    Case ".pdf"
                        ExportDataGridViewToPdf(dgvVoterTracking, saveDialog.FileName, "Voter Tracking Report")
                End Select

                MessageBox.Show("Voter list exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error exporting: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== STUDENT IMPORT HELPER =====

    Private Class StudentImportRow
        Public Property StudentLRN As String
        Public Property StudentName As String
        Public Property YearLevel As String
        Public Property Department As String
    End Class

    Private Function ReadStudentRowsFromCsv(filePath As String) As List(Of StudentImportRow)
        Dim rows As New List(Of StudentImportRow)

        Using parser As New Microsoft.VisualBasic.FileIO.TextFieldParser(filePath)
            parser.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited
            parser.SetDelimiters(",")
            parser.HasFieldsEnclosedInQuotes = True
            parser.TrimWhiteSpace = True

            If parser.EndOfData Then Return rows

            Dim headers = parser.ReadFields()
            If headers Is Nothing OrElse headers.Length = 0 Then
                Throw New Exception("CSV file has no headers.")
            End If

            Dim colLRN = FindColumnIndex(headers, {"lrn", "student_lrn", "id", "student_id"})
            Dim colName = FindColumnIndex(headers, {"name", "student_name", "student"})
            Dim colYear = FindColumnIndex(headers, {"year", "year_level", "grade", "grade_level"})
            Dim colDept = FindColumnIndex(headers, {"department", "dept", "school"})

            If colLRN = -1 OrElse colName = -1 Then
                Throw New Exception("CSV must have at least 'LRN' and 'Name' columns.")
            End If

            While Not parser.EndOfData
                Dim fields = parser.ReadFields()
                If fields Is Nothing OrElse fields.Length = 0 Then Continue While

                rows.Add(New StudentImportRow With {
                    .StudentLRN = GetFieldSafe(fields, colLRN),
                    .StudentName = GetFieldSafe(fields, colName),
                    .YearLevel = GetFieldSafe(fields, colYear),
                    .Department = GetFieldSafe(fields, colDept)
                })
            End While
        End Using

        Return rows
    End Function

    Private Function ReadStudentRowsFromXlsx(filePath As String) As List(Of StudentImportRow)
        Dim rows As New List(Of StudentImportRow)

        Using wb As New XLWorkbook(filePath)
            Dim ws = wb.Worksheet(1)
            Dim used = ws.RangeUsed()

            If used Is Nothing OrElse used.RowCount() < 2 Then Return rows

            Dim headers As New List(Of String)
            For c As Integer = 1 To used.ColumnCount()
                headers.Add(used.Cell(1, c).GetString().Trim())
            Next

            Dim colLRN = FindColumnIndex(headers.ToArray(), {"lrn", "student_lrn", "id", "student_id"})
            Dim colName = FindColumnIndex(headers.ToArray(), {"name", "student_name", "student"})
            Dim colYear = FindColumnIndex(headers.ToArray(), {"year", "year_level", "grade", "grade_level"})
            Dim colDept = FindColumnIndex(headers.ToArray(), {"department", "dept", "school"})

            If colLRN = -1 OrElse colName = -1 Then
                Throw New Exception("Excel must have at least 'LRN' and 'Name' columns.")
            End If

            For r As Integer = 2 To used.RowCount()
                Dim lrn = If(colLRN >= 0, used.Cell(r, colLRN + 1).GetString().Trim(), "")
                Dim name = If(colName >= 0, used.Cell(r, colName + 1).GetString().Trim(), "")
                Dim year = If(colYear >= 0, used.Cell(r, colYear + 1).GetString().Trim(), "")
                Dim dept = If(colDept >= 0, used.Cell(r, colDept + 1).GetString().Trim(), "")

                If String.IsNullOrWhiteSpace(lrn) AndAlso String.IsNullOrWhiteSpace(name) Then
                    Continue For
                End If

                rows.Add(New StudentImportRow With {
                    .StudentLRN = lrn,
                    .StudentName = name,
                    .YearLevel = year,
                    .Department = dept
                })
            Next
        End Using

        Return rows
    End Function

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

    Private Function GetFieldSafe(fields As String(), index As Integer) As String
        If index >= 0 AndAlso index < fields.Length Then
            Return fields(index).Trim()
        End If
        Return ""
    End Function

    Private Sub btnImportStudents_Click(sender As Object, e As EventArgs) Handles btnImportStudents.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv"
            ofd.Title = "Select student import file"

            If ofd.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim ext = Path.GetExtension(ofd.FileName).ToLowerInvariant()
                Dim importRows As List(Of StudentImportRow)

                If ext = ".xlsx" Then
                    importRows = ReadStudentRowsFromXlsx(ofd.FileName)
                ElseIf ext = ".csv" Then
                    importRows = ReadStudentRowsFromCsv(ofd.FileName)
                Else
                    MessageBox.Show("Unsupported file type.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                If importRows.Count = 0 Then
                    MessageBox.Show("No valid data rows found.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim addedCount As Integer = 0
                Dim updatedCount As Integer = 0

                Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                    conn.Open()

                    Using trans = conn.BeginTransaction()
                        Using cmdInsert As New MySqlCommand(
                            "INSERT INTO students (Student_LRN, Student_Name, Year_Level, department, has_voted) " &
                            "VALUES (@lrn, @name, @year, @dept, 0) " &
                            "ON DUPLICATE KEY UPDATE Student_Name = VALUES(Student_Name), Year_Level = VALUES(Year_Level), department = VALUES(department)",
                            conn, trans)

                            cmdInsert.Parameters.Add("@lrn", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@name", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@year", MySqlDbType.VarChar)
                            cmdInsert.Parameters.Add("@dept", MySqlDbType.VarChar)

                            For Each row In importRows
                                If String.IsNullOrWhiteSpace(row.StudentLRN) OrElse String.IsNullOrWhiteSpace(row.StudentName) Then
                                    Continue For
                                End If

                                cmdInsert.Parameters("@lrn").Value = row.StudentLRN.Trim()
                                cmdInsert.Parameters("@name").Value = row.StudentName.Trim()
                                cmdInsert.Parameters("@year").Value = If(String.IsNullOrWhiteSpace(row.YearLevel), "Grade 11", row.YearLevel.Trim())
                                cmdInsert.Parameters("@dept").Value = If(String.IsNullOrWhiteSpace(row.Department), "High School", row.Department.Trim())

                                Dim affected = cmdInsert.ExecuteNonQuery()
                                If affected = 1 Then
                                    addedCount += 1
                                ElseIf affected = 2 Then
                                    updatedCount += 1
                                End If
                            Next
                        End Using

                        trans.Commit()
                    End Using
                End Using

                MessageBox.Show($"Import complete!" & vbCrLf &
                              $"Added: {addedCount} new students" & vbCrLf &
                              $"Updated: {updatedCount} existing students",
                              "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

                LoadVoterTracking(txtSearchVoters.Text.Trim(), cboFilterDepartment.Text, cboFilterStatus.Text)

            Catch ex As Exception
                MessageBox.Show("Error importing students: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
    Private Sub btnResetVotes_Click(sender As Object, e As EventArgs) Handles btnResetVotes.Click
        If MessageBox.Show(
            "⚠️ WARNING: This will reset ALL student votes to 0 (not voted) and DELETE all vote records!" & vbCrLf & vbCrLf &
            "This action CANNOT be undone!" & vbCrLf & vbCrLf &
            "Are you absolutely sure you want to reset all votes?",
            "Confirm Reset All Votes",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Return
        End If

        ' Double confirmation
        If MessageBox.Show(
            "FINAL CONFIRMATION" & vbCrLf & vbCrLf &
            "This will:" & vbCrLf &
            "• Set all students' has_voted = 0" & vbCrLf &
            "• Delete ALL vote records from the votes table" & vbCrLf & vbCrLf &
            "Click YES to proceed with reset.",
            "Final Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Stop,
            MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Return
        End If

        Try
            Cursor.Current = Cursors.WaitCursor

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                Using trans = conn.BeginTransaction()
                    Try
                        ' Delete all vote records
                        Using cmdDeleteVotes As New MySqlCommand("DELETE FROM votes", conn, trans)
                            cmdDeleteVotes.ExecuteNonQuery()
                        End Using

                        ' Reset all students' has_voted flag
                        Using cmdResetStudents As New MySqlCommand("UPDATE students SET has_voted = 0", conn, trans)
                            Dim rowsAffected = cmdResetStudents.ExecuteNonQuery()
                            trans.Commit()

                            MessageBox.Show(
                                $"All votes have been reset successfully!" & vbCrLf & vbCrLf &
                                $"• {rowsAffected} students reset to 'not voted'" & vbCrLf &
                                $"• All vote records deleted",
                                "Reset Complete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                        End Using
                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            ' Refresh the voter tracking grid
            LoadVoterTracking(txtSearchVoters.Text.Trim(), cboFilterDepartment.Text, cboFilterStatus.Text)

        Catch ex As Exception
            MessageBox.Show("Error resetting votes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor.Current = Cursors.Default
        End Try
    End Sub

    ' ===== TAB 2: ELECTION RESULTS =====

    Private Sub SetupResultsTab()
        dgvResults.AutoGenerateColumns = False
        dgvResults.Columns.Clear()
        dgvResults.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "position_name", .HeaderText = "Position", .DataPropertyName = "position_name", .Width = 150})
        dgvResults.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "candidate_name", .HeaderText = "Candidate", .DataPropertyName = "candidate_name", .Width = 200})
        dgvResults.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "party_list", .HeaderText = "Party", .DataPropertyName = "party_list", .Width = 120})
        dgvResults.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "vote_count", .HeaderText = "Votes", .DataPropertyName = "vote_count", .Width = 80})
        dgvResults.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "percentage", .HeaderText = "Percentage", .DataPropertyName = "percentage", .Width = 100})
        dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        cboResultsDepartment.Items.Clear()
        cboResultsDepartment.Items.AddRange(New Object() {"All", "High School", "College"})
    End Sub

    Private Sub btnLoadResults_Click(sender As Object, e As EventArgs) Handles btnLoadResults.Click
        If cboResultsDepartment.SelectedIndex = -1 Then
            MessageBox.Show("Please select a department.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        LoadElectionResults(cboResultsDepartment.Text)
    End Sub

    Private Sub LoadElectionResults(department As String)
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT p.position_name, c.candidate_name, c.party_list, " &
                           "COUNT(v.vote_id) AS vote_count, " &
                           "(COUNT(v.vote_id) * 100.0 / NULLIF((SELECT COUNT(v2.vote_id) FROM votes v2 " &
                           "INNER JOIN candidates c2 ON v2.candidate_id = c2.candidate_id " &
                           "WHERE c2.position_id = p.position_id), 0)) AS percentage " &
                           "FROM positions p " &
                           "INNER JOIN candidates c ON p.position_id = c.position_id " &
                           "LEFT JOIN votes v ON c.candidate_id = v.candidate_id " &
                           "WHERE (@dept = 'All' OR p.department = @dept) " &
                           "GROUP BY p.position_id, p.position_name, c.candidate_id, c.candidate_name, c.party_list " &
                           "ORDER BY p.display_order, vote_count DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@dept", department)

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' Keep numeric column numeric; just round it
                        For Each row As DataRow In dt.Rows
                            If IsDBNull(row("percentage")) Then
                                row("percentage") = 0D
                            Else
                                row("percentage") = Math.Round(Convert.ToDouble(row("percentage")), 1)
                            End If
                        Next

                        dgvResults.DataSource = dt
                        ColorCodeResults()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading results: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ColorCodeResults()
        If dgvResults.Rows.Count = 0 Then Return

        Dim currentPosition As String = ""
        Dim maxVotes As Integer = 0

        For i = 0 To dgvResults.Rows.Count - 1
            Dim position = dgvResults.Rows(i).Cells("position_name").Value.ToString()
            Dim votes = Convert.ToInt32(dgvResults.Rows(i).Cells("vote_count").Value)

            If position <> currentPosition Then
                currentPosition = position
                maxVotes = votes
                dgvResults.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                dgvResults.Rows(i).DefaultCellStyle.Font = New Font(dgvResults.Font, FontStyle.Bold)
            ElseIf votes = maxVotes AndAlso maxVotes > 0 Then
                ' Tie for first place
                dgvResults.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
            End If
        Next
    End Sub

    Private Sub btnExportResults_Click(sender As Object, e As EventArgs) Handles btnExportResults.Click
        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt"
            saveDialog.FileName = $"Election_Results_{cboResultsDepartment.Text.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim ext = Path.GetExtension(saveDialog.FileName).ToLowerInvariant()

                If ext = ".xlsx" Then
                    ExportDataGridViewToXlsx(dgvResults, saveDialog.FileName, "ElectionResults")
                ElseIf ext = ".csv" Then
                    ExportDataGridViewToCSV(dgvResults, saveDialog.FileName)
                Else
                    ExportResultsToText(saveDialog.FileName)
                End If
                MessageBox.Show("Results exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error exporting: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExportResultsToText(filePath As String)
        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("MACSAT STUDENT COUNCIL ELECTION RESULTS")
        sb.AppendLine($"Department: {cboResultsDepartment.Text}")
        sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine(New String("="c, 80))
        sb.AppendLine()

        Dim currentPosition As String = ""

        For Each row As DataGridViewRow In dgvResults.Rows
            Dim position = row.Cells("position_name").Value.ToString()

            If position <> currentPosition Then
                currentPosition = position
                sb.AppendLine()
                sb.AppendLine($"{position}")
                sb.AppendLine(New String("-"c, 50))
            End If

            Dim candidate = row.Cells("candidate_name").Value.ToString()
            Dim party = row.Cells("party_list").Value.ToString()
            Dim votes = row.Cells("vote_count").Value.ToString()
            Dim pct = row.Cells("percentage").Value.ToString()

            sb.AppendLine($"  {candidate} ({party}): {votes} votes ({pct})")
        Next

        File.WriteAllText(filePath, sb.ToString())
    End Sub

    ' ===== TAB 3: SYSTEM LOGS =====

    Private Sub SetupLogsTab()
        dgvLogs.AutoGenerateColumns = False
        dgvLogs.Columns.Clear()
        dgvLogs.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "log_id", .HeaderText = "ID", .DataPropertyName = "log_id", .Width = 60})
        dgvLogs.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "username", .HeaderText = "Username", .DataPropertyName = "username", .Width = 120})
        dgvLogs.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "activity", .HeaderText = "Activity", .DataPropertyName = "activity", .Width = 300})
        dgvLogs.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "activity_timestamp", .HeaderText = "Timestamp", .DataPropertyName = "activity_timestamp", .Width = 150})
        dgvLogs.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "ip_address", .HeaderText = "IP Address", .DataPropertyName = "ip_address", .Width = 120})
        dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        dtpLogFrom.Value = DateTime.Now.AddDays(-7)
        dtpLogTo.Value = DateTime.Now
    End Sub

    Private Sub LoadSystemLogs(Optional searchTerm As String = "")
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query As New System.Text.StringBuilder()
                query.Append("SELECT log_id, username, activity, activity_timestamp, ip_address FROM admin_activity_log WHERE 1=1")

                query.Append(" AND activity_timestamp BETWEEN @fromdate AND @todate")

                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query.Append(" AND (username LIKE @search OR activity LIKE @search)")
                End If

                query.Append(" ORDER BY activity_timestamp DESC LIMIT 1000")

                Using cmd As New MySqlCommand(query.ToString(), conn)
                    cmd.Parameters.AddWithValue("@fromdate", dtpLogFrom.Value.Date)
                    cmd.Parameters.AddWithValue("@todate", dtpLogTo.Value.Date.AddDays(1).AddSeconds(-1))

                    If Not String.IsNullOrWhiteSpace(searchTerm) Then
                        cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        dgvLogs.DataSource = dt
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading logs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearchLogs_Click(sender As Object, e As EventArgs) Handles btnSearchLogs.Click
        LoadSystemLogs(txtLogSearch.Text.Trim())
    End Sub

    Private Sub btnClearLogs_Click(sender As Object, e As EventArgs) Handles btnClearLogs.Click
        If MessageBox.Show("Are you sure you want to clear all activity logs? This action cannot be undone!",
                          "Confirm Clear Logs", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "DELETE FROM admin_activity_log"
                Using cmd As New MySqlCommand(query, conn)
                    conn.Open()
                    Dim rowsAffected = cmd.ExecuteNonQuery()
                    MessageBox.Show($"{rowsAffected} log entries cleared successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

            LoadSystemLogs()

        Catch ex As Exception
            MessageBox.Show("Error clearing logs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== HELPER METHODS =====

    Private Sub ExportDataGridViewToCSV(dgv As DataGridView, filePath As String)
        Dim sb As New System.Text.StringBuilder()

        ' Headers
        Dim headers = dgv.Columns.Cast(Of DataGridViewColumn)().Select(Function(col) col.HeaderText)
        sb.AppendLine(String.Join(",", headers))

        ' Rows
        For Each row As DataGridViewRow In dgv.Rows
            Dim cells = row.Cells.Cast(Of DataGridViewCell)().Select(Function(cell)
                                                                         If cell.Value Is Nothing Then
                                                                             Return ""
                                                                         Else
                                                                             Return $"""{cell.Value.ToString().Replace("""", """""")}"""
                                                                         End If
                                                                     End Function)
            sb.AppendLine(String.Join(",", cells))
        Next

        File.WriteAllText(filePath, sb.ToString())
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Me.Close()

    End Sub

    Private Sub frmElectionMonitor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        tmrRefresh.Stop()
        RemoveHandler tmrRefresh.Tick, AddressOf tmrRefresh_Tick
    End Sub
    Private Sub ExportDataGridViewToXlsx(dgv As DataGridView, filePath As String, sheetName As String)
        Using wb As New XLWorkbook()
            Dim safeSheetName = sheetName
            For Each ch In New Char() {":"c, "\"c, "/"c, "?"c, "*"c, "["c, "]"c}
                safeSheetName = safeSheetName.Replace(ch, "_"c)
            Next
            If safeSheetName.Length > 31 Then
                safeSheetName = safeSheetName.Substring(0, 31)
            End If

            Dim ws = wb.Worksheets.Add(safeSheetName)

            Dim exportCols As New List(Of DataGridViewColumn)
            For Each col As DataGridViewColumn In dgv.Columns
                If col.Visible Then exportCols.Add(col)
            Next

            ' Header
            For c As Integer = 0 To exportCols.Count - 1
                ws.Cell(1, c + 1).Value = exportCols(c).HeaderText
                ws.Cell(1, c + 1).Style.Font.Bold = True
            Next

            ' Rows
            Dim r As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If row.IsNewRow Then Continue For

                For c As Integer = 0 To exportCols.Count - 1
                    Dim v = row.Cells(exportCols(c).Name).Value
                    ws.Cell(r, c + 1).Value = If(v Is Nothing, "", v.ToString())
                Next

                r += 1
            Next

            ws.Columns().AdjustToContents()
            wb.SaveAs(filePath)
        End Using
    End Sub
    Private Sub ExportDataGridViewToPdf(dgv As DataGridView, filePath As String, title As String)
        Using fs As New FileStream(filePath, FileMode.Create, FileAccess.Write)
            Dim writer = New iText.Kernel.Pdf.PdfWriter(fs)
            Dim pdfDoc = New iText.Kernel.Pdf.PdfDocument(writer)
            Dim document = New iText.Layout.Document(pdfDoc, iText.Kernel.Geom.PageSize.A4.Rotate())

            ' Title
            Dim titleFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD)
            Dim bodyFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA)

            document.Add(New iText.Layout.Element.Paragraph(title) _
                .SetFont(titleFont) _
                .SetFontSize(14) _
                .SetMarginBottom(4))

            document.Add(New iText.Layout.Element.Paragraph($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}") _
                .SetFont(bodyFont) _
                .SetFontSize(9) _
                .SetMarginBottom(10))

            ' Visible columns only
            Dim exportCols As New List(Of DataGridViewColumn)
            For Each col As DataGridViewColumn In dgv.Columns
                If col.Visible Then exportCols.Add(col)
            Next

            ' Build table
            Dim table As New iText.Layout.Element.Table(exportCols.Count)
            table.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100))

            ' Header row
            For Each col In exportCols
                table.AddHeaderCell(
                    New iText.Layout.Element.Cell().Add(
                        New iText.Layout.Element.Paragraph(col.HeaderText) _
                            .SetFont(titleFont).SetFontSize(9)) _
                        .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY))
            Next

            ' Data rows
            For Each row As DataGridViewRow In dgv.Rows
                If row.IsNewRow Then Continue For
                For Each col In exportCols
                    Dim val = row.Cells(col.Name).Value
                    table.AddCell(
                        New iText.Layout.Element.Cell().Add(
                            New iText.Layout.Element.Paragraph(If(val Is Nothing, "", val.ToString())) _
                                .SetFont(bodyFont).SetFontSize(8)))
                Next
            Next

            document.Add(table)
            document.Close()
        End Using
    End Sub

End Class