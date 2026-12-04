using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StudentPortal.Api.Controllers;
using StudentPortal.Api.Data;
using StudentPortal.Api.Models;
using StudentPortal.Api.Services;

namespace StudentPortal.Tests;

public class AuthControllerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();

    private AuthController CreateSut() =>
        new(_users.Object, _hasher.Object, _tokens.Object, NullLogger<AuthController>.Instance);

    private static RegisterRequest ValidRegister() => new()
    {
        Name = "Asha",
        DateOfBirth = new DateTime(2000, 1, 1),
        Designation = "teacher",
        Email = "Asha@Example.com",
        Password = "StrongPass1"
    };

    [Fact]
    public async Task Register_ValidRequest_Returns201_AndStoresHashedPassword()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _users.Setup(u => u.CreateAsync(It.IsAny<User>())).ReturnsAsync(7);
        _hasher.Setup(h => h.Hash("StrongPass1")).Returns("HASHED");

        var result = await CreateSut().Register(ValidRegister());

        Assert.Equal(201, Assert.IsType<ObjectResult>(result).StatusCode);
        _users.Verify(u => u.CreateAsync(It.Is<User>(x =>
            x.PasswordHash == "HASHED" &&
            x.Email == "asha@example.com" &&
            x.Designation == "Teacher")), Times.Once);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        _users.Setup(u => u.EmailExistsAsync("asha@example.com")).ReturnsAsync(true);

        var result = await CreateSut().Register(ValidRegister());

        Assert.IsType<ConflictObjectResult>(result);
        _users.Verify(u => u.CreateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Register_InvalidDesignation_ReturnsBadRequest()
    {
        var request = ValidRegister();
        request.Designation = "Principal";

        var result = await CreateSut().Register(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Register_FutureDateOfBirth_ReturnsBadRequest()
    {
        var request = ValidRegister();
        request.DateOfBirth = DateTime.Today.AddDays(1);

        var result = await CreateSut().Register(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Register_WhenSqlException_Returns500()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>())).ThrowsAsync(SqlExceptionFactory.Create());

        var result = await CreateSut().Register(ValidRegister());

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndRole()
    {
        var user = new User { Id = 1, Name = "Asha", Email = "asha@example.com", Designation = "Student", PasswordHash = "H" };
        _users.Setup(u => u.GetByEmailAsync("asha@example.com")).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("pw", "H")).Returns(true);
        _tokens.Setup(t => t.CreateToken(user)).Returns("jwt-token");

        var result = await CreateSut().Login(new LoginRequest { Email = "ASHA@example.com", Password = "pw" });

        var response = Assert.IsType<LoginResponse>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal("jwt-token", response.Token);
        Assert.Equal("Student", response.Role);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsUnauthorized()
    {
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var result = await CreateSut().Login(new LoginRequest { Email = "nobody@example.com", Password = "pw" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var user = new User { Email = "asha@example.com", PasswordHash = "H" };
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(It.IsAny<string>(), "H")).Returns(false);

        var result = await CreateSut().Login(new LoginRequest { Email = "asha@example.com", Password = "bad" });

        Assert.IsType<UnauthorizedObjectResult>(result);
        _tokens.Verify(t => t.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Login_EmptyBody_ReturnsBadRequest()
    {
        var result = await CreateSut().Login(new LoginRequest { Email = "", Password = "" });

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
