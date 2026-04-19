using Microsoft.AspNetCore.Mvc;
using Backend.Services;
using Backend.DataTransfere.Requests;
using Backend.DataTransfere.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Backend.Configurations;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly JwtSettings _jwtSettings;

    public AuthController(
        AuthService authService,
        IOptions<JwtSettings> jwtSettings)
    {
        _authService = authService;
        _jwtSettings = jwtSettings.Value;
    }


    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult> RegisterUser([FromBody] RegisterRequest registerRequest)
    {
        await _authService.RegisterUser(registerRequest);
        

        return Ok();
    }


    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<string>>> Login([FromBody] LoginRequest loginRequest)
    {
        var response = await _authService.ValidateUser(loginRequest);

        Response.Cookies.Append("token", response.Data!, new CookieOptions
        {
           HttpOnly = true,
           Secure = true, // HTTPS only
           SameSite = SameSiteMode.None, // Required for cross-origin (localhost:3000 → localhost:7000)
           Expires = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes) 
        });

        return response;
    }

    [HttpPost("logout")]
    public ActionResult Logout()
    {
        Response.Cookies.Delete("jwt");
        return Ok();
    }
}