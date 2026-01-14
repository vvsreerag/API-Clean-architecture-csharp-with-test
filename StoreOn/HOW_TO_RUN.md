# ?? How to Run Your StoreOn API

## Prerequisites ?

You've already completed:
- ? Docker SQL Server is running
- ? Database created (`StoreOnDb`)
- ? Migrations applied
- ? Code pushed to GitHub

## Step-by-Step Running Instructions

### Method 1: Using Visual Studio

1. **Open the project in Visual Studio**
2. **Press F5** or click the **Run** button
3. The API will start automatically

### Method 2: Using Command Line

#### Option A: Simple Run
```bash
dotnet run --project StoreOn
```

#### Option B: Using the startup script
**Windows:**
```bash
.\run-api.bat
```

**Linux/Mac:**
```bash
chmod +x run-api.sh
./run-api.sh
```

### Method 3: Using Visual Studio Code

1. Open the project folder in VS Code
2. Press `F5` or go to **Run > Start Debugging**
3. Or open Terminal and run:
```bash
dotnet run
```

## Your API URLs

Once running, the API will be available at:
- **HTTPS**: `https://localhost:7058`
- **HTTP**: `http://localhost:5230`

## ? Test the Root Endpoint (Quick Verification)

### 1. Root API Information
**Open in Browser or use curl:**
```bash
# Browser
https://localhost:7058/

# Or with curl
curl https://localhost:7058/ -k
```

**Expected Response:**
```json
{
  "name": "StoreOn API",
  "version": "1.0.0",
  "status": "Running",
  "description": "Enterprise-level Clean Architecture API with User Authentication",
  "environment": "Development",
  "timestamp": "2024-01-14T12:00:00Z",
  "endpoints": {
    "auth": {
      "register": "/api/auth/register",
      "login": "/api/auth/login"
    },
    "users": {
      "getAll": "/api/users",
      "getById": "/api/users/{id}",
      "delete": "/api/users/{id}"
    },
    "info": {
      "health": "/health",
      "apiInfo": "/api/info"
    }
  },
  "documentation": {
    "openAPI": "/openapi/v1.json",
    "postman": "StoreOn.postman_collection.json"
  }
}
```

### 2. Health Check
```bash
# Browser
https://localhost:7058/health

# Or with curl
curl https://localhost:7058/health -k
```

**Expected Response:**
```json
{
  "status": "Healthy",
  "service": "StoreOn API",
  "database": "Connected",
  "timestamp": "2024-01-14T12:00:00Z",
  "uptime": "120 seconds"
}
```

### 3. API Information
```bash
# Browser
https://localhost:7058/api/info

# Or with curl
curl https://localhost:7058/api/info -k
```

## ?? Test Authentication Endpoints

### 1. Register a New User

**PowerShell:**
```powershell
$body = @{
    firstName = "John"
    lastName = "Doe"
    email = "john@example.com"
    password = "SecurePass123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7058/api/auth/register" `
    -Method Post `
    -Body $body `
    -ContentType "application/json" `
    -SkipCertificateCheck
```

**curl (Windows CMD):**
```cmd
curl -X POST https://localhost:7058/api/auth/register -k ^
  -H "Content-Type: application/json" ^
  -d "{\"firstName\":\"John\",\"lastName\":\"Doe\",\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}"
```

**curl (PowerShell):**
```powershell
curl.exe -X POST https://localhost:7058/api/auth/register -k `
  -H "Content-Type: application/json" `
  -d '{\"firstName\":\"John\",\"lastName\":\"Doe\",\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}'
```

**Expected Response:**
```json
{
  "success": true,
  "message": "User registered successfully",
  "data": {
    "userId": "guid-here",
    "email": "john@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-01-21T12:00:00Z"
  },
  "errors": []
}
```

### 2. Login

**PowerShell:**
```powershell
$loginBody = @{
    email = "john@example.com"
    password = "SecurePass123!"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "https://localhost:7058/api/auth/login" `
    -Method Post `
    -Body $loginBody `
    -ContentType "application/json" `
    -SkipCertificateCheck

# Save the token
$token = $response.data.token
Write-Host "Token: $token"
```

**curl:**
```cmd
curl -X POST https://localhost:7058/api/auth/login -k ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"john@example.com\",\"password\":\"SecurePass123!\"}"
```

**Copy the `token` from the response!**

### 3. Get All Users (Protected - Requires Token)

**PowerShell:**
```powershell
# Using the token from login
Invoke-RestMethod -Uri "https://localhost:7058/api/users" `
    -Method Get `
    -Headers @{ Authorization = "Bearer $token" } `
    -SkipCertificateCheck
```

**curl:**
```cmd
curl -X GET https://localhost:7058/api/users -k ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## ?? Using Postman (Recommended)

1. **Import the collection:**
   - Open Postman
   - Click **Import**
   - Select `StoreOn.postman_collection.json`

2. **Set variables:**
   - Click on the collection
   - Go to **Variables** tab
   - Set `baseUrl` to `https://localhost:7058`

3. **Test the endpoints:**
   - Root ? Get API Info
   - Auth ? Register User
   - Auth ? Login User (this will give you a token)
   - Copy the token from login response
   - Set the `token` variable
   - Users ? Get All Users

## ?? Troubleshooting

### Port Already in Use
If you get "port already in use" error:

**Option 1: Stop running process**
```powershell
# Find the process using port 7058
netstat -ano | findstr :7058

# Kill the process (replace PID with the actual process ID)
taskkill /PID <PID> /F
```

**Option 2: Change the port**
Edit `Properties/launchSettings.json`:
```json
"applicationUrl": "https://localhost:7059;http://localhost:5231"
```

### Database Connection Error
```bash
# Verify Docker SQL Server is running
docker ps

# Restart container if needed
docker restart <container-id>

# Test database connection
dotnet ef database update --connection "Server=localhost,1433;Database=StoreOnDb;User Id=sa;Password=2468@Sree;TrustServerCertificate=true;"
```

### Build Error "File is locked"
The application is already running. Stop it first:
- **Visual Studio**: Press Shift+F5
- **Command Line**: Press Ctrl+C
- **Task Manager**: End the StoreOn.exe process

## ?? All Available Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | ? | Root API info |
| GET | `/health` | ? | Health check |
| GET | `/api/info` | ? | API details |
| POST | `/api/auth/register` | ? | Register user |
| POST | `/api/auth/login` | ? | Login user |
| GET | `/api/users` | ? | Get all users |
| GET | `/api/users/{id}` | ? | Get user by ID |
| DELETE | `/api/users/{id}` | ? | Delete user |

## ?? Quick Test Checklist

- [ ] API starts without errors
- [ ] Root endpoint (`/`) returns API info
- [ ] Health check (`/health`) shows "Healthy" and "Connected"
- [ ] Can register a new user
- [ ] Can login with registered user
- [ ] Receive JWT token on login
- [ ] Can access protected endpoints with token
- [ ] Can get all users
- [ ] Can get user by ID
- [ ] Can delete user

## ?? Production Deployment

When ready for production:

1. **Update secrets:**
```bash
# Use environment variables or Azure Key Vault
set ConnectionStrings__DefaultConnection="your-production-connection"
set JwtSettings__SecretKey="your-production-secret-key"
```

2. **Publish the app:**
```bash
dotnet publish -c Release -o ./publish
```

3. **Run in production:**
```bash
cd publish
dotnet StoreOn.dll
```

## ?? Next Steps

- Add more entities (Products, Orders, etc.)
- Implement refresh tokens
- Add email verification
- Implement password reset
- Add role-based authorization
- Set up logging with Serilog
- Add API versioning
- Implement rate limiting
- Add caching with Redis
- Set up CI/CD pipeline

---

**Your API is ready! Happy coding! ??**
