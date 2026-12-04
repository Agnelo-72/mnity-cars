using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class Caracteristica
{
    public int CaracteristicaId { get; set; }

    [Required, MaxLength(100)]
    public string CaracteristicaNome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? CaracteristicaDescricao { get; set; }


    public ICollection<VersaoCaracteristica> VersoesCaracteristicas { get; set; } = new List<VersaoCaracteristica>();
}