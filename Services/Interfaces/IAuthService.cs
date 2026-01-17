using JWT_Practice.DTOs;

namespace JWT_Practice.Services.Interfaces;

public interface IAuthService
{
    public LoginResponseDTO Login(LoginRequestDTO loginRequest, string token);
}