
Imports Microsoft.Data.Sqlite

Public Class Projects

    Private projectIds As New List(Of Integer)
    Private selectedProjectId As Integer = -1

    ' FORM LOAD

    Private Sub Projects_Load(sender As Object,
        e As EventArgs) Handles MyBase.Load

        LoadProjects()

    End Sub

    ' ADD PROJECT

    Private Sub btnAddProject_Click(sender As Object,
        e As EventArgs) Handles btnAddProject.Click

        If Txtprojectname.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project name.")
            Return
        End If

        If txtDescription.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project description.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String =
                    "INSERT INTO Projects (ProjectName, Description) " &
                    "VALUES (@name, @description)"

                Using command As New SqliteCommand(query, connection)

                    command.Parameters.AddWithValue(
                        "@name", Txtprojectname.Text.Trim())

                    command.Parameters.AddWithValue(
                        "@description", txtDescription.Text.Trim())

                    command.ExecuteNonQuery()

                End Using
            End Using

            MessageBox.Show("Project saved successfully!",
                "Success", MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            ClearFields()
            LoadProjects()

        Catch ex As Exception

            MessageBox.Show("Unable to save project: " & ex.Message)

        End Try

    End Sub

    ' LOAD PROJECTS

    Private Sub LoadProjects()

        lstProjects.Items.Clear()
        projectIds.Clear()
        selectedProjectId = -1

        Try
            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String =
                    "SELECT Id, ProjectName, Description " &
                    "FROM Projects ORDER BY Id DESC"

                Using command As New SqliteCommand(query, connection)

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        While reader.Read()

                            projectIds.Add(
                                Convert.ToInt32(reader("Id")))

                            Dim projectDetails As String =
                                reader("ProjectName").ToString() &
                                " - " &
                                reader("Description").ToString()

                            lstProjects.Items.Add(projectDetails)

                        End While

                    End Using
                End Using
            End Using

        Catch ex As Exception

            MessageBox.Show("Unable to load projects: " & ex.Message)

        End Try

    End Sub

    ' SELECT PROJECT

    Private Sub lstProjects_SelectedIndexChanged(
        sender As Object,
        e As EventArgs) Handles lstProjects.SelectedIndexChanged

        If lstProjects.SelectedIndex < 0 Then
            selectedProjectId = -1
            Return
        End If

        selectedProjectId = projectIds(lstProjects.SelectedIndex)

        Try
            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String =
                    "SELECT ProjectName, Description " &
                    "FROM Projects WHERE Id = @id"

                Using command As New SqliteCommand(query, connection)

                    command.Parameters.AddWithValue(
                        "@id", selectedProjectId)

                    Using reader As SqliteDataReader = command.ExecuteReader()

                        If reader.Read() Then

                            Txtprojectname.Text =
                                reader("ProjectName").ToString()

                            txtDescription.Text =
                                reader("Description").ToString()

                        End If

                    End Using
                End Using
            End Using

        Catch ex As Exception

            MessageBox.Show("Unable to select project: " & ex.Message)

        End Try

    End Sub

    ' EDIT PROJECT

    Private Sub btnEditProject_Click(sender As Object,
        e As EventArgs) Handles btnEditProject.Click

        If selectedProjectId = -1 Then
            MessageBox.Show("Please select a project to edit.")
            Return
        End If

        If Txtprojectname.Text.Trim() = "" OrElse
           txtDescription.Text.Trim() = "" Then

            MessageBox.Show("Enter the project name and description.")
            Return

        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String =
                    "UPDATE Projects SET ProjectName = @name, " &
                    "Description = @description WHERE Id = @id"

                Using command As New SqliteCommand(query, connection)

                    command.Parameters.AddWithValue(
                        "@name", Txtprojectname.Text.Trim())

                    command.Parameters.AddWithValue(
                        "@description", txtDescription.Text.Trim())

                    command.Parameters.AddWithValue(
                        "@id", selectedProjectId)

                    command.ExecuteNonQuery()

                End Using
            End Using

            MessageBox.Show("Project updated successfully!")

            ClearFields()
            LoadProjects()

        Catch ex As Exception

            MessageBox.Show("Unable to update project: " & ex.Message)

        End Try

    End Sub

    ' DELETE PROJECT

    Private Sub btnDeleteProject_Click(sender As Object,
        e As EventArgs) Handles btnDeleteProject.Click

        If selectedProjectId = -1 Then
            MessageBox.Show("Please select a project to delete.")
            Return
        End If

        If MessageBox.Show(
            "Are you sure you want to delete this project?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) = DialogResult.Yes Then

            Try
                Using connection As SqliteConnection = Database.GetConnection()

                    connection.Open()

                    Dim query As String =
                        "DELETE FROM Projects WHERE Id = @id"

                    Using command As New SqliteCommand(query, connection)

                        command.Parameters.AddWithValue(
                            "@id", selectedProjectId)

                        command.ExecuteNonQuery()

                    End Using
                End Using

                MessageBox.Show("Project deleted successfully!")

                ClearFields()
                LoadProjects()

            Catch ex As Exception

                MessageBox.Show("Unable to delete project: " & ex.Message)

            End Try

        End If

    End Sub

    ' CLEAR FIELDS

    Private Sub ClearFields()

        Txtprojectname.Clear()
        txtDescription.Clear()

        selectedProjectId = -1
        lstProjects.ClearSelected()

    End Sub

    Private Sub btnClear_Click(sender As Object,
        e As EventArgs) Handles btnClear.Click

        ClearFields()

    End Sub

    ' BACK BUTTON

    Private Sub btnBack_Click(sender As Object,
        e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

End Class
