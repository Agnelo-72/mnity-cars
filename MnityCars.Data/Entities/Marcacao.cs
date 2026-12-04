using System.ComponentModel.DataAnnotations;
using MnityCars.Data.Enums;

namespace MnityCars.Data.Entities;

public class Marcacao
{
    public int MarcacaoId { get; set; }

    public DateTime MarcacaoDataCriacao { get; set; } = DateTime.Now;

    // Data e hora do test drive. Tem de ser futura: validado no código.
    public DateTime MarcacaoDataPretendida { get; set; }

    public MarcacaoEstado MarcacaoEstado { get; set; } = MarcacaoEstado.Pendente;

    // Documentos expedidos (simulado). null = ainda não expedidos.
    public DateTime? MarcacaoDataEnvioDocumentos { get; set; }

    [MaxLength(1000)]
    public string? MarcacaoObservacoes { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int ConcessionarioId { get; set; }
    public Concessionario Concessionario { get; set; } = null!;

    public ICollection<ItemMarcacao> ItensMarcacao { get; set; } = new List<ItemMarcacao>();
}