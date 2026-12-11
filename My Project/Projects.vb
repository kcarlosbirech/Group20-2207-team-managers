
Public Class Projects

    Private Sub btnAddProject_Click(sender As Object, e As EventArgs) Handles btnAddProject.Click

        If Txtprojectname.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project name.")

        ElseIf txtDescription.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project description.")

        Else
            lstProjects.Items.Add(Txtprojectname.Text & " - " & txtDescription.Text)
            MessageBox.Show("Project added successfully!")

            Txtprojectname.Clear()
            txtDescription.Clear()
        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        Txtprojectname.Clear()
        txtDescription.Clear()

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

End Class
