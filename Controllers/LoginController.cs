using Microsoft.AspNetCore.Mvc;
using JWT_Practice.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace JWT_Practice.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(IConfiguration _config, ILogger<LoginController> _logger) : Controller
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] UserModel login)
    {
        IActionResult response = Unauthorized();

        var user = AuthenticateUser(login);

        if (user != null)
        {
            var tokenString = GenerateJWT(user);
            response = Ok(new { Token = tokenString });
        }

        return response;
    }

    private string GenerateJWT(UserModel login)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            _config["JWT:Issuer"],
            _config["JWT:Issuer"],
            null,
            expires: DateTime.Now.AddMinutes(5),
            signingCredentials: credentials
        );

        _logger.LogCritical("JWT TOKEN HAS BEEN CREATED FOR {USERNAME}", login.UserName);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserModel? AuthenticateUser(UserModel login)
    {
        UserModel user = null!;

        if (login.UserName == "ercu")
        {
            user = new UserModel { UserName = "ercuKalkan", Password = "test1234" };
        }

        return user;
    }
}