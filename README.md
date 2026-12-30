# Product Management Web API

A secure and scalable RESTful Product Management API developed using **C#, ASP.NET Core 8 Web API, SQL Server, and Onion Architecture**.

## Overview

Product Management Web API is a backend application designed to manage product information and user authentication through RESTful endpoints.

The application follows **Onion Architecture** and implements **CQRS using MediatR** to separate application responsibilities and improve maintainability.

It uses Entity Framework Core and SQL Server for data persistence, JWT-based authentication for securing API endpoints, refresh-token rotation and revocation for session management, and role-based authorization to control access to administrative operations.

This project demonstrates practical implementation of backend development concepts, including layered architecture, repository pattern, dependency injection, request validation, centralized exception handling, and secure authentication workflows.

## Technology Stack

### Backend
- C#
- ASP.NET Core 8 Web API
- .NET 8
- MediatR
- CQRS (Command Query Responsibility Segregation)

### Database and Data Access
- Microsoft SQL Server
- Entity Framework Core
- LINQ
- Repository Pattern

### Architecture and Design Patterns
- Onion Architecture
- Dependency Injection
- Data Transfer Objects (DTOs)
- Separation of Concerns

### Authentication and Security
- JWT Bearer Authentication
- Refresh Token Authentication
- Refresh Token Rotation and Revocation
- Role-Based Access Control (RBAC)
- Secure Password Hashing
- SHA-256 Refresh Token Hashing

### Validation and Exception Handling
- FluentValidation
- MediatR Pipeline Behaviors
- Centralized Exception-Handling Middleware
- ProblemDetails Responses

### API Documentation and Testing
- Swagger / OpenAPI
- Postman
- PowerShell HTTP Testing

### Development Tools
- Visual Studio 2022
- SQL Server Management Studio (SSMS)
- Git
- GitHub

## Solution Structure

The solution follows **Onion Architecture**, separating the application into four projects with clearly defined responsibilities.

```text
ProductManagement-WebAPI/
|
|-- ProductManagement.Api/
|   |-- Controllers/
|   |   |-- AuthController.cs
|   |   |-- ProductsController.cs
|   |
|   |-- Middleware/
|   |   |-- ExceptionHandlingMiddleware.cs
|   |
|   |-- Properties/
|   |-- Program.cs
|   |-- appsettings.json
|   |-- appsettings.Development.json
|   |-- ProductManagement.Api.http
|   |-- ProductManagement.Api.csproj
|
|-- ProductManagement.Application/
|   |-- Behaviors/
|   |-- Commands/
|   |   |-- Authentication/
|   |   |-- Products/
|   |-- DTOs/
|   |   |-- Authentication/
|   |-- Interfaces/
|   |   |-- Authentication/
|   |   |-- RefreshTokens/
|   |   |-- Users/
|   |-- Queries/
|   |-- Validators/
|   |   |-- Products/
|   |-- ProductManagement.Application.csproj
|
|-- ProductManagement.Domain/
|   |-- Constants/
|   |   |-- UserRoles.cs
|   |-- Entities/
|   |   |-- Product.cs
|   |   |-- RefreshToken.cs
|   |   |-- User.cs
|   |-- ProductManagement.Domain.csproj
|
|-- ProductManagement.Infrastructure/
|   |-- Configuration/
|   |-- Data/
|   |   |-- ProductManagementDbContext.cs
|   |   |-- Migrations/
|   |-- Migrations/
|   |-- Repositories/
|   |   |-- RefreshTokens/
|   |-- Services/
|   |   |-- Authentication/
|   |-- ProductManagement.Infrastructure.csproj
|
|-- ProductManagement.sln
|-- .gitignore
|-- README.md
```

### Project Responsibilities

**1. ProductManagement.Api**
- Exposes RESTful API endpoints through controllers.
- Configures application services and dependency injection.
- Handles HTTP requests and responses.
- Contains centralized exception-handling middleware.
- Configures authentication and authorization.

**2. ProductManagement.Application**
- Contains business use cases through MediatR commands and queries.
- Defines application interfaces and DTOs.
- Implements request validation using FluentValidation.
- Contains MediatR pipeline behaviors.

**3. ProductManagement.Domain**
- Contains core domain entities and business-related constants.
- Represents the central domain model.
- Does not depend on the API or Infrastructure projects.

**4. ProductManagement.Infrastructure**
- Implements repository interfaces.
- Configures Entity Framework Core and SQL Server.
- Contains database context and EF Core migrations.
- Implements infrastructure services and JWT-related configuration.

### Architecture Dependency Direction

- API depends on Application and Infrastructure.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Domain remains independent of the other projects.

This separation improves maintainability, testability, and separation of concerns.

## Features

### 1. Product Management

- Create new products.
- Retrieve all products.
- Retrieve individual products by ID.
- Update existing products.
- Delete products.
- Search products.
- Support filtering, sorting, and pagination.
- Perform partial product updates using PATCH.
- Support product upsert operations.

### 2. User Authentication

- User registration.
- User login.
- JWT Bearer authentication.
- Secure password hashing using ASP.NET Core Identity PasswordHasher.
- Access-token generation with user identity and role claims.

### 3. Refresh Token Management

- Generate cryptographically secure refresh tokens.
- Store SHA-256 hashes of refresh tokens instead of their original values.
- Validate refresh-token expiration and revocation status.
- Rotate refresh tokens when a valid refresh request is received.
- Revoke previous refresh tokens during rotation.
- Link replaced tokens using the replacement token hash.
- Revoke refresh tokens during logout.
- Perform atomic refresh-token rotation using a database transaction and conditional update.
- Reject reuse of revoked refresh tokens, including competing concurrent refresh requests using the same token.

### 4. Role-Based Authorization

- Support User and Admin roles.
- Protect product endpoints using JWT authorization.
- Allow authorized users to perform standard product operations.
- Restrict administrative operations, including product deletion and upsert, to Admin users.

### 5. Application Architecture

- Onion Architecture with separate API, Application, Domain, and Infrastructure projects.
- CQRS implementation using MediatR.
- Repository Pattern and Dependency Injection.
- DTO-based request and response handling.
- FluentValidation with MediatR pipeline behavior.
- Centralized exception handling.
- Standardized ProblemDetails error responses.

### 6. API Documentation

- Swagger / OpenAPI integration.
- Bearer-token authorization support in Swagger UI.
- API testing using Swagger and HTTP clients.

## API Endpoints

The following table summarizes the primary API operations.

### Authentication Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Authenticate a user and issue tokens |
| POST | `/api/Auth/refresh` | Refresh access token and rotate refresh token |
| POST | `/api/Auth/logout` | Revoke the refresh token (204 No Content) |

### Product Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Retrieve all products |
| GET | `/api/Products/{id}` | Retrieve a product by ID |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update an existing product |
| PATCH | `/api/Products/{id}` | Partially update a product |
| DELETE | `/api/Products/{id}` | Delete a product (Admin only) |
| GET | `/api/Products/search` | Search, filter, sort, and paginate products |
| PUT | `/api/Products/upsert/{id}` | Create or update a product (Admin only) |

**Authorization:**
- All product endpoints require an authenticated user.
- Both User and Admin roles can perform standard product operations.
- Only Admin users can delete products or perform upsert operations.

## Refresh Token Security and Rotation

The application implements refresh-token rotation to reduce the risk of refresh-token reuse.

### Refresh Token Workflow

1. A user authenticates using their registered credentials.
2. The API generates a JWT access token and a cryptographically secure refresh token.
3. The refresh token is returned to the client, while its SHA-256 hash is stored in SQL Server.
4. When the client submits a valid refresh token, the API validates its hash, expiration, revocation status, and associated user.
5. The API conditionally revokes the existing refresh token and creates a replacement token.
6. The replacement token hash is stored in the database and linked to the previous token.
7. Reuse of an already-revoked refresh token is rejected.

### Atomic Refresh Token Rotation

Refresh-token rotation is implemented using:

- Entity Framework Core `ExecuteUpdateAsync`.
- A conditional database update that checks whether the original token is still active and unexpired.
- A database transaction to coordinate revocation and replacement-token creation.
- A replacement-token hash stored in the `ReplacedByTokenHash` column.

This approach prevents two competing requests from successfully rotating the same active refresh token.

### Security Considerations

- Passwords are hashed using ASP.NET Core Identity PasswordHasher.
- Refresh tokens are stored as SHA-256 hashes.
- JWT signing secrets are maintained outside source control using .NET User Secrets during local development.
- Refresh tokens are checked for expiration and revocation before use.
- Administrative operations are protected using role-based authorization.
- Access tokens remain valid until expiration unless additional access-token revocation logic is implemented.

## Testing and Verification

The API has been manually tested using Swagger UI, SQL Server Management Studio, and PowerShell HTTP requests.

### Authentication and Refresh Token Tests

| Test Scenario | Expected Result | Observed Result |
|---|---|---|
| User login | 200 OK | Passed |
| Valid refresh token | 200 OK | Passed |
| Reuse of a revoked refresh token | 401 Unauthorized | Passed |
| Logout refresh-token revocation | Token revoked | Passed |
| Two concurrent requests using the same refresh token | One 200 OK and one 401 Unauthorized | Passed |
| Database verification of token rotation | Original token revoked and one replacement created | Passed |

### Concurrent Refresh Test

Two PowerShell background jobs sent refresh requests using the same refresh token.

Observed HTTP responses:

- Request 1: `200 OK`
- Request 2: `401 Unauthorized`

SQL Server verification confirmed that the original refresh-token record was revoked and linked to a single newly created active replacement token.

These results demonstrate the expected behavior of the implemented conditional database update and transactional refresh-token rotation under the tested concurrent request scenario.

### Product API Authorization Tests

- Unauthenticated product requests were rejected.
- Authenticated User and Admin roles were able to perform permitted product operations.
- Administrative operations were restricted to Admin users.

## Prerequisites

- .NET 8 SDK
- SQL Server
- Visual Studio 2022 or another compatible IDE
- SQL Server Management Studio (recommended)

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Chandan-Tippari-KK/ProductManagement-WebAPI.git
cd ProductManagement-WebAPI
```

### 2. Configure Application Secrets

The application uses **.NET User Secrets** to store sensitive configuration during local development.

Configure the following settings using the .NET CLI:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_SQL_SERVER_CONNECTION_STRING>" --project ".\ProductManagement.Api\ProductManagement.Api.csproj"

dotnet user-secrets set "Jwt:Issuer" "ProductManagement.Api" --project ".\ProductManagement.Api\ProductManagement.Api.csproj"

dotnet user-secrets set "Jwt:Audience" "ProductManagement.Client" --project ".\ProductManagement.Api\ProductManagement.Api.csproj"

dotnet user-secrets set "Jwt:SecretKey" "<YOUR_JWT_SECRET_KEY>" --project ".\ProductManagement.Api\ProductManagement.Api.csproj"
```

The JWT signing key must be at least 32 bytes long.

Never commit actual database credentials, connection strings, signing keys, or access tokens to source control.

### 3. Configure the Database

The application uses **Microsoft SQL Server** with **Entity Framework Core** for database operations.

After configuring the database connection string through .NET User Secrets, apply the existing EF Core migrations to create the required database schema.

Make sure the SQL Server instance is running before executing the migration command.

Run the following command from the solution root directory:

```powershell
dotnet ef database update --project ".\ProductManagement.Infrastructure\ProductManagement.Infrastructure.csproj" --startup-project ".\ProductManagement.Api\ProductManagement.Api.csproj"
```

This command applies the existing migrations and creates the required database tables.

**Note:** Do not delete or recreate an existing database containing important data. The command above applies pending migrations; it is not a database reset operation.

### 4. Restore Dependencies

```bash
dotnet restore ProductManagement.sln
```

### 5. Build the Solution

```bash
dotnet build ProductManagement.sln
```

### 6. Run the API

```bash
dotnet run --project ProductManagement.Api/ProductManagement.Api.csproj
```

Open the Swagger URL displayed in the terminal to explore and test the API.

## Security Notes

- Sensitive configuration should be stored outside source control.
- Use .NET User Secrets for local development.
- Never commit passwords, signing keys, tokens, or private certificates.
- Use a secure configuration provider for production secrets.

## Author

**Chandan Tippari K K**

GitHub: [Chandan-Tippari-KK](https://github.com/Chandan-Tippari-KK)

LinkedIn: [Chandan Tippari K K](https://www.linkedin.com/in/chandan-tippari-k-k/)