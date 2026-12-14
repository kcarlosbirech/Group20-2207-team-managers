<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        title = New Label()
        lblTaskSummary = New Label()
        progressTaskCompletion = New ProgressBar()
        btnmembers = New Button()
        btntask = New Button()
        btnprojects = New Button()
        btndeadlines = New Button()
        btnreports = New Button()
        btnlogout = New Button()
        SuspendLayout()
        ' 
        ' title
        ' 
        title.AutoSize = True
        title.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        title.Location = New Point(12, 29)
        title.Name = "title"
        title.Size = New Size(727, 43)
        title.TabIndex = 0
        title.Text = "TEAM PROJECT MANAGEMENT SYSTEM"
        ' 
        ' lblTaskSummary
        '
        lblTaskSummary.AutoSize = True
        lblTaskSummary.Location = New Point(64, 370)
        lblTaskSummary.Name = "lblTaskSummary"
        lblTaskSummary.Size = New Size(345, 25)
        lblTaskSummary.TabIndex = 7
        lblTaskSummary.Text = "Tasks: 0 total  |  0 in progress  |  0 completed  |  0 overdue"
        '
        ' progressTaskCompletion
        '
        progressTaskCompletion.Location = New Point(64, 400)
        progressTaskCompletion.Name = "progressTaskCompletion"
        progressTaskCompletion.Size = New Size(595, 23)
        progressTaskCompletion.TabIndex = 8
        '
        ' btnmembers
        ' 
        btnmembers.BackColor = Color.LightBlue
        btnmembers.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnmembers.Location = New Point(64, 90)
        btnmembers.Name = "btnmembers"
        btnmembers.Size = New Size(150, 45)
        btnmembers.TabIndex = 1
        btnmembers.Text = "Team members"
        btnmembers.UseVisualStyleBackColor = False
        ' 
        ' btntask
        ' 
        btntask.BackColor = Color.LightGreen
        btntask.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btntask.Location = New Point(509, 90)
        btntask.Name = "btntask"
        btntask.Size = New Size(150, 45)
        btntask.TabIndex = 2
        btntask.Text = "Manage task"
        btntask.UseVisualStyleBackColor = False
        ' 
        ' btnprojects
        ' 
        btnprojects.BackColor = Color.LightSkyBlue
        btnprojects.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnprojects.Location = New Point(73, 188)
        btnprojects.Name = "btnprojects"
        btnprojects.Size = New Size(150, 45)
        btnprojects.TabIndex = 3
        btnprojects.Text = "Projects"
        btnprojects.UseVisualStyleBackColor = False
        ' 
        ' btndeadlines
        ' 
        btndeadlines.BackColor = Color.Khaki
        btndeadlines.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btndeadlines.Location = New Point(509, 188)
        btndeadlines.Name = "btndeadlines"
        btndeadlines.Size = New Size(150, 45)
        btndeadlines.TabIndex = 4
        btndeadlines.Text = "Deadlines"
        btndeadlines.UseVisualStyleBackColor = False
        ' 
        ' btnreports
        ' 
        btnreports.BackColor = Color.LightGray
        btnreports.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnreports.Location = New Point(73, 298)
        btnreports.Name = "btnreports"
        btnreports.Size = New Size(150, 45)
        btnreports.TabIndex = 5
        btnreports.Text = "Reports"
        btnreports.UseVisualStyleBackColor = False
        ' 
        ' btnlogout
        ' 
        btnlogout.BackColor = Color.IndianRed
        btnlogout.Font = New Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnlogout.Location = New Point(509, 298)
        btnlogout.Name = "btnlogout"
        btnlogout.Size = New Size(150, 45)
        btnlogout.TabIndex = 6
        btnlogout.Text = "Logout"
        btnlogout.UseVisualStyleBackColor = False
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(800, 450)
        Controls.Add(progressTaskCompletion)
        Controls.Add(lblTaskSummary)
        Controls.Add(btnlogout)
        Controls.Add(btnreports)
        Controls.Add(btndeadlines)
        Controls.Add(btnprojects)
        Controls.Add(btntask)
        Controls.Add(btnmembers)
        Controls.Add(title)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Team Project Management Dashboard"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents title As Label
    Friend WithEvents lblTaskSummary As Label
    Friend WithEvents progressTaskCompletion As ProgressBar
    Friend WithEvents btnmembers As Button
    Friend WithEvents btntask As Button
    Friend WithEvents btnprojects As Button
    Friend WithEvents btndeadlines As Button
    Friend WithEvents btnreports As Button
    Friend WithEvents btnlogout As Button
End Class
