using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LightBDD.Framework;
using LightBDD.Framework.Scenarios;
using LightBDD.XUnit2;
using Xunit;
using StoreOn.Application.DTOs.Auth;

namespace StoreOn.Tests.E2E.LightBdd;

[FeatureDescription("Authentication API End-to-end scenarios")] 
public partial class E2E_AuthFeatures : FeatureFixture
{
    private readonly HttpClient _client;

    public E2E_AuthFeatures()
    {
        // Use test server
        var factory = new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>();
        _client = factory.CreateClient();
    }

    [Scenario]
    public async Task Register_and_Login_Successful()
    {
        await Runner.RunScenarioAsync(
            Given_a_register_request,
            When_post_register,
            Then_register_should_succeed,
            When_post_login_with_registered_credentials,
            Then_login_should_succeed);
    }

    private RegisterRequestDto _registerRequest = null!;
    private HttpResponseMessage _registerResponse = null!;
    private LoginRequestDto _loginRequest = null!;
    private HttpResponseMessage _loginResponse = null!;

    private Task Given_a_register_request()
    {
        _registerRequest = new RegisterRequestDto
        {
            FirstName = "E2E",
            LastName = "Tester",
            Email = $"e2e.{System.Guid.NewGuid()}@example.com",
            Password = "Password@1"
        };

        return Task.CompletedTask;
    }

    private async Task When_post_register()
    {
        _registerResponse = await _client.PostAsJsonAsync("/api/auth/register", _registerRequest);
    }

    private async Task Then_register_should_succeed()
    {
        _registerResponse.EnsureSuccessStatusCode();
        var apiResponse = await _registerResponse.Content.ReadFromJsonAsync<StoreOn.Application.Common.ApiResponse<AuthResponseDto>>();
        if (apiResponse == null || !apiResponse.Success)
            throw new System.Exception("Register did not return a successful ApiResponse");
    }

    private Task When_post_login_with_registered_credentials()
    {
        _loginRequest = new LoginRequestDto
        {
            Email = _registerRequest.Email,
            Password = _registerRequest.Password
        };

        return _client.PostAsJsonAsync("/api/auth/login", _loginRequest)
            .ContinueWith(t => _loginResponse = t.Result!);
    }

    private async Task Then_login_should_succeed()
    {
        _loginResponse.EnsureSuccessStatusCode();
        var apiResponse = await _loginResponse.Content.ReadFromJsonAsync<StoreOn.Application.Common.ApiResponse<AuthResponseDto>>();
        if (apiResponse == null || !apiResponse.Success)
            throw new System.Exception("Login did not return a successful ApiResponse");
    }
}
