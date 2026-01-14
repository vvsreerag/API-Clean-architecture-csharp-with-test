using Microsoft.AspNetCore.Mvc;
using StoreOn.Application.Common;
using StoreOn.Application.DTOs.Auth;
using StoreOn.Application.Interfaces;

namespace StoreOn.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request);

            if (result == null)
            {
                return BadRequest(ApiResponse<AuthResponseDto>.FailureResponse(
                    "Registration failed. Email already exists.",
                    new List<string> { "Email is already registered" }));
            }

            _logger.LogInformation("User registered successfully: {Email}", request.Email);
            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "User registered successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for email: {Email}", request.Email);
            return StatusCode(500, ApiResponse<AuthResponseDto>.FailureResponse(
                "An error occurred during registration",
                new List<string> { ex.Message }));
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(ApiResponse<AuthResponseDto>.FailureResponse(
                    "Invalid credentials or inactive account",
                    new List<string> { "Email or password is incorrect" }));
            }

            _logger.LogInformation("User logged in successfully: {Email}", request.Email);
            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Login successful"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
            return StatusCode(500, ApiResponse<AuthResponseDto>.FailureResponse(
                "An error occurred during login",
                new List<string> { ex.Message }));
        }
    }
}
