namespace MnityCars.Shared.Dtos;

// Dados de um modelo que a API envia ao frontend (1.º friso)
public class ModeloDto
{
    public int ModeloId { get; set; }
    public string ModeloNome { get; set; } = string.Empty;
    public string? ModeloDescricao { get; set; }
    public string? ModeloImagemURL { get; set; }
}
