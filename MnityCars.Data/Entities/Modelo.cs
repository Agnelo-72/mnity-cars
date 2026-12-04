using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class Modelo
{
    public int ModeloId { get; set; }

    [Required, MaxLength(200)]
    public string ModeloNome { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? ModeloDescricao { get; set; }

    [MaxLength(500)]
    public string? ModeloImagemURL { get; set; }


    public ICollection<Versao> Versoes { get; set; } = new List<Versao>();
}