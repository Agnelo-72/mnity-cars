using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MnityCars.Data.Entities;

public class Versao
{
    public int VersaoId { get; set; }

    [Required, MaxLength(200)]
    public string VersaoNome { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? VersaoDescricao { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 9999999.99)]
    public decimal VersaoPreco { get; set; }

    [MaxLength(500)]
    public string? VersaoImagemURL { get; set; }

    public int ModeloId { get; set; }
    public Modelo Modelo { get; set; } = null!;

    public int TipoViaturaId { get; set; }
    public TipoViatura TipoViatura { get; set; } = null!;

    public int TipoEnergiaId { get; set; }
    public TipoEnergia TipoEnergia { get; set; } = null!;

    public ICollection<VersaoCaracteristica> VersoesCaracteristicas { get; set; } = new List<VersaoCaracteristica>();
    public ICollection<CategoriaVersao> CategoriasVersoes { get; set; } = new List<CategoriaVersao>();


    public ICollection<Viatura> Viaturas { get; set; } = new List<Viatura>();
}