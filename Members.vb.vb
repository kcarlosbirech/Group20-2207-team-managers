
Imports Microsoft.Data.Sqlite
Imports System.Net.Mail

Public Class Members

    Private Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click
        Dim memberName As String = txtMemberName.Text.Trim()
        Dim registration As String = txtRegistration.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()

        If memberName = "" Then
            MessageBox.Show("Please enter the member name.")
            Return
        End If

        If registration = "" Then
            MessageBox.Show("Please enter the registration number.")
            Return
        End If

        If email = "" Then
            MessageBox.Show("Please enter the email address.")
            Return
        End If

        Try
            Dim parsedEmail As New MailAddress(email)
            If Not String.Equals(parsedEmail.Address, email, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("Please enter a valid email address.")
                Return
            End If
        Catch ex As FormatException
            MessageBox.Show("Please enter a valid email address.")
            Return
        End Try

        If cmbRole.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(cmbRole.Text) Then
            MessageBox.Show("Please select the team role.")
            Return
        End If

        Try
            Using connection As SqliteConnection = Database.GetConnection()
                connection.Open()

                Using duplicateCommand As New SqliteCommand(
                    "SELECT EXISTS(SELECT 1 FROM Members WHERE Registration = @registration COLLATE NOCASE), " &
                    "EXISTS(SELECT 1 FROM Members WHERE Email = @email COLLATE NOCASE)", connection)
                    duplicateCommand.Parameters.AddWithValue("@registration", registration)
                    duplicateCommand.Parameters.AddWithValue("@email", email)

                    Using reader As SqliteDataReader = duplicateCommand.ExecuteReader()
                        If reader.Read() Then
                            If Convert.ToInt32(reader(0)) = 1 Then
                                MessageBox.Show("A team member with this registration number already exists.")
                                Return
                            End If

                            If Convert.ToInt32(reader(1)) = 1 Then
                                MessageBox.Show("A team member with this email address already exists.")
                                Return
                            End If
                        End If
                    End Using
                End Using

                Dim query As String = "INSERT INTO Members (MemberName, Registration, Email, Role) VALUES (@name, @registration, @email, @role)"

                Using command As New SqliteCommand(query, connection)
                    command.Parameters.AddWithValue("@name", memberName)
                    command.Parameters.AddWithValue("@registration", registration)
                    command.Parameters.AddWithValue("@email", email)
                    command.Parameters.AddWithValue("@role", cmbRole.Text)
                    command.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Team member saved successfully!")
            ClearFields()
            LoadMembers()
        Catch ex As Exception
            MessageBox.Show("Unable to save the team member: " & ex.Message)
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

    Private Sub ClearFields()
        txtMemberName.Clear()
        txtRegistration.Clear()
        txtEmail.Clear()
        cmbRole.SelectedIndex = -1
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Me.Close()
    End Sub

    Private Sub Members_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMembers()
    End Sub

End Class
