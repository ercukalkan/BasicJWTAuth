using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using JWT_Practice.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace JWT_Practice.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(IConfiguration _config, ILogger<LoginController> _logger) : Controller
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequestDTO loginRequest)
    {
        if (loginRequest.UserName == "test" && loginRequest.Password == "1234")
        {
            var claims = new List<Claim>
            {
                new (JwtRegisteredClaimNames.Sub, loginRequest.UserName),
                new (JwtRegisteredClaimNames.Iss, _config["JWT:Issuer"]!),
                new (JwtRegisteredClaimNames.Email, "test@test.com"),
                new ("JoinDate", DateTime.Now.AddYears(-10).ToString("yyyy-MM-dd"))
            };

            JwtSecurityToken token = new
            (
                issuer: _config["JWT:Issuer"],
                audience: _config["JWT:Issuer"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(5),
                signingCredentials: new SigningCredentials
                (
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!)),
                    SecurityAlgorithms.HmacSha256
                )
            );

            _logger.LogCritical("JWT TOKEN HAS BEEN CREATED FOR User: {USERNAME}", loginRequest.UserName);

            var loginResponse = new LoginResponseDTO
            {
                UserName = loginRequest.UserName,
                Token = new JwtSecurityTokenHandler().WriteToken(token)
            };

            return Ok(loginResponse);
        }

        return NotFound();
    }
}