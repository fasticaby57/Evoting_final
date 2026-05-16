Imports MySql.Data.MySqlClient
Imports System.IO
Imports iText.Kernel.Pdf
Imports iText.Layout
Imports iText.Layout.Element
Imports iText.Layout.Properties
Imports iText.Kernel.Font
Imports iText.IO.Font.Constants

Public Class frmAdminDashboard
    Private _currentAdmin As String
    Private WithEvents statsControl As New VoterStatisticsControl()
    Private _electionActive As Boolean = False

    Public Sub LoadAdminInfo(username As String)
        _currentAdmin = username
        lblAdminName.Text = $"[Admin: {GetAdminFullName(username)}]"
        LoadElectionStatus()
        LoadDashboardStats()
    End Sub

    Private Sub frmAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configure and add statistics control first, then refresh stats
        statsControl.Dock = DockStyle.Fill
        statsControl.AutoRefresh = True
        statsControl.RefreshInterval = 30000
        pnlStatsContainer.Controls.Add(statsControl)
        EnsureElectionSettingsExist()
        LoadElectionStatus()

        InitializeAdminActionsCombo()


    End Sub

    Private Sub LoadElectionStatus()
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT is_active, start_date, end_date " &
                            "FROM election_settings WHERE election_id = 1 LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' ✅ SIMPLIFIED: Only check is_active flag (ignore dates for logic)
                            _electionActive = Convert.ToBoolean(reader("is_active"))

                            Dim startDate As DateTime? = If(reader.IsDBNull(reader.GetOrdinal("start_date")), CType(Nothing, DateTime?), Convert.ToDateTime(reader("start_date")))
                            Dim endDate As DateTime? = If(reader.IsDBNull(reader.GetOrdinal("end_date")), CType(Nothing, DateTime?), Convert.ToDateTime(reader("end_date")))

                            ' Dates are just for display
                            UpdateElectionUI(
                                If(startDate.HasValue, startDate.Value, DateTime.MinValue),
                                If(endDate.HasValue, endDate.Value, DateTime.MinValue)
                            )
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading election status: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub EnsureElectionSettingsExist()
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Dim checkCmd As New MySqlCommand("SELECT COUNT(*) FROM election_settings WHERE election_id = 1", conn)
                If Convert.ToInt32(checkCmd.ExecuteScalar()) = 0 Then
                    ' Insert sensible defaults including non-null start/end dates
                    Dim insertCmd As New MySqlCommand(
                    "INSERT INTO election_settings (election_id, is_active, election_name, start_date, end_date) " &
                    "VALUES (1, FALSE, 'Main Election', NOW(), NOW())", conn)
                    insertCmd.ExecuteNonQuery()
                    MessageBox.Show("Default election settings created.", "Info")
                End If
            End Using
        Catch
            ' Silent – don't crash app if DB issue
        End Try
    End Sub
    Private Sub UpdateElectionUI(startDate As DateTime, endDate As DateTime)
        If _electionActive Then
            lblElectionStatus.Text = "Status: ● ACTIVE"
            lblElectionStatus.ForeColor = Color.Green
            btnToggleElection.Text = "STOP ELECTION"
            btnToggleElection.BackColor = Color.Red
            btnToggleElection.BackgroundImage = My.Resources.stop_election
        Else
            lblElectionStatus.Text = "Status: ○ INACTIVE"
            lblElectionStatus.ForeColor = Color.Gray
            btnToggleElection.Text = "START ELECTION"
            btnToggleElection.BackColor = Color.Green
            btnToggleElection.BackgroundImage = My.Resources.start_election
        End If

        Dim startText = If(startDate = DateTime.MinValue, "Not set", startDate.ToString("MMM dd, yyyy HH:mm"))
        Dim endText = If(endDate = DateTime.MinValue, "Not set", endDate.ToString("MMM dd, yyyy HH:mm"))
        lblElectionDates.Text = $"Start: {startText} | End: {endText}"
    End Sub

    Private Sub LoadDashboardStats()
        statsControl.RefreshStatistics()
    End Sub

    Private Function GetAdminFullName(username As String) As String
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT full_name FROM admin_users WHERE username = @username"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    conn.Open()
                    Dim result = cmd.ExecuteScalar()
                    Return If(result IsNot Nothing, result.ToString(), username)
                End Using
            End Using
        Catch
            Return username
        End Try
    End Function

    ' Button: Manage Candidates & Positions
    Private Sub btnManageCandidates_Click(sender As Object, e As EventArgs) Handles btnManageCandidates.Click
        Dim frm As New frmCandidateManagement()
        frm.ShowDialog()
        statsControl.RefreshStatistics()
        LogActivity("Opened Candidate Management")
    End Sub

    ' Button: Election Monitor
    Private Sub btnElectionMonitor_Click(sender As Object, e As EventArgs) Handles btnElectionMonitor.Click
        Dim frm As New frmElectionMonitor()
        frm.ShowDialog()
        LogActivity("Opened Election Monitor")
    End Sub

    Private Sub btnToggleElection_Click(sender As Object, e As EventArgs) Handles btnToggleElection.Click
        Dim isCurrentlyActive = GetCurrentElectionStatus()

        ' Simple confirmation (no date validation)
        Dim message = If(isCurrentlyActive,
            "Are you sure you want to STOP the election? All voting will be disabled.",
            "Are you sure you want to START the election? Voting will now be allowed.")

        If MessageBox.Show(message, "Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                Dim query = "UPDATE election_settings SET is_active = @active WHERE election_id = 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@active", Not isCurrentlyActive)
                    Dim rowsAffected = cmd.ExecuteNonQuery()

                    If rowsAffected = 0 Then
                        MessageBox.Show("No election record found in the database." & vbCrLf &
                    "A default record has been created automatically.", "Info",
                  MessageBoxButtons.OK, MessageBoxIcon.Information)
                        EnsureElectionSettingsExist()
                        LoadElectionStatus()
                        Return
                    End If
                End Using
            End Using

            ' Reload fresh status
            LoadElectionStatus()

            Dim successVerb = If(isCurrentlyActive, "stopped", "started")
            MessageBox.Show($"Election {successVerb} successfully!", "Success",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)

            LogActivity($"Election {successVerb} by {_currentAdmin}")

        Catch ex As Exception
            Dim actionVerb = If(isCurrentlyActive, "stop", "start")
            MessageBox.Show($"Failed to {actionVerb} election: {ex.Message}", "Error",
              MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetCurrentElectionStatus() As Boolean
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Dim cmd As New MySqlCommand("SELECT is_active FROM election_settings WHERE election_id = 1", conn)
                Dim result = cmd.ExecuteScalar()
                Return If(result IsNot Nothing, Convert.ToBoolean(result), False)
            End Using
        Catch
            Return False  ' default safe state
        End Try
    End Function

    ' Button: Export Results
    Private Sub btnExportResults_Click(sender As Object, e As EventArgs) Handles btnExportResults.Click
        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Documents (*.pdf)|*.pdf"
            saveDialog.Title = "Save Election Results"
            saveDialog.FileName = $"Election_Results_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Cursor.Current = Cursors.WaitCursor
                ExportResultsToPdf(saveDialog.FileName)
                Cursor.Current = Cursors.Default

                MessageBox.Show("Results exported to PDF successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LogActivity("Exported election results to PDF")

                ' Open the PDF automatically
                If MessageBox.Show("Do you want to open the exported file now?", "Open File",
                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(saveDialog.FileName) With {.UseShellExecute = True})
                End If
            End If
        Catch ex As Exception
            ' Dig into the inner exception to find the REAL iText7 error
            Dim realError As String = ex.Message
            If ex.InnerException IsNot Nothing Then
                realError &= vbCrLf & "Details: " & ex.InnerException.Message
            End If

            Throw New Exception(realError)
        End Try
    End Sub

    Private Sub ExportResultsToPdf(filePath As String)
        Try
            ' 1. Initialize PDF writer and document
            Dim writer As New PdfWriter(filePath)
            Dim pdf As New PdfDocument(writer)
            Dim document As New Document(pdf)

            ' 2. Fail-safe built-in iText Courier Font mapping
            Dim boldFont = PdfFontFactory.CreateFont(StandardFonts.COURIER_BOLD)
            Dim regularFont = PdfFontFactory.CreateFont(StandardFonts.COURIER)

            ' 3. Add Header
            Dim header As New Paragraph("MACSAT STUDENT COUNCIL ELECTION RESULTS")
            header.SetFont(boldFont)
            header.SetFontSize(16)
            header.SetTextAlignment(TextAlignment.CENTER)
            document.Add(header)

            ' Add Date generated
            Dim subHeader As New Paragraph($"Generated: {DateTime.Now:MMMM dd, yyyy - hh:mm tt}")
            subHeader.SetFont(regularFont)
            subHeader.SetFontSize(10)
            subHeader.SetTextAlignment(TextAlignment.CENTER)
            subHeader.SetMarginBottom(20)
            document.Add(subHeader)

            ' 4. Query the Database
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                Dim query = "SELECT p.position_name, p.department, c.candidate_name, c.party_list, " &
                       "COUNT(v.vote_id) as vote_count " &
                       "FROM positions p " &
                       "INNER JOIN candidates c ON p.position_id = c.position_id " &
                       "LEFT JOIN votes v ON c.candidate_id = v.candidate_id " &
                       "GROUP BY p.position_id, p.position_name, p.department, c.candidate_id, c.candidate_name, c.party_list " &
                       "ORDER BY p.department, p.display_order, vote_count DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        Dim currentPosition As String = ""
                        Dim table As Table = Nothing

                        While reader.Read()
                            Dim posName = reader.GetString(0)
                            Dim dept = reader.GetString(1)
                            Dim candName = reader.GetString(2)
                            Dim party = If(reader.IsDBNull(3), "Independent", reader.GetString(3))
                            Dim votes = reader.GetInt32(4)

                            ' New position block - Create a new table
                            If posName & dept <> currentPosition Then
                                ' Add the completed table to the document if one exists
                                If table IsNot Nothing Then
                                    document.Add(table)
                                    document.Add(New Paragraph("" & vbCrLf)) ' Spacer
                                    table.Flush()
                                End If

                                currentPosition = posName & dept

                                ' Add the Position Title
                                Dim posTitle As New Paragraph($"{posName} ({dept})")
                                posTitle.SetFont(boldFont)
                                posTitle.SetFontSize(12)
                                posTitle.SetFontColor(iText.Kernel.Colors.ColorConstants.DARK_GRAY)
                                document.Add(posTitle)

                                ' Initialize a new Table with 3 columns (Candidate, Party, Votes)
                                table = New Table(UnitValue.CreatePercentArray({50, 30, 20})).UseAllAvailableWidth()

                                ' Add Table Headers
                                table.AddHeaderCell(New Cell().Add(New Paragraph("Candidate Name").SetFont(boldFont)).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY))
                                table.AddHeaderCell(New Cell().Add(New Paragraph("Party List").SetFont(boldFont)).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY))
                                table.AddHeaderCell(New Cell().Add(New Paragraph("Votes").SetFont(boldFont)).SetTextAlignment(TextAlignment.CENTER).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY))
                            End If

                            ' Add the candidate row to the table
                            table.AddCell(New Cell().Add(New Paragraph(candName).SetFont(regularFont)))
                            table.AddCell(New Cell().Add(New Paragraph(party).SetFont(regularFont)))
                            table.AddCell(New Cell().Add(New Paragraph(votes.ToString()).SetFont(regularFont)).SetTextAlignment(TextAlignment.CENTER))
                        End While

                        ' Add the very last table left in memory
                        If table IsNot Nothing Then
                            document.Add(table)
                        End If

                    End Using
                End Using
            End Using

            ' 5. Close Document
            document.Close()

        Catch ex As Exception
            Dim realError As String = ex.Message
            If ex.InnerException IsNot Nothing Then
                realError &= vbCrLf & "Details: " & ex.InnerException.Message
            End If
            Throw New Exception(realError)
        End Try
    End Sub

    Private Sub LogActivity(activity As String)
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "INSERT INTO admin_activity_log (username, activity, activity_timestamp, ip_address) " &
                           "VALUES (@username, @activity, NOW(), 'localhost')"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", _currentAdmin)
                    cmd.Parameters.AddWithValue("@activity", activity)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
            ' Silent fail
        End Try
    End Sub

    Private Sub frmAdminDashboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        statsControl.AutoRefresh = False
    End Sub

    Private Sub InitializeAdminActionsCombo()

        Dim items = New String() {
            "Select action...",
            "Open QR Scanner",
            "Change Account Details",
            "Logout",
            "Exit"
        }

        Dim combo As ComboBox
        If Me.Controls.ContainsKey("cboAdminActions") Then
            combo = cboAdminActions
        Else
            combo = New ComboBox() With {
                .Name = "cboAdminActions",
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Width = 220,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Location = New Point(Me.ClientSize.Width - 230, 12)
            }
            Me.Controls.Add(combo)
            combo.BringToFront()
        End If

        RemoveHandler combo.SelectedIndexChanged, AddressOf cboAdminActions_SelectedIndexChanged
        combo.Items.Clear()
        combo.Items.AddRange(items)
        combo.SelectedIndex = 0
        AddHandler combo.SelectedIndexChanged, AddressOf cboAdminActions_SelectedIndexChanged
    End Sub

    Private Sub cboAdminActions_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim combo = TryCast(sender, ComboBox)
        If combo Is Nothing Then Return

        Dim choice = If(combo.SelectedItem, "").ToString()
        Select Case choice
            Case "Open QR Scanner"
                LogActivity("Opened QR Scanner from admin actions")
                Dim frm As New frmQRScanner()
                frm.Show()
                Me.Close()

            Case "Change Account Details"
                Dim frm As New frmChangePassword()
                frm.LoadCurrentUser(_currentAdmin)
                frm.ShowDialog()

            Case "Logout"
                If MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                    LogActivity("Logged Out")
                    statsControl.AutoRefresh = False

                    Dim frmLogin As New frmAdminLogin()
                    frmLogin.Show()
                    Close()
                End If

            Case "Exit"
                SafeApplicationExit()  ' ✅ Uses centralized exit

            Case Else
                ' Do nothing for "Select action..."
        End Select

        ' Reset selection so the admin can reuse the menu
        combo.SelectedIndex = 0
    End Sub

End Class