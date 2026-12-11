Public Class Tasks

    Private Sub btnAddTask_Click(sender As Object, e As EventArgs) Handles btnAddTask.Click

        If txtTaskName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the task name.")

        ElseIf txtAssignedTo.Text.Trim() = "" Then
            MessageBox.Show("Please enter the assigned team member.")

        ElseIf cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select the task status.")

        Else
            Dim taskDetails As String = txtTaskName.Text & " | " &
                                       txtAssignedTo.Text & " | " &
                                       dtpDeadline.Value.ToShortDateString() & " | " &
                                       cmbStatus.Text

            ProjectData.Tasks.Add(taskDetails)

            lstTasks.Items.Add(taskDetails)

            MessageBox.Show("Task added successfully!")

            txtTaskName.Clear()
            txtAssignedTo.Clear()
            cmbStatus.SelectedIndex = -1
            dtpDeadline.Value = Date.Today

        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtTaskName.Clear()
        txtAssignedTo.Clear()
        cmbStatus.SelectedIndex = -1
        dtpDeadline.Value = Date.Today

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnback.Click

        Me.Close()

    End Sub

    Private Sub Tasks_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstTasks.Items.Clear()

        For Each task As String In ProjectData.Tasks
            lstTasks.Items.Add(task)
        Next

    End Sub

End Class