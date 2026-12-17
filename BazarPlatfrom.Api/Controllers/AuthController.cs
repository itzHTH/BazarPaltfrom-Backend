using BazarPlatform.Application.DTOs.Auth;
using BazarPlatform.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BazarPlatfrom.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("login")]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var res = await _authService.LoginAsync(request, cancellationToken);
        
        if(!res.Succeeded)
        {
         return BadRequest(res);
        }
        
        return Ok(res);
    }
    
    [HttpPost("register")]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var res = await _authService.RegisterAsync(request, cancellationToken);
        
        if(!res.Succeeded)
        {
            return BadRequest(res);
        }
        
        return Ok(res);
    }
    
    [HttpPost("refresh-token")]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest token, CancellationToken cancellationToken)
    {
        var res = await _authService.RefreshTokenAsync(token, cancellationToken);
        
        if(!res.Succeeded)
        {
            return BadRequest(res);
        }
        
        return Ok(res);
    }
    
    [HttpPost("logout")]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest token, CancellationToken cancellationToken)
    {
        var res = await _authService.RevokeTokenAsync(token, cancellationToken);
        
        if(!res.Succeeded)
        {
            return BadRequest(res);
        }
        
        return Ok(res);
    }
}