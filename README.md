# Task Management API

A minimal .NET 8 API for managing tasks with user authentication using ASP.NET Identity and JWT.

## Features

- User registration & login
- JWT authentication
- CRUD operations on tasks per user
- List overdue tasks
- Swagger UI for testing

## Setup

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- SQLite (bundled with EF Core)

### Install Dependencies

```bash
dotnet restore
dotnet tool install --global dotnet-ef
```

````bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run

```

```bash
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 8.*
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.10
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.10
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.2
dotnet add package Swashbuckle.AspNetCore --version 6.*


```
````
# dotnet_TaskManagement
