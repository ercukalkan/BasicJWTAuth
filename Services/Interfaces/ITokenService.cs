using JWT_Practice.DTOs;

namespace JWT_Practice.Services.Interfaces;

public interface ITokenService
{
    public TokenResponseDTO GenerateTokenResponse(TokenRequestDTO tokenRequest);
}