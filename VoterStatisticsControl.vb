Imports MySql.Data.MySqlClient

Public Class VoterStatisticsControl
    Private _autoRefresh As Boolean = False
    Private _refreshTimer As New Timer()

    Public Property AutoRefresh As Boolean
        Get
            Return _autoRefresh
        End Get
        Set(value As Boolean)
            _autoRefresh = value
            If _autoRefresh Then
                _refreshTimer.Start()
            Else
                _refreshTimer.Stop()
            End If
        End Set
    End Property

    Public Property RefreshInterval As Integer
        Get
            Return _refreshTimer.Interval
        End Get
        Set(value As Integer)
            _refreshTimer.Interval = value
        End Set
    End Property

    Public Sub New()
        InitializeComponent()
        _refreshTimer.Interval = 30000 ' 30 seconds default
        AddHandler _refreshTimer.Tick, AddressOf RefreshStats
    End Sub

    Private Sub VoterStatisticsControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStatistics()
    End Sub

    Public Sub RefreshStatistics()
        LoadStatistics()
        If AutoRefresh Then
            _refreshTimer.Stop()
            _refreshTimer.Start()
        End If
    End Sub

    Private Sub LoadStatistics()
        Try
            If String.IsNullOrWhiteSpace(DatabaseConnectionManager.ConnectionString) Then
                lblLastUpdated.Text = "Error: Database connection not configured."
                lblLastUpdated.ForeColor = Color.Red
                Return
            End If

            Using conn As New MySqlConnection(DatabaseConnectionManager.ConnectionString)
                conn.Open()
                LoadOverallStats(conn)
                LoadLevelStats(conn)
            End Using
            lblLastUpdated.Text = $"Last Updated: {DateTime.Now:MMM dd, yyyy hh:mm:ss tt}"
            lblLastUpdated.ForeColor = Color.Black
        Catch ex As Exception
            Debug.WriteLine("LoadStatistics error: " & ex.Message)
            lblLastUpdated.Text = $"Error loading statistics: {ex.Message}"
            lblLastUpdated.ForeColor = Color.Red
        End Try
    End Sub

    Private Sub LoadOverallStats(conn As MySqlConnection)
        ' High School overall
        LoadGroupOverall(conn, "High School", lblHSTotalVoters, lblHSVotesCast, lblHSRemaining, prgHSOverall)

        ' College overall
        LoadGroupOverall(conn, "College", lblCollegeTotalVoters, lblCollegeVotesCast, lblCollegeRemaining, prgCollegeOverall)
    End Sub

    Private Sub LoadGroupOverall(conn As MySqlConnection, dept As String,
                         lblTotal As Label, lblVotes As Label, lblRemaining As Label, prg As ProgressBar)
        Dim query = "SELECT COUNT(*) AS Total, " &
                "SUM(CASE WHEN has_voted = 1 THEN 1 ELSE 0 END) AS Voted " &
                "FROM students WHERE department = @dept"

        Using cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@dept", dept)
            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim total As Integer = If(Not reader.IsDBNull(0), Convert.ToInt32(reader.GetValue(0)), 0)
                    Dim voted As Integer = If(Not reader.IsDBNull(1), Convert.ToInt32(reader.GetValue(1)), 0)
                    Dim percentage As Double = If(total > 0, (voted / CDbl(total)) * 100.0, 0.0)

                    lblTotal.Text = $"Eligible Voters ({dept}): {total:N0}"
                    lblTotal.ForeColor = Color.Black

                    lblVotes.Text = $"Votes Cast ({dept}): {voted:N0} ({percentage:F1}%)"
                    lblVotes.ForeColor = Color.Black

                    lblRemaining.Text = $"Remaining ({dept}): {total - voted:N0} students"
                    lblRemaining.ForeColor = Color.Black

                    Dim prgValue = CInt(Math.Round(percentage))
                    prgValue = Math.Max(prg.Minimum, Math.Min(prgValue, prg.Maximum))
                    prg.Value = prgValue
                Else
                    lblTotal.Text = $"Eligible Voters ({dept}): 0"
                    lblTotal.ForeColor = Color.Black

                    lblVotes.Text = $"Votes Cast ({dept}): 0 (0.0%)"
                    lblVotes.ForeColor = Color.Black

                    lblRemaining.Text = $"Remaining ({dept}): 0 students"
                    lblRemaining.ForeColor = Color.Black

                    prg.Value = prg.Minimum
                End If
            End Using
        End Using
    End Sub

    Private Sub LoadLevelStats(conn As MySqlConnection)
        ' High School
        LoadSingleLevel(conn, "7", "High School", lblGrade7Percent, prgGrade7)
        LoadSingleLevel(conn, "8", "High School", lblGrade8Percent, prgGrade8)
        LoadSingleLevel(conn, "9", "High School", lblGrade9Percent, prgGrade9)
        LoadSingleLevel(conn, "10", "High School", lblGrade10Percent, prgGrade10)
        LoadSingleLevel(conn, "11", "High School", lblGrade11Percent, prgGrade11)
        LoadSingleLevel(conn, "12", "High School", lblGrade12Percent, prgGrade12)

        ' College
        LoadSingleLevel(conn, "1", "College", lblYear1Percent, prgYear1)
        LoadSingleLevel(conn, "2", "College", lblYear2Percent, prgYear2)
        LoadSingleLevel(conn, "3", "College", lblYear3Percent, prgYear3)
        LoadSingleLevel(conn, "4", "College", lblYear4Percent, prgYear4)
    End Sub

    Private Sub LoadSingleLevel(conn As MySqlConnection, yearSuffix As String, dept As String, lblPercent As Label, prg As ProgressBar)
        Dim query As String

        If dept = "High School" Then
            query = "SELECT COUNT(*) AS Total, " &
                "SUM(CASE WHEN has_voted = 1 THEN 1 ELSE 0 END) AS Voted " &
                "FROM students WHERE department = @dept AND (Year_Level LIKE CONCAT('%', @year) OR Year_Level LIKE CONCAT('Grade ', @year))"
        ElseIf dept = "College" Then
            query = "SELECT COUNT(*) AS Total, " &
                "SUM(CASE WHEN has_voted = 1 THEN 1 ELSE 0 END) AS Voted " &
                "FROM students WHERE department = @dept AND (Year_Level LIKE CONCAT(@year, '%') OR Year_Level LIKE CONCAT(@year, 'st%') OR Year_Level LIKE CONCAT(@year, 'nd%') OR Year_Level LIKE CONCAT(@year, 'rd%') OR Year_Level LIKE CONCAT(@year, 'th%'))"
        End If

        Using cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@dept", dept)
            cmd.Parameters.AddWithValue("@year", yearSuffix)

            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim total As Integer = If(Not reader.IsDBNull(0), Convert.ToInt32(reader.GetValue(0)), 0)
                    Dim voted As Integer = If(Not reader.IsDBNull(1), Convert.ToInt32(reader.GetValue(1)), 0)

                    Dim percentage As Integer = 0
                    If total > 0 Then
                        percentage = CInt(Math.Round((voted / CDbl(total)) * 100.0))
                    End If

                    lblPercent.Text = $"{percentage}% ({voted}/{total})"
                    lblPercent.ForeColor = Color.Black  ' ✅ All black

                    prg.Value = Math.Max(prg.Minimum, Math.Min(percentage, prg.Maximum))
                Else
                    lblPercent.Text = "0% (0/0)"
                    lblPercent.ForeColor = Color.Black  ' ✅ All black
                    prg.Value = prg.Minimum
                End If
            End Using
        End Using
    End Sub

    Private Sub RefreshStats(sender As Object, e As EventArgs)
        LoadStatistics()
    End Sub
End Class