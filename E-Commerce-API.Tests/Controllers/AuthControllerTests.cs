using E_Commerce_API.Controllers;
using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace E_Commerce_API.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock = new();
    private AuthController CreateSut() => new(_authServiceMock.Object);

    // ── Register ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Register_ServiceReturnsTrue_Returns200Ok()
    {
        _authServiceMock.Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>())).ReturnsAsync(true);

        var result = await CreateSut().Register(new RegisterRequest
        {
            Email = "alice@example.com",
            Password = "Valid1!pw",
            Name = "Alice"
        });

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Register_ServiceReturnsFalse_ReturnsBadRequest()
    {
        _authServiceMock.Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>())).ReturnsAsync(false);

        var result = await CreateSut().Register(new RegisterRequest
        {
            Email = "alice@example.com",
            Password = "Valid1!pw",
            Name = "Alice"
        });

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Register_ServiceThrowsArgumentException_ReturnsBadRequestWithMessage()
    {
        const string errorMessage = "User with this email already exists.";
        _authServiceMock.Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>()))
            .ThrowsAsync(new ArgumentException(errorMessage));

        var result = await CreateSut().Register(new RegisterRequest
        {
            Email = "alice@example.com",
            Password = "Valid1!pw",
            Name = "Alice"
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(errorMessage, badRequest.Value);
    }

    // ── Login ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithLoginDto()
    {
        var loginDto = new LoginDto { Token = "jwt-token", Email = "alice@example.com", Name = "Alice" };
        _authServiceMock.Setup(s => s.LoginAsync(It.IsAny<LoginRequest>())).ReturnsAsync(loginDto);

        var result = await CreateSut().Login(new LoginRequest { Email = "alice@example.com", Password = "pw" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(loginDto, ok.Value);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsUnauthorized()
    {
        _authServiceMock.Setup(s => s.LoginAsync(It.IsAny<LoginRequest>())).ReturnsAsync((LoginDto?)null);

        var result = await CreateSut().Login(new LoginRequest { Email = "nobody@example.com", Password = "wrong" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
