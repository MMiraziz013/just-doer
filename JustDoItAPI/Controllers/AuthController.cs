using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.Auth.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IAuthService authService,
    IWebHostEnvironment env) : ControllerBase
{
    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        var result = await authService.RegisterAsync(request);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        SetRefreshTokenCookie(result.Value.RefreshToken);

        return Ok(result.Value.Response);
    }

    /// <summary>
    /// Login with phone and password
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var result = await authService.LoginAsync(request);
        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        SetRefreshTokenCookie(result.Value.RefreshToken);
        return Ok(result.Value.Response);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh()
    {
        if (!Request.Cookies.TryGetValue("refresh_token", out var refreshToken))
            return Unauthorized(new { error = "Missing refresh token" });

        var result = await authService.RefreshAsync(refreshToken);
        if (result.IsFailure)
        {
            ClearRefreshTokenCookie();           // clear the cookie if refresh failed
            return Unauthorized(new { error = result.Error });
        }

        return result.IsFailure ? BadRequest(new {error = result.Error}) : Ok(result.Value.Response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue("refresh_token", out var refreshToken))
            await authService.RevokeRefreshTokenAsync(refreshToken);

        ClearRefreshTokenCookie();
        return NoContent();
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = !env.IsDevelopment(),       // false on localhost, true everywhere else
            SameSite = SameSiteMode.Strict,
            Path = "/api/auth",                   // scoped to auth endpoints only
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            IsEssential = true                    // GDPR-friendly: always allowed
        });
    }

    private void ClearRefreshTokenCookie() =>
        Response.Cookies.Delete("refresh_token", new CookieOptions
        {
            Path = "/api/auth",                   // must match the path used to set
            Secure = !env.IsDevelopment(),
            SameSite = SameSiteMode.Strict,
        });
}