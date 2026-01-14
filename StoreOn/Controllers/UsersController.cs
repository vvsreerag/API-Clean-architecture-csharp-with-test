using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreOn.Application.Common;
using StoreOn.Application.DTOs.User;
using StoreOn.Application.Interfaces;

namespace StoreOn.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(Guid id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound(ApiResponse<UserDto>.FailureResponse(
                    "User not found",
                    new List<string> { $"User with ID {id} does not exist" }));
            }

            return Ok(ApiResponse<UserDto>.SuccessResponse(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse<UserDto>.FailureResponse(
                "An error occurred while retrieving user",
                new List<string> { ex.Message }));
        }
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetAllUsers()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResponse(users));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all users");
            return StatusCode(500, ApiResponse<IEnumerable<UserDto>>.FailureResponse(
                "An error occurred while retrieving users",
                new List<string> { ex.Message }));
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteUser(Guid id)
    {
        try
        {
            var result = await _userService.DeleteUserAsync(id);

            if (!result)
            {
                return NotFound(ApiResponse<bool>.FailureResponse(
                    "User not found",
                    new List<string> { $"User with ID {id} does not exist" }));
            }

            return Ok(ApiResponse<bool>.SuccessResponse(true, "User deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse<bool>.FailureResponse(
                "An error occurred while deleting user",
                new List<string> { ex.Message }));
        }
    }
}
