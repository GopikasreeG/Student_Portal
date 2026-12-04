using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Data;
using StudentPortal.Api.Models;
using StudentPortal.Api.Services;

namespace StudentPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserRepository users, IPasswordHasher hasher, ITokenService tokens, ILogger<AuthController> logger)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
        _logger = logger;
    }

    /// <summary>Registers a Student or Teacher account.</summary>
    /// <remarks>The password is stored hashed (PBKDF2). Designation must be "Teacher" or "Student".</remarks>
    /// <response code="201">Account created.</response>
    /// <response code="400">Invalid data (designation, date of birth, ...).</response>
    /// <response code="409">The email is already registered.</response>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (request is null)
            return BadRequest(new { message = "Request body is required." });

        if (!Designations.TryNormalize(request.Designation, out var designation))
            return BadRequest(new { message = "Designation must be 'Teacher' or 'Student'." });

        if (request.DateOfBirth.Date >= DateTime.Today)
            return BadRequest(new { message = "Date of birth must be in the past." });

        try
        {
            var email = request.Email.Trim().ToLowerInvariant();

            if (await _users.EmailExistsAsync(email))
                return Conflict(new { message = "An account with this email already exists." });

            var user = new User
            {
                Name = request.Name.Trim(),
                DateOfBirth = request.DateOfBirth.Date,
                Designation = designation,
                Email = email,
                PasswordHash = _hasher.Hash(request.Password)
            };

            user.Id = await _users.CreateAsync(user);
            return StatusCode(StatusCodes.Status201Created, new { message = "Account created.", id = user.Id });
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error while registering a user");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "A database error occurred." });
        }
    }

    /// <summary>Logs in and returns a JWT.</summary>
    /// <remarks>Copy the returned token, click "Authorize" in Swagger and paste it to call the protected endpoints.</remarks>
    /// <response code="200">Token plus name, email and role.</response>
    /// <response code="400">Email or password missing.</response>
    /// <response code="401">Wrong email or password.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Email and password are required." });

        try
        {
            var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());

            if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(new LoginResponse
            {
                Token = _tokens.CreateToken(user),
                Name = user.Name,
                Email = user.Email,
                Role = user.Designation
            });
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error while logging in");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "A database error occurred." });
        }
    }
}
