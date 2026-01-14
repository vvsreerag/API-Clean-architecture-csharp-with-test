# Project Structure Overview

## Complete File Structure

```
StoreOn/
?
??? ?? Domain/                                    # Core business logic & entities
?   ??? ?? Entities/
?   ?   ??? ?? User.cs                           # User entity with properties
?   ??? ?? Interfaces/
?       ??? ?? IUserRepository.cs                # User repository contract
?       ??? ?? IUnitOfWork.cs                    # Unit of work pattern
?
??? ?? Application/                               # Application business rules
?   ??? ?? DTOs/                                 # Data Transfer Objects
?   ?   ??? ?? Auth/
?   ?   ?   ??? ?? RegisterRequestDto.cs        # Registration request model
?   ?   ?   ??? ?? LoginRequestDto.cs           # Login request model
?   ?   ?   ??? ?? AuthResponseDto.cs           # Auth response with token
?   ?   ??? ?? User/
?   ?       ??? ?? UserDto.cs                    # User data transfer object
?   ?
?   ??? ?? Interfaces/                           # Service contracts
?   ?   ??? ?? IAuthService.cs                  # Authentication service interface
?   ?   ??? ?? IUserService.cs                  # User service interface
?   ?   ??? ?? ITokenService.cs                 # Token service interface
?   ?
?   ??? ?? Services/                             # Business logic implementation
?   ?   ??? ?? AuthService.cs                   # Authentication logic
?   ?   ??? ?? UserService.cs                   # User management logic
?   ?
?   ??? ?? Common/
?       ??? ?? ApiResponse.cs                    # Standardized API response wrapper
?
??? ?? Infrastructure/                            # External concerns
?   ??? ?? Data/
?   ?   ??? ?? ApplicationDbContext.cs          # EF Core DbContext
?   ?
?   ??? ?? Repositories/                         # Data access implementations
?   ?   ??? ?? UserRepository.cs                # User repository implementation
?   ?   ??? ?? UnitOfWork.cs                    # Unit of work implementation
?   ?
?   ??? ?? Security/
?       ??? ?? TokenService.cs                   # JWT token generation/validation
?
??? ?? Controllers/                               # API endpoints
?   ??? ?? AuthController.cs                     # /api/auth endpoints
?   ??? ?? UsersController.cs                    # /api/users endpoints
?
??? ?? Program.cs                                 # Application entry point & DI config
??? ?? StoreOn.csproj                            # Project file with dependencies
?
??? ?? appsettings.json                          # Configuration (connection strings, JWT)
??? ?? appsettings.Development.json              # Development-specific settings
?
??? ?? README.md                                  # Full documentation
??? ?? QUICKSTART.md                             # Quick setup guide
??? ?? MIGRATION_GUIDE.md                        # Database migration instructions
??? ?? PROJECT_STRUCTURE.md                      # This file
??? ?? StoreOn.postman_collection.json          # Postman API collection
??? ?? .gitignore                                # Git ignore rules
```

## Layer Dependencies

```
???????????????????????????????????????
?         Controllers (API)            ?  ? Entry point
?  - AuthController                    ?
?  - UsersController                   ?
???????????????????????????????????????
               ? depends on
               ?
???????????????????????????????????????
?      Application Layer               ?  ? Business logic
?  - Services (AuthService, etc.)      ?
?  - DTOs                              ?
?  - Interfaces                        ?
???????????????????????????????????????
               ? depends on
               ?
???????????????????????????????????????
?        Domain Layer                  ?  ? Core entities
?  - Entities (User)                   ?
?  - Interfaces (IRepository, etc.)    ?
???????????????????????????????????????
               ?
               ? implemented by
               ?
???????????????????????????????????????
?     Infrastructure Layer             ?  ? Implementation
?  - DbContext                         ?
?  - Repositories                      ?
?  - TokenService                      ?
???????????????????????????????????????
```

## Data Flow

### Registration Flow
```
User Request
    ?
AuthController.Register()
    ?
AuthService.RegisterAsync()
    ?
UserRepository.AddAsync()
    ?
DbContext.SaveChangesAsync()
    ?
TokenService.GenerateJwtToken()
    ?
Return AuthResponseDto with JWT
```

### Login Flow
```
User Request
    ?
AuthController.Login()
    ?
AuthService.LoginAsync()
    ?
UserRepository.GetByEmailAsync()
    ?
BCrypt.Verify(password)
    ?
TokenService.GenerateJwtToken()
    ?
Return AuthResponseDto with JWT
```

### Protected Endpoint Flow
```
User Request with JWT
    ?
JWT Middleware validates token
    ?
UsersController (Authorized)
    ?
UserService
    ?
UserRepository
    ?
Return data
```

## Key Components

### Domain Layer (Core)
- **Entities**: Core business objects (User)
- **Interfaces**: Contracts for repositories
- **No dependencies** on other layers

### Application Layer
- **Services**: Business logic implementation
- **DTOs**: Data contracts for API
- **Interfaces**: Service contracts
- **Depends only on Domain**

### Infrastructure Layer
- **DbContext**: EF Core database context
- **Repositories**: Data access implementation
- **Security**: JWT token handling
- **Implements Domain interfaces**

### API Layer
- **Controllers**: HTTP endpoints
- **Depends on Application layer**
- **Entry point for requests**

## Design Patterns Used

1. **Repository Pattern** - Abstracts data access
2. **Unit of Work Pattern** - Manages transactions
3. **Dependency Injection** - Loose coupling
4. **DTO Pattern** - Separates domain from API contracts
5. **Service Layer Pattern** - Business logic encapsulation
6. **Clean Architecture** - Separation of concerns

## NuGet Packages

```xml
- Microsoft.AspNetCore.OpenApi (10.0.2)
- Microsoft.AspNetCore.Authentication.JwtBearer (10.0.2)
- Microsoft.EntityFrameworkCore (10.0.2)
- Microsoft.EntityFrameworkCore.SqlServer (10.0.2)
- Microsoft.EntityFrameworkCore.Tools (10.0.2)
- BCrypt.Net-Next (4.0.3)
- System.IdentityModel.Tokens.Jwt (8.3.1)
```

## API Endpoints Summary

| Method | Endpoint | Auth Required | Description |
|--------|----------|---------------|-------------|
| POST | /api/auth/register | No | Register new user |
| POST | /api/auth/login | No | Login user |
| GET | /api/users | Yes | Get all users |
| GET | /api/users/{id} | Yes | Get user by ID |
| DELETE | /api/users/{id} | Yes | Delete user |

## Configuration Files

### appsettings.json
- Connection strings
- JWT settings (SecretKey, Issuer, Audience)
- Logging configuration

### Program.cs
- Service registration (DI)
- Middleware configuration
- Authentication/Authorization setup
- CORS policy
- Database context registration
