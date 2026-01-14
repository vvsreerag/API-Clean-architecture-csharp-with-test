# StoreOn - Enterprise Level API

## Architecture Overview

This project follows **Clean Architecture** principles with clear separation of concerns:

### Folder Structure

```
StoreOn/
?
??? Domain/                          # Enterprise Business Rules
?   ??? Entities/                   # Domain entities
?   ?   ??? User.cs
?   ??? Interfaces/                 # Domain interfaces
?       ??? IUserRepository.cs
?       ??? IUnitOfWork.cs
?
??? Application/                     # Application Business Rules
?   ??? DTOs/                       # Data Transfer Objects
?   ?   ??? Auth/
?   ?   ?   ??? RegisterRequestDto.cs
?   ?   ?   ??? LoginRequestDto.cs
?   ?   ?   ??? AuthResponseDto.cs
?   ?   ??? User/
?   ?       ??? UserDto.cs
?   ??? Interfaces/                 # Application service interfaces
?   ?   ??? IAuthService.cs
?   ?   ??? IUserService.cs
?   ?   ??? ITokenService.cs
?   ??? Services/                   # Application services
?   ?   ??? AuthService.cs
?   ?   ??? UserService.cs
?   ??? Common/                     # Shared application logic
?       ??? ApiResponse.cs
?
??? Infrastructure/                  # Frameworks & Drivers
?   ??? Data/                       # Database context
?   ?   ??? ApplicationDbContext.cs
?   ??? Repositories/               # Repository implementations
?   ?   ??? UserRepository.cs
?   ?   ??? UnitOfWork.cs
?   ??? Security/                   # Security implementations
?       ??? TokenService.cs
?
??? Controllers/                     # API Controllers
    ??? AuthController.cs
    ??? UsersController.cs
```

## Technologies Used

- **.NET 10.0** - Latest .NET framework
- **Entity Framework Core** - Professional ORM
- **SQL Server** - Database
- **JWT Bearer Authentication** - Secure token-based authentication
- **BCrypt.Net** - Password hashing
- **Repository Pattern** - Data access abstraction
- **Unit of Work Pattern** - Transaction management

## Features

### Authentication & Authorization
- User Registration with validation
- User Login with JWT tokens
- Password hashing with BCrypt
- Token-based authentication
- Protected API endpoints

### User Management
- Get user by ID
- Get all users
- Delete user
- Email uniqueness validation

## Getting Started

### Prerequisites
- .NET 10.0 SDK
- SQL Server (LocalDB or SQL Server instance)

### Installation

1. **Restore NuGet packages:**
```bash
dotnet restore
```

2. **Update database connection string** in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Your connection string here"
}
```

3. **Update JWT Secret Key** in `appsettings.json`:
```json
"JwtSettings": {
  "SecretKey": "Your-Super-Secret-Key-At-Least-32-Characters-Long"
}
```

4. **Create database migration:**
```bash
dotnet ef migrations add InitialCreate
```

5. **Update database:**
```bash
dotnet ef database update
```

6. **Run the application:**
```bash
dotnet run
```

## API Endpoints

### Authentication

#### Register User
```
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "SecurePass123!"
}
```

#### Login User
```
POST /api/auth/login
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "SecurePass123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "userId": "guid",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-01-15T10:00:00Z"
  },
  "errors": []
}
```

### Users (Protected - Requires Authentication)

#### Get User by ID
```
GET /api/users/{id}
Authorization: Bearer {token}
```

#### Get All Users
```
GET /api/users
Authorization: Bearer {token}
```

#### Delete User
```
DELETE /api/users/{id}
Authorization: Bearer {token}
```

## Password Requirements

- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- At least one special character (@$!%*?&)

## Security Features

- Passwords are hashed using BCrypt
- JWT tokens expire after 7 days
- Email addresses are stored in lowercase
- Unique email constraint
- Token validation on protected endpoints

## Architecture Benefits

1. **Separation of Concerns** - Each layer has a specific responsibility
2. **Testability** - Business logic is isolated and easy to test
3. **Maintainability** - Clear structure makes code easy to maintain
4. **Scalability** - Easy to add new features
5. **Dependency Inversion** - High-level modules don't depend on low-level modules

## Best Practices Implemented

- ? Clean Architecture
- ? Repository Pattern
- ? Unit of Work Pattern
- ? Dependency Injection
- ? DTOs for data transfer
- ? Async/Await throughout
- ? Proper error handling
- ? Logging
- ? Validation
- ? CORS configuration
- ? Secure password storage

## Project Structure Explanation

### Domain Layer
Contains enterprise business rules and entities. No dependencies on other layers.

### Application Layer
Contains application-specific business rules. Depends only on Domain layer.

### Infrastructure Layer
Contains implementations for external concerns (database, security). Depends on Application and Domain layers.

### API Layer (Controllers)
Entry point for the application. Depends on Application layer.

## Next Steps

1. Add email verification
2. Implement password reset functionality
3. Add role-based authorization
4. Implement refresh tokens
5. Add API versioning
6. Add Swagger/OpenAPI documentation
7. Implement rate limiting
8. Add integration tests
9. Add health checks
10. Implement caching with Redis

## License

This is a template project for enterprise-level API development.
