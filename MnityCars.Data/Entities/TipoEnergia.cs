using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class TipoEnergia
{
    public int TipoEnergiaId { get; set; }

    [Required, MaxLength(100)]
    public string TipoEnergiaNome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? TipoEnergiaDescricao { get; set; }


    public ICollection<Versao> Versoes { get; set; } = new List<Versao>();
}