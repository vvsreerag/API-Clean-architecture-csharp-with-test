#!/bin/bash

echo "===================================="
echo "StoreOn API - Environment Checker"
echo "===================================="
echo ""

echo "[1/4] Checking Docker Container..."
docker ps -a --filter "ancestor=mcr.microsoft.com/mssql/server:2022-latest" --format "table {{.ID}}\t{{.Status}}\t{{.Ports}}"
echo ""

echo "[2/4] Testing SQL Server Connection..."
CONTAINER_ID=$(docker ps -q --filter "ancestor=mcr.microsoft.com/mssql/server:2022-latest")
if [ -n "$CONTAINER_ID" ]; then
    docker exec -it $CONTAINER_ID /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "2468@Sree" -Q "SELECT @@VERSION"
else
    echo "No SQL Server container found!"
fi
echo ""

echo "[3/4] Checking .NET Environment..."
dotnet --version
echo ""

echo "[4/4] Checking EF Core Tools..."
dotnet ef --version
echo ""

echo "===================================="
echo "Configuration Summary:"
echo "===================================="
echo "Database Server: localhost,1433"
echo "Database Name: StoreOnDb"
echo "User: sa"
echo "Connection: Configured in launchSettings.json"
echo ""

echo "Next Steps:"
echo "1. Run: dotnet ef migrations add InitialCreate"
echo "2. Run: dotnet ef database update"
echo "3. Run: dotnet run"
echo ""
