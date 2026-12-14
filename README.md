\# Team Project Management System



A Windows desktop application built with C# and .NET 10 to help teams organize projects, assign tasks, and track progress.



\## Prerequisites

\* Visual Studio (with .NET desktop development workload)

\* .NET 10 SDK



\## How to Run

## Authentication

On first launch, create the initial administrator account from the login form. Usernames must be 3–64 characters and passwords must be at least 12 characters. Passwords are stored as PBKDF2-SHA256 hashes with per-account random salts; the application does not ship with default credentials. Existing installations must create an administrator account on the next launch because the old demo credentials are no longer accepted.

This is local authentication for the desktop application. Protect the computer and database file with appropriate operating-system permissions, and use an established identity provider if the application is later made network-accessible.
