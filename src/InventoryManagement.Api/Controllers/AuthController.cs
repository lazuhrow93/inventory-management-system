using System.ComponentModel.DataAnnotations;
using InventoryManagement.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

public record RegisterRequest(
    [Required, StringLength(50)] string Username,
    [Required, StringLength(128, MinimumLength = 8)] string Password);

public record LoginRequest(
    [Required, StringLength(50)] string Username,
    [Required, StringLength(128)] string Password);

public record TokenResponse(string AccessToken);

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class AuthController(
    IAuthenticationService authenticationService,
    ITokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<TokenResponse>> Register(RegisterRequest request)
    {
        var user = await authenticationService.CreateAsync(request.Username, request.Password);
        if (user is null)
            return Problem("Username is already taken.", statusCode: StatusCodes.Status409Conflict);

        return new TokenResponse(tokenService.CreateToken(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        var user = await authenticationService.Authorize(request.Username, request.Password);
        if (user is null)
            return Unauthorized();

        return new TokenResponse(tokenService.CreateToken(user));
    }
}
