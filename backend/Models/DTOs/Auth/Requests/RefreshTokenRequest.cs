using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs.Auth.Requests;

public class RefreshTokenRequest
{
    [Required(ErrorMessage = "Token不能为空")]
    public string Token { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "RefreshToken不能为空")]
    public string RefreshToken { get; set; } = string.Empty;
}
