<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProjectData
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
        btnAddProject = New Button()
        btnEditProject = New Button()
        SuspendLayout()
        ' 
        ' btnAddProject
        ' 
        btnAddProject.Location = New Point(78, 86)
        btnAddProject.Name = "btnAddProject"
        btnAddProject.Size = New Size(112, 34)
        btnAddProject.TabIndex = 0
        btnAddProject.Text = "Add Project"
        btnAddProject.UseVisualStyleBackColor = True
        ' 
        ' btnEditProject
        ' 
        btnEditProject.Location = New Point(78, 137)
        btnEditProject.Name = "btnEditProject"
        btnEditProject.Size = New Size(112, 34)
        btnEditProject.TabIndex = 1
        btnEditProject.Text = "Edit Project"
        btnEditProject.UseVisualStyleBackColor = True
        ' 
        ' ProjectData
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEditProject)
        Controls.Add(btnAddProject)
        Name = "ProjectData"
        Text = "ProjectData"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnAddProject As Button
    Friend WithEvents btnEditProject As Button
End Class
