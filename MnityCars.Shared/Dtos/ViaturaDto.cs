namespace MnityCars.Shared.Dtos;

// Uma viatura (exemplar) disponível para test drive
public class ViaturaDto
{
    public int ViaturaId { get; set; }
    public string ViaturaCodigoInterno { get; set; } = string.Empty;
    public string? ViaturaMatricula { get; set; }
    public int ViaturaAno { get; set; }
    public int ViaturaQuilometragem { get; set; }

    public int VersaoId { get; set; }
    public string VersaoNome { get; set; } = string.Empty;
    public string ModeloNome { get; set; } = string.Empty;

    public int ConcessionarioId { get; set; }
    public string ConcessionarioNome { get; set; } = string.Empty;
}
