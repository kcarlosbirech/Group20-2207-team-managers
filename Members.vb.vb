Public Class Members

    Private Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click

        If txtMemberName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the member name.")

        ElseIf txtRegistration.Text.Trim() = "" Then
            MessageBox.Show("Please enter the registration number.")

        ElseIf txtEmail.Text.Trim() = "" Then
            MessageBox.Show("Please enter the email address.")

        ElseIf cmbRole.SelectedIndex = -1 Then
            MessageBox.Show("Please select the team role.")

        Else
            Dim memberDetails As String = txtMemberName.Text & " | " &
                                          txtRegistration.Text & " | " &
                                          txtEmail.Text & " | " &
                                          cmbRole.Text

            lstMembers.Items.Add(memberDetails)

            MessageBox.Show("Team member added successfully!")

            txtMemberName.Clear()
            txtRegistration.Clear()
            txtEmail.Clear()
            cmbRole.SelectedIndex = -1

        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtMemberName.Clear()
        txtRegistration.Clear()
        txtEmail.Clear()
        cmbRole.SelectedIndex = -1

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnback.Click

        Me.Close()

    End Sub

End Class