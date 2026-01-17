using JWT_Practice.Services.Interfaces;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using JWT_Practice.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace JWT_Practice.Services;

public class TokenService(IConfiguration _config) : ITokenService
{
    public TokenResponseDTO GenerateTokenResponse(TokenRequestDTO tokenRequest)
    {
        TokenResponseDTO tokenResponse = null!;

        var claims = new List<Claim>
        {
            new (JwtRegisteredClaimNames.Sub, tokenRequest.UserName!),
            new (JwtRegisteredClaimNames.Iss, _config["JWT:Issuer"]!)
        };

        SymmetricSecurityKey symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!));
        SigningCredentials signingCredentials = new(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _config["JWT:Issuer"],
            audience: _config["JWT:Issuer"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(5),
            signingCredentials: signingCredentials
        );

        tokenResponse = new()
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            TokenExpireDate = DateTime.Now.AddMinutes(5)
        };

        return tokenResponse;
    }
}