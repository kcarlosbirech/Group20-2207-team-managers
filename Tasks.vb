
Imports Microsoft.Data.Sqlite

Public Class Tasks

    Private ReadOnly taskIds As New List(Of Integer)
    Private ReadOnly taskDeadlines As New List(Of Date?)
    Private ReadOnly taskStatuses As New List(Of String)

    Private Sub btnAddTask_Click(sender As Object, e As EventArgs) Handles btnAddTask.Click

        If txtTaskName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the task name.")
            Return
        End If

        If cmbAssignedTo.SelectedIndex = -1 Then
            MessageBox.Show("Please select a team member. Add team members before assigning tasks.")
            Return
        End If

        If cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select the task status.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Dim query As String = "INSERT INTO Tasks (TaskName, AssignedTo, Deadline, Status) VALUES (@name, @assigned, @deadline, @status)"

                Using command As New SqliteCommand(query, connection)
                    command.Parameters.AddWithValue("@name", txtTaskName.Text.Trim())
                    command.Parameters.AddWithValue("@assigned", cmbAssignedTo.Text)
                    command.Parameters.AddWithValue("@deadline", dtpDeadline.Value.ToShortDateString())
                    command.Parameters.AddWithValue("@status", cmbStatus.Text)
                    command.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Task saved successfully!")
            ClearFields()
            LoadTasks()

        Catch ex As Exception
            MessageBox.Show("Unable to save the task: " & ex.Message)
        End Try

    End Sub

    Private Sub btnUpdateTask_Click(sender As Object, e As EventArgs) Handles btnUpdateTask.Click
        If lstTasks.SelectedIndex < 0 OrElse lstTasks.SelectedIndex >= taskIds.Count Then
            MessageBox.Show("Select a task to update.")
            Return
        End If

        If txtTaskName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the task name.")
            Return
        End If

        If cmbAssignedTo.SelectedIndex = -1 Then
            MessageBox.Show("Please select a team member.")
            Return
        End If

        If cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select the task status.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Dim query As String = "UPDATE Tasks SET TaskName = @name, AssignedTo = @assigned, Deadline = @deadline, Status = @status WHERE Id = @id"

                Using command As New SqliteCommand(query, connection)
                    command.Parameters.AddWithValue("@name", txtTaskName.Text.Trim())
                    command.Parameters.AddWithValue("@assigned", cmbAssignedTo.Text)
                    command.Parameters.AddWithValue("@deadline", dtpDeadline.Value.ToShortDateString())
                    command.Parameters.AddWithValue("@status", cmbStatus.Text)
                    command.Parameters.AddWithValue("@id", taskIds(lstTasks.SelectedIndex))

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected task could not be found.")
                        Return
                    End If
                End Using
            End Using

            MessageBox.Show("Task updated successfully!")
            ClearFields()
            LoadTasks()
        Catch ex As Exception
            MessageBox.Show("Unable to update the task: " & ex.Message)
        End Try
    End Sub

    Private Sub lstTasks_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTasks.SelectedIndexChanged
        If lstTasks.SelectedIndex < 0 OrElse lstTasks.SelectedIndex >= taskIds.Count Then
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Using command As New SqliteCommand("SELECT TaskName, AssignedTo, Deadline, Status FROM Tasks WHERE Id = @id", connection)
                    command.Parameters.AddWithValue("@id", taskIds(lstTasks.SelectedIndex))

                    Using reader As SqliteDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            txtTaskName.Text = reader("TaskName").ToString()

                            Dim assignedIndex As Integer = cmbAssignedTo.FindStringExact(reader("AssignedTo").ToString())
                            cmbAssignedTo.SelectedIndex = assignedIndex

                            cmbStatus.SelectedIndex = cmbStatus.FindStringExact(reader("Status").ToString())

                            Dim deadline As Date
                            If Date.TryParse(reader("Deadline").ToString(), deadline) Then
                                dtpDeadline.Value = deadline
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load the selected task: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadMembers()
        cmbAssignedTo.Items.Clear()

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Using command As New SqliteCommand("SELECT MemberName FROM Members ORDER BY MemberName", connection)
                    Using reader As SqliteDataReader = command.ExecuteReader()
                        While reader.Read()
                            cmbAssignedTo.Items.Add(reader("MemberName").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load team members: " & ex.Message)
        End Try

        cmbAssignedTo.SelectedIndex = -1
    End Sub

    Private Sub LoadTasks()
        lstTasks.Items.Clear()
        taskIds.Clear()
        taskDeadlines.Clear()
        taskStatuses.Clear()

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Dim query As String = "SELECT Id, TaskName, AssignedTo, Deadline, Status FROM Tasks ORDER BY Id DESC"

                Using command As New SqliteCommand(query, connection)
                    Using reader As SqliteDataReader = command.ExecuteReader()
                        While reader.Read()
                            taskIds.Add(Convert.ToInt32(reader("Id")))

                            Dim deadline As Date
                            Dim hasDeadline As Boolean = Date.TryParse(reader("Deadline").ToString(), deadline)
                            Dim status As String = reader("Status").ToString()
                            taskDeadlines.Add(If(hasDeadline, CType(deadline.Date, Date?), Nothing))
                            taskStatuses.Add(status)

                            Dim task As String = reader("TaskName").ToString() & " | " &
                                                 reader("AssignedTo").ToString() & " | " &
                                                 reader("Deadline").ToString() & " | " &
                                                 status

                            If IsOverdue(lstTasks.Items.Count) Then
                                task = "[OVERDUE] " & task
                            End If

                            lstTasks.Items.Add(task)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load tasks: " & ex.Message)
        End Try
    End Sub

    Private Function IsOverdue(index As Integer) As Boolean
        Return index >= 0 AndAlso index < taskDeadlines.Count AndAlso
               taskDeadlines(index).HasValue AndAlso
               taskDeadlines(index).Value < Date.Today AndAlso
               Not String.Equals(taskStatuses(index), "Completed", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Sub lstTasks_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstTasks.DrawItem
        e.DrawBackground()

        If e.Index < 0 OrElse e.Index >= lstTasks.Items.Count Then
            Return
        End If

        Dim textColor As Color = lstTasks.ForeColor
        If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
            textColor = SystemColors.HighlightText
        ElseIf IsOverdue(e.Index) Then
            textColor = Color.Firebrick
        End If

        Using textBrush As New SolidBrush(textColor)
            e.Graphics.DrawString(lstTasks.Items(e.Index).ToString(), e.Font, textBrush, e.Bounds)
        End Using

        e.DrawFocusRectangle()
    End Sub

    Private Sub btnDeleteTask_Click(sender As Object, e As EventArgs) Handles btnDeleteTask.Click
        If lstTasks.SelectedIndex < 0 OrElse lstTasks.SelectedIndex >= taskIds.Count Then
            MessageBox.Show("Select a task to delete.")
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete the selected task?",
                           "Confirm Delete",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Using command As New SqliteCommand("DELETE FROM Tasks WHERE Id = @id", connection)
                    command.Parameters.AddWithValue("@id", taskIds(lstTasks.SelectedIndex))

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected task could not be found.")
                        Return
                    End If
                End Using
            End Using

            ClearFields()
            LoadTasks()
            MessageBox.Show("Task deleted successfully.")
        Catch ex As Exception
            MessageBox.Show("Unable to delete the task: " & ex.Message)
        End Try
    End Sub

    Private Sub btnStartTask_Click(sender As Object, e As EventArgs) Handles btnStartTask.Click
        UpdateTaskStatus("In Progress", "Not Started", "Task started.", "Only tasks that have not started can be started.")
    End Sub

    Private Sub btnMarkComplete_Click(sender As Object, e As EventArgs) Handles btnMarkComplete.Click
        UpdateTaskStatus("Completed", "Not Started", "Task marked as complete.", "The selected task is already complete or could not be found.", allowInProgress:=True)
    End Sub

    Private Sub UpdateTaskStatus(newStatus As String,
                                requiredStatus As String,
                                successMessage As String,
                                unchangedMessage As String,
                                Optional allowInProgress As Boolean = False)
        If lstTasks.SelectedIndex < 0 OrElse lstTasks.SelectedIndex >= taskIds.Count Then
            MessageBox.Show("Select a task first.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Dim query As String = "UPDATE Tasks SET Status = @status WHERE Id = @id AND Status = @requiredStatus"
                If allowInProgress Then
                    query = "UPDATE Tasks SET Status = @status WHERE Id = @id AND Status IN (@requiredStatus, 'In Progress')"
                End If

                Using command As New SqliteCommand(query, connection)
                    command.Parameters.AddWithValue("@status", newStatus)
                    command.Parameters.AddWithValue("@requiredStatus", requiredStatus)
                    command.Parameters.AddWithValue("@id", taskIds(lstTasks.SelectedIndex))

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show(unchangedMessage)
                        Return
                    End If
                End Using
            End Using

            ClearFields()
            LoadTasks()
            MessageBox.Show(successMessage)
        Catch ex As Exception
            MessageBox.Show("Unable to update the task status: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        lstTasks.ClearSelected()
        txtTaskName.Clear()
        cmbAssignedTo.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        dtpDeadline.Value = Date.Today
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Me.Close()
    End Sub

    Private Sub Tasks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMembers()
        LoadTasks()
    End Sub

End Class
