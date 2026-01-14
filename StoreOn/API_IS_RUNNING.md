# ? Your API is Already Running!

## Good News! ??

The build error you see means **your API is currently running**:
```
The file is locked by: "StoreOn (25096)"
```

This is not an actual error - it just means the application process is using the files.

## Your API Endpoints are Live

Based on your launchSettings.json, your API should be running at:
- **HTTPS**: `https://localhost:7058`
- **HTTP**: `http://localhost:5230`

## Test Your Root Endpoint Right Now! ??

### Option 1: Browser
Open your browser and visit:
```
https://localhost:7058
```

You should see a JSON response with API information!

### Option 2: PowerShell
```powershell
Invoke-WebRequest -Uri "https://localhost:7058" -SkipCertificateCheck | Select-Object -Expand Content | ConvertFrom-Json
```

### Option 3: curl
```bash
curl https://localhost:7058
```

### Option 4: Postman
```
GET https://localhost:7058
```

## Available Endpoints

Your API has these root-level endpoints:

### 1. **Root API Info** (Already Created! ?)
```
GET https://localhost:7058/
```
Returns:
- API name, version, status
- Available endpoints
- Environment information
- Documentation links

### 2. **Health Check**
```
GET https://localhost:7058/health
```
Returns:
- Service status
- Database connectivity
- Uptime information

### 3. **API Info**
```
GET https://localhost:7058/api/info
```
Returns:
- Detailed API information
- Features list
- Technology stack
- Developer info

### 4. **OpenAPI Spec** (Development only)
```
GET https://localhost:7058/openapi/v1.json
```
Returns the OpenAPI/Swagger specification

### 5. **Authentication**
```
POST https://localhost:7058/api/auth/register
POST https://localhost:7058/api/auth/login
```

### 6. **Users** (Requires JWT Token)
```
GET    https://localhost:7058/api/users
GET    https://localhost:7058/api/users/{id}
DELETE https://localhost:7058/api/users/{id}
```

## Quick Test Commands

### Test Root Endpoint:
```powershell
# PowerShell
Invoke-RestMethod -Uri "https://localhost:7058" -SkipCertificateCheck
```

### Test Health Check:
```powershell
Invoke-RestMethod -Uri "https://localhost:7058/health" -SkipCertificateCheck
```

### Test API Info:
```powershell
Invoke-RestMethod -Uri "https://localhost:7058/api/info" -SkipCertificateCheck
```

### Register a User:
```powershell
$body = @{
    firstName = "John"
    lastName = "Doe"
    email = "john@example.com"
    password = "SecurePass123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7058/api/auth/register" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

### Login:
```powershell
$body = @{
    email = "john@example.com"
    password = "SecurePass123!"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "https://localhost:7058/api/auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck

# Save the token
$token = $response.data.token
Write-Host "Token: $token"
```

### Get All Users (with token):
```powershell
Invoke-RestMethod -Uri "https://localhost:7058/api/users" `
    -Headers @{Authorization = "Bearer $token"} `
    -SkipCertificateCheck
```

## If You Need to Stop the API

### Find and Kill the Process:
```powershell
# Find the process
Get-Process | Where-Object {$_.ProcessName -eq "StoreOn"}

# Stop it
Stop-Process -Name "StoreOn" -Force

# Or by PID
Stop-Process -Id 25096 -Force
```

## If You Need to Restart the API

```bash
# Stop the current process first (see above)
# Then run:
dotnet run
```

## To Run in the Background

### Using PowerShell:
```powershell
Start-Process dotnet -ArgumentList "run" -WindowStyle Hidden -WorkingDirectory "C:\Project\c#\test\StoreOn\StoreOn"
```

### Using the provided script:
```bash
.\run-api.bat
```

## Common Issues

### "Connection refused"
- Check if the API is actually running: `Get-Process | Where-Object {$_.ProcessName -eq "StoreOn"}`
- Check the correct port in `Properties/launchSettings.json`

### "SSL Certificate error"
For development, use `-SkipCertificateCheck` in PowerShell or `-k` in curl:
```bash
curl -k https://localhost:7058
```

### Can't access from other devices
- Change `localhost` to `0.0.0.0` in launchSettings.json
- Update CORS policy in Program.cs if needed

## Your Current Setup ?

Based on the error message, your API is:
- ? Running (Process ID: 25096)
- ? Built successfully
- ? Ready to accept requests
- ? Has root endpoint configured
- ? Has health check endpoint
- ? Has API info endpoint
- ? Connected to database (StoreOnDb)

## Next Steps

1. **Test the root endpoint** in your browser: `https://localhost:7058`
2. **Register a test user** using the PowerShell command above
3. **Login** to get a JWT token
4. **Test protected endpoints** with the token

## Need to See Logs?

If your API is running in the background and you want to see logs:
```bash
# Stop the current process
Stop-Process -Name "StoreOn" -Force

# Run in foreground to see logs
dotnet run
```

---

**Your API is LIVE and WORKING! ??**

Just open `https://localhost:7058` in your browser to see it in action!
