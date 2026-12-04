namespace MnityCars.Shared.Dtos;

// Detalhe de uma versão (3.º friso): tem os dados da versão
// e ainda as características e os concessionários onde está disponível
public class VersaoDetalheDto : VersaoDto
{
    public List<CaracteristicaDto> Caracteristicas { get; set; } = new();
    public List<ConcessionarioDto> Concessionarios { get; set; } = new();
}
