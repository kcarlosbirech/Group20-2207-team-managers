<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Members
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblMemberName = New Label()
        txtMemberName = New TextBox()
        lblRegistration = New Label()
        txtRegistration = New TextBox()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblRole = New Label()
        cmbRole = New ComboBox()
        btnAddMember = New Button()
        btnClear = New Button()
        btnback = New Button()
        lstMembers = New ListBox()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(56, 19)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(479, 43)
        lblTitle.TabIndex = 0
        lblTitle.Text = "MANAGE TEAM MEMBERS"
        ' 
        ' lblMemberName
        ' 
        lblMemberName.AutoSize = True
        lblMemberName.Location = New Point(0, 76)
        lblMemberName.Name = "lblMemberName"
        lblMemberName.Size = New Size(135, 25)
        lblMemberName.TabIndex = 1
        lblMemberName.Text = "Member Name:"
        ' 
        ' txtMemberName
        ' 
        txtMemberName.Location = New Point(141, 73)
        txtMemberName.Name = "txtMemberName"
        txtMemberName.Size = New Size(150, 31)
        txtMemberName.TabIndex = 2
        txtMemberName.Text = "leave empty"
        ' 
        ' lblRegistration
        ' 
        lblRegistration.AutoSize = True
        lblRegistration.Location = New Point(0, 121)
        lblRegistration.Name = "lblRegistration"
        lblRegistration.Size = New Size(180, 25)
        lblRegistration.TabIndex = 3
        lblRegistration.Text = "Registration Number:"
        ' 
        ' txtRegistration
        ' 
        txtRegistration.Location = New Point(186, 121)
        txtRegistration.Name = "txtRegistration"
        txtRegistration.Size = New Size(150, 31)
        txtRegistration.TabIndex = 4
        txtRegistration.Text = "leave empty"
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(0, 159)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(128, 25)
        lblEmail.TabIndex = 5
        lblEmail.Text = "Email Address:"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(146, 159)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(150, 31)
        txtEmail.TabIndex = 6
        txtEmail.Text = "leave empty"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(0, 196)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(96, 25)
        lblRole.TabIndex = 7
        lblRole.Text = "Team Role:"
        ' 
        ' cmbRole
        ' 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.FormattingEnabled = True
        cmbRole.Items.AddRange(New Object() {"Project Manager", "", "Developer", "", "Designer", "", "Tester", "", "Team Leader", "", "Member"})
        cmbRole.Location = New Point(109, 196)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(182, 33)
        cmbRole.TabIndex = 8
        ' 
        ' btnAddMember
        ' 
        btnAddMember.Location = New Point(0, 245)
        btnAddMember.Name = "btnAddMember"
        btnAddMember.Size = New Size(112, 34)
        btnAddMember.TabIndex = 9
        btnAddMember.Text = "Add Member"
        btnAddMember.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(118, 245)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(112, 34)
        btnClear.TabIndex = 10
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnback
        ' 
        btnback.Location = New Point(246, 245)
        btnback.Name = "btnback"
        btnback.Size = New Size(112, 34)
        btnback.TabIndex = 11
        btnback.Text = "Back"
        btnback.UseVisualStyleBackColor = True
        ' 
        ' lstMembers
        ' 
        lstMembers.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstMembers.FormattingEnabled = True
        lstMembers.HorizontalScrollbar = True
        lstMembers.Location = New Point(387, 121)
        lstMembers.Name = "lstMembers"
        lstMembers.Size = New Size(180, 144)
        lstMembers.TabIndex = 12
        ' 
        ' Members
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(778, 444)
        Controls.Add(lstMembers)
        Controls.Add(btnback)
        Controls.Add(btnClear)
        Controls.Add(btnAddMember)
        Controls.Add(cmbRole)
        Controls.Add(lblRole)
        Controls.Add(txtEmail)
        Controls.Add(lblEmail)
        Controls.Add(txtRegistration)
        Controls.Add(lblRegistration)
        Controls.Add(txtMemberName)
        Controls.Add(lblMemberName)
        Controls.Add(lblTitle)
        Name = "Members"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Manage team members"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblMemberName As Label
    Friend WithEvents txtMemberName As TextBox
    Friend WithEvents lblRegistration As Label
    Friend WithEvents txtRegistration As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblRole As Label
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents btnAddMember As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnback As Button
    Friend WithEvents lstMembers As ListBox
End Class
