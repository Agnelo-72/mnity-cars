namespace MnityCars.Shared.Dtos;

// Dados de uma versão que a API envia ao frontend (2.º friso)
public class VersaoDto
{
    public int VersaoId { get; set; }
    public string VersaoNome { get; set; } = string.Empty;
    public string? VersaoDescricao { get; set; }
    public decimal VersaoPreco { get; set; }
    public string? VersaoImagemURL { get; set; }

    public int ModeloId { get; set; }
    public string ModeloNome { get; set; } = string.Empty;
    public string TipoViatura { get; set; } = string.Empty;
    public string TipoEnergia { get; set; } = string.Empty;
}
