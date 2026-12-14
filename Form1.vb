
Public Class Form1

    Private databaseReady As Boolean
    Private setupMode As Boolean

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Team Project Management System"
        txtpassword.UseSystemPasswordChar = True
        txtconfirmPassword.UseSystemPasswordChar = True

        Try
            Database.InitializeDatabase()
            databaseReady = True
            setupMode = Not AuthService.HasAccounts()
            UpdateAuthenticationMode()
        Catch ex As Exception
            btnlogin.Enabled = False
            MessageBox.Show("Database initialization failed: " & ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateAuthenticationMode()
        lblConfirmPassword.Visible = setupMode
        txtconfirmPassword.Visible = setupMode
        btnlogin.Text = If(setupMode, "Create Administrator", "Login")
        txtusername.Clear()
        txtpassword.Clear()
        txtconfirmPassword.Clear()
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        If Not databaseReady Then
            Return
        End If

        Dim usernameValue As String = txtusername.Text.Trim()
        If usernameValue = "" OrElse txtpassword.Text = "" Then
            MessageBox.Show("Please enter your username and password.")
            Return
        End If

        Try
            If setupMode Then
                If txtconfirmPassword.Text = "" Then
                    MessageBox.Show("Please confirm the administrator password.")
                    Return
                End If

                If Not String.Equals(txtpassword.Text, txtconfirmPassword.Text, StringComparison.Ordinal) Then
                    MessageBox.Show("The passwords do not match.")
                    Return
                End If

                AuthService.CreateFirstAdministrator(usernameValue, txtpassword.Text)
                setupMode = False
                UpdateAuthenticationMode()
                MessageBox.Show("Administrator account created. Sign in with your new credentials.",
                                "Setup Complete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                Return
            End If

            If Not AuthService.Authenticate(usernameValue, txtpassword.Text) Then
                MessageBox.Show("Invalid username or password.",
                                "Sign-in Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
                Return
            End If

            Dim dashboardForm As New Dashboard()
            dashboardForm.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Authentication failed: " & ex.Message,
                            "Authentication Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Me.Close()
    End Sub

End Class
