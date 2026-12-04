using System.ComponentModel.DataAnnotations;

namespace MnityCars.Shared.Dtos;

// Dados que o frontend envia para fazer login
public class LoginRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
