# Product Management Web API

A RESTful Product Management Web API developed using ASP.NET Core 8, C#, SQL Server, and Onion Architecture.

## Overview

This project demonstrates backend application development using layered architecture, CQRS, MediatR, Entity Framework Core, authentication, authorization, and refresh-token management.

## Technology Stack

- C#
- ASP.NET Core 8 Web API
- SQL Server
- Entity Framework Core
- MediatR
- CQRS
- Onion Architecture
- Repository Pattern
- JWT Authentication
- Refresh Token Authentication
- Role-Based Authorization
- FluentValidation
- Swagger / OpenAPI
- Dependency Injection

## Solution Structure

```text
ProductManagement-WebAPI/
|-- ProductManagement.Api/
|   |-- Controllers/
|   |-- Middleware/
|-- ProductManagement.Application/
|   |-- Behaviors/
|   |-- Commands/
|   |-- DTOs/
|   |-- Interfaces/
|   |-- Queries/
|   |-- Validators/
|-- ProductManagement.Domain/
|   |-- Constants/
|   |-- Entities/
|-- ProductManagement.Infrastructure/
|   |-- Configuration/
|   |-- Data/
|   |-- Migrations/
|   |-- Repositories/
|   |-- Services/
|-- ProductManagement.sln
|-- .gitignore
|-- README.md
```

## Features

### Product Management

- Create, retrieve, update, and delete products.
- Retrieve products by ID.
- Search products.
- Pagination and filtering.
- Partial product updates using PATCH.
- Product upsert functionality.

### Authentication and Authorization

- User registration and login.
- JWT-based authentication.
- Refresh-token generation and rotation.
- Refresh-token revocation during logout.
- Secure refresh-token hashing.
- Role-based authorization with User and Admin roles.

### Application Architecture

- Onion Architecture with separate layers.
- CQRS using MediatR.
- Repository Pattern.
- Dependency Injection.
- DTO-based request and response handling.
- FluentValidation with validation pipeline behavior.
- Centralized exception-handling middleware.

### API Documentation

- Swagger / OpenAPI integration.
- API testing through Swagger UI and HTTP clients.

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

### 3. Restore Dependencies

```bash
dotnet restore ProductManagement.sln
```

### 4. Build the Solution

```bash
dotnet build ProductManagement.sln
```

### 5. Run the API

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