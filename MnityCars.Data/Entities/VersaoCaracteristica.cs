using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MnityCars.Data.Entities;

[PrimaryKey(nameof(VersaoId), nameof(CaracteristicaId))]
public class VersaoCaracteristica
{
    public int VersaoId { get; set; }
    public Versao Versao { get; set; } = null!;

    public int CaracteristicaId { get; set; }
    public Caracteristica Caracteristica { get; set; } = null!;

    [Required, MaxLength(200)]
    public string VersaoCaracteristicaValor { get; set; } = string.Empty;
}