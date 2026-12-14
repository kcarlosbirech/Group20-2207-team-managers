<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Projects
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
        projectname = New Label()
        Txtprojectname = New TextBox()
        txtDescription = New TextBox()
        Description = New Label()
        btnAddProject = New Button()
        btnEditProject = New Button()
        btnDeleteProject = New Button()
        btnClear = New Button()
        btnBack = New Button()
        lstProjects = New ListBox()
        SuspendLayout()
        ' 
        ' title
        ' 
        title.AutoSize = True
        title.Font = New Font("Arial", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        title.Location = New Point(191, 9)
        title.Name = "title"
        title.Size = New Size(302, 43)
        title.TabIndex = 0
        title.Text = "Manage projects"
        ' 
        ' projectname
        ' 
        projectname.AutoSize = True
        projectname.Location = New Point(57, 85)
        projectname.Name = "projectname"
        projectname.Size = New Size(115, 25)
        projectname.TabIndex = 1
        projectname.Text = "Project name"
        ' 
        ' Txtprojectname
        ' 
        Txtprojectname.Location = New Point(178, 85)
        Txtprojectname.Name = "Txtprojectname"
        Txtprojectname.Size = New Size(250, 31)
        Txtprojectname.TabIndex = 2
        Txtprojectname.Text = "leave empty"
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(178, 127)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(300, 80)
        txtDescription.TabIndex = 3
        txtDescription.Text = "leave empty"
        ' 
        ' Description
        ' 
        Description.AutoSize = True
        Description.Location = New Point(66, 127)
        Description.Name = "Description"
        Description.Size = New Size(106, 25)
        Description.TabIndex = 4
        Description.Text = "Description:"
        ' 
        ' btnAddProject
        ' 
        btnAddProject.Location = New Point(52, 213)
        btnAddProject.Name = "btnAddProject"
        btnAddProject.Size = New Size(120, 35)
        btnAddProject.TabIndex = 5
        btnAddProject.Text = "Add projects"
        btnAddProject.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnEditProject.Location = New Point(52, 254)
        btnEditProject.Name = "btnEditProject"
        btnEditProject.Size = New Size(120, 35)
        btnEditProject.TabIndex = 6
        btnEditProject.Text = "Edit Project"
        btnEditProject.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteProject
        ' 
        btnDeleteProject.Location = New Point(202, 254)
        btnDeleteProject.Name = "btnDeleteProject"
        btnDeleteProject.Size = New Size(120, 35)
        btnDeleteProject.TabIndex = 7
        btnDeleteProject.Text = "Delete Project"
        btnDeleteProject.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(202, 213)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(100, 35)
        btnClear.TabIndex = 8
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.AutoSize = True
        btnBack.Location = New Point(352, 254)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(100, 35)
        btnBack.TabIndex = 9
        btnBack.Text = "back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' lstProjects
        ' 
        lstProjects.FormattingEnabled = True
        lstProjects.Location = New Point(524, 69)
        lstProjects.Name = "lstProjects"
        lstProjects.Size = New Size(350, 204)
        lstProjects.TabIndex = 8
        ' 
        ' Projects
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(778, 444)
        Controls.Add(lstProjects)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnDeleteProject)
        Controls.Add(btnEditProject)
        Controls.Add(btnAddProject)
        Controls.Add(Description)
        Controls.Add(txtDescription)
        Controls.Add(Txtprojectname)
        Controls.Add(projectname)
        Controls.Add(title)
        Cursor = Cursors.AppStarting
        ImeMode = ImeMode.Close
        Name = "Projects"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Manage projects"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents title As Label
    Friend WithEvents projectname As Label
    Friend WithEvents Txtprojectname As TextBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Description As Label
    Friend WithEvents btnAddProject As Button
    Friend WithEvents btnEditProject As Button
    Friend WithEvents btnDeleteProject As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents lstProjects As ListBox
End Class
