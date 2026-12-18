
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()

        panelSidebar = New Panel()
        panelMain = New Panel()
        panelTaskCard = New Panel()

        lblAppName = New Label()
        lblWelcome = New Label()
        lblSubtitle = New Label()
        lblTaskHeading = New Label()

        title = New Label()
        lblTaskSummary = New Label()
        progressTaskCompletion = New ProgressBar()

        btnmembers = New Button()
        btntask = New Button()
        btnprojects = New Button()
        btndeadlines = New Button()
        btnreports = New Button()
        btnlogout = New Button()

        panelSidebar.SuspendLayout()
        panelMain.SuspendLayout()
        panelTaskCard.SuspendLayout()
        SuspendLayout()

        ' SIDEBAR

        panelSidebar.BackColor = Color.FromArgb(20, 32, 52)
        panelSidebar.Dock = DockStyle.Left
        panelSidebar.Width = 250

        ' APPLICATION NAME

        lblAppName.Text = "TEAM MANAGER"
        lblAppName.Font = New Font("Arial", 17, FontStyle.Bold)
        lblAppName.ForeColor = Color.White
        lblAppName.Location = New Point(25, 35)
        lblAppName.Size = New Size(210, 40)

        ' NAVIGATION BUTTONS

        StyleButton(btnmembers, "Team Members", 120)
        StyleButton(btnprojects, "Projects", 185)
        StyleButton(btntask, "Manage Tasks", 250)
        StyleButton(btndeadlines, "Deadlines", 315)
        StyleButton(btnreports, "Reports", 380)

        ' LOGOUT BUTTON

        btnlogout.Text = "Logout"
        btnlogout.Location = New Point(20, 680)
        btnlogout.Size = New Size(210, 48)
        btnlogout.BackColor = Color.FromArgb(180, 65, 65)
        btnlogout.ForeColor = Color.White
        btnlogout.Font = New Font("Arial", 11, FontStyle.Bold)
        btnlogout.FlatStyle = FlatStyle.Flat
        btnlogout.FlatAppearance.BorderSize = 0
        btnlogout.Anchor = AnchorStyles.Left Or
                           AnchorStyles.Right Or
                           AnchorStyles.Bottom

        panelSidebar.Controls.Add(lblAppName)
        panelSidebar.Controls.Add(btnmembers)
        panelSidebar.Controls.Add(btnprojects)
        panelSidebar.Controls.Add(btntask)
        panelSidebar.Controls.Add(btndeadlines)
        panelSidebar.Controls.Add(btnreports)
        panelSidebar.Controls.Add(btnlogout)

        ' MAIN PANEL

        panelMain.BackColor = Color.FromArgb(244, 246, 250)
        panelMain.Dock = DockStyle.Fill

        ' DASHBOARD TITLE

        title.Text = "TEAM PROJECT MANAGEMENT SYSTEM"
        title.Font = New Font("Arial", 20, FontStyle.Bold)
        title.ForeColor = Color.FromArgb(20, 32, 52)
        title.Location = New Point(40, 35)
        title.Size = New Size(750, 45)

        ' WELCOME MESSAGE

        lblWelcome.Text = "Welcome to Your Dashboard"
        lblWelcome.Font = New Font("Arial", 15, FontStyle.Bold)
        lblWelcome.ForeColor = Color.FromArgb(50, 60, 75)
        lblWelcome.Location = New Point(42, 100)
        lblWelcome.Size = New Size(500, 35)

        lblSubtitle.Text = "Manage your projects, team and tasks in one place."
        lblSubtitle.Font = New Font("Arial", 10, FontStyle.Regular)
        lblSubtitle.ForeColor = Color.Gray
        lblSubtitle.Location = New Point(42, 140)
        lblSubtitle.Size = New Size(600, 25)

        ' TASK SUMMARY CARD

        panelTaskCard.BackColor = Color.White
        panelTaskCard.Location = New Point(40, 200)
        panelTaskCard.Size = New Size(850, 220)
        panelTaskCard.Anchor = AnchorStyles.Top Or
                               AnchorStyles.Left Or
                               AnchorStyles.Right

        lblTaskHeading.Text = "TASK PERFORMANCE"
        lblTaskHeading.Font = New Font("Arial", 14, FontStyle.Bold)
        lblTaskHeading.ForeColor = Color.FromArgb(20, 32, 52)
        lblTaskHeading.Location = New Point(30, 25)
        lblTaskHeading.Size = New Size(400, 30)

        lblTaskSummary.Text = "TOTAL TASKS: 0 | IN PROGRESS: 0 | COMPLETED: 0 | OVERDUE: 0"
        lblTaskSummary.Font = New Font("Arial", 10, FontStyle.Bold)
        lblTaskSummary.ForeColor = Color.FromArgb(70, 80, 95)
        lblTaskSummary.Location = New Point(30, 85)
        lblTaskSummary.Size = New Size(790, 35)

        progressTaskCompletion.Location = New Point(30, 145)
        progressTaskCompletion.Size = New Size(780, 25)
        progressTaskCompletion.Minimum = 0
        progressTaskCompletion.Maximum = 1
        progressTaskCompletion.Value = 0
        progressTaskCompletion.ForeColor = Color.FromArgb(245, 130, 32)

        panelTaskCard.Controls.Add(lblTaskHeading)
        panelTaskCard.Controls.Add(lblTaskSummary)
        panelTaskCard.Controls.Add(progressTaskCompletion)

        panelMain.Controls.Add(title)
        panelMain.Controls.Add(lblWelcome)
        panelMain.Controls.Add(lblSubtitle)
        panelMain.Controls.Add(panelTaskCard)

        ' DASHBOARD FORM

        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        ClientSize = New Size(1200, 750)
        MinimumSize = New Size(950, 650)

        Controls.Add(panelMain)
        Controls.Add(panelSidebar)

        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Team Project Management System"
        WindowState = FormWindowState.Maximized

        panelTaskCard.ResumeLayout(False)
        panelMain.ResumeLayout(False)
        panelSidebar.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    ' BUTTON DESIGN

    Private Sub StyleButton(btn As Button, caption As String, top As Integer)

        btn.Text = caption
        btn.Location = New Point(20, top)
        btn.Size = New Size(210, 48)
        btn.BackColor = Color.FromArgb(20, 32, 52)
        btn.ForeColor = Color.White
        btn.Font = New Font("Arial", 11, FontStyle.Bold)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Padding = New Padding(15, 0, 0, 0)
        btn.Cursor = Cursors.Hand

    End Sub

    Friend WithEvents panelSidebar As Panel
    Friend WithEvents panelMain As Panel
    Friend WithEvents panelTaskCard As Panel

    Friend WithEvents lblAppName As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTaskHeading As Label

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
