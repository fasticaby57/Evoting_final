Imports MySql.Data.MySqlClient

Module ApplicationHelper
    Public Sub SafeApplicationExit()
        ' Auto-disable election when app closes
        Try
            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                Dim cmd As New MySqlCommand("UPDATE election_settings SET is_active = 0 WHERE election_id = 1", conn)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            Debug.WriteLine("Failed to disable election on exit: " & ex.Message)
        End Try

        Application.Exit()
    End Sub
End Module