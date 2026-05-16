Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient

Public Class DatabaseConnectionManager
    Private Shared _connectionString As String = ""
    Private Const ENCRYPTION_KEY As String = "MACSATEVoting!@#SecureKey"

    Public Shared Property ConnectionString As String
        Get
            Return _connectionString
        End Get
        Set(value As String)
            _connectionString = value
        End Set
    End Property

    Public Shared Function BuildConnectionString(server As String,
                                                 port As String,
                                                 database As String,
                                                 username As String,
                                                 password As String) As String
        Return $"Server={server};Port={port};Database={database};Uid={username};Pwd={password};" &
       "CharSet=utf8mb4;AllowUserVariables=True;Allow Zero Datetime=True;Convert Zero Datetime=True;"
    End Function

    Public Shared Function TestConnection(connectionString As String, ByRef errorMessage As String) As Boolean
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT COUNT(*) FROM information_schema.tables " &
                                    "WHERE table_schema = DATABASE() " &
                                    "AND table_name IN ('students', 'candidates', 'votes', 'admin_users')"

                Using cmd As New MySqlCommand(query, conn)
                    Dim tableCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If tableCount < 4 Then
                        errorMessage = "Database is missing required tables."
                        Return False
                    End If
                End Using

                errorMessage = "Connection successful!"
                Return True
            End Using

        Catch ex As MySqlException
            Select Case ex.Number
                Case 0
                    errorMessage = "Cannot connect to server. Check if WAMP is running."
                Case 1042
                    errorMessage = "Unable to connect to host."
                Case 1045
                    errorMessage = "Access denied. Check username and password."
                Case 1049
                    errorMessage = "Unknown database."
                Case Else
                    errorMessage = $"MySQL Error ({ex.Number}): {ex.Message}"
            End Select
            Return False

        Catch ex As Exception
            errorMessage = "Error: " & ex.Message
            Return False
        End Try
    End Function

    Public Shared Function EncryptString(plainText As String) As String
        Try
            Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(ENCRYPTION_KEY.Substring(0, 32))

            Using aes As Aes = Aes.Create()
                aes.Key = keyBytes
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.GenerateIV()

                Using encryptor = aes.CreateEncryptor()
                    Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)
                    Dim encryptedBytes As Byte() = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length)

                    Dim result(aes.IV.Length + encryptedBytes.Length - 1) As Byte
                    Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length)
                    Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length)

                    Return Convert.ToBase64String(result)
                End Using
            End Using
        Catch
            Return String.Empty
        End Try
    End Function

    Public Shared Function DecryptString(cipherText As String) As String
        Try
            Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(ENCRYPTION_KEY.Substring(0, 32))
            Dim fullCipher As Byte() = Convert.FromBase64String(cipherText)

            Using aes As Aes = Aes.Create()
                aes.Key = keyBytes
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7

                Dim iv(15) As Byte
                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length)
                aes.IV = iv

                Using decryptor = aes.CreateDecryptor()
                    Dim cipherBytes(fullCipher.Length - iv.Length - 1) As Byte
                    Buffer.BlockCopy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length)

                    Dim decryptedBytes As Byte() = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length)
                    Return Encoding.UTF8.GetString(decryptedBytes)
                End Using
            End Using
        Catch
            Return String.Empty
        End Try
    End Function

    Private Shared ReadOnly ConfigFilePath As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                     "MACSAT_EVoting", "conn.config")

    Public Shared Sub SaveConnection(connectionString As String)
        Try
            Dim encrypted = EncryptString(connectionString)

            Dim folderPath As String = Path.GetDirectoryName(ConfigFilePath)

            ' Check if the folder exists
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If
            ' Write the encrypted content to the file
            File.WriteAllText(ConfigFilePath, encrypted)

        Catch ex As Exception
            Debug.WriteLine("Save error: " & ex.Message)
        End Try
    End Sub

    Public Shared Function LoadSavedConnection() As String
        Try
            If File.Exists(ConfigFilePath) Then
                Dim encrypted = File.ReadAllText(ConfigFilePath)
                Return DecryptString(encrypted)
            End If
        Catch ex As Exception
            Debug.WriteLine("Load error: " & ex.Message)
        End Try
        Return String.Empty
    End Function

    Public Shared Function ParseConnectionString(connectionString As String) As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String)

        Try
            Dim parts = connectionString.Split(";"c)
            For Each part In parts
                If part.Contains("=") Then
                    Dim keyValue = part.Split("="c, 2)
                    If keyValue.Length = 2 Then
                        result(keyValue(0).Trim().ToLower()) = keyValue(1).Trim()
                    End If
                End If
            Next
        Catch
        End Try

        Return result
    End Function

End Class