using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StoreOn.Application.Interfaces;
using StoreOn.Application.Services;
using StoreOn.Domain.Interfaces;
using StoreOn.Infrastructure.Data;
using StoreOn.Infrastructure.Repositories;
using StoreOn.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// Add Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Add Controllers
builder.Services.AddControllers();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add OpenAPI/Swagger
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Root API endpoint
app.MapGet("/", () => new
{
    Name = "StoreOn API",
    Version = "1.0.0",
    Status = "Running",
    Description = "Enterprise-level Clean Architecture API with User Authentication",
    Environment = app.Environment.EnvironmentName,
    Timestamp = DateTime.UtcNow,
    Endpoints = new
    {
        Auth = new
        {
            Register = "/api/auth/register",
            Login = "/api/auth/login"
        },
        Users = new
        {
            GetAll = "/api/users",
            GetById = "/api/users/{id}",
            Delete = "/api/users/{id}"
        },
        Info = new
        {
            Health = "/health",
            ApiInfo = "/api/info"
        }
    },
    Documentation = new
    {
        OpenAPI = "/openapi/v1.json",
        Postman = "StoreOn.postman_collection.json"
    }
})
.WithName("Root")
.WithTags("Info")
.AllowAnonymous();

// Health check endpoint
app.MapGet("/health", async (ApplicationDbContext dbContext) =>
{
    try
    {
        // Check database connectivity
        var canConnect = await dbContext.Database.CanConnectAsync();
        
        return Results.Ok(new
        {
            Status = canConnect ? "Healthy" : "Unhealthy",
            Service = "StoreOn API",
            Database = canConnect ? "Connected" : "Disconnected",
            Timestamp = DateTime.UtcNow,
            Uptime = Environment.TickCount64 / 1000 + " seconds"
        });
    }
    catch (Exception ex)
    {
        return Results.Ok(new
        {
            Status = "Unhealthy",
            Service = "StoreOn API",
            Database = "Error",
            Error = ex.Message,
            Timestamp = DateTime.UtcNow
        });
    }
})
.WithName("HealthCheck")
.WithTags("Health")
.AllowAnonymous();

// API Info endpoint
app.MapGet("/api/info", () => new
{
    ApiName = "StoreOn API",
    Version = "1.0.0",
    Description = "Enterprise-level API with Clean Architecture",
    Features = new[]
    {
        "User Authentication & Authorization",
        "JWT Token-based Security",
        "Entity Framework Core",
        "Repository Pattern",
        "Unit of Work Pattern",
        "Clean Architecture"
    },
    Technology = new
    {
        Framework = ".NET 10",
        Database = "SQL Server",
        ORM = "Entity Framework Core",
        Authentication = "JWT Bearer"
    },
    Developer = new
    {
        GitHub = "https://github.com/vvsreerag/API-Clean-architecture-csharp"
    }
})
.WithName("ApiInfo")
.WithTags("Info")
.AllowAnonymous();

app.Run();

// Expose the implicit Program class for WebApplicationFactory in integration tests
public partial class Program { }
