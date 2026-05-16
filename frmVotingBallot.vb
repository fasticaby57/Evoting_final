Imports System.IO
Imports MySql.Data.MySqlClient

Public Class frmVotingBallot
    Private _currentStudent As StudentInfo
    Private _pendingStudent As StudentInfo
    Private _positions As New List(Of PositionInfo)
    Private _radioGroups As New Dictionary(Of Integer, List(Of RadioButton))
    Private _checkboxGroups As New Dictionary(Of Integer, List(Of CheckBox)) ' New dictionary for CheckBoxes
    Private lblProgress As Label ' Add this to your form (Designer or in Load event)

    Public Sub LoadStudent(studentInfo As StudentInfo)
        _pendingStudent = studentInfo
    End Sub

    Private Sub frmVotingBallot_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If _pendingStudent IsNot Nothing Then
            _currentStudent = _pendingStudent
            lblVoterName.Text = "Voter: " & _pendingStudent.FullName
            lblGradeLevel.Text = "Grade/Year: " & _pendingStudent.YearLevel
            lblStudentID.Text = "Student LRN: " & _pendingStudent.StudentLRN
            LoadCandidates()
        End If
    End Sub

    Private Sub LoadCandidates()
        Try
            pnlBallotContainer.Controls.Clear()
            _positions.Clear()
            _radioGroups.Clear()
            _checkboxGroups.Clear()

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                Dim posQuery = "SELECT position_id, position_name, display_order, department, max_votes, is_optional " &
                               "FROM positions WHERE department = @department ORDER BY display_order"

                Using cmd As New MySqlCommand(posQuery, conn)
                    cmd.Parameters.AddWithValue("@department", _currentStudent.Department)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            _positions.Add(New PositionInfo With {
                                .PositionID = reader.GetInt32("position_id"),
                                .PositionName = reader.GetString("position_name"),
                                .DisplayOrder = reader.GetInt32("display_order"),
                                .Department = reader.GetString("department"),
                                .MaxVotes = reader.GetInt32("max_votes"),
                                .IsOptional = reader.GetBoolean("is_optional")
                        })
                        End While
                    End Using
                End Using

                For Each position In _positions
                    Dim candQuery = "SELECT c.candidate_id, c.candidate_name, c.party_list, c.grade_level, " &
                                   "c.motto, c.honors, c.photo_blob " &
                                   "FROM candidates c " &
                                   "INNER JOIN positions p ON c.position_id = p.position_id " &
                                   "WHERE c.position_id = @positionid AND p.department = @dept " &
                                   "ORDER BY c.candidate_name"

                    Using cmd As New MySqlCommand(candQuery, conn)
                        cmd.Parameters.AddWithValue("@positionid", position.PositionID)
                        cmd.Parameters.AddWithValue("@dept", _currentStudent.Department)

                        Using reader = cmd.ExecuteReader()
                            While reader.Read()
                                position.Candidates.Add(New CandidateInfo With {
                                    .CandidateID = reader.GetInt32(0),
                                    .PositionID = position.PositionID,
                                    .CandidateName = reader.GetString(1),
                                    .PartyList = If(reader.IsDBNull(2), "", reader.GetString(2)),
                                    .GradeLevel = If(reader.IsDBNull(3), "", reader.GetString(3)),
                                    .Motto = If(reader.IsDBNull(4), "", reader.GetString(4)),
                                    .Honors = If(reader.IsDBNull(5), "", reader.GetString(5)),
                                    .PhotoBlob = If(reader.IsDBNull(6), Nothing, CType(reader(6), Byte()))
                                })
                            End While
                        End Using
                    End Using
                Next
            End Using

            BuildBallotUI()
        Catch ex As Exception
            MessageBox.Show("Error loading candidates: " & ex.Message & vbCrLf & vbCrLf & ex.StackTrace,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub BuildBallotUI()
        pnlBallotContainer.Controls.Clear()
        _radioGroups.Clear()
        _checkboxGroups.Clear()

        Dim currentY As Integer = 10

        For Each position In _positions
            '  Dynamic header with voting instructions
            Dim headerText As String = position.PositionName.ToUpper()
            If position.MaxVotes > 1 Then
                headerText &= $" (SELECT UP TO {position.MaxVotes} CANDIDATE/S)"
            ElseIf position.IsOptional Then
                headerText &= " (OPTIONAL)"
            Else
                headerText &= " (SELECT 1)"
            End If

            Dim lblPosition As New Label With {
                .Text = headerText,
                .Font = New Font("Roboto", 16, FontStyle.Bold),
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Width = pnlBallotContainer.Width - 80,
                .Height = 40,
                .Location = New Point(10, currentY),
                .ForeColor = If(position.IsOptional, Color.DarkOrange, Color.Green),
                .BackColor = Color.White,
                .Name = "lblPos_" & position.PositionID
            }
            pnlBallotContainer.Controls.Add(lblPosition)

            ' Status indicator
            Dim lblCheck As New Label With {
                .Text = "✓",
                .Font = New Font("Arial", 24, FontStyle.Bold),
                .ForeColor = Color.Green,
                .Size = New Size(40, 40),
                .Location = New Point(pnlBallotContainer.Width - 60, currentY),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Visible = False,
                .Name = "chk_" & position.PositionID
            }
            pnlBallotContainer.Controls.Add(lblCheck)

            ' Centering wrapper
            Dim centerPanel As New Panel With {
                .AutoSize = False,
                .Location = New Point(0, lblPosition.Bottom + 5),
                .Width = pnlBallotContainer.Width,
                .BackColor = Color.Transparent
            }
            pnlBallotContainer.Controls.Add(centerPanel)

            ' Flow for cards
            Dim flowCandidates As New FlowLayoutPanel With {
                .AutoSize = True,
                .FlowDirection = FlowDirection.LeftToRight,
                .Padding = New Padding(20, 10, 20, 10),
                .AutoScroll = False
            }

            ' ✅ FIXED: Separate lists for RadioButtons and CheckBoxes
            Dim radioList As New List(Of RadioButton)
            Dim checkboxList As New List(Of CheckBox)

            For Each candidate In position.Candidates
                ' ✅ FIXED: Dynamic card height based on content
                Dim baseHeight As Integer = 390
                Dim hasM = Not String.IsNullOrEmpty(candidate.Motto)
                Dim hasH = Not String.IsNullOrEmpty(candidate.Honors)
                Dim cardHeight = baseHeight + If(hasM, 35, 0) + If(hasH, 25, 0)

                Dim card As New Panel With {
                    .Width = 260,
                    .Height = cardHeight,
                    .BorderStyle = BorderStyle.FixedSingle,
                    .BackColor = Color.White,
                    .Margin = New Padding(15),
                    .Cursor = Cursors.Hand
                }

                ' Photo
                Dim pic As New PictureBox With {
                    .Size = New Size(200, 240),
                    .Location = New Point(30, 10),
                    .SizeMode = PictureBoxSizeMode.Zoom,
                    .BorderStyle = BorderStyle.FixedSingle
                }

                If candidate.PhotoBlob IsNot Nothing AndAlso candidate.PhotoBlob.Length > 0 Then
                    Try
                        Using ms As New MemoryStream(candidate.PhotoBlob)
                            pic.Image = Image.FromStream(ms)
                        End Using
                    Catch
                        pic.BackColor = Color.LightGray
                    End Try
                Else
                    pic.BackColor = Color.LightGray
                End If
                card.Controls.Add(pic)

                Dim currentControlY As Integer = 260

                ' Name
                Dim lblName As New Label With {
                    .Text = candidate.CandidateName,
                    .Font = New Font("Arial", 12, FontStyle.Bold),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Size = New Size(240, 30),
                    .Location = New Point(10, currentControlY),
                    .ForeColor = Color.Black
                }
                card.Controls.Add(lblName)
                currentControlY += 32

                ' Party & Year
                Dim lblDetails As New Label With {
                    .Text = $"Party: {candidate.PartyList}{vbCrLf}Year: {candidate.GradeLevel}",
                    .Font = New Font("Arial", 9),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Size = New Size(240, 35),
                    .Location = New Point(10, currentControlY)
                }
                card.Controls.Add(lblDetails)
                currentControlY += 37

                ' Motto
                If Not String.IsNullOrEmpty(candidate.Motto) Then
                    Dim lblMotto As New Label With {
                        .Text = $"""{candidate.Motto}""",
                        .Font = New Font("Arial", 8, FontStyle.Italic),
                        .TextAlign = ContentAlignment.MiddleCenter,
                        .ForeColor = Color.DarkBlue,
                        .Size = New Size(240, 30),
                        .Location = New Point(10, currentControlY),
                        .AutoEllipsis = True
                    }
                    card.Controls.Add(lblMotto)
                    currentControlY += 32
                End If

                ' Honors link
                If Not String.IsNullOrEmpty(candidate.Honors) Then
                    Dim lnkHonors As New LinkLabel With {
                        .Text = "View Honors →",
                        .Font = New Font("Arial", 8, FontStyle.Underline),
                        .TextAlign = ContentAlignment.MiddleCenter,
                        .Size = New Size(240, 20),
                        .Location = New Point(10, currentControlY),
                        .LinkColor = Color.DarkGoldenrod
                    }
                    AddHandler lnkHonors.LinkClicked, Sub() ShowHonorsDialog(candidate.CandidateName, candidate.Honors)
                    card.Controls.Add(lnkHonors)
                    currentControlY += 22
                End If

                ' ✅ FIXED: Actually create CheckBox OR RadioButton based on MaxVotes
                If position.MaxVotes > 1 Then
                    ' === CHECKBOX for multiple votes ===
                    Dim chk As New CheckBox With {
                        .Text = "Vote",
                        .Font = New Font("Arial", 10, FontStyle.Bold),
                        .AutoSize = False,
                        .Size = New Size(220, 30),
                        .Location = New Point(20, currentControlY),
                        .TextAlign = ContentAlignment.MiddleLeft,
                        .Tag = candidate
                    }

                    ' Capture position reference for closure
                    Dim currentPosition = position
                    Dim currentCheckList = checkboxList

                    AddHandler chk.CheckedChanged, Sub(s, args)
                                                       If chk.Checked Then
                                                           ' ✅ FIXED
                                                           Dim selectedCount = currentCheckList.Where(Function(c) c.Checked).Count()
                                                           If selectedCount > currentPosition.MaxVotes Then
                                                               chk.Checked = False
                                                               MessageBox.Show($"You can only select up to {currentPosition.MaxVotes} candidates for {currentPosition.PositionName}.",
                                      "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                                           Else
                                                               lblCheck.Visible = True
                                                               UpdateProgressIndicator()
                                                           End If
                                                       Else
                                                           ' ✅ FIXED
                                                           Dim selectedCount = currentCheckList.Where(Function(c) c.Checked).Count()
                                                           If selectedCount = 0 Then lblCheck.Visible = False
                                                           UpdateProgressIndicator()
                                                       End If
                                                   End Sub

                    card.Controls.Add(chk)
                    checkboxList.Add(chk)

                Else
                    ' === RADIOBUTTON for single vote ===
                    Dim rad As New RadioButton With {
                        .Text = "Vote",
                        .Font = New Font("Arial", 10, FontStyle.Bold),
                        .AutoSize = False,
                        .Size = New Size(220, 30),
                        .Location = New Point(20, currentControlY),
                        .TextAlign = ContentAlignment.MiddleLeft,
                        .Tag = candidate
                    }

                    ' ✅ CRITICAL FIX: Manual mutual exclusivity
                    Dim currentPosition = position
                    Dim currentRadioList = radioList

                    AddHandler rad.CheckedChanged, Sub(s, args)
                                                       If rad.Checked Then
                                                           ' ✅ Uncheck all other radio buttons for this position
                                                           For Each otherRad In currentRadioList
                                                               If otherRad IsNot rad Then
                                                                   otherRad.Checked = False
                                                               End If
                                                           Next

                                                           lblCheck.Visible = True
                                                           UpdateProgressIndicator()
                                                       End If
                                                   End Sub

                    card.Controls.Add(rad)
                    radioList.Add(rad)
                End If

                ' Hover effects
                AddHandler card.MouseEnter, Sub() card.BackColor = Color.LightBlue
                AddHandler card.MouseLeave, Sub() card.BackColor = Color.White

                flowCandidates.Controls.Add(card)
            Next

            centerPanel.Controls.Add(flowCandidates)
            flowCandidates.PerformLayout()
            centerPanel.Height = flowCandidates.Height + 20
            currentY = centerPanel.Bottom + 20

            ' ✅ FIXED: Store controls in correct dictionaries
            If radioList.Count > 0 Then
                _radioGroups.Add(position.PositionID, radioList)
            End If

            If checkboxList.Count > 0 Then
                _checkboxGroups.Add(position.PositionID, checkboxList)
            End If
        Next

        pnlBallotContainer.AutoScroll = True
        pnlBallotContainer.PerformLayout()
        UpdateProgressIndicator()

        ' Safe to call BeginInvoke now — form is fully shown, handle exists
        Me.BeginInvoke(Sub()
                           pnlBallotContainer.AutoScrollPosition = New Point(0, 0)
                           If _positions.Count > 0 Then
                               Dim firstLabel = pnlBallotContainer.Controls.Find(
                                   "lblPos_" & _positions(0).PositionID, False).FirstOrDefault()
                               If firstLabel IsNot Nothing Then
                                   pnlBallotContainer.ScrollControlIntoView(firstLabel)
                               End If
                           End If
                       End Sub)
    End Sub

    ' ✅ ENHANCED: Honors popup dialog with better formatting
    Private Sub ShowHonorsDialog(candidateName As String, honors As String)
        Dim frmHonors As New Form With {
            .Text = $"{candidateName} - Honors & Achievements",
            .Size = New Size(550, 450),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False,
            .MinimizeBox = False,
            .BackColor = Color.White
        }

        ' Header panel
        Dim pnlHeader As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 60,
            .BackColor = Color.DarkGoldenrod
        }

        Dim lblHeader As New Label With {
            .Text = "🏆 HONORS & ACHIEVEMENTS",
            .Font = New Font("Arial", 14, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(15, 15),
            .AutoSize = True
        }

        Dim lblCandName As New Label With {
            .Text = candidateName,
            .Font = New Font("Arial", 10),
            .ForeColor = Color.White,
            .Location = New Point(15, 38),
            .AutoSize = True
        }

        pnlHeader.Controls.AddRange({lblHeader, lblCandName})

        ' Honors text box
        Dim txtHonors As New TextBox With {
            .Multiline = True,
            .ReadOnly = True,
            .ScrollBars = ScrollBars.Vertical,
            .Dock = DockStyle.Fill,
            .Font = New Font("Arial", 10),
            .Text = honors,
            .Padding = New Padding(15),
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None
        }

        ' Close button
        Dim btnClose As New Button With {
            .Text = "Close",
            .Dock = DockStyle.Bottom,
            .Height = 45,
            .Font = New Font("Arial", 10, FontStyle.Bold),
            .BackColor = Color.DarkGoldenrod,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .DialogResult = DialogResult.OK
        }
        btnClose.FlatAppearance.BorderSize = 0

        frmHonors.Controls.AddRange({pnlHeader, txtHonors, btnClose})
        frmHonors.ShowDialog()
    End Sub

    Private Sub UpdateProgressIndicator()
        If lblProgress Is Nothing Then Return

        Dim totalRequiredPositions = _positions.Where(Function(p) Not p.IsOptional).Count()  ' ✅ FIXED
        Dim selectedCount As Integer = 0

        ' ✅ FIXED: Count BOTH RadioButtons AND CheckBoxes
        For Each position In _positions
            If position.IsOptional Then Continue For ' Skip optional in count

            Dim hasSelection As Boolean = False

            If _radioGroups.ContainsKey(position.PositionID) Then
                hasSelection = _radioGroups(position.PositionID).Any(Function(r) r.Checked)
            End If

            If Not hasSelection AndAlso _checkboxGroups.ContainsKey(position.PositionID) Then
                hasSelection = _checkboxGroups(position.PositionID).Any(Function(c) c.Checked)
            End If

            If hasSelection Then selectedCount += 1
        Next

        lblProgress.Text = $"Selections: {selectedCount} of {totalRequiredPositions}"

        If selectedCount = totalRequiredPositions Then
            lblProgress.ForeColor = Color.Green
            lblProgress.Text &= " ✓ Complete"
        ElseIf selectedCount > 0 Then
            lblProgress.ForeColor = Color.DarkOrange
        Else
            lblProgress.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnReviewVotes_Click(sender As Object, e As EventArgs) Handles btnReviewVotes.Click
        If Not ValidateAllPositionsSelected() Then
            ' ✅ FIXED: Find first incomplete position (check both dictionaries)
            Dim firstIncomplete As PositionInfo = Nothing

            For Each position In _positions
                If position.IsOptional Then Continue For

                Dim hasSelection As Boolean = False

                ' Check RadioButtons
                If _radioGroups.ContainsKey(position.PositionID) Then
                    hasSelection = _radioGroups(position.PositionID).Any(Function(r) r.Checked)
                End If

                ' Check CheckBoxes
                If Not hasSelection AndAlso _checkboxGroups.ContainsKey(position.PositionID) Then
                    hasSelection = _checkboxGroups(position.PositionID).Any(Function(c) c.Checked)
                End If

                If Not hasSelection Then
                    firstIncomplete = position
                    Exit For
                End If
            Next

            If firstIncomplete IsNot Nothing Then
                Dim positionLabel = pnlBallotContainer.Controls.Find("lblPos_" & firstIncomplete.PositionID, False).FirstOrDefault()
                If positionLabel IsNot Nothing Then
                    pnlBallotContainer.ScrollControlIntoView(positionLabel)
                End If
            End If

            MessageBox.Show("Please select a candidate for ALL required positions!" & vbCrLf &
                           "Missing selections have been highlighted.",
                           "Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        ShowReviewDialog()
    End Sub

    Private Function ValidateAllPositionsSelected() As Boolean
        For Each position In _positions
            If position.IsOptional Then Continue For

            Dim selectedCount As Integer = 0

            If position.MaxVotes > 1 Then
                If _checkboxGroups.ContainsKey(position.PositionID) Then
                    selectedCount = _checkboxGroups(position.PositionID).Where(Function(c) c.Checked).Count()  ' ✅ FIXED
                End If
            Else
                If _radioGroups.ContainsKey(position.PositionID) Then
                    selectedCount = If(_radioGroups(position.PositionID).Any(Function(r) r.Checked), 1, 0)
                End If
            End If

            If selectedCount = 0 Then
                Return False
            End If
        Next

        Return True
    End Function

    Private Sub ShowReviewDialog()
        Dim frmReview As New Form()
        frmReview.Text = "Review Your Votes"
        frmReview.Size = New Size(700, 650)
        frmReview.StartPosition = FormStartPosition.CenterScreen
        frmReview.FormBorderStyle = FormBorderStyle.FixedDialog
        frmReview.MaximizeBox = False
        frmReview.MinimizeBox = False

        ' Header
        Dim pnlHeader As New Panel() With {.Dock = DockStyle.Top, .Height = 100, .BackColor = Color.LightSteelBlue}
        Dim lblTitle As New Label() With {
            .Text = "REVIEW YOUR VOTES - PLEASE CONFIRM",
            .Font = New Font("Arial", 14, FontStyle.Bold),
            .Location = New Point(20, 15),
            .AutoSize = True
        }
        Dim lblInfo As New Label() With {
            .Text = $"{lblVoterName.Text}{vbCrLf}{lblGradeLevel.Text} | {lblStudentID.Text}",
            .Font = New Font("Arial", 10),
            .Location = New Point(20, 50),
            .AutoSize = True
        }
        pnlHeader.Controls.AddRange({lblTitle, lblInfo})
        frmReview.Controls.Add(pnlHeader)

        ' Summary
        Dim pnlSummary As New Panel() With {
            .Location = New Point(20, 120),
            .Size = New Size(640, 380),
            .BorderStyle = BorderStyle.FixedSingle,
            .AutoScroll = True
        }

        Dim yPos = 20
        For Each position In _positions
            Dim selectedNames As New List(Of String)

            ' ✅ FIXED: Check RadioButtons
            If _radioGroups.ContainsKey(position.PositionID) Then
                For Each rad In _radioGroups(position.PositionID).Where(Function(r) r.Checked)
                    Dim candidate = TryCast(rad.Tag, CandidateInfo)
                    If candidate IsNot Nothing Then
                        selectedNames.Add(candidate.CandidateName)
                    End If
                Next
            End If

            ' ✅ FIXED: Check CheckBoxes
            If _checkboxGroups.ContainsKey(position.PositionID) Then
                For Each chk In _checkboxGroups(position.PositionID).Where(Function(c) c.Checked)
                    Dim candidate = TryCast(chk.Tag, CandidateInfo)
                    If candidate IsNot Nothing Then
                        selectedNames.Add(candidate.CandidateName)
                    End If
                Next
            End If

            Dim displayText As String
            If selectedNames.Count = 0 Then
                displayText = If(position.IsOptional, "(Optional - No selection)", "⚠ No selection")
            Else
                displayText = String.Join(", ", selectedNames)
            End If

            Dim lbl As New Label() With {
                .Text = $"✓ {position.PositionName}: {displayText}",
                .Font = New Font("Arial", 11),
                .Location = New Point(30, yPos),
                .AutoSize = True,
                .Size = New Size(600, 0),
                .ForeColor = If(selectedNames.Count > 0, Color.DarkGreen, Color.DarkRed)
            }
            pnlSummary.Controls.Add(lbl)
            yPos += lbl.Height + 10
        Next

        frmReview.Controls.Add(pnlSummary)

        ' Warning
        Dim lblWarn As New Label() With {
            .Text = "⚠ WARNING: Once submitted, you CANNOT change your vote!",
            .Font = New Font("Arial", 11, FontStyle.Bold),
            .ForeColor = Color.DarkRed,
            .Location = New Point(20, 515),
            .AutoSize = True
        }
        frmReview.Controls.Add(lblWarn)

        ' Buttons
        Dim btnBack As New Button() With {
            .Text = "GO BACK & EDIT", .Size = New Size(200, 50), .Location = New Point(150, 550),
            .BackColor = Color.Orange, .ForeColor = Color.White, .DialogResult = DialogResult.Cancel
        }
        Dim btnSubmit As New Button() With {
            .Text = "SUBMIT MY VOTE", .Size = New Size(200, 50), .Location = New Point(370, 550),
            .BackColor = Color.Green, .ForeColor = Color.White, .DialogResult = DialogResult.OK
        }
        frmReview.Controls.AddRange({btnBack, btnSubmit})

        If frmReview.ShowDialog() = DialogResult.OK Then
            SubmitVotes()
        End If
    End Sub

    Private Sub SubmitVotes()
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Using transaction = conn.BeginTransaction()
                    Try
                        ' ✅ FIXED: Loop through ALL positions, not just _radioGroups
                        For Each position In _positions
                            ' Insert RadioButton votes
                            If _radioGroups.ContainsKey(position.PositionID) Then
                                For Each rad In _radioGroups(position.PositionID).Where(Function(r) r.Checked)
                                    Dim candidate = TryCast(rad.Tag, CandidateInfo)
                                    If candidate Is Nothing Then
                                        Throw New Exception("Invalid candidate data in radio button tag.")
                                    End If

                                    Dim query = "INSERT INTO votes (student_id, candidate_id, vote_timestamp) VALUES (@sid, @cid, NOW())"
                                    Using cmd As New MySqlCommand(query, conn, transaction)
                                        cmd.Parameters.AddWithValue("@sid", _currentStudent.StudentID)
                                        cmd.Parameters.AddWithValue("@cid", candidate.CandidateID)
                                        cmd.ExecuteNonQuery()
                                    End Using
                                Next
                            End If

                            ' Insert CheckBox votes
                            If _checkboxGroups.ContainsKey(position.PositionID) Then
                                For Each chk In _checkboxGroups(position.PositionID).Where(Function(c) c.Checked)
                                    Dim candidate = TryCast(chk.Tag, CandidateInfo)
                                    If candidate IsNot Nothing Then
                                        Dim query = "INSERT INTO votes (student_id, candidate_id, vote_timestamp) VALUES (@sid, @cid, NOW())"
                                        Using cmd As New MySqlCommand(query, conn, transaction)
                                            cmd.Parameters.AddWithValue("@sid", _currentStudent.StudentID)
                                            cmd.Parameters.AddWithValue("@cid", candidate.CandidateID)
                                            cmd.ExecuteNonQuery()
                                        End Using
                                    End If
                                Next
                            End If
                        Next

                        ' Mark as voted by student_id
                        Dim updateQuery = "UPDATE students SET has_voted = 1 WHERE student_id = @sid"
                        Using cmd As New MySqlCommand(updateQuery, conn, transaction)
                            cmd.Parameters.AddWithValue("@sid", _currentStudent.StudentID)
                            cmd.ExecuteNonQuery()
                        End Using

                        transaction.Commit()

                        MessageBox.Show("Your vote has been successfully recorded!" & vbCrLf & "Thank you for participating!",
                                      "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        Dim frmScanner = Application.OpenForms.OfType(Of frmQRScanner)().FirstOrDefault()
                        If frmScanner Is Nothing Then frmScanner = New frmQRScanner()
                        frmScanner.Show()
                        Me.Close()
                    Catch ex As Exception
                        transaction.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error submitting vote: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        If MessageBox.Show("Clear all selections?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            For Each kvp In _radioGroups
                For Each rad In kvp.Value
                    rad.Checked = False
                Next
            Next
            For Each kvp In _checkboxGroups
                For Each chk In kvp.Value
                    chk.Checked = False
                Next
            Next
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' ✅ FIXED: Count BOTH RadioButtons AND CheckBoxes
        Dim selectedCount As Integer = 0

        For Each position In _positions
            Dim hasSelection As Boolean = False

            If _radioGroups.ContainsKey(position.PositionID) Then
                hasSelection = _radioGroups(position.PositionID).Any(Function(r) r.Checked)
            End If

            If Not hasSelection AndAlso _checkboxGroups.ContainsKey(position.PositionID) Then
                hasSelection = _checkboxGroups(position.PositionID).Any(Function(c) c.Checked)
            End If

            If hasSelection Then selectedCount += 1
        Next

        Dim message As String
        If selectedCount > 0 Then
            message = $"You have {selectedCount} selection(s)." & vbCrLf &
                      "Cancel voting? Your selections will NOT be saved."
        Else
            message = "Cancel voting?"
        End If

        If MessageBox.Show(message, "Confirm Cancel",
                      MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Dim frmScanner = Application.OpenForms.OfType(Of frmQRScanner)().FirstOrDefault()
            If frmScanner Is Nothing Then frmScanner = New frmQRScanner()
            frmScanner.Show()
            Me.Close()
        End If
    End Sub

    Private Sub frmVotingBallot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Create progress indicator at top
        lblProgress = New Label With {
            .Text = "Selections: 0 of 0",
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .ForeColor = Color.DarkOrange,
            .AutoSize = True,
            .Location = New Point(20, 120),  ' Below student info
            .Name = "lblProgress"
        }
        Me.Controls.Add(lblProgress)
        lblProgress.BringToFront()

        UpdateProgressIndicator()
    End Sub
End Class