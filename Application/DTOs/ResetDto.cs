namespace Application.DTOs;

public class ResetDto
{
    public string? Email { get; set; }
    public string? Token { get; set; }
    public string? newPassword { get; set; }
}
