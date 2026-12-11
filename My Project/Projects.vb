Public Class Projects

    Private Sub btnAddProject_Click(sender As Object, e As EventArgs) Handles btnAddProject.Click

        If Txtprojectname.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project name.")

        ElseIf txtDescription.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project description.")

        Else
            Dim projectDetails As String = Txtprojectname.Text & " - " & txtDescription.Text

            ProjectData.Projects.Add(projectDetails)



            lstProjects.Items.Add(projectDetails)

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

    Private Sub Projects_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstProjects.Items.Clear()

        For Each project As String In ProjectData.Projects
            lstProjects.Items.Add(project)
        Next

    End Sub

End Class