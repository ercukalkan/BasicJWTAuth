using JWT_Practice.DTOs;
using JWT_Practice.Services.Interfaces;

namespace JWT_Practice.Services;

public class AuthService : IAuthService
{
    public LoginResponseDTO Login(LoginRequestDTO loginRequest, string token)
    {
        LoginResponseDTO loginResponse = null!;

        if (loginRequest.UserName == "test" && loginRequest.Password == "1234")
        {
            loginResponse = new()
            {
                UserName = loginRequest.UserName,
                IsAuthenticated = true,
                Token = token
            };
        }

        return loginResponse;
    }
}