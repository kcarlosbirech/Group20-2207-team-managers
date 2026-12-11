Public Class Deadlines

    Private Sub btnAddDeadline_Click(sender As Object, e As EventArgs) Handles btnAddDeadline.Click

        If txtProjectName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the project name.")

        ElseIf txtDescription.Text.Trim() = "" Then
            MessageBox.Show("Please enter the description.")

        ElseIf txtResponsible.Text.Trim() = "" Then
            MessageBox.Show("Please enter the responsible person.")

        Else
            Dim deadlineDetails As String = txtProjectName.Text & " | " &
                                            txtDescription.Text & " | " &
                                            dtpDeadline.Value.ToShortDateString() & " | " &
                                            txtResponsible.Text

            ProjectData.Deadlines.Add(deadlineDetails)

            lstDeadlines.Items.Add(deadlineDetails)

            MessageBox.Show("Deadline added successfully!")

            txtProjectName.Clear()
            txtDescription.Clear()
            txtResponsible.Clear()
            dtpDeadline.Value = Date.Today

        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtProjectName.Clear()
        txtDescription.Clear()
        txtResponsible.Clear()
        dtpDeadline.Value = Date.Today

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

    Private Sub Deadlines_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstDeadlines.Items.Clear()

        For Each deadline As String In ProjectData.Deadlines
            lstDeadlines.Items.Add(deadline)
        Next

    End Sub

End Class