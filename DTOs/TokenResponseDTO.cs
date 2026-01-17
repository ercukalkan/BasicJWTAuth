namespace JWT_Practice.DTOs;

public class TokenResponseDTO
{
    public string? Token { get; set; }
    public DateTime TokenExpireDate { get; set; }
}