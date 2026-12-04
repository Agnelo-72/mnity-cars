namespace MnityCars.Shared.Dtos;

public class ConcessionarioDto
{
    public int ConcessionarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Morada { get; set; } = string.Empty;
    public string? CodigoPostal { get; set; }
    public string Localidade { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Email { get; set; }
}
