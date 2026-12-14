Imports Microsoft.Data.Sqlite

Public Class Dashboard

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTaskProgress()
    End Sub

    Private Sub LoadTaskProgress()
        Dim totalTasks As Integer = 0
        Dim completedTasks As Integer = 0
        Dim inProgressTasks As Integer = 0
        Dim overdueTasks As Integer = 0

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Using command As New SqliteCommand("SELECT Status, Deadline FROM Tasks", connection)
                    Using reader As SqliteDataReader = command.ExecuteReader()
                        While reader.Read()
                            totalTasks += 1

                            Dim status As String = reader("Status").ToString()
                            If String.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) Then
                                completedTasks += 1
                            ElseIf String.Equals(status, "In Progress", StringComparison.OrdinalIgnoreCase) Then
                                inProgressTasks += 1
                            End If

                            Dim deadline As Date
                            If Date.TryParse(reader("Deadline").ToString(), deadline) AndAlso
                               deadline.Date < Date.Today AndAlso
                               Not String.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) Then
                                overdueTasks += 1
                            End If
                        End While
                    End Using
                End Using
            End Using

            lblTaskSummary.Text = "Tasks: " & totalTasks.ToString() &
                                 " total  |  " & inProgressTasks.ToString() & " in progress  |  " &
                                 completedTasks.ToString() & " completed  |  " & overdueTasks.ToString() & " overdue"
            progressTaskCompletion.Maximum = Math.Max(totalTasks, 1)
            progressTaskCompletion.Value = completedTasks
        Catch ex As Exception
            MessageBox.Show("Unable to load task progress: " & ex.Message,
                            "Dashboard Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles title.Click

    End Sub

    Private Sub btnprojects_Click(sender As Object, e As EventArgs) Handles btnprojects.Click

        Dim projectForm As New Projects()
        projectForm.ShowDialog()

    End Sub

    Private Sub btnMembers_Click(sender As Object, e As EventArgs) Handles btnmembers.Click

        Dim memberForm As New Members()
        memberForm.ShowDialog()

    End Sub



    Private Sub btnreports_Click(sender As Object, e As EventArgs) Handles btnreports.Click

        Dim reportForm As New Reports()
        reportForm.ShowDialog()

    End Sub

    Private Sub btntask_Click(sender As Object, e As EventArgs) Handles btntask.Click

        Dim taskForm As New Tasks()
        taskForm.ShowDialog()

    End Sub

    Private Sub btndeadlines_Click(sender As Object, e As EventArgs) Handles btndeadlines.Click

        Dim deadlineForm As New Deadlines()
        deadlineForm.ShowDialog()

    End Sub

End Class