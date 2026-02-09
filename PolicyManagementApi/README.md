# Policy Management API

A RESTful API built with ASP.NET Core for managing insurance policies. This project uses controllers-based architecture and includes Swagger/OpenAPI documentation for easy testing and exploration.

## Getting Started

### Prerequisites

- .NET 10.0 SDK or later
- A code editor (Visual Studio, VS Code, or Rider)

### Project Setup

This section walks through how the project was created and configured from scratch.

#### 1. Creating the Project

First, we created a new ASP.NET Core Web API project using the .NET CLI with controllers support:

```bash
dotnet new webapi --use-controllers -o PolicyManagementApi
cd PolicyManagementApi
```

This command generates a basic Web API project with:
- Controller-based routing
- Weather forecast sample endpoint
- Development and production configuration files
- HTTPS support enabled by default

#### 2. Setting Up Swagger Documentation

To make the API easier to test and document, we added Swagger UI using Swashbuckle:

```bash
dotnet add package Swashbuckle.AspNetCore
```

Then we configured Swagger in `Program.cs` by:
- Adding `AddEndpointsApiExplorer()` to discover API endpoints
- Adding `AddSwaggerGen()` to generate OpenAPI documentation
- Enabling `UseSwagger()` and `UseSwaggerUI()` middleware in development mode

This allows us to access an interactive API documentation page when running the application.

## Running the Application

To start the API server:

```bash
dotnet run
```

The application will start and display the URLs it's listening on (typically `https://localhost:5001` and `http://localhost:5000`).

## Accessing Swagger UI

Once the application is running, you can access the Swagger documentation at:

```
https://localhost:<port>/swagger
```

Replace `<port>` with the HTTPS port shown in your terminal when the app starts.

Swagger UI provides:
- A complete list of all API endpoints
- Request/response schemas
- The ability to test endpoints directly from the browser
- Automatic API documentation based on your code

## Project Structure

```
PolicyManagementApi/
├── Controllers/           # API endpoint controllers (PolicyController, UserController)
├── Models/                # Data models (Policy, User, PolicyEnrollment)
├── Services/              # Business logic (PolicyService, UserService, EnrollmentService, JwtTokenService, interfaces)
├── Data/                  # Database context (ApplicationDbContext)
├── DTOs/                  # Data transfer objects (PolicyDto, UserDto, EnrollmentDto)
├── Properties/            # Launch settings
├── appsettings.json       # Application configuration
└── Program.cs             # Application entry point and configuration
```

## Next Steps

## Features

- User registration and login with JWT authentication
- Policy CRUD operations (admin)
- Policy listing and enrollment (user)
- Enrollment management and status tracking
- Data validation using annotations
- DTOs for request/response shaping
- Entity Framework Core for data access
- Global response and performance filters
- Swagger/OpenAPI documentation

## Next Steps

1. **Configure CORS**: If you need to call this API from a web frontend
2. **Add Logging**: Implement structured logging with Serilog or similar
3. **Write Tests**: Create unit and integration tests

## Development Notes

- The project includes controllers for policies and users
- JWT authentication secures protected endpoints
- Policy enrollment and user management are supported
- HTTPS redirection is enabled by default
- The API runs in development mode with detailed error messages when `ASPNETCORE_ENVIRONMENT` is set to `Development`

## Configuration

Application settings can be modified in:
- `appsettings.json` - Base configuration for all environments
- `appsettings.Development.json` - Development-specific overrides

## Troubleshooting

### Port Already in Use
If you get an error about the port being in use, you can specify a different port:
```bash
dotnet run --urls="https://localhost:5555;http://localhost:5556"
```

### Swagger Not Loading
Make sure you're running in Development mode. Check that `ASPNETCORE_ENVIRONMENT` is set to `Development`.

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Swashbuckle Documentation](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [REST API Best Practices](https://docs.microsoft.com/azure/architecture/best-practices/api-design)
