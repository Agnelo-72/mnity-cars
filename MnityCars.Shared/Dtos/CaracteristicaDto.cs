namespace MnityCars.Shared.Dtos;

// Uma característica de uma versão, por exemplo "Potência" = "75 cv"
public class CaracteristicaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
}
