using JWT_Practice.DTOs;
using JWT_Practice.Services.Interfaces;

namespace JWT_Practice.Services;

public class AuthService(ITokenService tokenService) : IAuthService
{
    public LoginResponseDTO Login(LoginRequestDTO loginRequest)
    {
        LoginResponseDTO loginResponse = null!;

        if (loginRequest.UserName == "test" && loginRequest.Password == "1234")
        {
            loginResponse = new()
            {
                UserName = loginRequest.UserName,
                IsAuthenticated = true,
                Token = tokenService.GenerateTokenResponse(new TokenRequestDTO { UserName = loginRequest.UserName }).Token
            };
        }

        return loginResponse;
    }
}