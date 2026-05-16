Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Public Class frmAdminLogin
    Private _loginAttempts As Integer = 0
    Private Const MAX_ATTEMPTS As Integer = 3
    Private _isPasswordVisible As Boolean = False

    Private Sub frmAdminLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnLogin
        txtUsername.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not ValidateInputs() Then Return

        btnLogin.Enabled = False
        lblStatus.Text = "Status: Authenticating..."
        lblStatus.ForeColor = Color.Orange
        Application.DoEvents()

        If AuthenticateAdmin(txtUsername.Text.Trim(), txtPassword.Text) Then
            LogActivity(txtUsername.Text.Trim(), "Login Successful")

            lblStatus.Text = "Status: Login successful!"
            lblStatus.ForeColor = Color.Green

            Dim dashboard As New frmAdminDashboard()
            dashboard.LoadAdminInfo(txtUsername.Text.Trim())
            dashboard.Show()
            Me.Hide()

            txtPassword.Clear()
            _loginAttempts = 0
        Else
            HandleFailedLogin()
        End If

        btnLogin.Enabled = True
    End Sub

    Private Function ValidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            ShowError("Please enter your username.", txtUsername)
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ShowError("Please enter your password.", txtPassword)
            Return False
        End If

        Return True
    End Function

    Private Function AuthenticateAdmin(username As String, password As String) As Boolean
        Try
            'Dim hashedPassword = HashPassword(password)
            Dim hashedPassword As String = password
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "SELECT COUNT(*) FROM admin_users " &
                           "WHERE username = @username AND password_hash = @password AND is_active = 1"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@password", hashedPassword)

                    conn.Open()
                    Dim count = Convert.ToInt32(cmd.ExecuteScalar())

                    If count > 0 Then
                        UpdateLastLogin(username, conn)
                        Return True
                    End If
                End Using
            End Using

            Return False

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub UpdateLastLogin(username As String, conn As MySqlConnection)
        Try
            Dim query = "UPDATE admin_users SET last_login = NOW() WHERE username = @username"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", username)
                cmd.ExecuteNonQuery()
            End Using
        Catch
            ' Silent fail
        End Try
    End Sub

    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes = Encoding.UTF8.GetBytes(password)
            Dim hash = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    Private Sub LogActivity(username As String, activity As String)
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                Dim query = "INSERT INTO admin_activity_log (username, activity, activity_timestamp, ip_address) " &
                           "VALUES (@username, @activity, NOW(), @ip)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@activity", activity)
                    cmd.Parameters.AddWithValue("@ip", GetLocalIP())

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
            ' Silent fail for logging
        End Try
    End Sub

    Private Function GetLocalIP() As String
        Try
            Dim host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())
            For Each ip In host.AddressList
                If ip.AddressFamily = Net.Sockets.AddressFamily.InterNetwork Then
                    Return ip.ToString()
                End If
            Next
        Catch
        End Try
        Return "Unknown"
    End Function

    Private Sub HandleFailedLogin()
        _loginAttempts += 1
        lblStatus.Text = "Status: Invalid credentials"
        lblStatus.ForeColor = Color.Red

        LogActivity(txtUsername.Text.Trim(), "Failed Login Attempt")

        If _loginAttempts >= MAX_ATTEMPTS Then
            MessageBox.Show("Too many failed attempts. Application will now close.", "Access Denied",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        Else
            Dim remaining = MAX_ATTEMPTS - _loginAttempts
            MessageBox.Show($"Invalid username or password.{vbCrLf}Remaining attempts: {remaining}",
                          "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnShowPassword_Click(sender As Object, e As EventArgs) Handles btnShowPassword.Click
        _isPasswordVisible = Not _isPasswordVisible
        txtPassword.PasswordChar = If(_isPasswordVisible, "", "●")
        btnShowPassword.Text = If(_isPasswordVisible, "🙈", "👁")
    End Sub

    Private Sub lnkBackToVoting_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkBackToVoting.LinkClicked
        If MessageBox.Show("Return to voter login?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim frmScanner As New frmQRScanner()
            frmScanner.Show()
            Me.Close()
        End If
    End Sub

    Private Sub ShowError(message As String, ctrl As Control)
        MessageBox.Show(message, "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ctrl.Focus()
    End Sub

    Private Sub frmAdminLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        txtPassword.Clear()
    End Sub


End Class