
Imports Microsoft.Data.Sqlite

Public Class Reports

    Private Function RefreshReport() As Boolean
        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                lblTotalProjects.Text = "Total Projects: " & GetCount(connection, "Projects").ToString()
                lblTotalTasks.Text = "Total Tasks: " & GetCount(connection, "Tasks").ToString()
                lblTotalMembers.Text = "Total Team Members: " & GetCount(connection, "Members").ToString()
                lblCompletedTasks.Text = "Completed Tasks: " & GetCompletedTasks(connection).ToString()
                LoadProjectProgress(connection)
            End Using

            Return True
        Catch ex As Exception
            MessageBox.Show("Unable to refresh reports: " & ex.Message,
                            "Report Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub LoadProjectProgress(connection As SqliteConnection)
        Dim progress As New DataTable()
        progress.Columns.Add("Project", GetType(String))
        progress.Columns.Add("Total", GetType(Integer))
        progress.Columns.Add("Not Started", GetType(Integer))
        progress.Columns.Add("In Progress", GetType(Integer))
        progress.Columns.Add("Completed", GetType(Integer))
        progress.Columns.Add("Overdue", GetType(Integer))

        Dim projectRows As New Dictionary(Of Integer, DataRow)()
        Dim query As String = "SELECT Projects.Id, Projects.ProjectName, Tasks.Id AS TaskId, Tasks.Status, Tasks.Deadline " &
                              "FROM Projects LEFT JOIN Tasks ON Tasks.ProjectId = Projects.Id " &
                              "ORDER BY Projects.ProjectName, Tasks.Id"

        Using command As New SqliteCommand(query, connection)
            Using reader As SqliteDataReader = command.ExecuteReader()
                While reader.Read()
                    Dim projectId As Integer = Convert.ToInt32(reader("Id"))
                    Dim projectRow As DataRow = Nothing

                    If Not projectRows.TryGetValue(projectId, projectRow) Then
                        projectRow = progress.NewRow()
                        projectRow("Project") = reader("ProjectName").ToString()
                        projectRow("Total") = 0
                        projectRow("Not Started") = 0
                        projectRow("In Progress") = 0
                        projectRow("Completed") = 0
                        projectRow("Overdue") = 0
                        progress.Rows.Add(projectRow)
                        projectRows.Add(projectId, projectRow)
                    End If

                    If reader.IsDBNull(reader.GetOrdinal("TaskId")) Then
                        Continue While
                    End If

                    projectRow("Total") = Convert.ToInt32(projectRow("Total")) + 1
                    Dim status As String = reader("Status").ToString()

                    If String.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) Then
                        projectRow("Completed") = Convert.ToInt32(projectRow("Completed")) + 1
                    ElseIf String.Equals(status, "In Progress", StringComparison.OrdinalIgnoreCase) Then
                        projectRow("In Progress") = Convert.ToInt32(projectRow("In Progress")) + 1
                    ElseIf String.Equals(status, "Not Started", StringComparison.OrdinalIgnoreCase) Then
                        projectRow("Not Started") = Convert.ToInt32(projectRow("Not Started")) + 1
                    End If

                    Dim deadline As Date
                    If Not String.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) AndAlso
                       Date.TryParse(reader("Deadline").ToString(), deadline) AndAlso
                       deadline.Date < Date.Today Then
                        projectRow("Overdue") = Convert.ToInt32(projectRow("Overdue")) + 1
                    End If
                End While
            End Using
        End Using

        dgvProjectProgress.DataSource = progress
        dgvProjectProgress.Columns("Project").Width = 135
        dgvProjectProgress.Columns("Total").Width = 55
        dgvProjectProgress.Columns("Not Started").Width = 85
        dgvProjectProgress.Columns("In Progress").Width = 85
        dgvProjectProgress.Columns("Completed").Width = 80
        dgvProjectProgress.Columns("Overdue").Width = 70
    End Sub

    Private Function GetCount(connection As SqliteConnection, tableName As String) As Integer

        Dim query As String = "SELECT COUNT(*) FROM " & tableName

        Using command As New SqliteCommand(query, connection)
            Return Convert.ToInt32(command.ExecuteScalar())
        End Using

    End Function

    Private Function GetCompletedTasks(connection As SqliteConnection) As Integer

        Dim query As String = "SELECT COUNT(*) FROM Tasks WHERE Status = @status"

        Using command As New SqliteCommand(query, connection)

            command.Parameters.AddWithValue("@status", "Completed")

            Return Convert.ToInt32(command.ExecuteScalar())

        End Using

    End Function

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

        If RefreshReport() Then
            MessageBox.Show("Report refreshed successfully!")
        End If

    End Sub

    Private Sub Reports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshReport()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

End Class
