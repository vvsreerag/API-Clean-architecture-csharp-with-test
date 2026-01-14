# Environment Variable Setup Guide

## Database Connection String Configuration

Your Docker SQL Server is running with:
- Server: `localhost,1433`
- User: `sa`
- Password: `2468@Sree`
- Database: `StoreOnDb`

## Method 1: Using launchSettings.json (Recommended for Development)

? **Already configured!** The `Properties/launchSettings.json` file contains your connection string.

When you run:
```bash
dotnet run
```

The app will automatically use the environment variable from `launchSettings.json`.

## Method 2: User Secrets (Most Secure for Development)

### Setup User Secrets:

```bash
# Initialize user secrets
dotnet user-secrets init

# Set the connection string
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"

# Set JWT secret
dotnet user-secrets set "JwtSettings:SecretKey" "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForProduction!"

# List all secrets
dotnet user-secrets list
```

### Benefits:
- Secrets stored outside your project folder
- Not committed to git
- Per-developer configuration
- Works automatically in Development environment

## Method 3: System Environment Variables

### Windows (PowerShell):
```powershell
# Set for current session
$env:ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"

# Set permanently (requires restart)
[System.Environment]::SetEnvironmentVariable('ConnectionStrings__DefaultConnection', 'Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;', 'User')
```

### Windows (Command Prompt):
```cmd
setx ConnectionStrings__DefaultConnection "Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"
```

### Linux/Mac (Bash):
```bash
# Set for current session
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"

# Set permanently (add to ~/.bashrc or ~/.zshrc)
echo 'export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"' >> ~/.bashrc
source ~/.bashrc
```

## Method 4: Command Line (One-time Run)

### Windows (PowerShell):
```powershell
$env:ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"; dotnet run
```

### Linux/Mac:
```bash
ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;" dotnet run
```

## Method 5: appsettings.Production.json (For Production)

Create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-prod-server;Database=StoreOnDb;User Id=sa;Password=YourProductionPassword;TrustServerCertificate=true;"
  },
  "JwtSettings": {
    "SecretKey": "YourProductionSecretKeyAtLeast32CharactersLong!",
    "Issuer": "StoreOnAPI",
    "Audience": "StoreOnClient"
  }
}
```

**Note:** This file is in `.gitignore` and won't be committed.

## Method 6: Docker Environment Variables

If running the app in Docker:

```yaml
# docker-compose.yml
version: '3.8'
services:
  api:
    build: .
    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;
      - ASPNETCORE_ENVIRONMENT=Production
    ports:
      - "5000:8080"
    depends_on:
      - sqlserver
  
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=2468@Sree
    ports:
      - "1433:1433"
```

## Environment Variable Naming Convention

In .NET, configuration hierarchy uses **double underscores** (`__`):

```
appsettings.json structure:
{
  "ConnectionStrings": {
    "DefaultConnection": "..."
  }
}

Environment variable name:
ConnectionStrings__DefaultConnection
```

More examples:
- `JwtSettings__SecretKey` ? `JwtSettings:SecretKey`
- `Logging__LogLevel__Default` ? `Logging:LogLevel:Default`

## Verify Configuration

Create this test endpoint to verify your configuration:

Add to `Program.cs` (before `app.Run()`):
```csharp
app.MapGet("/debug/config", (IConfiguration config) =>
{
    return new
    {
        ConnectionString = config.GetConnectionString("DefaultConnection")?.Replace(config.GetConnectionString("DefaultConnection")?.Split("Password=")[1].Split(";")[0] ?? "", "***HIDDEN***"),
        Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
    };
}).RequireAuthorization(); // Remove this line if testing without auth
```

## Priority Order (Highest to Lowest)

.NET loads configuration in this order (later sources override earlier):

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. User Secrets (Development only)
4. Environment Variables
5. Command-line arguments

## Quick Test

After setting environment variables:

```bash
# Test database connection
dotnet ef database update

# Run the app
dotnet run

# Test registration
curl -X POST https://localhost:7058/api/auth/register \
  -H "Content-Type: application/json" \
  -d "{\"firstName\":\"Test\",\"lastName\":\"User\",\"email\":\"test@example.com\",\"password\":\"SecurePass123!\"}"
```

## Security Best Practices

? **DO:**
- Use User Secrets for development
- Use environment variables in production
- Use Azure Key Vault or AWS Secrets Manager for cloud
- Keep production passwords complex and rotated

? **DON'T:**
- Commit passwords to git
- Share production credentials
- Use weak passwords
- Hard-code connection strings in code

## Troubleshooting

### Connection Failed
```bash
# Check if SQL Server container is running
docker ps

# Check container logs
docker logs <container-id>

# Test connection with sqlcmd
docker exec -it <container-id> /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "2468@Sree"
```

### Environment Variable Not Working
```bash
# Windows: Verify variable is set
echo $env:ConnectionStrings__DefaultConnection

# Linux/Mac: Verify variable is set
echo $ConnectionStrings__DefaultConnection

# In code: Add logging
var connString = configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"Connection String: {connString}");
```

## Current Setup Summary

? Your Docker SQL Server is configured  
? `launchSettings.json` has the connection string  
? Ready to run with `dotnet run`  

The connection string in `launchSettings.json` will override `appsettings.json` when running in Development mode.
