<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reports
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
        lblProjectSummary = New Label()
        lblTotalProjects = New Label()
        lblTaskSummary = New Label()
        lblTotalTasks = New Label()
        lblCompletedTasks = New Label()
        lblMemberSummary = New Label()
        lblTotalMembers = New Label()
        dgvProjectProgress = New DataGridView()
        btnRefresh = New Button()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(157, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(375, 43)
        lblTitle.TabIndex = 0
        lblTitle.Text = "PROJECT REPORTS"
        ' 
        ' lblProjectSummary
        ' 
        lblProjectSummary.AutoSize = True
        lblProjectSummary.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblProjectSummary.Location = New Point(12, 80)
        lblProjectSummary.Name = "lblProjectSummary"
        lblProjectSummary.Size = New Size(247, 32)
        lblProjectSummary.TabIndex = 1
        lblProjectSummary.Text = "PROJECT SUMMARY"
        ' 
        ' lblTotalProjects
        ' 
        lblTotalProjects.AutoSize = True
        lblTotalProjects.Location = New Point(28, 129)
        lblTotalProjects.Name = "lblTotalProjects"
        lblTotalProjects.Size = New Size(135, 25)
        lblTotalProjects.TabIndex = 2
        lblTotalProjects.Text = "Total Projects: 0"
        ' 
        ' lblTaskSummary
        ' 
        lblTaskSummary.AutoSize = True
        lblTaskSummary.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTaskSummary.Location = New Point(12, 203)
        lblTaskSummary.Name = "lblTaskSummary"
        lblTaskSummary.Size = New Size(203, 32)
        lblTaskSummary.TabIndex = 3
        lblTaskSummary.Text = "TASK SUMMARY"
        ' 
        ' lblTotalTasks
        ' 
        lblTotalTasks.AutoSize = True
        lblTotalTasks.Location = New Point(28, 163)
        lblTotalTasks.Name = "lblTotalTasks"
        lblTotalTasks.Size = New Size(114, 25)
        lblTotalTasks.TabIndex = 4
        lblTotalTasks.Text = "Total Tasks: 0"
        ' 
        ' lblCompletedTasks
        ' 
        lblCompletedTasks.AutoSize = True
        lblCompletedTasks.Location = New Point(28, 250)
        lblCompletedTasks.Name = "lblCompletedTasks"
        lblCompletedTasks.Size = New Size(165, 25)
        lblCompletedTasks.TabIndex = 5
        lblCompletedTasks.Text = "Completed Tasks: 0"
        ' 
        ' lblMemberSummary
        ' 
        lblMemberSummary.AutoSize = True
        lblMemberSummary.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMemberSummary.Location = New Point(12, 299)
        lblMemberSummary.Name = "lblMemberSummary"
        lblMemberSummary.Size = New Size(335, 32)
        lblMemberSummary.TabIndex = 6
        lblMemberSummary.Text = "TEAM MEMBERS SUMMARY"
        ' 
        ' lblTotalMembers
        ' 
        lblTotalMembers.AutoSize = True
        lblTotalMembers.Location = New Point(28, 341)
        lblTotalMembers.Name = "lblTotalMembers"
        lblTotalMembers.Size = New Size(194, 25)
        lblTotalMembers.TabIndex = 7
        lblTotalMembers.Text = "Total Team Members: 0"
        ' 
        ' dgvProjectProgress
        '
        dgvProjectProgress.AllowUserToAddRows = False
        dgvProjectProgress.AllowUserToDeleteRows = False
        dgvProjectProgress.AllowUserToResizeRows = False
        dgvProjectProgress.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvProjectProgress.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProjectProgress.Location = New Point(360, 80)
        dgvProjectProgress.Name = "dgvProjectProgress"
        dgvProjectProgress.ReadOnly = True
        dgvProjectProgress.RowHeadersVisible = False
        dgvProjectProgress.Size = New Size(520, 275)
        dgvProjectProgress.TabIndex = 8
        '
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(30, 369)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(112, 34)
        btnRefresh.TabIndex = 9
        btnRefresh.Text = "Refresh Report"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(157, 369)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(112, 34)
        btnBack.TabIndex = 10
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' Reports
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 444)
        Controls.Add(dgvProjectProgress)
        Controls.Add(btnBack)
        Controls.Add(btnRefresh)
        Controls.Add(lblTotalMembers)
        Controls.Add(lblMemberSummary)
        Controls.Add(lblCompletedTasks)
        Controls.Add(lblTotalTasks)
        Controls.Add(lblTaskSummary)
        Controls.Add(lblTotalProjects)
        Controls.Add(lblProjectSummary)
        Controls.Add(lblTitle)
        Name = "Reports"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Project Reports"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblProjectSummary As Label
    Friend WithEvents lblTotalProjects As Label
    Friend WithEvents lblTaskSummary As Label
    Friend WithEvents lblTotalTasks As Label
    Friend WithEvents lblCompletedTasks As Label
    Friend WithEvents lblMemberSummary As Label
    Friend WithEvents lblTotalMembers As Label
    Friend WithEvents dgvProjectProgress As DataGridView
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnBack As Button
End Class
