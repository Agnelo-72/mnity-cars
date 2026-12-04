using System.ComponentModel.DataAnnotations;

namespace MnityCars.Shared.Dtos;

// Dados pedidos no registo de um cliente
public class RegistoRequestDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A password é obrigatória.")]
    public string Password { get; set; } = string.Empty;

    // dados específicos de um cliente
    [Required(ErrorMessage = "O NIF é obrigatório.")]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "O NIF deve ter 9 dígitos.")]
    public string Nif { get; set; } = string.Empty;

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "O telefone deve ter 9 dígitos.")]
    public string Telefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "A morada é obrigatória.")]
    [MaxLength(200)]
    public string Morada { get; set; } = string.Empty;
}
