#!/bin/bash

echo "===================================="
echo "Starting StoreOn API"
echo "===================================="
echo ""

cd StoreOn

echo "Setting environment variables..."
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"

echo ""
echo "Starting application..."
echo ""
echo "API will be available at:"
echo "- HTTPS: https://localhost:7058"
echo "- HTTP:  http://localhost:5230"
echo ""
echo "Press Ctrl+C to stop the server"
echo ""

dotnet run
