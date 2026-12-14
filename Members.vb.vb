
Imports Microsoft.Data.Sqlite

Public Class Members

    Private Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click

        If txtMemberName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the member name.")
            Return
        End If

        If txtRegistration.Text.Trim() = "" Then
            MessageBox.Show("Please enter the registration number.")
            Return
        End If

        If txtEmail.Text.Trim() = "" Then
            MessageBox.Show("Please enter the email address.")
            Return
        End If

        If cmbRole.SelectedIndex = -1 Then
            MessageBox.Show("Please select the team role.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()

                connection.Open()

                Dim query As String = "INSERT INTO Members (MemberName, Registration, Email, Role) VALUES (@name, @registration, @email, @role)"

                Using command As New SqliteCommand(query, connection)

                    command.Parameters.AddWithValue("@name", txtMemberName.Text.Trim())
                    command.Parameters.AddWithValue("@registration", txtRegistration.Text.Trim())
                    command.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    command.Parameters.AddWithValue("@role", cmbRole.Text)

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Team member saved successfully!")

            txtMemberName.Clear()
            txtRegistration.Clear()
            txtEmail.Clear()
            cmbRole.SelectedIndex = -1

            LoadMembers()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub LoadMembers()

        lstMembers.Items.Clear()

        Using connection As SqliteConnection = Database.GetConnection()

            connection.Open()

            Dim query As String = "SELECT MemberName, Registration, Email, Role FROM Members"

            Using command As New SqliteCommand(query, connection)

                Using reader As SqliteDataReader = command.ExecuteReader()

                    While reader.Read()

                        Dim member As String = reader("MemberName").ToString() & " | " &
                                               reader("Registration").ToString() & " | " &
                                               reader("Email").ToString() & " | " &
                                               reader("Role").ToString()

                        lstMembers.Items.Add(member)

                    End While

                End Using

            End Using

        End Using

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtMemberName.Clear()
        txtRegistration.Clear()
        txtEmail.Clear()
        cmbRole.SelectedIndex = -1

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Me.Close()
    End Sub

    Private Sub Members_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMembers()
    End Sub

End Class
