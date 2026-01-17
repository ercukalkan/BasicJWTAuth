namespace JWT_Practice.DTOs;

public class LoginResponseDTO
{
    public string? UserName { get; set; }
    public bool IsAuthenticated { get; set; }
    public string? Token { get; set; }
}