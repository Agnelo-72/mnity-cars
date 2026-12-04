namespace MnityCars.Data.Entities;

public class ItemMarcacao
{
    public int ItemMarcacaoId { get; set; }

    public int MarcacaoId { get; set; }
    public Marcacao Marcacao { get; set; } = null!;

    public int ViaturaId { get; set; }
    public Viatura Viatura { get; set; } = null!;
}