namespace MnityCars.Shared.Dtos;

// Uma marcação de test drive, enviada ao frontend
public class MarcacaoDto
{
    public int MarcacaoId { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataPretendida { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime? DataEnvioDocumentos { get; set; }
    public string? Observacoes { get; set; }

    public int ConcessionarioId { get; set; }
    public string ConcessionarioNome { get; set; } = string.Empty;

    public List<ViaturaDto> Viaturas { get; set; } = new();
}
