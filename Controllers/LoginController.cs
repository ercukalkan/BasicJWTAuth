using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using JWT_Practice.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using JWT_Practice.Services.Interfaces;

namespace JWT_Practice.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(
    ILogger<LoginController> _logger,
    IAuthService authService,
    ITokenService tokenService) : Controller
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequestDTO loginRequest)
    {
        TokenResponseDTO tokenResponse = tokenService.GenerateTokenResponse(new TokenRequestDTO { UserName = loginRequest.UserName });

        _logger.LogCritical("JWT TOKEN HAS BEEN CREATED FOR User: {USERNAME}", loginRequest.UserName!);

        return Ok(authService.Login(loginRequest, tokenResponse.Token!));
    }
}