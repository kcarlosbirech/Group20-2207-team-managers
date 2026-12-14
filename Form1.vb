
Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Team Project Management System"
        txtpassword.PasswordChar = "*"c

        Try
            Database.InitializeDatabase()
        Catch ex As Exception
            MessageBox.Show("Database initialization failed: " & ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click

        If txtusername.Text.Trim() = "" OrElse txtpassword.Text = "" Then

            MessageBox.Show("Please enter your username and password.")

        ElseIf txtusername.Text.Trim() = "admin" AndAlso txtpassword.Text = "1234" Then

            MessageBox.Show("Login successful!")

            Dim dashboardForm As New Dashboard()
            dashboardForm.Show()
            Me.Hide()

        Else

            MessageBox.Show("Invalid username or password.")

        End If

    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Me.Close()
    End Sub

End Class
