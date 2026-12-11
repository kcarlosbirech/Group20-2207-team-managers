Public Class Reports

    Private Sub RefreshReport()

        lblTotalProjects.Text = "Total Projects: " & ProjectData.Projects.Count.ToString()

        lblTotalTasks.Text = "Total Tasks: " & ProjectData.Tasks.Count.ToString()

        Dim completedCount As Integer = 0

        For Each task As String In ProjectData.Tasks

            If task.Contains("Completed") Then
                completedCount += 1
            End If

        Next

        lblCompletedTasks.Text = "Completed Tasks: " & completedCount.ToString()

        lblTotalMembers.Text = "Total Team Members: " & ProjectData.Members.Count.ToString()

    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

        RefreshReport()

        MessageBox.Show("Report refreshed successfully!")

    End Sub

    Private Sub Reports_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        RefreshReport()

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

End Class