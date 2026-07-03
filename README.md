"# TicketingTool" 
# TicketingTool

TicketingTool is a web-based ticket management system used to create, assign, track, and manage support or internal organizational tickets.

## Features

* User authentication and authorization
* Role-based access control
* Organization and department management
* User and role management
* Create, update, assign, and close tickets
* Ticket priority and status tracking
* Ticket comments and activity history
* Dashboard and reporting
* Secure password storage
* Audit logging

## Technology Stack

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server
* ASP.NET Core Identity
* HTML
* CSS
* JavaScript
* Bootstrap

## Project Architecture

The project follows Clean Architecture.

```text
TicketingTool
├── Domain
│   ├── Entities
│   ├── Enums
│   ├── ValueObjects
│   └── DomainEvents
│
├── Application
│   ├── Commands
│   ├── Queries
│   ├── DTOs
│   ├── Interfaces
│   └── Validators
│
├── Infrastructure
│   ├── Database
│   ├── Repositories
│   ├── Authentication
│   └── ExternalServices
│
└── Web
    ├── Controllers
    ├── Views
    ├── Middleware
    └── Authorization
```

## Prerequisites

Install the following:

* .NET SDK
* SQL Server
* Visual Studio 2022 or Visual Studio Code
* Git

## Installation

Clone the repository:

```bash
git clone https://github.com/DeepakP98/TicketingTool.git
```

Open the project folder:

```bash
cd TicketingTool
```

Restore the required packages:

```bash
dotnet restore
```

## Database Configuration

Update the SQL Server connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TicketingToolDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Create the database migration:

```bash
dotnet ef migrations add InitialCreate
```

Apply the migration:

```bash
dotnet ef database update
```

## Run the Application

```bash
dotnet run
```

Open the application in your browser using the URL displayed in the terminal.

Example:

```text
https://localhost:5001
```

## Main Modules

* Organization Management
* Department Management
* User Management
* Role Management
* Ticket Management
* Ticket Assignment
* Ticket Status Tracking
* Reports and Dashboard

## Ticket Status

Common ticket statuses include:

* Open
* Assigned
* In Progress
* On Hold
* Resolved
* Closed
* Reopened

## Ticket Priority

* Low
* Medium
* High
* Critical

## Security

The application uses:

* Password hashing
* Cookie-based authentication
* Role-based authorization
* Anti-forgery tokens
* Global exception handling
* Secure database access

## Git Workflow

Create a new branch:

```bash
git checkout -b feature/feature-name
```

Add changes:

```bash
git add .
```

Commit changes:

```bash
git commit -m "Add feature description"
```

Push the branch:

```bash
git push -u origin feature/feature-name
```

## Author

Deepak Prajapati

## Repository

GitHub Repository: `DeepakP98/TicketingTool`

## License

This project is intended for internal development and educational use.

