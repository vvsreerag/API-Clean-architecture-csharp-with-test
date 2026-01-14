# Database Migration Commands

## Install Entity Framework Core Tools (if not already installed)

```bash
dotnet tool install --global dotnet-ef
```

Or update to latest version:

```bash
dotnet tool update --global dotnet-ef
```

## Create Initial Migration

```bash
dotnet ef migrations add InitialCreate --project StoreOn
```

## Apply Migration to Database

```bash
dotnet ef database update --project StoreOn
```

## Additional Migration Commands

### List all migrations
```bash
dotnet ef migrations list --project StoreOn
```

### Remove last migration (if not applied)
```bash
dotnet ef migrations remove --project StoreOn
```

### Generate SQL script
```bash
dotnet ef migrations script --project StoreOn
```

### Update to specific migration
```bash
dotnet ef database update <MigrationName> --project StoreOn
```

### Drop database
```bash
dotnet ef database drop --project StoreOn
```

## Connection String Options

### SQL Server LocalDB (Default)
```json
"Server=(localdb)\\mssqllocaldb;Database=StoreOnDb;Trusted_Connection=true;TrustServerCertificate=true;"
```

### SQL Server with Windows Authentication
```json
"Server=localhost;Database=StoreOnDb;Trusted_Connection=true;TrustServerCertificate=true;"
```

### SQL Server with SQL Authentication
```json
"Server=localhost;Database=StoreOnDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

### Azure SQL Database
```json
"Server=tcp:yourserver.database.windows.net,1433;Database=StoreOnDb;User ID=yourusername;Password=yourpassword;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

## Troubleshooting

### If you get "Build failed" error
Make sure to restore packages first:
```bash
dotnet restore
dotnet build
```

### If migrations folder doesn't exist
The migrations will be created in the project root by default. You can specify a custom location:
```bash
dotnet ef migrations add InitialCreate --output-dir Infrastructure/Data/Migrations
```
