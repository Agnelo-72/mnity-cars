using System.ComponentModel.DataAnnotations;

namespace MnityCars.Shared.Dtos;

// Dados que o cliente envia para marcar um test drive
public class MarcacaoRequestDto
{
    public int ConcessionarioId { get; set; }

    public DateTime DataPretendida { get; set; }

    [MaxLength(1000)]
    public string? Observacoes { get; set; }

    [MinLength(1, ErrorMessage = "Escolha pelo menos uma viatura.")]
    public List<int> ViaturaIds { get; set; } = new();
}
