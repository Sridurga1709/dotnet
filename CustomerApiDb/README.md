# Customer API with PostgreSQL Database

A .NET Web API application for managing customer data with PostgreSQL database connectivity.

## Features

- ✅ Full CRUD operations for Customer management
- ✅ PostgreSQL database integration using Entity Framework Core
- ✅ RESTful API endpoints
- ✅ Data validation with DTOs
- ✅ Async/await pattern for database operations
- ✅ Unique email constraint

## Prerequisites

- .NET 10.0 SDK
- PostgreSQL database running on localhost:5432
- PostgreSQL database named `customerdb` with username `postgres` and password `postgres`

## Database Setup

1. Make sure PostgreSQL is running on your machine
2. Create a database named `customerdb`:
   ```bash
   psql -U postgres
   CREATE DATABASE customerdb;
   \q
   ```

3. Update the connection string in `appsettings.json` if your PostgreSQL credentials are different:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Port=5432;Database=customerdb;Username=postgres;Password=postgres"
   }
   ```

## Running the Application

1. Navigate to the project directory:
   ```bash
   cd /Users/SriDurga/projects/dotnet/CustomerApiDb
   ```

2. Add EF Core tools to your PATH (if not already done):
   ```bash
   export PATH="$PATH:/Users/SriDurga/.dotnet/tools"
   ```

3. Create and apply database migrations:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

## API Endpoints

### GET /api/customers
Get all customers
```bash
curl -X GET https://localhost:5001/api/customers
```

### GET /api/customers/{id}
Get a specific customer by ID
```bash
curl -X GET https://localhost:5001/api/customers/1
```

### POST /api/customers
Create a new customer
```bash
curl -X POST https://localhost:5001/api/customers \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john.doe@example.com"
  }'
```

### PUT /api/customers/{id}
Update an existing customer
```bash
curl -X PUT https://localhost:5001/api/customers/1 \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Jane Doe",
    "email": "jane.doe@example.com"
  }'
```

### DELETE /api/customers/{id}
Delete a customer
```bash
curl -X DELETE https://localhost:5001/api/customers/1
```

## Project Structure

```
CustomerApiDb/
├── Controllers/
│   └── CustomersController.cs    # API endpoints
├── Data/
│   └── ApplicationDbContext.cs   # EF Core DbContext
├── DTOs/
│   ├── CreateCustomerDto.cs      # Input DTO for creating/updating
│   └── CustomerResponseDto.cs    # Output DTO
├── Models/
│   └── Customer.cs               # Database entity
├── Services/
│   ├── ICustomerService.cs       # Service interface
│   └── CustomerService.cs        # Business logic implementation
├── Program.cs                    # Application configuration
└── appsettings.json             # Configuration including connection string
```

## Technologies Used

- ASP.NET Core Web API 10.0
- Entity Framework Core 10.0
- Npgsql (PostgreSQL provider for EF Core)
- PostgreSQL Database

## Notes

- Email addresses must be unique (database constraint)
- All fields (Name, Email) are required
- Email format is validated
- Maximum length for Name and Email is 100 characters
