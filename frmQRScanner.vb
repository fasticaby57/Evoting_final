Imports System.Drawing
Imports System.IO
Imports MySql.Data.MySqlClient
Imports OpenCvSharp
Imports OpenCvSharp.Extensions
Imports ZXing
Imports ZXing.Windows.Compatibility

Public Class frmQRScanner
    Private _capture As VideoCapture = Nothing
    Private _barcodeReader As BarcodeReader = Nothing
    Private _lastScannedCode As String = ""
    Private _scanCooldown As Boolean = False
    Private WithEvents _timer As New Timer With {.Interval = 30} ' ~33 fps

    Private _electionActiveCache As Boolean = False
    Private _lastElectionCheck As DateTime = DateTime.MinValue
    Private Const CACHE_SECONDS As Integer = 30 ' Refresh every 30 seconds

    Private _isActualExit As Boolean? = Nothing  ' ✅ Changed to nullable

    Private Sub frmQRScanner_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _barcodeReader = New BarcodeReader() With {
            .AutoRotate = True,
            .TryInverted = True,
            .Options = New ZXing.Common.DecodingOptions() With {
                .TryHarder = True,
                .PossibleFormats = {ZXing.BarcodeFormat.QR_CODE}
            }
        }

        LoadAvailableCameras()


        _scanCooldown = False
        _lastScannedCode = ""

        ' ✅ NEW: Check election status and disable controls if inactive
        UpdateElectionStatusUI()
    End Sub

    Private Sub UpdateElectionStatusUI()
        Dim isActive = IsElectionActive()

        If isActive Then
            ' ===== ELECTION ACTIVE =====
            btnStartCamera.Text = "START CAMERA"
            btnStartCamera.BackColor = Color.Gray
            btnVerifyID.Text = "VERIFY ID"
            btnVerifyID.BackColor = Color.ForestGreen

            lblElectionStatus.Text = "✓ ELECTION ACTIVE - Voting Enabled"
            lblElectionStatus.ForeColor = Color.White
            lblElectionStatus.BackColor = Color.Green
            lblElectionStatus.Font = New Font(lblElectionStatus.Font, FontStyle.Bold)
        Else
            ' ===== ELECTION INACTIVE =====
            ' ✅ KEEP BUTTONS ENABLED (but will show warning when clicked)
            btnStartCamera.Text = "START CAMERA (Inactive)"
            btnStartCamera.BackColor = Color.LightCoral  ' Red tint
            btnVerifyID.Text = "VERIFY ID (Inactive)"
            btnVerifyID.BackColor = Color.LightCoral

            lblElectionStatus.Text = "⚠ ELECTION INACTIVE - Contact Technician to Enable"
            lblElectionStatus.ForeColor = Color.White
            lblElectionStatus.BackColor = Color.Red
            lblElectionStatus.Font = New Font(lblElectionStatus.Font, FontStyle.Bold)
        End If

        ' ✅ ALWAYS KEEP ENABLED (checks happen at click time)
        btnStartCamera.Enabled = True
        btnVerifyID.Enabled = True
        txtStudentID.Enabled = True
        cboCamera.Enabled = True
    End Sub

    ' Safe UI update helper (prevents cross-thread exceptions)
    Private Delegate Sub SafeUIUpdateDelegate(action As Action)
    Private Sub SafeUIUpdate(action As Action)
        If Me.InvokeRequired Then
            Me.Invoke(New SafeUIUpdateDelegate(Sub() SafeUIUpdate(action)))
        Else
            Try
                action()
            Catch ex As Exception
                Debug.WriteLine("SafeUIUpdate error: " & ex.Message)
            End Try
        End If
    End Sub

    Private Function IsElectionActive() As Boolean
        ' Use cached value if recent
        If (DateTime.Now - _lastElectionCheck).TotalSeconds < CACHE_SECONDS Then
            Return _electionActiveCache
        End If

        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Dim cmd As New MySqlCommand("SELECT is_active FROM election_settings WHERE election_id = 1", conn)
                Dim result = cmd.ExecuteScalar()

                _electionActiveCache = If(result IsNot Nothing, Convert.ToBoolean(result), False)
                _lastElectionCheck = DateTime.Now

                Return _electionActiveCache
            End Using
        Catch ex As Exception
            Debug.WriteLine("Election status check error: " & ex.Message)
            Return False
        End Try
    End Function

    Private Sub LoadAvailableCameras()
        Try
            cboCamera.Items.Clear()
            For i As Integer = 0 To 3
                Using test As New VideoCapture(i)
                    If test.IsOpened() Then
                        cboCamera.Items.Add($"Camera {i} ({test.FrameWidth}×{test.FrameHeight})")
                        test.Release()
                    End If
                End Using
            Next

            If cboCamera.Items.Count = 0 Then
                MessageBox.Show("No camera detected.", "No Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                btnStartCamera.Enabled = False
                Return
            End If

            cboCamera.SelectedIndex = 0
            btnStartCamera.Enabled = True

        Catch ex As Exception
            MessageBox.Show("Camera detection failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            btnStartCamera.Enabled = False
        End Try
    End Sub

    Private Sub btnStartCamera_Click(sender As Object, e As EventArgs) Handles btnStartCamera.Click
        ' ✅ CHECK ELECTION STATUS FIRST
        If Not IsElectionActive() Then
            MessageBox.Show("ELECTION INACTIVE" & vbCrLf & vbCrLf &
                   "The camera cannot be started because" & vbCrLf &
                   "the election system is not currently active." & vbCrLf & vbCrLf &
                   "Please contact a school technician or" & vbCrLf &
                   "election administrator to enable voting.",
                   "System Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return  ' ✅ EXIT - camera never starts
        End If

        ' Original camera start logic (only runs if election is active)
        If cboCamera.SelectedIndex = -1 Then
            MessageBox.Show("Please select a camera.", "No Camera Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            StopCamera()

            Dim index As Integer = cboCamera.SelectedIndex
            _capture = New VideoCapture(index)

            If Not _capture.IsOpened() Then
                MessageBox.Show("Failed to open camera.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            _timer.Start()

            btnStartCamera.Enabled = False
            btnStopCamera.Enabled = True
            cboCamera.Enabled = False
            lblCameraStatus.Text = "Camera: Active - Point QR code at camera"
            lblCameraStatus.ForeColor = Color.Green
            UpdateStatus("Camera started - scanning for QR codes...", Color.Green)

        Catch ex As Exception
            MessageBox.Show("Error starting camera: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            StopCamera()
        End Try
    End Sub

    Private Sub _timer_Tick(sender As Object, e As EventArgs) Handles _timer.Tick
        If _capture Is Nothing OrElse Not _capture.IsOpened() Then Return

        Try
            Using mat As New Mat()
                _capture.Read(mat)
                If mat.Empty() Then Return

                Dim bitmap = mat.ToBitmap()

                If picQRScanner.InvokeRequired Then
                    picQRScanner.Invoke(Sub()
                                            If picQRScanner.Image IsNot Nothing Then picQRScanner.Image.Dispose()
                                            picQRScanner.Image = bitmap
                                        End Sub)
                Else
                    If picQRScanner.Image IsNot Nothing Then picQRScanner.Image.Dispose()
                    picQRScanner.Image = bitmap
                End If

                If _scanCooldown Then Return

                Dim result = _barcodeReader.Decode(bitmap)
                If result IsNot Nothing AndAlso Not String.IsNullOrEmpty(result.Text) Then
                    If result.Text <> _lastScannedCode Then
                        _lastScannedCode = result.Text
                        _scanCooldown = True
                        ProcessScannedQRCode(result.Text)

                        Dim cooldownTimer As New Timer With {.Interval = 2000}
                        AddHandler cooldownTimer.Tick, Sub()
                                                           _scanCooldown = False
                                                           _lastScannedCode = ""
                                                           cooldownTimer.Stop()
                                                           cooldownTimer.Dispose()
                                                       End Sub
                        cooldownTimer.Start()
                    End If
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("Frame processing error: " & ex.Message)
        End Try
    End Sub


    ' Safe helper to update image (disposes old AFTER assign)
    Private Sub UpdateStatus(message As String, color As Color)
        lblCameraStatus.Text = $"Status: {message}"
        lblCameraStatus.ForeColor = color
        Application.DoEvents()
    End Sub

    Private Sub ProcessScannedQRCode(qrCode As String)
        UpdateStatus("QR Code detected! Verifying...", Color.Orange)
        System.Media.SystemSounds.Beep.Play()
        Threading.Thread.Sleep(500)
        AuthenticateByInput(qrCode)
    End Sub

    Private Sub StopCamera()
        Try
            If _timer IsNot Nothing Then
                _timer.Stop()
            End If

            If _capture IsNot Nothing Then
                _capture.Release()
                _capture.Dispose()
                _capture = Nothing
            End If

            If picQRScanner.Image IsNot Nothing Then
                picQRScanner.Image.Dispose()
                picQRScanner.Image = Nothing
            End If

            btnStartCamera.Enabled = True
            btnStopCamera.Enabled = False
            cboCamera.Enabled = True
            lblCameraStatus.Text = "Camera: Stopped"
            lblCameraStatus.ForeColor = Color.Red
            UpdateStatus("Camera stopped.", Color.Red)

        Catch ex As Exception
            Debug.WriteLine("StopCamera error: " & ex.Message)
        End Try
    End Sub

    Private Sub AuthenticateByInput(input As String)
        Try
            If String.IsNullOrWhiteSpace(input) Then
                UpdateStatus("Invalid input", Color.Red)
                Return
            End If

            ' Normalize and remove control characters that scanners sometimes include
            Dim payload = input.Trim()
            payload = System.Text.RegularExpressions.Regex.Replace(payload, "\p{C}+", "")

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                ' If payload contains a delimiter expect:
                '  - LRN|Name|Year
                ' Try exact LRN+Name+Year first when provided
                If payload.Contains("|"c) Then
                    Dim parts = payload.Split("|"c)
                    If parts.Length >= 3 Then
                        Dim lrn = parts(0).Trim()
                        Dim name = parts(1).Trim()
                        Dim year = parts(2).Trim()

                        Using cmd As New MySqlCommand("SELECT student_id, Student_LRN, Student_Name, Year_Level, department, has_voted " &
                                                     "FROM students WHERE Student_LRN = @lrn AND Student_Name = @name AND Year_Level = @year LIMIT 1", conn)
                            cmd.Parameters.AddWithValue("@lrn", lrn)
                            cmd.Parameters.AddWithValue("@name", name)
                            cmd.Parameters.AddWithValue("@year", year)

                            Using reader = cmd.ExecuteReader()
                                If reader.Read() Then
                                    ProcessAuthentication(reader, "LRN/Name/Year")
                                    Return
                                End If
                            End Using
                        End Using

                        ' Not found — offer to create a new student record
                        Dim createMsg = $"No record found for:{vbCrLf}LRN: {lrn}{vbCrLf}Name: {name}{vbCrLf}Year: {year}" & vbCrLf & vbCrLf &
                                        "Create a new student record with these details?"
                        If MessageBox.Show(createMsg, "Student Not Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                            ' Insert a minimal student record. Department determined from Year_Level when possible.
                            Dim deptValue = DetermineDepartmentFromYear(year)

                            Using insertCmd As New MySqlCommand("INSERT INTO students (Student_LRN, Student_Name, Year_Level, department, has_voted) " &
                                                               "VALUES (@lrn, @name, @year, @dept, 0); SELECT LAST_INSERT_ID();", conn)
                                insertCmd.Parameters.AddWithValue("@lrn", lrn)
                                insertCmd.Parameters.AddWithValue("@name", name)
                                insertCmd.Parameters.AddWithValue("@year", year)
                                insertCmd.Parameters.AddWithValue("@dept", deptValue)
                                Dim newIdObj = insertCmd.ExecuteScalar()
                                Dim newId As Integer = If(newIdObj IsNot Nothing, Convert.ToInt32(newIdObj), 0)

                                If newId > 0 Then
                                    ' Load the newly created record and continue authentication flow
                                    Using loadCmd As New MySqlCommand("SELECT student_id, Student_LRN, Student_Name, Year_Level, department, has_voted FROM students WHERE student_id = @id LIMIT 1", conn)
                                        loadCmd.Parameters.AddWithValue("@id", newId)
                                        Using reader = loadCmd.ExecuteReader()
                                            If reader.Read() Then
                                                ProcessAuthentication(reader, "Created")
                                                Return
                                            End If
                                        End Using
                                    End Using
                                Else
                                    UpdateStatus("Failed to create student", Color.Red)
                                    MessageBox.Show("Failed to create student record. Please try again or check the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    Return
                                End If
                            End Using
                        Else
                            UpdateStatus("Record not found", Color.Red)
                            MessageBox.Show("Record not created. Please try again or register student in admin panel.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If
                    End If

                    UpdateStatus("Invalid QR/ID data", Color.Red)
                    MessageBox.Show("Record not found. Please try again.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' No delimiter: try LRN first (if it looks numeric) then name
                Dim cleaned = payload
                Dim looksLikeLRN = System.Text.RegularExpressions.Regex.IsMatch(cleaned, "^[0-9\-]+$")

                If looksLikeLRN Then
                    Using cmd As New MySqlCommand("SELECT student_id, Student_LRN, Student_Name, Year_Level, department, has_voted " &
                                                 "FROM students WHERE Student_LRN = @input LIMIT 1", conn)
                        cmd.Parameters.AddWithValue("@input", cleaned)
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                ProcessAuthentication(reader, "LRN")
                                Return
                            End If
                        End Using
                    End Using
                End If

                ' Try matching by Student_Name (exact). Consider loosening to LIKE if needed.
                Using cmdName As New MySqlCommand("SELECT student_id, Student_LRN, Student_Name, Year_Level, department, has_voted " &
                                                 "FROM students WHERE Student_Name = @input LIMIT 1", conn)
                    cmdName.Parameters.AddWithValue("@input", cleaned)
                    Using reader = cmdName.ExecuteReader()
                        If reader.Read() Then
                            ProcessAuthentication(reader, "Name")
                            Return
                        End If
                    End Using
                End Using

                ' Nothing matched
                UpdateStatus("Invalid QR/ID", Color.Red)
                MessageBox.Show("No student found with that LRN or name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Using
        Catch ex As Exception
            HandleError("Authentication", ex)
        End Try
    End Sub

    Private Sub ProcessAuthentication(reader As MySqlDataReader, authType As String)
        ' ✅ FIX: Check election status FIRST (before vote status)
        If Not IsElectionActive() Then
            UpdateStatus("Election not active", Color.Orange)

            ' Optional: Show student info for verification
            Dim name As String = ""
            Dim year As String = ""
            Dim lrn As String = ""

            If ColumnExists(reader, "Student_Name") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Student_Name")) Then
                name = reader.GetString(reader.GetOrdinal("Student_Name"))
            End If
            If ColumnExists(reader, "Year_Level") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Year_Level")) Then
                year = reader.GetString(reader.GetOrdinal("Year_Level"))
            End If
            If ColumnExists(reader, "Student_LRN") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Student_LRN")) Then
                lrn = reader.GetString(reader.GetOrdinal("Student_LRN"))
            End If

            MessageBox.Show($"Student Verified:{vbCrLf}" &
                           $"LRN: {lrn}{vbCrLf}" &
                           $"Name: {name}{vbCrLf}" &
                           $"Year: {year}{vbCrLf}{vbCrLf}" &
                           $"The election has not started yet.{vbCrLf}" &
                           $"Please try again when voting is open.",
                           "Election Inactive", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return  ' Stop - do NOT check vote status or open ballot
        End If

        ' Now check if already voted (only relevant if election is active)
        If reader.GetBoolean(reader.GetOrdinal("has_voted")) Then
            UpdateStatus("Already voted", Color.Red)
            MessageBox.Show("This student has already voted!", "Duplicate Vote",
                           MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Election is active + not voted → proceed to ballot
        Dim studentInfo = CreateStudentInfo(reader)
        OpenVotingBallot(studentInfo)
    End Sub

    ' Replace CreateStudentInfo to map new DB column names
    Private Function CreateStudentInfo(reader As MySqlDataReader) As StudentInfo
        Dim info As New StudentInfo()

        If ColumnExists(reader, "student_id") AndAlso Not reader.IsDBNull(reader.GetOrdinal("student_id")) Then
            info.StudentID = reader.GetInt32(reader.GetOrdinal("student_id"))
        Else
            info.StudentID = 0
        End If

        ' StudentLRN (renamed from student_number)
        If ColumnExists(reader, "Student_LRN") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Student_LRN")) Then
            info.StudentLRN = reader.GetString(reader.GetOrdinal("Student_LRN"))
        ElseIf ColumnExists(reader, "student_number") AndAlso Not reader.IsDBNull(reader.GetOrdinal("student_number")) Then
            ' fallback if older schema still present
            info.StudentLRN = reader.GetString(reader.GetOrdinal("student_number"))
        Else
            info.StudentLRN = String.Empty
        End If

        ' Student name
        If ColumnExists(reader, "Student_Name") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Student_Name")) Then
            info.FullName = reader.GetString(reader.GetOrdinal("Student_Name"))
        ElseIf ColumnExists(reader, "full_name") AndAlso Not reader.IsDBNull(reader.GetOrdinal("full_name")) Then
            info.FullName = reader.GetString(reader.GetOrdinal("full_name"))
        Else
            info.FullName = String.Empty
        End If

        ' Year level (renamed from grade_level)
        If ColumnExists(reader, "Year_Level") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Year_Level")) Then
            info.YearLevel = reader.GetString(reader.GetOrdinal("Year_Level"))
            info.GradeLevel = info.YearLevel
        ElseIf ColumnExists(reader, "grade_level") AndAlso Not reader.IsDBNull(reader.GetOrdinal("grade_level")) Then
            info.GradeLevel = reader.GetString(reader.GetOrdinal("grade_level"))
            info.YearLevel = info.GradeLevel
        Else
            info.GradeLevel = String.Empty
            info.YearLevel = String.Empty
        End If

        If ColumnExists(reader, "department") AndAlso Not reader.IsDBNull(reader.GetOrdinal("department")) Then
            info.Department = reader.GetString(reader.GetOrdinal("department"))
        Else
            info.Department = String.Empty
        End If

        info.HasVoted = If(ColumnExists(reader, "has_voted") AndAlso Not reader.IsDBNull(reader.GetOrdinal("has_voted")), reader.GetBoolean(reader.GetOrdinal("has_voted")), False)

        ' QRCode column removed from DB — keep empty for compatibility
        info.QRCode = String.Empty

        Return info
    End Function

    Private Sub OpenVotingBallot(studentInfo As StudentInfo)
        UpdateStatus("Authentication successful!", Color.Green)
        StopCamera()

        Dim frmBallot As New frmVotingBallot()
        frmBallot.LoadStudent(studentInfo)
        frmBallot.Show()
        Me.Hide()
    End Sub

    Private Sub frmQRScanner_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        txtStudentID.Clear()
        'txtVerificationCode.Clear()
        UpdateStatus("Choose your authentication method", Color.Gray)
        _lastScannedCode = ""
        _scanCooldown = False
    End Sub

    ' When going to admin dashboard (DON'T disable election)
    Private Sub btnAdminDash_Click(sender As Object, e As EventArgs) Handles btnAdminDash.Click
        _isActualExit = False  ' ✅ Explicitly "do not exit"
        Me.Close()
        frmAdminLogin.Show()
    End Sub

    ' When actually exiting via Exit button (DO disable election)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        _isActualExit = True  ' ✅ Explicitly "exit"
        SafeApplicationExit()
    End Sub

    ' FormClosing handler (Option D with safeguard)
    Private Sub frmQRScanner_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        StopCamera()

        ' ✅ CLEAN LOGIC:
        ' - _isActualExit = True → Disable (Exit button)
        ' - _isActualExit = False → Don't disable (Admin button)
        ' - _isActualExit = Nothing → Disable (Alt+F4 or X button - default state)

        Dim shouldDisable As Boolean = (_isActualExit IsNot Nothing AndAlso _isActualExit.Value) OrElse
                                       (_isActualExit Is Nothing) OrElse
                                       e.CloseReason = CloseReason.ApplicationExitCall OrElse
                                       e.CloseReason = CloseReason.WindowsShutDown

        If shouldDisable Then
            Try
                Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                    conn.Open()
                    Dim cmd As New MySqlCommand("UPDATE election_settings SET is_active = 0 WHERE election_id = 1", conn)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Debug.WriteLine("Failed to disable election on scanner close: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub ShowError(message As String, ctrl As Control)
        MessageBox.Show(message, "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ctrl.Focus()
    End Sub

    Private Sub HandleError(operation As String, ex As Exception)
        UpdateStatus("Database error", Color.Red)
        MessageBox.Show($"Error during {operation}:{vbCrLf}{ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub ClearIDFields()
        txtStudentID.Clear()
        'txtVerificationCode.Clear()
        txtStudentID.Focus()
    End Sub
    ' Add these helpers inside the frmQRScanner class (near other private helpers)

    Private Function ColumnExists(reader As MySqlDataReader, columnName As String) As Boolean
        Try
            reader.GetOrdinal(columnName)
            Return True
        Catch ex As IndexOutOfRangeException
            Return False
        End Try
    End Function

    ' Determine department value from Year_Level string.
    ' Maps Year_Level values to "High School" or "College"; otherwise returns "Unknown".
    Private Function DetermineDepartmentFromYear(year As String) As String
        If String.IsNullOrWhiteSpace(year) Then
            Return "Unknown"
        End If

        Dim normalized = year.Trim().ToUpperInvariant()

        ' Normalize common separators
        normalized = normalized.Replace("-", " ").Replace("_", " ").Trim()

        ' ===== 1) COLLEGE FIRST: explicit college patterns =====

        ' Common college year formats: "1ST YEAR", "2ND YEAR", "3RD YEAR", "4TH YEAR"
        If System.Text.RegularExpressions.Regex.IsMatch(normalized, "^\d+(ST|ND|RD|TH)?\s*YEAR$") Then
            Return "College"
        End If

        ' Degree codes / prefixes (BSCS, BSBA, BSIT, etc.)
        Dim collegeTokens As New HashSet(Of String) From {
            "BSCS", "BSBA"
        }

        If collegeTokens.Contains(normalized) Then
            Return "College"
        End If

        If normalized.StartsWith("BS") Then
            Return "College"
        End If

        ' Pure ordinal like "1ST", "2ND", "3RD", "4TH" can be ambiguous.
        ' If you want to treat 1–4 as college years when just the ordinal is given,
        ' uncomment the block below:
        '
        'If System.Text.RegularExpressions.Regex.IsMatch(normalized, "^\d+(ST|ND|RD|TH)$") Then
        '    Dim yearDigits = System.Text.RegularExpressions.Regex.Match(normalized, "\d+")
        '    If yearDigits.Success Then
        '        Dim val As Integer
        '        If Integer.TryParse(yearDigits.Value, val) AndAlso val >= 1 AndAlso val <= 4 Then
        '            Return "College"
        '        End If
        '    End If
        'End If

        ' ===== 2) HIGH SCHOOL: explicit HS patterns =====

        ' High School tokens (Grade 7–12 and common SHS tracks)
        Dim highSchoolTokens As New HashSet(Of String) From {
            "GRADE 7", "GRADE 8", "GRADE 9", "GRADE 10", "GRADE 11", "GRADE 12",
            "GRADE7", "GRADE8", "GRADE9", "GRADE10", "GRADE11", "GRADE12",
            "STEM", "ABM", "ICT", "HE"
        }

        If highSchoolTokens.Contains(normalized) Then
            Return "High School"
        End If

        ' Handle variants like "GRADE7", "GRADE-7"
        If normalized.StartsWith("GRADE") Then
            Dim digitsMatch = System.Text.RegularExpressions.Regex.Match(normalized, "\d+")
            If digitsMatch.Success Then
                Dim val As Integer
                If Integer.TryParse(digitsMatch.Value, val) AndAlso val >= 7 AndAlso val <= 12 Then
                    Return "High School"
                End If
            End If
        End If

        ' ===== 3) LAST-RESORT NUMERIC HEURISTIC (VERY CAREFUL) =====
        ' If the value is JUST a number (e.g., "7", "11", "12"), we can treat 7–12 as HS.
        ' This will NOT fire for "1ST YEAR", etc., because we already returned above.
        If System.Text.RegularExpressions.Regex.IsMatch(normalized, "^\d+$") Then
            Dim val As Integer
            If Integer.TryParse(normalized, val) AndAlso val >= 7 AndAlso val <= 12 Then
                Return "High School"
            End If
        End If

        Return "Unknown"
    End Function

    Private Sub btnViewStats_Click(sender As Object, e As EventArgs) Handles btnViewStats.Click
        Dim frmStats As New frmStudentStatistics()
        frmStats.ShowDialog()
    End Sub

    Private Sub btnStopCamera_Click(sender As Object, e As EventArgs) Handles btnStopCamera.Click
        StopCamera()
    End Sub
    Private Sub btnVerifyID_Click(sender As Object, e As EventArgs) Handles btnVerifyID.Click

        If Not IsElectionActive() Then
            MessageBox.Show("ELECTION INACTIVE" & vbCrLf & vbCrLf &
                   "The manual LRN verification can't be used because" & vbCrLf &
                   "the election system is not currently active." & vbCrLf & vbCrLf &
                   "Please contact a school technician or" & vbCrLf &
                   "election administrator to enable voting.",
                   "System Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return  ' ✅ EXIT - cannot use this button
        End If

        If String.IsNullOrWhiteSpace(txtStudentID.Text) Then

            ShowError("Please enter your Student LRN.", txtStudentID)
            Return
        End If

        UpdateStatus("Verifying student LRN...", Color.Orange)

        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT student_id, Student_LRN, Student_Name, Year_Level, department, has_voted " &
                        "FROM students WHERE Student_LRN = @studentlrn LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@studentlrn", txtStudentID.Text.Trim())
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' ✅ FIX: Check election status FIRST (consistent with ProcessAuthentication)
                            If Not IsElectionActive() Then
                                UpdateStatus("Election not active - Info verified", Color.Orange)

                                ' Show student info for verification
                                Dim name As String = ""
                                Dim year As String = ""
                                Dim lrn As String = ""

                                If ColumnExists(reader, "Student_Name") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Student_Name")) Then
                                    name = reader.GetString(reader.GetOrdinal("Student_Name"))
                                    lblStudentName.Text = name
                                End If
                                If ColumnExists(reader, "Year_Level") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Year_Level")) Then
                                    year = reader.GetString(reader.GetOrdinal("Year_Level"))
                                    lblStudentGrade.Text = year
                                End If
                                If ColumnExists(reader, "Student_LRN") AndAlso Not reader.IsDBNull(reader.GetOrdinal("Student_LRN")) Then
                                    lrn = reader.GetString(reader.GetOrdinal("Student_LRN"))
                                    lblStudentIDVerify.Text = lrn
                                End If

                                MessageBox.Show($"Student Verified:{vbCrLf}" &
                                              $"LRN: {lrn}{vbCrLf}" &
                                              $"Name: {name}{vbCrLf}" &
                                              $"Year: {year}{vbCrLf}{vbCrLf}" &
                                              $"The election has not started yet.{vbCrLf}" &
                                              $"Please try again when voting is open.",
                                              "Election Inactive", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                ClearIDFields()
                                Return  ' Stop here - no ballot
                            End If

                            ' NOW check if already voted (only relevant when election is active)
                            If reader.GetBoolean(reader.GetOrdinal("has_voted")) Then
                                UpdateStatus("Already voted", Color.Red)
                                MessageBox.Show("This student has already voted!", "Duplicate Vote",
                                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                ClearIDFields()
                                Return
                            End If

                            ' Election active + not voted → proceed to ballot
                            Dim studentInfo = CreateStudentInfo(reader)
                            OpenVotingBallot(studentInfo)
                        Else
                            UpdateStatus("Student not found", Color.Red)
                            MessageBox.Show("Student LRN not found.", "Not Found",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error)
                            ClearIDFields()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            HandleError("Student ID authentication", ex)
        End Try
    End Sub
End Class