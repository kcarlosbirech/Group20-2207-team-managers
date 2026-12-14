
Imports Microsoft.Data.Sqlite

Public Class Deadlines

    Private Sub btnAddDeadline_Click(sender As Object, e As EventArgs) Handles btnAddDeadline.Click

        If txtProjectName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project name.")
            Return
        End If

        If txtDescription.Text.Trim() = "" Then
            MessageBox.Show("Please enter the description.")
            Return
        End If

        If txtResponsible.Text.Trim() = "" Then
            MessageBox.Show("Please enter the responsible person.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String = "INSERT INTO Deadlines (ProjectName, Description, DeadlineDate, Responsible) VALUES (@project, @description, @date, @responsible)"

                Using command As New SqliteCommand(query, connection)

                    command.Parameters.AddWithValue("@project", txtProjectName.Text.Trim())
                    command.Parameters.AddWithValue("@description", txtDescription.Text.Trim())
                    command.Parameters.AddWithValue("@date", dtpDeadline.Value.ToShortDateString())
                    command.Parameters.AddWithValue("@responsible", txtResponsible.Text.Trim())

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Deadline saved successfully!")

            txtProjectName.Clear()
            txtDescription.Clear()
            txtResponsible.Clear()
            dtpDeadline.Value = Date.Today

            LoadDeadlines()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub LoadDeadlines()

        lstDeadlines.Items.Clear()

        Using connection As SqliteConnection = Database.GetConnection()

            connection.Open()

            Dim query As String = "SELECT ProjectName, Description, DeadlineDate, Responsible FROM Deadlines"

            Using command As New SqliteCommand(query, connection)

                Using reader As SqliteDataReader = command.ExecuteReader()

                    While reader.Read()

                        Dim deadline As String = reader("ProjectName").ToString() & " | " &
                                                 reader("Description").ToString() & " | " &
                                                 reader("DeadlineDate").ToString() & " | " &
                                                 reader("Responsible").ToString()

                        lstDeadlines.Items.Add(deadline)

                    End While

                End Using

            End Using

        End Using

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtProjectName.Clear()
        txtDescription.Clear()
        txtResponsible.Clear()
        dtpDeadline.Value = Date.Today

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub Deadlines_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDeadlines()
    End Sub

End Class
