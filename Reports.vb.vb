Public Class Reports

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

        lblTotalProjects.Text = "Total Projects: 0"
        lblTotalTasks.Text = "Total Tasks: 0"
        lblCompletedTasks.Text = "Completed Tasks: 0"
        lblTotalMembers.Text = "Total Team Members: 0"

        MessageBox.Show("Report refreshed successfully!")

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

End Class