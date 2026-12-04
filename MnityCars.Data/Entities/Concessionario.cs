using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class Concessionario
{
    public int ConcessionarioId { get; set; }

    [Required, MaxLength(150)]
    public string ConcessionarioNome { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string ConcessionarioMorada { get; set; } = string.Empty;

    [StringLength(8, MinimumLength = 8)]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve ter o formato 0000-000.")]
    public string? ConcessionarioCodigoPostal { get; set; }

    [Required, MaxLength(100)]
    public string ConcessionarioLocalidade { get; set; } = string.Empty;

    [StringLength(9, MinimumLength = 9)]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "O telefone deve ter 9 dígitos.")]
    public string? ConcessionarioTelefone { get; set; }

    [MaxLength(256), EmailAddress]
    public string? ConcessionarioEmail { get; set; }

    public ICollection<Viatura> Viaturas { get; set; } = new List<Viatura>();


    public ICollection<Marcacao> Marcacoes { get; set; } = new List<Marcacao>();
}