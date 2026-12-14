<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Tasks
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
        taskname = New Label()
        Label2 = New Label()
        txtTaskName = New TextBox()
        lblProject = New Label()
        cmbProject = New ComboBox()
        lblAssignedTo = New Label()
        cmbAssignedTo = New ComboBox()
        lblDeadline = New Label()
        Label3 = New Label()
        dtpDeadline = New DateTimePicker()
        lblStatus = New Label()
        cmbStatus = New ComboBox()
        btnAddTask = New Button()
        btnUpdateTask = New Button()
        btnClear = New Button()
        btnback = New Button()
        btnMarkComplete = New Button()
        btnStartTask = New Button()
        btnDeleteTask = New Button()
        lstTasks = New ListBox()
        SuspendLayout()
        ' 
        ' title
        ' 
        title.AutoSize = True
        title.Font = New Font("Arial", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        title.Location = New Point(38, 38)
        title.Name = "title"
        title.Size = New Size(305, 43)
        title.TabIndex = 0
        title.Text = "MANAGE TASKS"
        ' 
        ' taskname
        ' 
        taskname.AutoSize = True
        taskname.Location = New Point(-1, 93)
        taskname.Name = "taskname"
        taskname.Size = New Size(94, 25)
        taskname.TabIndex = 1
        taskname.Text = "Task name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(623, 353)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 25)
        Label2.TabIndex = 2
        ' 
        ' txtTaskName
        ' 
        txtTaskName.Location = New Point(99, 93)
        txtTaskName.Name = "txtTaskName"
        txtTaskName.Size = New Size(250, 31)
        txtTaskName.TabIndex = 3
        ' 
        ' lblProject
        '
        lblProject.AutoSize = True
        lblProject.Location = New Point(-1, 137)
        lblProject.Name = "lblProject"
        lblProject.Size = New Size(72, 25)
        lblProject.TabIndex = 4
        lblProject.Text = "Project:"
        '
        ' cmbProject
        '
        cmbProject.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProject.FormattingEnabled = True
        cmbProject.Location = New Point(130, 133)
        cmbProject.Name = "cmbProject"
        cmbProject.Size = New Size(250, 33)
        cmbProject.TabIndex = 5
        '
        ' lblAssignedTo
        '
        lblAssignedTo.AutoSize = True
        lblAssignedTo.Location = New Point(-1, 182)
        lblAssignedTo.Name = "lblAssignedTo"
        lblAssignedTo.Size = New Size(112, 25)
        lblAssignedTo.TabIndex = 4
        lblAssignedTo.Text = "Assigned To:"
        ' 
        ' cmbAssignedTo
        ' 
        cmbAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAssignedTo.FormattingEnabled = True
        cmbAssignedTo.Location = New Point(130, 177)
        cmbAssignedTo.Name = "cmbAssignedTo"
        cmbAssignedTo.Size = New Size(250, 33)
        cmbAssignedTo.TabIndex = 6
        ' 
        ' lblDeadline
        ' 
        lblDeadline.AutoSize = True
        lblDeadline.Location = New Point(-1, 220)
        lblDeadline.Name = "lblDeadline"
        lblDeadline.Size = New Size(81, 25)
        lblDeadline.TabIndex = 6
        lblDeadline.Text = "Deadline"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(139, 202)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 25)
        Label3.TabIndex = 7
        ' 
        ' dtpDeadline
        ' 
        dtpDeadline.Format = DateTimePickerFormat.Short
        dtpDeadline.Location = New Point(126, 220)
        dtpDeadline.Name = "dtpDeadline"
        dtpDeadline.Size = New Size(300, 31)
        dtpDeadline.TabIndex = 8
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(-1, 265)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(102, 25)
        lblStatus.TabIndex = 9
        lblStatus.Text = "Task Status:"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.AllowDrop = True
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Not Started", "In Progress", "Completed"})
        cmbStatus.Location = New Point(130, 265)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(180, 33)
        cmbStatus.TabIndex = 10
        ' 
        ' btnAddTask
        ' 
        btnAddTask.Location = New Point(-1, 310)
        btnAddTask.Name = "btnAddTask"
        btnAddTask.Size = New Size(120, 35)
        btnAddTask.TabIndex = 11
        btnAddTask.Text = "Add Task"
        btnAddTask.UseVisualStyleBackColor = True
        ' 
        ' btnUpdateTask
        ' 
        btnUpdateTask.Location = New Point(139, 310)
        btnUpdateTask.Name = "btnUpdateTask"
        btnUpdateTask.Size = New Size(112, 35)
        btnUpdateTask.TabIndex = 12
        btnUpdateTask.Text = "Update Task"
        btnUpdateTask.UseVisualStyleBackColor = True
        '
        ' btnClear
        '
        btnClear.Location = New Point(261, 310)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(100, 35)
        btnClear.TabIndex = 13
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnback
        ' 
        btnback.Location = New Point(139, 353)
        btnback.Name = "btnback"
        btnback.Size = New Size(100, 35)
        btnback.TabIndex = 14
        btnback.Text = "Back"
        btnback.UseVisualStyleBackColor = True
        ' 
        ' btnStartTask
        '
        btnStartTask.Location = New Point(432, 320)
        btnStartTask.Name = "btnStartTask"
        btnStartTask.Size = New Size(112, 35)
        btnStartTask.TabIndex = 16
        btnStartTask.Text = "Start Task"
        btnStartTask.UseVisualStyleBackColor = True
        '
        ' btnMarkComplete
        '
        btnMarkComplete.Location = New Point(550, 320)
        btnMarkComplete.Name = "btnMarkComplete"
        btnMarkComplete.Size = New Size(180, 35)
        btnMarkComplete.TabIndex = 14
        btnMarkComplete.Text = "Mark Complete"
        btnMarkComplete.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteTask
        '
        btnDeleteTask.Location = New Point(432, 363)
        btnDeleteTask.Name = "btnDeleteTask"
        btnDeleteTask.Size = New Size(160, 35)
        btnDeleteTask.TabIndex = 17
        btnDeleteTask.Text = "Delete Task"
        btnDeleteTask.UseVisualStyleBackColor = True
        '
        ' lstTasks
        ' 
        lstTasks.DrawMode = DrawMode.OwnerDrawFixed
        lstTasks.FormattingEnabled = True
        lstTasks.HorizontalScrollbar = True
        lstTasks.ItemHeight = 23
        lstTasks.Location = New Point(432, 80)
        lstTasks.Name = "lstTasks"
        lstTasks.Size = New Size(350, 229)
        lstTasks.TabIndex = 15
        ' 
        ' Tasks
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(778, 444)
        Controls.Add(btnDeleteTask)
        Controls.Add(btnStartTask)
        Controls.Add(btnMarkComplete)
        Controls.Add(lstTasks)
        Controls.Add(btnback)
        Controls.Add(btnClear)
        Controls.Add(btnUpdateTask)
        Controls.Add(btnAddTask)
        Controls.Add(cmbStatus)
        Controls.Add(lblStatus)
        Controls.Add(dtpDeadline)
        Controls.Add(Label3)
        Controls.Add(lblDeadline)
        Controls.Add(cmbAssignedTo)
        Controls.Add(cmbProject)
        Controls.Add(lblProject)
        Controls.Add(lblAssignedTo)
        Controls.Add(txtTaskName)
        Controls.Add(Label2)
        Controls.Add(taskname)
        Controls.Add(title)
        Name = "Tasks"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Manage task"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents title As Label
    Friend WithEvents taskname As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTaskName As TextBox
    Friend WithEvents lblProject As Label
    Friend WithEvents cmbProject As ComboBox
    Friend WithEvents lblAssignedTo As Label
    Friend WithEvents cmbAssignedTo As ComboBox
    Friend WithEvents lblDeadline As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpDeadline As DateTimePicker
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnAddTask As Button
    Friend WithEvents btnUpdateTask As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnback As Button
    Friend WithEvents btnMarkComplete As Button
    Friend WithEvents btnStartTask As Button
    Friend WithEvents btnDeleteTask As Button
    Friend WithEvents lstTasks As ListBox
End Class
