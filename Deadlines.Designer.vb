<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Deadlines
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
        lblProjectName = New Label()
        txtProjectName = New TextBox()
        lblDescription = New Label()
        txtDescription = New TextBox()
        lblDeadlineDate = New Label()
        dtpDeadline = New DateTimePicker()
        lblResponsible = New Label()
        txtResponsible = New TextBox()
        btnAddDeadline = New Button()
        btnClear = New Button()
        btnBack = New Button()
        lstDeadlines = New ListBox()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(65, 25)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(494, 43)
        lblTitle.TabIndex = 0
        lblTitle.Text = "DEADLINES MANAGEMENT"
        ' 
        ' lblProjectName
        ' 
        lblProjectName.AutoSize = True
        lblProjectName.Location = New Point(-1, 77)
        lblProjectName.Name = "lblProjectName"
        lblProjectName.Size = New Size(122, 25)
        lblProjectName.TabIndex = 1
        lblProjectName.Text = "Project Name:"
        ' 
        ' txtProjectName
        ' 
        txtProjectName.Location = New Point(127, 78)
        txtProjectName.Name = "txtProjectName"
        txtProjectName.Size = New Size(250, 31)
        txtProjectName.TabIndex = 2
        txtProjectName.Text = "Leave empty"
        ' 
        ' lblDescription
        ' 
        lblDescription.AutoSize = True
        lblDescription.Location = New Point(-1, 118)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(106, 25)
        lblDescription.TabIndex = 3
        lblDescription.Text = "Description:"
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(111, 115)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(300, 60)
        txtDescription.TabIndex = 4
        txtDescription.Text = "leave empty"
        ' 
        ' lblDeadlineDate
        ' 
        lblDeadlineDate.AutoSize = True
        lblDeadlineDate.Location = New Point(-1, 187)
        lblDeadlineDate.Name = "lblDeadlineDate"
        lblDeadlineDate.Size = New Size(127, 25)
        lblDeadlineDate.TabIndex = 5
        lblDeadlineDate.Text = "Deadline Date:"
        ' 
        ' dtpDeadline
        ' 
        dtpDeadline.Format = DateTimePickerFormat.Short
        dtpDeadline.Location = New Point(125, 187)
        dtpDeadline.Name = "dtpDeadline"
        dtpDeadline.Size = New Size(300, 31)
        dtpDeadline.TabIndex = 6
        ' 
        ' lblResponsible
        ' 
        lblResponsible.AutoSize = True
        lblResponsible.Location = New Point(-1, 227)
        lblResponsible.Name = "lblResponsible"
        lblResponsible.Size = New Size(169, 25)
        lblResponsible.TabIndex = 7
        lblResponsible.Text = "Responsible Person:"
        ' 
        ' txtResponsible
        ' 
        txtResponsible.Location = New Point(174, 227)
        txtResponsible.Name = "txtResponsible"
        txtResponsible.Size = New Size(250, 31)
        txtResponsible.TabIndex = 8
        txtResponsible.Text = "leave empty"
        ' 
        ' btnAddDeadline
        ' 
        btnAddDeadline.Location = New Point(-1, 279)
        btnAddDeadline.Name = "btnAddDeadline"
        btnAddDeadline.Size = New Size(120, 35)
        btnAddDeadline.TabIndex = 9
        btnAddDeadline.Text = "Add Deadline"
        btnAddDeadline.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(151, 279)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(100, 35)
        btnClear.TabIndex = 10
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(268, 279)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(100, 35)
        btnBack.TabIndex = 11
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' lstDeadlines
        ' 
        lstDeadlines.FormattingEnabled = True
        lstDeadlines.ImeMode = ImeMode.Off
        lstDeadlines.Location = New Point(416, 78)
        lstDeadlines.Name = "lstDeadlines"
        lstDeadlines.Size = New Size(350, 229)
        lstDeadlines.TabIndex = 12
        ' 
        ' Deadlines
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(778, 444)
        Controls.Add(lstDeadlines)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnAddDeadline)
        Controls.Add(txtResponsible)
        Controls.Add(lblResponsible)
        Controls.Add(dtpDeadline)
        Controls.Add(lblDeadlineDate)
        Controls.Add(txtDescription)
        Controls.Add(lblDescription)
        Controls.Add(txtProjectName)
        Controls.Add(lblProjectName)
        Controls.Add(lblTitle)
        Name = "Deadlines"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Deadlines management"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblProjectName As Label
    Friend WithEvents txtProjectName As TextBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents lblDeadlineDate As Label
    Friend WithEvents dtpDeadline As DateTimePicker
    Friend WithEvents lblResponsible As Label
    Friend WithEvents txtResponsible As TextBox
    Friend WithEvents btnAddDeadline As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents lstDeadlines As ListBox
End Class
