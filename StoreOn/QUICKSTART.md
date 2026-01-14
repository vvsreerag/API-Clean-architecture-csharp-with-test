# Quick Start Guide

## 1. Setup Database

### Your Docker SQL Server Setup ?

You've already set up Docker SQL Server with:
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=2468@Sree" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

**Connection configured in `Properties/launchSettings.json`:**
- Server: `localhost,1433`
- Database: `StoreOnDb`
- User: `sa`
- Password: `2468@Sree`

### Verify Docker Container is Running:
```bash
# Check if container is running
docker ps

# Check logs if needed
docker logs <container-id>
```

### Alternative Setup Methods

#### Option A: Using SQL Server LocalDB
```json
"Server=(localdb)\\mssqllocaldb;Database=StoreOnDb;Trusted_Connection=true;TrustServerCertificate=true;"
```

#### Option B: Different Docker Password
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Password" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

Then update the connection string in `Properties/launchSettings.json`.

## 2. Configure Environment Variables

### Current Setup (Already Done! ?)

The connection string is configured in `Properties/launchSettings.json` and will be used automatically when you run the app.

### For Better Security - Use User Secrets (Recommended):

```bash
# Initialize user secrets
dotnet user-secrets init

# Set database connection
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"

# Verify
dotnet user-secrets list
```

**See `ENVIRONMENT_SETUP.md` for more options**

## 2. Run Migrations

```bash
# Install EF Core tools if not already installed
dotnet tool install --global dotnet-ef

# Create migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

## 3. Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7000` (or your configured port)
- HTTP: `http://localhost:5000` (or your configured port)

## 4. Test the API

### Using curl:

**Register a user:**
```bash
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d "{\"firstName\":\"John\",\"lastName\":\"Doe\",\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}"
```

**Login:**
```bash
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}"
```

**Get all users (requires token from login):**
```bash
curl -X GET https://localhost:7000/api/users \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Using Postman:
1. Import `StoreOn.postman_collection.json`
2. Update the `baseUrl` variable with your API URL
3. Register a user
4. Login and copy the token
5. Set the `token` variable with your JWT token
6. Test protected endpoints

### Using Swagger/OpenAPI:
Navigate to the OpenAPI endpoint in your browser (in Development mode):
- `https://localhost:7000/openapi/v1.json`

## 5. Verify Installation

Check that these folders exist:
```
StoreOn/
??? Domain/
?   ??? Entities/
?   ??? Interfaces/
??? Application/
?   ??? DTOs/
?   ??? Interfaces/
?   ??? Services/
?   ??? Common/
??? Infrastructure/
?   ??? Data/
?   ??? Repositories/
?   ??? Security/
??? Controllers/
```

## 6. Common Issues

### Build Errors
```bash
dotnet clean
dotnet restore
dotnet build
```

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database is created: `dotnet ef database update`

### Migration Issues
```bash
# Remove all migrations and start fresh
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 7. Production Deployment Checklist

- [ ] Change JWT SecretKey to a secure random string
- [ ] Update connection string for production database
- [ ] Enable HTTPS only
- [ ] Configure proper CORS policy
- [ ] Set up proper logging
- [ ] Enable rate limiting
- [ ] Add API versioning
- [ ] Set up health checks
- [ ] Configure environment variables
- [ ] Review security headers

## 8. Development Workflow

1. Make changes to code
2. Create new migration if database schema changed:
   ```bash
   dotnet ef migrations add YourMigrationName
   ```
3. Update database:
   ```bash
   dotnet ef database update
   ```
4. Run and test:
   ```bash
   dotnet run
   ```

## Need Help?

Check the following files:
- `README.md` - Full documentation
- `MIGRATION_GUIDE.md` - Database migration help
- `StoreOn.postman_collection.json` - API testing examples
