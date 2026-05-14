using E_Commerce_API.Data.Repositories;
using E_Commerce_API.Models.Domain;
using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace E_Commerce_API.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IConfiguration> _configMock = new();

    public AuthServiceTests()
    {
        _configMock.Setup(c => c["Jwt:Key"]).Returns("super-secret-key-for-unit-tests-32chars!");
        _configMock.Setup(c => c["Jwt:Issuer"]).Returns("test-issuer");
        _configMock.Setup(c => c["Jwt:Audience"]).Returns("test-audience");
    }

    private AuthService CreateSut() => new(_userRepoMock.Object, _configMock.Object);


    [Fact]
    public async Task Register_InvalidEmail_ThrowsArgumentException()
    {
        var sut = CreateSut();
        var req = new RegisterRequest { Email = "not-an-email", Password = "Valid1!ab", Name = "Alice" };

        await Assert.ThrowsAsync<ArgumentException>(() => sut.RegisterAsync(req));
    }

    [Fact]
    public async Task Register_WeakPassword_TooShort_ThrowsArgumentException()
    {
        var sut = CreateSut();
        var req = new RegisterRequest { Email = "alice@example.com", Password = "Ab1!", Name = "Alice" };

        await Assert.ThrowsAsync<ArgumentException>(() => sut.RegisterAsync(req));
    }

    [Theory]
    [InlineData("alllowercase1!")]
    [InlineData("ALLUPPERCASE1!")]
    [InlineData("NoDigitsHere!!")]
    [InlineData("NoSpecial1234a")]
    public async Task Register_WeakPassword_MissingRequirements_ThrowsArgumentException(string password)
    {
        var sut = CreateSut();
        var req = new RegisterRequest { Email = "alice@example.com", Password = password, Name = "Alice" };

        await Assert.ThrowsAsync<ArgumentException>(() => sut.RegisterAsync(req));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsArgumentException()
    {
        var existing = new User { Id = 1, Email = "alice@example.com", Name = "Alice", PasswordHash = "hash" };
        _userRepoMock.Setup(r => r.GetUserByEmailAsync("alice@example.com")).ReturnsAsync(existing);

        var sut = CreateSut();
        var req = new RegisterRequest { Email = "alice@example.com", Password = "Valid1!ab", Name = "Alice" };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => sut.RegisterAsync(req));
        Assert.Contains("already exists", ex.Message);
    }

    [Fact]
    public async Task Register_ValidRequest_CreatesUserAndReturnsTrue()
    {
        _userRepoMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _userRepoMock.Setup(r => r.CreateUserAsync(It.IsAny<User>())).ReturnsAsync(true);

        var sut = CreateSut();
        var req = new RegisterRequest { Email = "alice@example.com", Password = "Valid1!ab", Name = "Alice" };

        var result = await sut.RegisterAsync(req);

        Assert.True(result);
        _userRepoMock.Verify(r => r.CreateUserAsync(It.Is<User>(u =>
            u.Email == req.Email && u.Name == req.Name)), Times.Once);
    }

    [Fact]
    public async Task Register_ValidRequest_StoresHashedPassword()
    {
        string? capturedHash = null;
        _userRepoMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _userRepoMock.Setup(r => r.CreateUserAsync(It.IsAny<User>()))
            .Callback<User>(u => capturedHash = u.PasswordHash)
            .ReturnsAsync(true);

        var sut = CreateSut();
        var req = new RegisterRequest { Email = "alice@example.com", Password = "Valid1!ab", Name = "Alice" };

        await sut.RegisterAsync(req);

        Assert.NotNull(capturedHash);
        Assert.NotEqual(req.Password, capturedHash);
        Assert.True(BCrypt.Net.BCrypt.Verify(req.Password, capturedHash));
    }


    [Fact]
    public async Task Login_UserNotFound_ReturnsNull()
    {
        _userRepoMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var sut = CreateSut();
        var result = await sut.LoginAsync(new LoginRequest { Email = "nobody@example.com", Password = "any" });

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        var user = new User
        {
            Id = 1,
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Correct1!pw")
        };
        _userRepoMock.Setup(r => r.GetUserByEmailAsync("alice@example.com")).ReturnsAsync(user);

        var sut = CreateSut();
        var result = await sut.LoginAsync(new LoginRequest { Email = "alice@example.com", Password = "Wrong1!pw" });

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsLoginDtoWithToken()
    {
        const string password = "Correct1!pw";
        var user = new User
        {
            Id = 1,
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };
        _userRepoMock.Setup(r => r.GetUserByEmailAsync("alice@example.com")).ReturnsAsync(user);

        var sut = CreateSut();
        var result = await sut.LoginAsync(new LoginRequest { Email = "alice@example.com", Password = password });

        Assert.NotNull(result);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(user.Name, result.Name);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }
}
