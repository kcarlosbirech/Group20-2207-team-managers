<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        title = New Label()
        username = New Label()
        txtusername = New TextBox()
        password = New Label()
        txtpassword = New TextBox()
        lblConfirmPassword = New Label()
        txtconfirmPassword = New TextBox()
        btnlogin = New Button()
        btnexit = New Button()
        SuspendLayout()
        ' 
        ' title
        ' 
        title.AutoSize = True
        title.Font = New Font("Arial", 16.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        title.Location = New Point(12, 9)
        title.Name = "title"
        title.Size = New Size(513, 37)
        title.TabIndex = 0
        title.Text = "TEAM PROJECT MANAGEMENT "
        ' 
        ' username
        ' 
        username.AutoSize = True
        username.Location = New Point(50, 109)
        username.Name = "username"
        username.Size = New Size(103, 25)
        username.TabIndex = 1
        username.Text = " username :"
        ' 
        ' txtusername
        ' 
        txtusername.Location = New Point(170, 109)
        txtusername.Name = "txtusername"
        txtusername.Size = New Size(137, 31)
        txtusername.TabIndex = 3
        ' 
        ' password
        ' 
        password.AutoSize = True
        password.Location = New Point(50, 165)
        password.Name = "password"
        password.Size = New Size(91, 25)
        password.TabIndex = 4
        password.Text = "Password:"
        ' 
        ' txtpassword
        ' 
        txtpassword.Location = New Point(145, 165)
        txtpassword.Name = "txtpassword"
        txtpassword.Size = New Size(150, 31)
        txtpassword.TabIndex = 5
        txtpassword.Tag = ""
        txtpassword.UseSystemPasswordChar = True
        ' 
        ' lblConfirmPassword
        '
        lblConfirmPassword.AutoSize = True
        lblConfirmPassword.Location = New Point(50, 215)
        lblConfirmPassword.Name = "lblConfirmPassword"
        lblConfirmPassword.Size = New Size(148, 25)
        lblConfirmPassword.TabIndex = 6
        lblConfirmPassword.Text = "Confirm password:"
        lblConfirmPassword.Visible = False
        '
        ' txtconfirmPassword
        '
        txtconfirmPassword.Location = New Point(205, 215)
        txtconfirmPassword.Name = "txtconfirmPassword"
        txtconfirmPassword.Size = New Size(150, 31)
        txtconfirmPassword.TabIndex = 7
        txtconfirmPassword.UseSystemPasswordChar = True
        txtconfirmPassword.Visible = False
        '
        ' btnlogin
        '
        btnlogin.Location = New Point(41, 275)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(160, 34)
        btnlogin.TabIndex = 8
        btnlogin.Text = "Login"
        btnlogin.UseVisualStyleBackColor = True
        ' 
        ' btnexit
        ' 
        btnexit.Location = New Point(220, 275)
        btnexit.Name = "btnexit"
        btnexit.Size = New Size(112, 34)
        btnexit.TabIndex = 9
        btnexit.Text = "exit"
        btnexit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(828, 494)
        Controls.Add(btnexit)
        Controls.Add(btnlogin)
        Controls.Add(txtconfirmPassword)
        Controls.Add(lblConfirmPassword)
        Controls.Add(txtpassword)
        Controls.Add(password)
        Controls.Add(txtusername)
        Controls.Add(username)
        Controls.Add(title)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "team project management system"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents title As Label
    Friend WithEvents username As Label
    Friend WithEvents txtusername As TextBox
    Friend WithEvents password As Label
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents lblConfirmPassword As Label
    Friend WithEvents txtconfirmPassword As TextBox
    Friend WithEvents btnlogin As Button
    Friend WithEvents btnexit As Button

End Class
