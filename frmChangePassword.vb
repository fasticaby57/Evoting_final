Imports MySql.Data.MySqlClient
Imports System

Public Class frmChangePassword
    Private _currentUsername As String

    Public Sub LoadCurrentUser(username As String)
        _currentUsername = username
    End Sub

    Private Sub btnSaveChanges_Click(sender As Object, e As EventArgs) Handles btnSaveChanges.Click
        If Not ValidateInputs() Then Return

        Dim newUsername As String = txtNewUsername.Text.Trim()
        Dim newPassword As String = txtNewPassword.Text.Trim()

        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()

                ' Check if new username is taken (if changed)
                If Not String.IsNullOrWhiteSpace(newUsername) AndAlso Not String.Equals(newUsername, _currentUsername, StringComparison.OrdinalIgnoreCase) Then
                    Dim checkQuery = "SELECT COUNT(*) FROM admin_users WHERE LOWER(username) = LOWER(@newUser) AND LOWER(username) <> LOWER(@current)"
                    Using checkCmd As New MySqlCommand(checkQuery, conn)
                        checkCmd.Parameters.AddWithValue("@newUser", newUsername)
                        checkCmd.Parameters.AddWithValue("@current", _currentUsername)
                        If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                            MessageBox.Show("The new username is already in use by another account.", "Username Taken", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtNewUsername.Focus()
                            Return
                        End If
                    End Using
                End If

                ' Build update query
                Dim updateFields As New List(Of String)()
                Dim cmd As New MySqlCommand()
                cmd.Connection = conn

                If Not String.IsNullOrWhiteSpace(newUsername) AndAlso Not String.Equals(newUsername, _currentUsername, StringComparison.OrdinalIgnoreCase) Then
                    updateFields.Add("username = @newUsername")
                    cmd.Parameters.AddWithValue("@newUsername", newUsername)
                End If

                If Not String.IsNullOrWhiteSpace(newPassword) Then
                    updateFields.Add("password_hash = @newPassword")
                    cmd.Parameters.AddWithValue("@newPassword", newPassword)
                End If

                If updateFields.Count = 0 Then
                    MessageBox.Show("No changes were made. Please enter a new username or password.", "Nothing to Update", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                ' Confirm changes
                Dim confirmMsg As String = "You are about to update:" & vbCrLf
                If Not String.IsNullOrWhiteSpace(newUsername) AndAlso Not String.Equals(newUsername, _currentUsername, StringComparison.OrdinalIgnoreCase) Then
                    confirmMsg &= $"• Username: {_currentUsername} → {newUsername}" & vbCrLf
                End If
                If Not String.IsNullOrWhiteSpace(newPassword) Then
                    confirmMsg &= "• Password: (will be changed)" & vbCrLf
                End If
                confirmMsg &= vbCrLf & "Continue?"

                If MessageBox.Show(confirmMsg, "Confirm Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                    Return
                End If

                ' Execute update
                Dim query = "UPDATE admin_users SET " & String.Join(", ", updateFields) & " WHERE LOWER(username) = LOWER(@currentUsername)"
                cmd.CommandText = query
                cmd.Parameters.AddWithValue("@currentUsername", _currentUsername)

                Using trans = conn.BeginTransaction()
                    cmd.Transaction = trans
                    Dim rows = cmd.ExecuteNonQuery()
                    trans.Commit()

                    If rows = 0 Then
                        MessageBox.Show("Update failed. Account not found.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Success
                MessageBox.Show("Account updated successfully!" & vbCrLf &
                            If(Not String.IsNullOrWhiteSpace(newUsername) AndAlso Not String.Equals(newUsername, _currentUsername, StringComparison.OrdinalIgnoreCase),
                               "You will need to log in again with your new account details.",
                               "Changes saved."),
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' If username changed, force re-login
                If Not String.IsNullOrWhiteSpace(newUsername) AndAlso Not String.Equals(newUsername, _currentUsername, StringComparison.OrdinalIgnoreCase) Then
                    Application.Restart()
                    Return
                End If

                Me.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateInputs() As Boolean
        ' At least one field must be filled
        If String.IsNullOrWhiteSpace(txtNewUsername.Text) AndAlso String.IsNullOrWhiteSpace(txtNewPassword.Text) Then
            MessageBox.Show("Please enter a new username and/or password to update.", "Required",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNewUsername.Focus()
            Return False
        End If

        ' Validate new username if provided
        If Not String.IsNullOrWhiteSpace(txtNewUsername.Text) Then
            If txtNewUsername.Text.Trim().Length < 3 Then
                MessageBox.Show("New username must be at least 3 characters.", "Invalid",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNewUsername.Focus()
                Return False
            End If
        End If

        ' Validate new password if provided
        If Not String.IsNullOrWhiteSpace(txtNewPassword.Text) Then
            If txtNewPassword.Text.Length < 6 Then
                MessageBox.Show("New password must be at least 6 characters.", "Invalid",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNewPassword.Focus()
                Return False
            End If

            If txtNewPassword.Text <> txtConfirmPassword.Text Then
                MessageBox.Show("New password and confirmation do not match.", "Mismatch",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtConfirmPassword.Focus()
                Return False
            End If
        End If

        Return True
    End Function

    ' Show/hide password buttons
    Private Sub btnShowNew_Click(sender As Object, e As EventArgs) Handles btnShowNew.Click
        txtNewPassword.PasswordChar = If(txtNewPassword.PasswordChar = "●"c, ChrW(0), "●"c)
    End Sub

    Private Sub btnShowConfirm_Click(sender As Object, e As EventArgs) Handles btnShowConfirm.Click
        txtConfirmPassword.PasswordChar = If(txtConfirmPassword.PasswordChar = "●"c, ChrW(0), "●"c)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub frmChangePassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class