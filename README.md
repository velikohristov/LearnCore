Project Management System

Overview

Project Management System is an ASP.NET Core MVC web application designed to help users organize projects, manage tasks, assign priorities and categories, and communicate through task comments.

The application uses ASP.NET Core Identity for user authentication and role management.

Technologies Used

- C#
- ASP.NET Core 8.0 MVC
- Entity Framework Core 8
- Microsoft SQL Server
- ASP.NET Core Identity
- Razor Views
- Bootstrap
- xUnit
- Entity Framework Core InMemory Provider

Main Features

- User authentication and account management through ASP.NET Core Identity.
- Project creation, editing, viewing and deletion.
- Task management with categories and priorities.
- Task assignment to users.
- Comments on tasks.
- Administrator area for user management.
- User and Administrator roles.
- Database initialization and sample data seeding.
- Input validation and ownership checks.

Application Architecture

The project follows the Model-View-Controller (MVC) architectural pattern.

Main folders

- `Models` – application entities and data models.
- `Data` – database context and database seeding.
- `Services` – business logic and service interfaces.
- `Controllers` – application controllers.
- `Views` – Razor views used to render the user interface.
- `Areas/Admin` – administrative functionality.
- `Areas/Identity` – authentication and account management pages.
- `Migrations` – Entity Framework Core database migrations.
- `LearnCore.Tests` – unit tests.

Database Models

The application includes the following main entities:

- ApplicationUser
- Project
- TaskItem
- Category
- Priority
- TaskComment

Entity Framework Core is used for database access and relationship management.

Services

The business logic is organized into services:

- `ProjectService`
- `TaskService`
- `TaskCommentService`

Each service has a corresponding interface to support dependency injection and separation of concerns.

Authentication and Authorization

ASP.NET Core Identity is used for authentication and user management.

The application defines two roles:

- User
- Administrator

Administrative functionality is protected by role-based authorization.

Data Validation and Security

The application uses data annotations and server-side validation.

Authorization checks are implemented to restrict access to user-owned projects and tasks.

ASP.NET Core MVC and Identity provide built-in mechanisms for request validation and protection against common web vulnerabilities.

Database Seeding

The application includes a database seeding mechanism that initializes the following roles and sample data:

- Administrator and User roles.
- Work, Personal and Education categories.
- Low, Medium and High priorities.

Unit Testing

The solution includes an xUnit test project named `LearnCore.Tests`.

The tests cover the business logic implemented in the project services.

Last recorded test result:** 22 tests passed, 0 failed.

Code coverage percentage has not been independently verified.

Requirements

- .NET 8 SDK
- Visual Studio 2022 or later
- Microsoft SQL Server or SQL Server LocalDB

Installation and Setup

1. Clone the repository:

   ```bash
   git clone YOUR_GITHUB_REPOSITORY_URL
   ```

2. Open `LearnCore.sln` in Visual Studio.

3. Configure the database connection string in `appsettings.json`.

4. Restore NuGet packages.

5. Open the Package Manager Console and run:

   ```powershell
   Update-Database
   ```

6. Build and run the application.

Running Unit Tests

Run the following command from the solution directory:

```bash
dotnet test
```


```text
LearnCore/
├── Areas/
│   ├── Admin/
│   └── Identity/
├── Controllers/
├── Data/
├── Migrations/
├── Models/
├── Services/
├── Views/
├── wwwroot/
├── Program.cs
├── appsettings.json
├── LearnCore.csproj
└── LearnCore.Tests/
```

Developed as an individual project for the SoftUni ASP.NET Advanced course.
