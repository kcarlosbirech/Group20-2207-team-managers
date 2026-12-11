Public Class Dashboard
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles title.Click

    End Sub

    Private Sub btnreports_Click(sender As Object, e As EventArgs) Handles btnreports.Click

    End Sub
    Private Sub btnprojects_Click(sender As Object, e As EventArgs) Handles btnprojects.Click
        MessageBox.Show("Button is working!")
    End Sub
    Private Sub btnMembers_Click(sender As Object, e As EventArgs) Handles btnmembers.Click

        MessageBox.Show("Team Members section opened!")

    End Sub

    Private Sub btntask_Click(sender As Object, e As EventArgs) Handles btntask.Click

    End Sub

    Private Sub btndeadlines_Click(sender As Object, e As EventArgs) Handles btndeadlines.Click

    End Sub
End Class