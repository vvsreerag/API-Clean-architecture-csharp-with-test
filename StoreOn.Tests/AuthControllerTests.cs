using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using StoreOn.Application.Common;
using StoreOn.Application.DTOs.Auth;
using StoreOn.Application.Interfaces;
using StoreOn.Controllers;
using Xunit;

namespace StoreOn.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _authServiceMock = new Mock<IAuthService>();
        _loggerMock = new Mock<ILogger<AuthController>>();
        _controller = new AuthController(_authServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Register_Returns_BadRequest_When_Service_Returns_Null()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = "Password@1"
        };

        _authServiceMock
            .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequestDto>()))
            .ReturnsAsync((AuthResponseDto?)null);

        // Act
        var result = await _controller.Register(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<AuthResponseDto>>(badRequestResult.Value);
        Assert.False(apiResponse.Success);
        Assert.Contains("Email is already registered", apiResponse.Errors);
    }

    [Fact]
    public async Task Register_Returns_Ok_When_Service_Returns_Response()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            Password = "Password@1"
        };

        var response = new AuthResponseDto
        {
            UserId = Guid.NewGuid(),
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Token = "token",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        _authServiceMock
            .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequestDto>()))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.Register(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<AuthResponseDto>>(okResult.Value);
        Assert.True(apiResponse.Success);
        Assert.Equal(response.Email, apiResponse.Data?.Email);
    }

    [Fact]
    public async Task Login_Returns_Unauthorized_When_Service_Returns_Null()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "invalid@example.com",
            Password = "wrong"
        };

        _authServiceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginRequestDto>()))
            .ReturnsAsync((AuthResponseDto?)null);

        // Act
        var result = await _controller.Login(request);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<AuthResponseDto>>(unauthorizedResult.Value);
        Assert.False(apiResponse.Success);
        Assert.Contains("Email or password is incorrect", apiResponse.Errors);
    }

    [Fact]
    public async Task Login_Returns_Ok_When_Service_Returns_Response()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "user@example.com",
            Password = "Password@1"
        };

        var response = new AuthResponseDto
        {
            UserId = Guid.NewGuid(),
            Email = request.Email,
            FirstName = "First",
            LastName = "Last",
            Token = "token",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        _authServiceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginRequestDto>()))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.Login(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var apiResponse = Assert.IsType<ApiResponse<AuthResponseDto>>(okResult.Value);
        Assert.True(apiResponse.Success);
        Assert.Equal(response.Email, apiResponse.Data?.Email);
    }
}
