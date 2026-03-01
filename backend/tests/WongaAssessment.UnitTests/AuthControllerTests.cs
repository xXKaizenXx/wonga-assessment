using Microsoft.AspNetCore.Mvc;
using Moq;
using WongaAssessment.API.Controllers;
using WongaAssessment.API.Models;
using WongaAssessment.Core.Entities;
using WongaAssessment.Core.Interfaces;
using Xunit;

namespace WongaAssessment.UnitTests;

/// <summary>
/// AuthController tests. Mocks repo, hasher, and token service.
/// </summary>
public class AuthControllerTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(
            _userRepoMock.Object,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenEmailExists()
    {
        var request = new RegisterRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "existing@test.com",
            Password = "Password123!"
        };

        _userRepoMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync(new User { Email = request.Email });

        var result = await _controller.Register(request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task Register_ReturnsCreated_WhenSuccessful()
    {
        var request = new RegisterRequest
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "new@test.com",
            Password = "Password123!"
        };

        var createdUser = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = "hashed",
            CreatedAt = DateTime.UtcNow
        };

        _userRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync((User?)null);
        _passwordHasherMock.Setup(h => h.Hash(request.Password)).Returns("hashed");
        _userRepoMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync(createdUser);
        _tokenServiceMock.Setup(t => t.GenerateToken(It.IsAny<User>()))
            .Returns(("jwt-token", DateTime.UtcNow.AddHours(1)));

        var result = await _controller.Register(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var response = Assert.IsType<AuthResponse>(createdResult.Value);
        Assert.Equal("jwt-token", response.Token);
        Assert.Equal("Jane", response.User.FirstName);
        Assert.Equal("new@test.com", response.User.Email);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
    {
        var request = new LoginRequest { Email = "nobody@test.com", Password = "pass" };
        _userRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync((User?)null);

        var result = await _controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordInvalid()
    {
        var request = new LoginRequest { Email = "user@test.com", Password = "wrong" };
        var user = new User { Id = Guid.NewGuid(), Email = request.Email, PasswordHash = "hash" };
        _userRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(user);
        _passwordHasherMock.Setup(h => h.Verify(request.Password, user.PasswordHash)).Returns(false);

        var result = await _controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_ReturnsOk_WhenCredentialsValid()
    {
        var request = new LoginRequest { Email = "user@test.com", Password = "correct" };
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Test",
            LastName = "User",
            Email = request.Email,
            PasswordHash = "hash"
        };
        _userRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(user);
        _passwordHasherMock.Setup(h => h.Verify(request.Password, user.PasswordHash)).Returns(true);
        _tokenServiceMock.Setup(t => t.GenerateToken(user))
            .Returns(("valid-jwt", DateTime.UtcNow.AddHours(1)));

        var result = await _controller.Login(request);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AuthResponse>(okResult.Value);
        Assert.Equal("valid-jwt", response.Token);
        Assert.Equal(user.Email, response.User.Email);
    }
}
