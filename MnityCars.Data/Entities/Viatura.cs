using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class Viatura
{
    public int ViaturaId { get; set; }

    [Required, MaxLength(40)]
    public string ViaturaCodigoInterno { get; set; } = string.Empty;

    [StringLength(8, MinimumLength = 8)]
    [RegularExpression(@"^[A-Z0-9]{2}-\d{2}-[A-Z0-9]{2}$",
        ErrorMessage = "A matrícula deve ter o formato AA-00-AA.")]
    public string? ViaturaMatricula { get; set; }

    [StringLength(17, MinimumLength = 17)]
    [RegularExpression(@"^[A-HJ-NPR-Z0-9]{17}$",
        ErrorMessage = "O número de chassis (VIN) tem 17 caracteres, sem as letras I, O e Q.")]
    public string? ViaturaNumeroChassis { get; set; }

    // O limite superior é validado no código contra o ano atual + 1
    [Range(2000, 2100)]
    public int ViaturaAno { get; set; }

    [Range(0, 1000000)]
    public int ViaturaQuilometragem { get; set; }

    public bool ViaturaAtiva { get; set; } = true;
    public bool ViaturaVisivelClientes { get; set; } = true;
    public bool ViaturaDisponivelTestDrive { get; set; } = true;

    public int VersaoId { get; set; }
    public Versao Versao { get; set; } = null!;

    public int ConcessionarioId { get; set; }
    public Concessionario Concessionario { get; set; } = null!;


    public ICollection<ItemMarcacao> ItensMarcacao { get; set; } = new List<ItemMarcacao>();
}