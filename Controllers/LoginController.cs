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
public class LoginController(IAuthService authService) : Controller
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequestDTO loginRequest)
    {
        return Ok(authService.Login(loginRequest));
    }
}