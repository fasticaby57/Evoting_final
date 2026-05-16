Imports System.IO
Imports MySql.Data.MySqlClient

Public Class frmDatabaseConnection

    Private Sub frmDatabaseConnection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSavedConnection()
    End Sub

    Private Sub LoadSavedConnection()
        Dim savedConnection = DatabaseConnectionManager.LoadSavedConnection()

        If Not String.IsNullOrEmpty(savedConnection) Then
            Dim parsed = DatabaseConnectionManager.ParseConnectionString(savedConnection)

            txtServer.Text = If(parsed.ContainsKey("server"), parsed("server"), "localhost")
            txtPort.Text = If(parsed.ContainsKey("port"), parsed("port"), "3306")
            txtDatabase.Text = If(parsed.ContainsKey("database"), parsed("database"), "macsat_evoting")
            txtUsername.Text = If(parsed.ContainsKey("uid"), parsed("uid"), "root")

            chkSaveConnection.Checked = True
            lblStatus.Text = "Status: Saved connection loaded (test to verify)"
            lblStatus.ForeColor = Color.Blue
        Else
            SetDefaultValues()
        End If
    End Sub

    Private Sub SetDefaultValues()
        txtServer.Text = "localhost"
        txtPort.Text = "3306"
        txtDatabase.Text = "macsat_evoting"
        txtUsername.Text = "root"
        txtPassword.Text = ""
        lblStatus.Text = "Status: Not Connected"
        lblStatus.ForeColor = Color.Gray
    End Sub

    Private Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click
        If Not ValidateInputs() Then Return

        lblStatus.Text = "Status: Testing connection to WAMP MySQL..."
        lblStatus.ForeColor = Color.Orange
        btnTestConnection.Enabled = False
        btnConnect.Enabled = False
        Application.DoEvents()

        Try
            Dim connectionString = DatabaseConnectionManager.BuildConnectionString(
                txtServer.Text.Trim(), txtPort.Text.Trim(), txtDatabase.Text.Trim(),
                txtUsername.Text.Trim(), txtPassword.Text)

            Dim errorMsg As String = ""
            If DatabaseConnectionManager.TestConnection(connectionString, errorMsg) Then
                lblStatus.Text = "Status: ✓ Connection successful!"
                lblStatus.ForeColor = Color.Green
                MessageBox.Show("Connection successful! Database is ready.", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                btnConnect.Enabled = True
            Else
                lblStatus.Text = "Status: ✗ Connection failed"
                lblStatus.ForeColor = Color.Red
                MessageBox.Show($"Connection failed:{vbCrLf}{errorMsg}{vbCrLf}{vbCrLf}Troubleshooting:{vbCrLf}{GetWAMPHelp(errorMsg)}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            lblStatus.Text = "Status: ✗ Unexpected error"
            lblStatus.ForeColor = Color.Red
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnTestConnection.Enabled = True
        End Try
    End Sub

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        If Not ValidateInputs() Then Return

        Dim connectionString = DatabaseConnectionManager.BuildConnectionString(
        txtServer.Text.Trim(), txtPort.Text.Trim(), txtDatabase.Text.Trim(),
        txtUsername.Text.Trim(), txtPassword.Text)

        DatabaseConnectionManager.ConnectionString = connectionString

        ' Save if checked
        If chkSaveConnection.Checked Then
            DatabaseConnectionManager.SaveConnection(connectionString)
        Else
            DatabaseConnectionManager.SaveConnection("")
        End If

        Dim frmScanner As New frmQRScanner()
        frmScanner.Show()
        Me.Hide()
    End Sub

    Private Function ValidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtServer.Text) Then
            MessageBox.Show("Please enter server address.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtServer.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtPort.Text) Then
            MessageBox.Show("Please enter port number.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPort.Focus()
            Return False
        End If

        Dim portNum As Integer
        If Not Integer.TryParse(txtPort.Text, portNum) OrElse portNum < 1 OrElse portNum > 65535 Then
            MessageBox.Show("Invalid port number.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPort.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtDatabase.Text) Then
            MessageBox.Show("Please enter database name.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDatabase.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please enter username.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function GetWAMPHelp(errorMessage As String) As String
        If errorMessage.Contains("Cannot connect") Then
            Return "• Make sure WAMP icon is GREEN" & vbCrLf &
                   "• Start MySQL service in WAMP" & vbCrLf &
                   "• Check firewall settings"
        ElseIf errorMessage.Contains("Access denied") Then
            Return "• Default WAMP: username=root, password=(empty)" & vbCrLf &
                   "• Check phpMyAdmin user privileges"
        ElseIf errorMessage.Contains("Unknown database") Then
            Return "• Create database in phpMyAdmin" & vbCrLf &
                   "• Import schema.sql file"
        ElseIf errorMessage.Contains("missing required tables") Then
            Return "• Import schema.sql in phpMyAdmin" & vbCrLf &
                   "• Verify all tables are created"
        Else
            Return "• Verify WAMP is running" & vbCrLf &
                   "• Check MySQL service status"
        End If
    End Function

    Private Sub btnShowPassword_Click(sender As Object, e As EventArgs) Handles btnShowPassword.Click
        ' Toggle secure display using UseSystemPasswordChar which is safer than manipulating PasswordChar directly
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar
        btnShowPassword.Text = If(txtPassword.UseSystemPasswordChar, "👁", "🙈")
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MessageBox.Show("Exit application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub frmDatabaseConnection_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' Dispose the background image to free resources
        If Me.BackgroundImage IsNot Nothing Then
            Me.BackgroundImage.Dispose()
            Me.BackgroundImage = Nothing
        End If
    End Sub


End Class