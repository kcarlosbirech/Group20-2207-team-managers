# Team Project Management

A Windows Forms application for managing team projects, members, task assignments, deadlines, and progress reports. Project and task data is stored locally in SQLite.

## Requirements

- Windows
- Visual Studio with the .NET desktop development workload
- .NET 10 SDK

## Build and run

Open `Teamproject management.vbproj` in Visual Studio, restore NuGet packages, and run the project. Or build from PowerShell:

```powershell
dotnet build ".\Teamproject management.vbproj"
```

## Workflow

1. Sign in through the application login form.
2. Add projects in **Projects** and add team members in **Team members**.
3. In **Manage task**, select a project and team member, enter the task name and deadline, and choose a status.
4. Select a task to edit it. Use **Start Task** to move a task from Not Started to In Progress, **Mark Complete** to complete it, and **Delete Task** to remove it after confirmation.
5. The task list flags overdue, incomplete work. The dashboard summarizes total, in-progress, completed, and overdue tasks. Reports show progress by project.

## Data storage

The application uses `TeamProjectManagement.db` in the application startup directory. The database is initialized when the login form loads. Existing task tables are migrated to include a nullable project reference; existing tasks are retained and appear as unassigned until edited and linked to a project.

Keep the database file in a safe location and back it up regularly. Build output and local database files should not be committed as application source.

## Authentication

On first launch, create the initial administrator account from the login form. Usernames must be 3–64 characters and passwords must be at least 12 characters. Passwords are stored as PBKDF2-SHA256 hashes with per-account random salts; the application does not ship with default credentials. Existing installations must create an administrator account on the next launch because the old demo credentials are no longer accepted.

This is local authentication for the desktop application. Protect the computer and database file with appropriate operating-system permissions, and use an established identity provider if the application is later made network-accessible.
