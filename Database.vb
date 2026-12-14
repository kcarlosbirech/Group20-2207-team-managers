
Imports Microsoft.Data.Sqlite
Imports System.IO

Public Class Database

    Public Shared Function GetConnection() As SqliteConnection

        Dim dbPath As String = Path.Combine(
            Application.StartupPath,
            "TeamProjectManagement.db"
        )

        Return New SqliteConnection("Data Source=" & dbPath)

    End Function

    Public Shared Sub InitializeDatabase()

        Using connection As SqliteConnection = GetConnection()

            connection.Open()

            Dim queries As String() = {
                "CREATE TABLE IF NOT EXISTS Projects (Id INTEGER PRIMARY KEY AUTOINCREMENT, ProjectName TEXT NOT NULL, Description TEXT NOT NULL)",
                "CREATE TABLE IF NOT EXISTS Tasks (Id INTEGER PRIMARY KEY AUTOINCREMENT, TaskName TEXT NOT NULL, AssignedTo TEXT NOT NULL, Deadline TEXT NOT NULL, Status TEXT NOT NULL, ProjectId INTEGER REFERENCES Projects(Id))",
                "CREATE TABLE IF NOT EXISTS Members (Id INTEGER PRIMARY KEY AUTOINCREMENT, MemberName TEXT NOT NULL, Registration TEXT NOT NULL, Email TEXT NOT NULL, Role TEXT NOT NULL)",
                "CREATE TABLE IF NOT EXISTS Deadlines (Id INTEGER PRIMARY KEY AUTOINCREMENT, ProjectName TEXT NOT NULL, Description TEXT NOT NULL, DeadlineDate TEXT NOT NULL, Responsible TEXT NOT NULL)",
                "CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT NOT NULL COLLATE NOCASE UNIQUE, PasswordHash BLOB NOT NULL, PasswordSalt BLOB NOT NULL, CreatedAt TEXT NOT NULL)"
            }

            For Each query As String In queries

                Using command As New SqliteCommand(query, connection)
                    command.ExecuteNonQuery()
                End Using

            Next

            EnsureTaskProjectColumn(connection)

        End Using

    End Sub

    Private Shared Sub EnsureTaskProjectColumn(connection As SqliteConnection)
        Dim hasProjectId As Boolean = False

        Using command As New SqliteCommand("PRAGMA table_info(Tasks)", connection)
            Using reader As SqliteDataReader = command.ExecuteReader()
                While reader.Read()
                    If String.Equals(reader("name").ToString(), "ProjectId", StringComparison.OrdinalIgnoreCase) Then
                        hasProjectId = True
                        Exit While
                    End If
                End While
            End Using
        End Using

        If Not hasProjectId Then
            Using command As New SqliteCommand("ALTER TABLE Tasks ADD COLUMN ProjectId INTEGER REFERENCES Projects(Id)", connection)
                command.ExecuteNonQuery()
            End Using
        End If

    End Sub

End Class
