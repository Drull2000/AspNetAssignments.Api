using AspNetAssignments.Api.Entity;
using AspNetAssignments.Api.Features.User.Command.CreateUser;
using AspNetAssignments.Api.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspNetAssignments.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _sender;
    private readonly UserManager<User> _userManager;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _tokenService;

    public AuthController(
        ISender sender,
        UserManager<User> userManager,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenService tokenService)
    {
        _sender = sender;
        _userManager = userManager;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateUserCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            "User");
        var userId = await _sender.Send(command, cancellationToken);
        return Created($"api/users/{userId}", new { Id = userId });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || user.PasswordHash is null)
        {
            return Unauthorized("Invalid email or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Invalid email or password.");
        }

        var token = _tokenService.CreateToken(user, [user.Role]);
        return Ok(new { AccessToken = token });
    }

    public sealed record RegisterRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password);

    public sealed record LoginRequest(string Email, string Password);
}
