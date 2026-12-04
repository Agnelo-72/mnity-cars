using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class TipoViatura
{
    public int TipoViaturaId { get; set; }

    [Required, MaxLength(100)]
    public string TipoViaturaNome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? TipoViaturaDescricao { get; set; }


    public ICollection<Versao> Versoes { get; set; } = new List<Versao>();
}