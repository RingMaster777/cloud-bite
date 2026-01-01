using CloudBite.DTOs;
using CloudBite.Services;
using Microsoft.AspNetCore.Mvc;

namespace CloudBite.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request.Email, request.Password);
        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterUserRequest request)
    {
        var user = await _authService.RegisterUserAsync(
            request.Email, 
            request.Password, 
            request.FullName, 
            request.Role
        );
        
        var userDto = new UserDto(user.Id, user.Email, user.FullName, user.Role);
        return CreatedAtAction(nameof(Login), userDto);
    }
}

public record RegisterUserRequest(string Email, string Password, string FullName, string Role);
