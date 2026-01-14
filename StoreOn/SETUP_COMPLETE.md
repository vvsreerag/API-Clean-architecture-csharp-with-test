# ? Setup Complete - You're Ready to Go!

## Your Docker SQL Server Configuration

Your database is configured with:
```
Server: localhost,1433
Database: StoreOnDb
User: sa
Password: 2468@Sree (configured in launchSettings.json)
```

## What's Already Set Up ?

1. ? **Connection string configured** in `Properties/launchSettings.json`
2. ? **Environment variables** ready to use
3. ? **Docker SQL Server** running on port 1433
4. ? **Project structure** following Clean Architecture
5. ? **All dependencies** installed

## Next Steps - Run These Commands:

### Step 1: Create the Database
```bash
# Create migration
dotnet ef migrations add InitialCreate

# Apply migration to create database
dotnet ef database update
```

### Step 2: Run the Application
```bash
dotnet run
```

The API will start at:
- HTTPS: `https://localhost:7058`
- HTTP: `http://localhost:5230`

### Step 3: Test the API

**Register a new user:**
```bash
curl -X POST https://localhost:7058/api/auth/register ^
  -H "Content-Type: application/json" ^
  -d "{\"firstName\":\"John\",\"lastName\":\"Doe\",\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}"
```

**Login:**
```bash
curl -X POST https://localhost:7058/api/auth/login ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}"
```

Copy the `token` from the login response, then:

**Get all users (protected endpoint):**
```bash
curl -X GET https://localhost:7058/api/users ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## Environment Variable Methods

### Currently Using: launchSettings.json ?
Your connection string is in `Properties/launchSettings.json` and works automatically with `dotnet run`.

### For Better Security: User Secrets (Recommended)
```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"
```

### For Production: Environment Variables
```powershell
# PowerShell
$env:ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"
```

**See `ENVIRONMENT_SETUP.md` for all options and detailed explanations.**

## Helpful Commands

### Docker Management
```bash
# Check if container is running
docker ps

# View container logs
docker logs <container-id>

# Stop container
docker stop <container-id>

# Start container
docker start <container-id>

# Remove container
docker rm -f <container-id>
```

### Database Management
```bash
# Create new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# List migrations
dotnet ef migrations list

# Remove last migration (if not applied)
dotnet ef migrations remove

# Drop database
dotnet ef database drop
```

### Project Commands
```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run project
dotnet run

# Clean build artifacts
dotnet clean
```

## Troubleshooting

### Docker Container Not Running?
```bash
# Restart your container
docker start <container-id>

# Or create a new one
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=2468@Sree" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

### Connection String Issues?
Check these files contain your connection string:
- `Properties/launchSettings.json` ? (Currently active)
- `appsettings.json` (Placeholder only)

### Migration Fails?
```bash
# Make sure Docker SQL Server is running
docker ps

# Try dropping and recreating
dotnet ef database drop -f
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Documentation Files

- ?? `QUICKSTART.md` - Fast setup guide
- ?? `ENVIRONMENT_SETUP.md` - **Detailed environment variable guide** ?
- ?? `README.md` - Complete documentation
- ?? `MIGRATION_GUIDE.md` - Database migration help
- ?? `PROJECT_STRUCTURE.md` - Architecture overview

## Quick Verification Script

Run the setup checker:

**Windows:**
```bash
check-setup.bat
```

**Linux/Mac:**
```bash
chmod +x check-setup.sh
./check-setup.sh
```

## Security Notes

?? **Important for Production:**
1. Change the JWT `SecretKey` in `appsettings.json`
2. Use strong passwords
3. Use User Secrets or Environment Variables (not launchSettings.json)
4. Never commit passwords to Git
5. Use HTTPS only

## You're All Set! ??

Your enterprise-level API is ready with:
- ? Clean Architecture
- ? Entity Framework Core
- ? JWT Authentication
- ? Docker SQL Server
- ? Environment Variables
- ? Professional folder structure

Run `dotnet ef database update` and `dotnet run` to start! ??
