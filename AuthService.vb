Imports Microsoft.Data.Sqlite
Imports System.Globalization
Imports System.Security.Cryptography

Public NotInheritable Class AuthService

    Private Const PasswordIterations As Integer = 600000
    Private Const SaltSize As Integer = 16
    Private Const HashSize As Integer = 32
    Private Const MinimumPasswordLength As Integer = 12

    Private Sub New()
    End Sub

    Public Shared Function HasAccounts() As Boolean
        Using connection As SqliteConnection = Database.GetConnection()
            connection.Open()

            Using command As New SqliteCommand("SELECT EXISTS(SELECT 1 FROM Users)", connection)
                Return Convert.ToInt32(command.ExecuteScalar()) = 1
            End Using
        End Using
    End Function

    Public Shared Sub CreateFirstAdministrator(username As String, password As String)
        Dim normalizedUsername As String = If(username, String.Empty).Trim()

        If normalizedUsername.Length < 3 OrElse normalizedUsername.Length > 64 Then
            Throw New ArgumentException("Username must be between 3 and 64 characters.")
        End If

        If String.IsNullOrEmpty(password) OrElse password.Length < MinimumPasswordLength Then
            Throw New ArgumentException("Password must be at least 12 characters long.")
        End If

        Using connection As SqliteConnection = Database.GetConnection()
            connection.Open()

            Using transaction As SqliteTransaction = connection.BeginTransaction()
                Using countCommand As New SqliteCommand("SELECT COUNT(*) FROM Users", connection, transaction)
                    If Convert.ToInt32(countCommand.ExecuteScalar()) <> 0 Then
                        Throw New InvalidOperationException("An administrator account already exists.")
                    End If
                End Using

                Dim salt As Byte() = RandomNumberGenerator.GetBytes(SaltSize)
                Dim passwordHash As Byte() = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    PasswordIterations,
                    HashAlgorithmName.SHA256,
                    HashSize)

                Using insertCommand As New SqliteCommand(
                    "INSERT INTO Users (Username, PasswordHash, PasswordSalt, CreatedAt) VALUES (@username, @hash, @salt, @createdAt)",
                    connection,
                    transaction)
                    insertCommand.Parameters.AddWithValue("@username", normalizedUsername)
                    insertCommand.Parameters.AddWithValue("@hash", passwordHash)
                    insertCommand.Parameters.AddWithValue("@salt", salt)
                    insertCommand.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture))
                    insertCommand.ExecuteNonQuery()
                End Using

                transaction.Commit()
            End Using
        End Using
    End Sub

    Public Shared Function Authenticate(username As String, password As String) As Boolean
        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrEmpty(password) Then
            Return False
        End If

        Dim storedHash As Byte() = Nothing
        Dim salt As Byte() = Nothing

        Using connection As SqliteConnection = Database.GetConnection()
            connection.Open()

            Using command As New SqliteCommand(
                "SELECT PasswordHash, PasswordSalt FROM Users WHERE Username = @username COLLATE NOCASE",
                connection)
                command.Parameters.AddWithValue("@username", username.Trim())

                Using reader As SqliteDataReader = command.ExecuteReader()
                    If Not reader.Read() Then
                        Return False
                    End If

                    storedHash = DirectCast(reader("PasswordHash"), Byte())
                    salt = DirectCast(reader("PasswordSalt"), Byte())
                End Using
            End Using
        End Using

        Dim candidateHash As Byte() = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            PasswordIterations,
            HashAlgorithmName.SHA256,
            HashSize)

        Return CryptographicOperations.FixedTimeEquals(storedHash, candidateHash)
    End Function

End Class
