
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
                "CREATE TABLE IF NOT EXISTS Tasks (Id INTEGER PRIMARY KEY AUTOINCREMENT, TaskName TEXT NOT NULL, AssignedTo TEXT NOT NULL, Deadline TEXT NOT NULL, Status TEXT NOT NULL)",
                "CREATE TABLE IF NOT EXISTS Members (Id INTEGER PRIMARY KEY AUTOINCREMENT, MemberName TEXT NOT NULL, Registration TEXT NOT NULL, Email TEXT NOT NULL, Role TEXT NOT NULL)",
                "CREATE TABLE IF NOT EXISTS Deadlines (Id INTEGER PRIMARY KEY AUTOINCREMENT, ProjectName TEXT NOT NULL, Description TEXT NOT NULL, DeadlineDate TEXT NOT NULL, Responsible TEXT NOT NULL)"
            }

            For Each query As String In queries

                Using command As New SqliteCommand(query, connection)
                    command.ExecuteNonQuery()
                End Using

            Next

        End Using

    End Sub

End Class
