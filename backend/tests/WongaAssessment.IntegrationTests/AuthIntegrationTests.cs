using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WongaAssessment.API.Models;
using WongaAssessment.Infrastructure.Data;
using Xunit;

namespace WongaAssessment.IntegrationTests;

/// <summary>
/// Integration tests. Uses in-memory DB so no PostgreSQL needed.
/// </summary>
public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_Returns201_AndToken()
    {
        var request = new RegisterRequest
        {
            FirstName = "Integration",
            LastName = "Test",
            Email = $"test{Guid.NewGuid():N}@example.com",
            Password = "Password123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(authResponse);
        Assert.NotEmpty(authResponse.Token);
        Assert.Equal(request.FirstName, authResponse.User.FirstName);
        Assert.Equal(request.Email, authResponse.User.Email);
    }

    [Fact]
    public async Task Register_ThenLogin_ReturnsToken()
    {
        var email = $"login{Guid.NewGuid():N}@example.com";
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            FirstName = "Login",
            LastName = "User",
            Email = email,
            Password = "TestPass123!"
        });

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = email,
            Password = "TestPass123!"
        });

        Assert.True(loginResponse.IsSuccessStatusCode);
        var authResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(authResponse);
        Assert.NotEmpty(authResponse.Token);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "wrongpassword"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetUserDetails_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/users/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_Login_GetUserDetails_ReturnsUserInfo()
    {
        var email = $"fullflow{Guid.NewGuid():N}@example.com";
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            FirstName = "Full",
            LastName = "Flow",
            Email = email,
            Password = "FlowPass123!"
        });
        var authResponse = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(authResponse);

        _client.DefaultRequestHeaders.Clear();
        _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {authResponse.Token}");

        var userResponse = await _client.GetAsync("/api/users/me");
        Assert.True(userResponse.IsSuccessStatusCode);
        var user = await userResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(user);
        Assert.Equal("Full", user.FirstName);
        Assert.Equal("Flow", user.LastName);
        Assert.Equal(email, user.Email);
    }
}
