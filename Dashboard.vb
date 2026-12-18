
Imports Microsoft.Data.Sqlite

Public Class Dashboard

    Private Sub Dashboard_Load(sender As Object,
                               e As EventArgs) Handles MyBase.Load

        Me.Text = "Team Project Management - Dashboard"

        LoadTaskProgress()

    End Sub

    ' LOAD TASK PROGRESS

    Private Sub LoadTaskProgress()

        Dim totalTasks As Integer = 0
        Dim completedTasks As Integer = 0
        Dim inProgressTasks As Integer = 0
        Dim overdueTasks As Integer = 0

        Try

            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String =
                    "SELECT Status, Deadline FROM Tasks"

                Using command As New SqliteCommand(query, connection)

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            totalTasks += 1

                            Dim status As String =
                                Convert.ToString(reader("Status"))

                            If String.Equals(status, "Completed",
                                StringComparison.OrdinalIgnoreCase) Then

                                completedTasks += 1

                            ElseIf String.Equals(status, "In Progress",
                                StringComparison.OrdinalIgnoreCase) Then

                                inProgressTasks += 1

                            End If

                            Dim deadline As Date

                            If Date.TryParse(
                                Convert.ToString(reader("Deadline")),
                                deadline) Then

                                If deadline.Date < Date.Today AndAlso
                                   Not String.Equals(status, "Completed",
                                   StringComparison.OrdinalIgnoreCase) Then

                                    overdueTasks += 1

                                End If

                            End If

                        End While

                    End Using

                End Using

            End Using

            ' DISPLAY TASK SUMMARY

            lblTaskSummary.Text =
                "TOTAL TASKS: " & totalTasks.ToString() &
                "   |   IN PROGRESS: " & inProgressTasks.ToString() &
                "   |   COMPLETED: " & completedTasks.ToString() &
                "   |   OVERDUE: " & overdueTasks.ToString()

            ' UPDATE PROGRESS BAR

            progressTaskCompletion.Minimum = 0

            progressTaskCompletion.Maximum =
                Math.Max(totalTasks, 1)

            progressTaskCompletion.Value =
                Math.Min(completedTasks,
                         progressTaskCompletion.Maximum)

        Catch ex As Exception

            MessageBox.Show(
                "Unable to load task progress: " & ex.Message,
                "Dashboard Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    ' PROJECTS BUTTON

    Private Sub btnprojects_Click(sender As Object,
        e As EventArgs) Handles btnprojects.Click

        Using projectForm As New Projects()

            projectForm.ShowDialog()

        End Using

        LoadTaskProgress()

    End Sub

    ' TEAM MEMBERS BUTTON

    Private Sub btnMembers_Click(sender As Object,
        e As EventArgs) Handles btnmembers.Click

        Using memberForm As New Members()

            memberForm.ShowDialog()

        End Using

    End Sub

    ' REPORTS BUTTON

    Private Sub btnreports_Click(sender As Object,
        e As EventArgs) Handles btnreports.Click

        Using reportForm As New Reports()

            reportForm.ShowDialog()

        End Using

    End Sub

    ' TASKS BUTTON

    Private Sub btntask_Click(sender As Object,
        e As EventArgs) Handles btntask.Click

        Using taskForm As New Tasks()

            taskForm.ShowDialog()

        End Using

        LoadTaskProgress()

    End Sub

    ' DEADLINES BUTTON

    Private Sub btndeadlines_Click(sender As Object,
        e As EventArgs) Handles btndeadlines.Click

        Using deadlineForm As New Deadlines()

            deadlineForm.ShowDialog()

        End Using

        LoadTaskProgress()

    End Sub

    Private Sub btnlogout_Click(sender As Object,
    e As EventArgs) Handles btnlogout.Click

        Dim result As DialogResult = MessageBox.Show(
        "Are you sure you want to logout?",
        "Confirm Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Me.Hide()

            Using loginForm As New Form1()
                loginForm.ShowDialog()
            End Using

            Me.Close()

        End If

    End Sub
End Class