Public Class Dashboard

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles title.Click

    End Sub

    Private Sub btnprojects_Click(sender As Object, e As EventArgs) Handles btnprojects.Click

        Dim projectForm As New Projects()
        projectForm.ShowDialog()

    End Sub

    Private Sub btnMembers_Click(sender As Object, e As EventArgs) Handles btnmembers.Click

        Dim memberForm As New Members()
        memberForm.ShowDialog()

    End Sub



    Private Sub btnreports_Click(sender As Object, e As EventArgs) Handles btnreports.Click

        Dim reportForm As New Reports()
        reportForm.ShowDialog()

    End Sub

    Private Sub btntask_Click(sender As Object, e As EventArgs) Handles btntask.Click

        Dim taskForm As New Tasks()
        taskForm.ShowDialog()

    End Sub

    Private Sub btndeadlines_Click(sender As Object, e As EventArgs) Handles btndeadlines.Click

        Dim deadlineForm As New Deadlines()
        deadlineForm.ShowDialog()

    End Sub

End Class